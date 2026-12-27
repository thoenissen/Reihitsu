Role: implementer
Commit: b8980bf
Verdict: tests pass

`Commit` is the commit this work started from. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DocumentationText.cs` | The prefix of a `cref` value does not count as text (`GetCrefWithoutPrefix`), on any element. One `HasTextValue` for each form of an attribute: in the compiler's XML the prefix is removed from every `cref`; in the written form only where the parser reads the value as an `XmlTextAttributeSyntax`, because the compiler writes `!:` in front of the others | SHARED-DOC-010, and through it SHARED-DOC-014, RH8030-003, RH8031-001, RH8031-002 |

Decision 14 (`xmlns:x`) needed no code.

## Policy owners
- What counts as text: `DocumentationText` only, as in `06-implementer.md`.
- The prefix of a `cref`: `rg -n '"cref"' src -g '*.cs'` finds `DocumentationText` and `DocumentationAnalysisUtilities.HasCrefAttribute`, which asks only whether the attribute exists.

## Production diff size
Whole run, this round included: `git diff --shortstat origin/main -- src`: 12 files changed, 560 insertions(+), 141 deletions(-). This round: 1 file, 40 insertions(+), 2 deletions(-), no new type.

## Deleted special cases
_N/A._

## Tests run
- The two classes of `12-test-implementer.md`, Debug, before the change: 20 failed, 153 passed, as it says. After: 173 passed, 0 failed. `VerifyRule` runs LF and then CRLF, so the 20 have now run under both.
- The filter of `06-implementer.md` (that of `05-test-implementer.md` plus RH8105, RH8107, RH820x), Debug: 1418 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`, Release, with no other build: 7 passed, 0 failed, one run.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`
- Temporary tests, removed. The two runs of `timing.log` between the 1418 tests and the cost class belong to them and fail on purpose or because of my own wrong guesses.
  - Without text, written and through every rule: `<see cref="&#x1D49C;:"/>` (the first character is a surrogate pair) and `<see cref="T:&#x200B; &#x7F;"/>`.
  - With text: `<see cref=" T:"/>`, `<see cref="T::"/>`, `<see cref="T:&#x200B;A"/>`, and `<see cref=" :"/>`, for which the compiler writes `cref="!: :"`.

## Disputed tests or scope
- Input that no requirement or test names, for information: for a `cref` with an unescaped character outside the basic plane, such as `<see cref="𝒜:"/>` or `<see cref="𝒜:A"/>`, the compiler wrote no documentation at all in the temporary test. `<summary><see cref="𝒜:"/></summary>` is not reported by RH8030, while RH8031 reports the `extension` keyword. This round's code does not decide that: the parser reads the value as an `XmlCrefAttributeSyntax`, which takes the unchanged path. Not run on `main`.

## Architecture findings
_None._

## Follow-up candidates
_None._
