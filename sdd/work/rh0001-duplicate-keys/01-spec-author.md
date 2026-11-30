Role: spec author
Commit: 25065f4540ab21b9e34c934aa46a4c2719d1375b
Verdict: shape question

No spec diff, change doc, or rule page has been written yet. The answers to the two questions below decide what the requirement covers (settings only, or sections too) and which occurrence takes effect. Both are visible outputs, so the full draft waits for them.

My prompt carried no intended fix or verdict. The issue comment under the maintainer account has the agent footer, so I treated it as a proposal. I checked its cost claim against the code (below).

## Established facts (today, at the commit above)

How I checked: a scratch file-based app (outside the repository) loads the Debug build of `Reihitsu.Analyzer.dll`, calls `ConfigurationManager.GetConfiguration` through reflection with one `reihitsu.json` additional file, and prints every error with the text its span covers, plus the loaded configuration. The 14 JSON inputs it ran are listed below. RH0001 reports the errors listed. The configuration is what RH4009, RH8402, RH2008, RH2009, and RH2111 read.

| # | Input | RH0001 reports | Configuration in effect |
|---|---|---|---|
| 1 | `{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": ["B"] } }` | nothing | `["B"]` (the issue's premise is confirmed) |
| 2 | `{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 80 } }` | nothing | 80 |
| 3 | `{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 0 } }` | "must be a whole number…" on `0` | default 60 (the valid 40 is lost) |
| 4 | `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 400 } }` | nothing | 40 and 400: the two sections merge |
| 5 | `{ "copyright": { "copyrightText": "// {company}" }, "copyright": { "company": "A" } }` | "The placeholder 'company' … has no matching setting" on the first section | text `// {company}`, `company` = `A`. The merged configuration has the placeholder the diagnostic says is missing |
| 6 | `{ "copyright": { "copyrightText": "// {company}", "company": "A", "company": "B" } }` | nothing | `company` = `B` |
| 7 | `{ "naming": { "x": 1, "x": 2 } }` | "Unknown configuration setting 'naming.x'." twice, once on each `x` | — |
| 8 | `{ "Copyright": {}, "Copyright": {} }` | "Unknown configuration section 'Copyright'." twice | — |
| 9 | `{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": "B" } }` | "must be a JSON array" on `"B"` | `["A"]` (the earlier value is kept, unlike #3) |
| 10 | same as #1, second name written `"allowedNamespaceDeclarations"` | nothing | `["B"]`: names are compared after JSON unescaping |
| 11 | `{ "design": { "maximumMethodLines": 40, "MaximumMethodLines": 80 } }` | "Unknown configuration setting 'design.MaximumMethodLines'." | 40: names are case-sensitive, so this is not a duplicate |
| 12 | `{ "copyright": { "copyrightText": "// A", "copyrightText": "// B" } }` | nothing | `// B` |
| 13 | `{ "naming": { "allowedNamespaceDeclarations": ["A"] }, "naming": 1 }` | "The 'naming' section must be a JSON object." on `1` | `["A"]` |
| 14 | `{ "naming": { "allowedNamespaceDeclarations": ["A", "A"] } }` | nothing | `["A","A"]`: a repeated array entry, not a repeated name |

Today, then, the second occurrence of a name in one object is not reported at any level. Which value wins is inconsistent: for a valid value the later one wins (#1, #2, #6, #12); for an invalid later value, `design` falls back to the default (#3) while `naming` keeps the earlier value (#9). Sections written twice merge (#4). A `copyright` section written twice is validated once per occurrence, so it can report a missing placeholder that the merged configuration does have (#5).

Cost claim in the issue comment: confirmed. `ConfigurationManager` reads the file with `Utf8JsonReader`, and each section's loop (and the root loop) sees every property name in order, so a set of names per object finds a repeated name. The issue's statement that A "needs a JSON reader that sees duplicates, which the current parse does not give" is wrong.

Reachability: any user's `reihitsu.json` reaches this through RH0001 and the rules that read the configuration, so a caller reaches the case.

RFC 8259, section 4, states "The names within an object SHOULD be unique." I verified this in the RFC text. It is a possible `Why:` for option A.

## Output questions

Both are within thoenissen/Reihitsu#1867 and decide the shape of the draft. Ask them together, as the run's first batch.

**1 · RH0001 · Configuration file must be valid — a name written twice in one object of `reihitsu.json`**

Input, a setting written twice in one section:
```json
{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": ["B"] } }
```

Input, a section written twice in the root:
```json
{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 400 } }
```

Before (`main`): neither is reported. In the first, `["B"]` is in effect. In the second, the sections merge: both 40 and 400 are in effect.

After, A (recommended): both are reported, each on its second name:
- on the second `"allowedNamespaceDeclarations"`: "The reihitsu.json configuration is invalid: The 'naming.allowedNamespaceDeclarations' setting appears more than once."
- on the second `"design"`: "The reihitsu.json configuration is invalid: The 'design' section appears more than once."

After, B: only a setting written twice is reported, as in A. A section written twice stays unreported, and the sections merge as today.

After, C: nothing is reported. The later setting wins, the sections merge, and the spec says so.

Neighbours, the same under A and B (each is today's output):
- `{ "naming": { "x": 1, "x": 2 } }` — still two "Unknown configuration setting 'naming.x'." diagnostics, and no extra "appears more than once". A name the section does not know is reported as unknown at every occurrence.
- `{ "design": { "maximumMethodLines": 40, "MaximumMethodLines": 80 } }` — not a repeated name, because names are case-sensitive. The second is reported as unknown.
- `{ "naming": { "allowedNamespaceDeclarations": ["A", "A"] } }` — not reported, because a repeated array entry is not a repeated name.

Neighbour that changes under A and B: `"allowedNamespaceDeclarations"` after `"allowedNamespaceDeclarations"` is the same name once the JSON escape is decoded, so it is reported like the first input.

Why A: one rule covers every object in the file, and a merged section is what makes today's `{ "copyright": { "copyrightText": "// {company}" }, "copyright": { "company": "A" } }` report a missing placeholder that is configured.

**2 · RH0001 · Configuration file must be valid — which occurrence takes effect when a repeated name is reported** (only if question 1 is answered A or B)

Input:
```json
{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 0 } }
```

Before (`main`): "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647." on `0`. RH2008 uses its default limit of 60.

After, A (recommended): only "The 'design.maximumMethodLines' setting appears more than once." is reported, on the second `"maximumMethodLines"`. The second occurrence is ignored as a whole, so its value is not checked, and RH2008 uses 40. With `…40, …80`, RH2008 also uses 40.

After, B: "appears more than once" is reported on the second name, and the second value is checked and takes effect as today: also "must be a whole number…" on `0`, and RH2008 uses 60. With `…40, …80`, RH2008 uses 80.

Why A: the diagnostic marks the occurrence that has no effect, the same as every other setting RH0001 reports. A mistake in the extra copy does not throw away the valid value the user wrote first.

## Internal choices

- Settled after the answer (to be written then): the full spec diff in `sdd/specs/analyzer/RH0001.md` (one new requirement, RH0001-008, or two if sections and settings get separate reasons), a change doc `sdd/changes/2026-11/rh0001-duplicate-keys.md` for A/B (for C, a clarification without a change doc), and the rule page `documentation/rules/RH0001.md` only for A/B, since what is reported changes then.
- For A or B with question 2 = A, SHARED-LIMIT-001 ("when RH0001 reports a problem with the setting's value") must be read with the duplicate occurrence as the reported one, so the first valid value stays in effect. I plan to state this in the new RH0001 requirement and to check whether SHARED-LIMIT-001's wording needs a clarifying sentence. That is wording, not output.

## Examples for the tests

None yet. The examples follow the answers. Table rows #1–#14 are the seeds for the "before" characterization that the issue's "Done when" asks for.

## Examples checked

- Rows #1–#14 above: run through `ConfigurationManager.GetConfiguration` (Debug build, commit 25065f4) with the scratch reflection app described above. The outputs are as listed. Row #10's input was written byte-exact (the `e` escape checked with `od -c`). No C# examples exist yet, so `apply-fix.sh` and `compile-fixture.sh` do not apply (RH0001 has no code fix, and its input is JSON).

## Follow-up candidates

_None._ Rows #3, #5, and #9 (an inconsistent winner, and a merged copyright section reporting a configured placeholder) are part of this issue's class, a name written twice in one object, so the answers to the questions above settle them in this run.
