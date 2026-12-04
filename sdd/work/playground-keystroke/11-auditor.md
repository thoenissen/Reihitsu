Role: auditor
Commit: 20244a9186c1d0b76204bb28b71189ba57c859b2
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against 03037cf (audited in 06-auditor.md); head 20244a9, checked out, clean tree. `origin/main` and `git ls-remote origin refs/heads/main` are both 5b674b595f7ec09cf16f9014c274c255901e931e, an ancestor of the head. The repair diff is what 07 to 10 describe: one new data-driven test in `tests/Reihitsu.Playground.Test/InputBurstTests.cs` (+52), the `_isInputHighlightingDeferred` summary in `src/Reihitsu.Playground/Pages/Home.razor.cs` (+2/-2), the `<returns>` of `PlaygroundHighlighter.Highlight` (+4/-1), and `sdd/work/playground-keystroke/`. No spec, change doc, or other surface touched; scope did not grow. `scripts/lane-check.sh bug-fix`: confirmed. `scripts/verify-text-only.sh` PASS for the two production files is the implementer's result (08), consistent with the diff I read: both hunks are inside `///` comments.

Counterparts opened: `Home.OnInputChanged`, `Home.FormatInput`, `Home.ShouldRender`, `Home.HighlightInput`; `PlaygroundHighlighter.Highlight` body (both return paths); `PlaygroundMarkup.InputBurst`, `Settle`; `InputBurstTests` helpers `GetTypingOfTheEnd`, `GetSource`, `AssertCopyMatchesFreshPage`; PLAY-004, PLAY-011, PLAY-013, PLAY-014 in `sdd/specs/playground/playground.md`.

### Previous findings

| # | Status | Why |
|---|---|---|
| 1 | closed | `InputAfterAFormatPressedDuringABurstRemovesEveryMark` covers the after-Format side with 1, 2, 3 events before "Format", for both mark-setting messages (errors, unsupported). In one dispatcher work item it types the end of the source, clicks "Format" (asserting marks are set), dispatches one more `input` event with `source + " x"`, then settles. Traced against the code: for every count the first event starts the handling (`_isInputHighlightingDeferred` set, `Task.Yield` continuation queued behind the work item), `FormatInput` clears `_isInputHighlightPending`, the later event sets it again, and the loop serves it with `HighlightInput` (marks `[]`, `previous.IsMarked` true, so the full-render path). The mutation from 06 fails all six rows (07, scratch worktree), which matches my earlier scratch result. |

Hints 1 and 2 of 06-auditor.md are addressed: the `Highlight` contract that `ShouldRender` relies on is stated at the producer and holds on both return paths (each constructs a new `PlaygroundHighlighting`); the `_isInputHighlightingDeferred` summary now says the handled event's text is highlighted at once and only later events leave their highlighting to the handling, which matches `OnInputChanged`.

## Findings

_N/A — no finding in the repair delta._

## Guard scope

_N/A — the repair changes no predicate, guard, or exemption; the guards traced in 06-auditor.md are byte-identical (`git diff 03037cf 20244a9` touches only comments in production)._

## Policy ownership

_N/A — no policy changed; the owners recorded in 06-auditor.md are unchanged._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `InputBurstTests.InputAfterAFormatPressedDuringABurstRemovesEveryMark` (errors, unsupported × 1, 2, 3) | An input event that reaches the page after a "Format" pressed within a burst, before the deferred handling ends, is coloured once the page is done: no mark left, copy equal to a fresh page of the last text; output and message stay the Format's (PLAY-004, PLAY-011, PLAY-013, PLAY-014) | A `.playground-mark` left; copy `InnerHtml` differs from a fresh highlight of `source + " x"`; output not the source; message lines not the spec example's | `Format`, `InputBurst` with the click and the extra event in the callback, `Settle`, `AssertCopyMatchesFreshPage` (exact `InnerHtml`) | adequate. Not vacuous: it asserts marks before the burst and right after the click, so the final "no mark" can only come from the after-Format event. Mutation-checked (07). Expected values come from PLAY-006's second example and the PLAY-008 example, the same oracles as the existing burst tests |

## Visible output

The new test adds expected values only from unchanged requirements: the output is the input unchanged with the PLAY-006/PLAY-008 example messages (as in `FormatPressedDuringABurst…`), no mark after a change (PLAY-014), and the fresh-highlight copy (PLAY-011). No existing expected value and no rule page changed. Nothing is in question.

## Failure classes dismissed

Evidence of 06-auditor.md is reused for every class the repair does not move. For the delta:

- FC-001, FC-002, FC-004 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-044: the repair changes no compiled code.
- FC-003: the boundary the finding named now has both sides tested (before-Format in `FormatPressedDuringABurst…`, after-Format in the new test), at 1, 2, and 3 events.
- FC-017: see *Assertion adequacy*.
- FC-031: the two changed comments describe the current code (traced above); no other comment in the repair.
- FC-032: no production behavior changed after the cleaner's Release build on 35b46d7 (09); the only production change is documentation.
- FC-033: the extra event is dispatched in the same work item as the burst and the click, so it reaches the page before the deferred continuation; the harness self-test from round 0 still pins that.
- FC-034, FC-035: expected values from the spec, not from patched code.
- FC-037: the text-only claim for the production files rests on `scripts/verify-text-only.sh` (08), not on `grep`.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None_ beyond the three already in `00-lead.md`.
