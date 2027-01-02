Role: spec checker
Commit: eb2cad7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Check of repair round 1 (commit 9f3a505).

## Findings of round 0 (`08-spec-checker.md`)
- 1: resolved. The corner-case sentence is gone from the RH5127 page; RH5127-004 states the behavior.
- 2: resolved. FMT-BREAK-061 no longer says that a list only such a line break wraps is reported and joined. The new sentences agree with `RH5102`, `RH5109`, and `RH5127` as built.
- 3: resolved. FMT-BREAK-012 has "none of them spanning lines", the condition of RH5102-001, RH5109-001, and RH5127-001.

The two further corrections (last sentence of the FMT-BREAK-012 `Why`, the `Why` of RH5127-001) agree with the specs and the analyzers.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH5127.md`, *Description*, second sentence | "A list that spans several lines and in which two arguments share a line is reported". `[A(⏎1, 2)]` and `[A( // c⏎1, 2)]` are such lists and RH5127 reports neither (`apply-fix.sh RH5127`, LF and CRLF: no diagnostic), as the last paragraph of RH5127-001 requires: only a line break between the first token of the first argument and the last token of the last one makes the list multi-line. The RH5109 page states this condition; this page does not. The sentence is unchanged by the repair and was missed in round 0. The overview sentence of `sdd/specs/analyzer/RH5127.md` and the RH5127 bullet of the change doc use the same words; RH5127-001 defines them precisely there | spec author |

## Checked
1. ok — the repair changes no behavior and no visible output; the change doc stays `Accepted` and needs no amendment.
2. ok — the changed text of FMT-BREAK-012, FMT-BREAK-061, and RH5127-001 matches the analyzers; no normative sentence or example changed.
3. ok — the repair touches no ID and not the ledger.
4. ok — the repair touches no spec header; `SpecConsistencyTests` are part of the architecture run below.
5. Finding 1.
6. ok — the repair raises no output question.
7. ok — `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375, Duration: 1 m 13 s - Reihitsu.ArchitectureTests.dll (net11.0)`.
8. ok — the repair adds and changes no test.
9. ok — the only folder under `sdd/work/` is `attribute-argument-lines`.
