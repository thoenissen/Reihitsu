# Lead — region-name-casing

- **Issue:** thoenissen/Reihitsu#1354 (`agent-filed`: its goals are proposals)
- **Branch:** `claude/issue-1354-region-name-casing`; **PR:** thoenissen/Reihitsu#2464 (draft)
- **Lane:** behavior-change. The issue asks for changed diagnostics and changed formatter output, so a change doc is required.
- **Roles run:** all of the lane. **Skipped:** none.

## Intake check

Run on `main` (dedcf313): `scripts/format.sh` writes `#region MyBase`, `#region IFoo`, `#region Fields`, and `#region Äpfel und birnen` for the issue's four inputs. The formatter goal does not hold yet, so the run goes on.

## Maintainer answers

Recorded before the run in thoenissen/Reihitsu#1304 (question 5) and thoenissen/Reihitsu#912 (round 8, item 10), as the issue reports them:

- Region names that a rule prescribes are ignored by the region-naming rules.
- The formatter no longer changes the casing of region names.
- RH7302 keeps reporting, and its fix keeps capitalizing, every other description that starts with a lower-case letter.

First batch, asked in this run and answered with the recommended option A for all five:

1. RH7308 does not report a member in a region whose name a member of the type requires (`Name` in `Created : Event`); a member of a type that overrides nothing of `Event` stays reported. The rules that ignore a required name are RH7302, RH7306, RH7307, RH7308, and RH7311 as answer 2 limits it; this list is complete.
2. RH7311 does not report two required names that differ only in casing (`myBase`, `MyBase`). Still reported: an exact repeat, also of a required name, and a pair of which only one name is required.
3. RH7302, RH7306, RH7307: in a branch the build does not compile, a region named after any base type or interface of the type is ignored, also when it holds only a field. `#region fields` there stays reported.
4. RH7302, RH7306, RH7307: the name decides, not what the region holds or where it lies (method body, other `partial` part); an override in a generated part counts. A type that overrides nothing of `myBase` stays reported.
5. The RH7302 rule page stays unchanged; that goal of the issue is dropped.

Second batch, answered with the recommended option A:

6. RH7302, RH7306, RH7307: when `#if` excludes the whole type declaration, or its base list, a region named after its base type stays reported, as built (`D` and `E` in 07-spec-checker.md). The excluded text is not parsed for a base list. Accepted cost: in a project built both ways, such a region has no name free of diagnostics.

Third batch, answered with the recommended option A for both:

7. RH7302, RH7306, RH7307, RH7311 (complete list): in code the build compiles, a region that contains an excluded branch and is named after any base type or interface of the type is ignored, whatever the excluded code is; for RH7311 this means it counts as a required name in a pair that differs only in casing. Still reported: such a region without an excluded branch inside it when no compiled member asks for the name (the override is excluded elsewhere in the type), and `#region fields` around an excluded branch. RH7308 does not change.
8. RH7302, RH7306, RH7307, RH7308, RH7311: a region that opens between the first token of the type declaration and its `{` counts as a region of that type, as it already does for RH7401-RH7412. A region in front of the whole declaration does not.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Retire FMT-REGION-001 or turn it into its opposite | Retire it and add FMT-REGION-008 | An ID keeps its meaning | Requirement IDs are internal | 35237cb |
| 2 | Spec author | Where the prescribed name is defined | Once, in SHARED-REGGROUP-007 | One statement of the rule | Spec ownership is internal | 35237cb |
| 3 | Skeptic | Architecture finding: a second owner for "which types a type's members come from" next to `GetOverrideRegionNames` in `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` | One owner in this run: the override names of a type are collected in one shared place that RH7405-RH7408 and the new check both use; no private copy | A narrow fix would itself add a copy, and the components are already in the run | RH7405-RH7408 keep their diagnostics | ed38dfe, e6d03b0 |
| 4 | Skeptic | What SHARED-REGGROUP-007 names as the source of a name | The cause, a member that a grouping rule checks; record parameters, synthesized record members, and operators prescribe nothing | A list of kinds misses members | The recorded answer covers only names RH7401-RH7412 require; these cases stay as on `main` | ed38dfe, e6d03b0 |
| 5 | Skeptic | The broad second paragraph of SHARED-REGGROUP-007 | Name the affected rules as a complete list | It contradicts RH7311-001 | Wording only; which rules are on the list is asked | ed38dfe, e6d03b0 |
| 6 | Skeptic | README row of RH7302 under *Formatter*, and `RH7302RegionsShouldStartWithAUpperCaseLetterFormatterTests` | Change the row and remove the test class in this run (its input moves to the formatter tests); the change doc says so | The formatter no longer clears RH7302 | Follows from the recorded answer on the formatter | ed38dfe, e6d03b0 |
| 7 | Lead | Amendments 3 to 6 before the questions, or together with the answers | Together, in one spec-author pass; a departure from the order in `maintainer.md` | The open answers rewrite the same requirement | Ordering only | - |
| 8 | Spec author | RH7308: whether other members in a region with a prescribed name (a field in `Created`'s `#region Event`) stay reported | Not reported; follows maintainer answer 1 (the rules ignore the required name). List it in the PR as an input with before and after | The label is a type's name there | Covered by the answered pattern | ed38dfe |
| 9 | Spec author | Excluded branch: the base interface of an interface counts too | Yes; follows maintainer answer 3 ("any base type or interface of the type"). List it in the PR | The answer names no exception | Covered by the answer | ed38dfe |
| 10 | Spec author | RH7405-RH7408 count the property of a positional record parameter as an override, SHARED-REGGROUP-007 does not | The shared owner keeps the two uses apart; RH7405-RH7408 keep today's diagnostics, and a test pins that | Decision 3 must not change those rules | Their diagnostics stay as on `main` | e6d03b0 |
| 11 | Spec author | Whether the excluded base list (`E` in SHARED-REGGROUP-008) gets a test | Yes, one test; overrides the earlier "no test changes" | The example half has no test (08-spec-author.md) | Pins the maintainer's answer 6 | a8eb06c |
| 12 | Spec author | A region in a nested type that is excluded as a whole is judged by the compiled type around it, so it is left out when that outer type has the base type of that name | As built; follows maintainer answers 3 and 6. List it in the PR as an input with before and after | The build knows only the outer type, and the region lies in its excluded branch | Covered by the answers | e6d03b0 |
| 13 | Lead | Whether the cleaner runs again after the one added test | No: `scripts/format.sh` changed nothing in it, and the lead's `scripts/build.sh` on the head is the Release check of section 6 | One test method, no other code since the cleaner | Process only | - |
| 14 | Auditor | Architecture finding: two owners decide which type a region directive belongs to | One owner: `PrescribedRegionNameUtilities` uses `RegionDirectiveUtilities.GetOwningTypeDeclaration` and its own loop goes; the older helper keeps its span, because rules and fixes outside the run use it. SHARED-REGGROUP-007 follows | The narrow alternative keeps a second statement of the decision | What the user then sees for a region opened in a type's header is maintainer answer 8 | 0ecfe88 |
| 15 | Spec author | A region between a type's `}` or header and a trailing `;` belongs to the type too | Yes; follows the reason of maintainer answer 8 (all these rules agree on the type a region belongs to) and decision 14. List it in the PR and in the change doc | A separate span would be the second owner again | Covered by the answered pattern | e6494fb, 0ecfe88 |
| 16 | Spec author | Compiled region around an empty excluded branch, or one inside a member body or nested type | Left out; follows maintainer answer 7 ("whatever the excluded code is") | The answer names no exception | Covered by the answer | e6494fb, 0ecfe88 |
| 17 | Test implementer | RH7308 on a region `Event` in the header of a nested type that overrides nothing, inside a type that overrides a member of `Event`: list it as a visible change? | No: `main` reports the member already, since it knows no prescribed names; only the unpublished first version of this branch did not | The change doc compares with `main` | The output stays as on `main` | 0cb4f2a |
| 18 | Auditor | The two untagged tests that pin RH7305 and RH7309 on a region in a type's header (18-auditor.md, finding 4) | Remove both; the lead had asked for them | They pin output that the unchanged sentence of SHARED-TYPEREGION-006 contradicts; the mismatch stays a follow-up candidate | The behavior stays as on `main`; only the tests go | pending |

## Follow-up candidates

- `register` - RH7405 reports the implementation of an interface in the region RH7409 requires, when a base type and an interface share a simple name; from 02-skeptic.md. No damage to user code, no hit in `src/`; Scruffy not searched.
- `issue` (damages user code: the result is invalid) - RH7309's code fix moves the type's `{` along with a region that opens in the type's header; from 12-spec-author.md.
- `register` - SHARED-TYPEREGION-006 says "braces" for the rules outside this run while the shared code uses the whole declaration (confirmed for RH7305); from 12-spec-author.md. No damage to user code, no corpus hit named.
- RH7308 (from 01-spec-author.md) is now output question 1 of the first batch.

## Open worklist (repair round 2, findings of 18-auditor.md; audited SHA 1b27973)

- Finding 4: test implementer, decision 18.
- Finding 5: test implementer, the cost test `ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime`.

## State

- Finished: round 1 (12 to 17), second audit (18: findings 4 and 5, both about tests; no production defect). `origin/main` (2ad336e) is merged.
- Next: test implementer (19), cleaner (20), spec checker (21), auditor on the repair (22), validator (23).
