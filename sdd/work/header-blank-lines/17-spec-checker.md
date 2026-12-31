Role: spec checker
Commit: 5fc47293
Verdict: findings

Check after repair round 1. The prompt carried no intended fix or hoped-for verdict. Diff checked against `origin/main`, the repair against `83c41619`, `sdd/work/` excluded.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/shared/header-blank-lines.md`, SHARED-HEADER-006 | Decision 14 is not written down, and the text reads the other way. For `using System;` / `where` / `async` / `: x` / `class C;` the compiler places CS1031 at (1,14), directly behind the `;` (`compile-fixture.sh`), so "in the gap behind it" by position, where the rule MUST NOT report. The code reports RH5051 (`15-implementer.md`; `00-lead.md` decision 14): the element the error is about decides, not its position. No requirement says so | spec author |
| 2 | 2 | `sdd/changes/2026-12/header-blank-lines.md`, What (Formatter); also the Why of SHARED-HEADER-006 | "Where a gap holds text the parser skips, the formatter inserts no blank line" (Why: "inserts no blank line behind the element") is wider than FMT-BLANK-026 and the diff. `using System;` / `#pragma foo` / `)` / `#region R` / `class C;` / `#endregion` gets a blank line above `#region` in that gap (FMT-BLANK-013; run, and pinned by `RegionDirectiveBelowSkippedTextGetsItsBlankLines`). Only the blank lines that FMT-BLANK-021, -023 to -025, -027, and -028 ask for are withheld | spec author |
| 3 | 2 | `sdd/specs/formatter/blank-lines.md`, FMT-BLANK-011 against FMT-BLANK-026 | `using System;` / `#pragma foo` / `)` / `// c` / `class C;` (the same between `class A;` and `class B;`): FMT-BLANK-011 MUST put a blank line above `// c` (no directive directly precedes it), and the formatter writes none (run). The refusal in FMT-BLANK-026 names only -021, -023 to -025, -027, -028, so no requirement allows the output. `13-spec-author.md` has it as a follow-up candidate, but behind the using block `main` wrote this line through FMT-BLANK-023, so in that gap the run causes the difference | spec author |

## Checked
1. Change doc: ok, with a note for the lead. Required and `Accepted`; has `Visible output changes`, no task list. Visible output change 15 has a `Decisions` entry but no maintainer answer; it rests on the sentence of `maintainer.md` that leaving a construct as written for a rare input class is not an output question (`00-lead.md` decision 13). It departs from the wording of answer 19 ("apart from the new blank lines"), so the PR has to name it, as `00-lead.md` notes.
2. Specs match the diff: findings 1 to 3. Otherwise ok: all gaps of FMT-BLANK-021, -023 to -025, -027, -028 and the four rules go through `GapSeparationPoints`, where the refusal stands; `HasSyntaxError` reads every error of the element.
3. IDs: ok. SHARED-HEADER-008 was never on `main`, so dropping it with its ledger line removes no shipped ID; no reference to it is left outside `sdd/work/`.
4. Code owners: ok. No type added or renamed; the architecture run passes.
5. User documentation: ok. The repair changes no rule page, and no page states anything about skipped text.
6. Open questions: ok, apart from what finding 3 says about the routing. No handover of the round has an open output question; the follow-up candidates of `13` to `15` are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. The attributes of the tests added since `83c41619` agree with the tables of `11` and `14`; FMT-BLANK-026 and SHARED-HEADER-006 are tagged.
9. Left behind: ok. `sdd/work/` holds this run's folder only.

Also run: `scripts/lane-check.sh behavior-change` (confirmed).

## Follow-up candidates
_None._
