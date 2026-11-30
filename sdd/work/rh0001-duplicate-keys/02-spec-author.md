Role: spec author
Commit: b7a41e4
Verdict: spec written

My prompt carried no intended fix or verdict. It quoted the maintainer's answer "1a 2a", which matches the `Maintainer answers` section of `00-lead.md` (1A, 2A). I wrote the draft on that answer.

Files:
- `sdd/specs/analyzer/RH0001.md` — RH0001-008 and RH0001-009 added; one word in the `Why:` of RH0001-007 clarified.
- `sdd/specs/shared/configured-limits.md` — SHARED-LIMIT-001 changed (first-occurrence sentence and examples); `Uses` gains RH0001-009.
- `sdd/specs/requirement-ids.txt` — RH0001-008 and RH0001-009 inserted after RH0001-007.
- `sdd/changes/2026-11/rh0001-duplicate-keys.md` — change doc, `Status: Draft`.
- `documentation/rules/RH0001.md` — Description, Why, and How to fix now say that each section and property is written once and that only the first takes effect. Examples unchanged.

There are no resource texts. RH0001's problem texts are string literals in `ConfigurationManager`, not entries of the two resource files, so the two new texts ("The '…' section appears more than once.", "The '….…' setting appears more than once.") belong to the implementer. They are stated in RH0001-008.

## Changed requirements

- RH0001-008 — A section or setting written more than once is reported — added
- RH0001-009 — The first occurrence of a section or setting takes effect — added
- SHARED-LIMIT-001 — A setting without a valid value keeps its default — changed: the setting's value is that of its first occurrence in the first `design` section. A later occurrence is a problem "elsewhere". Three examples added.
- RH0001-007 — The `design` section holds the line and complexity limits — clarified, `Why:` only: "A setting whose value the analyzer reports keeps its default". The old wording ("A setting the analyzer reports") would be false for `40, 0`, which reports the repeated setting and keeps 40.

## Examples for the tests

- RH0001-008: setting twice (diagnostic on the second name); three occurrences (second and third reported); the escaped second name `"allowedNamespac\u0065Declarations"` (written byte-exact in the spec; write the fixture with a quoted here-document and check with `rg`); section twice; placeholder `company` twice; `company`/`Company` valid; unknown `naming.x` twice and `Copyright` twice (unknown at each occurrence, nothing more); `design` with `MaximumMethodLines`; repeated array entry valid.
- RH0001-009: `40, 0` (only the repeat, 40 in effect); `40, 80` (40); `0, 40` (range diagnostic on `0` plus the repeat, default 60); a later `design` section with an unknown setting (only the repeat, 40, RH2111 default 1500); `"design": 1` after a section (only the repeat); RH4009 with `["A"]` then `["B"]` (uses `["A"]`); a `copyright` section twice (repeat plus missing placeholder on the first section).
- SHARED-LIMIT-001: the three new configurations with RH2008 and `N` (reported against 2 with `2, 0` and with a later section `80`; not reported with `0, 2`).

`RequirementCoverageTests` will fail for RH0001-008 and RH0001-009 until the test implementer tags covering tests. RH0001 is an enforced spec.

## Examples checked

The examples are JSON inputs to `ConfigurationManager`, not C#, so `apply-fix.sh` and `compile-fixture.sh` do not apply. RH0001 has no code fix. I used the scratch reflection probe from `01-spec-author.md`, which loads the Debug `Reihitsu.Analyzer.dll`, built at 25065f4; the analyzer sources have not changed since. It ran today's ("before") output for every input in the change doc. The rows already in `01-spec-author.md` were not repeated. New inputs and today's results:
- `{ "design": { "maximumMethodLines": 0, "maximumMethodLines": 40 } }` — range error on `0`; 40 in effect.
- `{ "design": { "maximumMethodLines": 40 }, "design": 1 }` — "The 'design' section must be a JSON object." on `1`; 40 in effect.
- `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 80, "maximumFileLines": 900 } }` — unknown `design.maximumFileLines`; 80 in effect.
- `{ "copyright": { "copyrightText": "// {company}", "company": "A", "Company": "B" } }` — nothing reported; two placeholders.
- three `allowedNamespaceDeclarations` — nothing reported; `["C"]` in effect.
- `{ "design": { "maximumMethodLines": 2, "maximumMethodLines": 0 } }` — range error on `0`; default in effect.
- `{ "copyright": { … "fileName": "x", "fileName": "y" … } }` — reserved reported twice, once on each name (see output question 1).
- `{ "Copyright": { "x": 1, "x": 2 } }` — only unknown section; `{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }` — "must be a string" on the object, plus the missing placeholder (see output question 2).
- `{ "copyright": { "copyrightText": "// {company}", "company": "A", "company": 1 } }` — "must be a string" on `1`; `A` in effect.

The "after" outputs are not built yet. They follow from the maintainer's answers 1A and 2A. I ran `rg -P` for a repeated name in any JSON example under `sdd/specs`, `documentation`, and `tests`. Only the new RH0001 and SHARED-LIMIT examples match, so no other example has become stale.

I ran `scripts/test.sh --project architecture`; the result is in *Whole-tree checks* below.

## Output questions

Both are within thoenissen/Reihitsu#1867 and neither blocks the draft. RH0001-008's coverage sentence leaves both cases out: it covers the known sections, the settings the sections accept, and the unknown names among them, and `fileName` is reserved, not accepted. Ask them in the batch before the test implementer. No test may assert either case until they are answered.

**1 · RH0001 · Configuration file must be valid — the reserved `copyright.fileName` written twice**

Input:
```json
{ "copyright": { "copyrightText": "// {company} {fileName}", "company": "A", "fileName": "x", "fileName": "y" } }
```

Before (`main`): "The 'copyright.fileName' setting is reserved and must not be configured." on each `"fileName"`, twice.

After, A (recommended): unchanged: the reserved diagnostic on each `"fileName"`, and no "appears more than once".

After, B: "The 'copyright.fileName' setting is reserved and must not be configured." on the first `"fileName"`, and "The 'copyright.fileName' setting appears more than once." on the second.

Why A: like an unknown name, a reserved name takes effect at no occurrence, so the diagnostic at each occurrence already says everything. This is the rule the maintainer chose for unknown names.

**2 · RH0001 · Configuration file must be valid — a name repeated inside a value that is not a section**

Input:
```json
{ "Copyright": { "x": 1, "x": 2 } }
```
```json
{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }
```

Before (`main`): the first reports only "Unknown configuration section 'Copyright'.". The second reports "The 'copyright.company' setting must be a string." on the object and "The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'." on the section.

After, A (recommended): unchanged. The content of an unknown section, or of a value that is already reported as having the wrong type, is not read, so a name repeated inside it is not reported. The same holds for an object inside the `allowedNamespaceDeclarations` array, such as `["A", { "x": 1, "x": 2 }]`.

After, B: each also reports an "appears more than once" diagnostic on the second `"x"`.

Why A: the value is already reported as a whole, and a second diagnostic inside it points at a detail of something the user has to replace anyway.

## Internal choices

- Two requirements instead of one. RH0001-008 covers what is reported and RH0001-009 covers which occurrence takes effect, because they are two decisions with different reasons. The alternative was one requirement for both.
- One requirement covers sections and settings, because they share one reason. The alternative was separate requirements for sections and settings.
- I applied the maintainer's 2A ("ignored as a whole, its value not checked") to a repeated section as well: the later section's settings are neither validated nor merged. Its consequences are listed as visible output changes in the change doc: an unknown setting inside the second `design` is no longer reported, and `"design": 1` after a section reports only the repeat. I read them as following from 2A, not as a new question. The lead may still put them to the maintainer with the batch.
- SHARED-LIMIT-001 gets a sentence and examples, not only a reference. The alternative was to leave it as it is and rely on RH0001-009. That would leave it ambiguous whether the repeated occurrence counts as "a problem with the setting's value".
- The rule page is updated. A repeated section or setting is newly reported in the normal case, and the user needs to know that only the first takes effect. The examples stay unchanged.
- I used `json` blocks, not `csharp` blocks, in the change doc, because the input is `reihitsu.json` (RH0001's spec already does this).

## Follow-up candidates

_None._

## Whole-tree checks

`scripts/test.sh --project architecture` (Release, on the working tree with these edits): 280 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, with "RH0001-008: no test covers it" and "RH0001-009: no test covers it". This is expected until the test implementer adds tagged tests. All other checks pass: the ledger, the `Uses` rows including RH0001-009 in SHARED-LIMIT, the spec structure, and the rule-page conventions.
