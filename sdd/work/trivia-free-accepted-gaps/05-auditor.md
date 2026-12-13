Role: auditor
Commit: 8e821efd453930e13457a95f1b6db7bed22d33cb
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 8e821efd453930e13457a95f1b6db7bed22d33cb. `origin/main` and `git ls-remote origin refs/heads/main` both give 94398a0c98130414983bda2e48042e56ade4015b, which is also the merge base, so main is merged. The checkout is the head, and the working tree is clean. The diff is what the handovers describe: `src/Reihitsu.Tooling/TriviaFree{Measurement,Command,FileResult,GapDifference}.cs`, two tooling test files, `scripts/README.md`, `sdd/policy.md`, and the handovers. `scripts/lane-check.sh tooling` gives `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Issue: thoenissen/Reihitsu#2231 (`agent-filed`, no comments). Its three "Done when" items are addressed: the README and policy text, the classification with tooling tests, and the run on the default corpora (`02-implementer.md`, `TRIVIA-FREE: 10 / 1865 passed (0.5 %), 5523 accepted gaps`).

Evidence I ran: `scripts/trivia-free.sh` on two temporary corpora under `/tmp/audit-tf/` (`corpus/F1–F5.cs`, `c2/G1–G4.cs`) on the head build. Reports are in `/tmp/audit-tf/out.txt` and `/tmp/audit-tf/out2.txt`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Tooling/TriviaFreeMeasurement.cs` 369–376 (the `isAccepted` switch), against `scripts/README.md` 160 and `sdd/policy.md` 32 | FC-001, FC-002, FC-016, FC-003 | – | PR-introduced | **Problem.** A `break-missing` gap is accepted on line length alone. Its A side can also hold a blank line (two or more line breaks in A, none in B). Such a blank line is accepted wherever it stands, without the position check that `IsBetweenStatementsArmsOrElements` applies to `blank-missing` gaps. The README states the opposite: "A blank line anywhere else — … behind an opening bracket — is not accepted". The policy calls the accepted case "an authored wrap". **Failing members (constructed and measured), each reported `passed: 1/1` with the gap under `accepted gap classes`:** (a) behind the opening bracket of a collection expression, `int[] a = [`, blank line, `1,`, `2`, `];` (G1, `break-missing in CollectionExpression`). This is exactly the case the README names as not accepted. (b) between two arguments, `Foo(a,`, blank line, `b);` (G2, `break-missing in ArgumentList`). (c) inside a member-access chain, `var a = b`, `.C()`, blank line, `.D();` (F4, `break-missing in SimpleMemberAccessExpression`). **Members that hold:** a blank line between two elements of a collection expression (G3) or of an array initializer (F3) is accepted, which the README's blank-line rule also accepts. A blank line inside a binary expression (G4) never reaches the measurement because the formatter removes it. Between statements and between switch-expression arms, B always has a line break, so no `break-missing` occurs there. **Tests:** no test covers a `break-missing` gap that holds a blank line, on either side. `IndentNextToShortWrapSource` holds one (between two array-initializer elements), but on the accepted side only. | Make the code and the README say the same thing. Either accept a `break-missing` gap whose A side holds more than one line break only when the blank line would itself be accepted (`IsBetweenStatementsArmsOrElements`), with tests for G1/G2 (rejected) and G3 (accepted). Or keep the literal reading of the issue ("every `break-missing` within the limit") and correct the README, the policy summary, and the test class summary to say that a blank line in a gap B joins is accepted wherever it stands. The lead decides which (tooling, nothing visible in question). |
| 2 | low | `src/Reihitsu.Tooling/Enumerations/TriviaFreeFileStatus.cs` 39–46 (`Passed`, `Differs`); `scripts/trivia-free.sh` 6–10 (header comment); `tests/Reihitsu.Tooling.Test/Unit/TriviaFreeCommandAcceptedGapTests.cs` 11–15 (class summary) | FC-031 | – | PR-introduced | **Problem.** These comments still describe the behavior before this change. `Passed` reads "gives the same text", and `Differs` reads "gives a different text", but a passed file can now differ in its accepted gaps. The script header still says the file passes "when A and B are the same text" and quotes the old `TRIVIA-FREE: <passed> / <measured> passed (<rate> %)` line without `, <G> accepted gaps`. The test class summary states the `break-missing` condition as B's line only, while the code also checks both A lines. **Why text cleanup:** all of it is XML documentation, a Bash comment, or a test summary, so none of it reaches compiled behavior. | Update the three texts to the new pass condition and quotable line. If #1 changes the rule, word them to match. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `break-missing` gap accepted | A's line at `written[index-1].Span.End`, A's line at `written[index].SpanStart`, and B's line at `triviaFree[index].SpanStart`, each `TextLine.Span.Length <= 150`. It does not inspect how many line breaks A's gap holds. | `IsBetweenStatementsArmsOrElements`, which decides an authored blank line for `blank-missing` gaps | Disagree. A blank line in a gap B joins bypasses the blank-line predicate (G1, G2, F4). | Finding #1 |
| `blank-missing` gap accepted | Owner kind plus left/right child: `Block` with two statement children, or a comma left child with an arm/element right child in `SwitchExpression`, `CollectionExpression`, `CollectionInitializerExpression`, or `ArrayInitializerExpression`. It does not inspect the width (indentation) of the gap. | `WriteWithAcceptedGaps`, which replaces the whole gap (line breaks and indentation) with B's trivia | The two cover different spans: an indentation difference inside an accepted `blank-missing` gap would be hidden. I found no input: the column of a statement, arm, or element follows its opener, whose own gap would differ first (F2 shows this). | Hint |
| File passes | `isEqual` (A with B's trivia in the accepted gaps equals B after `Normalize`) and every difference accepted | `GetGapDifferences` classification | Agree. The indices line up (`acceptedGaps` holds the right-token index, and `WriteWithAcceptedGaps` tests `index + 1`), and the gap before the end-of-file token is excluded in both. | ok |
| Line ending in the limit | `TextLine.Span` (excludes the line break) | none | The 150 LF row would catch a count that included the line break. | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Line limit 150 | `rg -n -i "maximumLineLength\|LineLimit\|MaxLineLength\|lineLength"` and `rg -n "\b150\b" src sdd/specs` found only `TriviaFreeMeasurement.LineLimit`. The `*LineLimit*` analyzer names are RH2008/RH2111 line counts, which are unrelated. | one owner, ok |
| Accepted-gap classification | `TriviaFreeMeasurement.GetGapDifferences`, which sets `TriviaFreeGapDifference.IsAccepted`. `TriviaFreeCommand` only reads `IsAccepted`. | one owner, ok |
| Statement of the rule | `scripts/README.md` 157–162 (full) and `sdd/policy.md` 32 (summary, which points to the README). Both agree on the two kinds, but both are contradicted by the code for blank lines in a joined gap. | Finding #1 |
| Pass condition / quotable line wording | `scripts/README.md`, `sdd/policy.md`, `TriviaFreeMeasurement` class summary (updated); `TriviaFreeFileStatus.Passed`/`Differs` and the `scripts/trivia-free.sh` header (not updated) | Finding #2 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredBlankLineBetweenStatementsArmsOrCollectionElements` (8 rows) | A blank line between statements, arms, or collection elements is accepted, the file passes, and no differing class is listed (LF and CRLF) | A non-empty differing section, which is asserted by exact equality with `differing gap classes: 0`; a wrong class name; a rate other than 100 % | `GetSection`/`GetFirstLines` over `ExecuteAsync` output | adequate |
| `…DoesNotAcceptAnAuthoredBlankLineOutsideStatementsArmsAndCollectionElements` (3 rows) | A `blank-missing` gap outside those positions fails the file | An accepted section that is not exactly `accepted gap classes: 0` | same | adequate for `blank-missing`. Not covered: the same positions when B joins the gap (`break-missing` with a blank line), see #1 |
| `…CountsEveryAcceptedGap` | `<G>` counts occurrences | `1 accepted gaps` | same | adequate |
| `…FailsAFileWithAnAcceptedGapAndADifferingGap` | A mixed file fails, and each class appears in its own list | A class in the wrong list, or a dropped count | same | adequate |
| `…AcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` (97/150/150 CRLF/151/151 CRLF/187) | B-line boundary at 150 inclusive, line ending excluded | Off-by-one (`<`), or the line ending counted (caught by the 150 LF row) | same | adequate for B's line. The A-line conditions are pinned on neither side (see Hints). |
| `…AcceptsNoGapOfAnotherKindForFittingTheLimit` | Only `break-missing` is accepted for line length | An `indent` gap in the accepted list | same | adequate |
| `…SumsTheAcceptedGapsOverAllCorpora` | `<G>` sums over corpora | Last-corpus-only or per-corpus output | exact `Contains` of the full quotable line | adequate |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncReportsADifferingGapWithItsKindFileAndExample` (changed) | A non-accepted gap is reported with class, file, and example | Missing class or example | `Contains` | adequate. The source moved to a field gap, which stays non-accepted. |

## Failure classes dismissed
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-045: the diff changes no formatter phase, code fix, analyzer, rewrite, or precheck. It only reclassifies gaps that the tooling already measured between two formatter outputs. The *Matrices for every change* apply to code fixes, formatter phases, and analyzer rules, so none applies here.
- FC-046: tooling, not the analyzer path. `WriteWithAcceptedGaps` and the classification are linear in the number of tokens.
- FC-015: one owner per policy (table above).
- FC-017: the report assertions are exact lines or exact sections. CRLF is covered.
- FC-032: the corpus run in `02-implementer.md` was made on 85dc1be, after the last compiled change. The cleaner changed no file.
- FC-033: the fixtures run through the same `ExecuteAsync` path as the script. CRLF rows exist where line length matters.
- FC-034: no reported shape to reproduce (no bug premise).
- FC-035: the expected values come from the issue's decided output and from fixture checks on the unchanged command, not from a patched copy.
- FC-037: no text-only claim is made.
- FC-001, FC-002, FC-003, FC-016: reach the change; see #1. FC-031: see #2.

## Architecture findings
_None._ #1 is a guard-scope mismatch between two branches of one switch in one method. It is not two components owning one decision, a prediction, or a rule stated twice in separate owners.

## Hints
- An accepted `blank-missing` gap is accepted whatever its indentation, and `WriteWithAcceptedGaps` substitutes the whole gap. An indentation difference in the same gap would therefore be hidden. I found no input, because the column follows an opener whose own gap would differ (see Guard scope).
- The A-line conditions of `break-missing` acceptance cannot be distinguished by any known input. The test implementer found none, and in my F/G samples B's joined line was never shorter than either A line. The condition follows the issue's wording, and no test pins it.
- The `ArrayInitializerExpression` member of `IsBetweenStatementsArmsOrElements` has no reachable input today. B puts array-initializer elements on one line (F3: `new[] {1, 2 }`), so an authored blank line there arrives as `break-missing`.
- `indent` gaps that only follow from an accepted wrap still fail the file. This is what the README states ("a file with any other differing gap fails"). F1 and F2 showed no such case for a lambda block or a switch expression argument.
- An accepted `break-missing` gap also hides any B-side spacing defect at that gap. F3 passes although B writes `new[] {1, 2 }`. This is inherent to the issue's rule; the spacing itself is already a follow-up candidate in `00-lead.md`.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
