Role: spec checker
Commit: 6303e4d
Verdict: findings (one, for the lead's publish cleanup; no finding for the spec author, implementer, or test implementer)

The prompt carried no intended fix, suspected cause, or hoped-for verdict, and none was used. The maintainer statements quoted as background agree with answers 1A-4A in `00-lead.md`, on which the change doc rests.

## thoenissen/Reihitsu#1557

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 9 | `squad/deferred/param-and-return-accessor-attribute-lists-share-a-line.md` (its edited paragraph and the new sighting row), `squad/deferred/rh5523-param-list-on-other-owners-unspecified.md` (new file) | Both describe the first pass's output (the list stays on the token's line; RH5523/RH5524 report such lists), which this change replaces. `00-lead.md` decision 8 says to delete both at publish; they are still on the branch. | lead (publish cleanup) |

### Checked
1. Change doc: ok. `sdd/changes/2026-12/param-typevar-lists-on-declarations.md` is `Accepted`, has `Visible output changes` (sections 1-5) and no task list. Its `Decisions` section records the maintainer's four answers (1A-4A). RH5529 and the crossed-specifier decision are recorded as the lead's, which `00-lead.md` decisions 9 and 12 explain. The change is a behavior change, so the doc is required.
2. Specs match the diff: ok. FMT-BREAK-027 and FMT-BREAK-032 (line-breaks-attributes-accessors.md), FMT-STRUCT-028 and FMT-STRUCT-029 (structural-transforms.md), FMT-PIPE-034's example (pipeline.md), RH5523-001, RH5524-001, RH5529-001, SHARED-ATTR-015, and the new SHARED-ATTR-028 state the one production change (`AttributeTargetUtilities.TryResolveLayoutTarget` resolves a `param:`/`typevar:` layout target only on a parameter or type parameter). Requirements have `Why:` and examples, and analyzer markup follows `{|RH####:...|}`. `sdd/formatter-architecture.md`'s `StructuralTransformPhase` row matches. No stale "on any non-accessor owner" or "on every owner" wording remains in specs, docs, or `src`.
3. IDs: ok. SHARED-ATTR-028 is the next free number, inserted in sorted position in `requirement-ids.txt`. Nothing was reused, renumbered, or deleted.
4. Code owners: ok. No owner was added, removed, or renamed. The architecture project's spec-consistency tests pass (see 7). `sdd/specs/README.md` is untouched, and no owner changed.
5. User documentation: ok. The rule pages RH5523, RH5524, and RH5529 describe only the parameter and type-parameter case, which is unchanged. They carry no note on a `param:` or `typevar:` list on another owner and need no change. No rule or diagnostic ID was added.
6. Open questions: ok. No output question is open. The maintainer's answers are recorded. The crossed-specifier decision is the lead's, as a rare shape (`maintainer.md`). Follow-up candidates sit under `Follow-up candidates` in `00-lead.md`.
7. Coverage: ok. `SQUAD_ROLE=spec-checker scripts/test.sh --project architecture` (Release): `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. The run is in `timing.log`. SHARED-ATTR-028 is covered by tests in the RH5505, RH5506, RH5513, RH5514, RH5523, RH5524, RH5529, RH5530, and RH5531 test classes.
8. Test tags: ok. A scan of every test method the diff adds found each one carrying a `[Requirement]` tag; the hits that remained were `public void Doc()` lines inside raw-string source literals, not methods. The tags in `ParamAndTypevarListOnOtherOwnerPlacementTests` are FMT-BREAK-027, -032, -024, -001, FMT-STRUCT-028, -029, and FMT-BLANK-011, which match the `04-test-implementer.md` table. The analyzer tests carry RH5523-001, RH5524-001, RH5529-001, and SHARED-ATTR-028. The examples the spec author named (FMT-BREAK-027 with method `V`, the section 5 code-fix outputs, the crossed-specifier decision) each appear in a tagged test per the `03-spec-author.md` and `04-test-implementer.md` tables; I did not re-run each fixture.
9. Nothing left behind: finding 1. `sdd/work/` holds only this run's folder (`param-typevar-list-placement`), which the lead deletes at publish.

## thoenissen/Reihitsu#1131

### Findings
_None._

### Checked
- The diff's only effect on #1131 is the `Uses` rows (SHARED-ATTR-028 added to RH5523, RH5524, RH5529 and to `line-breaks-attributes-accessors.md`). The issue asks for spec references, and they hold. Architecture run: 302 passed (checks 2, 4, 7).
- Checks 1, 3, 5, 6, 8: not applicable to #1131 (no requirement, ID, rule page, question, or test).
