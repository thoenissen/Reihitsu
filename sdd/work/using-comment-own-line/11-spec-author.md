Role: spec author
Commit: e2b27d4a424cb20b03592a9d665adf96c3a6d176 (compiled behavior; compared with `main` at 1ef8528b14dce50e116f9f312accb502c37cdd9f)
Verdict: change doc written

The prompt carried no intended fix, cause, or hoped-for verdict.

Finding 1 of `10-auditor.md` holds. Only *Visible output changes* of `sdd/changes/2026-12/using-comment-own-line.md` changed:

- Change 6: new example, `/* v */ using System;` with a blank line above it behind `extern alias X;`. The formatter on `main` drops the blank line, this head keeps it; RH5020 reported the old output and does not report the new one.
- Change 7: new example, a `/* */` comment on two lines without a blank line above it behind `extern alias X;`. The formatter on `main` writes a blank line, this head writes none; RH5020 did not report the old output and reports the new one.
- Change 7: the sentence that the formatter "already gave this output" for `/* */` now names these two exceptions.
- Change 7: the sentence about a comment in front of the first directive was too wide as well. For `/* v */`, the formatter's output changes only where `/* h */` starts the file, not where it stands behind a `{` or a `;`. Corrected.

For the pull request: the two new examples, both also with `/* h */` behind the `;`.

## Changed requirements

_None._ FMT-USING-013 and FMT-BLANK-018 already give both outputs.

## Examples for the tests

_None._

## Examples checked

- 231 generated inputs (seven texts in front of the block, with and without `/* h */`, seven comment forms, zero to two blank lines): `scripts/format.sh --force` on this head and on a worktree of `main`, since removed. A second run on this head changes nothing. For `/* */` on the directive's line behind a `{` or a `;`, only the two shapes above differ, for extern aliases at the top of the file, in a namespace block, and behind a file-scoped namespace.
- Both new examples: input, before, and after are the text of the real files. `scripts/apply-fix.sh --diagnostics-only RH5020` on both outputs gives the reports named above.
- `scripts/apply-fix.sh RH7207` on both inputs: fixed on this head under LF and CRLF, not offered on `main`; with `/* h */`, not offered on either.
- `scripts/compile-fixture.sh`: the extern alias inputs are parsed only; CS0430 (no reference with the alias `X`) is the only error.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._ Question 6 (B), question 7 (A), and the unchanged FMT-BLANK-018 decide both outputs.

## Internal choices

- The auditor's hint to name `StartLineOfFirstComment` in the guard column of *Formatter phase ownership* is not taken up: it is outside finding 1.

## Follow-up candidates

_None._
