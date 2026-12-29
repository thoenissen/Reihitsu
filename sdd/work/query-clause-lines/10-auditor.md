Role: auditor
Commit: 1a6cd7a1085fea81826d6c1e118f90fb8496db7c
Verdict: findings

## Scope

Full audit of `2c9067ff4694755edb8b75b6a9dbcd249e801226..1a6cd7a1085fea81826d6c1e118f90fb8496db7c`. `git ls-remote origin refs/heads/main` is 2c9067ff and is the merge base, so it is merged. The lane check confirms `behavior-change`. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

No behavioral defect was found. Both findings leave every output as it is.

What was executed, besides tracing (all scripts and fixtures outside the repository, on the Release build of the head):

- **Random documents.** 17,780 documents with clean results (6,366 of nesting depth 2 without and 6,425 with comments, directives, and blank lines in the gaps; 1,989 of depth 3 with them; 3,000 of depth 1), at maximum line lengths 150, 80, and 40. The queries stood in 26 kinds of expression, 16 kinds of statement, `$"`, `$@"`, and `$"""` strings, tuples, and `for` headers. Checked for each: every clause outside a string starts its line under its query's `from`; the `into` starts a line only behind a comment or a directive; tokens and comments are kept; a second pass changes nothing; the output equals that of the same input with a line break in front of every clause; CRLF equals LF (one in five); and each phase alone leaves the output as it is (width 150). 0 failures, 0 refusals. The depth-1 run reported 187 token differences, all from my check: a local function's `=>` becomes a block.
- **Against `main`.** A build of 2c9067ff formatted the same 2,146 random documents without a tuple or a `for` header, with a line break in front of every clause and each `into` joined: byte-identical to the head. So outside those two, the new layout is the layout `main` gives such a query.
- **Node-level entry point.** `FormatNodeInDocumentAsync` on random targets in documents with comments and directives. On 55,180 targets in unformatted documents: no token or comment lost, and no gap between two clauses in a string changed. On formatted documents some targets are not left as they are, so 36,000 targets were run on the head and on 2c9067ff with the same input: the 25,752 in documents without a tuple or a `for` header give identical results, and the others differ on 1,248, as 6B intends. The targets the head changes are query bodies, initializers, parts of a chain, and one `for` statement without a query whose joined header is longer than 150 characters (same on `main`); an earlier run also showed one conditional expression in a `for` header. A zero-width target, the omitted size in `new int[]`, throws a `NullReferenceException` in `FormatNodeInDocumentAsync` on both builds alike (34 targets of that run); no code fix was found to pass one, so it is recorded here and is no finding and no follow-up candidate.
- **Code fixes with kept parts.** LF and CRLF. RH5101 on a query in a tuple, with a blank line, and in a string; RH5102 on an argument and RH5308 on a branch whose query has only some clauses sharing a line: no line break written or lost between clauses, only the `into` joins. RH5101 offers no fix for the fixture's two calls with a `// c` between clauses, on `main` as on the head.
- **FC-013.** All 182 rules RH3xxx, RH5xxx, and RH6xxx on formatted output with queries in tuples, `for` headers, collections, switch sections, and strings: only RH3007 (every query) and RH5104 (a comment the input holds behind code).
- **Cost.** One query with 4,000 clauses on one line: 3.1 s, on `main` 2.8 s, start-up included; 400 continuations: 1.0 to 1.2 s, on `main` 0.9 to 1.0 s.
- `scripts/test.sh --no-build --project formatter` with the new classes and `ReihitsuFormatterNodeJoinedConstructTests`: 284 passed. No finding needed this run. No full suite was run.

Not executed: disabled text in the random documents (they hold comments and `#pragma` only), and disabled text in a `for` header, which no new test holds either; both were traced.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/QueryClauseLineBreakRewriter.cs`, `LiesInInterpolatedString`; read by `ContinuationJoinRewriter` and `ReihitsuFormatterHelpers.CaptureRootConstruct` | FC-015 | – | PR-introduced | The method's ancestor walk is a second copy of `StringInterpolationUtilities.IsInsideInterpolation` in `Reihitsu.Core`, whose summary states the same decision: "stands at any depth inside an interpolation of an interpolated string of any form". `Reihitsu.Formatter` already uses that class. `06-implementer.md` says "No earlier predicate for 'inside any interpolated string'", which is wrong, so nothing in the diff justifies the copy. No output differs. Members compared: a query, a continuation, an operand, or a statement in a hole, in a nested hole, and in a lambda's block in a hole — both answer true; the string itself and code next to it — both false; an `InterpolationSyntax` node itself — the copy answers true, the helper false. No caller was found that passes one. | Decide "inside a string" through `StringInterpolationUtilities.IsInsideInterpolation`, and keep in the formatter only what the helper cannot know: the root's fact. If the fact holds for the root, it holds for every node in it, so the helper's answer or the flag is enough. `CaptureRootConstruct` can ask the helper directly. |
| 2 | low | Summaries of `VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` in `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.cs` and `RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests.cs` | FC-031, FC-017 | – | PR-introduced | Both say "whether all or some of them share a line". Both fixtures hold one query with two clauses on one line, so "some" is never tested there. The RH5101 test of the same name covers it (`into y select y`), and the output is right: RH5102 keeps `from x in xs⏎where x > 0 select x` as written. RH5307 did not report an index list whose element is a query over two lines. | RH5102: add a query of which only some clauses share a line, or drop the words. RH5307: drop the words. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which gap starts a line (`GetClauseStarts`) | The first token of every member of `Clauses` and of `SelectOrGroup`, for every `QueryBodySyntax`, that of a continuation included | `QueryClauseContributor` (column), `QueryKeywordSpacingRule` (space) | Same clauses; neither includes the query's first `from`; the `into` belongs to `JoinedGap.QueryContinuation` | ok |
| Whether the gap already breaks (`AreSeparatedByEndOfLine`) | Trailing trivia of the token in front and leading trivia of the clause's first token | `EndLineInGap`, same two trivia lists | Same; a comment in either list gets the break behind it | ok |
| Space removed in front of the new break (`JoinedLineStarts.IsMarked`) | Tokens `JoinedConstructJoinRewriter` joined | `JoinedConstructUtilities.GetJoinedGaps`, which skips every gap with a comment, a directive, or disabled text | A marked token never takes the comment branch of `EndLineInGap`, so `edits[previousToken]` always exists | ok |
| `into` of a continuation (`GetGapInFrontOf`) | `IntoKeyword` whose parent is `QueryContinuationSyntax` | `GetQueryClause…`/`IsQueryKeywordGap`, which owns the `into` of a `join` clause and the gap behind the continuation's `into` | Disjoint | ok |
| Join of that `into` | `WouldJoinAcrossUnjoinableTrivia` over the whole gap, and the string | FMT-UNSUP-017, which leaves the gap supported | Agree; no refusal in any random document | ok |
| Inside a string | All ancestors up to the root, then the root's fact | `DescendantNodesAndSelf` not entering strings; `WidthWrapper.CollectBreakPoints` (FMT-BREAK-085) | Same span; root = string, root in a string, and string inside a context checked | ok; owner see finding 1 |
| Kept parts | Every gap, after each rewriter (`KeptParts.KeepAfterLineBreakRewriter`, unchanged) | FMT-PIPE-035 | A gap a tuple joined and the new rewriter breaks again is put back as written | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Line break between two clauses | `QueryClauseLineBreakRewriter`; the join in a tuple or a header stays `JoinedConstructUtilities.GetJoinedGaps` | one owner |
| Join of a continuation's `into` | `JoinedGapUtilities.GetGap` with `ContinuationJoinRewriter`; the other consumers of `GetGap` act on their own gaps, `ListElementInteriorJoinRewriter` leaves this one | one owner |
| Node inside an interpolated string | `StringInterpolationUtilities.IsInsideInterpolation` (`Reihitsu.Core`), `QueryClauseLineBreakRewriter.LiesInInterpolatedString` | two owners, finding 1 |
| Column and space of a clause | `QueryClauseContributor`, `QueryKeywordSpacingRule` | unchanged |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `QueryClauseLineTests`, `QueryClausePositionTests` | One clause per line in one pass, in every position, with trivia in its place | Any other text, LF or CRLF; a second pass or a single phase that changes it | `AssertRuleResult` | as strong as the guarantee |
| `QueryContinuationIntoTests` | The `into` joins, except across a comment, a directive, or disabled text | Exact text on both sides | same | ok |
| `QueryInInterpolatedStringTests` | Gaps in a string stay, except where a tuple or a header joins them | Exact text, C# 10 and latest, three string forms | same | ok |
| `QueryInJoinedConstructTests` | One clause per line in a tuple and a header, blank lines only next to trivia | Exact text; the phase check fails when the separator space stays | same | ok |
| `ReihitsuFormatterNodeJoinedConstructTests` (3 new) | The root's fact, also through a context and a lambda's block, and its other side | Exact document | `AssertFormatsTarget` | ok |
| `NestedQueriesOnOneLineCostAboutAsMuch…` | Cost comparable to the laid-out form | Ratio over the bound | `AssertCostComparableToControl` | ok |
| RH3004, RH5201, RH5302, RH5111 | Clauses kept in a string, one per line outside | Exact text after one fix, LF and CRLF | `VerifyCodeFixWithEndOfLine` | ok |
| RH5101 | The `into` joins in a kept part and nothing breaks | Exact text after each fix | `VerifyEachCodeFixWithEndOfLine` | ok |
| RH5102, RH5307 | No break written into a kept part | Exact text | `VerifyCodeFixWithEndOfLine` | summary claims more than the fixture, finding 2 |
| RH5303, RH5308 | same | same | same | ok |
| RH5401, RH5419 | Fix withheld, diagnostic stays | An offered fix | `VerifyNoCodeFixIsOffered` | ok |
| Existing tests with changed expected text | Their own rule, now around one clause per line | Exact text | unchanged helpers | ok; the row that lost its purpose became one in a string, and the rows on a nested query were kept with the new text |

**Visible output is decided.** Every changed expected value follows from an answer (1A to 6B, 7A to 11A), an example of the change doc, or an unchanged requirement: the stacked condition in a `for` header is FMT-BREAK-099's stacking, the braced switch sections are FMT-SWITCH-001, the withheld fixes are RH5401-004 and RH5419-004. No value is undecided, so there is no output question.

**Issue goals.** Where each clause starts and when clauses break: FMT-BREAK-104 to FMT-BREAK-106. How a width wrap affects the later clauses: superseded by 3A, as decision 7 of `00-lead.md` records for the PR. Tests per clause kind: `ClauseOfEachKindStartsItsOwnLine`.

**Special cases (check 11).** None: the guard for trivia in front of the `into` is the join's ordinary one, and declaring the shape was decided against (11A).

## Failure classes dismissed

- FC-001, FC-002, FC-003 — traced under *Guard scope*; both sides are tested, the width boundary at 40 and 41 characters.
- FC-004, FC-005, FC-019, FC-020, FC-021 — every cell of *Trivia in a gap* traced for both gaps, also in a tuple and a header; comments and `#pragma` also run in the random documents, disabled text covered by the new tests outside a `for` header. Nothing dropped or moved.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-036, FC-045 — the change edits only trivia between two tokens; it builds, removes, and renames no token and reads no type. Tokens are edited by identity, not looked up again.
- FC-007, FC-008, FC-009, FC-018 — no code fix is added or changed; the withheld fixes come from unchanged requirements.
- FC-010, FC-011, FC-012 — second passes and single phases change nothing in the random documents, CRLF included; the new rewriter runs once per phase run and only adds a break where none stands.
- FC-013 — run, see *Scope*. FC-014 — no new rule.
- FC-016, FC-027 — 85 positions of the skeptic and the random documents, nested queries included.
- FC-028 — the fact FMT-PIPE-024 names; `FormatNode` has none by its table, and only RH5401 and RH5419 call it, on whole members.
- FC-029 — no key/value layout.
- FC-030 — the changed results of the fixes are SHARED-FIX-007 and listed in the change doc.
- FC-032 — `scripts/apply-fix.sh` was rebuilt on this head before its results were used.
- FC-033, FC-034 — the tests use the issue's shape on one line and at width 80.
- FC-035 — `05-test-implementer.md` states the sources; the comparison with `main` above confirms the expected layout independently, tuples and headers excepted.
- FC-037 — no text-only claim. FC-038, FC-039, FC-041, FC-042, FC-043 — no shape is declared and the precheck changes only comments. FC-040 — retired.
- FC-044 — the rewriter reads line breaks and an annotation of the same phase, no later phase's result.
- FC-046 — cost run above; the ancestor walk per `into` runs only for a gap that still holds a line break.

## Architecture findings

Finding 1 is a private copy of a shared helper. Components: `QueryClauseLineBreakRewriter.LiesInInterpolatedString` and `StringInterpolationUtilities.IsInsideInterpolation`. Shared decision: whether a node stands, at any depth, inside an interpolated string. No input a caller reaches shows them disagreeing. Reusing the helper removes the copy within the files the run already changes.

## Hints

_None._

## Follow-up candidates

_None._
