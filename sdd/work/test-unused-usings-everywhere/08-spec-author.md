Role: spec author
Commit: c507608
Verdict: change doc written

Repair round 1, worklist: spec checker 07, finding 1. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
`sdd/changes/2026-12/unused-usings-fail-every-build.md` (text only):
- *What*, the measurement sentence: now "251 directives in 202 files", followed by "The build reported them as 233 IDE0005 diagnostics, because one diagnostic covers a run of adjacent unused directives."
- *What*, the table: the `Directives` column now holds directive counts (46/40/4/39/1/1/13/104/1/2, sum 251), and a new `Diagnostics` column holds the earlier figures (42/39/4/37/1/1/12/94/1/2, sum 233). The file counts are unchanged.
- *Why*: "found 233" changed to "found 251".

Counts checked independently against the diff `merge-base(origin/main, HEAD)..HEAD`: per changed `.cs` file under `src/` and `tests/`, the number of `using` directive lines (with a leading BOM allowed) at base minus at head. Result: 251 directives in 202 files, which matches the implementer's per-project figures in 05. The 203rd changed file, in `tests/Reihitsu.SelfHosting.Test`, is the new `BuildConfigurationTests.cs` and removes no directive. A plain `^-using` grep over the diff finds only 249, because two lines in `src/Reihitsu.Formatter` start with a BOM. The figure that one diagnostic covers a run of adjacent directives comes from the implementer's count of 233 contiguous runs (05). I did not re-run the build.

## Changed requirements
None. This is a process change and no spec is touched.

## Examples for the tests
None.

## Examples checked
None. The change doc has no C# examples.

## Output questions
_None._

## Internal choices
- I kept both counts in the table, as two columns, instead of only renaming the column to "Diagnostics". The alternative was to give only one count. I kept both because the directive count is what the diff shows, and the diagnostic count is what a build with the rule on prints.

## Follow-up candidates
_None._
