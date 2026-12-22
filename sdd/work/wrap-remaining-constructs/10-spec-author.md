Role: spec author
Commit: cec2193
Verdict: spec written

Wording corrections for decisions 9 and 10 only. No visible output changes. The task and the lead's decisions named the outcome of both corrections; I checked each against the requirements and the implemented formatter.

## thoenissen/Reihitsu#2229

### Changed requirements

- FMT-BREAK-095 — An array initializer that is too long gets one element per line — clarified. One new sentence: a row the author wrote over several lines whose lines are all within the maximum keeps the line breaks between its elements when the initializer around it breaks, with its braces where FMT-BREAK-046 puts them. The length condition is needed: a row with a line that is still too long is a break point of its own and gets one element per line.

The change doc does not repeat either statement, so it is unchanged.

### Examples for the tests

No example was added to the spec. A test of the sentence can use this input at a limit of 80, in a method body, where the array still has a line over the limit once the row has its own lines:

```csharp
        int[,] table = { { 400000001, 400000002, 400000003 }, { 400000004, 400000005, 400000006 }, { 7,
            8, 9 } };
```

```csharp
        int[,] table = {
                           { 400000001, 400000002, 400000003 },
                           { 400000004, 400000005, 400000006 },
                           {
                               7,
                               8, 9
                           }
                       };
```

### Examples checked

`scripts/format.sh --max-line-length 80`, twice, on throwaway fixtures; the second run changed nothing, and `scripts/compile-fixture.sh` compiled every input and output.

- FMT-BREAK-095 — the case above, and the same with the row first: the row keeps `7,` and `8, 9`.
- FMT-BREAK-095, other side of the length condition — a row over two lines with a line over 80 characters: one element per line.
- FMT-BREAK-046, unchanged — when the row's own lines already bring the array within the limit, the array is not broken by its length, and the rows that fit keep sharing a line: `{ 400000001, 400000002, 400000003 }, { 7, 8, 9 },`.

### Output questions

_None._

### Internal choices

- The case is stated as a sentence without a spec example, since FMT-BREAK-046 already shows a row over two lines. Alternative: add the example above to FMT-BREAK-095.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

- FMT-BREAK-100 — A tuple is on one line or one element per line — clarified. The later elements of a tuple expression stand under the first one (FMT-INDENT-012); the later names behind a `var` are continuation lines, one level deeper than the line their construct starts on (FMT-INDENT-034). The change doc says only that the names follow the rule of one element per line and names no column, so it is unchanged.

### Examples for the tests

None new. `TupleThatCannotStandOnOneLineGetsOneElementPerLine`, row "Comment between the names behind var", already expects this column.

### Examples checked

Same commands as above; stable and compiling.

- FMT-BREAK-100, names behind a `var`, with a `//` comment behind the first name: in a deconstruction, a `foreach`, and an `is var (…)` in an `if` condition, the later names stand four columns right of the statement; in an `is var (…)` on a line that starts with `&&`, four columns right of the `&&`.
- FMT-BREAK-100, tuple expression — `(int d, // c⏎int e) = pair` puts `int e` under `int d`.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- Architecture tests, run in a separate worktree with these spec edits: 367 passed, 0 failed.
- By mistake I ran `scripts/format.sh --help` once in the shared tree. It rebuilt the CLI there in Debug: `Reihitsu.Core`, `Reihitsu.Analyzer`, `Reihitsu.Formatter`, and `Reihitsu.Cli` under `src/Reihitsu.Cli/bin/Debug` were written from 23:03:05 to 23:03:13. The test implementer's Release build in the timing log (23:01:55, 68 seconds) succeeded, and so did its later runs of the formatter and architecture tests. No tracked file was changed by it. Every other run of mine used the separate worktree.
