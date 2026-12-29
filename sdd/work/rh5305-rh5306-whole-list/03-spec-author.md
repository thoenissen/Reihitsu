Role: spec author
Commit: add8c4f
Verdict: spec written

The change doc is `Status: Accepted`. No intended fix, cause, or hoped-for verdict was in the prompt.

## Changed requirements

- RH5305-002 — Wrapped elements and commas out of place are reported — changed (new title; a comma on a later line than its element; four example lists for it, and one that is not reported)
- RH5305-004 — The fix lays out the collection expression — changed (where a comma goes; SHARED-FIX-017 for a comment behind `]`; four examples)
- RH5306-001 — A wrapped closing bracket outside its own line or column is reported — example added
- RH5306-002 — Wrapped inner patterns and commas out of place are reported — changed, as RH5305-002
- RH5306-004 — The fix lays out the list pattern — changed, as RH5305-004 (three examples)
- SHARED-FIX-019 — A misplaced comment in front of a construct withholds its fix — changed (rule list dropped; a comment only RH5104 reports, and one behind the construct, stated; `Why:` corrected; an example behind `return` and `not`)

`Uses` of both rules gained FMT-BREAK-038 and SHARED-FIX-017. No ID was added.

| Answer or repair | Where |
|---|---|
| Batch 1, comment in front of `]` | RH5305-001, RH5306-001 (stood on A); fix examples in -004; change 4 |
| Batch 2, comment only RH5104 reports | SHARED-FIX-019; change 8 |
| Batch 3, comma in front, `]` in the column | RH5305-001/-002/-004, RH5306-001/-002/-004; changes 2 and 3 |
| Batch 4, comment behind `]` | RH5305-004, RH5306-004, SHARED-FIX-019; new change 7 |
| Batch 5, comma alone | RH5305-002/-004, RH5306-002/-004; change 2 |
| Repairs 1 and 2 | SHARED-FIX-019 |
| Repair 3 | change doc, Decisions, third answer |
| Repair 4 | RH5305-002, RH5306-002 |

The former changes 7 and 8 of the change doc are now 8 and 9.

## Examples for the tests

RH5305-001, RH5305-002, RH5305-004, RH5306-001, RH5306-002, RH5306-004, SHARED-FIX-019, and the change doc's changes 1 to 8.

## Examples checked

"Prototype" is a throwaway copy under `/tmp` whose two analyzers report as the specs state, the comma included; its fixes are those of `main`, so it does not withhold for SHARED-FIX-019. Expected values come from the spec, not from it.

- All blocks of the seven requirements and of the change doc: `scripts/compile-fixture.sh`, 0 with errors.
- RH5305-001/-002/-004, RH5306-001/-002/-004, SHARED-FIX-019: prototype, `apply-fix.sh --diagnostics-only`, LF and CRLF: the number of diagnostics equals the number of marks in every block, and no output block is reported. Exception: the block with a comma behind `1 /* one⏎more */` in RH5305-002 and RH5306-002 only compiles; the prototype does not implement SHARED-COMMENT-012 for a comma. On `main`, neither rule has a check that would report it.
- RH5305-004, RH5306-004, SHARED-FIX-019: prototype, `apply-fix.sh`: every result shown equals the example's output, and no fix is offered for `[1,⏎2] /* two */`. The two "no code fix" blocks of SHARED-FIX-019 are not built yet.
- Change doc, changes 2 and 7: before on `main` and after on the prototype match. `1 // one⏎,⏎2` is reported without a fix.
- `src/` of this repository, RH5305 on the prototype: 0 diagnostics. RH5306, `tests/`, and Scruffy were not run again with the comma check.
- `scripts/test.sh --project architecture`, run before the two `/* one⏎more */` blocks were added, which add no requirement ID: 367 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers SHARED-FIX-019 yet.

## Output questions

_None._

## Internal choices

- A comma behind the end of a comment of several lines that starts on the element's line (`1 /* one⏎more */,⏎2`) does not count as out of place: SHARED-COMMENT-012, unchanged, places the token behind such a comment on the line on which the comment starts. FMT-UNSUP-009 counts that line break and refuses the code, so no fix would exist either way. Alternative: compare the text lines alone.
- The comma check is part of RH5305-002 and RH5306-002 and no requirement of its own: it has the same reason, one element per line.
- The rule pages do not name the comma: it is a corner case of "each element on its own line", which they state.

## Follow-up candidates

_None_ beyond the two in `00-lead.md`.
