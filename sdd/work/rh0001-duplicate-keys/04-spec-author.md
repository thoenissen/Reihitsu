Role: spec author
Commit: 1012396
Verdict: spec written

This is the amendment for `00-lead.md` decisions 2 and 3. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The change doc stays `Status: Draft`.

Files:
- `sdd/specs/analyzer/RH0001.md`: RH0001-002 now names the exception ("except problems inside an occurrence of a section or setting that RH0001-009 ignores"). RH0001-009 gains one sentence saying it is that exception and that RH0001-008 reports the occurrence itself. The skeptic recommended a reference in RH0001-009 alone. I put it in both places, so RH0001-002 does not contradict RH0001-009 when read on its own. Decision 2 asked for this, and it changes no output.
- `sdd/changes/2026-11/rh0001-duplicate-keys.md`: RH0001-002 is added to `Affected requirements`. Under *Visible output changes* I added five entries:
  - the skeptic's boundary neighbour, a setting repeated inside a later section;
  - three entries where the first occurrence is invalid and a later one is valid: a `design` section, `naming.allowedNamespaceDeclarations`, and `copyright.copyrightText`;
  - RH8402 and its code fix turned off by a repeat in any section, also when the two copies are equal.

No requirement was added or retired, no resource text changed, and the rule page is unchanged.

## Changed requirements

- RH0001-002 — Every problem is one diagnostic in the configuration file — clarified (names RH0001-009 as its exception)
- RH0001-009 — The first occurrence of a section or setting takes effect — clarified (states that it is the exception to RH0001-002)

## Examples for the tests

Same as `02-spec-author.md`: RH0001-008, RH0001-009, SHARED-LIMIT-001. The change doc's new entries add these test inputs:
- `{ "design": 1, "design": { "maximumMethodLines": 2 } }`
- `"B"` then `["B"]` with RH4009
- `copyrightText` `1` then `"// A"`
- `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }`

Write no test for an input whose output depends on an open question below until the question is answered. That includes everything under (c) and (d).

## Examples checked

The inputs are JSON, so `apply-fix.sh` and `compile-fixture.sh` do not apply. I ran the skeptic's scratch probe: `CompilationWithAnalyzers` with RH0001, RH2008, RH4009, and RH8402, using the Debug `Reihitsu.Analyzer.dll`, over a class whose method `N` has a 3-line body and which has no header. The analyzer sources are unchanged since that build (last analyzer commit e11c1b5). Today's output for each new entry:
- `{ "design": 1, "design": { "maximumMethodLines": 2 } }`: "must be a JSON object"; RH2008 reports `N` (limit 2). Matches the change doc's "Before".
- `{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }`: "must be a JSON array"; RH4009 reports. Matches.
- `{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }`: only "must be a string"; RH8402 silent. Matches.
- `{ "copyright": { "copyrightText": "// X" }, "design": { "maximumMethodLines": 40, "maximumMethodLines": 80 } }`: only RH8402. Matches.
- `{ "copyright": { "copyrightText": "// X" }, "copyright": { "copyrightText": "// X" } }`: only RH8402. Matches.
- `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }`: nothing. Matches.
- The question (c) inputs `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 2, "maximumTypeLines": 400, "maximumFileLines": 900 } }` (unknown `maximumFileLines`; RH2008 reports `N`, limit 2) and `{ "design": { "maximumTypeLines": 400 }, "design": { "maximumMethodLines": 2 } }` (RH2008 reports `N`). Both "Before" lines below are these results.

The "After" outputs are not built. They follow from the spec text.

`scripts/test.sh --project architecture`: 280 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, for RH0001-008 and RH0001-009 only. It is the same expected failure as in 02 and goes away once the tests are tagged. The new RH0001-009 reference in RH0001-002 passes the ledger checks.

## Change-doc entries and whether `1A, 2A` decide them

| # | Entry in *Visible output changes* | Decided? |
|---|---|---|
| 1 | Setting written twice (`allowedNamespaceDeclarations`, also with an escaped second name); RH4009 uses `["A"]` | Decided: 1A (report, escaped name is a repeat), 2A (first takes effect) |
| 2 | Section written twice (`design` 40 / `design` 400): repeat reported; RH2111 falls back to 1500 | The report is decided by 1A. The loss of the merge (RH2111 1500) is not decided: question (c) |
| 3 | `40, 0`: only the repeat; RH2008 uses 40 | Decided: this is the input 2A was answered on |
| 4 | `0, 40`: range error plus repeat; RH2008 uses 60 | 2A's words ("ignored as a whole") read this way, but the maintainer was shown only the valid-first side. Asked as confirmation: question (d) |
| 5 | Later `design` section holding an unknown setting: only the repeat; RH2008 uses 40 | Not decided: question (c) |
| 6 | `"design": 1` after a section: only the repeat | Not decided: question (c) |
| 7 | New: later section with a repeated setting inside it, only the section repeat; RH2111 1500 | Not decided: question (c) (the skeptic's boundary neighbour) |
| 8 | `copyright` section twice: repeat plus missing placeholder on the first section | The repeat is decided by 1A. The kept placeholder diagnostic (no merge) is not decided: question (c) |
| 9 | Placeholder `company` written twice: repeat; RH8402 silent | Decided: 1A (a placeholder is a setting of `copyright`), and unchanged RH8402-001 silences RH8402 |
| 10 | New: `{ "design": 1, "design": { "maximumMethodLines": 2 } }`: RH2008 falls back to 60 | Not decided: question (d), and it also depends on (c) (under (c) C the later section would merge) |
| 11 | New: `naming` `"B"` then `["B"]`: RH4009 reports nothing | Not decided: question (d) |
| 12 | New: `copyrightText` `1` then `"// A"`: adds "is required and must not be empty" | Not decided: question (d) |
| 13 | New: RH8402 and its code fix silenced by a repeat in any section, equal copies included | Decided: 1A makes the repeat an RH0001 problem, and unchanged RH8402-001 demands that nothing is checked then. Not asked |
| 14 | Unchanged neighbours (`naming.x` twice, `Copyright` twice, `MaximumMethodLines`, `company`/`Company`, `["A", "A"]`) | Decided: 1A's neighbours. Output is unchanged |
| 15 | Rule page: each section and property written once; only the first takes effect | Decided for properties by 2A. For sections, "only the first takes effect" depends on (c): under C the page has to say that the sections merge |

## Output questions

This is the complete set of output questions the maintainer has to answer before the test implementer starts. (a) and (b) are unchanged from `02-spec-author.md`. (c) is the repeated-section question, with the skeptic's boundary neighbour. (d) collects the change-doc entries above that 1A and 2A do not decide and (c) does not cover. Requirement IDs for the lead: (a) and (b) RH0001-008 coverage sentence, RH0001-006; (c) RH0001-009 section clause, RH0001-002 exception; (d) RH0001-009 "also when a later occurrence holds a valid value and the first does not", SHARED-LIMIT-001, RH4009-001, RH0001-006.

**(a) · RH0001 · Configuration file must be valid — the reserved `copyright.fileName` written twice**

Input:
```json
{ "copyright": { "copyrightText": "// {company} {fileName}", "company": "A", "fileName": "x", "fileName": "y" } }
```

Before (`main`): "The 'copyright.fileName' setting is reserved and must not be configured." on each `"fileName"`.

After, A (recommended): unchanged. The reserved diagnostic appears on each `"fileName"`, and there is no "appears more than once".

After, B: "The 'copyright.fileName' setting is reserved and must not be configured." on the first `"fileName"`, and "The 'copyright.fileName' setting appears more than once." on the second.

Why A: a reserved name takes effect at no occurrence, the same as an unknown name, which already gets only its own diagnostic at each occurrence.

**(b) · RH0001 · Configuration file must be valid — a name repeated inside a value that is not a section**

Input:
```json
{ "Copyright": { "x": 1, "x": 2 } }
```
```json
{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }
```
```json
{ "naming": { "allowedNamespaceDeclarations": ["A", { "x": 1, "x": 2 }] } }
```

Before (`main`):
- first input: only "Unknown configuration section 'Copyright'.";
- second input: "The 'copyright.company' setting must be a string." on the object, and "The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'." on the section;
- third input: "Entries in 'naming.allowedNamespaceDeclarations' must be strings." on the object.

After, A (recommended): unchanged. The content of an unknown section, of a value already reported as the wrong type, or of an array entry is not read, so a name repeated inside it is not reported.

After, B: each input also reports "appears more than once" on the second `"x"`.

Why A: the value is already reported as a whole, and the user has to replace it anyway.

**(c) · RH0001 · Configuration file must be valid — what happens inside a section written a second time**

Input:
```json
{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 2, "maximumTypeLines": 400, "maximumFileLines": 900 } }
```

Before (`main`): "Unknown configuration setting 'design.maximumFileLines'." on `"maximumFileLines"`. The sections merge, so RH2008 uses 2 and RH2111 uses 400.

After, A (recommended): only "The 'design' section appears more than once." on the second `"design"`. Nothing inside the second section is reported or takes effect, so RH2008 uses 40 and RH2111 its default of 1500.

After, B: "The 'design' section appears more than once." on the second `"design"`, plus "Unknown configuration setting 'design.maximumFileLines'." on `"maximumFileLines"`. The second section is checked like the first, but nothing in it takes effect: RH2008 uses 40 and RH2111 1500.

After, C: "The 'design' section appears more than once." on the second `"design"`, plus "Unknown configuration setting 'design.maximumFileLines'.". The sections merge, and where both hold a setting the first one wins: RH2008 uses 40 and RH2111 uses 400.

Neighbours, each with its output under A / B / C:
- `{ "design": { "maximumMethodLines": 40 }, "design": 1 }`. Before: "The 'design' section must be a JSON object." on `1`. A: only the section repeat. B and C: the section repeat and "must be a JSON object" on `1`.
- The other side of the boundary, a setting repeated inside the second section: `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }`. Before: nothing reported; RH2111 uses 2. A: only the section repeat; RH2111 1500. B: the section repeat and "The 'design.maximumTypeLines' setting appears more than once." on the second `"maximumTypeLines"`; RH2111 1500. C: the same two diagnostics as B; RH2111 uses 1.
- The same setting repeated inside the *first* section is reported under every option: `{ "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }` gives "The 'design.maximumTypeLines' setting appears more than once."; RH2111 uses 1.
- `{ "copyright": { "copyrightText": "// {company}" }, "copyright": { "company": "A" } }`. Before: "The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'." on the first section. A and B: that diagnostic and the section repeat. C: only the section repeat, because the merged section holds `company`.
- `{ "design": { "maximumTypeLines": 400 }, "design": { "maximumMethodLines": 2 } }`. Before: RH2008 uses 2. A and B: the section repeat; RH2008 uses its default of 60. C: the section repeat; RH2008 uses 2.

Why A: the answer that a repeated occurrence is ignored as a whole then holds for sections exactly as for settings, and the diagnostic marks the one place the user has to delete.

**(d) · RH0001 · Configuration file must be valid — the first occurrence is invalid and a later one is valid**

Input:
```json
{ "design": { "maximumMethodLines": 0, "maximumMethodLines": 40 } }
```
```json
{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }
```
```json
{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }
```
```json
{ "design": 1, "design": { "maximumMethodLines": 2 } }
```

Before (`main`):
- first input: "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647." on `0`; RH2008 uses 40;
- second input: "The 'naming.allowedNamespaceDeclarations' setting must be a JSON array." on `"B"`; RH4009 checks namespaces against `["B"]`;
- third input: "The 'copyright.copyrightText' setting must be a string." on `1`;
- fourth input: "The 'design' section must be a JSON object." on `1`; RH2008 uses 2.

After, A (recommended): the first occurrence still takes effect, and the later one is ignored even though it is valid.
- first input: the error on `0`, plus "The 'design.maximumMethodLines' setting appears more than once." on the second `"maximumMethodLines"`; RH2008 uses its default of 60;
- second input: the error on `"B"`, plus "The 'naming.allowedNamespaceDeclarations' setting appears more than once."; RH4009 has no list and reports nothing;
- third input: "must be a string" on `1`, "The 'copyright.copyrightText' setting is required and must not be empty." on the section, and "The 'copyright.copyrightText' setting appears more than once." on the second `"copyrightText"`;
- fourth input: "must be a JSON object" on `1`, plus "The 'design' section appears more than once." on the second `"design"`; RH2008 uses its default of 60.

After, B: the same diagnostics, except that the third input does not report "is required and must not be empty". When the first occurrence is invalid, the first valid later occurrence takes effect, so RH2008 uses 40 in the first input and 2 in the fourth, and RH4009 checks against `["B"]`.

Why A: one rule, "the first occurrence counts", is easy to predict, and every repeat diagnostic marks an occurrence that has no effect.

## Internal choices

- I named the exception in both RH0001-002 and RH0001-009, not only in RH0001-009 as the skeptic recommended. The alternative was a reference in RH0001-009 alone. Neither changes any output. If (c) is answered B or C, the RH0001-002 clause narrows to the value of a repeated setting.
- I grouped the three first-invalid entries and the `0, 40` entry into one question, (d), and did not treat them as decided by 2A. 2A was answered on a valid-first input only. The copyright input under (d) adds a diagnostic the maintainer has not seen. The alternative was to treat (d) as decided by the words of 2A.
- RH8402 silencing (entry 13) is not asked, because unchanged RH8402-001 demands it once 1A makes the repeat a problem.

## Follow-up candidates

_None new._ The lone-surrogate candidate in `00-lead.md` comes from the skeptic.
