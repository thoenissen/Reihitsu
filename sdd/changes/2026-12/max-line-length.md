# The maximum line length: `formatting.maximumLineLength` and `--max-line-length`

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH0001-002, RH0001-003, RH0001-004, RH0001-008, RH0001-009, RH0001-010, RH0001-011 (new), SHARED-LIMIT-001, SHARED-LIMIT-003 (new), FMT-PIPE-037 (new), SHARED-FIX-014 (new), CLI-001, CLI-002, CLI-025 (new), CLI-026 (new); the non-goals of `formatter/pipeline.md` and `cli/reihitsu-format.md` |

## What

Reihitsu gets a maximum line length. It is the setting `maximumLineLength` of a new `formatting` section of `reihitsu.json`, a whole number of characters from 1 to 2147483647, and 150 without the section or the setting (SHARED-LIMIT-003):

```json
{ "formatting": { "maximumLineLength": 120 } }
```

- RH0001 knows the `formatting` section and its one setting, and reports an unknown setting, an invalid value, a section that is not an object, and a repeated section or setting as it reports them in the `design` section (RH0001-004, RH0001-008, RH0001-011).
- The formatting entry points take a maximum line length from their caller and use 150 when the caller passes none; the value reaches every phase, and the formatted output is the same for every value (FMT-PIPE-037). The formatter itself still reads no configuration (FMT-PIPE-009). The Playground passes none and formats with 150.
- The code fixes that format through the formatter pass the length of the `reihitsu.json` the analyzers of their project load, with the defaults the rules' limits have (SHARED-LIMIT-001, SHARED-FIX-014).
- `reihitsu-format` passes, for each file, the length of the nearest `reihitsu.json` in the file's directory or above it (CLI-026), and the new option `--max-line-length <length>` overrides it for every file of the run (CLI-025). Reading `reihitsu.json` leaves the CLI's non-goals; reading any other setting of it stays one.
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

After: the file is read and the maximum line length 120 is passed to the formatter for the files below `src/`; the output and the exit code are unchanged. How the CLI reports a nearest `reihitsu.json` that cannot be read or parsed, or whose `formatting` section or `maximumLineLength` setting is invalid, is not decided by this doc yet.

### 4. Formatted output and code-fix results

None — no formatted file, no Playground output, and no code-fix result changes (FMT-PIPE-037).

## Decisions

### The setting, its default, and who reads it — maintainer, 1.9.0 question round, question 2, answer A

`reihitsu.json` gets a `formatting` section with `maximumLineLength`, default 150. The CLI reads the nearest `reihitsu.json` above each file, and `--max-line-length <n>` overrides it. The code fixes read the file the analyzers read. RH0001 reports an invalid value as it reports other invalid settings; no analyzer reports an over-long line; nothing is wrapped and formatted output does not change.

### The option's value is checked like `--max-parallelism`

`--max-line-length` accepts the digits `0`–`9` only, from 1 to 2147483647, with the messages and the exit code of `--max-parallelism` (CLI-023), and the last of several values wins. The range is the one RH0001 accepts for the setting, so every length the file can hold can be given on the command line.

### The nearest `reihitsu.json` is found by the file's path, its name as RH0001 matches it

The search starts in the file's directory and goes up to the root of the file system, through the directories of the path the CLI selected, without resolving links (as CLI-024 compares paths). The name is compared case-insensitively, as RH0001-001 compares it, so a file the IDE takes as the configuration is the one the CLI finds. The nearest file decides alone: a file further up is not read once a nearer one is found, also when the nearer one gives no value, so two projects' configurations never mix.

### A problem elsewhere in the file does not touch a valid setting

The code fixes follow SHARED-LIMIT-001 as the rules' limits do, which this change widens to them. The CLI passes a valid `formatting.maximumLineLength` also when RH0001 reports other sections or other settings of the file (CLI-026); it reads no other setting, so it has nothing to say about them.

### The entry points that take the length

The five entry points that format code take it: `FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync`. `OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync` do not: ordering usings has no line length, and wrapping documentation comments is not part of the line-wrapping work this change prepares.

### The RH0001 rule page stays as it is

The page names no section and states that only known sections and properties are accepted; that stays true. The CLI's README documents the setting and the option.

## Alternatives considered

- **The CLI reads the `reihitsu.json` of the project file (`AdditionalFiles`)** — rejected: the CLI formats files without a project and does not evaluate project files (its non-goals), and the maintainer chose the nearest file.
- **Merging every `reihitsu.json` from the file up to the root** — rejected: a value from a file further up would apply a second project's configuration where the nearer file is silent, and RH0001 validates each file on its own.
- **`--max-line-length 0` for "no limit"** — rejected: the setting has no such value, and the option would accept what the file rejects.
- **An analyzer that reports an over-long line** — rejected by the maintainer's answer.
