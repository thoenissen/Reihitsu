Role: spec author
Commit: e8f8bdc6f6a06d8f6798c38ca8716d007fbab1d7
Verdict: spec written

Repair of the three findings of `09-spec-checker.md`, on the answers in `00-lead.md`. The prompt carried no intended fix beyond them.

- Finding 1: RH2010-006 states which data row is first: in the order written within one declaration, and the rows of a partial method's defining part before those of its implementing part, wherever the parts stand. It has a new example. The change doc has the case in item 3 of *Visible output changes*, and the answer and the rejected reading under *Decisions* and *Alternatives considered*.
- Finding 2: item 2 of *Visible output changes* shows the CLI before and after; *Decisions* records that the maintainer was shown it. CLI-027 needs no change: it refers to RH0001's rules.
- Finding 3: *Decisions* has a new entry, *The rule's basics*.

The rule page is unchanged: it does not say which row decides, and a partial method is a corner case.

## Changed requirements

- RH2010-006 — The diagnostic names the data source of the method's test framework — changed (first data row of a partial method; new third example)

## Examples for the tests

- RH2010-006, third example, new and not covered yet: `M` (implementing part first in the file, a row on each part, the defining part's row decides) and `N` (no row on the defining part, the implementing part's first row decides). The statement also covers `M` with the defining part first, with the same text; no test covers a partial method with rows of two frameworks in either order.
- The shipped code already gives these outputs, so the test is expected to pass without a code change.

CLI behavior: CLI-027 is unchanged and its tests cover the check by RH0001's rules; no new CLI test follows from this repair.

## Examples checked

Fixtures outside the repository, with stand-ins for the NUnit and xUnit attributes.

- RH2010-006, third example: `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh --diagnostics-only --config <limit 1> RH2010` reports `M` on the defining part with `[TestCaseSource]` and `N` on the implementing part with `[MemberData]`, 2 rows each, LF and CRLF. `M` with the defining part first: the same text on the same part.
- Change doc, item 3, `Parts`: the shape of `M` with other argument values; not run separately.
- Change doc, item 2, CLI: `scripts/format.sh --check` on a formatted file with the setting `3`. On `main` (1c61822, exported copy): the quoted error, exit code 2. On the branch: `0 of 1 file(s) need formatting.`, exit code 0; with the value `0` and with the setting twice, the two quoted problems as `Error:` lines.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The spec says "defining part" and "implementing part", the terms of SHARED-DIAG-012, for the answer's "part without a body"; an `extern` implementing part has no body either.
- The order is stated for every partial method, so a defining part without rows leaves the decision to the implementing part's first row; this follows from the answer and needs no statement of its own.

## Follow-up candidates

_None._
