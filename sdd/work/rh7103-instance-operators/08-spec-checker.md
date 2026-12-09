Role: spec checker
Commit: 83b13d6
Verdict: consistent

My prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | none | – |

## Checked
1. ok — change doc `sdd/changes/2026-12/rh7103-instance-operators.md`: Accepted, has Visible output changes, no task list; Decisions record maintainer answers 1B and 2B1; header lists RH7103-002, -006, -008, -010, which are the requirements the spec diff touches.
2. ok — spec examples match the `IsStatic` change (static exactly when it carries `static`); format kept (Why:, markup).
3. ok — no ID added, retired, or renumbered; `requirement-ids.txt` untouched.
4. ok — owners unchanged (OrderingDeclarationUtilities already owned); spec README untouched.
5. ok — rule page `documentation/rules/RH7103.md` names no member kinds, has no corner-case note; its Correction is unaffected.
6. ok — no open output questions; the RH7110-005 follow-up candidate is under Follow-up candidates in 00-lead.md.
7. ok — `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282. New requirement tests exist for -002, -006, -008, -010.
8. ok — each new test carries `[Requirement]` tags matching the table in 04-test-implementer.md (-001/-002/-003/-005/-006/-008/-010), including the Core `IsStaticOfAnOperatorFollowsTheStaticModifier` (-002).
9. ok — no `sdd/work/` other than this run's.
