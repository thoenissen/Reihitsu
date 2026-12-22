Role: spec author
Commit: 6f9bef0
Verdict: change doc written

Decision 16: the change doc names the output before C# 11 of a list around an interpolation with an attributed local function.

## Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. Its exception for an attributed local function (decision 14) was too wide: before C# 11, a clause or index list around a `$"..."` interpolation in a part is now joined. One sentence says so; *Uses* names FMT-BREAK-044. *Affected requirements* already lists the ID.

FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-044, FMT-BREAK-063, FMT-BREAK-073, and RH5307 already demand the output and stay as they are.

Change doc `sdd/changes/2026-12/orderby-and-type-part-joins.md`: a section under *Visible output changes*, a paragraph under *Code fixes*, a new decision, and one sentence in the decision on the attributed local function.

## Examples for the tests
- FMT-PIPE-035: RH5403 on a header with `orderby $"{xs.Count(z => { [A] bool F() => true; return F(); })}".Length,⏎-y`, and on one with an index list with that element: joined in C# 10, kept in C# 11. No test pins the C# 10 side in a part.
- RH5307-004 on a wrapped index list with that element in C# 10: joined. No test pins it.

## Examples checked
Built from detached worktrees at c4d9a26 (`main`; between 6890905 and it, `src/` differs in two files, neither of them in the formatter) and 6f9bef0, fixtures outside both:
- Change doc, lists: `scripts/format.sh --lang-version 10` gives the before and the after; a second pass changes nothing; input and both outputs compile with `scripts/compile-fixture.sh --lang-version 10`. With `--lang-version 11`, `main` and the head give the same output for that file. In C# 10, an argument list around `$@"..."`, and one around an interpolation without the attribute, give the same output on both.
- FMT-PIPE-035: `scripts/apply-fix.sh RH5403`, C# 10 and 11, LF and CRLF: matches; the input compiles. `main` keeps the line breaks in both versions.
- RH3202 in C# 10: the lists change as in the document. RH5307 in C# 10: `no-progress` on `main`, fixed at the head. RH5102: no difference.
- `scripts/test.sh --project architecture` with these edits: 331 passed.

## Output questions
_None._ Each output follows from an unchanged requirement.

## Internal choices
- The word goes into FMT-PIPE-035 alone, since FMT-BREAK-014, FMT-BREAK-073, and RH5403-003 point to it. Alternative: repeat it in each.

## Follow-up candidates
_None._
