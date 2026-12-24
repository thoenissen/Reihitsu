Role: auditor
Commit: 28bdf59bb42b2f73161d74a3c29ac265cf0ff22c
Verdict: pass

## Scope
Repair delta against `f6f95955c9b4b001888a2646783e8bae5056746f`: RH5111-007, the guard `HasTabInsideLineInFrontOfAssignment` in the RH5111 code fix, its test class, and the wording in RH5111-006, FMT-PIPE-017, and the change doc. Head `28bdf59bb42b2f73161d74a3c29ac265cf0ff22c`; `origin/main` is `2ad336e23ba83049e94fafbe83ddb0c38e549046`, local and remote, and merged. A later commit of the spec checker only adds `35-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Method: `scripts/apply-fix.sh` in worktrees of head and `origin/main`, outside the repository and removed, LF and CRLF, about 300 fixtures, each tab with a twin that holds a space. No repository test was re-run: the 548 RH5111 and 367 architecture tests passed at `56ffa50` (`32-cleaner.md`), and only this run's handovers follow.

Previous findings:

- **#1 — closed**, as in `25-auditor.md`. The repair does not touch the formatter.
- **#2 — closed.** Every failing member it listed lies in the inspected span and is withheld; the test rows pin them. Further members run here, all withheld: a tab in an interpolation hole, also of a raw string; behind a no-break space; behind a vertical tab; in a lambda body inside the receiver; in front of an end-of-line comment; with `??=`; with an element access in the target; behind `!?.`; in a chain nested in a lambda.

## Findings
_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which tab withholds the fix (`HasTabInsideLineInFrontOfAssignment`) | whitespace trivia that lies wholly between the first token of `GetFormattingContextNode` and the assignment's first token | `TabReplacementPhase.HasWhitespaceTab`: whitespace trivia of every token of the context; the same trivia kind, directives and texts excluded alike | equal in front of the target; a tab in directive tokens is replaced too, but moves no code | ok |
| Context of the span | `FluentChain.GetOutermostChainNode` | the context `ApplyCodeFixAsync` hands to the formatter | one method, so equal; for any other assignment the span is empty | ok |
| A tab at the start or end of a line is let through (`IsInsideLine`) | the text of the line in front of and behind the trivia | the indentation phase writes the start of each line anew | equal. 28 receivers in documents indented with tabs and with spaces — lambda, initializer, `switch`, collection, raw string, wrapped operator, argument, link, `?` — give the result of `origin/main`. A tab at the start or end of a line in 8 more, such as beside a multi-line comment, a hole line, or a conditional group, moves no link compared with a space | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A tab inside a line in front of the target | the RH5111 guard only; `HoldsTabInFrontOfLine`, `HoldsTabOnFirstLineOfAPartThatSpansLines`, and `HasTabIndentedNestedRawString` ask other questions | one owner |
| Which fixes align a line to code in front of their target (FMT-PIPE-017 names RH5111 alone) | callers of `FormatNodeInDocumentWithContextAsync`: RH3208, RH7101, `FluentChainCodeFixHelper`, RH5111 | holds: RH5201 (5 chains) and RH5111 for declarators and assignments without `?.` (41 inputs, 8 of them refused either way) give the same result with a tab in front as with a space |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleTabInsideALine…`, `TabInsideALineOfTheChain…` (34 rows) | reported, no fix | an action is registered | `VerifyNoCodeFixIsOffered`: exact diagnostics and no action for any | ok; rows on both ends of the span |
| `TabElsewhereKeepsTheFix` (12 rows), `WrappedReceiverIndentedWithTabs…`, `SpecExampleIndentingTabs…`, `TabInsideAnAssignment…` | the guard is no wider than the requirement, and the link stands under the `?` | no action, or another column | exact text, LF and CRLF | ok |
| `SpacesInFrontOfTheAssignmentKeepTheFix` (5 rows) | only the tab withholds | no action, or another column | exact text, LF and CRLF | ok |
| `FixAllLeavesAnAssignmentBehindATabAsWritten`, `InnerFixIsOfferedWhileATabWithholdsTheOuterFix` | Fix All and single fixes skip only the withheld ones | another text or iteration count | exact text with the diagnostics left, then no action | ok |

Every expected value is decided: the columns by RH5111-006, the withheld fix by *Code-fix coverage* for a rare input class (rows 17 and 18).

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-016 — see *Guard scope*; "inside a line" and both ends of the span are explicit conditions, tested on both sides.
- FC-004, FC-005, FC-006, FC-018 to FC-026, FC-029, FC-036, FC-045 — the repair writes nothing and reads no type.
- FC-007, FC-008, FC-009, FC-030 — the fix that is still offered is unchanged; Fix All is tested; every offered fixture converged in one iteration.
- FC-010, FC-011, FC-012, FC-028 — no formatter code changed.
- FC-013, FC-014 — the diagnostic and the formatter are unchanged; a withheld fix is a supported end state.
- FC-015 — see *Policy ownership*.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the tests were red before the guard.
- FC-027 — nested accesses, a chain in a lambda of another chain, and multi-line receivers were run.
- FC-031 — the summaries of both helpers describe the code; the condition on a wrapped link is gone from both.
- FC-032 — no compiled change behind the last build and test run.
- FC-037 — no text-only proof is claimed.
- FC-038 to FC-043 — the precheck and the node it is asked about are unchanged.
- FC-044 — the guard refuses by the cause and predicts no column; row 18 removed the one condition that predicted the layout.
- FC-046 — one walk of the code in front per diagnostic, which ends at the first tab found; no recursion of its own.

## Architecture findings
_None._ The one of `25-auditor.md` is refused by its cause, as `findings.md` asks.

## Hints
- Pre-existing and the same on `origin/main`, with spaces as with tabs: when the layout moves a line of the receiver instead of joining it, the wrapped link is off as well, for example `a⏎            ?.B⏎        .C =⏎5` (three columns), or a lambda body, a collection, or an argument on a line the layout would indent otherwise. RH5601's fix can lead there: it widens the tab in the third construct of the first example of RH5111-007, `2)` is then no longer aligned, and the RH5111 fix that is offered next puts the link off.

## Follow-up candidates
- The register candidate in `00-lead.md` on a misplaced wrapped link says "a line break that the layout joins"; it should say "joins or moves", see the hint. Structural cause: the column of the code in front of a context target comes from the discarded layout. Damages no user code; no corpus hit known, corpus not searched.
