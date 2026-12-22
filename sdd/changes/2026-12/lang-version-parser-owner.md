# The `--lang-version` value has one parser

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — CLI-002 and CLI-004 stay as they are; only the code behind the option is shared |

## What

Four commands take the option `--lang-version <version>`: `reihitsu-format`, the pipeline trace (`trace`), the code-fix fixture runner (`apply-fix`), and the fixture compiler (`compile-fixture`). Three places decide what its value means: one in the argument parsing of `reihitsu-format`, one in the trace, and one in `Reihitsu.Tooling` that `apply-fix` and `compile-fixture` share. The trace and `Reihitsu.Tooling` also each hold the same handling of the option around its value: the check for a repeated option, the check for a missing value, and the messages of both.

Two definitions in `Reihitsu.Cli` replace them.

**The value**, for all four commands. For a given value, one definition alone decides:

- whether the value is a C# language version;
- the version it resolves to, and whether the value names a version newer than the newest supported one (CLI-004). The formatter's language-version resolution stays the owner of the newest supported version and of the lowering (FMT-PIPE-008); the definition calls it;
- the sentence that reports a value that is not a C# language version (CLI-002). The sentence is written once, and so is the list of example versions in it.

Each command keeps its own form of that sentence. The forms differ in two things: a tool puts its name in front, and starts the sentence with a lower-case letter.

**The option**, for the three tools. One definition reports a repeated option and a missing value, in this order, and asks the definition of the value about a value that was given. `reihitsu-format` does not use it; it asks the definition of the value directly.

Intended behavior does not change. The change doc exists because the change touches a production project next to `Reihitsu.Tooling`.

## Why

A rule stated in three places has to be changed in each of them, and the copies can drift apart. The tools promise to accept exactly the values `reihitsu-format` accepts and to resolve them the same way, so that a question answered with one of them for a version is answered for all of them. That promise holds only while the copies match. The tools' handling of a repeated option and of a missing value is stated twice and can drift apart in the same way.

## Visible output changes

None — no output an end user sees changes. For every value, `reihitsu-format` writes the same message and usage text and exits with the same code (CLI-002, CLI-004). The three tools are not a visible surface, and their output stays the same too.

For the value `99`, each command writes this line to standard error, followed by its usage text, before and after the change, and exits with code 2:

```text
Invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.
trace: invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.
apply-fix: invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.
compile-fixture: invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.
```

The first line is that of `reihitsu-format`.

A tool's lines for a repeated option and for a missing value stay the same too, here for `trace`; `apply-fix` and `compile-fixture` write them with their own name:

```text
trace: --lang-version may only be specified once.
trace: missing value for --lang-version.
```

## Decisions

### Every command keeps its text

The sentence has one owner, but not one form. `reihitsu-format` starts each of its argument errors with a capital letter, and CLI-002 states this one verbatim. The tools start each of theirs with their name, and none continues with a capital letter: some continue with a lower-case letter, others with the name of an option, such as `apply-fix: --lang-version may only be specified once.` One form for all four would change what an end user sees, or make this error the odd one out among a tool's argument errors, and the single owner needs neither.

### Both definitions live in `Reihitsu.Cli`

The accepted values, their resolution, and the message are the CLI's behavior, specified by CLI-002 and CLI-004. The trace is part of `Reihitsu.Cli`, and `Reihitsu.Tooling` already references it and sees its internals, so all callers reach both definitions without a new reference or a public member. A type that is added for the value is a code owner of the CLI spec. A type that is added for the tools' option handling is not, because no spec specifies the tools.

### The tools share the option, `reihitsu-format` only the value

`trace`, `apply-fix`, and `compile-fixture` treat the option alike: the same checks in the same order, with the same messages behind the tool's name. They share all of it. `reihitsu-format` differs from them on purpose, so it shares only the value:

- **A repeated option.** The last value wins in `reihitsu-format`; the tools report an error.
- **A missing value.** `reihitsu-format` keeps its own check and message, which it has in common with its other options that take a value.

The definition of the value is asked only about a value that was given: Roslyn's parser accepts a missing one as the default version, so a missing value is reported before the value is parsed. An empty value was given, and is invalid.

### Every command keeps its warning

The warning for a version that is too new stays with each command, because its text differs: `compile-fixture` compiles, the others format. Whether a value is too new is decided by the definition of the value.

## Alternatives considered

- **One text for all commands** — rejected: see *Every command keeps its text*.
- **The owner in `Reihitsu.Core`** — rejected: it ships inside the analyzer package, where no caller reads a command line, and it cannot reach the formatter's version resolution, because the formatter depends on it.
- **The owner in `Reihitsu.Formatter`, next to the version resolution** — rejected: the formatter takes a parsed version and knows no command-line option, and its assembly ships inside the analyzer package too.
- **Share only the value** — rejected: the trace and `Reihitsu.Tooling` would each keep a copy of the same option handling.
- **Share the option handling among all four commands** — rejected: `reihitsu-format` treats a repeated option differently and has its own message for a missing value, see *The tools share the option, `reihitsu-format` only the value*.
- **Keep the copies and pin them to each other with a test** — rejected: each copy still has to be changed, and the test is one more statement of the rule.
