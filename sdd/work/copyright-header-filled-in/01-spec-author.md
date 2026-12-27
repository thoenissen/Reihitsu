Role: spec author
Commit: 9bcd38ba
Verdict: shape question

The issue does not fix which headers count as "comments throughout", and judging the filled-in header also changes configurations the issue does not name. Each answer gives RH0001-006 a different normative sentence, so no spec or change doc is written yet. The full draft follows on the answers.

## Changed requirements

_None yet._ Planned: RH0001-006 changed, one change doc (`sdd/changes/2026-12/`), and RH8402-005 clarified for the file-name case under *Internal choices*.

## Examples for the tests

_None yet._

## Examples checked

Run on 9bcd38ba with `RH8402 <dir> --config <file>` through the `apply-fix` runner (built once with `scripts/apply-fix.sh`), input `namespace N;` in `C.cs`, LF and CRLF with the same status. `no-diagnostic` for a rejected configuration means RH8402 is off.

| # | `copyright` section | Result today |
|---|---|---|
| 1 | `"// {company}"`, `"A\nB"` | `invalid-result`; writes `// A`, `B` |
| 2 | `"/* a */ b /* c */"` | `invalid-result`; writes it as is |
| 3 | `"/* {company} */"`, `"A */ B /* C"` | `invalid-result`; writes `/* A */ B /* C */` |
| 4 | `"/*/"` | `invalid-result`; an unclosed comment |
| 5 | `"/* a */\n#region x */"` | `invalid-result`; writes a directive |
| 6 | `"/* a */ b // c */"` | `invalid-result` |
| 7 | `"// {company}"` with `"Example"`, `"A\n// B"`, or `"A\n"`; `"/// {company}"`; `"// {fileName}"` | `fixed` |
| 8 | `"/* {company} */"`, `"A\nB"` | `fixed`; one comment on two lines |
| 9 | `"/* a */ /* c */"`, `"/* a *//* c */"`, `"/* a */\n\n/* c */"`, `"/* a */\n// b\n/* c */"` | `fixed` |
| 10 | `"{header}"`, `"// A"`; `"/* {company}"`, `"A */"`; `"{company}"`, `""` | rejected by RH0001 |
| 11 | `"// {company}\n// c"`, `"A\n"` | `fixed`; writes `// A`, an empty line, `// c` |
| 12 | `"// a\n\n// c"`, `"// a\n/* c */"`, `"/* a */ // c"`, `"// a\n  // c"` | rejected by RH0001 |
| 13 | `"// {fileName}"` in a file whose name holds U+2028 or `\n` | `invalid-result`; writes the rest of the name as code |

- The real CLI, `scripts/format.sh --check`: rows 1 and 11 process the file without a configuration error; row 10 (`{header}`) writes the `Error:` line and exits with code 2.
- `scripts/format.sh` turns `// a`, `  // c` into `// a`, `// c`, and two empty lines between comments into one. A header configured in one of those forms would be undone by the formatter and reported again by RH8402.
- `dotnet build` compiles a file whose name holds U+2028; for a name with `\n` it fails with CS2001.

## Output questions

In all three questions, "error" means that RH0001 reports `The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.` on the `copyright` section, RH8402 reports no file, and `reihitsu-format` writes the problem as `Error: <path>: …` and exits with code 2. "Accepted" means that RH0001 reports nothing and the RH8402 fix writes the header shown. The rows are examples; the rule under each table is what is decided. Questions 2 and 3 only matter with 1A.

**1 · RH0001 · Configuration file must be valid — a header that is not a comment once filled in**

| `copyright` section | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `{ "copyrightText": "// {company}", "company": "A\nB" }` | accepted; the fix writes `// A` and a second line `B`, which does not compile | error | as before |
| `{ "copyrightText": "/* a */ b /* c */" }` | accepted; the fix writes `/* a */ b /* c */`, which does not compile | error | as before |
| `{ "copyrightText": "/* {company} */", "company": "A */ B /* C" }` | accepted; the fix writes `/* A */ B /* C */`, which does not compile | error | as before |
| `{ "copyrightText": "/*/" }` | accepted; the fix writes a comment that never closes | error | as before |
| `{ "copyrightText": "// {company}", "company": "Example" }` | accepted, `// Example` | accepted | accepted |
| `{ "copyrightText": "// {company}", "company": "A\n// B" }` | accepted, `// A` and `// B` | accepted | accepted |
| `{ "copyrightText": "/* a */ /* c */" }` | accepted | accepted | accepted |

Rule of A: the header is checked after its placeholders are filled in, and nothing but comments, white space, and line breaks may stand in it.

Why A: the error names the cause, while today the fix writes code that does not compile.

**2 · RH0001 · Configuration file must be valid — a header that is a comment only once filled in**

| `copyright` section | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `{ "copyrightText": "{header}", "header": "// A" }` | error | accepted, `// A` | error |
| `{ "copyrightText": "/* {company}", "company": "A */" }` | error | accepted, `/* A */` | error |
| `{ "copyrightText": "{header}", "header": "A" }` | error | error | error |
| `{ "copyrightText": "{header}", "header": "" }` | error | error | error |

Rule of A: only the filled-in header counts. Rule of B: the text must look like a comment both before and after it is filled in.

Why A: the header written to the files is a valid comment, so there is nothing to report.

**3 · RH0001 · Configuration file must be valid — empty lines and mixed comment styles in a `//` header**

| `copyright` section | Header | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| `{ "copyrightText": "// {company}\n// c", "company": "A\n" }` | `// A`, an empty line, `// c` | accepted | error | accepted | accepted |
| `{ "copyrightText": "// a\n\n// c" }` | `// a`, an empty line, `// c` | error | error | accepted | error |
| `{ "copyrightText": "// a\n/* c */" }` | `// a`, `/* c */` | error | error | accepted | error |
| `{ "copyrightText": "/* a */ // c" }` | `/* a */ // c` | error | error | accepted | error |
| `{ "copyrightText": "// a\n  // c" }` | `// a`, an indented `// c` | error | error | accepted | error |
| `{ "copyrightText": "/* a */\n\n/* c */" }` | `/* a */`, an empty line, `/* c */` | accepted | accepted | accepted | accepted |

Rule of A: today's two forms stay — every line starts with `//`, or the header starts with `/*` and ends with `*/` — and apply to the filled-in header. Rule of B: every header that holds only comments is accepted. Rule of C: today's two forms apply to the text as written, and the filled-in header must hold only comments. C needs the text as written to have one of the two forms, so it goes only with 2B; 2A goes with 3A or 3B.

Why A: the same header gets the same answer whether it is written directly or comes from a value. It newly rejects the first row, which works today. B would accept headers that the formatter changes, such as the indented one, which RH8402 would then report again after every format.

Recommended together: 1A, 2A, 3A.

## Internal choices

- **Shape question before the draft.** Alternative: draft on 1A, 2A, 3A and ask with the change doc.
- **The filled-in header is the one RH8402-002 derives, with `{fileName}` left as written**, because the configuration check knows no file. A placeholder without a setting also stays as written, and is reported as today. Alternative: fill in a sample file name; no difference for a name without a line break.
- **A file name that breaks the header (row 13) withholds the RH8402 fix for that file; the diagnostic stays.** SHARED-FIX-003 already demands it, the class is rare, and the check is the one RH0001-006 states, applied to that file's header, so nothing visible is in question. RH8402-005 will say so by its cause: the header filled in for the file does not meet RH0001-006. Alternative: leave it out, which misses the issue's "Done when".
- **"Comment" is decided by how C# reads the header**, not by its first and last characters, so rows 4 to 6 are rejected by the same sentence as the issue's cases. Documentation comments count as comments, as today.
- **The rule pages stay unchanged**: a corner case of the configuration, not the normal case. The message text stays.

## Follow-up candidates

_None._
