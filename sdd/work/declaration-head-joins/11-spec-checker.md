Role: spec checker
Commit: ed43ba4
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md`, handovers `02` to `10`, the change doc, and `git diff e9b2395...HEAD`. Both issues share one tree; findings apply to #2117 unless marked.

## thoenissen/Reihitsu#2117

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, line 37 (*Visible output changes* intro) | Says every *after* under *Code-fix results* "was not measured, since the change is not built yet". The change is built, and the code-fix tests (RH5412, RH5417, RH7101, RH5401, RH5419, RH5111, RH5110-003) pass, so the sentence is false. Reword it to say the results are pinned by the code-fix tests. Text only, no behavior. | spec author |

### Checked
1. ok. A change doc is required (new joins and four new FMT-UNSUP-017 rows). It is `Accepted`, has no task list, has `Visible output changes`. Every maintainer-answered output change (refusals 1a, 2a, using directive a) is in `Decisions`. The other visible changes are lead decisions on rare shapes (`00-lead.md` rows 1-3, 6-8, 10-12).
2. ok except finding 1. FMT-BREAK-066 and FMT-BREAK-067 have the normative sentence, `Why:`, and examples. FMT-BREAK-028, 056, 057, 063, 015, 031, INDENT-034, and UNSUP-017 are amended consistently with the diff. The RH5110 bullet is gone (row 16), and no spec or doc claims RH5110 changes.
3. ok. `requirement-ids.txt` gains FMT-BREAK-066 and FMT-BREAK-067 after FMT-BREAK-065, sorted. Nothing reused or deleted.
4. ok. No type added, renamed, or removed (diff adds no type). `sdd/specs/README.md` is unchanged and still correct. `SpecConsistencyTests` is in the architecture run below.
5. ok. The diff changes no file under `documentation/rules/`, and no rule page describes a wrapped `ref` or keyword gap.
6. ok. Every output question is answered or decided (`00-lead.md`, *Maintainer answers* and rows 1-15). `09-spec-author.md` and `10-cleaner.md` raise none. The follow-up candidates (`extension⏎<TA>`, `~⏎C()`, extend #1550) are under `Follow-up candidates` and in no spec.
7. ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. FMT-BREAK-066 is covered by `DeclarationKeywordJoinTests` and the code-fix tests. FMT-UNSUP-017 is covered by `UnsupportedDeclarationKeywordAndDesignationCommentTests` and the CLI end-to-end test.
8. ok. Every added test the `Tests` tables (`05`, `07`) list against a requirement carries its `[Requirement]`. This includes RH5110-003 on the renamed RH5110 test, RH5401-003 and RH5419-003, SHARED-FIX-010, and FMT-BREAK-028 and FMT-BREAK-056. The spec author's *Examples for the tests* are each tagged on at least one test. The untagged RH5111 test verifies no requirement (FC-030 only), so it is no finding.
9. ok. `sdd/work/` holds only `declaration-head-joins`, which the lead deletes before publishing.

Lane: `scripts/lane-check.sh behavior-change`: confirmed.

## thoenissen/Reihitsu#2118

### Findings
_None._

### Checked
1 to 9: ok, as above. FMT-BREAK-067 has two examples plus the `when`-guard example, and `PatternDesignationJoinTests` tags it. The RH5302 and RH5306 code-fix tests carry FMT-BREAK-067. The pattern row of FMT-UNSUP-017 is covered.
