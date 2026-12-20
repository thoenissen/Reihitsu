Role: implementer
Commit: 22e3d87
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/auditor.md` | New section *Reduced audit*: two shapes the auditor establishes itself — text only (`scripts/verify-text-only.sh` exits 0) and unused usings only (C# diffs delete only `using` directive or blank lines, proof passes for the rest with `--exclude` per such file); the checks and failure classes each shape keeps (text: check 1, statements/links/other owners of the changed text, checks 8–10, FC-031, FC-037; usings: checks 1, 8, 9, FC-006, FC-020, FC-037); new verdict `full audit needed` for a reduced spawn on a diff of neither shape; `Scope` names the audit depth | #2344 goal 1 |
| `.claude/agents/auditor-light.md` | New wrapper: same role file, `opus`, `effort: medium`, same tools, spawned for a reduced audit | #2344 goal 1 (medium effort) |
| `.claude/agents/README.md` | Row for `auditor-light` | #2344 goal 1 |
| `squad/lead.md` | Section 6: new step 4, decide the audit's depth from the diff and spawn the reduced-audit definition where the harness has one; `full audit needed` is answered by a full audit and uses no repair round. The `ls-remote` step moved to 5 so it stays next to the spawn | #2344 goal 1 |
| `sdd/README.md` | *When a change doc is required*, *Not required*: a change with no observable behavior (removing unused `using` directives, a comment or documentation edit, a refactoring that keeps every output) | #2344 goal 2 |

The docs and wording lanes already run no auditor (`squad/lanes.md`), as `00-lead.md` found; the role file says so and changes nothing there.

## Policy owners
- `rg -n "verify-text-only|text-only" squad sdd/README.md .claude scripts/README.md` (notes and deferred excluded): the shape "text only" is owned by `scripts/verify-text-only.sh` (`scripts/README.md`, *The text-only proof*); the role file only calls it. Other users: `squad/lead.md` section 7 (comment cleanup proof), `squad/roles/cleaner.md`, `squad/roles/spec-author.md`, `squad/failure-classes.md` FC-037 — unchanged and consistent.
- `rg -n -i "effort" squad CLAUDE.md .claude/agents/README.md`: effort is set only in the wrapper frontmatter and recorded in `.claude/agents/README.md`; role files stay agent-neutral, so `auditor.md` and `lead.md` say "where the harness sets a reasoning effort per role" instead of naming `auditor-light`.
- The audit's depth has one owner, `squad/roles/auditor.md`, *Reduced audit*; `squad/lead.md` step 4 refers to it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. No new type. `scripts/verify-text-only.sh --head worktree`: `TEXT-ONLY PROOF: PASS — base=1b07ee5 head=worktree — 6 changed file(s) (6 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`. `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~MarkdownLinkTests"`: `Passed! - Failed: 0, Passed: 12, Skipped: 0, Total: 12`.

## Disputed tests or scope
- Scope: a new agent definition, `.claude/agents/auditor-light.md`. Effort is fixed per wrapper in its frontmatter and the lead passes no model or effort argument, so "at medium effort" needs a second definition; the alternative is to keep one `auditor` at `high` and reduce only the checks, which drops the wrapper and the README row and keeps `lead.md` step 4 generic. Lead decides.
- The unused-usings shape is established by reading the diff, not by a script: no tool proves a deleted `using` was unused. The reduced audit keeps FC-006 and FC-020 for that reason.
- The issue's third example (a one-line refactor proven equivalent) is neither shape and keeps the full audit; the issue's proposal does not name it.

## Architecture findings
_None._

## Follow-up candidates
_None._
