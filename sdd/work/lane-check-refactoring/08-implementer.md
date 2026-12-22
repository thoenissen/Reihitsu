Role: implementer
Commit: 8e259954b8676e1cf4521dbe7f1c43113e058c81
Verdict: tests pass

Issue: thoenissen/Reihitsu#2416, repair round 2, finding 1 of `06-auditor.md`, by decision 5 of `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/LaneClassifier.cs` | `Covers`: a `bug-fix` claim covers a diff that needs `tooling`. The summary states the new second order and defines covering as "the required lane or a wider one", no longer by the roles a lane runs | *Required result*, coverage and widening orders |
| `scripts/README.md` | *The lane check*: second widening order; `bug-fix` covers `tooling`, also with a change doc, and `tooling` covers neither `bug-fix` nor `wording`; a change doc without a wording **or tooling** path needs `behavior-change` | Same |
| `squad/lanes.md` | Last paragraph: the same three statements; the sentence about a widening that crosses the orders is gone, since tooling → bug fix now lies on the second order | Same |

Two choices to check:
- The old definition by roles is not exact for the wording lane, which runs the spec author while `tests` and `bug-fix` cover it without always running one. The order holds for every pair.
- "A change doc without a wording path still needs `behavior-change`" already contradicted rule 3 of `scripts/README.md` for tooling with a change doc. Both places are corrected.

Every member the auditor lists as failing is repaired: tooling alone, with a test, and with text. Tooling with a change doc is covered too, by decision 5.

Read and unchanged, because they state neither coverage nor an order that is now wrong: `squad/lead.md` section 3 (points to `lanes.md`), `sdd/README.md`, `squad/several-issues.md`, the role files, `scripts/lane-check.sh`, `Lane.cs`, `ExitCodes.cs`, `LaneCheckCommand.cs`. The old order remains only in accepted change docs, which are history.

## Policy owners
`git grep -nE "tooling(\`)? (→|->)|tooling, behavior change|cover each other" -- ':!sdd/work'` and a search for `widen|wider|claimed|cover` over `squad`, `scripts`, `.claude`, `src/Reihitsu.Tooling`, and the Markdown files: one code owner, `LaneClassifier.Covers`; prose in `scripts/README.md`, *The lane check*, and `squad/lanes.md`.

## Production diff size
Run: 3 files changed, 15 insertions(+), 37 deletions(-); no new type. This round: 1 file changed, 4 insertions(+), 3 deletions(-).

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~LaneC"`: 5 failed, 207 passed, as handed over.
- After it, the same command: 212 passed, 0 failed.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.
- The auditor's counterexample through `scripts/lane-check/lane-check.cs --lane bug-fix --text-only fail`: `LANE CHECK: confirmed — claimed bug-fix, diff needs only tooling`, exit 0.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
