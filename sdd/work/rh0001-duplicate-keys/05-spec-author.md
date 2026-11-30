Role: spec author
Commit: 08d068a
Verdict: spec written

This round records the batch 2 answers `1a 2a 3a 4a`, which are questions (a)-(d) of `04-spec-author.md`, all on option A. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The spec was already drafted on A for (c) and (d). This round makes (a) and (b) normative and adds the examples of every case the questions covered.

Files:
- `sdd/specs/analyzer/RH0001.md`
  - RH0001-008: the scoping sentence "This requirement specifies the outcome only for …" is replaced by two normative sentences. (a) The reserved `copyright.fileName` is not a setting: it is reported as reserved at each occurrence and MUST NOT be reported as appearing more than once. (b) Only the root object and the section objects RH0001-009 reads are compared, so a name repeated inside an unknown section, a wrong-typed value, or an array entry MUST NOT be reported. `Why:` and examples added for both.
  - RH0001-009: examples added for (c) (a setting repeated inside the later section, the same repeat inside the first section, and `maximumTypeLines` 400 / `maximumMethodLines` 2 with RH2008 falling back to 60) and for (d) (`"design": 1` then a section, `naming` `"B"` then `["B"]`, `copyrightText` `1` then `"// A"`). The normative text is unchanged.
- `sdd/changes/2026-11/rh0001-duplicate-keys.md`: `Status: Accepted`. `Decisions` gains one subsection per answer (a)-(d), `Alternatives considered` gains the rejected options B/C, and the unchanged neighbours gain the (a) and (b) inputs.
- SHARED-LIMIT-001, RH4009, and the rule page `documentation/rules/RH0001.md` are unchanged. SHARED-LIMIT-001 already states the first-occurrence rule. RH4009-001 already says the rule is inactive when the list is missing. The rule page already says that only the first occurrence takes effect, and (a)-(d) are corner cases (role file, job 4).

## Changed requirements

- RH0001-008 — A section or setting written more than once is reported — changed (reserved `fileName` and names inside unread objects are excluded normatively)
- RH0001-009 — The first occurrence of a section or setting takes effect — clarified (examples for answers c and d)

## Examples for the tests

RH0001-008, RH0001-009, SHARED-LIMIT-001: every example in those three requirements, plus the change doc's *Visible output changes* entries. Nothing is held back any more; all outputs are decided. New test inputs since `04-spec-author.md`:
- `{ "copyright": { "copyrightText": "// {company} {fileName}", "company": "A", "fileName": "x", "fileName": "y" } }`: reserved on each `"fileName"`, nothing else.
- `{ "Copyright": { "x": 1, "x": 2 } }`: only the unknown section.
- `{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }`: only "must be a string" and the missing placeholder.
- `{ "naming": { "allowedNamespaceDeclarations": ["A", { "x": 1, "x": 2 }] } }`: only "Entries … must be strings".
- `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }`: only the section repeat; RH2111 1500.
- `{ "design": { "maximumTypeLines": 400 }, "design": { "maximumMethodLines": 2 } }`: the section repeat; RH2008 60.
- The (d) inputs `"design": 1` then a section, `"B"` then `["B"]`, and `copyrightText` `1` then `"// A"`, with the outputs in RH0001-009.

The (a) and (b) inputs keep today's output. Their tests pass on `main` and guard the new code against over-reporting.

## Examples checked

The inputs are JSON, so `apply-fix.sh` and `compile-fixture.sh` do not apply. I ran the skeptic's scratch probe again (`scratchpad/skeptic/probe.dll`: RH0001, RH2008, RH4009, RH8402 from the Debug analyzer build, whose analyzer sources are unchanged) on the four new (a)/(b) inputs:
- RH0001-008, the `fileName` twice input: the reserved diagnostic twice, nothing else. Matches.
- RH0001-008, `Copyright` with `x` twice: only the unknown section. Matches.
- RH0001-008, `company` as an object with `x` twice: "must be a string" and the missing placeholder. Matches.
- RH0001-008, an array entry object with `x` twice: only "Entries … must be strings"; RH4009 silent (`A` is allowed). Matches.

The (c)/(d) "Before" outputs were checked in `04-spec-author.md`. The "After" outputs are not built; they follow from the spec text.

`scripts/test.sh --project architecture`: 280 passed, 1 failed. The failure is the expected `EveryRequirementOfAnEnforcedSpecIsCovered` for RH0001-008 and RH0001-009, until the tests are tagged.

## Output questions

_None._ (a)-(d) are answered and recorded.

## Internal choices

- I stated (b) by its cause, "only the root object and the section objects RH0001-009 reads are compared", and gave the three object kinds as explanation, not as a closed list. The alternative was to enumerate the kinds.
- The rule page is unchanged. The alternative was to mention the reserved/unknown exception there, but that is a corner case.

## Follow-up candidates

_None new._ The lone-surrogate candidate in `00-lead.md` comes from the skeptic.
