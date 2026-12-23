Role: issue manager
Commit: 2305080
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| F5 — RH8302 fix leaves a directive uncompilable (CS1040) | created | #2447 | `agent-filed`, `bug`, `analyzer` | none (#1080 has no parent) |

- Observed here: `scripts/apply-fix.sh RH8302` gives `invalid-result` under LF and CRLF, and `scripts/compile-fixture.sh` gives CS1040 on the result, both on the branch head; the RH8302 analyzer and code-fix sources do not differ from `origin/main` (1787428).
- Search (`RH8302`, `CS1040`): no duplicate. #1341 (open) changes which `///` comments RH8302 reports, not this defect.
- Safety-rail defect on `main`: name #2447 first under the PR's `Review notes`.
- F2, F3, F4 (register) and F1 (dropped): not filed, as tasked.
