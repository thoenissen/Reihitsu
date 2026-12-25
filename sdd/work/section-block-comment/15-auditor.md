Role: auditor
Commit: 614cedd924e0b74f13b1523abbbf24ffcebe6b1b
Verdict: findings

One finding, in the tests. The production change and FMT-BREAK-103 hold in every check.

## Scope

Full audit of `git diff origin/main`. Head 614cedd, base c0c1e29 (`git ls-remote` agrees, and it is the merge base). The diff is what the handovers describe; `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Run:

- `scripts/format.sh --force`, branch against `origin/main` (worktree, removed): 1800 fixtures from 30 gaps, 10 blocks, and 4 enclosing constructs, LF and CRLF; the 120 with `#region` in the gap are refused as unsupported on both (a region directive inside a member). 540 differ, exactly the 9 gaps in which no line break outside a comment's text stands in front of the brace and a comment spans lines. Each differs by one line break and in no other non-whitespace character. A second run changes nothing on either.
- `scripts/apply-fix.sh`: RH3202 with nested switches and `/** */` (fixed in one iteration, LF and CRLF), RH7501, RH5403, RH5104.
- Diagnostics on the new and the old output for RH5010, RH5025, RH5030, RH5103, RH5104, RH5204, RH5402, RH5403, RH5417, RH6009, RH7501: only RH5104 differs, as the change doc says.
- `SwitchSectionBlockBehindCommentTests`: 42 passed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionBlockBehindCommentTests.cs`, lines 710 to 831: `LaidOutBlockBehindAnEmptyStatementThatHoldsASectionBlockStays`, `BlockBehindAnEmptyStatementStaysWhenTheSwitchItHoldsIsLaidOut` (7 rows), `BlockBehindAnEmptyStatementOfASectionThatHoldsASectionBlockStays`, `SectionBlockIsPlacedInABlockThatStaysBehindAnEmptyStatement` | – (check 10) | – | undecided output | The expected values pin that the `{` of a block behind `;` stays on the line of the `;`, and nothing decides that. See below | See below |

**Finding 1, evidence.** All ten cases expect `; {`:

- Their tag, FMT-PIPE-004, asks only that a second run changes nothing. It does not say where the brace goes.
- FMT-BREAK-002 asks for the opening brace of every statement block on its own line. FMT-BREAK-006 leaves the statement next to an empty statement as written. `06-implementer.md` and `00-lead.md` (*Follow-up candidates*) record that the two disagree here. Maintainer answers 1A to 3A do not reach a block behind `;`.
- `main` gives no single answer to follow. Run on the branch, identical to `main`, first run and second run:

| Input | First run | Second run |
|---|---|---|
| `; { A(); }` | `{` on its own line | the same |
| `; { switch (y) { case 1: { A(); } break; } }` (pinned) | `; {` | `; {` |
| `; { if (x == 1) { A(); } }` | `; {` | `{` on its own line |
| `; { switch (y) { case 1: A(); break; } }` | `; {` | `{` on its own line |

Decision 8 keeps `main`'s output, which is right for the production code: it changes no undecided output. The tests go further and state that output as the expected one. `squad/maintainer.md` (*Ask unless an example decides it*) names a kept output that contradicts the main statement of an unchanged requirement as one the lead asks and does not decide.

**Finding 1, suggested change.** Either of these; no production change is needed:

- Ask it as an output question: does the `{` of a block behind `;` start its own line, or stay? If the answer is "stay", the tests keep their values and name the answer.
- Assert only what is decided. `FormatterTestsBase.AssertSecondPassIsStable` exists for this case ("a requirement leaves the exact output open but the result must still be a fixed point"). By the table in `07-test-implementer.md`, it still catches the regression of 159cbbc in the 9 cases that were red in the second run only. `LaidOutBlock…Stays` was red in the first run, so it would no longer guard anything. The inner brace of `SectionBlockIsPlacedIn…` is decided by FMT-BREAK-103 and is pinned by the other tests.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `VisitBlock`: does the section place the opening brace (`node.Parent is SwitchSectionSyntax` and first statement) | The original parent, read before the rewrite | `VisitSwitchSection`: `Statements[0] is BlockSyntax` | Same blocks. A block that is itself the formatting root is detached and has no parent, so its own visit still handles it (FMT-BREAK-002, node-level) | holds |
| Does the brace start its line (`EnsureTokenStartsLine`) | The previous token's trailing trivia and the brace's leading trivia; a line break in a comment's text does not count | The same helper for every other first statement, label, and section | Same helper, same boundary | holds |
| Closing brace and first content of the block | Unchanged (`HasLineBreakBetween`) | – | As on `main`; FMT-BREAK-103 excludes the closing brace | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Where a line starts outside a comment's text | `TokenGapNormalizer.StartLineOfToken` through `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`; reused, no copy | one owner |
| Placement of the opening brace of a section's block | `LineBreakBlockRewriter.VisitSwitchSection`; `LineBreakContainedBlockRewriter` has no section case. `SwitchCaseBraceRewriter.AddBraces` places only braces it inserts, registered in `switch-section-brace-layout-two-owners.md`; both give the same lines (`WrittenAndInsertedBlocksGetTheSameLines`) | holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The two spec examples, `BraceStartsTheLineBelow…`, `BraceBehindALineBreak…`, `BlankLineInFrontOfTheBrace…`, `SpacingOfTheComments…`, `LaidOutBlock…CommentTail…` | FMT-BREAK-103, both sides of its condition | Brace on the other line, or a changed comment or space | `AssertRuleResult`: exact text, LF and CRLF, second run, every phase alone | adequate |
| `CommentBehindTheLastLabel…`, `BlockIsPlacedWhateverItHolds…`, `BlocksOfNestedSwitches…`, `BraceInTheActiveBranch…`, `WrittenAndInsertedBlocks…` | The same across labels, contents, nesting, and `#if` | The same | the same | adequate |
| The four `; {` tests (10 cases) | Stated as stability | Any move of the outer brace, which no requirement forbids | the same | stronger than what is decided: finding 1 |
| RH3202 `VerifyFixPlacesSwitchSectionBlockBelowComment…` | The fix lays the block out as the formatter does | Brace behind the `*/` | `Verify`, LF and CRLF | adequate |

Check 10, the other changed expected values: answers 1A, 2A, 3A, and the recorded pattern of decision 3 decide the brace. FMT-SPACE-001, FMT-SPACE-046, and FMT-TAB-001 give exactly the spacing of decision 10. FMT-BLANK-008 decides the removed blank lines.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015: traced, tables above. FC-016: siblings are the other braces, which the change doc excludes and `line-start-token-behind-multi-line-comment-tail.md` holds.
- FC-004, FC-005, FC-019, FC-020, FC-021 (matrix *Trivia in a gap*): every cell covered: `#if` with and without disabled text and `#nullable` run here, `#pragma` pinned by a test row; `#region` in the gap is refused as unsupported. The edit inserts one line break and drops nothing.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-036, FC-045: no token, literal, name, or type is changed or read.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no fix changes; RH3202 converges in one iteration.
- FC-010, FC-012: second run and single phases stable. FC-011: no loop.
- FC-013, FC-014: diagnostics compared above.
- FC-026: the block is found again by annotation and the token by identity.
- FC-027 (matrix *Parents of the handled node*): only a switch section; nested sections, lambdas, interpolation holes, and top-level statements run.
- FC-028: RH3202 gives the formatter's lines. FC-029: no key/value layout.
- FC-031: the changed summaries and remarks describe the new code.
- FC-032: the focused tests ran on the audited tree. FC-033, FC-034: the issue's two inputs are pinned as written forms of the gap. FC-035: the brace's expected values come from the spec; finding 1 covers the ones taken from `main`.
- FC-037, FC-038 to FC-042, FC-044: no text-only claim, no declared shape, no modelled result.
- FC-046: a constant number of steps per section, as before.
- Matrices for removed tokens, documentation ownership, elastic trivia, last element, converted type, analyzer path, anchor columns, and ordering fixes: the change does none of these.

Checks 7, 8, 9, 11, and 12: nothing found. The new `NormalizeContainedBlock` overload has one caller and replaces no simpler option; no special case for a rare shape is added.

## Architecture findings

_None new._ Decision 9 covers the two owners of a block's opening brace, and the inputs of finding 1 are where they show.

## Hints

- Whether the `{` of `; { switch … }` moves depends on `VisitSwitchSection` always rebuilding the section through `NormalizeContainedBlock`. No comment in the code says so, so only the `; {` tests would show a later simplification breaking it.
- `squad/deferred/doc-comment-between-case-label-and-section-block.md` and the sighting of a section's block in `line-start-token-behind-multi-line-comment-tail.md` still describe settled cases as open. `00-lead.md` lists both as to be updated.

## Follow-up candidates

_None new._ The block behind `;` is in `00-lead.md` already (no damage, no corpus hit in `src/`; `thoenissen/Scruffy` not searched). If finding 1 is settled without a question, that entry has to carry the question and the table above.
