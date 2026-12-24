# 00 — Lead: merge of `main` after publishing

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2291 |
| Slug | `2291-tabs-withhold-fixes` |
| Branch | `claude/awesome-edison-57fb91` |
| Pull request | thoenissen/Reihitsu#2454 (ready for review, CI green on bc0e8e3) |
| Lane | `behavior-change` |
| Run's note | `squad/notes/2026-12-24-2291-tabs-withhold-fixes.md` |

The maintainer asked in the chat: "fix conflicts". `main` moved from 2ad336e to e810b12 (five pull requests). Handled like a repair round.

## Maintainer answers

The answers of the run are in `sdd/changes/2026-12/tabs-withhold-fixes.md`, *Decisions*. The one that matters here: while a file holds a tab RH5601 reports, no code fix but RH5601's is offered in it, and the exception list is complete; a tab RH5601 does not report withholds nothing.

## Decisions taken

| # | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|
| 27 | Textual conflicts: four specs, two test files | Both sides are kept | The entries are independent | Nothing changes | _pending_ |
| 28 | `main` added RH5111-007 (e810b12), which withholds the RH5111 fix for some tabs in the code and keeps it for tabs that only indent lines | RH5111-007 is retired, and its check goes; SHARED-FIX-015 decides both sides | The change's own answer: no fix decides about a tab in the code, and the exception list is complete | The maintainer's answer gives exactly this output | _pending_ |
| 29 | `main`'s new tests expect a fix with a tab in the code: 19 cases of RH5111 and 2 of RH5308 (`02-test-implementer.md`) | They expect none; the RH5308 test of the other side is tagged by the requirement that decides now. A test for a tab in the code is added for the RH6025 fix | SHARED-FIX-015 | The maintainer's answer gives this output | _pending_ |
| 30 | `main` moved again to 59db1c6 (RH7303, partial members) while the first merge was worked in | Merged too (`03b-spec-author.md`); no tab statement in it. RH7303 and RH7310 get a tab test each, single fix and Fix All (`04b-test-implementer.md`), because their Fix All applies fixes without registering them | Not covered by a test today | SHARED-FIX-015 gives the output | 7763765 |
| 31 | Who repairs the three region tests that are red on `main` | This run. The output is the maintainer's answer to batch 4 of the RH7303 run, quoted in full in `sdd/work/rh7303-header-regions/00-lead.md` ("A as in 2464") | The maintainer, asked in the chat, answered "fix it" | The maintainer decided the output | _pending_ |
| 32 | Region repair: four rare shapes the answer does not name (a region wholly in the header, from the header into a member, and two that end between `}` and `;`) | Not counted, as on `main` at 59db1c6 | A pair with a directive inside an element does not count is the unchanged general sentence; the answer names one exception | `main`'s output stays; named in the PR | 8dfdfd8 |
| 33 | Region repair: the change doc of thoenissen/Reihitsu#2462 is edited although it is merged | Accepted | It is corrected to the answer its own run got before the merge, not to a later change | A document | 8dfdfd8 |
| 34 | Whole default test run on the final tree | Left to CI when no failure is expected; the focused runs, spec check, and audit stay. The PR's `Review notes` say so | The maintainer asked for it in the chat | A check, no output | _none_ |

## Follow-up candidates

_None._

## State

**`origin/main` is red at 59db1c6** (`build-and-test`, `selfhosting`, `cost`, `sonarcloud`), apart from this change: S1172 in `AnalysisCostVerifier.cs` (from thoenissen/Reihitsu#2458; fixed here in 44d0edf), and three tests about a region in a type's header (RH7308, RH7402, RH7405). SHARED-TYPEREGION-006 holds two contradicting statements since thoenissen/Reihitsu#2462 was merged in the middle of its repair. The maintainer answered the output in that run, "A as in 2464" (`sdd/work/rh7303-header-regions/00-lead.md` on `main`); no repair is on the remote. The maintainer decided in the chat that this run repairs it (decision 31): spec author (`10-spec-author.md`), test implementer (`11-test-implementer.md`), implementer (`12-implementer.md`), cleaner, spec checker, auditor. The spec check, the audit, and the validator of this change do not wait for it, except the validator and CI.

Order: conflict resolution (`01-spec-author.md`, `02-test-implementer.md`), then the merge commit; then the effects of the merge: spec author (`03-spec-author.md`), test implementer (`04-test-implementer.md`), implementer (`05-implementer.md`), cleaner (`06-cleaner.md`), spec checker (`07-spec-checker.md`), auditor (`08-auditor.md`), validator (`09-validator.md`). Then publish as `squad/lead.md` section 8 states, with the note updated and this folder deleted.
