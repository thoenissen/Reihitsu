# Reihitsu.Cli

> 麗筆 (reihitsu, [ɾeːçitsɯ]) — beautiful brushwork

A command-line formatting tool for C# source files, powered by the Reihitsu formatter engine.

## Installation

```shell
dotnet tool install -g Reihitsu.Cli
```

## Usage

```shell
reihitsu-format [options] [<paths>...]
```

### Arguments

| Argument   | Description                                                              |
|------------|--------------------------------------------------------------------------|
| `<paths>`  | One or more files or directories to format. Defaults to the current directory if omitted. |

### Options

| Option      | Description                                                        |
|-------------|--------------------------------------------------------------------|
| `--check`   | Check if files are formatted correctly. Does not write changes. Returns exit code `1` if formatting is needed. |
| `--dry-run` | Show what would change without applying any modifications. Returns exit code `1` if changes would be made. |
| `--verbose` | Show detailed output for each file.                                |
| `--force`   | Skip the confirmation prompt that is shown when a run would format more than 25 files. Required for large runs when standard input is not interactive (e.g. CI). |
| `--utf8-bom` | Normalize processed files to UTF-8 with a byte order mark. Encoding-only changes are reported in `--check` and `--dry-run` modes. |
| `--suppress-unsupported` | Report a file whose syntax the formatter does not support as a warning instead of an error. Such a file is never changed, and the warning does not change the exit code. |
| `--lang-version <version>` | C# language version to parse and format for, such as `12`, `12.0`, `latest`, or `preview` (default: `latest`). `latest` selects C# 15.0, the newest version the formatter supports; newer values such as `preview` are lowered to 15.0 with a warning. Version-dependent rules follow it; for example, empty types keep their `{ }` body below C# 12. An invalid value fails with exit code `2`. `LangVersion` from project files is not read. |
| `--max-parallelism <count>` | Maximum number of files processed at the same time (default: the number of logical processors). Use `1` to process one file after another. The output, its order, and the exit code are the same for every count. A value that is not a whole number of `1` or more fails with exit code `2`. |
| `--max-line-length <length>` | Maximum line length for every file, overriding `reihitsu.json`; longer lines are wrapped (see [Configuration](#configuration)). A value that is not a whole number of `1` or more fails with exit code `2`. |
| `--help`    | Show help message.                                                 |
| `--version` | Show version information.                                          |

### Configuration

For each file, `reihitsu-format` reads the nearest `reihitsu.json` — in the file's directory or the closest directory above it — and takes the maximum line length from its `formatting` section:

```json
{
  "formatting": {
    "maximumLineLength": 120
  }
}
```

Without a `reihitsu.json`, or without the setting, the maximum line length is `150`. `--max-line-length` overrides it for every file of the run. Before any file is read, `reihitsu-format` checks the nearest `reihitsu.json` of every selected file: when one cannot be read or has any problem the analyzer rule RH0001 reports, it writes each problem as `Error: <path>: <problem>` on standard error, changes no file, and exits with code `2`. With `--max-line-length`, no `reihitsu.json` is read. Only a file named exactly `reihitsu.json` is read. The analyzer package's code fixes do not read the setting and never wrap a line because of its length.

A line longer than the maximum line length is wrapped at method chains, argument lists, parameter lists, `orderby` clauses, operators such as `&&`, `+`, and `==`, conditional expressions (`? :`), `or` and `and` patterns, collection expressions, array initializers, list, positional, and property patterns, and lists of base types. The outermost of them on the line is wrapped first, with every call, element, operand, or branch on its own line; a resulting line that is still too long is wrapped again. For example, with a maximum line length of 80:

```csharp
Register(configuration.Name, configuration.Owner, PermissionKind.Write, cancellationToken);
```

becomes

```csharp
Register(configuration.Name,
         configuration.Owner,
         PermissionKind.Write,
         cancellationToken);
```

A line that fits is never wrapped or joined because of its length, a comment at the end of a line does not count, and attributes, tuple types, and the code inside interpolated strings are not wrapped. A list with a single element is not wrapped by itself, and a comparison with `null`, `true`, `false`, or a number stays behind the code in front of it, which is wrapped instead. An operator in an index or in the size of an array, such as the `-` in `values[count - 1]` or the `+` in `new int[count + 1]`, stays on its line, while a call in an index or a size is wrapped. When one line of a list, of a method chain, or of a chain of operators is too long, every element, call, or operand of it gets its own line, also where it was already wrapped in part. The header of a `for` statement stands on one line where it fits, also when it was wrapped before. A header that is too long, or that cannot stand on one line, gets its initializer, its condition, and its increment on a line each, an empty one included, and a part whose line is still too long is wrapped inside. A tuple such as `(name, owner)` or a tuple type such as `(string Name, string Owner)` stands on one line, also when the line becomes too long, and only one that cannot stand on one line gets one element per line. A header or a tuple cannot stand on one line when it holds code which always spans several lines, such as a lambda with a block, a line break next to a comment or a directive such as `#if`, or a line break inside a comment or a string. In the header of a `for` statement, a method chain, a chain of operators, a chain of `or` and `and` patterns, or an array that cannot stand on one line for one of these reasons gets every call, operand, pattern, or element on its own line, also when all its lines fit. The code between the braces of a block or an object initializer is wrapped as anywhere else. In a `case` label, the pattern is wrapped before its `when` guard. A line without a place to wrap, such as one with a long string, stays as it is.

### Generated files

`reihitsu-format` leaves generated files unchanged and counts them in its summary. A file is generated when its name ends with `.g.cs`, `.g.i.cs`, `.generated.cs`, or `.designer.cs` or starts with `TemporaryGeneratedFile_`, in any casing, or when a `//` or `/* */` comment at the start of the file contains `<auto-generated` or `<autogenerated`, in lower case.

The `generated_code` setting in an `.editorconfig` overrules both, as it does for the analyzers:

```ini
[Migrations/*.cs]
generated_code = true

[Models/Customer.g.cs]
generated_code = false
```

With `true`, the matching files are left unchanged; with `false`, they are formatted. A `.globalconfig`, or an `.editorconfig` with the key `is_global`, is not taken into account. When an `.editorconfig` that applies to a selected file cannot be read, or holds a section header that is not a valid pattern, such as `[[z-a].txt]`, `reihitsu-format` writes `Error: <path>: the file could not be read (<message>).` on standard error, changes no file, and exits with code `2`.

### Exit Codes

| Code | Meaning                                        |
|------|------------------------------------------------|
| `0`  | Success — all files are formatted correctly.   |
| `1`  | Formatting needed (when using `--check` or `--dry-run`). |
| `2`  | Error occurred, or a file holds syntax the formatter does not support (unless `--suppress-unsupported` is given). Such a file is reported on standard error as `error: <path>(<line>,<column>): unsupported syntax: <reason>. The file was left unchanged.` |

## Examples

Format all C# files in the current directory:

```shell
reihitsu-format
```

Format a specific file:

```shell
reihitsu-format src/MyClass.cs
```

Check if files are properly formatted (useful for CI):

```shell
reihitsu-format --check src/
```

Preview changes without applying them:

```shell
reihitsu-format --dry-run src/
```

Show detailed output:

```shell
reihitsu-format --verbose src/
```

Format a large directory tree without the confirmation prompt:

```shell
reihitsu-format --force src/
```

Format files and normalize their encoding to UTF-8 with a byte order mark:

```shell
reihitsu-format --utf8-bom src/
```

Check formatting with at most two files processed at the same time, for example on a shared build machine:

```shell
reihitsu-format --check --max-parallelism 2 src/
```

Check formatting with a maximum line length of 120 characters, whatever `reihitsu.json` says:

```shell
reihitsu-format --check --max-line-length 120 src/
```

Format a project that targets C# 11:

```shell
reihitsu-format --lang-version 11 src/
```
