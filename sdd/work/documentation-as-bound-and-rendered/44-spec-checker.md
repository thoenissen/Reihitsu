Role: spec checker
Commit: 40ebb63
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Checked: the changes since d6e5e91 without what the merge 7f75bec brings from `main` unchanged, which are the change doc, the new tests in `MarkedPartDocumentationTests` with their tags, and the specs of both sides together.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## The example of `42-spec-author.md`
Run on `main` (fd2a029) and on the head, all analyzers of each Release `Reihitsu.Analyzer.dll`, with an `XmlFileResolver`, LF and CRLF, documentation mode `Parse` and `Diagnose`, class `A` as the change doc shows it. No compile error.

| Line start in the `<include>` element | RH8 on `main` | RH8 on the head |
|---|---|---|
| `*` | none | RH8030 on `<summary>` |
| `**` | none | none |

The change doc says the same. The compiler's XML keeps `*` in the first case and `**` in the second.

## Checked
1. Ok: the change doc is `Accepted`; the added sentences of entries 2, 3, and 7 are covered by the answers under *What counts as text* and by the decisions on marked parts; the shortened bullet under *What* and entry 2 agree with SHARED-DOC-010 and with its bullet under *Decisions*.
2. Ok. The merged specs do not contradict each other: the ranges `RH8301 to RH8310` and `RH8001 to RH8310` come from `main`; SHARED-DOC-025 lists the rules that check a written element without RH8310, as without RH8307, and each of the two rule specs states that itself. RH8310 reporting in a marked part is output of `main` that the run does not change (row 22 of `00-lead.md`).
3. Ok: the architecture tests pass on the merged ledger; the run adds no ID since d6e5e91.
4. Ok: `SpecConsistencyTests` is part of the architecture run.
5. Ok: the run changes no rule page.
6. Ok: `37`, `40`, `41`, and `42` hold no open output question; RH8310 in a marked part goes to the register (row 22).
7. Ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Ok: the six tests carry the requirements the table of `41-test-implementer.md` names, and no other; `42-spec-author.md` names no example for the tests, and the example of entry 7 named in `37-spec-author.md` is tagged RH8031-001.
9. Ok: `sdd/work/` holds only the folder of this run.
