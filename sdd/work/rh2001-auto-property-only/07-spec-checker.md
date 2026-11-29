Role: spec checker
Commit: 7c4e5ec+ (HEAD before this handover)
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH2001.md`, Description | `create-rule-doc` says a rule-specific exception or narrowed report is not written on the rule page; it belongs in the spec. The page gains the paragraph "Partial properties are exempt ..." and a long sentence on the exact `field` forms (`set => field = value * 2;`, "any other form"), which is implementation-level corner-case detail. Lead decision 6 kept the partial paragraph deliberately (page already lists exemptions), so this is for the lead to confirm or for the spec author to trim; I report it as the role file requires. | spec author (lead decides) |

## Checked
1. Change doc: ok. Required (behavior change, RH2001-013/014 added, 001/002 changed); no task list; has `Visible output changes`; `Status: Accepted`; Decisions record the #1251 Q4/Q5 answers and the run's 1A and 2A.
2. Specs match diff: ok. RH2001-001, -002, -013, -014 follow the format (normative sentence, Why, examples, `{|RH2001:...|}` markup); header summary updated; analyzer diff matches the stated behavior (attribute lists, partial, no-logic forms).
3. IDs: ok. RH2001-013 and -014 are the next free numbers, at their sorted position after RH2001-012; none reused or removed.
4. Code owners: ok. No owner added or removed; SpecConsistencyTests pass within the architecture run.
5. User documentation: finding 1. Otherwise ok: footer present, no formatter mention, Correction unchanged and equal to the fix output, code fix unchanged, ID range fits Design, `RuleDocumentationConventionTests` passes.
6. Open questions: ok. Q1 and Q2 answered (1A, 2A) in `00-lead.md` under Maintainer answers; the spec author's handover 03 has none; no follow-up candidates.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 281, Skipped: 0, Total: 281`. RH2001-013 and -014 have covering tests.
8. Test tags: ok. Every test the diff adds or flips carries the `[Requirement]` tags the test implementer's table lists (checked method by method in the three test files). Examples for the tests are tagged: RH2001-002 partial block (`VerifySpecificationExampleOfPartialPropertiesIsNotReported`), RH2001-013 exact-forms block (`VerifySpecificationExampleOfOtherFormsIsNotReported`), attribute block (`...AttributeListTests.VerifySpecificationExampleOfFieldAndAccessorAttributesIsNotReported`). Inherited `FixAllCorrectsEveryDiagnostic` carries base tags, as the table says.
9. Nothing left behind: ok. `sdd/work/` holds only `rh2001-auto-property-only` (the lead deletes it before publishing).
