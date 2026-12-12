Role: spec checker
Commit: c285b78
Verdict: findings

Intake note: the prompt carried no intended fix or hoped-for verdict; nothing to ignore.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 (format) | `sdd/asking-the-maintainer.md`, *Output questions*, lines 40-42 | The routing paragraph for surfaces that are not code sits between item 4 and item 5, so it splits the numbered list. Item 5 (*Why*) then starts a second list, and the paragraph reads as if it follows *After* only. Minor: move it after item 5 (before "No requirement IDs...") so the five items stay one list. | implementer |

## Checked
1. Change doc: ok. None required; process text only and no spec or visible surface changes. No change doc in the diff.
2. Specs match diff: ok. `sdd/specs/` is untouched. The five repeats of the C#-only rule (`spec-author.md` x3, `skeptic.md`, `sdd/README.md`, `change.md`) and the two `follow-up-issue.md` forms now point at the owner; the anchor `#surfaces-that-are-not-code` exists. The remaining `csharp` mentions (spec examples, spec-bug skeletons, release notes) are not output questions. Format only: finding 1.
3. IDs: ok. No requirement added, changed, or retired; `requirement-ids.txt` untouched.
4. Code owners: ok. No spec header touched.
5. User documentation: ok. No rule page affected.
6. Open questions: ok. None in the run; the lead's 00-lead.md records the three decisions and no follow-up candidates.
7. Requirements covered: ok, not applicable. The diff does not touch `sdd/specs/`; the implementer's `scripts/test.sh --project architecture` result is `Passed! - Failed: 0, Passed: 295`.
8. Test tags: ok, not applicable. No test added.
9. Nothing left behind: ok. Only `sdd/work/output-question-non-code/` is present; the lead deletes it before publishing.
