# The maximum line length: `formatting.maximumLineLength` and `--max-line-length`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-002, RH0001-003, RH0001-004, RH0001-008, RH0001-009, RH0001-010, RH0001-011 (new), SHARED-LIMIT-001, SHARED-LIMIT-003 (new), FMT-PIPE-040 (new), SHARED-FIX-014 (new), CLI-001, CLI-002, CLI-022, CLI-025 (new), CLI-026 (new), CLI-027 (new); the non-goals of `formatter/pipeline.md` and `cli/reihitsu-format.md` |

## What

Reihitsu gets a maximum line length. It is the setting `maximumLineLength` of a new `formatting` section of `reihitsu.json`, a whole number of characters from 1 to 2147483647, and 150 without the section or the setting (SHARED-LIMIT-003):

```json
{ "formatting": { "maximumLineLength": 120 } }
```

- RH0001 knows the `formatting` section and its one setting, and reports an unknown setting, an invalid value, a section that is not an object, and a repeated section or setting as it reports them in the `design` section (RH0001-004, RH0001-008, RH0001-011).
- The formatting entry points take a maximum line length from their caller and use 150 when the caller passes none; the formatting context every phase reads carries the value, and the formatted output is the same for every value (FMT-PIPE-040). The formatter itself still reads no configuration (FMT-PIPE-009). The Playground passes none and formats with 150.
- The code fixes that format through the formatter pass the length of the `reihitsu.json` the analyzers of their project load, with the defaults the rules' limits have (SHARED-LIMIT-001, SHARED-FIX-014).
- `reihitsu-format` passes, for each file, the length of the nearest `reihitsu.json` in the file's directory or above it, by the rules the code fixes follow (CLI-026); it warns on standard error when that file's `formatting` section, or the file as a whole, has a problem RH0001 reports (CLI-027); and the new option `--max-line-length <length>` overrides it for every file of the run (CLI-025). Reading `reihitsu.json` leaves the CLI's non-goals; reading any other setting of it stays one.
- No analyzer reports an over-long line, and nothing wraps: no formatted file and no code-fix result changes.

The examples of RH0001, SHARED-LIMIT-001, and RH2009 that used `"formatting": 1` as an unknown section now use `"layout": 1`, because `formatting` is a known section; the RH0001-010 examples' columns move with the shorter name.

The CLI's README documents the option and the configuration file.

## Why

The formatter cannot wrap a line because it is long while it has no limit (thoenissen/Reihitsu#2176). The limit has to exist, and reach every formatting entry point from every host, before the work that wraps lines can use it; this change carries it there and changes no output, so the wrapping work can specify what the limit changes on its own.

The maintainer decided the setting, its default, the CLI's lookup and option, and the code fixes' source in the 1.9.0 question round (question 2, answer A), restated in thoenissen/Reihitsu#2227.

## Visible output changes

### 1. RH0001 · `reihitsu.json` configuration must be valid — the `formatting` section is known

| `reihitsu.json` | Before (`main`) | After |
|---|---|---|
| `{ "formatting": { "maximumLineLength": 120 } }` | "The reihitsu.json configuration is invalid: Unknown configuration section 'formatting'." on `"formatting"` | not reported |
| `{ "formatting": { } }` | the same unknown section | not reported |
| `{ "formatting": { "maximumLineLength": 0 } }` | the same unknown section | "The reihitsu.json configuration is invalid: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647." on `0`; the same for `"120"`, `null`, `-1`, `120.0`, `1.2e2`, `2147483648` |
| `{ "formatting": { "maximumLineWidth": 120 } }` | the same unknown section | "The reihitsu.json configuration is invalid: Unknown configuration setting 'formatting.maximumLineWidth'." on `"maximumLineWidth"` |
| `{ "formatting": 150 }` | the same unknown section | "The reihitsu.json configuration is invalid: The 'formatting' section must be a JSON object." on `150` |
| `{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 100 } }` | the same unknown section | "The reihitsu.json configuration is invalid: The 'formatting.maximumLineLength' setting appears more than once." on the second `"maximumLineLength"` |
| `{ "formatting": { }, "formatting": { } }` | the same unknown section on each `"formatting"` | "The reihitsu.json configuration is invalid: The 'formatting' section appears more than once." on the second `"formatting"` |
| `{ "Formatting": { } }` | "Unknown configuration section 'Formatting'." | unchanged: section names are case-sensitive |

The rows are complete for the section's own problems; every other problem of the file is reported as before.

### 2. CLI · the new option `--max-line-length <length>`

| Input | Before (`main`) | After |
|---|---|---|
| `reihitsu-format --check --max-line-length 120 src/` | `Unknown option: --max-line-length` and the usage text on standard error, exit code 2 | `src/` is checked with the maximum line length 120; output and exit code are those of `reihitsu-format --check src/` |
| `reihitsu-format --check --max-line-length 0 src/` (also `-1`, `+120`, ` 120`, `wide`, `120.5`, `2147483648`) | `Unknown option: --max-line-length` …, exit code 2 | `Invalid value for --max-line-length: '0'. Expected a whole number of 1 or more.` and the usage text on standard error, exit code 2 |
| `reihitsu-format --check src/ --max-line-length` | `Unknown option: --max-line-length` …, exit code 2 | `Missing value for --max-line-length.` and the usage text on standard error, exit code 2 |
| `reihitsu-format --check --max-line-length 100 --max-line-length 120 src/` | `Unknown option: --max-line-length` …, exit code 2 | checked with 120; output as without the option |
| `reihitsu-format --help` | the usage text without the option | the usage text with these two lines after `--max-parallelism`: |

```text
  --max-line-length <length>
               Maximum line length (default: formatting.maximumLineLength of the nearest reihitsu.json, or 150)
```

### 3. CLI · `reihitsu.json` next to the formatted files

```shell
reihitsu-format --check src/
```

with `src/reihitsu.json` holding `{ "formatting": { "maximumLineLength": 120 } }`, or no `reihitsu.json` at all.

Before (`main`): the file is not read; the output and the exit code follow from the C# files alone.

After: the file is read and the maximum line length 120 is passed to the formatter for the files below `src/`; the output and the exit code are unchanged.

A nearest `reihitsu.json` that RH0001 reports for the maximum line length is named in a warning on standard error (CLI-027). `/work/src/A.cs` needs no formatting; before (`main`) the file is not read in every row, nothing is written to standard error, and the exit code is 0. After, every row writes `0 of 1 file(s) need formatting.` and exits with code 0:

| `/work/src/reihitsu.json` | After: standard error | Length |
|---|---|---|
| absent, `{ "formatting": { "maximumLineLength": 120 } }`, or `{ "formatting": { "maximumLineLength": 120 }, "naming": 1 }` | nothing | 150, 120, 120 |
| `{ "Formatting": { "maximumLineLength": 120 } }` | nothing (not the `formatting` section) | 150 |
| `{ "formatting": { "maximumLineLength": 0 } }` | `Warning: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647. Using the maximum line length 150.` | 150 |
| `{ "formatting": 150 }` | `Warning: /work/src/reihitsu.json: The 'formatting' section must be a JSON object. Using the maximum line length 150.` | 150 |
| `{ "formatting": { "maximumLineWidth": 120 } }` | `Warning: /work/src/reihitsu.json: Unknown configuration setting 'formatting.maximumLineWidth'. Using the maximum line length 150.` | 150 |
| `{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 0 } }` | `Warning: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting appears more than once. Using the maximum line length 120.` | 120 |
| `{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }` | the setting's warning for `0`, then the warning that it appears more than once, each ending `Using the maximum line length 150.` | 150 |
| `{ "formatting": { }, "formatting": { "maximumLineLength": 120 } }` | `Warning: /work/src/reihitsu.json: The 'formatting' section appears more than once. Using the maximum line length 150.` | 150 |
| empty | `Warning: /work/src/reihitsu.json: The configuration file must not be empty or whitespace-only. Using the maximum line length 150.` | 150 |
| `{ } junk`, or `{ "formatting": { "maximumLineLength": 120 }, "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` | `Warning: /work/src/reihitsu.json: The configuration file contains invalid JSON syntax. Using the maximum line length 150.` | 150 |
| `{ "formatting": { "maximumLineLength": 120 } }` with a UTF-8 byte order mark | nothing | 120 |
| no read permission, or bytes that are not valid UTF-8 | `Warning: /work/src/reihitsu.json: the file could not be read (<message>). Using the maximum line length 150.` | 150 |
| any row, with `--max-line-length 100` | nothing; the file is not read | 100 |

The warnings of a configuration file are written once per run, before the lines of the first file in selection order that is formatted with it, so `--max-parallelism 1` and `--max-parallelism 4` write the same lines; after the confirmation question of a large write run, and none when the user aborts; and none when every file that would use it is skipped before formatting (generated, syntax errors, not decodable, hidden code). A `Reihitsu.json` is not found on a case-sensitive file system.

### 4. Formatted output and code-fix results

None — no formatted file, no Playground output, and no code-fix result changes (FMT-PIPE-040).

## Decisions

### The setting, its default, and who reads it — maintainer, 1.9.0 question round, question 2, answer A

`reihitsu.json` gets a `formatting` section with `maximumLineLength`, default 150. The CLI reads the nearest `reihitsu.json` above each file, and `--max-line-length <n>` overrides it. The code fixes read the file the analyzers read. RH0001 reports an invalid value as it reports other invalid settings; no analyzer reports an over-long line; nothing is wrapped and formatted output does not change.

### A nearest `reihitsu.json` that cannot give the limit is a warning — maintainer, batch 1, question 1, answer B2

The CLI uses the length SHARED-LIMIT-001 gives, writes `Warning: <path>: <problem> Using the maximum line length <n>.` on standard error for every problem RH0001 reports for the file as a whole or on its `formatting` section — also when the section still gives a valid length — and `the file could not be read (<message>).` as the problem for a file it cannot read or decode, and keeps the exit code (CLI-027). The warnings are written once per configuration file, with the first file formatted with it. The rejected options were a silent fallback (A), warning only when no length is taken (B), and an error per file with exit code 2 (C), which the issue's "follows the CLI spec's existing error handling" (CLI-016) would have read as.

### The RH0001 texts of the `formatting` section — maintainer, batch 1, question 2, answer A

As listed under visible output change 1: the texts of the `design` section with the section and setting names of `formatting` (RH0001-004, RH0001-008, RH0001-011).

### The option `--max-line-length` — maintainer, batch 1, question 3, answer A

As listed under visible output change 2: checked like `--max-parallelism` (CLI-023) — the digits `0`–`9` only, from 1 to 2147483647, the same message shapes and exit code — the last of several values wins, and the usage text gains the two lines shown (CLI-002, CLI-025). The range is the one RH0001 accepts for the setting, so every length the file can hold can be given on the command line.

### The nearest `reihitsu.json` is found by its exact name

The search starts in the file's directory and goes up to the root of the file system, through the directories of the path the CLI selected, without resolving links (as CLI-024 compares paths). Each directory is probed for the exact name `reihitsu.json`: comparing names case-insensitively, as RH0001-001 does among a project's additional files, would need every directory above every file listed on a case-sensitive file system, and a directory that cannot be listed would be a case of its own. The nearest file decides alone: a file further up is not read once a nearer one is found, also when the nearer one gives no value, so two projects' configurations never mix.

### The CLI takes the value by the rules the code fixes follow

CLI-026 references SHARED-LIMIT-001 and SHARED-LIMIT-003, whose subject now includes the CLI, rather than restating them, so the CLI and the code fixes pass the same length for every content of the same file — a problem elsewhere in the file does not touch a valid setting, and a file RH0001 reports as invalid JSON gives 150 to both. The CLI reads the file as it reads a C# file (CLI-009), so a byte order mark is honored, and a file whose bytes are not valid in its encoding cannot be read and gives 150.

### What the formatter requirement can be tested by

FMT-PIPE-040 states that the formatting context of the run, and every copy of it, carries the value, rather than that the value "reaches every phase": the context is what every phase reads, and a test can check it for each entry point and for the copy that carries the parts of the layout-only mode, while the output cannot show the value.

### The entry points that take the length

The five entry points that format code take it: `FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync`. `OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync` do not: ordering usings has no line length, and wrapping documentation comments is not part of the line-wrapping work this change prepares.

### The RH0001 rule page stays as it is

The page names no section and states that only known sections and properties are accepted; that stays true. The CLI's README documents the setting and the option.

## Alternatives considered

- **The CLI reads the `reihitsu.json` of the project file (`AdditionalFiles`)** — rejected: the CLI formats files without a project and does not evaluate project files (its non-goals), and the maintainer chose the nearest file.
- **Merging every `reihitsu.json` from the file up to the root** — rejected: a value from a file further up would apply a second project's configuration where the nearer file is silent, and RH0001 validates each file on its own.
- **`--max-line-length 0` for "no limit"** — rejected: the setting has no such value, and the option would accept what the file rejects.
- **An analyzer that reports an over-long line** — rejected by the maintainer's answer.
- **Matching `reihitsu.json` case-insensitively in the CLI, as RH0001-001 matches it** — rejected: on a case-sensitive file system it needs every directory above every file listed, and adds the undecided case of a directory that cannot be listed; the difference shows only for a misspelled case of the name.
