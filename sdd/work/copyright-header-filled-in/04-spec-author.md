Role: spec author
Commit: cae6d2ca
Verdict: change doc written

Amendment of the draft on `03-skeptic.md`. Change doc: `sdd/changes/2026-12/rh0001-header-filled-in.md`, now `Accepted`. Spec diff: `sdd/specs/analyzer/RH0001.md`, `sdd/specs/analyzer/RH8402.md`.

- Item 1: change 1 has a second table for headers that compile and work today; `Decisions` records the answer of batch 2; RH0001-006 has an example of the class. The doc's `Why` is corrected.
- Item 2: change 3 is named by its cause, with a row for the indented line.
- Item 3: the `Why:` of RH0001-006 says that the forms leave out some of these headers.
- Item 4: RH0001-006 names FMT-CLEAN-012 for the white space at the header's ends, with examples; the `Uses` row gains it.
- *Decisions taken*, row 4: RH8402-005 and the change doc say that SHARED-FIX-003 demands the withheld fix only where the result does not compile.

## Changed requirements

- RH0001-006 — The `copyright` section describes a comment header — changed
- RH8402-005 — The fix writes the header at the start of the file — changed (no fix when the header filled in for the file is no comment header)

No ID is added.

## Examples for the tests

- RH0001-006: every new example, valid and reported.
- RH8402-005: `// {fileName}` with the names `A`+U+2028+`B.cs` and `A`+U+2028+`#pragma x.cs` (reported, no fix), and `/* {fileName} */` with the first (fix offered).

## Examples checked

Run in this round with `scripts/apply-fix.sh RH8402` and `--config` on `namespace N;`, LF and CRLF alike. This is today's output; the change is not built. The examples that `02-spec-author.md` lists were not run again.

- Change 1, second table, all seven rows, which include the reported examples of RH0001-006: `fixed` today.
- RH0001-006, valid before and after: `/* a */`, `// #nullable enable`, `/* c */` on three lines; U+00A0 before `// a`; U+FEFF between two `/* */` comments: `fixed`.
- RH0001-006, reported before and after: U+FEFF before `// a` (`--diagnostics-only RH0001`: 1 diagnostic).
- Change 3, all three rows: `fixed` today; the indented line written directly: `no-diagnostic` (configuration rejected).
- RH8402-005: `// {fileName}` gives `invalid-result` for `B.cs` and `fixed` for `#pragma x.cs`; `/* {fileName} */` gives `fixed` for both.
- `scripts/compile-fixture.sh` on the 19 filled-in headers, each in front of `namespace N;`: 18 compile; the other is `// A`+U+2028+`B.cs`, as RH8402-005 says.
- `scripts/format.sh --check` on a formatted file with the `#nullable` configuration of the first and of the last row: `0 of 1 file(s) need formatting.`, exit code 0.
- `scripts/test.sh --project architecture`: 368 passed, on the final text.

## Output questions

_None._ Two visible cases were not shown to the maintainer; each follows a recorded decision, and the lead records them:

- `"// {company}"` with `"A\n#nullable enable"` works today and becomes an error. Answer 3A gives exactly that output (the second line does not start with `//`), and so does the rule of batch 2.
- `// {fileName}` in a file named `A`+U+2028+`#pragma x.cs`: the fix result compiles today, and the fix is now withheld. *Decisions taken*, row 4, covers it.

## Internal choices

- RH8402-005 counts as changed, no longer as clarified, because the withheld fixes whose result compiles are new.
- The working configurations form a second table of change 1, not a change of their own, because the cause is the same.

## Follow-up candidates

_None._
