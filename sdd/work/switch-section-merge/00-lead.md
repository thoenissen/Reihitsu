# Lead state — switch-section-merge

- Issue thoenissen/Reihitsu#2554, PR thoenissen/Reihitsu#2556 (ready, open), branch `claude/happy-hopper-7falnc`, lane `behavior-change`
- Record of the run: `squad/notes/2026-12-30-switch-section-directive-reach.md`; requirement FMT-SWITCH-010; change doc `sdd/changes/2026-12/switch-section-directive-reach.md`
- The maintainer asked in the chat to fix the merge conflicts with `main` (d518e0a). Nothing else changes.

## Facts

- Textual conflict: `ControlFlowBraceTransform.cs`, two hunks.
- `main` (90b2b75) moved the decision of FMT-STRUCT-003 to `Reihitsu.Core` (`SyntaxTriviaUtilities.CouldBracesChangeAnotherBuild`, `StartsConditionalGroup`) and deleted `ReihitsuFormatterHelpers.StartsConditionalGroup`, which `BlockWrapTriviaUtilities` on this branch calls.
- This branch had moved the same decision to `BlockWrapTriviaUtilities`.

## Maintainer answers

None needed.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Merge | Two owners of one decision after the merge | `Reihitsu.Core` owns it, as on `main`; the switch phase uses that owner, and this branch's copy goes | `main`'s owner also serves the brace code fixes; two copies would drift | The outputs of both sides stay as their specs and tests state | cf9522d |
| 2 | Merge | Audit after the merge | Yes, of the resolution only, then a full validator run | The merge changes code both sides changed | - | - |
| 3 | Merge | `CanBeContinuedBehindIfDirective` is a new public member of `Reihitsu.Core` without a direct test | Accepted | The tests of `CouldBracesChangeAnotherBuild` and of the switch sections pin it (coverage first) | Internal | cf9522d |
| 4 | Merge | Separate cleaner spawn | Skipped | `scripts/format.sh` changed none of the changed files; the validator builds Release and reports warnings | - | - |

## State

Merged (cf9522d). Next: auditor (resolution only) and validator, in parallel in separate trees; then delete this folder, update the PR text, push.
