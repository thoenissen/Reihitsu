# RH0001 reports a section or setting written more than once

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH0001-008 (new), RH0001-009 (new), SHARED-LIMIT-001 (changed), RH0001-002 (clarified: RH0001-009 is its exception), RH0001-007 (`Why:` clarified) |

## What

RH0001 reports a known section that the root object of `reihitsu.json` holds more than once, and a setting that one section holds more than once, on the property name of every occurrence after the first (RH0001-008). The first occurrence takes effect; every later occurrence is ignored as a whole — its value is not validated, does not take effect, and a later section is not merged into the first (RH0001-009). The rules that read the configuration — RH4009, RH8402, RH2008, RH2009, and RH2111 — therefore see the first occurrence's value (SHARED-LIMIT-001).

Names are compared after their JSON escapes are decoded, case-sensitively. A name the analyzer does not know is still reported as unknown at each occurrence and nothing more, and an entry repeated inside an array is not a repeated name.

## Why

Before this change, a name written twice in one object was reported nowhere, and which occurrence took effect depended on the section and the value: a later valid setting replaced the earlier one, a later invalid `design` limit discarded the earlier valid one and fell back to the default, a later invalid `naming` value kept the earlier one, and a section written twice merged with the first. A merged `copyright` section was validated once per occurrence, so RH0001 reported a placeholder without a matching setting that the merged configuration did hold. The user saw the later value in the file and had no way to tell which one the rules used.

RFC 8259, section 4, states that the names within an object SHOULD be unique and that software receiving an object whose names are not unique behaves unpredictably. Reporting the repeated name and fixing one rule for which occurrence counts makes the file mean one thing.

## Visible output changes

Each input is a `reihitsu.json`. Every diagnostic is RH0001, "The reihitsu.json configuration is invalid: " followed by the text shown.

A setting written twice:

```json
{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": ["B"] } }
```

- Before: not reported; RH4009 compares namespaces with `["B"]`.
- After: "The 'naming.allowedNamespaceDeclarations' setting appears more than once." on the second `"allowedNamespaceDeclarations"`; RH4009 compares namespaces with `["A"]`. The same when the second name is written with a JSON escape that decodes to the same name.

A section written twice:

```json
{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 400 } }
```

- Before: not reported; the sections merge, RH2008 uses 40 and RH2111 uses 400.
- After: "The 'design' section appears more than once." on the second `"design"`; RH2008 uses 40 and RH2111 its default of 1500.

A later invalid value:

```json
{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 0 } }
```

- Before: "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647." on `0`; RH2008 uses its default of 60.
- After: only "The 'design.maximumMethodLines' setting appears more than once." on the second `"maximumMethodLines"`; RH2008 uses 40.

A later valid value after an invalid one:

```json
{ "design": { "maximumMethodLines": 0, "maximumMethodLines": 40 } }
```

- Before: "… must be a whole number from 1 to 2147483647." on `0`; RH2008 uses 40.
- After: the same on `0`, and "The 'design.maximumMethodLines' setting appears more than once." on the second `"maximumMethodLines"`; RH2008 uses its default of 60.

A later section with its own problems:

```json
{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 80, "maximumFileLines": 900 } }
```

- Before: "Unknown configuration setting 'design.maximumFileLines'." on `"maximumFileLines"`; RH2008 uses 80.
- After: only "The 'design' section appears more than once." on the second `"design"`; RH2008 uses 40.

```json
{ "design": { "maximumMethodLines": 40 }, "design": 1 }
```

- Before: "The 'design' section must be a JSON object." on `1`.
- After: only "The 'design' section appears more than once." on the second `"design"`.

```json
{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }
```

- Before: not reported; the sections merge, RH2008 uses 40 and RH2111 uses 2.
- After: only "The 'design' section appears more than once." on the second `"design"`, not the repeated setting inside it; RH2008 uses 40 and RH2111 its default of 1500.

A `copyright` section written twice:

```json
{ "copyright": { "copyrightText": "// {company}" }, "copyright": { "company": "A" } }
```

- Before: "The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'." on the first section, although the merged configuration held `company`.
- After: the same on the first section, and "The 'copyright' section appears more than once." on the second `"copyright"`. RH8402 reports nothing, before and after, because RH0001 reports a problem.

A placeholder setting written twice:

```json
{ "copyright": { "copyrightText": "// {company}", "company": "A", "company": "B" } }
```

- Before: not reported; RH8402 expects the header `// B`.
- After: "The 'copyright.company' setting appears more than once." on the second `"company"`; RH8402 reports nothing, because RH0001 reports a problem.

A first occurrence that is invalid, followed by a valid one — the first still takes effect, so the setting or section keeps no value:

```json
{ "design": 1, "design": { "maximumMethodLines": 2 } }
```

- Before: "The 'design' section must be a JSON object." on `1`; RH2008 uses 2.
- After: the same on `1`, and "The 'design' section appears more than once." on the second `"design"`; RH2008 uses its default of 60, so a method body of three lines is no longer reported.

```json
{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }
```

- Before: "The 'naming.allowedNamespaceDeclarations' setting must be a JSON array." on `"B"`; RH4009 compares namespaces with `["B"]`.
- After: the same on `"B"`, and "The 'naming.allowedNamespaceDeclarations' setting appears more than once." on the second `"allowedNamespaceDeclarations"`; RH4009 has no list and reports nothing.

```json
{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }
```

- Before: "The 'copyright.copyrightText' setting must be a string." on `1`.
- After: the same on `1`, "The 'copyright.copyrightText' setting is required and must not be empty." on the section, and "The 'copyright.copyrightText' setting appears more than once." on the second `"copyrightText"`. RH8402 reports nothing, before and after, because RH0001 reports a problem.

RH8402 and its code fix, with a repeated name in any section — also in `design` or `naming`, and also when both occurrences are equal:

```json
{ "copyright": { "copyrightText": "// X" }, "design": { "maximumMethodLines": 40, "maximumMethodLines": 80 } }
```

- Before: RH0001 reports nothing; RH8402 reports every file that does not start with `// X`, and its code fix inserts the header.
- After: "The 'design.maximumMethodLines' setting appears more than once." on the second `"maximumMethodLines"`; RH8402 reports nothing and no code fix is offered, as with every other problem RH0001 reports. The same holds for `{ "copyright": { "copyrightText": "// X" }, "copyright": { "copyrightText": "// X" } }`.

Unchanged neighbours: `{ "naming": { "x": 1, "x": 2 } }` reports "Unknown configuration setting 'naming.x'." on each `"x"`; `{ "Copyright": {}, "Copyright": {} }` reports "Unknown configuration section 'Copyright'." on each `"Copyright"`; `{ "design": { "maximumMethodLines": 40, "MaximumMethodLines": 80 } }` reports only the unknown setting `design.MaximumMethodLines`; `{ "copyright": { "copyrightText": "// {company}", "company": "A", "Company": "B" } }` and `{ "naming": { "allowedNamespaceDeclarations": ["A", "A"] } }` are valid. The reserved `copyright.fileName` written twice keeps "The 'copyright.fileName' setting is reserved and must not be configured." on each `"fileName"`, and nothing else. A name repeated inside an object that is not a section the analyzer reads keeps only today's diagnostics: `{ "Copyright": { "x": 1, "x": 2 } }` reports only the unknown section; `{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }` reports only that `copyright.company` must be a string and that the placeholder `company` has no matching setting; `{ "naming": { "allowedNamespaceDeclarations": ["A", { "x": 1, "x": 2 }] } }` reports only that the entries must be strings.

The rule page `documentation/rules/RH0001.md` states that each section, and each property within a section, is written once, that only the first takes effect, and how to fix a repeated one.

## Decisions

### Report a known section or setting written more than once, on every later occurrence

The maintainer chose to report both a setting repeated in a section and a section repeated in the root object, each on its later name, with the texts "The '<section>.<setting>' setting appears more than once." and "The '<section>' section appears more than once.". Unknown names keep their unknown diagnostics only, names that differ in case are not repeats, a repeated array entry is not reported, and names that are equal after JSON unescaping are repeats.

### The first occurrence takes effect

The maintainer chose that a repeated occurrence is ignored as a whole — its value is not validated — and that the first occurrence takes effect. RH0001-009 applies this to sections as well: a later section's settings are neither validated nor merged.

### The reserved `copyright.fileName` keeps its own diagnostic

The maintainer chose (batch 2, question a) that `copyright.fileName` written twice is reported as reserved at each occurrence and not as appearing more than once: like an unknown name, it takes effect at no occurrence (RH0001-008).

### Names inside an object that is not a read section are not compared

The maintainer chose (batch 2, question b) that a name repeated inside an unknown section, inside a value reported as not of its expected type, or inside an array entry is not reported; only the root object and the section objects RH0001-009 reads are checked for repeated names (RH0001-008).

### A section written again is ignored as a whole

The maintainer chose (batch 2, question c) that a later occurrence of a section is ignored as a whole: only the repeated section is reported, nothing inside it — an unknown setting, a value of the wrong type, a setting repeated inside it — is reported or takes effect, and it is not merged into the first section, so each setting the first section does not hold keeps its default (RH0001-009, SHARED-LIMIT-001).

### The first occurrence takes effect even when it is invalid

The maintainer chose (batch 2, question d) that the first occurrence takes effect also when it is invalid and a later one is valid: the later one is ignored, so a `design` limit keeps its default, RH4009 has no list, and a `copyrightText` that is not a string also gets "is required and must not be empty" (RH0001-009).

## Alternatives considered

- **Report `copyright.fileName` written twice as reserved on the first and as appearing more than once on the second** — rejected: a reserved name takes effect at no occurrence, the same as an unknown name.
- **Report a name repeated inside an unknown section, a wrong-typed value, or an array entry** — rejected: the value is already reported, or ignored, as a whole.
- **Validate a later section without letting it take effect, or merge it with the first section winning** — rejected: a repeated section would then behave unlike a repeated setting, and the user would have to fix problems in a copy that has no effect.
- **Let the first valid occurrence take effect when the first is invalid** — rejected: "the first occurrence counts" is one rule a user can predict, and every repeat diagnostic then marks an occurrence without effect.

- **Report only a setting written twice; let sections merge** — rejected: a merged section is what made RH0001 report a configured placeholder as missing, and one rule for every object in the file is simpler to state and to learn.
- **Report nothing; the later value wins, as most JSON readers do** — rejected: the user cannot tell from the file which value the rules use, and today's winner was not even consistent across sections and values.
- **Report the repeated name and let the later value take effect, validated as today** — rejected: a mistake in the extra copy would discard the valid value written first, and the diagnostic would mark the occurrence that is in effect, unlike every other RH0001 diagnostic.
