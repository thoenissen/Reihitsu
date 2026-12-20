Role: implementer
Commit: 6c05a4c
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/README.md` | The `Example:` bullet of *Spec format* now states one rule with two sub-bullets: before/after C# where the behavior is code (a non-C# input the code works with — `reihitsu.json`, an `<include>` XML file, a Razor file — in a block of its language; code whose whitespace `csharp` cannot show, such as a tab, in a `text` block whose sentence names the stand-in character); and the shape of *Surfaces that are not code* for a CLI option, exit code, or message, or a Playground control or display state | #2300 |
| `squad/roles/spec-author.md` | Job step 2: `Example:` takes the shape `sdd/README.md` gives for the surface — C# for code, *Surfaces that are not code* for CLI and Playground — with links to both | #2300 |
| `sdd/templates/spec.md` | A placeholder line above the `csharp` skeleton names the same rule | #2300 |

Conformance of existing specs, checked by fence language over `sdd/specs` (`grep -rhoE '^```[a-z]+' sdd/specs | sort | uniq -c`): `csharp` 5071, `json` 42, `text` 33, `shell` 19, `razor` 8, `xml` 5. `shell` and `text` in `cli/reihitsu-format.md` (command lines, multi-line output; exit codes in words; short commands inline) and `text` in `playground/playground.md` (multi-line messages; one-line message quoted in the sentence) follow the *Surfaces that are not code* sub-bullet. The three `text` blocks in `shared/attribute-targets.md` are tab-indented C# with `→` named in the sentence, and `json`/`xml`/`razor` are non-C# inputs; both fall under the code sub-bullet. No spec needed a change.

## Policy owners
N/A — Markdown process docs only; no code policy touched. The rule's one owner is `sdd/README.md`, *Spec format*; the role file and template point at it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project architecture` — `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331`
- `scripts/lane-check.sh tooling --head worktree` — `LANE CHECK: confirmed — claimed tooling, diff needs tooling`

## Disputed tests or scope
The issue names only CLI and Playground surfaces, but its *Done when* asks that existing specs conform; the `text` blocks in `shared/attribute-targets.md` (tab-indented C#) and the `json`/`xml`/`razor` blocks are not CLI or Playground, so the `sdd/README.md` code sub-bullet names them explicitly rather than leaving them outside the rule. The lead may judge whether that sentence is in scope.

## Architecture findings
_None._

## Follow-up candidates
_None._
