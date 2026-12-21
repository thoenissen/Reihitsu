Role: spec checker
Commit: 77b5d7d
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2105

No finding.

## thoenissen/Reihitsu#2106

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/unsupported-syntax.md`, FMT-UNSUP-017, *These gaps only* (text added by the run) | It lists a comment "behind the `?` of a nullable type or the `*` of a pointer type" among those that do not refuse the input under this requirement. That holds for the given `typeof(int? /* c */)`, not in general: `int? /* c */ P { get; set; }` is refused under this requirement ("between a declaration's type and its name") and `new int? /* c */ [3]` likewise ("in front of the [ of an array rank specifier"), both observed with `scripts/format.sh` | spec author |

## Whole run

## Checked
1. Change doc: ok (required, present, `Accepted`, no task list, `Visible output changes` and `Decisions` present, answers 2 to 9 of `00-lead.md` recorded)
2. Specs match the diff: finding 1; otherwise ok
3. IDs: ok (FMT-BREAK-073, FMT-BREAK-074, FMT-INDENT-041, next free and sorted)
4. Code owners: ok (no type added, renamed, or removed)
5. User documentation: ok (no diagnostic or code-fix text and no rule page is affected)
6. Open questions: ok (the six questions are answered; the three candidates are under `Follow-up candidates` and not in the specs)
7. Coverage and consistency: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331"
8. Requirement tags: ok (the renamed RH6011 formatter parity test stays untagged, as its RH6015 sibling is)
9. Left behind: ok (only `sdd/work/type-orderby-joins/`)

Also run: 13 `orderby` clauses written on one line with an ordering the phase wraps or keeps (switch expression, initializers, nested conditional, `with`, lambda, multi-line comment) match FMT-BREAK-073 and are stable on a second pass.

Seen, no mismatch: the example of RH5046-001 holds `Array.Empty⏎// element⏎<int>();`, which the formatter now refuses; the requirement makes a claim about the analyzer only, which still holds.
