Role: auditor
Commit: aed5b48fbcefc9909e40fc5bc7ee7c934841c1dd
Verdict: findings

## Scope
Head `aed5b48fbcefc9909e40fc5bc7ee7c934841c1dd`, base `6ff114358ee6886998a980a7f893d32d713e874c` (`origin/main`, local and remote, merged). Full audit of `git diff origin/main` for #1160 (109 files). The prompt carried no intended fix, suspected cause, or hoped-for verdict. Build and focused test results are the cleaner's (`12-cleaner.md`); no test was re-run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `CommentSpaceWriter` as `HorizontalSpacingRewriter` runs it over the context of `FormatNodeInDocumentWithContextAsync`; seen through `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider` | FC-007, FC-028 | – | PR-introduced | The RH5111 fix of an assignment behind `?.` puts a wrapped link one column too far right when a comment touches the receiver. See *Finding 1* below. Breaks RH5111-006 ("a wrapped link starts in the column of the chain's anchor") and FMT-PIPE-017, and the result raises RH5201, which it did not on `origin/main` | Refuse the class by its cause: withhold the RH5111 fix when a comment that lacks a space stands in the chain in front of the assignment on its line. An equally cheap alternative: in the context mode, insert no missing space in front of the target's first token, because that space is never written back (FMT-SPACE-046, *Only in the code that is formatted*); this restores the columns of `origin/main`. Either way add an RH5111 test for it, LF and CRLF. No code that computes the shift |

### Finding 1

```csharp
class A
{
    public A B { get; set; }

    public int C { get; set; }
}

class T
{
    void M(A a)
    {
        a/* c */?.B
          .C =
            5;
    }
}
```

`scripts/apply-fix.sh RH5111`, LF and CRLF:

```csharp
        a/* c */?.B
                .C = 5;    // origin/main: under the `?`, no diagnostic

        a/* c */?.B
                 .C = 5;   // head: one column too far right, RH5201 reports it
```

Mechanism: the context (the whole chain) gets its missing space, `a /* c */?.B`, so the chain's anchor `?` moves one column right in the context's layout. Only the target `.B.C = 5` is written back, so the document keeps `a/* c */?.B`. The target-position fact covers the tokens from the target's first token on; the anchor stands in front of it and is measured in the layout that is thrown away.

Class: axes are the gap the comment touches, the comment kind, the position of the chain's anchor, and the caller of the context entry point. Every member was run on both trees.

- **Fail, one column off, correct on `origin/main`:** `a/* c */?.B`, `a/** d */?.B`, `v[0/* c */]?.B`, `a.B/* c */?.B`, `a?.B/* c */?.B`, `a/* c */.B?.B`, and `a/* c */?.B[0]⏎.B.C`. By reading, several missing spaces in front of the anchor add up (not run).
- **Hold, comment in front of the whole chain:** `/* c */a?.B` (outside the context).
- **Hold, comment behind the anchor:** `a.E(1/* c */)?.B`, `a.E(/* c */1)?.B`; the anchor is `.E`.
- **Hold, chain not at the comment:** `N(a/* c */, a?.B⏎.C = 1)` (the chain is the context).
- **Hold, already spaced or no fix offered:** `a /* c */?.B`; `a?/* c */.B` and `a/* c */?[0]⏎.C` get no fix.
- **Hold, lines aligned to a token inside the target:** wrapped arguments, an initializer, or a wrapped value behind `a/* c */?.`.
- **Better than before:** `a/* c */ ?.B` was one column off on `origin/main` and is right now.
- **Hold, other callers of the context entry point:** RH3208 (local function behind a label, a brace, inside a lambda, in an interpolation hole, in a `foreach` header, with attributes), RH5201 and RH5115 (whole chains, statement context), RH5111 for declarators, parameters, and enum members. Same result as `origin/main` apart from the intended spaces inside the target.
- **Hold, `FormatNodeInDocumentAsync`, with and without kept parts:** about 179,000 targets compared with `origin/main` on the already spaced text; remaining differences are gaps between two comments, the alignment comma (SHARED-TOUCH-004), or later lines of a kept part that move with its first token (FMT-PIPE-035).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Space missing next to a comment (`CommentTouchUtilities.GetMissingSpaces`) | the comment's two neighbours: the token, or another comment | `CommentSpaceWriter`, through `NeedsSpaceBehind`, `NeedsSpaceInFront`, `IsCountedComment` | same Core predicates; about 104,000 variants with one comment and 69,000 with several: formatted output raises no RH6025 | ok |
| Analyzer reports, fix inserts | the reported comment | `RH6025CommentsMustNotTouchCodeCodeFixProvider` reads the same `GetMissingSpaces` | fix result is clean and parses in every variant | ok |
| Token may touch (`TightTokenUtilities`) | one token and its parent | spacing rules and `JoinedGapUtilities`, which now read it | 52,324 whitespace variants equal to `origin/main` apart from comment spaces | ok |
| Leading trivia of the root's first token gets no space (`RootFirstTokenColumn`) | trivia in front of the root | FMT-PIPE-010: trivia in front of the target | equal when the root is the target; with a context the trivia in front of the target is not covered | finding 1 |
| Comment that documents a declaration (`IsCountedComment`) | the trivia in front of the declaration | SHARED-COMMENT-001 through `DocumentingCommentUtilities`; `/***` read as ordinary, as in RH5104 | same diagnostics with documentation parsed and unparsed | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| When a comment may touch a token | `Reihitsu.Core/CommentTouchUtilities.cs`, `TightTokenUtilities.cs` | one owner |
| Which tokens take no space | `TightTokenUtilities`; `JoinedGapUtilities.GetOpenBracketGap` names the rank-specifier and indexer brackets itself for the joined gap | ok, see *Hints* |
| Which comment documents a declaration | `Reihitsu.Core/DocumentingCommentUtilities.cs`; `DocumentationAnalysisUtilities.IsDocumentationLine` delegates | one owner; the text copies in `Reihitsu.Playground` and `CommentBlockLines` answer other questions and are not changed |
| Ordinary comments of a parsed tree | `CommentPositionUtilities.GetOrdinaryCommentsOfParsedTree`, used by RH5104 and RH6025 | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH6025…TokenTests` | every exempt and non-exempt token of SHARED-TOUCH-002 and 003 | a missing or extra diagnostic, or another text | verifier, exact text, LF and CRLF | ok |
| `RH6025…AnalyzerTests`, Fix All scenario | one space per side, only at the reported comment, one iteration | another text or a second iteration | `BatchCodeFixTestsBase` | ok |
| `RH6025…FormatterTests` | formatter output raises no RH6025 | a remaining diagnostic or another text | `VerifyFormatter` | ok |
| `RH6025…CommentKind…` | same verdict in three documentation modes | a difference | verifier | ok |
| `RH6025…CostTests` | linear cost: list, left-nested chain, detached documentation comments | growth above linear | `AnalysisCostVerifier` | ok |
| `CommentTouchesCodeSpacingTests` and the changed spacing tests | exactly one inserted space, other whitespace kept | another text | `AssertRuleResult`, exact text | ok |
| RH3202, RH5111, RH7101 "stays as written" and `ReihitsuFormatterNodeTrailingLineEndTests` | outer comments stay glued, inner ones get their space | another text | exact text, LF and CRLF, both entry points | ok for what they name; no test has a line aligned to a token in front of the target behind a glued comment: finding 1 |
| `SpacingNextToCommentsTests` | the shared rule for every spacing rule but RH6025 | a diagnostic | reflection over the namespace | ok; the exclusion is justified and RH6025 has its own tests |

Expected values of visible output are decided by the maintainer's two answer batches, decisions 1 to 13, or unchanged requirements. None is undecided.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — see *Guard scope*; both sides of every boundary are tested. The one span mismatch is finding 1.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the change only inserts a space; no trivia is moved or removed, and no variant lost a comment or directive.
- FC-006 — whitespace next to a comment changes no token; every fix result parses.
- FC-008 — batch fixer with text insertions; two comments at one token are fixed in one iteration.
- FC-009 — the fix registers only where `GetMissingSpaces` returns a side.
- FC-010, FC-012 — the second pass is equal for every accepted variant, LF and CRLF.
- FC-011 — no loop added.
- FC-013 — formatter output raises no RH6025; the only difference is a file the formatter skips.
- FC-014 — the formatter has the counterpart (FMT-SPACE-046).
- FC-015, FC-016 — see *Policy ownership*; private copies moved to Core.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; expected texts trace to the specs.
- FC-018, FC-036 — no rename.
- FC-022 — text in literals is no trivia; interpolation holes are covered by tests and variants.
- FC-023, FC-024, FC-025, FC-026 — the decision reads token kind and parent only; the fix resolves the comment by position.
- FC-027 — nested and multi-line forms are in the variants.
- FC-029, FC-037, FC-045 — no key/value layout, no text-only proof, no type is read.
- FC-030 — the RH6025 fix changes only its gap.
- FC-031 — the changed summaries describe the new code.
- FC-032 — the cleaner built and tested after the last compiled change.
- FC-038 — the change adds no line break and moves no comment; the one second-pass refusal is pre-existing (*Hints*).
- FC-039, FC-041, FC-042, FC-043, FC-044 — precheck unchanged; no guard for a declared shape; no other computation is modelled.
- FC-040 — retired.
- FC-046 — cost tests, and one walk per tree.

## Architecture findings
- **The column of the code in front of a context target has two sources** (cause of finding 1). `FormatNodeInDocumentWithContextAsync` writes back only the target, but the phases lay out the whole context, and an alignment whose anchor stands in front of the target on its line takes the anchor's column from that discarded layout instead of the document. The target-position fact (FMT-PIPE-024) corrects only tokens from the target's first token on. RH5111-006 is the one caller found whose anchor stands in front of its target. `origin/main` has the same fault for whitespace the spacing phase removes there; the change newly reaches it by inserting a space. Rare class, so `findings.md` asks for refusing it first.

## Hints
- Pre-existing, same structural cause as above: `a  .B?.B⏎.C =⏎5;` and `a  /* c */?.B⏎.C =⏎5;` get `.C` off by the removed whitespace, on `origin/main` too.
- Pre-existing: `$"{a/** d */,5}"` inside a hole: the documentation comment is moved to its own line, and the second pass refuses that output (FC-038).
- `JoinedGapUtilities.GetOpenBracketGap` and `TightTokenUtilities.OpensListOfTypeOrDeclaration` both name the rank-specifier and indexer brackets. They answer different questions and agree today.

## Follow-up candidates
- RH5111 fix puts a wrapped link in the wrong column when the receiver in front of `?.` holds extra whitespace (first hint). Structural cause: the architecture finding. Damages no user code (only a column, which RH5201 reports); no corpus hit in `src/`, Scruffy not searched.
- The formatter refuses its own output for a `/** */` comment in front of an interpolation's alignment comma (second hint). Structural cause: none identified. Damages no user code; no corpus hit known, corpus not searched.
