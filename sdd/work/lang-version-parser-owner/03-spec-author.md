Role: spec author
Commit: 2edd731
Verdict: change doc written

Amendment of `sdd/changes/2026-12/lang-version-parser-owner.md` for decisions 2 to 5 in `00-lead.md` and findings 1 and 2 in `02-skeptic.md`. `Status` is `Accepted`, set on the lead's decision.

## Changed requirements

_None._ CLI-002 and CLI-004 stay as they are, and `sdd/README.md` gives the tools no spec.

What changed in the change doc:

- **Option handling (decision 4).** *What*, *Why*, *Visible output changes*, *Decisions*, and *Alternatives considered* now state two definitions in `Reihitsu.Cli`: the value, for all four commands, and the option around it (repeated option, missing value), for `trace`, `apply-fix`, and `compile-fixture`. `reihitsu-format` uses only the first. The too-new warning stays with each command.
- **Wording (finding 2).** The tools' argument errors are now described as starting with the tool's name and never continuing with a capital letter.

## Examples for the tests

- CLI-002 and the four lines for `99`, as in `01-spec-author.md`.
- The two `trace` lines for a repeated option and a missing value under *Visible output changes*, with the names of the other two tools in front for those. They belong to no requirement, so their tests carry no tag. `02-skeptic.md` lists both messages as pinned for all three tools.

## Examples checked

Run on the unchanged code with `scripts/trace.sh <file>`, `scripts/apply-fix.sh RH3202 <dir>`, and `scripts/compile-fixture.sh <dir>`, on a fixture `class C { }`. Every run exited with 2, and the three tools agree apart from their name:

- `--lang-version` as the last argument: `missing value for --lang-version.`
- `--lang-version 12 --lang-version`: `--lang-version may only be specified once.` The repetition is reported before the missing value.
- `--lang-version 12 --lang-version 99`: `--lang-version may only be specified once.` The repetition is reported before the invalid value.
- `--lang-version 99`: the change doc's line.

`scripts/test.sh --project architecture`: 331 passed, 0 failed, on the final text of the change doc.

## Output questions

_None._

## Internal choices

- A type added for the value becomes a code owner of `sdd/specs/cli/reihitsu-format.md` and of its row in `sdd/specs/README.md`; a type added for the tools' option handling does not, because no spec specifies the tools. Alternative: list both, which would claim behavior the CLI spec does not state.

## Follow-up candidates

_None._
