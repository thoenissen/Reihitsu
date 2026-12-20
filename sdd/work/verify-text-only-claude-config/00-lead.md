# Lead — verify-text-only-claude-config

## Run

- Issue: thoenissen/Reihitsu#2353 — "scripts: verify-text-only treats non-Markdown files under .claude as behavioral"; labels `maintenance`, `agent-filed` (goals are proposals). No comments.
- Branch: `claude/stoic-fermi-xlz1cf` (designated by the session). Draft PR: thoenissen/Reihitsu#2354.
- Slug: `verify-text-only-claude-config`.
- Lane: **tooling** — the issue changes only `scripts/proof/verify-text-only.cs`, `scripts/README.md`, and `tests/Reihitsu.Tooling.Test`, which the lane-check table classifies as tooling and test paths.

## Intake check

Text/tooling goal, checked by reading `main` (af8657e): `scripts/proof/verify-text-only.cs:239` lists `.claude/` in `_nonCompiledPrefixes`, and `scripts/README.md:229` names `.claude/**` among the known non-compiled text paths. The goal does not hold yet; the run goes on.

## Roles

| Role | Runs | Why |
|---|---|---|
| Spec author | skipped | tooling lane |
| Skeptic | skipped | tooling lane |
| Test implementer | runs | the proof is exercised by `tests/Reihitsu.Tooling.Test`; the issue's "Done when" asks for a test of both path classes |
| Implementer | runs | |
| Cleaner | runs | a C# file changes |
| Spec checker | runs | |
| Auditor | runs | |
| Validator | runs | |

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Who writes the `scripts/README.md` paragraph in a lane without a spec author | The implementer, with the code change | Tooling lane runs no spec author; the README is tooling documentation of the script it changes | Repository tooling and its documentation are not a visible surface | — |
| 2 | Cleaner | The first cleaner pass did not format `scripts/proof/verify-text-only.cs` | Fresh cleaner pass for that file (departure from "continue once": the first agent's claim was unchecked, a fresh read is cleaner); the formatter skips it as a syntax error (`#:` directive), nothing changed | Role step 1 covers every changed C# file | Nothing changed | f20a199 |
| 3 | Cleaner | Follow-up candidate: the formatter skips file-based apps that begin with `#:` directives | `register` | Follow-up filter: no damage (the file is skipped, unchanged); no corpus hit (corpus is `src/` and Scruffy; file-based apps live under `scripts/`) | Not taken into the run | — |
| 4 | Audit 1 | Finding 1: Markdown under `.claude/**` (agent and command definitions) carries frontmatter (`tools:`, `model:`, `effort:`) that configures what runs, yet stays text | Adjust the agent-filed goal: every file under `.claude/**` is behavioral, Markdown included — the rule `scripts/**` and `.github/workflows/**` already follow; tests and README follow | A proof errs toward "not proven"; the cost is only a full audit for diffs touching `.claude/**`, which change what agents run. One prefix rule, no frontmatter parsing | Tooling only | — |
| 5 | Audit 1 | Finding 2: README sentence on the lane check names only `scripts/**` | Name `.claude/**` too | PR-introduced documentation gap | Tooling docs | — |
| 6 | Audit 1 | `plans/` prefix in `_nonCompiledPrefixes` matches no tracked path and no documented one | Adjacent fix: remove it, flip its test row | Same array line the run changes; few lines; gets a test | Tooling only | — |
| 7 | Audit 1 | Hint: `TextOnlyProofFixture.RunAsync` repeats `RepositoryScriptRunner.RunAsync` | PR-introduced private copy: test implementer reuses the existing helper where it fits | Avoids a cleanup entry for code the run adds | Tests only | — |
| 8 | Audit 2 | Hint: a `.claude/**` Markdown edit next to a comment-only C# edit under `src/` now gets "no lane" from the lane check instead of `tooling` | Accept | The cautious direction, as `scripts/**` already behaves; past combined commits carried real C# changes | Tooling only | — |

## Follow-up candidates

- The formatter skips a file-based app that begins with a `#:` directive as a syntax error (`04-cleaner.md`) — `register`: no damage, no corpus hit.

## Worklist / next step

- Done: test implementer (5ad9259), implementer (0583816), cleaner (8c9b8a9, f20a199).
- Done: spec checker (78d4d15, consistent); audit 1 (17530c3) at base af8657e: findings.
- Repair round 1 done: 76c69bd, c6a714c; cleaner 1212438; spec checker 8163da0 consistent; merged main 093c57e; audit 2 (8de4ff8) pass.
- **Audited SHA: e522bff** (base 093c57e).
- Next: validator, then publish.
