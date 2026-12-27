Role: spec checker
Commit: bf78ce2
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings

_None._

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked

1. Change doc: ok. Required (changed behavior), `Accepted`, has `Visible output changes`, no task list; sections 1 to 9 each have their answer or the requirement that gives it in `Decisions`. `Affected requirements` matches the requirements the spec diff touches.
2. Specs match the diff: ok. Read against `git diff origin/main -- src/`; a search of `sdd/specs/` for the old statements about later `///` lines, RH6005, RH6021, and region gaps found no contradiction. `sdd/formatter-architecture.md` follows FMT-TAB-001.
3. IDs: ok. None new, retired, or renumbered.
4. Code owners: ok. The diff renames, adds, and removes no owner; `sdd/specs/README.md` needs no change. `SpecConsistencyTests` is part of the run under 7.
5. User documentation: ok. `documentation/rules/RH6005.md` matches the spec, its `### Correction` is what RH6005-004 gives; the pages of RH5601, RH6004, RH6021, and RH7302 still hold; the package README row follows the title.
6. Open questions: ok. All questions of the spec author and the skeptic have an answer in `00-lead.md`; both follow-up candidates are listed there; the skeptic's three spec findings are in the diff.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 24 s - Reihitsu.ArchitectureTests.dll (net11.0)`. No new requirement.
8. Test tags: ok. Every row of the test implementer's `Tests` table was compared with the `[Requirement]` attributes of its method (script): no missing and no extra tag. Every requirement under `Examples for the tests` is in the table.
9. Nothing left behind: ok. Only this run's `sdd/work/` folder is in the diff.

## Follow-up candidates

- RH8305-005 and RH8307-005 state the withheld fix for a comment whose first `///` "follows a token". The fixes also withhold it behind a delimited comment (`/* a` / `*/ /// <summary>S</summary>`), because `DocumentationCommentUtilities.IsWrittenBehindSource` counts any non-whitespace text; neither requirement states that case. Predates this run (the predicate is unchanged); checked with `scripts/apply-fix.sh` for RH8305 and RH8307: no fix offered. A spec clarification; no output changes and no user code is damaged.
