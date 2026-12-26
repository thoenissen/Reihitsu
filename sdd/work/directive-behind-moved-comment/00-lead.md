# Lead record — directive-behind-moved-comment

- Issue: thoenissen/Reihitsu#2502 (`agent-filed`: its goals are proposals)
- Branch: `claude/vibrant-bohr-s4c5mc`; draft PR 2503
- Lane: bug-fix. A fix result that does not compile violates the unchanged SHARED-FIX-003; no intended behavior changes, so no change doc is expected.
- Roles: spec author (records the withheld fix in `sdd/specs/analyzer/RH5104.md`, a clarification), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.
- Intake check on `de3226e`: the issue's goal does not hold yet. `scripts/apply-fix.sh RH5104` gives `invalid-result` under LF and CRLF for `a++; /** x */ #pragma warning disable CS0618` and for the same line with `/** */`. With an ordinary `/* x */` in that place the fixture is `parse-error`: the input itself does not compile.
- Maintainer clarifications: none. The one comment on the issue carries the agent footer and is agent text; it names thoenissen/Reihitsu#2447 (RH8302) and thoenissen/Reihitsu#2492 (RH3201) as the same shape in other fixes.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Extend RH5104-007 or a requirement of its own? | RH5104-011 on its own, stated by its cause | The reason differs from RH5104-007 | Same outputs either way | 9301278 |
| 2 | spec author | Withhold the fix, or also move the directive to its own line? | Withhold | Rare shape, no corpus hit; `sdd/policy.md`, *Code-fix coverage* | Withholding for a rare class is no output question | 9301278 |
| 3 | skeptic | Cheap trivia check or re-parse of the result? | Cheap check on the trivia of the comment's line | `sdd/policy.md`: a guard is a cheap syntactic check | Same outputs | 1a5147f |
| 4 | skeptic | Widen RH5104-011 to a permission like RH3201-010? | No, keep it as drafted | The wider one withdraws fixes offered today whose results compile | Nothing changes beyond SHARED-FIX-003 | 9301278 |
| 5 | skeptic | `Why` of RH5104-011: the compiler ignores the comment only where documentation comments are parsed | Correct the sentence | As written it is false for documentation mode `None` | Wording of a `Why` only | c1e4499 |
| 6 | skeptic | The fix joins tokens when the comment touches the token in front of it: in this run? | No, follow-up issue | Another mechanism, pre-existing, and no output this run changes | Unchanged by this run | - |
| 7 | validator | One default run, or its projects side by side? | Every project of the default run, side by side with `--no-build` behind one Release build | The session's instruction to split slow commands; same projects and tests, and an earlier run did the same | Test procedure only | - |

## Follow-up candidates

- `issue` (damages user code): RH5104's fix joins tokens when the comment touches the token in front of it; `return/* c */ a;` becomes `returna;`, `a = a +/* c */ ++b;` becomes `a = a +++b;`. From 02-skeptic.md.
- `register` (sighting in `region-directive-behind-doc-comment-second-pass.md`): `} /** x */ #endregion` gets its blank line only in the second formatting pass. From 02-skeptic.md.

## State

- Done: spec author (01, 03), skeptic (02, proceed), test implementer (04, reproduced), implementer (05, tests pass). No output question open. Cleaner (06, clean). Spec checker (07, consistent). Auditor (08, pass with text cleanup, audited SHA e172f738055ebf6aba38d2bb3b967c9a9dedd230). Finding 1 fixed by the cleaner (09), text-only proven against the audited SHA, commit 78b1a6761e3e254370232f81b2e61ca4aea64897. Issue manager (10): created thoenissen/Reihitsu#2504. Open worklist: none. Next step: validator (11), then publish.
