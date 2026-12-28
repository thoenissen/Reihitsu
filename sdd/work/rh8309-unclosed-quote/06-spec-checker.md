Role: spec checker
Commit: be3afae
Verdict: findings

Both findings are minor wording or format mismatches. Neither changes behavior or a test result. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH8309.md`, RH8309-010, first two examples | No reported span carries `{|RH8309:…|}` markup; the reports are named in prose. `sdd/README.md`, *Analyzer specs*, asks for the markup. The tests of these two examples express every span with it, the spans that cross the line break included. SHARED-DOC-029 has one unclosed-quote example in prose, so there is a precedent, but the reason given (the span includes the line break) does not apply to the `/** */` comment on one line or to the `<summary>S</summary>` comment of the first example. | spec author |
| 2 | 2 | `RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider`, documentation comment of `WouldMoveUnclosedAttributeValue` | "An unclosed `name` or `cref` value is no text value and ends on its own line" is not true for every `cref`: RH8309-010 states, and the tests show, that a `cref` value with a prefix such as `T:` is text and runs to the end of the comment. The code itself matches the requirement. | implementer |

## Checked
1. ok — no change doc; RH8309-010 is recorded as a clarification for a bug fix (`00-lead.md`, decision 2), and no existing requirement changes beyond the pointer in RH8309-004.
2. findings 1, 2 — the behavior of the diff is stated by RH8309-010, the pointer in RH8309-004 and `Uses` (SHARED-FIX-003) are in place, and no requirement contradicts the code.
3. ok — RH8309-010 is the next free number and stands at its sorted position in the ledger; no ID removed or moved.
4. ok — no code owner added, renamed, or removed; `sdd/specs/README.md` matches; `SpecConsistencyTests` passed within the architecture run.
5. ok — `documentation/rules/RH8309.md` is unchanged and carries no note about the withheld fix; no diagnostic ID or help link changes.
6. ok — the skeptic and the spec author raised no output question; no follow-up candidate.
7. ok — `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`; RH8309-010 is covered by tests in the diff.
8. ok — every test method in the `Tests` table carries the tags the table lists; all four RH8309-010 examples have a tagged test.
9. ok — the only folder under `sdd/work/` is this run's.
