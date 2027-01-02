# CLI — reihitsu-format

| | |
|---|---|
| ID prefix | CLI |
| Status | Active |
| Code owners | `Program`, `ParseResult`, `FormatCommandHandler`, `BufferedConsoleOutput`, `ExitCodes`, `FileSelection`, `FileProcessResult`, `DefaultFileSystem`, `DefaultConsoleInput`, `DefaultSourceFormatter`, `DiffGenerator`, `DefaultDiffGenerator`, `PathComparison`, `ConfigurationFileLookup`, `EditorConfigLookup`, `FileSettingsLookup`, `ConfigurationFileProblem`, `LanguageVersionValue`, `MaximumLineLengthValue` |
| Uses | FMT-BREAK-077, FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-008, FMT-PIPE-033, FMT-PIPE-040, FMT-UNSUP-001, FMT-UNSUP-002, RH0001-002, RH0001-003, RH0001-004, RH0001-005, RH0001-006, RH0001-007, RH0001-008, RH0001-009, RH0001-010, RH0001-011, SHARED-GEN-001, SHARED-GEN-002, SHARED-GEN-003, SHARED-LIMIT-003 |

This spec covers the `reihitsu-format` .NET tool: its arguments, which files it selects and skips, the `generated_code` setting it takes from `.editorconfig` files, how it reads and writes them, the maximum line length it passes to the formatter for each file and the check of the configuration files it is taken from, the `--check` and `--dry-run` modes, its console output, and its exit codes. What the formatter does to a file's content is specified under `formatter/`.

## Non-goals

- The formatting itself — FMT-PIPE and the phase specs.
- The pipeline trace (`scripts/trace.sh`), which reuses internal CLI types but is a repository tool, not part of `reihitsu-format`.
- Reading `LangVersion` from the project. The tool takes the language version only from its argument.
- Taking any setting of `.editorconfig` other than `generated_code` (CLI-028).
- Reading a `.globalconfig` file (CLI-028). It applies to a whole project, and the tool runs without one.
- Taking any setting of `reihitsu.json` other than the maximum line length (CLI-026). The CLI checks the whole file and stops on any problem RH0001 reports in it (CLI-027), but no other setting changes what it does.
- The order in which a directory's files are selected (CLI-006). Processing files in parallel (CLI-022) keeps that order and does not sort it.
- How fast a run is, how many processor cores it uses, and how much memory it takes. CLI-022 and CLI-023 state what parallel processing must keep, not how much faster it is.
- Formatting one file in parallel. Parallel processing is between files; each file is formatted as a whole by one worker.
- The exact layout of the usage text and the version string beyond what the requirements quote.
- Making the output of `--dry-run` a patch that `git apply` or `patch` applies as it is. CLI-024 decides only how the diff header names the file.

## Requirements

Paths in the example outputs are shortened to `/work/…`; the tool prints full paths, except in the diff header of `--dry-run` (CLI-024). The examples run in the current directory `/work` unless they name another.

### CLI-001 — Arguments are options and paths

The CLI MUST accept the options `--check`, `--dry-run`, `--verbose`, `--force`, `--utf8-bom`, `--suppress-unsupported`, `--lang-version <version>`, `--max-parallelism <count>`, `--max-line-length <length>`, `--help` (and `-h`), and `--version`, in any order and mixed with paths. Every other argument that starts with `-` MUST be an unknown option, unless it follows the argument `--`, after which every argument is a path. Without a path, the current directory MUST be used.

Why: Paths that start with `-` exist; `--` is the conventional way to pass them without changing how options are recognized.

Example:

```shell
reihitsu-format --check -- -odd
```

checks the directory `-odd`, while `reihitsu-format --check -odd` fails with `Unknown option: -odd`.

### CLI-002 — Invalid arguments fail before any file is read

The CLI MUST exit with code 2 and touch no file when an argument is invalid, writing the message and then the usage text to standard error:

- an unknown option: `Unknown option: <option>` (the first one);
- a `--lang-version` value that is not a C# language version: `Invalid value for --lang-version: '<value>'. Expected a C# language version such as 12, 12.0, latest, or preview.`;
- `--lang-version` as the last argument: `Missing value for --lang-version.`;
- a `--max-parallelism` value CLI-023 does not accept: `Invalid value for --max-parallelism: '<value>'. Expected a whole number of 1 or more.`;
- `--max-parallelism` as the last argument: `Missing value for --max-parallelism.`;
- a `--max-line-length` value CLI-025 does not accept: `Invalid value for --max-line-length: '<value>'. Expected a whole number of 1 or more.`;
- `--max-line-length` as the last argument: `Missing value for --max-line-length.`;
- `--check` together with `--dry-run`: `Options --check and --dry-run cannot be combined.`

These errors MUST take precedence over `--help` and `--version`.

Why: A mistyped option in CI must not silently turn into a formatting run that writes files, and must not be hidden by a help request in the same command line.

Example:

```shell
reihitsu-format --bogus --help
```

```text
Unknown option: --bogus
reihitsu-format [options] [--] [<paths>...]
…
```

exit code 2.

### CLI-003 — Help and version

With `--help` or `-h`, the CLI MUST print the usage text to standard output and exit with code 0 without processing files. With `--version`, it MUST print `reihitsu-format <informational version>` and exit with code 0. When both are given, help wins.

Why: Both are questions about the tool, not requests to format.

### CLI-004 — The language version comes from `--lang-version`

The CLI MUST parse every file with the language version given by `--lang-version`, or with the newest version the formatter supports when the option is absent or `latest`. A value newer than that, such as `preview`, MUST be lowered to it, with one warning on standard error: `Warning: C# language version '<value>' is newer than the newest supported version <version>; formatting for <version>.` Version-dependent formatting follows FMT-PIPE-008.

Why: Files are parsed without a project, so the tool cannot know the project's language version. Lowering an unsupported version keeps the run working and says so instead of failing.

Example:

```shell
reihitsu-format --check --lang-version preview src/B.cs
```

```text
Warning: C# language version 'preview' is newer than the newest supported version 15.0; formatting for 15.0.

0 of 1 file(s) need formatting.
```

exit code 0.

With `--lang-version 15` (or `15.0`), the same file is parsed as C# 15 and no warning is written. A file that declares a union, such as `public union Pet(Cat, Dog);`, has no syntax error under C# 15 and is formatted; under `--lang-version 14` it has syntax errors and is skipped (FMT-PIPE-005).

### CLI-005 — Every given path must exist

Before selecting any file, the CLI MUST check that every given path is an existing file or directory. If one is not, it MUST write `Path not found: <path>` to standard error and exit with code 2 without processing any file.

Why: A typo in one path of a CI command must fail the run instead of checking fewer files than intended.

Example:

```shell
reihitsu-format --check src/A.cs nope
```

```text
Path not found: nope
```

exit code 2.

### CLI-006 — File selection

The CLI MUST select a given file when its name ends with `.cs` (case-insensitively) and ignore any other given file. For a given directory, it MUST select every `*.cs` file below it, recursively, except files below a directory named `bin` or `obj` inside it; the names are compared with the platform's path case sensitivity, and the given directory itself is never excluded, even when it is named `bin` or `obj`. A full path selected more than once — given directly and through a directory — MUST be processed once. Two different full paths are two selections, also when they name one physical file through a symbolic or hard link. When nothing is selected, the CLI MUST print `No .cs files found.` and exit with code 0.

Why: Build output contains generated copies and intermediate files that are not the user's source. A directory the user names explicitly is an explicit choice and is honored.

Example — given `src/` with `A.cs`, `sub/C.cs`, `bin/D.cs`, and `obj/x/E.cs`, the CLI processes `A.cs` and `sub/C.cs`; given `bin/` directly, it processes `bin/G.cs`. On Linux, `src/Bin/F.cs` is processed; on Windows it is excluded. `reihitsu-format src/A.cs src/` processes `src/A.cs` once; when `src/link` is a symbolic link to `src/sub`, `reihitsu-format src/` processes both `src/sub/C.cs` and `src/link/C.cs`.

### CLI-007 — Generated files are skipped

The CLI MUST skip a selected file that is generated as SHARED-GEN-003 decides it, from the `generated_code` setting of the file's `.editorconfig` files (CLI-028), its name (SHARED-GEN-001), and its header (SHARED-GEN-002), even when the file was given explicitly. A file that the setting or, without a deciding value of the setting, the name makes generated MUST be skipped without reading it for formatting. A file that only its header marks as generated MUST be skipped too, unless its parse has errors: such a file is left alone under CLI-008.

A file with `generated_code = false` MUST NOT be skipped as generated. It is processed like a file without a generated name and without a marker, so every other requirement applies to it: it is formatted, or left alone for its syntax errors (CLI-008), its encoding (CLI-009), its hidden code (CLI-021), or its unsupported syntax (CLI-019).

Skipped generated files are counted in the summary and are not part of the file total.

Why: Generated code is overwritten by its generator; formatting it produces churn and diffs nobody reviews. The CLI decides by the rules the compiler applies for the analyzers, as far as it can from the file and its `.editorconfig` files, so the two agree in the usual case. It does not know the project, so they can still differ where the project decides: by a `.globalconfig` file (CLI-028), or by a build that does not parse documentation comments (SHARED-GEN-002).

Example:

```shell
reihitsu-format --check src/H.g.cs
```

```text

0 of 0 file(s) need formatting.
Skipped 1 generated file(s).
```

exit code 0. The same output and exit code follow for `src/H.generated.cs` and `src/TemporaryGeneratedFile_H.cs`, and for `src/H.cs` with the header `// <auto-generated/>`. CLI-028 shows the files whose setting decides.

Example — `H.cs` holds

```csharp
// <Auto-Generated/>
class C{ int x; }
```

`reihitsu-format --check /work/H.cs` writes `Not formatted: /work/H.cs` and `1 of 1 file(s) need formatting.`, and exits with code 1. The same follows for the header `/// <auto-generated/>`, and for a file `Hgenerated.cs` without a marker.

### CLI-008 — Files with syntax errors are left alone

The CLI MUST leave a file whose parse has errors unchanged, count it as skipped in the summary, and include it in the file total (FMT-PIPE-005). A skipped file MUST NOT affect the exit code. This applies also when the file's header marks it as generated (FMT-PIPE-006): a syntax error is named before the generated header. A file that its `generated_code` setting or its name makes generated is skipped under CLI-007 before it is read, so its parse is never checked.

Why: The formatter cannot guarantee to preserve the meaning of code it cannot parse; the compiler reports the error. Naming the syntax error first tells the user that a file does not parse, whatever its header says, and it is the reason the Playground shows for the same text.

Example — `G.cs` holds

```csharp
// <auto-generated/>
class X {
```

and `reihitsu-format --check --verbose /work/G.cs` writes

```text
Skipped (syntax errors): /work/G.cs

0 of 1 file(s) need formatting.
Skipped 1 file(s) with syntax errors.
```

and exits with code 0. The same text in `G.g.cs` is skipped as generated (CLI-007): `0 of 0 file(s) need formatting.` and `Skipped 1 generated file(s).`

### CLI-009 — Encoding is detected and kept

The CLI MUST detect a file's encoding from its byte order mark — UTF-8, UTF-16 little or big endian, UTF-32 little or big endian — and read it as UTF-8 without a byte order mark otherwise. Invalid bytes for that encoding MUST make the CLI skip the file, write `Skipped (could not decode): <path>` to standard error, count it in the summary, and leave the exit code unaffected. A written file MUST keep its encoding and its byte order mark, or lack of one.

Why: Rewriting a file in another encoding changes every byte for tools that compare files; persisting replacement characters for undecodable bytes would destroy content silently.

Example — a UTF-16 LE file with byte order mark is written back as UTF-16 LE with byte order mark.

### CLI-010 — `--utf8-bom` normalizes the encoding

With `--utf8-bom`, the CLI MUST write every processed file as UTF-8 with a byte order mark, and a file whose content is already formatted but whose encoding differs MUST count as changed — written in write mode, reported in `--check` and `--dry-run` (without a diff, since the text does not change).

Why: A team that standardizes on UTF-8 with BOM needs CI to catch files that drifted, not only content changes.

Example — `n.cs` is formatted UTF-8 without a byte order mark:

```shell
reihitsu-format --check --utf8-bom n.cs
```

```text
Not formatted: /work/n.cs

1 of 1 file(s) need formatting.
```

exit code 1.

### CLI-011 — Write mode writes only changed files

Without `--check` and `--dry-run`, the CLI MUST write a file only when its formatted text or, with `--utf8-bom`, its encoding differs, print `Formatted: <path>` for it, and finish with the summary `Formatted <changed> of <total> file(s).`

Why: Leaving unchanged files untouched keeps their timestamps, so incremental builds and file watchers do not react.

Example:

```shell
reihitsu-format w/A.cs w/B.cs
```

```text
Formatted: /work/w/A.cs

Formatted 1 of 2 file(s).
```

exit code 0.

### CLI-012 — `--check` reports without writing

With `--check`, the CLI MUST NOT write any file. It MUST print `Not formatted: <path>` for each file that would change, finish with `<changed> of <total> file(s) need formatting.`, and exit with code 1 when at least one file would change.

Why: CI needs a yes/no answer and the list of offending files, without modifying the checkout.

Example — given `src/` with an unformatted `A.cs` and `sub/C.cs`, a formatted `B.cs`, a file with a syntax error, and three generated files:

```text
Not formatted: /work/src/A.cs
Not formatted: /work/src/sub/C.cs

2 of 4 file(s) need formatting.
Skipped 3 generated file(s).
Skipped 1 file(s) with syntax errors.
```

exit code 1.

### CLI-013 — `--dry-run` shows the diff without writing

With `--dry-run`, the CLI MUST NOT write any file. For each file that would change, it MUST print `Would format: <path>` followed by a unified diff of the text change, whose header names the file as CLI-024 states, finish with `<changed> of <total> file(s) would be formatted.`, and exit with code 1 when at least one file would change.

Why: The diff lets a user review what the formatter would do before letting it write.

Example:

```shell
reihitsu-format --dry-run src/A.cs
```

```text
Would format: /work/src/A.cs
--- a/src/A.cs
+++ b/src/A.cs
@@ -1,4 +1,4 @@
 class A
 {
-    int  x;
-}
+    int x;
+}
\ No newline at end of file


1 of 1 file(s) would be formatted.
```

exit code 1. The removed final line break is FMT-CLEAN's.

### CLI-014 — The summary names every skipped group

After processing, the CLI MUST print an empty line, the mode's summary line (CLI-011 to CLI-013), and then, each only when non-zero: `Skipped <n> generated file(s).`, `Skipped <n> file(s) with syntax errors.`, `Skipped <n> file(s) with code hidden in another build configuration.` (CLI-021), `Skipped <n> file(s) with unsupported syntax.` (CLI-019), `Skipped <n> file(s) that could not be decoded.`, and `<n> file(s) encountered errors.`

Why: A run that formatted fewer files than expected must say why.

### CLI-015 — `--verbose` reports every file

With `--verbose`, the CLI MUST additionally print one line for every file it does not change: `Unchanged: <path>`, `Skipped (generated): <path>`, `Skipped (syntax errors): <path>`, or `Skipped (code hidden in another build configuration): <path>` (CLI-021).

Why: When a file is not formatted, the user needs to know whether it was already clean or skipped.

### CLI-016 — A failing file does not stop the run

When processing a file fails for any other reason, the CLI MUST write `Error processing <path>: <message>` to standard error, continue with the remaining files, count the file in the summary, and exit with code 2 at the end.

Why: One unreadable file should not hide the state of all others, but the run as a whole must not report success.

### CLI-017 — Exit codes

The CLI MUST exit with:

- 0 when the run succeeded — in write mode whether or not files changed; with `--check` or `--dry-run` when no file would change; also for `--help`, `--version`, no selected files, and a declined confirmation (CLI-018);
- 1 when `--check` or `--dry-run` found a file that would change, no file failed, and no file was reported as unsupported with `error:` (CLI-019);
- 2 for invalid arguments (CLI-002), a missing path (CLI-005), a failed file (CLI-016), a file the formatter refuses as unsupported without `--suppress-unsupported` (CLI-019), a large run that cannot be confirmed (CLI-018), a configuration file in which RH0001 reports a problem or that cannot be read (CLI-027), an `.editorconfig` file that cannot be read (CLI-029), cancellation with Ctrl+C (`Operation canceled.` on standard error, after every file whose write has started is written completely, CLI-022), and any unexpected error (`Error: <message>`).

Why: CI distinguishes "the code needs formatting" from "the tool could not do its job"; only the second is a broken pipeline. A file the tool refuses is one it could not do its job on, and `--suppress-unsupported` is the way to let such a run pass (CLI-020).

### CLI-018 — Large write runs need confirmation

In write mode without `--force`, when more than 25 selected files are not generated, as SHARED-GEN-003 decides it from the `generated_code` setting (CLI-028), the name, and the header, the CLI MUST ask `This run will format <n> file(s). Continue? [y/N]` before reading any file for formatting, where `<n>` is the number of these files. `y` or `yes`, in any case and surrounded by whitespace, MUST continue; any other answer MUST print `Formatting aborted. No files were changed.` and exit with code 0. When standard input is redirected, the CLI MUST NOT prompt; it MUST write `This run would format <n> file(s), but standard input is not interactive, so the confirmation prompt cannot be answered. Use --force to format without confirmation.` to standard error and exit with code 2. `--check` and `--dry-run` never prompt.

Why: Running the tool in the wrong directory can rewrite a whole tree; the prompt is the last chance to stop. A non-interactive run cannot answer, so it fails instead of guessing. The number counts the files the run may rewrite: a file the user declared generated is skipped, and one declared not generated is formatted whatever its name and header say.

Example — 26 unformatted files, standard input redirected:

```shell
reihitsu-format big/ < /dev/null
```

```text
This run would format 26 file(s), but standard input is not interactive, so the confirmation prompt cannot be answered. Use --force to format without confirmation.
```

exit code 2.

Example — which files count, for `reihitsu-format src/` in write mode without `--force`; "asks" is the question, or the line above when standard input is redirected:

| The unformatted files below `src/` | Result |
|---|---|
| 26 files headed `// <auto-generated/>`, or named `*.g.cs`, with `generated_code = false` | asks, with the number 26 |
| 26 ordinary files with `generated_code = true` | does not ask; all are skipped as generated |
| 26 ordinary files without the setting | asks, with the number 26 |
| 25 ordinary files without the setting and one with `generated_code = true` | does not ask; 25 files are formatted |

### CLI-019 — An unsupported file is never changed and is reported as an error

The CLI MUST leave a file unchanged, in every mode, when the formatter refuses it as unsupported (FMT-UNSUP-001), also when `--utf8-bom` would change its encoding, and MUST report it on standard error with one line:

```text
error: <path>(<line>,<column>): unsupported syntax: <reason>. The file was left unchanged.
```

`<line>` and `<column>` are the one-based line and column of the first character of the shape the formatter reports, which is the first unsupported shape in the file's text (FMT-UNSUP-001), and `<reason>` is the reason the formatter gives. A file that holds several unsupported shapes gets one line.

The file MUST count in the total of the mode's summary line and not as changed, and the summary MUST name it in `Skipped <n> file(s) with unsupported syntax.` (CLI-014). In `--check` and `--dry-run`, the CLI MUST report the file with this line only: it prints no `Not formatted:` and no `Would format:` line and no diff for it, and does not count it as a file that needs formatting or would be formatted. With `--verbose`, it prints no further line for the file.

The run MUST exit with code 2 when it reports a file this way, also with `--check` and `--dry-run` when another file would change (CLI-017).

Why: The formatter refuses the whole file, so the CLI has nothing to write; writing only the encoding would change a file the formatter declined to touch. Reporting the file says why it was left as written, which a silent skip would hide: the user can rewrite the shape by hand. An error belongs on standard error, and the `<path>(<line>,<column>)` form is the one CI logs and editors turn into a link to the comment. The file does not need formatting in a way the tool can apply, so counting it as such would make `--check` and write mode disagree about the same file. The exit code 2 says that the tool could not do its job on a file, as for a failed file; a new code would add a contract that CI scripts would have to learn.

Example — `u.cs` holds

```csharp
class C
{
    void M()
    {
        int /* c */ a = 1;
    }
}
```

and `reihitsu-format /work/u.cs` leaves the file unchanged, writes

```text
error: /work/u.cs(5,13): unsupported syntax: a comment between a variable declaration's own tokens. The file was left unchanged.
```

to standard error, and

```text

Formatted 0 of 1 file(s).
Skipped 1 file(s) with unsupported syntax.
```

to standard output, and exits with code 2.

Example — with `u.cs` and a formatted `B.cs`, `reihitsu-format --check /work/u.cs /work/B.cs` writes the same `error:` line, then

```text

0 of 2 file(s) need formatting.
Skipped 1 file(s) with unsupported syntax.
```

and exits with code 2. `--dry-run` writes the same, with `0 of 2 file(s) would be formatted.` With an unformatted `A.cs` in place of `B.cs`, `--check` also writes `Not formatted: /work/A.cs` and `1 of 2 file(s) need formatting.`, and still exits with code 2.

### CLI-020 — `--suppress-unsupported` reports an unsupported file as a warning

With `--suppress-unsupported`, the CLI MUST report a file the formatter refuses as unsupported with the line of CLI-019 starting with `warning:` instead of `error:`, on standard error, MUST still leave the file unchanged and count it as CLI-019 states, and the warning MUST NOT change the exit code: the run exits with the code it would have without that file.

Why: A team that adopts the formatter on code with unsupported shapes needs a green run while the shapes are rewritten by hand, without losing the list of files that need it. The file still stays unchanged, because formatting it would put the shape back in front of the phases that no longer handle it.

Example — with `u.cs` from CLI-019 and an unformatted `A.cs`, `reihitsu-format --check --suppress-unsupported /work/u.cs /work/A.cs` writes

```text
warning: /work/u.cs(5,13): unsupported syntax: a comment between a variable declaration's own tokens. The file was left unchanged.
```

to standard error, and

```text
Not formatted: /work/A.cs

1 of 2 file(s) need formatting.
Skipped 1 file(s) with unsupported syntax.
```

to standard output, and exits with code 1, the code the run has for `A.cs` alone.

### CLI-021 — Files whose text another build compiles as code are left alone

The CLI MUST leave a file unchanged, in every mode and also when `--utf8-bom` would change its encoding, when the file holds a hiding carrier as FMT-PIPE-033 defines it — a string literal or a delimited comment that spans lines, starts inside a conditional group, and holds a line that another build reads as an `#elif`, `#else`, or `#endif` directive. It MUST decide this by the definition of FMT-PIPE-033, not by a definition of its own. The file MUST count in the total of the mode's summary line and not as changed, and the summary MUST name it in `Skipped <n> file(s) with code hidden in another build configuration.` (CLI-014); with `--verbose`, the CLI MUST print `Skipped (code hidden in another build configuration): <path>` for it (CLI-015). In `--check` and `--dry-run`, it MUST NOT print a `Not formatted:` or `Would format:` line or a diff for the file, nor count it as a file that needs formatting or would be formatted. A skipped file MUST NOT affect the exit code.

A file whose parse has errors, or that is generated, is skipped as such (CLI-007, CLI-008) and not under this requirement. A file that holds a hiding carrier and also a shape the formatter refuses as unsupported is skipped under this requirement and not reported under CLI-019: FMT-PIPE-033 applies before the formatter's precheck (FMT-UNSUP-002).

Why: The formatter leaves such a file as written, because formatting it would change a string or a comment in another build (FMT-PIPE-033). Counting it as unchanged would tell the user that a file the formatter did not look at is clean; naming it as skipped, as a file with a syntax error is named (CLI-008), says why a file that may need formatting was left alone. The tool did its job by leaving the file alone and nothing in the file is wrong for the build being formatted, so the exit code stays the one the other files give, as for a file with a syntax error. Writing only the encoding would change a file the formatter declined to touch.

Example — `C.cs` holds

```csharp
class C
{
    void M()
    {
#if !A
        /*
#else
        var s = @"
        */
        int  x = 1; //";
#endif
    }
}
```

and `reihitsu-format --check --verbose /work/C.cs` writes

```text
Skipped (code hidden in another build configuration): /work/C.cs

0 of 1 file(s) need formatting.
Skipped 1 file(s) with code hidden in another build configuration.
```

and exits with code 0. Without `--verbose`, the first line is not written. `reihitsu-format /work/C.cs` leaves the file unchanged and ends with `Formatted 0 of 1 file(s).` and the same skip line.

### CLI-022 — Files are processed in parallel, and the result is the same as one after another

The CLI MAY process up to as many selected files at the same time as the degree of parallelism allows (CLI-023). Whatever the degree, it MUST give the result it gives when it processes the files one after another in the order it selects them (CLI-006):

- the same lines on standard output and on standard error, in the same order on each stream — every line a file causes, `Formatted:`, `Not formatted:`, `Would format:` with its diff, `Unchanged:`, `Skipped (…):`, `Error processing …`, and the `error:` or `warning:` line of an unsupported file (CLI-019, CLI-020), comes after every line of the files selected before it and before every line of the files selected after it, and the lines of one file keep their order across both streams;
- the same files written, with the same content and encoding (CLI-009 to CLI-011);
- the same summary (CLI-014) and the same exit code (CLI-017).

One case is exempt from the same lines and the same summary: in write mode, when two selected paths name one physical file (CLI-006), which of them are named `Formatted:` and which `Unchanged:`, and the count in the summary, MAY differ from one run to the next. The file MUST still hold the formatted text. `--check` and `--dry-run` MUST give the result of one-after-another processing for such paths too.

A file that fails (CLI-016), cannot be decoded (CLI-009), or is refused (CLI-019) MUST NOT stop or change the processing of any other file. The confirmation of a large write run (CLI-018) MUST still be asked, and answered, before any file is read for formatting.

When the run is canceled with Ctrl+C, the CLI MUST start no further file and MUST NOT interrupt a write to a file that has started: the write completes, the file holds the whole formatted text, and the file counts as finished. The CLI MUST then write the lines of every file it finished, in the order it selected them — also when a file selected before it is unfinished — and end as CLI-017 states, with `Operation canceled.` on standard error and exit code 2. It MUST NOT write the summary. A file not finished at that point — its write, if it needs one, not started — is left as it was and is not named.

Why: Each file is formatted on its own, so files can be formatted on several processor cores at the same time; on code bases of several hundred files that is what makes the run noticeably faster. The run's output is read by people and parsed by CI, and reviewed as a diff in pull requests; it has to be the same whichever file happens to finish first, so a run on many cores reads exactly like a run on one. Naming every finished file on cancellation keeps what one-after-another processing gives: no file is changed without the user being told. An interrupted write would leave a truncated source file, which loses user code. Telling two paths of one file apart would need a check of file identity that .NET does not offer on every platform; links inside a source tree are rare, the content is right either way, and the check run of CI does not write.

Example — `A.cs` and `C.cs` hold an unformatted field `int  x;`, and `B.cs` has a syntax error:

```shell
reihitsu-format --check --verbose --max-parallelism 4 /work/A.cs /work/B.cs /work/C.cs
```

```text
Not formatted: /work/A.cs
Skipped (syntax errors): /work/B.cs
Not formatted: /work/C.cs

2 of 3 file(s) need formatting.
Skipped 1 file(s) with syntax errors.
```

exit code 1 — the same output, in the same order, as with `--max-parallelism 1`, also when `C.cs` finishes before `A.cs`.

Example — Ctrl+C during `reihitsu-format --force --verbose --max-parallelism 4 /work/A.cs /work/B.cs /work/C.cs`, while `A.cs` is still being formatted, `B.cs` has been written, and the write of `C.cs` has started: the write of `C.cs` completes, and the CLI writes

```text
Formatted: /work/B.cs
Formatted: /work/C.cs
Operation canceled.
```

(the last line on standard error), leaves `A.cs` as it was, and exits with code 2.

Example — in write mode, with `/work/link` a symbolic link to `/work/real` and `/work/real/A.cs` holding `int  x;`, `reihitsu-format --verbose /work` names `/work/real/A.cs` and `/work/link/A.cs` each either `Formatted:` or `Unchanged:`, at least one of them `Formatted:`, and ends with `Formatted 1 of 2 file(s).` or `Formatted 2 of 2 file(s).`; `A.cs` holds `int x;`. `reihitsu-format --check --verbose /work` names both `Not formatted:` and ends with `2 of 2 file(s) need formatting.`, as one after another.

Example — with `u.cs` from CLI-019 between them, `reihitsu-format --check --max-parallelism 4 /work/A.cs /work/u.cs /work/C.cs` writes `Not formatted: /work/A.cs`, then the `error:` line of `u.cs` on standard error, then `Not formatted: /work/C.cs`, then the summary, and exits with code 2.

### CLI-023 — `--max-parallelism` sets how many files are processed at the same time

With `--max-parallelism <count>`, the CLI MUST process at most `<count>` files at the same time, and `1` processes one file after another. `<count>` MUST be accepted when it consists of the decimal digits `0`–`9` only and its value is from 1 to 2147483647 (the largest 32-bit integer); every other value — a sign, white space, a decimal point, a letter, `0`, or a larger number — is invalid. Without the option, the degree of parallelism MUST be the number of logical processors of the machine (`Environment.ProcessorCount`). A count larger than the number of files or processors MUST be accepted. An invalid or missing count fails as CLI-002 states. When the option is given more than once with valid counts, the last one MUST be used.

The usage text MUST list the option as

```text
  --max-parallelism <count>
               Maximum number of files processed at the same time (default: the number of logical processors)
```

Why: Using every core by default makes the existing CI commands faster without changing them. A user who shares the machine with other jobs, or who wants a run on one core for comparison, needs a way to lower it; the result does not depend on the count (CLI-022), so the option changes only how long the run takes.

Example:

```shell
reihitsu-format --check --max-parallelism 2 src/
```

checks `src/` with at most two files processed at the same time, and writes what `reihitsu-format --check src/` writes.

```shell
reihitsu-format --check --max-parallelism 0 src/
```

```text
Invalid value for --max-parallelism: '0'. Expected a whole number of 1 or more.
reihitsu-format [options] [--] [<paths>...]
…
```

exit code 2. The same holds for `-1`, `+2`, ` 2`, `two`, `1.5`, and `99999999999`. `--max-parallelism 1000` and `--max-parallelism 007` are accepted (1000 and 7); `--max-parallelism 2 --max-parallelism 8` uses 8.

### CLI-024 — The `--dry-run` diff header names the file relative to the current directory

The `---` and `+++` lines of the diff that `--dry-run` prints (CLI-013) MUST name the file by where its full path, as the CLI selects it (CLI-006), lies relative to the current directory — the working directory the CLI process reports, which on Linux and macOS is the physical directory, not the shell's `$PWD` when that reaches it through a symbolic link:

- A file inside the current directory — that directory is one of the directories its full path passes through — MUST be named `--- a/<relative path>` and `+++ b/<relative path>`, where `<relative path>` is the file's full path relative to the current directory, with every directory separator written as `/`, also on Windows.
- Any other file MUST be named `--- <path>` and `+++ <path>`, with the full path exactly as the `Would format:` line prints it — on Windows with `\` as the directory separator — and without the `a/` and `b/` prefixes.

Directory names are compared case-insensitively on Windows and case-sensitively on every other platform, as CLI-006 compares paths. The two paths are compared as written: symbolic links are not resolved, so a full path that reaches the file through a link names it outside the current directory even when the link leads into it. The header is the same whether the file is given by its full path, by a path relative to the current directory, or through a directory. The `Would format:` line MUST keep the full path.

Why: The `a/` and `b/` prefixes are the git convention for a path relative to the root of the tree a patch applies to, written with `/`: `patch -p1`, and `git apply` run at the top of a work tree, strip the first segment and look for the rest below the directory they run in. A full path behind the prefix names no file they can find. A file outside the current directory has no such path; its full path still tells the reader which file the diff is about, and without the prefix the header promises no use it cannot serve.

Example — run in `/work`, with `src/A.cs` unformatted:

```shell
reihitsu-format --dry-run src/A.cs
```

```text
Would format: /work/src/A.cs
--- a/src/A.cs
+++ b/src/A.cs
@@ -1,4 +1,4 @@
…
```

`reihitsu-format --dry-run /work/src/A.cs` and `reihitsu-format --dry-run src/` write the same header for `A.cs`. A file directly in `/work` named `..A.cs` is inside it and gets `--- a/..A.cs`. On Windows, run in `C:\work` with `src\A.cs` unformatted, the header is `--- a/src/A.cs` and `+++ b/src/A.cs`, while the `Would format:` line reads `C:\work\src\A.cs`; run in `C:\Work`, the file `C:\work\src\A.cs` is inside it and gets the same header.

Example — run in `/work/src`, with `/work/other/B.cs` unformatted:

```shell
reihitsu-format --dry-run ../other/B.cs
```

```text
Would format: /work/other/B.cs
--- /work/other/B.cs
+++ /work/other/B.cs
@@ -1,4 +1,4 @@
…
```

Run in `/work`, `/work-old/A.cs` is outside the current directory, because `/work` is not one of the directories its path passes through, and gets `--- /work-old/A.cs`. On Linux, run in `/Work`, the file `/work/src/A.cs` is outside it. On Windows, run in `C:\work` with `D:\other\B.cs` unformatted, `reihitsu-format --dry-run D:\other\B.cs` writes `--- D:\other\B.cs` and `+++ D:\other\B.cs`, the path of its `Would format:` line.

Example — `/home/me/proj` is a symbolic link to `/data/proj`, and the CLI runs in `/data/proj`, reached by `cd /home/me/proj`, with `src/A.cs` unformatted:

```shell
reihitsu-format --dry-run /home/me/proj/src/A.cs
```

```text
Would format: /home/me/proj/src/A.cs
--- /home/me/proj/src/A.cs
+++ /home/me/proj/src/A.cs
@@ -1,4 +1,4 @@
…
```

`reihitsu-format --dry-run src/A.cs` in the same directory writes `--- a/src/A.cs` and `+++ b/src/A.cs`.

### CLI-025 — `--max-line-length` sets the maximum line length for every file

With `--max-line-length <length>`, the CLI MUST pass `<length>` to the formatter as the maximum line length (FMT-PIPE-040) of every file it formats, whatever configuration file lies above the file (CLI-026). `<length>` MUST be accepted when it consists of the decimal digits `0`–`9` only and its value is from 1 to 2147483647, the range RH0001 accepts for `formatting.maximumLineLength` (RH0001-011); every other value — a sign, white space, a decimal point, a letter, `0`, or a larger number — is invalid. An invalid or missing length fails as CLI-002 states. When the option is given more than once with valid lengths, the last one MUST be used.

The usage text MUST list the option, after `--max-parallelism`, as

```text
  --max-line-length <length>
               Maximum line length (default: formatting.maximumLineLength of the nearest reihitsu.json, or 150)
```

Why: A run in CI or on code outside a configured project needs a way to set the limit without writing a file, and one value given on the command line is meant for the whole run. The value is checked like the count of `--max-parallelism` (CLI-023), so the two numeric options accept and reject the same text, and its range is the one the configuration file accepts, so every length the file can hold can also be given on the command line. The last value wins, as for the other options that take a value.

Example:

```shell
reihitsu-format --check --max-line-length 120 src/
```

checks `src/` with the maximum line length 120 for every file: a file that is formatted apart from a line of 130 characters that the formatter can wrap (FMT-BREAK-077) needs formatting, while `reihitsu-format --check src/` without a `reihitsu.json` reports nothing for it.

```shell
reihitsu-format --check --max-line-length 0 src/
```

```text
Invalid value for --max-line-length: '0'. Expected a whole number of 1 or more.
reihitsu-format [options] [--] [<paths>...]
…
```

exit code 2. The same holds for `-1`, `+120`, ` 120`, `wide`, `120.5`, and `2147483648`. `reihitsu-format --check src/ --max-line-length` writes `Missing value for --max-line-length.` and the usage text, exit code 2. `--max-line-length 2147483647` and `--max-line-length 0120` are accepted (2147483647 and 120); `--max-line-length 100 --max-line-length 120` uses 120.

### CLI-026 — Without `--max-line-length`, each file takes the maximum line length of the nearest `reihitsu.json`

Without `--max-line-length`, the CLI MUST pass to the formatter, for each file it formats, the maximum line length that SHARED-LIMIT-003 gives for the configuration file nearest to the file — the value of its `formatting.maximumLineLength` setting, or 150 when the file holds no `formatting` section or the section does not hold the setting — and 150 when no configuration file lies above the file. A configuration file in which RH0001 reports a problem gives no length: the run stops before any file is read (CLI-027). The nearest configuration file is the first file whose name is exactly `reihitsu.json`, found by searching the directory that holds the file and then each directory above it in turn, up to the root of the file system. The directories searched are those of the file's full path as the CLI selects it (CLI-006); symbolic links are not resolved. A directory named `reihitsu.json` is not a configuration file and MUST be passed over. A file whose name differs from `reihitsu.json` only in case, such as `Reihitsu.json`, is not the configuration file on a file system whose names are case-sensitive.

- The CLI MUST read the configuration file as it reads a C# file (CLI-009): its encoding is taken from its byte order mark, and a file whose bytes are not valid in that encoding cannot be read (CLI-027).
- A configuration file in a directory further up MUST NOT be read for a file once a nearer one is found, also when the nearer one gives the default and the one further up holds the setting.

Files in different directories MAY take different configuration files in one run. This requirement specifies the outcome only for the configuration files it names and leaves every other one unspecified.

Why: The CLI runs without a project, so it cannot know which `reihitsu.json` the project hands the analyzers; the nearest one above a file is the one that configures the code in that directory, as other tools look up their configuration file. Searching per file lets one run cover several projects with their own settings. The exact name is probed in each directory, because comparing names case-insensitively on a case-sensitive file system would need every directory above every file listed. Reading the file as a C# file is read gives a file with a byte order mark the content the analyzers see. Stopping at the nearest file keeps one file in charge of a directory: a value from a file further up would mix two projects' configurations.

Example — `/work/reihitsu.json` holds `{ "formatting": { "maximumLineLength": 120 } }`, `/work/src/legacy/reihitsu.json` holds `{ "naming": { "allowedNamespaceDeclarations": ["Legacy"] } }`, and `/work/tools/reihitsu.json` holds `{ "formatting": { "maximumLineLength": 100 } }`:

```shell
reihitsu-format --check /work /other/D.cs
```

formats `/work/src/A.cs` with 120, `/work/src/legacy/B.cs` with 150 — its nearest file holds no `formatting` section, and `/work/reihitsu.json` is not read for it — and `/work/tools/C.cs` with 100. `/other/D.cs`, with no `reihitsu.json` above it, is formatted with 150. With `--max-line-length 80`, all four files are formatted with 80, and no `reihitsu.json` is read. A line of 110 characters that the formatter can wrap (FMT-BREAK-077) therefore stays in `/work/src/A.cs` and is wrapped in `/work/tools/C.cs`.

With `/work/src/legacy/reihitsu.json` renamed to `Reihitsu.json` on a case-sensitive file system, `/work/src/legacy/B.cs` takes 120 from `/work/reihitsu.json`. With `/work/reihitsu.json` holding `{ "formatting": { "maximumLineLength": 120 } }` after a UTF-8 byte order mark, `/work/src/A.cs` is formatted with 120.

### CLI-027 — A `reihitsu.json` in which RH0001 reports a problem stops the run before any file is read

Without `--max-line-length`, before it reads any selected file for formatting and before it asks for confirmation (CLI-018), the CLI MUST read the nearest configuration file (CLI-026) of every file it selects (CLI-006) — also of a file it later skips as generated (CLI-007), with syntax errors (CLI-008), not decodable (CLI-009), or with hidden code (CLI-021) — and MUST check each such configuration file once by RH0001's rules. When RH0001 reports a problem in at least one of them (RH0001-002), or one of them cannot be read, the CLI MUST stop: it MUST write, to standard error, one line

```text
Error: <path>: <problem>
```

for each problem of each such configuration file, MUST NOT read, format, or write any C# file, MUST NOT write a line for any file, a summary line, or the confirmation question, and MUST exit with code 2 — in write mode, with `--check`, and with `--dry-run` alike. `<path>` is the configuration file's full path, and `<problem>` is RH0001's description of the problem — its message without the prefix "The reihitsu.json configuration is invalid: " — with its closing period. For a file the CLI cannot read, or whose bytes are not valid in its encoding (CLI-026), `<problem>` is `the file could not be read (<message>).`, with the system's message of the failure. The lines MUST be ordered by the configuration files' full paths, compared ordinally, and within one file by the positions of its problems in the file. The lines for `.editorconfig` files that cannot be read stand in the same order among them (CLI-029).

Every problem RH0001 reports stops the run, whatever section it is in: an empty, whitespace-only, or malformed file (RH0001-003), a root that is not an object or a section that is unknown or not an object (RH0001-004) — `Formatting` is an unknown section, not the `formatting` section — a setting that is unknown, invalid, or written more than once in any section (RH0001-005, RH0001-006, RH0001-007, RH0001-008, RH0001-011), a section written more than once (RH0001-008), and an unpaired surrogate escape (RH0001-010). A problem that RH0001 does not report — inside an occurrence of a section or setting that RH0001-009 ignores — does not stop the run.

With `--max-line-length`, the CLI MUST NOT read any `reihitsu.json`, and no `reihitsu.json` stops the run (CLI-025). The option does not concern `.editorconfig` files (CLI-028, CLI-029).

Why: A configuration that does not take effect as written could make the run format every file wrong, so the run stops before it changes anything and names every problem at once, in RH0001's words, so the user fixes the file in one round. The whole file is checked, not only the `formatting` section, because a file RH0001 reports is not the configuration the user meant. The configuration files of skipped files are checked too, so the outcome does not depend on what is inside the C# files. `--max-line-length` replaces the only setting the CLI takes from the file, so a run with it needs no configuration file.

Example — `reihitsu-format --check src/`, where `/work/src/A.cs` needs no formatting and `/work/src/reihitsu.json` is its nearest configuration file:

| `/work/src/reihitsu.json` | Standard error | Exit code |
|---|---|---|
| absent, `{ "formatting": { "maximumLineLength": 120 } }`, or the same after a UTF-8 byte order mark | nothing; standard output `0 of 1 file(s) need formatting.` | 0 |
| `{ "formatting": { "maximumLineLength": 120 }, "naming": 1 }` | `Error: /work/src/reihitsu.json: The 'naming' section must be a JSON object.` | 2 |
| `{ "Formatting": { "maximumLineLength": 120 } }` | `Error: /work/src/reihitsu.json: Unknown configuration section 'Formatting'.` | 2 |
| `{ "formatting": { "maximumLineLength": 0 } }` | `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.` | 2 |
| `{ "formatting": 150 }` | `Error: /work/src/reihitsu.json: The 'formatting' section must be a JSON object.` | 2 |
| `{ "formatting": { "maximumLineWidth": 120 } }` | `Error: /work/src/reihitsu.json: Unknown configuration setting 'formatting.maximumLineWidth'.` | 2 |
| `{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 0 } }` | `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting appears more than once.` | 2 |
| `{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }` | `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.`, then `Error: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting appears more than once.` | 2 |
| `{ "formatting": { }, "formatting": { "maximumLineLength": 120 } }` | `Error: /work/src/reihitsu.json: The 'formatting' section appears more than once.` | 2 |
| `[ ]` | `Error: /work/src/reihitsu.json: The configuration root must be a JSON object.` | 2 |
| empty | `Error: /work/src/reihitsu.json: The configuration file must not be empty or whitespace-only.` | 2 |
| `{ } junk`, or `{ "formatting": { "maximumLineLength": 120 }, "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` | `Error: /work/src/reihitsu.json: The configuration file contains invalid JSON syntax.` | 2 |
| no read permission, or bytes that are not valid UTF-8 | `Error: /work/src/reihitsu.json: the file could not be read (<message>).` | 2 |

In every row with exit code 2, nothing is written to standard output, and the same lines and exit code follow without `--check`, with `--dry-run`, with `--force`, and when `/work/src/A.cs` is `A.g.cs` or holds a syntax error. With `--max-line-length 100`, every row writes `0 of 1 file(s) need formatting.` and exits with code 0. A write run over more than 25 files below an invalid `/work/src/reihitsu.json` writes the error lines and does not ask for confirmation.

Example — two configuration files with problems, `/work/b/reihitsu.json` holding `{ "layout": 1 }` and `/work/a/reihitsu.json` holding `{ "formatting": 0 }`:

```shell
reihitsu-format /work/b /work/a
```

```text
Error: /work/a/reihitsu.json: The 'formatting' section must be a JSON object.
Error: /work/b/reihitsu.json: Unknown configuration section 'layout'.
```

exit code 2; no file below `/work/a` or `/work/b` is read or written.

### CLI-028 — `generated_code` is taken from the `.editorconfig` files that apply to a file

For each selected file, the CLI MUST take the value of the setting `generated_code` that SHARED-GEN-003 needs from the `.editorconfig` files that apply to the file, and MUST read them as the compiler reads them for the analyzers:

- **Which files apply.** Every file whose name is exactly `.editorconfig` in the directory that holds the C# file and in each directory above it, up to the root of the file system or to the nearest `.editorconfig` that holds `root = true` in front of its first section. The value of `root` is compared case-insensitively, any value other than `true` does not count, and when `root` is written more than once in front of the first section, the last one counts. The directories are those of the file's full path as the CLI selects it (CLI-006); symbolic links are not resolved. A directory named `.editorconfig` is not such a file and MUST be passed over. A file whose name differs from `.editorconfig` only in case, such as `.EditorConfig`, is not such a file on a file system whose names are case-sensitive.
- **Which value counts.** Only a value in a section whose header matches the C# file counts. A value in a nearer file replaces one from a file further up, also when the nearer value is empty or neither `true` nor `false`, and within one file a later value replaces an earlier one. A nearer file that does not set `generated_code` for the C# file leaves the value from further up in place. The key is compared case-insensitively.
- **Encoding.** The encoding is taken from the file's byte order mark; a file without one is read as UTF-8. Bytes that are not valid in that encoding MUST NOT keep the file from being read: each invalid sequence is read as the replacement character U+FFFD, and everything else in the file counts as written.
- **Global configuration files.** The CLI MUST NOT read a `.globalconfig` file, and MUST pass over an `.editorconfig` that holds the key `is_global` in front of its first section, whatever its value, `false` and an empty one included; its `root` setting is passed over with it. The key inside a section has no such effect.

Why: The analyzers follow this setting, so a file the user declares generated, or not generated, has to be so for the CLI as well; otherwise the analyzers report layout in a file that `reihitsu-format` refuses to touch. The compiler's reading is the one the user already relies on, and any other would make the two disagree again. A global configuration applies to a whole project, wherever the file lies, and the CLI does not know the project; the compiler takes the key `is_global` alone as the sign of one. A directory holds no setting, and one named `reihitsu.json` is passed over as well (CLI-026). An `.editorconfig` saved in another encoding, such as Windows-1252, usually differs only in a comment, and the compiler reads it without complaint, so refusing it would stop the tool on code that builds.

Example — `/work/src/.editorconfig` holds this, with `false` or `true`:

```ini
[*.cs]
generated_code = false
```

Every file holds `class C{ int x; }`; "marked" means that `// <auto-generated/>` stands above it, and "with a syntax error" that the closing brace is missing. `reihitsu-format --check --verbose src/` reports:

| File | `false` | `true` | absent, empty, or `maybe` |
|---|---|---|---|
| `Model.cs` | `Not formatted` | `Skipped (generated)` | `Not formatted` |
| `Model.cs`, marked | `Not formatted` | `Skipped (generated)` | `Skipped (generated)` |
| `Model.g.cs` | `Not formatted` | `Skipped (generated)` | `Skipped (generated)` |
| `Model.cs` with a syntax error | `Skipped (syntax errors)` | `Skipped (generated)` | `Skipped (syntax errors)` |
| `Model.g.cs` with a syntax error | `Skipped (syntax errors)` | `Skipped (generated)` | `Skipped (generated)` |

The exit code is 1 when a file is `Not formatted`. With `false`, `reihitsu-format src/` writes the marked `Model.cs` as

```csharp
// <auto-generated/>
class C
{
    int x;
}
```

Example — `/work/.editorconfig` holds `generated_code = true` in a section `[*.cs]`, and `/work/src/Model.cs` is not marked:

| `/work/src/.editorconfig` | `/work/src/Model.cs` |
|---|---|
| absent, or without the setting, such as `[*.cs]` with `indent_size = 4` | `Skipped (generated)` |
| `[*.cs]` with `generated_code = false` | `Not formatted` |
| `[*.cs]` with `generated_code = maybe`, or with an empty value | `Not formatted` |
| `[Other.cs]` with `generated_code = false` | `Skipped (generated)` |
| `[*.cs]` with `generated_code = true`, then `[Model.cs]` with `generated_code = false` | `Not formatted` |
| `generated_code = false` in front of the first section | `Skipped (generated)` |
| `root = true`, `root = TRUE`, or `root = false` followed by `root = true` | `Not formatted` |
| `root = yes`, `root = true` followed by `root = false`, or `root = true` only inside a section `[*.cs]` | `Skipped (generated)` |
| `is_global = true` and `root = true`; the same with `is_global = false` or an empty `is_global` | `Skipped (generated)` |
| `root = true`, then `[*.cs]` with `is_global = true` | `Not formatted` |
| a directory of this name | `Skipped (generated)` |

Without `/work/.editorconfig`, `Model.cs` is `Not formatted` when the setting stands only in `/work/.globalconfig`, when `/work/src/.editorconfig` holds `is_global = false` and then `[*.cs]` with `generated_code = true`, and when `/work/src/.editorconfig` is a directory.

Example — `/work/src/.editorconfig` is the only one and was saved in Windows-1252, so that `ü` is the single byte `FC`, which is not valid UTF-8:

```ini
# Einrückung
[*.cs]
generated_code = true
```

`/work/src/Model.cs` is `Skipped (generated)`; without the last line, it is `Not formatted`. The same file saved in UTF-8 gives the same results, and so does one in UTF-16 with a byte order mark whose comment holds an unpaired surrogate. With a section `[Mü.cs]` in place of `[*.cs]`, the Windows-1252 file does not match `/work/src/Mü.cs`, which is `Not formatted`; the UTF-8 file does, and it is `Skipped (generated)`.

### CLI-029 — An `.editorconfig` that cannot be read stops the run before any file is read

Before it reads any selected file for formatting and before it asks for confirmation (CLI-018), the CLI MUST read the `.editorconfig` files that apply to every file it selects (CLI-028) — also of a file it later skips, and also when a nearer `.editorconfig` already gives the setting a value. Such a file cannot be read when the system does not let the CLI read it, or when it holds a section header that cannot be evaluated: one for which the compiler's reading (CLI-028) gives an invalid pattern, so that it cannot decide which files the header matches. When one of the files cannot be read, the CLI MUST stop: it MUST write, to standard error, one line

```text
Error: <path>: the file could not be read (<message>).
```

for each such file, with the file's full path and the message of the failure: the system's, or, for a section header, that of the first header in the file that cannot be evaluated. Such a file MUST NOT keep the CLI from checking the `reihitsu.json` files (CLI-027): the lines of both kinds of file are written in one run, ordered together by the files' full paths, compared ordinally. An `.editorconfig` above one that holds `root = true` does not apply (CLI-028) and MUST NOT stop the run. An `.editorconfig` that the system does not let the CLI read does not count as holding `root = true`: the files above it still apply, and each of them that cannot be read either gets its own line. One that is stopped only by a section header still has its text, so its `root = true` counts. An `.editorconfig` that is a link to a missing file cannot be read.

A section header that cannot be evaluated stops the run whatever file names it is meant for, and whether or not its section, or another one, sets `generated_code`. A header that is odd but can be evaluated MUST NOT stop the run; it matches what it matches for the compiler. An `.editorconfig` that CLI-028 passes over as a global configuration file MUST NOT stop the run by its section headers.

The CLI MUST NOT read, format, or write any C# file, MUST NOT write a line for any file, a summary line, or the confirmation question, and MUST exit with code 2 — in write mode, with `--check`, and with `--dry-run` alike, and also with `--max-line-length`.

Why: Without the file, the CLI does not know which files the user declared generated, and could rewrite them. It stops as it does for a `reihitsu.json` it cannot read (CLI-027), and names every problem at once, so the user fixes them in one round. Every file that applies has to be readable, not only the one whose value counts; otherwise the same unreadable file would stop the run for one C# file and not for its neighbour. `root = true` says that the files above do not apply, so nothing in them can change the result; a file whose text is not available says no such thing, so the unreadable files above it are named in the same run. A section header that cannot be evaluated leaves open which files its section is about, and the compiler itself fails on it, so there is no reading to follow; the message names the file, so the user finds the header. `--max-line-length` replaces what the CLI takes from `reihitsu.json`, not this setting.

Example — `/work/src/.editorconfig` exists without read permission, and `/work/src/Model.cs` holds `class C{ int x; }`:

```shell
reihitsu-format --check src/
```

```text
Error: /work/src/.editorconfig: the file could not be read (Access to the path '/work/src/.editorconfig' is denied.).
```

on standard error, nothing on standard output, and exit code 2. The same follows without `--check`, with `--dry-run`, with `--force`, with `--max-line-length 100`, and when the file is named `Model.g.cs`. When `/work/src/.editorconfig` is a link to a missing file, the message in parentheses is `Could not find file '/work/src/.editorconfig'.`

Example — `/work/.editorconfig` has no read permission, and `reihitsu-format --check src/` runs over the same `Model.cs`:

| `/work/src/.editorconfig` | Result |
|---|---|
| absent, or holds neither `root = true` nor `generated_code` | `Error: /work/.editorconfig: the file could not be read (<message>).`; exit code 2 |
| `[*.cs]` with `generated_code = false`, without `root = true` | the same line; exit code 2 |
| `root = true` | `Not formatted: /work/src/Model.cs`; exit code 1 |

Example — neither `/work/.editorconfig` nor `/work/src/.editorconfig` has read permission, and `reihitsu-format --check src/` runs over the same `Model.cs`:

```text
Error: /work/.editorconfig: the file could not be read (Access to the path '/work/.editorconfig' is denied.).
Error: /work/src/.editorconfig: the file could not be read (Access to the path '/work/src/.editorconfig' is denied.).
```

on standard error, nothing on standard output, and exit code 2 — also when the unreadable `/work/src/.editorconfig` holds `root = true`.

Example — `/work/src/.editorconfig` can be opened and holds a section header with a reversed range:

```ini
[*.cs]
generated_code = false

[[z-a].txt]
indent_size = 4
```

`reihitsu-format --check src/` over the same `Model.cs` writes

```text
Error: /work/src/.editorconfig: the file could not be read (Invalid pattern '^.*/[z-a]\.txt$' at offset 8. [x-y] range in reverse order.).
```

on standard error and nothing on standard output, and exits with code 2; so it does with `generated_code = true`, without the setting, without `--check`, with `--dry-run`, with `--force`, and with `--max-line-length 100`. Other contents of the file:

| `/work/src/.editorconfig` | Result |
|---|---|
| `[[!]]` | stops; the message is `Invalid pattern '^.*/[^]$' at offset 8. Unterminated [] set.` |
| `[[a-\d].cs]` | stops; the message is `Invalid pattern '^.*/[a-\d]\.cs$' at offset 9. Cannot include class \d in character range.` |
| `[[!]]`, then `[[z-a].txt]` | stops with one line, with the message of `[[!]]` |
| `[*.cs]` with `generated_code = true`, then `[{5..1}.cs]` with `generated_code = false` | `Skipped (generated)`; the second header matches no file here |
| `[*.cs]` with `generated_code = true`, then `[[z-a.txt]`, whose inner `[` is not closed | `Skipped (generated)` |
| `is_global = true`, then `[[z-a].txt]` | `Not formatted`; exit code 1 |

With `[[z-a].txt]` in `/work/.editorconfig` instead, the run stops with the line for that file, unless `/work/src/.editorconfig` holds `root = true`. When `/work/.editorconfig` has no read permission and `/work/src/.editorconfig` holds `[[z-a].txt]`, both lines are written, `/work/.editorconfig` first; when `/work/src/.editorconfig` holds `root = true` in front of that header, only its own line is.

Example — an unreadable `.editorconfig` and a `reihitsu.json` that holds `{ "layout": 1 }` in one run of `reihitsu-format --check src/`. With both in `/work/src`:

```text
Error: /work/src/.editorconfig: the file could not be read (Access to the path '/work/src/.editorconfig' is denied.).
Error: /work/src/reihitsu.json: Unknown configuration section 'layout'.
```

With `/work/src/a/reihitsu.json` and `/work/src/b/.editorconfig`, each beside a C# file:

```text
Error: /work/src/a/reihitsu.json: Unknown configuration section 'layout'.
Error: /work/src/b/.editorconfig: the file could not be read (Access to the path '/work/src/b/.editorconfig' is denied.).
```

Both exit with code 2. An `.editorconfig` with the section header `[[z-a].txt]` in place of the unreadable one gives the same lines in the same order, with its own message in the parentheses. With `--max-line-length 100`, only the `.editorconfig` line is written, because no `reihitsu.json` is read (CLI-025).
