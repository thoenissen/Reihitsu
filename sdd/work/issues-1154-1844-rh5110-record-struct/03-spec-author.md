Role: spec author
Commit: 524789b7469b522ffa559db3ef00ee91f7eb0a25
Verdict: spec written (both issues)

Follow-up to `01-spec-author.md`: carries out the maintainer's answer A to output question 1 and decisions 1 to 3 of `00-lead.md`. `sdd/changes/2026-12/rh5110-record-struct.md` is `Accepted`; its *Decisions* section quotes the answer. The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#1154

### Changed requirements

- RH5110-001 — A constraint clause off its own line or column is reported — changed: that the declaration owns constraint clauses decides, not its kind; the kinds, the record struct included, stand as explanation (decision 1).
- RH5110-006 — A declaration directly behind comment text or its own label on its line is not reported — clarified: "every declaration RH5110-001 names" is now "covers"; no change in meaning.
- FMT-BREAK-023 — Each generic constraint starts its own line — clarified, `Why:` only: a pointer to RH5110-001 replaces the kind list (decision 2), and the formatter starts a line for each unreported clause unless it refuses the document (FMT-UNSUP-026, decision 3). The spec's `Uses` row gains RH5110-001, which the pointer makes necessary.
- RH5110-003 — unchanged in this pass.

No new ID. The rule page does not change (decision 4).

### Examples for the tests

The list in `01-spec-author.md` still holds; no example changed. All expected outputs are now covered by the maintainer's answer.

### Examples checked

Every `csharp` block of the RH5110 spec and the change doc that shows a record struct (12, markup removed), and 4 fixtures for the `Why:` of FMT-BREAK-023:

- RH5110-001, RH5110-003, change doc: `scripts/compile-fixture.sh` — all 12 compile, and so do their formatted results.
- RH5110-001, RH5110-003, change doc: `scripts/apply-fix.sh --diagnostics-only RH5110` — `no-diagnostic` for all 12, LF and CRLF, which is the documented "before".
- RH5110-003 and output changes 1 and 2: `scripts/format.sh` twice — the second run changes nothing, and the result is the documented output apart from the final newline.
- The change is not built, so its diagnostics and fixes on a record struct were not run. The same blocks written with `record`: `scripts/apply-fix.sh RH5110` fixes changes 1 and 2 to the documented layout, offers no fix for change 3, and reports nothing for the correct forms and the unchanged neighbours.
- FMT-BREAK-023 `Why:`: RH5110 reports none of the 4 fixtures. `scripts/format.sh` starts a line for the clause behind a one-line comment that starts the line, behind a one-line comment after a field, and behind a label; it refuses `int _a; /* x⏎ y */ record struct R<T> where T : struct;` as FMT-UNSUP-026 states.
- `scripts/test.sh --project architecture`: the first run failed on the missing `Uses` entry; with it, 368 passed, 0 failed.

### Output questions

_None._ Question 1 is answered.

### Internal choices

- The kinds stay in RH5110-001 as one explaining sentence; alternative: no list, which would lose the seed for the tests of each kind.
- `01-spec-author.md`'s note stands: if the merge falls into January, the change doc moves to `2027-01` together with its link in `sdd/README.md`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so the changed requirements, examples, checks, and internal choices above hold for it. Output question 1 is this issue's own question and is answered. The rule page edit it asks for is dropped (decision 4). Output questions: _None._ Follow-up candidates: _None._
