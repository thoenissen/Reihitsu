Role: spec author
Commit: 8a46f5f
Verdict: change doc written

## Changed requirements

_None._ CLI-002 already states the message of `reihitsu-format` verbatim, and CLI-004 the resolution and the warning; the run changes neither. `sdd/README.md` gives `Reihitsu.Tooling` no spec, and the trace is a non-goal of the CLI spec. The rule pages, the package README, and `scripts/README.md` stay as they are.

Change doc: `sdd/changes/2026-12/lang-version-parser-owner.md` (`Status: Draft`, no visible output changes).

## Examples for the tests

- CLI-002, the `--lang-version` value bullet: the exact message, then the usage text, exit code 2.
- The four lines under *Visible output changes* in the change doc (`99`). The three tool lines belong to no requirement, so their tests carry no tag.

What the existing tests pin, found by searching `tests/` for the sentence:

- `trace`: `PipelineTraceCommandLanguageVersionTests` has the whole line for `99`, an empty value, and `--passes`.
- `apply-fix`: `CodeFixRunCommandLanguageVersionTests` has the whole line for `99`, an empty value, and `--max-iterations`.
- `compile-fixture`: `CompileFixtureCommandArgumentTests` has the whole line for `banana`.
- `reihitsu-format`: no test quotes the whole message. `CliEndToEndTests` checks for `foo` only that the error holds `--lang-version`, `'foo'`, and `reihitsu-format`.

## Examples checked

Run on the unchanged code with a fixture directory that holds one `class C { }`. The commands were `scripts/format.sh <file> --check`, `scripts/trace.sh <file>`, `scripts/apply-fix.sh RH3202 <dir>`, and `scripts/compile-fixture.sh <dir>`, each with `--lang-version <value>`:

- `99`: all four exit with 2 and print the change doc's line for them verbatim, then their usage text.
- An empty value and a single blank: all four exit with 2 with the same sentence and the value quoted.
- `default` and `latest`: accepted by all four, no warning.
- `preview`: accepted by all four with one warning. `compile-fixture` ends it with `compiling for 15.0.`, the others with `formatting for 15.0.`

`scripts/test.sh --project architecture`: 331 passed, 0 failed, with the change doc in the tree.

## Output questions

_None._ The issue asks for one text for all commands, which would change what an end user sees. Decision 1 in `00-lead.md` keeps each command's text, so no visible output is in question.

## Internal choices

- The owner covers the whole meaning of a given value: validity, resolved version, whether it is too new, and the error sentence. Alternative: validity and sentence only, which leaves the resolve-and-compare step written three times.
- The missing value, the repeated option, and the warning text stay with each command. Alternative: share the whole option handling, which the issue's comment puts out of scope.
- The owner lives in `Reihitsu.Cli`, not in `Reihitsu.Core` as the issue proposes as an example. The reasons are in the change doc.
- No code owner is added now, because a named type must exist (`SpecConsistencyTests`). If the implementation adds a type for the owner, its name goes into `Code owners` of `sdd/specs/cli/reihitsu-format.md` and the CLI row of `sdd/specs/README.md` in the same commit. If it adds none, both stay as they are.

## Follow-up candidates

_None._
