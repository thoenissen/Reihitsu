Role: spec author
Commit: a92a5897
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh0001-header-filled-in.md` (`Draft`), with answers 1A, 2A, and 3A under `Decisions`. Spec diff: `sdd/specs/analyzer/RH0001.md`, `sdd/specs/analyzer/RH8402.md`.

## Changed requirements

- RH0001-006 — The `copyright` section describes a comment header — changed
- RH8402-005 — The fix writes the header at the start of the file — clarified (no fix when the header filled in for the file is no comment header; SHARED-FIX-003 already demands it)

RH0001's `Uses` row gains RH8402-002. No ID is added.

## Examples for the tests

- RH0001-006: every new example, valid and reported.
- RH8402-005: the file whose name holds U+2028, with `// {fileName}` (reported, no fix) and `/* {fileName} */` (fix offered). The sentence also covers replacing an old header (RH8402-006).

## Examples checked

"Before" was run on 9bcd38ba, whose code is unchanged since, with the `apply-fix` runner for RH8402 and `--config`, LF and CRLF. "After" is not built yet. Except where noted, the rows are in the table of `01-spec-author.md`.

- RH0001-006, now reported: `"A\nB"`, `"/* a */ b /* c */"`, `"A */ B /* C"`, `"/*/"`, and the `#region` line give `invalid-result` today; `"// {company}\n// c"` with `"A\n"` gives `fixed`.
- RH0001-006, now valid: `"{header}"` with `"// A"`, and `"/* {company}"` with `"A */"`, are rejected today (`no-diagnostic`).
- RH0001-006, valid before and after: `fixed` today.
- RH0001-006, reported before and after: `"// a\n\n// c"`, `"// a\n/* c */"`, `"// a\n  // c"`, `"/* a */ // c"`, and `"{company}"` with `""` give `no-diagnostic` today. `"{header}"` with `"A"` was not run.
- The headers of the valid examples, each in front of `namespace N;`: `scripts/compile-fixture.sh` compiles 8 of 8. They are the headers of the examples, not every example file.
- RH8402-005: `// {fileName}` with U+2028 in the name gives `invalid-result` today; `/* {fileName} */` gives `fixed` (run in this round).
- Change doc, change 3, second row (`"// {company}"` with `"A\n/* B */"`): `fixed` today (run in this round).
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._ Change 3 of the change doc has a second row, `"// {company}"` with `"A\n/* B */"`, that the maintainer was not shown: it works today and becomes an error. The rule of answer 3A gives exactly that output, so it follows the answered pattern; the lead records it.

## Internal choices

- The fix refusal is a paragraph of RH8402-005, as *Decisions taken* row 1 states. Alternative: a requirement of its own, because its reason differs from the rest of RH8402-005.
- A placeholder without a setting stays as written in the checked header, so today's two reports for such a section stay. Alternative: skip the header check then, which would drop a report.
- An empty filled-in header is reported as no comment header, not as an empty setting, because `copyrightText` itself is not empty; this is today's output.
- The rule pages and the message text are unchanged: what is reported in the normal case does not change.

## Follow-up candidates

_None._
