Role: auditor
Commit: 2ec4176f0887e94b12d09db54c2e04ab68118251
Verdict: pass

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside.

## Scope
- Head: 2ec4176f0887e94b12d09db54c2e04ab68118251, and the checkout is at that commit with a clean working tree.
- Base: `origin/main` is 9d2887a4c4f863071ac494aba78564f4571a0fbb. `git ls-remote` confirms it, and it is the merge base, so it is merged.
- Audit depth: a full audit of the whole diff against the base. The diff changes 6 production files under `src/Reihitsu.Core/` (150 deletions) and 3 test files under `tests/Reihitsu.Core.Test/`, plus this run's `sdd/work/` handovers. That matches 03-implementer and 02-test-implementer.
- No `src/` or `tests/` change since the cleaner's commit a15fa8c: `git diff a15fa8c HEAD -- src tests` is empty. Its build and focused test results therefore still hold for this tree (FC-032).
- `scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

Check 1, against the issue (thoenissen/Reihitsu#2220):
- **"The six members and the tests that exist only for them are gone."** Holds. All six are removed: `CountLineTerminators`, `GetLineIndentationTrivia`, `IsAdjacentToNonFormattableLine`, `SpanContainsComment`, `HasCommentDirectlyAbove`, and `OfLeadingTrivia`. Also removed are the 17 `HasCommentDirectlyAbove*` tests, the 2 `OfLeadingTrivia*` tests, and the dead helper `GetTokenAt`.
- **The members the run took in.** `FluentChain.HasPrefix` is an adjacent fix (00-lead, decision 3). It meets `findings.md`, *Scope*: one line in a component the run already changes, its test is rewritten, nothing visible is involved, and the lane check admits it.
- **The issue's "keep a test that pins behavior production relies on".** Addressed:
  - The new `EndsWithLineBreak` tests carry the live-helper facts that only the removed tests reached.
  - Both `OfLeadingTrivia` assertions are still pinned through the same `AnalyzeTriviaList` path, by `BetweenBlankLineCountReturnsZeroForCommentOnlyGap` and `OfTriviaRangeBlankLineCountReturnsOneForOneBlankLine` (I checked both).
  - The 9 `HasPrefix` boundary rows now assert `FirstInvokedLinkIndex` exactly.
- **"A search for each name finds nothing."** Holds as a whole-word search, the form decision 5 adjusts it to. I ran `rg -nw "HasPrefix|HasCommentDirectlyAbove|OfLeadingTrivia|CountLineTerminators|GetLineIndentationTrivia|IsAdjacentToNonFormattableLine|SpanContainsComment|GetTokenAt" . -g '!sdd/work/**' -g '!binaries/**'` and it finds nothing (exit 1).
  - `binaries/` holds the shipped prebuilt DLLs, which carry their own `Reihitsu.Core.dll`. `/bump-version` rebuilds them, so they are not a caller of the source.
- **"`scripts/test.sh` passes."** Left to the validator.
- **The optional architecture test.** Explicitly out of scope (decision 2), and recorded as a follow-up candidate.

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption; it only deletes unreferenced members._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Prefix exemption for the first invoked link (SHARED-CHAIN-005) | `FluentChain.IsRootLineShortOfFirstInvokedLink` (`FirstInvokedLinkIndex <= 0`); consumed by `ChainLineBreakRewriter.cs:128` and `RH5201MethodChainsShouldBeAlignedAnalyzer.cs:102` | One owner. The removal deletes a second, unused statement of the boundary (`HasPrefix`, `> 0`). |
| "Comment directly above a token" | `rg -i "directly ?above\|CommentAbove" src` finds no other production predicate. The rule pages' "comment directly above" behavior is implemented in `BlankLineCodeFixUtilities`, which never called the removed method | No owner is lost; the removed method was unused. |
| Line-terminator counting / indentation extraction / directive adjacency / comment-in-span | The live owners stay unchanged: `LineEndingUtilities.GetLineTerminatorLength` / `IsLineTerminator`, `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices`, and `SyntaxNodeUtilities.SpanContainsCommentOrDirective` | One owner each; no private copy appears. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SyntaxTriviaUtilitiesTests.EndsWithLineBreakRecognizesTriviaThatCarryTheirLineBreak` (8 rows) | `EndsWithLineBreak` is true only for `///` and directive trivia whose own text ends in a terminator (`\n`, `\r\n`, lone `\r`), false at EOF without a terminator, and false for `//` and `/** */` | Any row flipping, e.g. a lone `\r` not recognized, or `/** */` with a following `\n` counted | `GetFirstTrivia` (first trivia of the kind, descending into structured trivia); exact boolean | adequate |
| `SyntaxTriviaUtilitiesTests.EndsWithLineBreakReturnsFalseForEmptyDocumentationCommentTrivia` | An empty `///` trivia yields false without throwing | An exception from indexing empty text, or `true` | Direct call | adequate |
| `FluentChainTests.FirstInvokedLinkIndexMatchesThePrefixExemption` (9 rows) | Exact first-invoked index, 1 for the prefix rows and 0 otherwise; this pins the `<= 0` boundary that `IsRootLineShortOfFirstInvokedLink` reads | Any off-by-one in `Collect`'s index | `CreateChain`; exact `int` equality | adequate, and stronger than the removed boolean |
| `FluentChainTests.CreateSplitsPrefixAndChainPart` | Index 1 and prefix links | Index other than 1 | `CreateChain` | adequate: the dropped `HasPrefix` assertion was implied by `AreEqual(1, …)` |
| `FluentChainTests.CreateReportsCallLessChain` | Call-less chain has index -1 | Index other than -1 | `CreateChain` | adequate |

## Failure classes dismissed
- FC-031 — No changed method remains; the diff deletes only. No `<see cref>` or prose in `src/`, `sdd/specs/`, `sdd/changes/`, or `documentation/` names a removed member. The class summaries of the six files do not describe a removed member: I checked `RegionDirectiveBlankLineUtilities`, `LineEndingUtilities`, `FluentChain`'s prefix paragraph (it still holds through `IsPrefixLink` / `IsCallLess`), `SyntaxNodeUtilities`, `SyntaxTriviaUtilities`, and `TokenGapAnalysis`. The new and changed test summaries describe their rows.
- FC-036 — The removal analogue of a rename reaching `nameof`, reflection, or strings. The whole-word search over the repository is empty, `binaries/` and `sdd/work/` aside.
- FC-032 — No code change after the cleaner's build and test commit (a15fa8c).
- FC-035 — The expected values come from facts the skeptic listed from the removed tests, and they were run against the unchanged production code (02-test-implementer). No patched copy was involved.
- FC-017 — See *Assertion adequacy*.
- FC-037 — No text-only claim is made, so the class does not apply.
- FC-001, FC-002, FC-003, FC-005, FC-044 — No guard is added or changed.
- FC-015, FC-016 — No policy gains an owner; see *Policy ownership*.
- FC-004, FC-019, FC-020, FC-021 — Trivia and directives: no edit, join, or move logic changes.
- FC-006, FC-022 to FC-029, FC-045 — Rewrites and semantics: no rewrite, analyzer, or formatter logic changes. The removed members had no caller, so no runtime path changes.
- FC-007 to FC-009, FC-018, FC-030 — No code fix changes.
- FC-010 to FC-014 — No formatter phase or analyzer changes.
- FC-038 to FC-043 — No unsupported-shape logic changes.
- FC-046 — No new code runs on the analyzer path.
- FC-033, FC-034 — No bug reproduction applies, because this is a removal of dead code.
- Class matrices — Every matrix targets a rewrite, guard, or phase. None exists in this diff.

Check 10, visible output: no test of a visible surface and no rule page is added or changed, so nothing is undecided.

Check 11, special cases: nothing is added, so no special case is added.

## Architecture findings
_None._

## Hints
- `EndsWithLineBreakRecognizesTriviaThatCarryTheirLineBreak`'s summary says a directive carries its line break "under every line terminator, including a lone carriage return", but the directive rows use only `\n` and EOF.
  - The statement is true of the code: `EndsWithLineTerminator` uses `IsLineTerminator`, which accepts all five terminators.
  - So this is no finding. A lone-`\r` directive row would make the rows match the summary word for word.
- The disabled-text branch of `EndsWithLineBreak` (`IsDirectiveOrDisabledTextTrivia`) has no direct row. None of the removed tests covered it either, so the removal loses no coverage. This is an observation, not a gap the run causes.

## Follow-up candidates
_None new._ The candidates in 00-lead stand as recorded: the architecture test for dead `Reihitsu.Core` members (tooling, not filtered), and the removal of `FluentChain.AttachedParts` / `FluentChainAttachedPart` / `FluentChainAttachedPartKind`. The second is a cleanup of unused code with no defect, and it touches `sdd/specs/shared/fluent-chain-layout.md` code owners (05-spec-checker). Under `findings.md`, *Architecture findings*, the lead may prefer the deferred register over an issue for it.

No memory notes were used; nothing in this handover comes from memory.
