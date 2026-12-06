Role: auditor
Commit: 6161eed7a407432d22c6d3a628395556771c4e64
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the handovers (`00-lead.md` decision 5, `06`–`09`), FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-057, the diff, and the code.

## Scope
- Repair delta: HEAD `6161eed` against the previous audit of `8f72f82`. Base `origin/main` is `c4d23ac92181867f408539c450aeeda5d369ffe9`.
- State checks:
  - The checkout is the head SHA.
  - `origin/main` matches the SHA in my prompt and is an ancestor of HEAD (`git merge-base --is-ancestor`).
  - `scripts/lane-check.sh bug-fix`: `confirmed — claimed bug-fix, diff needs bug-fix`.
- The diff since `8f72f82` is what `07-implementer.md` describes. Outside `sdd/work/` it touches only:
  - `LineBreakPhase.cs`: the early `ContinuationJoinRewriter` run is removed.
  - `ContinuationJoinRewriter.cs`: the `joinsDeclarationHeads` parameter and field, the run split in `IsJoinedGap`, `StandsInConstructJudgedAsWritten`, and the unused `using` are removed, and the class remarks are restated.
  - `LineBreakInitializerRewriter.cs`: `IsJudgedAsWritten` is removed, and the file is identical to `main` again.
- No test changed. The spec and the formatter-architecture doc are untouched.
- The repair did not grow into a new surface or change the spec, so this is a delta audit.
- Against `main`, the production change now has two parts:
  - one `ContinuationJoinRewriter` run instead of two;
  - that run joins the declaration-head gaps (FMT-BREAK-056/057) after `LineBreakInitializerRewriter`, together with every other gap.

## Previous findings
| # | Status | Why |
|---|---|---|
| 1 | closed | The early run, the ancestor walk, and the copied construct set (`IsJudgedAsWritten`) are gone. `rg "IsJudgedAsWritten\|joinsDeclarationHeads\|StandsInConstruct"` finds nothing in `src`, `tests`, `sdd/specs`, or `documentation`. The FMT-BREAK-022 construct set is stated once, by `LineBreakInitializerRewriter`'s visit dispatch. HEAD is semantically identical to the probe in `06-auditor.md`: that probe forced `isEarlyHeadGap` to `false`, so the early run joined nothing, and `ContinuationJoinRewriter` does nothing except join gaps. Its evidence therefore carries over: formatter 8917/0, analyzer 13934/0, and byte-identical output on the ~45-shape corpus under LF and CRLF. `07-implementer.md` reports the same counts on the real change, plus architecture 282/0 and CLI 482/0. |
| 2 | closed | The remarks paragraph that gave false reasons for the early run is replaced. The new text says the rewriter runs after the initializer rewriter, so FMT-BREAK-022's constructs are judged as written, including a break in a gap this rewriter joins. It also says the rewriter runs before the list, property-layout, binary-operator, and chain rewriters and the conditional rewriter's second run. Both statements match `CreateRewriters` (positions 8, 10, 11, 16, 17, 18). The `IsJoinedGap` summary no longer mentions runs. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which line breaks the rewriters before the one join run can see in a head gap. Before the repair, head gaps outside the six constructs were joined first. Now every head gap stays until behind `AttachedPartLineStartRewriter`. | Every line read in the rewriters ahead of the join:<br>- `LineBreakBlockRewriter`: statement-to-statement gap (`HasLineBreakBetween`); accessor list via `ShouldNormalizeAccessorListBraces`, which checks auto-property and trivia, not lines.<br>- `TernaryLineBreakRewriter(true)`: returns before `IsMultiLine` when `_spreadsOnlyNestedConditionals`.<br>- `LineBreakInitializerRewriter`: `SpansMultipleLines` only in `LayOutDelimitedList` and in the property-clause and parenthesized-pattern visits (the six FMT-BREAK-022 constructs); the type-to-`(` gap of a positional pattern; separator and brace gaps. The object, implicit-object, `with`, anonymous-object, and non-complex collection-initializer visits spread unconditionally and read no span.<br>- `LineBreakAssignmentRewriter`: the `=` gap.<br>- `AttachedPartLineStartRewriter`: its own attached-part gaps.<br>- `LineBreakContainedBlockRewriter`, `DeclarationSemicolonLineBreakRewriter`: no line read. | FMT-BREAK-056: a construct FMT-BREAK-022 decides still counts the removed break; a list (FMT-BREAK-012) and a conditional (FMT-BREAK-018) are judged as the line they become. | **Agree.** Only the six FMT-BREAK-022 constructs read a span that can hold a head gap. Everything that FMT-BREAK-056 says must see the joined line runs after the join (`LineBreakListRewriter`, the second `TernaryLineBreakRewriter`, `PropertyLayoutLineBreakRewriter`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`). Checked with a fixture of head gaps in an object initializer, an anonymous object, a `with` initializer, a plain and a nested conditional, `N(Ov(out int⏎x6), 2)`, an array initializer, a pattern in `&&`, a lambda body, and an interpolation (`/tmp/aud10`). Each output matches what the head written on one line gives, and a second `scripts/format.sh` pass formatted 0 files. | Holds |
| Head gap not joined across a comment, directive, or disabled text | `WouldJoinAcrossUnjoinableTrivia`, unchanged, now in one run | FMT-BREAK-001, FMT-BREAK-056/057 | Unchanged from `06-auditor.md`. The tests for `/* */`, `//`, and `#pragma` in a gap inside a collection expression are unchanged and green (`07` focused run, 64/0). | Holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which constructs FMT-BREAK-022 judges on the lines they are written on | `LineBreakInitializerRewriter` visit dispatch only. `rg IsJudgedAsWritten` finds nothing. | One owner |
| Joining the declaration-head gaps (FMT-BREAK-056/057) | `JoinedGapUtilities.GetGap` states the gaps. `ContinuationJoinRewriter` is the one joiner, constructed once in `LineBreakPhase.CreateRewriters` (`rg "new ContinuationJoinRewriter"`). | One owner |
| "Spans several lines" | `LineBreakTriviaUtilities.SpansMultipleLines` | Unchanged |

## Assertion adequacy
_N/A — the repair changed no test. The tests assessed in `06-auditor.md` are byte-identical, and that assessment still holds. The 21 failing-before tests in `JoinedDeclarationInsideWrappedConstructTests` failed on `main`, which had the early run, so they also pin the one-run order: if a head join were moved back ahead of `LineBreakInitializerRewriter`, they would fail._

## Failure classes dismissed
- **FC-001, FC-002, FC-003.** The repair removes a guard and adds none. The remaining decision, which rewriters run before the join, is traced in *Guard scope*. Both sides of FMT-BREAK-022's condition are tested: inside a construct the head gap wraps the construct; outside a construct it does not (the `…StaysOnOneLine` tests).
- **FC-015, FC-016, FC-044.** The second statement of the construct set and the prediction of what another rewriter judges are deleted, so nothing remains that could drift.
- **FC-004, FC-005, FC-019 to FC-021.** The trivia guard is unchanged. Only the run that applies it moved, and it is the same predicate.
- **FC-006, FC-022 to FC-026, FC-029, FC-036, FC-018.** No token is rewritten, renamed, or re-resolved. The repair only reorders when existing joins happen.
- **FC-007, FC-008, FC-009, FC-030, FC-013.** The RH5305 tests are unchanged, and the analyzer project passes 13934/0 (`07`).
- **FC-010, FC-011, FC-012.** No loop is added. `AssertRuleResult` checks phase stability and a second pass. My `/tmp/aud10` fixture is stable on a second pass. No neighbouring rewriter undoes the join, because everything after it reads the joined line.
- **FC-014, FC-038 to FC-043.** No new rule. No unsupported shape is declared or touched.
- **FC-017, FC-032 to FC-035.** No test changed. The implementer's project results were gathered on the changed code `6ccf295`. Later commits touch only `sdd/work/`.
- **FC-027, FC-028.** The parents of a head gap outside the six constructs were covered by the `/tmp/aud10` fixture. The node-level parity test is unchanged and green.
- **FC-031.** The class remarks and the `IsJoinedGap` summary describe one run (previous #2). `rg` finds no other comment, spec, or architecture text that mentions a head-join run ahead of the block rewriter. The "runs it twice" text in `TernaryLineBreakRewriter.cs` describes that rewriter's own two runs, which still exist.
- **FC-037.** No text-only claim.

## Architecture findings
_None._ The structure that `06-auditor.md` reported has been removed.

## Hints
- The class remarks say an "initializer … written over several lines is decided as written". Of the initializers, only a complex element initializer is decided as written; the others are spread unconditionally. The wording comes from `main` ("a collection expression or an initializer"). It is not a finding: it is pre-existing and confined to a comment.

## Follow-up candidates
_None._
