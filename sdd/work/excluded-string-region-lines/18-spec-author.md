Role: spec author
Commit: f626488
Verdict: change doc written

Repair round 2, the hint of handover 16 (decision 14). The change doc `sdd/changes/2026-12/excluded-string-directive-lines.md` keeps `Status: Accepted`: FMT-PIPE-035 and FMT-CLEAN-011 already decided the added output. No spec and no rule page changes.

| Place in the change doc | Change |
|---|---|
| *What*, last paragraph | no longer says that nothing changes in a file without an opening; names the one correction |
| *Visible output changes*, introduction | the sentence about what was measured excepts section 12 |
| Section 12 | new: an `#endregion` line in a part of a layout-only fix, with input, before, and after |
| *Decisions*, the boundary | says that the correction does not move the boundary |
| *Decisions*, new entry | the two requirements that decide the correction |

The other sentences about files without an opening were read and hold: sections 2, 4, 9, 10, and the decision on the line ending.

## Changed requirements

_None._

## Examples for the tests

_None._ The tests exist already.

## Examples checked

Nothing was built or run, as the prompt asked.

- Section 12, input and *after*: copied from the row *Missing blank line* of `DirectiveLinesInsideAPartAreLaidOutNextToARegularString` in `ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests`, with its markers expanded.
- Section 12, *before*: no test holds this text. It is the *after* with the one difference handover 12 reports for that row: the `#endregion` line keeps its column and loses its trailing whitespace. Handover 12 saw it on the branch before the repair, not on `main`; `git diff 3f38825 80ae02b` shows no change to `KeptParts.cs`, which puts the lines back.
- The row *One blank line* passed before the repair, which supports the condition about the blank lines. The `#endregion` line in compiled code follows from handover 12, *Observations*.
- The example is output of the formatter's layout-only mode with the members as parts, not of a run of RH5404. The section says so.

## Output questions

_None._

## Internal choices

- The output is a section of its own (12), not part of section 5, because section 5 is about files with an opening.

## Follow-up candidates

_None._
