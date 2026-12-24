Role: spec checker
Commit: 3d92d99
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was handed to me.

The two findings of `14-spec-checker.md` are resolved: PLAY-017 states which line of notes is current (tap or click, return, new notes, new tick), PLAY-025 states the name `Cognitive complexity`, the fourth batch is recorded in `00-lead.md` and in the change doc's `Decisions`, and both agree with `PlaygroundComplexityMargin`. Finding 1 below is new and low.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | PLAY-017, third paragraph; change doc, keyboard table; `15-spec-author.md`, Internal choices | PLAY-017 sends the current line to the first one when the margin appears or `"Format" gives it new notes`, and says `Otherwise ... MUST stay the same`. The page starts at the first line after every "Format" (`FormatInput` drops `_complexity`, which is the margin's `@key`), and the change doc's table says the same without "new". With an unchanged input the notes are equal, so a reader can take them as not new and expect the line to stay; `16-test-implementer.md` left the case unpinned for that reason. The first paragraph ("the next "Format" MUST replace them") supports the built reading, so only the wording is loose: say that every "Format" starts at the first line. | spec author |

## Checked
1. Change doc exactly when required: ok. `Accepted`; the new keyboard rows and the margin's name each have their answer under `Decisions`.
2. Specs match the diff: finding 1. No production file changed since 035b25e.
3. IDs: ok. No ID added, changed, or removed since 035b25e.
4. Code owners: ok. No spec header and no production type changed since 035b25e.
5. User documentation: ok. No rule page or guide changed or affected.
6. Open questions: ok. The fourth batch is answered; `15` and `16` raise no output question or follow-up candidate.
7. Requirements covered and consistent: ok. Not rerun; `17-cleaner.md` on this tree (only its handover was committed after e953437): `--project architecture --no-build`: 368 passed, 0 failed. The new sentences of PLAY-017 and PLAY-025 are covered by tagged tests.
8. Test tags: ok. The five new test methods carry the requirement that `16-test-implementer.md` lists; PLAY-017 and PLAY-025, named under `Examples for the tests`, are both tagged.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.
