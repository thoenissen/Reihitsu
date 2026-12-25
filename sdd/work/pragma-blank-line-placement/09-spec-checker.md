Role: spec checker
Commit: ea64202b65050684e4025eb351293c74d47a6140
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
_None._

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. Change doc: ok. Required (FMT-BLANK-026 and the requirements pointing to it change); `Accepted`, has `Visible output changes` and `Decisions` (answers to questions 1 to 9 and the cases that follow them), no task list or plan.
2. Specs match the diff: ok. FMT-BLANK-026 compared with `BlankLineEditor` (two kinds, active directives only, what ends and starts, below a comment, the three gap rules); FMT-BLANK-006, -016, -021, -023, -024, -025 and the FMT-STRUCT-031 example agree with it.
3. IDs: ok. No new, retired, or moved ID; the ledger is unchanged.
4. Code owners: ok. No type added, renamed, or removed; `sdd/specs/README.md` unchanged and still matching; architecture tests pass.
5. User documentation: ok. No rule page holds an affected shape; none changes; no diagnostic added.
6. Open questions: ok. Questions 1 to 9 are answered in `00-lead.md` and the change doc; 04 and 06 to 08 raise none; no follow-up candidate in any handover.
7. Requirements covered and specs consistent: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No new requirement.
8. Test tags: ok. The 85 rows of the tables in 05 and 07 match the `[Requirement]` attributes; no added or retagged test is missing from them. FMT-BLANK-026 is tagged.
9. Leftovers: ok. Only `sdd/work/pragma-blank-line-placement/`.

## How the examples were checked
- The C# blocks of the specs, the rule pages, and the change doc that hold a directive, and every block of the FMT-BLANK-026 section (740 blocks), formatted once with the branch CLI and once with the `origin/main` CLI, from a directory outside the repository; `{|…|}` markup stripped.
- Outputs differ in 69 blocks. In `blank-lines.md` all of them are FMT-BLANK-026 inputs that now give the block shown behind them. In the change doc each `Before` and `Before: unchanged` holds for `origin/main`, except the RH5404 code-fix block, which is a fix result and not a whole-file format.
- Three differ in analyzer specs: the RH7102-006 example (input of a withheld fix, claims nothing about the formatter) and the two RH5110 blocks, whose whole-file format removes the semicolon the fix keeps. `scripts/apply-fix.sh RH5110` on that input writes no blank line in the gap in front of `#pragma`, as the spec shows.
