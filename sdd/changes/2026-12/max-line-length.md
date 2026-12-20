# The maximum line length: `formatting.maximumLineLength` and `--max-line-length`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-002, RH0001-003, RH0001-004, RH0001-008, RH0001-009, RH0001-010, RH0001-011 (new), SHARED-LIMIT-001, SHARED-LIMIT-003 (new), FMT-PIPE-040 (new), SHARED-FIX-014 (new), CLI-001, CLI-002, CLI-017, CLI-025 (new), CLI-026 (new), CLI-027 (new); the non-goals of `formatter/pipeline.md` and `cli/reihitsu-format.md` |

## What

Reihitsu gets a maximum line length. It is the setting `maximumLineLength` of a new `formatting` section of `reihitsu.json`, a whole number of characters from 1 to 2147483647, and 150 without the section or the setting (SHARED-LIMIT-003):

```json
{ "formatting": { "maximumLineLength": 120 } }
```

- RH0001 knows the `formatting` section and its one setting, and reports an unknown setting, an invalid value, a section that is not an object, and a repeated section or setting as it reports them in the `design` section (RH0001-004, RH0001-008, RH0001-011).
- The formatting entry points take a maximum line length from their caller and use 150 when the caller passes none; the formatting context every phase reads carries the value, and the formatted output is the same for every value (FMT-PIPE-040). The formatter itself still reads no configuration (FMT-PIPE-009). The Playground passes none and formats with 150.
- The code fixes that format through the formatter do not read the setting: they pass the largest length, 2147483647, so that a code fix never adds a line break because a line is long (SHARED-FIX-014).
- `reihitsu-format` passes, for each file, the length of the nearest `reihitsu.json` in the file's directory or above it (CLI-026); before it reads any file, it checks the nearest `reihitsu.json` of every selected file and stops the run with exit code 2, naming every problem, when RH0001 reports a problem in one of them or one cannot be read (CLI-027); and the new option `--max-line-length <length>` overrides the length for every file of the run, and no `reihitsu.json` is read (CLI-025). Reading `reihitsu.json` leaves the CLI's non-goals; taking any other setting from it stays one.
- No analyzer reports an over-long line, and nothing wraps: no formatted file and no code-fix result changes.

The examples of RH0001, SHARED-LIMIT-001, and RH2009 that used `"formatting": 1` as an unknown section now use `"layout": 1`, because `formatting` is a known section; the RH0001-010 examples' columns move with the shorter name.

The CLI's README documents the option and the configuration file.

## Why

The formatter cannot wrap a line because it is long while it has no limit (thoenissen/Reihitsu#2176). The limit has to exist, and reach every formatting entry point from every host, before the work that wraps lines can use it; this change carries it there and changes no output, so the wrapping work can specify what the limit changes on its own.

The maintainer decided the setting, its default, the CLI's lookup and option in the 1.9.0 question round (question 2, answer A), restated in thoenissen/Reihitsu#2227, and in this run that an invalid configuration stops the CLI and that code fixes never wrap.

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

A `reihitsu.json` in which RH0001 reports a problem stops the run before any file is read (CLI-027). `/work/src/A.cs` needs no formatting; before (`main`) the file is not read in every row, nothing is written to standard error, standard output is `0 of 1 file(s) need formatting.`, and the exit code is 0:

| `/work/src/reihitsu.json` | After: standard error | After: exit code |
|---|---|---|
| absent, `{ "formatting": { "maximumLineLength": 120 } }`, or the same after a UTF-8 byte order mark | nothing; standard output unchanged; length 150, 120, 120 | 0 |
| `{ "formatting": { "maximumLineLength": 120 }, "naming": 1 }` | `Error: /work/src/reihitsu.json: The 'naming' section must be a JSON object.` | 2 |
| `{ "Formatting": { "maximumLineLength": 120 } }` | `Error: /work/src/reihitsu.json: Unknown configuration section 'Formatting'.` | 2 |
| `{ "formatting": { "maximumLineLength": 0 } }` | `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.` | 2 |
| `{ "formatting": 150 }` | `Error: /work/src/reihitsu.json: The 'formatting' section must be a JSON object.` | 2 |
| `{ "formatting": { "maximumLineWidth": 120 } }` | `Error: /work/src/reihitsu.json: Unknown configuration setting 'formatting.maximumLineWidth'.` | 2 |
| `{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 0 } }` | `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting appears more than once.` | 2 |
| `{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }` | the setting's error for `0`, then the error that it appears more than once | 2 |
| `{ "formatting": { }, "formatting": { "maximumLineLength": 120 } }` | `Error: /work/src/reihitsu.json: The 'formatting' section appears more than once.` | 2 |
| `[ ]` | `Error: /work/src/reihitsu.json: The configuration root must be a JSON object.` | 2 |
| empty | `Error: /work/src/reihitsu.json: The configuration file must not be empty or whitespace-only.` | 2 |
| `{ } junk`, or `{ "formatting": { "maximumLineLength": 120 }, "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` | `Error: /work/src/reihitsu.json: The configuration file contains invalid JSON syntax.` | 2 |
| no read permission, or bytes that are not valid UTF-8 | `Error: /work/src/reihitsu.json: the file could not be read (<message>).` | 2 |
| any row, with `--max-line-length 100` | nothing; the file is not read; length 100 | 0 |

In every row with exit code 2, standard output is empty — no line for any file and no summary — and no file is read, formatted, or written; the same holds without `--check`, with `--dry-run`, with `--force`, and when the only file below the configuration file is skipped (`A.g.cs`, or a file with syntax errors). A write run over more than 25 files does not ask for confirmation. With several configuration files with problems, the lines follow the files' full paths in ordinal order, and within a file the positions of its problems. A `Reihitsu.json` is not found on a case-sensitive file system.

### 4. Formatted output and code-fix results

None — no formatted file, no Playground output, and no code-fix result changes (FMT-PIPE-040). A code fix passes the length 2147483647 whatever `reihitsu.json` holds (SHARED-FIX-014); the result is the same for every length.

## Decisions

### The setting, its default, and who reads it — maintainer, 1.9.0 question round, question 2, answer A

`reihitsu.json` gets a `formatting` section with `maximumLineLength`, default 150. The CLI reads the nearest `reihitsu.json` above each file, and `--max-line-length <n>` overrides it. The code fixes read the file the analyzers read — this part is replaced by the batch 4 answer below. RH0001 reports an invalid value as it reports other invalid settings; no analyzer reports an over-long line; nothing is wrapped and formatted output does not change.

### A configuration file with a problem stops the CLI — maintainer, batches 2 and 3

In batch 1 the maintainer chose B2: a warning on standard error per problem and the default length. When the case of a file the formatter refuses as unsupported was asked (batch 2), the maintainer replaced it with a rule of their own: when the configuration is not right, the CLI stops at once, because in the worst case every file would be formatted wrong. Batch 3 confirmed the rule with these answers:

1. **A** — an invalid configuration stops the run before any file is read, formatted, or written: one `Error: <path>: <problem>` line per problem of every bad configuration file, in path order, on standard error; exit code 2; no summary line and no confirmation question; the same in `--check` and `--dry-run` (CLI-017, CLI-027).
2. **A** — every problem RH0001 reports in the file stops the run: also `Formatting`, problems only in other sections, an unreadable or non-UTF-8 file, an empty file, and `[ ]`.
3. **A** — the nearest `reihitsu.json` of every selected `.cs` file is checked first, the files the CLI later skips included.
4. **A** — with `--max-line-length`, no configuration file is read and none stops the run. The maintainer noted that this holds while the maximum line length is the only setting the CLI takes from the file, and would change once there are more.

B2 and its warnings, the earlier options A (silent default), B (warning only when no length is taken), and C (an error per file), and the question of the unsupported file are superseded: the run stops before any file reaches the formatter.

### Code fixes never wrap — maintainer, batches 3 and 4

Asked in batch 3 how a code fix takes the length, the maintainer proposed that code fixes do not wrap at all; batch 4 confirmed it as **1A**: a code fix adds no line break because a line is long. A code fix passes the largest length, 2147483647, whatever `reihitsu.json` holds — 120, nothing, or an invalid value — and does not read the setting (SHARED-FIX-014). This replaces the code-fix part of the 1.9.0 answer. RH0001 and the CLI stay as answered.

### The RH0001 texts of the `formatting` section — maintainer, batch 1, question 2, answer A

As listed under visible output change 1: the texts of the `design` section with the section and setting names of `formatting` (RH0001-004, RH0001-008, RH0001-011).

### The option `--max-line-length` — maintainer, batch 1, question 3, answer A

As listed under visible output change 2: checked like `--max-parallelism` (CLI-023) — the digits `0`–`9` only, from 1 to 2147483647, the same message shapes and exit code — the last of several values wins, and the usage text gains the two lines shown (CLI-002, CLI-025). The range is the one RH0001 accepts for the setting, so every length the file can hold can be given on the command line.

### The nearest `reihitsu.json` is found by its exact name

The search starts in the file's directory and goes up to the root of the file system, through the directories of the path the CLI selected, without resolving links (as CLI-024 compares paths). Each directory is probed for the exact name `reihitsu.json`: comparing names case-insensitively, as RH0001-001 does among a project's additional files, would need every directory above every file listed on a case-sensitive file system, and a directory that cannot be listed would be a case of its own. The nearest file decides alone: a file further up is not read once a nearer one is found, also when the nearer one gives the default, so two projects' configurations never mix.

### The CLI's length and its check rest on RH0001

CLI-026 takes the value by SHARED-LIMIT-003, and CLI-027 checks the file by RH0001's rules and writes RH0001's own descriptions of the problems, so the CLI and the analyzers never disagree about whether a file is valid. SHARED-LIMIT-001, the rule for a setting without a valid value, is not widened to the CLI or the code fixes: the CLI never formats with a file RH0001 reports, and the code fixes do not read the setting. The CLI reads the file as it reads a C# file (CLI-009), so a byte order mark is honored, and a file whose bytes are not valid in its encoding cannot be read and stops the run. The error lines follow the configuration files' full paths in ordinal order, the reading of "path order" that does not depend on the order of the arguments or of the selection.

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
- **A warning and the default length for a configuration file with a problem (B2)** — chosen in batch 1, then replaced by the maintainer: a run that goes on with a configuration the user did not mean can format every file wrong.
- **Code fixes take the configured length** — the 1.9.0 answer, replaced by the maintainer in batch 4: a code fix adds no line break because a line is long.
