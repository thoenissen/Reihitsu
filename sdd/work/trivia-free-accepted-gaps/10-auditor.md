Role: auditor
Commit: 7944a26e93b50af6eb4714fe9519d8597f0a248b
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against 8e821efd453930e13457a95f1b6db7bed22d33cb (audit 1), at full depth. Head 7944a26e93b50af6eb4714fe9519d8597f0a248b. `git ls-remote origin refs/heads/main` gives f9aa54edbd9afbd847415c168433c0e13981aa84, which is an ancestor of the head (merged at 95c34fc). The checkout is the head, and the working tree is clean. `scripts/lane-check.sh tooling` gives `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

The repair is what `06-test-implementer.md` and `07-implementer.md` describe, and nothing more:
- a6ab34f: `TriviaFreeCommandAcceptedGapTests` gets 4 fixture constants, 2 test methods with 8 rows, and a new class summary.
- 6281abd: in `TriviaFreeMeasurement.GetGapDifferences`, one more condition on the `break-missing` branch, plus its summary. Also the `TriviaFreeFileStatus.Passed`/`Differs` summaries, the `scripts/trivia-free.sh` header, one bullet pair in `scripts/README.md`, and one sentence in `sdd/policy.md`.

The scope did not grow. Nothing new is reached: no new surface, and no spec under `sdd/specs/` changed. The merge of `origin/main` touched no line of the run's changes. On the run's files, main changed only `TriviaFreeCommand.cs` (one unused `using` removed) and unrelated sections of `scripts/README.md` and `sdd/policy.md`.

Issue thoenissen/Reihitsu#2231 is open with no comments, and its three "Done when" items are still met. The README and the policy state the accepted gaps. The classification has tooling tests. The corpus run on 6281abd, the last compiled change, gives `TRIVIA-FREE: 10 / 1868 passed (0.5 %), 5553 accepted gaps`. The cleaner formatted 0 files after it.

Evidence I ran: `scripts/trivia-free.sh` on the head build over seven one-file probe corpora `/tmp/audit2-tf/H1`–`H7`. The report is in `/tmp/audit2-tf/out.txt`.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | A `break-missing` gap whose A side holds two or more line breaks is now accepted only when `IsBetweenStatementsArmsOrElements` holds (`TriviaFreeMeasurement.cs` 376–377). This is the same predicate, the only owner, that the `blank-missing` branch uses. Every listed member is now rejected and pinned by a test, under LF and CRLF: (a) G1, behind `[`, with exact counts for the two joined gaps without a blank line (`,`→`2` and `2`→`]`, both stay accepted); (b) G2, between arguments; (c) F4, in a member-access chain. The members that held still hold: G3 is pinned (accepted, 3 gaps), and the array-initializer member is shown by probe H6 (`break-missing in ArrayInitializerExpression`, accepted). Other members of the class, probed on the head: an object-initializer member (H3, rejected as `blank-missing in ObjectInitializerExpression`), a collection-initializer element (H1, accepted), and a blank line behind a trailing comma or an opening parenthesis (H2, H4, where the formatter removes the blank line, so the measurement never sees it). No member fails. |
| 2 | closed | The three texts now state the new pass condition: `TriviaFreeFileStatus.Passed`/`Differs`, the `scripts/trivia-free.sh` header (which also quotes the new line with `, <accepted> accepted gaps`), and the test class summary (both A lines and B's line, plus the blank-line restriction). |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `break-missing` gap accepted (changed) | The 3 line-length checks, unchanged. Plus `writtenGap.LineBreaks`, which is the `EndOfLineTrivia` count of the left token's trailing and the right token's leading trivia in A. This is the same span and the same count `GetGapKind` classifies by. A CRLF is one trivia. Comment lines are removed together with their line (`TriviaFreeCommentRemover.RemoveAt`), so 2 or more breaks always mean an authored blank line. At 2 or more, the guard adds `IsBetweenStatementsArmsOrElements(owner, leftChild, rightChild)`. | The `blank-missing` branch, which uses the same predicate on the same owner and children | Agree. A blank line in A is judged by the same position predicate whether B keeps one line break (`blank-missing`) or joins the gap (`break-missing`). The only remaining difference is the line-length check on the joined case, and the README states it ("each have at most 150 characters"). The boundary is tested on both sides: 1 break outside the positions is accepted (the existing wrap rows and G1's `2`→`]` gap); 2 breaks outside them are rejected (G1, G2, F4); 2 breaks inside them are accepted (G3, plus the existing `IndentNextToShortWrapSource`). | ok |
| `blank-missing` gap accepted | Unchanged since audit 1 | – | Unchanged. The hint about the gap's indentation stands. | ok |
| File passes | Unchanged. `WriteWithAcceptedGaps` reads the same `acceptedGaps` set, so a newly rejected gap keeps A's trivia and fails the file. | `GetGapDifferences` | Agree | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Blank-line position (which blank lines are accepted) | `rg -n "IsBetweenStatementsArmsOrElements" src` finds only `TriviaFreeMeasurement`: its declaration and its two call sites, one per branch. The predicate is reused, not copied. | one owner, ok |
| Line limit 150 | `TriviaFreeMeasurement.LineLimit` only (unchanged since audit 1) | ok |
| Statement of the rule | `scripts/README.md` 162–163 has the full rule. `sdd/policy.md` 32 has a summary that points to the README. `scripts/trivia-free.sh` 8–10 has a header summary that names the README. The `GetGapDifferences` summary and the test class summary describe the code. All of them now agree that a blank line, also one in a joined wrap, is accepted only between statements, arms, or elements. | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncDoesNotAcceptAJoinedBlankLineOutsideStatementsArmsAndCollectionElements` (G1, G2, F4 × LF/CRLF) | A joined blank line outside the accepted positions fails the file. It is listed as exactly one differing class. The file's other joined gaps keep their accepted count. | The old code passes the file, which falsifies `passed: 0 / 1` and the quotable line. A fix that puts the position check on every `break-missing` gap would count 1 accepted gap in G1, not 2, which falsifies the exact accepted section. A CRLF blank line counted as 4 trivia would not change the outcome, but the CRLF rows pin that the rule also holds there. | Exact `Contains` of the quotable line, plus exact equality of the first two lines of each section | adequate |
| `…ExecuteAsyncAcceptsAJoinedBlankLineBetweenCollectionElements` (G3 × LF/CRLF) | A joined blank line between collection-expression elements is accepted, and the file passes | A fix that rejects every `break-missing` gap with a blank line fails `passed: 1 / 1` and `3 accepted gaps` | same | adequate |

## Failure classes dismissed
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-046: the repair changes no formatter phase, code fix, analyzer, rewrite, or precheck. It adds one condition to the tooling classification of gaps between two formatter outputs, so the same reasons as in audit 1 hold, byte for byte. FC-044: the guard reads A's own trivia, not a predicted result.
- FC-001, FC-002, FC-016: closed by the repair (Guard scope; previous finding #1).
- FC-003: both sides of the new `LineBreaks < 2` boundary and of the position predicate are tested (Guard scope).
- FC-015: one owner (Policy ownership).
- FC-017: the assertions are exact sections and exact quotable lines, and CRLF is covered.
- FC-031: every changed summary, the script header, and the README and policy text describe the new code (previous finding #2).
- FC-032: the corpus run in `07-implementer.md` was made on 6281abd, the last compiled change. Later commits are handovers only.
- FC-033: the fixtures run through `ExecuteAsync`, the same path as the script, with CRLF rows.
- FC-034, FC-035: the fixtures are the auditor's G1, G2, F4, and G3 unchanged. The expected counts come from the audit-1 measurement on the unchanged command, and the rejected rows failed before the fix (`07-implementer.md`, `Failed: 6`).
- FC-037: no text-only claim is made.

## Architecture findings
_None._ The repair removed the divergence by reusing the one blank-line predicate in both branches. No second owner, no prediction, and no restated rule was added.

## Hints
- Audit 1's hint that the `ArrayInitializerExpression` member of `IsBetweenStatementsArmsOrElements` has no reachable input is superseded. Since the repair, it is reached through the `break-missing` branch (probe H6, accepted).
- These audit-1 hints stand unchanged: an indentation difference inside an accepted `blank-missing` gap would be hidden (I found no input); the A-line conditions of `break-missing` are pinned by no test; and an accepted `break-missing` gap hides B's spacing at that gap.
- Probe H7, a switch expression inside a multi-line expression-bodied method, reports `invalid output` (written file). This is because the formatter rewrites the expression body to a block body, so the tokens differ from F's. The README already documents this outcome ("an output that does not parse to F's tokens count as measured and not passed"), and the repair did not change it. It is not a finding. In a block body, a switch expression's arms were joined in no audit sample.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
