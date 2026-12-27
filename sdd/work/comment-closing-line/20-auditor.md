Role: auditor
Commit: 264697e7ceb10238002663c85586bf05d43fbdc2
Verdict: findings

My session carried background messages of the user to the coordinator; I took nothing from them. The prompt held no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit, the first of the run: `origin/main...HEAD`, head `264697e7ceb10238002663c85586bf05d43fbdc2`, base `f1eb98cbdaca4f36fe003bfa64959f6a95c5fcc9` (`git ls-remote` agrees; merge base = base, so `main` is merged). `scripts/lane-check.sh behavior-change`: confirmed.

What I ran, besides reading the diff:

- Formatter, `main` against HEAD, with the CLI: 16,000 generated files (LF) and 7,450 (CRLF) with a comment or line break in every gap of 20 seeds. 272 and 190 outputs differ; in every one, `main`'s output holds the declared shape. No output of HEAD holds it, and a second run changes nothing and refuses nothing.
- 6,752 inputs that hold the shape, U+2028 as terminator and `/** */` included: all refused, none changed.
- Code fixes, `main` against HEAD, with `scripts/apply-fix.sh`, LF and CRLF, for 26 rules (RH3004, RH3202, RH3208, RH3209, RH3210, RH5110, RH5111, RH5114, RH5201, RH5203, RH5205, RH5206, RH5301 to RH5304, RH5308, RH5401, RH5403 to RH5405, RH5412, RH5417, RH7101, RH7201, RH7203); up to 364 fixtures per rule. RH5412's fixtures raised no diagnostic, so that rule is covered by reading only. No fix that both sides offer writes another text. Every fix that HEAD withholds and `main` offers has the shape in the source, except the class of finding 1. RH7201 and RH7203 offer a fix that `main` withheld where the last directive carries such a comment: decision 11 and FMT-USING-007.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs`, `CreatePhaseInput`, with `PrecheckPhase.CommentClosingLine.cs` | FC-041, FC-038 | – | PR-introduced | The RH7101 fix is no longer offered for a combined field because of a member that shares no line with it. `CreatePhaseInput` leaves such a member out with its trivia. Where the member's leading trivia holds the only line break behind a `*/`, the copy then has the next kept code on the comment's closing line, and the precheck refuses a shape the document does not hold there. Breaks RH7101-008 (whether the fix is offered "MUST NOT depend on a member of the type that does not share a line with the declaration") and FMT-PIPE-039; `main` offers the fix. Counterexample and class below. | Leave no code behind the comment in the copy: where the left-out members held the line break behind it, keep one in the copy. The next kept token's own leading trivia is what the document has, and FMT-PIPE-018 writes the target's back from the document. If that needs more than a few lines, the alternative is to withhold the fix for the class, but then RH7101-008 and FMT-PIPE-039 must state it, by its cause and not by whether a blank line follows. Either way, a test on both sides. |

Counterexample to finding 1. The formatter formats this file and splits the field; `main`'s RH7101 fix does so too; HEAD reports RH7101 without a fix:

```csharp
class C
{ /* p
   q */ /** e */
    int a;
    int c, d;
}
```

With an empty line or a `// k` line between `int a;` and `int c, d;`, HEAD offers the fix. That line break is in the target's own leading trivia, so it is still in the copy.

The class varies along these axes. Each member was run with `scripts/apply-fix.sh RH7101`, LF and CRLF:

| Member | `main` | HEAD |
|---|---|---|
| `/** e */` behind the `*/` (above) | fixed | no fix: fails |
| `/// <summary>x</summary>` behind the `*/` | fixed | no fix: fails |
| the target shares its line with a kept member in front: `int y; int c, d;` | fixed | no fix: fails |
| the left-out member's own code stands behind the `*/`: `{ /* p⏎q */ int a;⏎int c, d;` | fixed | no fix: fails (the document is refused as a whole, but RH7101-008 excludes exactly this dependence) |
| a blank line, or a line with a comment, in front of the target | fixed | fixed: holds |
| `/* d */` instead of the documentation comment (the line break then trails the `{`) | fixed | fixed: holds |
| the first comment on one line: `{ /* p */ /** e */` | fixed | fixed: holds |
| the comment behind the target or behind a kept member behind it, with `}` as the next kept code: `int c, d; int z; /* p⏎q */ /** e */⏎int a;⏎}` | no fix | no fix: holds for the fix, which another condition withholds on `main` as well; by reading, the copy holds the false shape here too, so the repair should cover it for the entry point |

The input is rare (two comments behind a brace), so the class matters little in practice; it is high because a requirement is broken and a fix that `main` offers is lost, and no answer or change-doc section decides that loss.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The input is refused (`FindCommentWithCodeBehindClosingLine`) | every token of the node and its leading and trailing trivia, in text order, up to the first token with text | `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail` (RH5201), which reads the gap in front of one token | Same comment test (`SyntaxTriviaUtilities.IsMultiLineDelimitedComment`) and same line-end test (`EndsLine`); tokens without text are skipped by both the spec and the walk | agrees; the input it receives from `CreatePhaseInput` does not (finding 1) |
| A phase writes a line break behind the comment (`EndsOnClosingLineOfComment`) | the trailing trivia the transform builds | the precheck above | No output of HEAD holds the shape in the runs above | agrees |
| A gap holds a line break (`AreSeparatedByEndOfLine`, replacing `HasLineBreakBetween` in the phases) | trailing trivia of the first and leading trivia of the second token | `TokenGapUtilities.HasLineBreakBetween`, left to the code fixes' `BlankLineCodeFixUtilities`, counts breaks in comment text | They differ only for code behind the closing line; a document that holds it is refused, and for a node-level target whose comment lies in front of it, the fixes compared above write what `main` writes | justified, recorded in the change doc |
| The using block's ending is closed (`UsingTrailingTriviaBuilder`) | trailing trivia of the new last directive and the text behind the block | same rule as behind a `//` comment | `class C` starts the next line on both, with the same kept space in the fix | agrees with FMT-USING-007 |
| A member shares the target's line (`MayShareLineWith…Member`, unchanged) | the gap to the neighbor in the document | the precheck's walk over the copy | The document has a line break there, the copy has none | finding 1 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A delimited comment spans several lines | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` (`IsMultiLineDelimitedComment`); read by the precheck, the transforms, the using phase, and `SyntaxTokenPositionUtilities` | one owner |
| A gap between two tokens holds a line break, in the formatter | `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` | one owner; `HasLineBreakBetween` answers another question for the code fixes |
| Which shape is refused, with its reason | `PrecheckPhase` | one owner; code fixes ask `FindUnsupportedSyntax` |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnsupportedCommentClosingLineCodeTests` | the shape is refused at every token position and entry point, with reason and location; the other sides are formatted | a formatted input, another reason or span, a changed text | exact text, LF and CRLF | adequate |
| `CodeBehindCommentClosingLineTests`, `UsingDirectiveCommentClosingLineTests` | a phase that puts code behind such a comment writes a line break | the exact output differs, or a second run changes or refuses it | exact text and a second pass | adequate |
| `CliCommentClosingLineEndToEndTests` | the file is left unchanged and reported | changed file, other message or exit code | `Program.Main`, console capture | adequate |
| the `…IsReportedWithoutFix` tests (RH3202, RH5110, RH5201, RH5206, RH5301 to RH5304, RH5308, RH5412, RH5417, RH7101, RH7203) | the diagnostic stays, no fix is offered | a registered action, a missing diagnostic | `VerifyNoCodeFixIsOffered` | adequate |
| RH7101 and `ReihitsuFormatterFieldSplitTests`, fields that keep their place | FMT-PIPE-017, FMT-PIPE-029 | a moved line | exact text, LF and CRLF, second pass | adequate for what they state |
| `ReihitsuFormatterFieldSplitTests`, the FMT-PIPE-039 tests | a member left out decides nothing | the fix or the output changes with that member | exact text | gap: no case where the left-out member holds the line break behind a comment; part of finding 1 |
| `PhaseLineBreakOwnershipTests`, `ReihitsuFormatterDetachedRootTests` (inputs replaced) | unchanged | as before | unchanged | adequate; the replaced inputs keep the layout decision under test |

Every other changed expected value is a refusal (answer 1, SHARED-FIX-010), a line break (answer 2, decisions 10 and 11), or the output of `main` (decisions 8, 9, 12).

## Failure classes dismissed

- FC-001, FC-002, FC-003 — the predicate names each condition of FMT-UNSUP-026, and both sides are tested; see *Guard scope*.
- FC-004, FC-005, FC-019, FC-020, FC-021 — no output of the fuzz runs loses a comment; a directive needs its own line, so none stands behind a `*/`; its line ends the walk's open comment.
- FC-006, FC-009, FC-018, FC-036, FC-045 — `apply-fix.sh` reported no invalid result; no rename and no type reading in the diff.
- FC-007, FC-008, FC-030 — no fix text differs from `main`, and no non-convergence or missing progress exists only on HEAD.
- FC-010, FC-011, FC-012 — second runs change nothing, LF and CRLF; the diff adds no loop to a fixpoint.
- FC-013, FC-014 — RH5201 still reports a link the formatter now refuses; the shared chain spec states it. No new rule.
- FC-015, FC-016 — *Policy ownership*; siblings that wrote the shape: braces, accessors, usings, field split, all covered by the fuzz.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; expected values come from the specs and `main`.
- FC-022 to FC-027, FC-029 — the check reads trivia kinds, not text of literals or node kinds, so they cannot decide it; raw strings and interpolation holes are in the tests.
- FC-028 — a detached node and a document answer for what they hold (FMT-UNSUP-003); tested.
- FC-031 — the changed summaries and comments I read describe the new code.
- FC-032, FC-037 — no such claim is relied on.
- FC-039 — the walk visits every token of the node.
- FC-040 — retired.
- FC-042 — `rg` found no guard left that only serves the shape; what stays serves node-level targets, the analyzers, or the code fixes, as the change doc lists.
- FC-043 — the fixes ask about the node they pass on; in RH7101 the query and the entry point share `CreatePhaseInput`, so they agree with each other (finding 1 is in that input).
- FC-044 — no guard models a computed result.
- FC-046 — one linear walk per input; no analyzer path gains a walk.

## Architecture findings

_None._ Finding 1 is local to how one copy is built.

## Hints

- Deferred register, for the lead: entries whose `Component` or `Output today` no longer holds. `switch-expression-arm-placement-cost.md` names the deleted `TokenGapNormalizer.EnsureTokenStartsLine` (the cost is still there). `line-start-token-behind-multi-line-comment-tail.md`, `rh5302-rh5308-operator-behind-multiline-comment-tail.md`, `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`, and `chain-first-link-behind-multiline-comment-tail.md` describe output that is now a refusal; `rh5110-declaration-behind-comment-ending-sibling-member.md` should be checked for the same.
- `TokenGapUtilities.HasLineBreakBetween` lives in `Reihitsu.Formatter` and now has callers only in the code fixes. Its comment and the change doc say so.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
