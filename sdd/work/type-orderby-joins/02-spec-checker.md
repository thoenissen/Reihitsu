Role: spec checker
Commit: d1a9325
Verdict: consistent

Scope: the ID rename (5b6ca9c) and the merge of `origin/main` cbf45cd (d1a9325) only. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2105 and thoenissen/Reihitsu#2106

The rename and the merge are one change for both issues, so they are checked together under `Whole run`.

## Whole run

### Findings

_None._

### Checked

1. Change doc: ok. The rename changes IDs only; the merge leaves the branch's change doc as renamed.
2. Specs match: ok. An order-preserving token-level `git merge-file` of c4d9a26, 5b6ca9c, and cbf45cd equals the merge in `formatter-architecture.md`, `pipeline.md`, and `indentation.md`; in `RH5403.md` and `requirement-ids.txt` its only conflicts are adjacent insertions, and the merge holds both sides of each. `LineBreakPhase.cs` holds the branch's summary comment and `main`'s constructor argument. Compared for contradictions: FMT-PIPE-035 (a line break only the phase would write does not count) with FMT-BREAK-073, and FMT-BREAK-063 and FMT-BREAK-075 with `main`'s new line breaks; none found. The behavior of the combined formatter was not re-run here (`01-spec-author.md`, *Examples checked*).
3. IDs: ok. The ledger holds FMT-BREAK-072 to FMT-BREAK-076 in order. The FMT-BREAK-073 and FMT-BREAK-074 references of the merge are those of cbf45cd (same count per file), all about `main`'s embedded-statement and `do`-`while` requirements. Every FMT-BREAK-075 reference, comment, and test tag is about the `orderby` clause, and every FMT-BREAK-076 one about the `?`, `*`, and `<` joins. The rename changes nothing but the two IDs.
4. Code owners: not re-run; the merge adds no header type of its own.
5. User documentation: ok; neither commit edits a rule page of the branch.
6. Open questions: none in `01-spec-author.md`.
7. Requirements covered: ok. The architecture tests were not repeated; `01-spec-author.md` reports 331 passed on the merged tree. In the `Uses` rows, every row agrees for FMT-BREAK-073 to FMT-BREAK-076.
8. Test tags: ok for the renumbering; the `[Requirement("FMT-BREAK-075")]` and `[Requirement("FMT-BREAK-076")]` methods match their subjects.
9. Left behind: ok; `sdd/work/` holds only this run.

Outside this check's scope, and not from the merge resolution: a scan of the changed specs finds references without a `Uses` entry that already stand on a parent of the merge — FMT-SPACE-042 in `line-breaks-statements.md` (from cbf45cd), and FMT-STRUCT-008 in `RH3208.md`, CLI-026 and SHARED-FIX-014 in `pipeline.md`, FMT-BREAK-033 and FMT-BREAK-035 in `switch-case-braces.md` (from c4d9a26).
