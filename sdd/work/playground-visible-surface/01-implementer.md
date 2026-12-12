Role: implementer
Commit: 4fdb1af
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/maintainer.md` | The list of visible surfaces gains a sixth entry: "the Playground page — what it shows for an input: the formatted output, the highlighting, the error marks, and the messages." The rules after the list are surface-neutral, so a change to what the page shows is in question under the same conditions as the other surfaces. | thoenissen/Reihitsu#2217 |
| `squad/roles/auditor.md` | Check 10 (*Visible output is decided*) names the Playground page among the visible surfaces. | thoenissen/Reihitsu#2217 |
| `sdd/asking-the-maintainer.md` | *Output questions* names the Playground page among the surfaces whose answer makes an output question. | thoenissen/Reihitsu#2217 |
| `sdd/templates/change.md` | The `Visible output changes` placeholder names the Playground page. | thoenissen/Reihitsu#2217 |
| `sdd/README.md` | *Change docs*, `Visible output changes`, names the Playground page. | thoenissen/Reihitsu#2217 |

The issue names `squad/` files only; its "Done when" asks for the page "wherever the list appears". The same list is repeated in the last three files under `sdd/` (one tooling, two text paths), so they were changed too for consistency. Found with `rg -n -i "rule pages|code-fix results|CLI behavio|end user sees|visible surface|formatter's output"` over `squad`, `sdd` (without `work/`, `changes/`, `specs/`), `AGENTS.md`, `CLAUDE.md`, `.claude`; `squad/README.md`, `AGENTS.md`, and `squad/lead.md` say "what an end user sees" without listing surfaces and needed no change. Merged change docs under `sdd/changes/` and run notes under `squad/notes/` are historical records and were left unchanged.

The wording of the new entry is my choice under the lead's decision 1; the entry's parts follow the visible behavior `sdd/specs/playground/playground.md` specifies (output, highlighting, error marks, messages).

## Policy owners
`squad/maintainer.md` owns the list of visible surfaces; the four other files repeat it. Search as above; every repetition found is updated.

## Production diff size
None — `git diff --shortstat origin/main...HEAD -- src` is empty; no new type.

## Deleted special cases
_N/A._

## Tests run
No test covers process Markdown. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
None. The three `sdd/` files are outside the issue's named `squad/` area but repeat the same list (see *Changes*); the lead may drop them.

## Architecture findings
_None._

## Follow-up candidates
_None._
