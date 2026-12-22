Role: spec author
Commit: 73ffb8f (production code as on `main`; nothing is built yet)
Verdict: change doc written

Amendment to `01-spec-author.md`, on the skeptic's finding C1. The change doc's Status is Accepted (lead, *Decisions taken*, row 7).

## thoenissen/Reihitsu#2040

### Changed requirements

- FMT-SPACE-045: only its first example grows by one line: input `var v = f is (/* c */{ });`, output `var v = f is (/* c */ { });`. No statement changes.
- Change doc: the false sentence is replaced by the section *Analyzer diagnostics*, which names RH6009 with the case before and after; the decision on every opening bracket names the case as covered by answer 2A.

The false claim stands nowhere else in the run's diff (`rg`). `01-spec-author.md` and `00-lead.md` speak only of the form with the space, for which it is true.

### Examples for the tests

As in `01-spec-author.md`, plus the new line of FMT-SPACE-045. For the affected existing tests, `02-skeptic.md` (T1) replaces the list in `01-spec-author.md`.

### Examples checked

- The skeptic's claim holds: `scripts/format.sh` writes `o is (/* c */{ })` today, and `scripts/apply-fix.sh --diagnostics-only RH6009` reports its `{`; the RH6009 fix writes the space back. The same diagnostic and fix result for `(/* c */{ }, _)` and, behind `[`, `[/* c */{ }, ..]`.
- RH6001 to RH6024, diagnostics only, LF and CRLF, on one file in both forms with `{ }`, `> 1`, `not`, `-1`, a cast, `!`, and `..` behind the comment: only RH6009 reports, and only the form without the space.
- FMT-SPACE-045, first example, and the change doc's new example: inputs and output compile (`scripts/compile-fixture.sh`). Today's code gives the example's input and output the same result, which differs from the written output only in the missing spaces, and gives the change doc's *Before*.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. FMT-SPACE-045 has no covering test yet; it stays red until one is tagged.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1556

Nothing of its own; the amendment above is in the shared change doc and requirement.
