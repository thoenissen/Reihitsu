Role: spec author
Commit: b2f9952
Verdict: #2149: change doc written; #2146: spec written (unchanged)

Repair round 1, spec checker finding 1 (`08-spec-checker.md`), on lead decision 14. The prompt named the change doc to write and its status (`Accepted`). Both are lead decisions recorded in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2149

### Changed requirements

None in this round. The change doc `sdd/changes/2026-12/index-list-lambda-attribute-line-break.md` records the change of FMT-BREAK-014 made in 03 (answer 1A), with the FMT-BREAK-013 and FMT-BREAK-062 pointer sentences.

- Header: `Status: Accepted`, set as the lead decided. Every listed visible output change follows answer 1A. Affected requirements: FMT-BREAK-014, FMT-BREAK-013, FMT-BREAK-062.
- `What` names two edits as out of the doc's scope: FMT-BREAK-063 (a clarification) and the D1 angle-bracket repair (a bug fix against the unchanged FMT-BREAK-014 and FMT-PIPE-004). Both are stated as not being intended-behavior changes.
- `Decisions` records answer 1A, "D later" (option D as its own follow-up), answer 2A, and lead decision 9 (the collection expression stays with FMT-BREAK-022).
- `Alternatives considered` lists B, C, and `main`'s single-line-break exemption.

### Examples for the tests

No new examples. The formatter example in the change doc is FMT-BREAK-014's existing 1A example, which is already tagged and tested.

### Examples checked

Every *before* is from `main` 962b685, run in a temporary worktree (since removed). Every *after* is from the branch at b2f9952. All fixtures are under `/tmp/sa9/`.

- **Formatter, FMT-BREAK-014 1A example** (`/tmp/sa9/in`):
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/format.sh`, twice on each side: idempotent on both.
  - The branch output equals the spec's example output (only the final newline differs).
  - `main` differs in the first five index lists only.
- **Formatter, lambda parameter attribute cell** `m[[A] (int x, [A]⏎int y) => x,⏎1]` (`/tmp/sa9/p`):
  - Compiles, and is idempotent on both sides.
  - `main` keeps `,⏎1]`. The branch gives `, 1]`.
- **RH3202** (`/tmp/sa9/fx/rh3202`):
  - Compiles after an added `int this[int k, int i]` indexer.
  - `scripts/apply-fix.sh`: fixed on both sides, under LF and CRLF.
  - The result changes exactly in the two index lists, as the doc shows.
- **RH5111** (`/tmp/sa9/fx/rh5111`):
  - Compiles; fixed on both sides.
  - The result changes in the index list, as shown.
- **RH5102** (`/tmp/sa9/fx/rh5102`): compiles, no diagnostic on either side. Not listed.
- **RH5307** on the 1A example: no diagnostic, because an argument spans lines in the input. Stated in the doc.
- **RH5513** on the 1A example: fixed. The `apply-fix.sh` output is identical on `main` and on the branch. Stated in the doc.

Other code fixes that format through the formatter were not swept. The doc's code-fix section states the rule (a fix that formats the node gives the formatter's new layout) and shows two such fixes.

### Output questions

_None._ Every listed output follows answer 1A. RH3202 and RH5111 format through the formatter, so they reach the same layout. Their changed results follow the same answered pattern (`maintainer.md`, *answered pattern*), and the lead may record them as covered.

### Internal choices

- **Doc scope.** The doc covers answer 1A only. FMT-BREAK-063 and D1 are named in `What` as not intended-behavior changes, so no unanswered output appears under `Visible output changes`. The alternative was to list D1's first-pass change too. It is decided by unchanged requirements, so listing it would only add an entry that needs no answer.
- **Slug and file.** `index-list-lambda-attribute-line-break.md` under `sdd/changes/2026-12/` (merge month assumed 2026-12).

### Follow-up candidates

_None_ beyond those already in `00-lead.md`.

## thoenissen/Reihitsu#2146

### Changed requirements

None. FMT-BREAK-063 is a clarification and needs no change doc.

### Examples for the tests

As in `01-spec-author.md`.

### Examples checked

None new.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/lane-check.sh behavior-change --head worktree`, with the change doc staged: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`. While the doc was still untracked, the check reported `mismatch … no change doc under sdd/changes/`, so the doc must be tracked for the check to see it.
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
