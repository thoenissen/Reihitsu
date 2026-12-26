Role: spec author
Commit: de55ae320138878be1542ed3b969d227a284ad80
Verdict: spec written

Repair round 1: both findings of `09-spec-checker.md`, and the same claim elsewhere. Spec wording only; no code, test, or visible output changes.

The search covered every spec, `sdd/formatter-architecture.md`, and `documentation/`: each sentence outside code blocks that names a comment, disabled text, or `///` together with a word for "stays as it is", and each reference to FMT-PIPE-002, FMT-DOC-003, FMT-DOC-012, FMT-DOC-013, FMT-INDENT-007, FMT-INDENT-011, and SHARED-DIAG-003. It is a text search, so a differently worded claim can remain.

## Changed requirements

The findings:

- FMT-USING-006, FMT-USING-010 — clarified: the using phase leaves the comment's text; whole-document formatting changes the end of its lines
- SHARED-BLANK-007 — clarified (`Why`)

The same claim, untrue in the normative sentence:

- FMT-RAW-009 — clarified: the end of a comment's line in a hole is not kept; FMT-RAW-010 follows it
- FMT-REGION-006 — clarified: the region phase, not the formatter, leaves the disabled text around a directive
- FMT-BREAK-065 — clarified: inactive enum members are not laid out
- RH3004-003, RH3004-011 — clarified: the end of the lines of a comment behind the block, and of one in the parameter list
- RH5404-003 — clarified: as SHARED-FIX-013 already states
- SHARED-AFTERBRACE-001 — clarified: the RH3208 fix changes the end of the comment's lines
- RH8301-002, RH8304-002, RH8305-002, RH8307-002 — clarified: "leaves as written" is now "does not lay out"; RH8307-006 (retired) likewise

The same claim in a reason or an explanation:

- FMT-DOC-003, SHARED-FIX-013, SHARED-DIAG-003, SHARED-DIAG-010, SHARED-DOC-017, RH5204-003, RH5601-002 — clarified

`Affected requirements` of the change doc equals the set of requirements whose text differs from the merge base with `origin/main` (compared by script). No requirement was added; the ledger is unchanged. The `Uses` rows follow.

No change needed in `sdd/formatter-architecture.md` (its phase table already names the exceptions, and the tab row speaks of that phase alone) or `documentation/`.

## Examples for the tests

_None new._ No example changed. The clarified exceptions follow from FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, and FMT-PIPE-010.

## Examples checked

Run on the built code, with three spaces at the line ends in question:

- FMT-RAW-009, FMT-REGION-006, FMT-BREAK-065: `scripts/format.sh --force` on a `/* */` comment over three lines in a hole of a raw string, and on `#if NEVER` text around a `#region` and between enum members: the spaces go, everything else in the comment and the disabled text stays.
- RH3004-003, RH3004-011: `scripts/apply-fix.sh RH3004`: the spaces of `} // f` behind a block and those inside a `/* */` comment over several lines in the parameter list go; those of a comment inside a kept block body stay, as RH3004-006 states.
- SHARED-AFTERBRACE-001: `scripts/apply-fix.sh RH3208` in a hole of an interpolated string: the spaces of `// c` and of a `/* */` comment over two lines behind the local function go. Where the next statement stands on the comment's last line (SHARED-AFTERBRACE-002), the spaces inside the comment stay, so that requirement is unchanged.
- Foreign line breaks were not run; FMT-EOL-005 and FMT-PIPE-010 state them.

`scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- Statements about one phase or about a fix that does not use the formatter stay (such as FMT-USING-008, FMT-SPACE's non-goal, RH5202-004, SHARED-ATTR-029): they are still true.
- Statements about the place, the columns, or the inner whitespace of a comment stay as well.
- The background text in the prompt about earlier answers was not used; `00-lead.md` holds the answers.

## Follow-up candidates

_None._
