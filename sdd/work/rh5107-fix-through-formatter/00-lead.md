# Lead — rh5107-fix-through-formatter

- Issue: thoenissen/Reihitsu#1758 — RH5107: the code fix lays out through the formatter instead of a hand-written text edit. `agent-filed` (goals are proposals). Labels: analyzer, maintenance. No comments, so no maintainer clarifications.
- Branch: `claude/stoic-albattani-zmphp4` (session-designated). Draft PR: thoenissen/Reihitsu#2255.
- Slug: `rh5107-fix-through-formatter`.

## Intake check

The goal is a property of the code fix's implementation (lay out through `ReihitsuFormatter`, no own column computation). Read on `main` at 268afcf: the provider still computes `anchorColumn` from the first parameter's position and replaces the comma's line prefix with spaces (`src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs:88-90`). The goal does not hold yet; the run goes on. Whether any input today gives a fix result that differs from whole-document formatting is not checked by a script here; the skeptic checks the premise.

## Lane

**Behavior change** (widened from bug fix, decision 1; issue's `Lane:` line agrees). Reason: an architecture defect in production code — an analyzer's code fix and the formatter's line-break phase own the same decision (`squad/findings.md`, *Architecture findings*); the intended result changes no visible output, so no change doc is expected. If the delegation changes a fix output, that is an output question and the lane widens to behavior change.

Roles: spec author (clarification only: RH5107-003/-004 describe the hand-written edit and the withheld class) → skeptic (premise check) → test implementer (reproduction / equivalence tests) → implementer → cleaner → spec checker → auditor → validator. Issue manager before publishing if there are follow-up candidates.

## Maintainer answers

- Batch 1, Q1 (shape, `01-spec-author.md` Q1, inputs a, b, c, d, h; aligned case and code inside a parameter unchanged): maintainer chose **A** — the fix lays out the whole parameter list through the formatter, as the RH5109 fix does; inputs a, b, c, d, h get the formatter's layout.
- Batch 2, escalation 10 (`03-skeptic.md` Output questions, input W: declare comment/directive/disabled text in a parameter list unsupported?): maintainer chose **A** — do not declare; the fix stays withheld locally (RH5107-004). Not a follow-up.
- Batch 1, Q2: maintainer chose **A** — a comment or directive anywhere in the parameter list withholds the fix (as RH5109 does); a comment right behind the comma stays withheld (RH5107-004).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | after batch 1 | Change doc and lane | Write a change doc; widen the lane to behavior change (adds skeptic on the spec diff and full spec-author pass) | RH5107-003's output changes for inputs a, b, c, d, h | Outputs decided by maintainer answers Q1/Q2 | |
| 2 | after batch 1 | Rule page | Leave `documentation/rules/RH5107.md` unchanged unless the spec author finds it states the changed output | Spec author's recommendation | Nothing on the page changes | |
| 3 | after batch 1 | Continue or fresh spec author | Fresh agent | First agent ~74k tokens, cache cold | — | |
| 4 | after 02-spec-author | Change-doc items 6–9 (one application fixes every comma; type/name line break joined; multi-line parameter moves as one piece; blank line before a comma removed) | Covered by answered pattern Q1-A | Q1-A's reason: the fix lays out the whole list as the formatter / RH5109 fix does — gives exactly one output for each | Decided by maintainer answer Q1 (pattern) | 920df59 |
| 5 | after 02-spec-author | Items 10–11 (comment starting the line after the comma, spec examples T/V, now withholds; comment/directive elsewhere in the list withholds) | Covered by answered pattern Q2-A | Q2-A: a comment or directive anywhere in the list withholds the fix | Decided by maintainer answer Q2 (pattern) | 920df59 |
| 6 | after 02-spec-author | Items 12–13 (tab before a line of a multi-line parameter withholds; syntax error in document withholds) | Not in question | Unchanged shared requirements SHARED-FIX-013 / SHARED-FIX-011 demand them; rare input class | Unchanged requirement demands the output | 920df59 |
| 7 | after 02-spec-author | Rule page How-to-fix text | Accept the change (overrides decision 2) | Old text described the removed comma-line edit and the old alignment rule | Text follows Q1-A | 920df59 |
| 8 | after 03-skeptic | Spec gaps 1–2 (part that cannot keep its lines, column-4 boundary; joins inside a part: attribute list, default value; `Uses` FMT-BREAK-016/061/062; change doc item 7 widened) | Route to spec author as amendment; covered by answered pattern Q1-A | Q1-A: list laid out as the RH5109 fix does — one output each | Decided by maintainer answer Q1 (pattern) | |
| 9 | after 03-skeptic | Provider check of its own for "never a single line" | Nothing to route; auditor to watch for a prediction of the line-break phase | Skeptic note 3 | Internal | |
| 10 | after 03-skeptic | Issue goal "no input differs from whole-document formatting" | Replace with "formatting the fixed document changes the layout of the parameter list no further"; PR states the departure | Original cannot hold under SHARED-FIX-006/013, FMT-PIPE-017/018 | Every such output is decided by unchanged shared requirements or Q1 | |
| 11 | after 03-skeptic | Fix All provider (BatchFixer merges overlapping whole-list edits) | Implementer follows the provider the other formatter-delegating list fixes use; test implementer covers a list with three or more reported commas under Fix All | Skeptic Fix All risk | Fix All output follows Q1-A | |
| 12 | after 06-implementer | Shared guard + parts composition now identical in RH5107 and RH5109 fixes | Follow-up, not in this run | Both call shared helpers (no private copy of a helper); merging touches RH5109, outside the issue; keeps the run small | Internal structure | 94662b8 |
| 13 | after 06-implementer | Quadratic Fix All cost in other formatter-delegating fixes without a cached guard | Follow-up candidate | Unchecked; other rules, outside the issue | Internal (cost) | — |
| 14 | after 09-auditor | Fix title "Move comma" now that the fix lays out the whole list | Leave unchanged; follow-up candidate carrying the output question | Still true (the comma moves); a title change is visible wording outside the issue's goal | Unchanged output | — |
| 15 | repair 1 | Formatter helper `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine` quadratic (pre-existing on main, newly exposed by the RH5107 fix) | Take in as adjacent fix | Defect the change newly depends on; 20+/11-; in the formatter the fix now delegates to; output unchanged; gets a formatter-level cost test | Output of all 9 call sites unchanged; cost only | 9f4bf73 |
| 16 | repair 1 | Formatter-level regression test for the cost (AGENTS.md: formatter fix gets a regression test) | Route to test implementer (fresh) | Only guard was the analyzer cost test | Internal | |
| 17 | repair 1 | Four other batch `ReplaceTokens` calls in the line-break phase may be O(n·k) | Follow-up candidate; issue manager spawned a second time for it (departure: run already filed its candidates) | Arose after the issue manager ran | Internal (cost) | |

## Follow-up candidates

- (refined by `03-skeptic.md`) RH5108 fix (and RH5105/RH5106 via `CollapseTokenGapCodeFixProviderBase`) collapses one gap and leaves later parameters unaligned vs the formatter; carries output question whether RH5108 lays out the whole list. Original: RH5105, RH5106, RH5108 fixes are hand-written text edits on the same parameter list (duplicate layout decision with the formatter); divergence unchecked — `01-spec-author.md`.
- Shared guard and `GetParts` of the RH5107 and RH5109 parameter-list fixes into one helper — `06-implementer.md`.
- Other formatter-delegating fixes with `DocumentOrderFixAllProvider` and an uncached per-construct guard may have quadratic Fix All cost when several diagnostics fall in one construct; unchecked — `06-implementer.md`.
- RH5107 code-fix title `RH5107Title` "Move comma" vs RH5109's "Normalize parameter layout" now that the fix lays out the whole list — output question for the maintainer — `09-auditor.md`.
- Four other batch `ReplaceTokens` calls in the line-break phase may have the same O(n·k) cost: `LineBreakTriviaUtilities.JoinGaps`, `LineBreakListRewriter`, `BinaryOperatorLineBreakRewriter`, `GenericConstraintLineBreakRewriter` — `14-implementer.md`.

## State

- Last step finished: spec author handed over `shape question` (01-spec-author.md, commit 04acb53).
- 02-spec-author: change doc written (920df59). Batch before the test implementer: every visible output change is covered by Q1/Q2 or an unchanged requirement — no stop unless the skeptic raises new ones.
- 03-skeptic: proceed (3068614).
- Escalation 10 answered A.
- 04-spec-author: amendment ef5bc71; change doc Accepted 3c747b9. No open output questions before the test implementer.
- Next (was: spec author amendment (decision 8) running; then accept change doc) → 05-test-implementer: tests written (0f586f3), 61 of 142 RH5107 tests fail on f82c82b for the spec's reasons; Fix All cost test holds the catalog's non-quadratic bound (old code ratio 75 vs 20). FC-022 string-literal defaults left to the auditor.
- 06-implementer: tests pass (94662b8); guard verdict cached per list (ConditionalWeakTable); DocumentOrderFixAllProvider.
- 07-cleaner: clean (977a7f7), Release build 0 warnings.
- 08-spec-checker: consistent (07011a4). Rule-page sentence length note not acted on (create-rule-doc conform).
- Merged origin/main (4 commits, no conflict); Release build green.
- Merged origin/main again (dbf08c7); build green; pushed 67cdd35.
- 09-auditor: pass, text cleanup (7179aed). **Audited SHA: 67cdd35.** Findings: (1) `MayOfferFix` summary → cleaner; (2) rule page How-to-fix first sentence (+ change doc item 14) → spec author. Prove with verify-text-only --base 67cdd35.
- 10-cleaner 872e77d, 11-spec-author 93e4e03: text-only proof vs 67cdd35 PASS.
- 13-issue-manager: filed #2265 (RH5108 whole list), #2266 (shared guard helper), #2267 (Fix All cost), #2268 (fix title) — aa35536.
- 12-validator: FAIL (35ce9fd) — cost test ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters ratio 20.56 > 20 (single fix, 400 vs 3200 params); later test projects not run.
- Repair round 1 (PR-introduced, same requirement FC-046): worklist = that failure → implementer (14). Then cleaner, spec checker, auditor (repair only), validator.
- 14-implementer: tests pass (9f4bf73); cause quadratic formatter helper, fixed there (decision 15).
- 15-test-implementer: 3 formatter cost tests (796658d), fail before fix, pass on head. 16-issue-manager: filed #2272 (aae31aa).
- 17-cleaner clean; 18-spec-checker consistent (fe15732).
- 19-auditor: pass, no findings (cbe3eaa). **Audited SHA: 014a765.**
- Next: validator (20) on final tree.
