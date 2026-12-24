Role: auditor
Commit: f6f95955c9b4b001888a2646783e8bae5056746f
Verdict: findings

## Scope
Repair delta against `aed5b48fbcefc9909e40fc5bc7ee7c934841c1dd`: the run's own commits up to head `f6f95955c9b4b001888a2646783e8bae5056746f`, the conflicts of `82f1e12`, and how `3230046` (RH5111) and `2ad336e` (cleanup) of `main` meet this run's change. `origin/main` is `2ad336e23ba83049e94fafbe83ddb0c38e549046`, local and remote, and merged. A later commit of the spec checker (`6a2fe3b`) only adds a handover. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Method: `scripts/apply-fix.sh` on worktrees of `origin/main` and head, outside the repository and removed, over the same fixtures, LF and CRLF; `scripts/format.sh` twice over end-of-file fixtures. No repository test was re-run.

Previous findings:

- **#1 — closed.** Every member it listed gives the column of the `?`. `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesCode` pins them; run again here: `a/* c */?.B`, `a/** d */?.B`, `a?.B/* c */?.B`, `a[0/* c */,/* d */1]/* e */?.B`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `HorizontalSpacingRewriter.VisitToken` (the guard in front of `_firstWrittenToken`) with `PreparationPhase/TabReplacement`; seen through `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider` | FC-007, FC-012; matrix *Tab width across formatter phases*, entry point "node-level target with the tab in the whitespace in front of it" | #1 | PR-introduced | The RH5111 fix puts a wrapped link three columns too far right when the receiver holds one tab in a gap that takes one space. `origin/main` puts it in the right column. Breaks RH5111-006, and RH5201 reports the result. See *Finding 2* | Refuse the class by its cause: withhold the RH5111 fix when a tab stands in the whitespace of the chain between its first token and the assignment on the anchor's line. No code that computes a tab's width. Test one refused input under LF and CRLF, and state the refusal in RH5111's spec. The last sentence of RH5111-006 and the paragraph on the bug fix in the change doc do not hold for a tab today |

### Finding 2
`→` is one tab. `scripts/apply-fix.sh RH5111`, LF and CRLF, class `A` with a `+` operator:

```csharp
        (a +→a)?.B          // input
          .C =
            5;

        (a +→a)?.B          // origin/main: `.C` in column 15, that of the `?`; RH5201 is silent
               .C = 5;

        (a +→a)?.B          // head: `.C` in column 18; RH5201 reports it
                  .C = 5;
```

Mechanism: the preparation phase replaces the tab in front of the target with four spaces. On `origin/main` the spacing phase then made them the one space the gap takes, which is as wide as the tab in the document (one column). The repaired spacing phase leaves the gap alone, so the four spaces stay in the layout and the anchor is measured three columns too far right. Decision 15 and the register row in `00-lead.md` say that the tab case is wrong on `main` too; that holds for `a→.B?.B`, not for a gap that takes a space.

Class: the whitespace in front of the anchor on its line. Members run on both trees:

- **Fail at head, right on `origin/main` (+3):** one tab behind or in front of a binary operator, behind a comma (`a[0,→1]?.B`), next to `as`, behind `new`, behind a cast, behind `?` or `:` of a conditional expression, next to `??`, in front of a comment (`a→/* c */?.B`), behind a comment (`a[0, /* c */→1]?.B`); with a nested conditional access behind it (`a[0,→1]?.B?.B`); with an element access in the target (`(a +→a)?.B[0, 1]`); with a compound assignment, which `main` now reports (`.C +=`).
- **Fail on both, by another number of columns:** a tab in a gap that takes no space: `a→.B?.B`, `a[→0]?.B`, an interpolation's alignment (-1 on `origin/main`, +3 at head); a space and a tab, `(a + →a)?.B` (-1, +3); two tabs, `(a +→→a)?.B` (-1, +6).
- **Hold:** spaces, extra or missing; a no-break space; a tab behind the anchor (`a.E(1 +→1)?.B`).
- **Hold, other callers of the context entry point:** RH3208, RH5201, and RH7101, and RH5111 for a declarator, a parameter, an enum member, and a property, each with a tab, three spaces, a comment, and mixes of them in the gaps in front of the target: result equal to `origin/main` for every input. That includes the inputs without a fix: half of the RH5111 and RH7101 inputs and a third of the RH5201 ones are refused on both trees. The RH5115 fixtures raised no diagnostic; its fix passes the whole chain as target through the same helper as RH5201, so its anchor stands inside the target.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which gaps the spacing phase leaves alone (`token.SpanStart < _firstWrittenToken.SpanStart`) | every token in front of the target's marked first token; the token directly in front with its trailing trivia, so the whole gap up to the target | FMT-PIPE-010: the text in front of the target is kept | equal; the token is compared before it is rewritten, so its position is that of the tree | ok |
| Same decision, in the other phases that write whitespace on one line | `TabReplacement` replaces every tab of the context, also in front of the target | FMT-PIPE-017: a tab in front counts one column in the document | they disagree by three columns per tab, and no later phase removes the difference now | finding 2 |
| First written token when the root is the target | root's first token, from `RootFirstTokenColumn` | FMT-PIPE-010 | as before the repair | ok |
| Mark not found after the structural phase | `default`, position 0: nothing is left alone | `LayoutComputer.UseTargetPosition` and `FindCorrespondingNode` look up the same mark | equal | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The target's first token in the context | `FormattingContext.TargetAnnotation`; read by `HorizontalSpacingPhase.GetFirstWrittenToken` and `LayoutComputer.UseTargetPosition` | one fact, two readers |
| Which kinds are assignment expressions (merged from `main`) | `AssignmentExpressionUtilities.AssignmentExpressionKinds` | one owner |
| Text form of a documentation line (merged) | `Reihitsu.Core/DocumentationCommentUtilities.IsDocumentationLine`; the analyzer helper still delegates to it after the merge | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesCode` (13 rows) | link under the written `?` | another column | exact text, LF and CRLF | ok |
| `VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindSpacingThatFormattingTheDocumentChanges` (3 rows) | the same for extra or missing spaces | another column | exact text, LF and CRLF | ok for spaces; no row has a tab: finding 2 |
| `VerifyFixInsertsTheMissingSpaceOfACommentInsideTheAssignmentOnly`, `VerifyFixKeepsTheLayoutBesideACommentThatMovesNoAnchor` | inner space written, outer one not | another text | exact text, LF and CRLF | ok |
| Three new tests in `ReihitsuFormatterNodeColumnTests` | the same at the entry point | another text | `AssertFormatsTargetWithContext` | ok |

Every new expected value is demanded by RH5111-006 as it stands on `origin/main`. No undecided output.

Merge checks:

- RH5111 with this run: every wrapped link behind `a/* c */?.` under the `?` for seven compound operators, for an assignment nested in a declaration, an argument, another assignment, and a lambda, and for a wrap in front of the operator.
- Cleanup with this run: 15 end-of-file inputs, LF and CRLF, with a comment glued to `}`, `;`, another comment, or a directive, `///` and `/** */` included. The second pass changes nothing, RH6025 and RH5603 report nothing, and no comment is lost.
- The conflicts of `82f1e12` keep both sides in RH5111-006, `formatter-architecture.md`, and the RH5111 test class.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — see *Guard scope*; the boundary token is tested on both sides.
- FC-004, FC-005, FC-019, FC-020, FC-021, FC-022 — the repair makes the phase write less; the cleanup of `main` removes only the last line break.
- FC-006, FC-018, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036, FC-045 — whitespace only; no token, rename, or type is touched, and the token is found by its mark, not by its text.
- FC-008, FC-009, FC-030 — registration, Fix All, and the written span are unchanged; two glued receivers in one method are fixed right.
- FC-010, FC-011 — whole-document formatting is unchanged by the repair; no loop.
- FC-013 — no new disagreement beyond finding 2.
- FC-014 — the rule's formatter counterpart is unchanged.
- FC-015, FC-016 — see *Policy ownership*; the sibling shape missed is finding 2.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the proof in `18-test-implementer.md` shows the rows fail without the guard or with a narrower one.
- FC-027 — nested accesses, nested assignments, and multi-line values were run.
- FC-028 — `FormatNodeInDocumentAsync` has no token in front of its target; the context entry point is the subject above.
- FC-031 — the changed summaries and remarks describe the new code.
- FC-032 — the cleaner built and tested behind the merge; only documentation follows.
- FC-037 — no text-only proof is claimed.
- FC-038, FC-039, FC-040, FC-041, FC-042, FC-043 — the precheck is unchanged (FC-040 is retired).
- FC-044 — the guard is one position comparison and models nothing.
- FC-046 — one lookup of the mark per run of the phase, one comparison per token.

## Architecture findings
- **The column of the code in front of a context target still has two sources** (cause of finding 2; repeats finding 1). `FormatNodeInDocumentWithContextAsync` keeps the document's text in front of the target, while an alignment whose anchor stands there takes the column from the discarded layout. The repair ended the difference for the spacing phase; the preparation phase still changes the width of that text, and the spacing phase used to hide this for a gap that takes one space. RH5111 is the one caller whose anchor stands in front of its target. Rare class and a repeat, so `findings.md` asks for refusing it by its cause.

## Hints
- Pre-existing, same structural cause, wrong on `origin/main` too: another phase moves or splits the code in front of the anchor in the layout. `(a +⏎a)?.B` is two columns off on `main` and one at head. `a[0, /** d */1]?.B` (the documentation comment gets its own line) and `(p switch{1=>a,_=>a})?.B` (the arms are split) are off by the same amount on both. A guard for all of them would have to know what those phases do, so it is no part of the suggested refusal.

## Follow-up candidates
- The register candidate in `00-lead.md` on a misplaced wrapped link: drop its tab half when finding 2 is refused, and correct "wrong on `main` too" otherwise. Its line-break half also has the two shapes of the hint. Structural cause: the architecture finding. Damages no user code; no corpus hit known, corpus not searched.
