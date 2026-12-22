# The `--lang-version` value has one parser

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | none — CLI-002 and CLI-004 stay as they are; only the code that implements them is shared |

## What

Four commands take the option `--lang-version <version>`: `reihitsu-format`, the pipeline trace (`trace`), the code-fix fixture runner (`apply-fix`), and the fixture compiler (`compile-fixture`). Three places decide what its value means: one in the argument parsing of `reihitsu-format`, one in the trace, and one in `Reihitsu.Tooling` that `apply-fix` and `compile-fixture` share.

One definition in `Reihitsu.Cli` replaces them. For a given value, it alone decides:

- whether the value is a C# language version;
- the version it resolves to, and whether the value names a version newer than the newest supported one (CLI-004). The formatter's language-version resolution stays the owner of the newest supported version and of the lowering (FMT-PIPE-008); the definition calls it;
- the sentence that reports a value that is not a C# language version (CLI-002). The sentence is written once, and so is the list of example versions in it.

Each command keeps its own form of that sentence. The forms differ in two things: a tool puts its name in front, and starts the sentence with a lower-case letter.

Intended behavior does not change. The change doc exists because the change touches a production project next to `Reihitsu.Tooling`.

## Why

A rule stated in three places has to be changed in each of them, and the copies can drift apart. The tools promise to accept exactly the values `reihitsu-format` accepts and to resolve them the same way, so that a question answered with one of them for a version is answered for all of them. That promise holds only while the copies match.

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

## Decisions

### Every command keeps its text

The sentence has one owner, but not one form. `reihitsu-format` starts each of its argument errors with a capital letter, and CLI-002 states this one verbatim. The tools start each of theirs with their name and a lower-case letter. One form for all four would change what an end user sees, or make this error the odd one out among a tool's argument errors, and the single owner needs neither.

### The owner lives in `Reihitsu.Cli`

The accepted values, their resolution, and the message are the CLI's behavior, specified by CLI-002 and CLI-004. The trace is part of `Reihitsu.Cli`, and `Reihitsu.Tooling` already references it and sees its internals, so all callers reach the owner without a new reference or a public member. A type that is added for it is a code owner of the CLI spec.

### Only the value is shared

What surrounds the value stays with each command, because the commands differ there on purpose or in their own conventions:

- **A repeated option.** The last value wins in `reihitsu-format`; the tools report an error.
- **A missing value.** `reihitsu-format` and the tools keep their own messages. The definition is asked only about a value that was given: Roslyn's parser accepts a missing one as the default version, so each command still reports it before the value is parsed. An empty value was given, and is invalid.
- **The warning for a version that is too new.** Its text differs per command: `compile-fixture` compiles, the others format.

## Alternatives considered

- **One text for all commands** — rejected: see *Every command keeps its text*.
- **The owner in `Reihitsu.Core`** — rejected: it ships inside the analyzer package, where no caller reads a command line, and it cannot reach the formatter's version resolution, because the formatter depends on it.
- **The owner in `Reihitsu.Formatter`, next to the version resolution** — rejected: the formatter takes a parsed version and knows no command-line option, and its assembly ships inside the analyzer package too.
- **Share the whole option handling, with the repeated option and the missing value** — rejected: see *Only the value is shared*.
- **Keep the copies and pin them to each other with a test** — rejected: each copy still has to be changed, and the test is one more statement of the rule.
