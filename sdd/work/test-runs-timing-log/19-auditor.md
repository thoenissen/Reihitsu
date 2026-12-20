Role: auditor
Commit: 0a02c0a5a8b1a226e038bf61905984c9dff5a786
Verdict: pass (#2341: pass; #2345: pass)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named a head SHA and a merge commit `a3a5c18` that do not exist (`git cat-file -t a3a5c18`: not a valid object). The coordinator then corrected both to 0a02c0a5. I checked that SHA against the checkout and the remote myself; see *Scope*.

## Scope

- **State.**
  - The checkout is 0a02c0a5 on `claude/keen-goodall-2ydbqz`, and `git ls-remote` gives the same SHA for the branch.
  - `origin/main` and `git ls-remote origin refs/heads/main` both give 093c57ea15747221572518398ef0b63fb6f582b5, which is an ancestor of the head.
  - 0a02c0a5 is the merge `Merge: 67061877 093c57ea`.
- **The merge is clean.** `git show --cc 0a02c0a5` shows no combined hunk, so there was no conflict resolution. `git diff af8657e9 093c57ea` (merge base to main) and `git diff 67061877 0a02c0a5` are hunk-for-hunk identical. They differ only in the `index` lines of `squad/README.md` and `squad/lead.md`, whose pre-images on the branch carry this run's edits.
- **Kind of audit.** A repair delta against f469f32, at full depth, not a reduced audit. The run's own change since f469f32 outside `sdd/work/` is 644c37a0: `scripts/README.md` (one line) and `squad/roles/validator.md` (+13/−9). That matches `17-implementer.md`. No C#, script, or test file changed, so the evidence of 05, 08, 11, and 16 on `scripts/test.sh` and the Tooling tests is reused. Scope did not grow.
- **Lane.** `scripts/lane-check.sh tooling` on the head prints `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- **Checks 9, 10, 11.**
  - Check 9: both changed paths belong to the run's scope (`00-lead.md` row 10).
  - Check 10: N/A, no visible surface.
  - Check 11: N/A, no code within *Special cases do not grow the source*.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1–5 | closed | Closed in 16. The admitted path set is unchanged: the new check prints the same set as the old regex on every case below, and the constructed renames behave as they did in 16 |
| 6 | closed | `scripts/README.md` *The text-only proof* now says "three places": `lane-check`, the shape check of a reduced audit, and the cleanup proof. `rg -n 'verify-text-only\|proven text-only'` over `squad`, `.claude`, `scripts/README.md`, `AGENTS.md`, and `sdd` (work and notes excluded) finds no fourth use. `lead.md` §6 step 4 is the reduced audit. `lead.md` §7 and `cleaner.md` step 5 are the cleanup proof. `spec-author.md` line 71 relies on the lane check. The new link `../squad/roles/auditor.md#reduced-audit` resolves to `## Reduced audit` |
| 7 | closed | Both members that 16 listed as failing now fail closed, and the member that held still holds. See below |

## thoenissen/Reihitsu#2341

### Finding 7: the build-free check

The new check (`validator.md` *Run*) is two `git diff --name-only --no-renames origin/main...HEAD` calls joined by `&&`, inside `{ …; } 2>&1 || echo "BUILD-FREE CHECK FAILED"`. I constructed these cases in a temporary worktree at `origin/main` (git 2.43, bash), which I have since removed:

| Case | Output | Verdict | Agrees with the rule |
|---|---|---|---|
| `srcfoo/a.md`, `testsx/b.md`, `Src.md` (prefix look-alikes) | nothing | build-free | yes: Markdown outside `src/` and `tests/`. The pathspec `src` matches only `src` and `src/…`, not `srcfoo` |
| `src/Reihitsu.Core/Reihitsu.Core.csproj` | the path (twice, once per call) | not build-free | yes |
| `notes.md/X.cs` (a directory whose name ends in `.md`) | `notes.md/X.cs` | not build-free | yes: the exclude pathspec does not match a leading directory |
| `scripts/run.sh.md` | nothing | build-free | yes, by extension, like the old regex |
| `git mv documentation/rules/general-notes.md documentation/gn.MD` | main check: nothing; rules trigger: `documentation/rules/general-notes.md` | build-free with the self-hosting run | yes |
| Deleting `LICENSE` | `LICENSE` | not build-free | yes |
| HEAD = `origin/main` | nothing, exit 0 | build-free | yes |
| Ref `origin/nope` | `fatal: bad revision …` and `BUILD-FREE CHECK FAILED` | not build-free | yes, fails closed |

`17-implementer.md` also constructed "no merge base" and "outside a repository", both of which fail closed.

Finding 7's members:

- **A `git diff` error:** now fails closed.
  - The error goes to standard output through `2>&1`.
  - A failure of either call reaches `|| echo`.
  - A failure in the first call skips the second through `&&`.
  - A warning on standard error from a successful call also makes the output non-empty, which is the conservative direction.
- **BSD grep:** the check has no `grep`. `{ }`, `&&`, `||`, and `2>&1` are POSIX. The `icase` and `exclude` pathspec magic is in git. So the claim "behaves the same on Linux and macOS" holds.
- **GNU grep, valid base:** the case that held under the old command still holds. On this branch, the implementer and the spec checker both report the same three paths the old command printed.

A path with non-ASCII bytes is now matched on its raw bytes rather than its `core.quotePath` form. A non-ASCII `.md` outside `src/` and `tests/` is therefore build-free, which is correct, where the old command printed it, which was merely conservative. A non-ASCII path under `src/` is printed either way.

The prose around the command holds against it:

- "compares the merge base … lists a renamed file under both paths … any letter case": `...`, `--no-renames`, `icase`.
- "The first call prints … the second …": holds.
- *When you run* line 9 ("a path … the build-free check of *Run* would print") is still well defined.
- The `documentation/rules` trigger's `2>&1` ("prints anything, an error included") is consistent with the main check.
- The *Steps* row "the paths or the error the check printed" matches the new output.

### Changes to `scripts/README.md`

The only change is the count of uses (finding 6). The sentence "The validator's choice of run does not use it" still holds against `validator.md` *Run*.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | none | – |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Build-free case (`validator.md` *Run*) | Every path of `git diff --name-only --no-renames origin/main...HEAD`, through two pathspec filters: `:(icase)src`, `:(icase)tests`, and `:(exclude,icase)*.md`. Any error output also counts | The old regex `^(?!src/\|tests/).*\.md$` (case-insensitive), and the inputs of `scripts/build.sh` and the default run as 16 enumerated them | Same path set on every constructed case, including prefix look-alikes, a `.md` directory, renames, deletions, and letter case. Errors now fail closed. Pathspecs resolve against the working directory, where the old pipeline did not: see *Hints* | ok |
| Self-hosting trigger in a build-free diff | `git diff --name-only --no-renames origin/main...HEAD -- documentation/rules 2>&1` | The rule-page readers listed in 16 | Agree. A rename out of `documentation/rules` fires the trigger (constructed) | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The validator's build-free case | `squad/roles/validator.md` *Run* only. `rg -n 'grep -P\|prints nothing\|BUILD-FREE\|build-free check'` over `squad`, `.claude`, `scripts`, `AGENTS.md`, `CLAUDE.md`, and `sdd` (work excluded) finds only `validator.md` lines 9, 19, 22, 25, and 76 | Single owner |
| Uses of the text-only proof | `scripts/README.md` *The text-only proof* (summary), `auditor.md` *Reduced audit*, `lead.md` §6 step 4 and §7, `cleaner.md` step 5, `lane-check.sh` | The summary now names every use |

### Assertion adequacy
_N/A — no test changed since f469f32 (644c37a0 is Markdown only). No test parses the validator's command blocks (`rg 'test\.sh|build\.sh' tests --glob '*.cs'`: only the Tooling script tests, `TestScriptProjectSelectionTests` reading `scripts/test.sh`, and `MarkdownLinkTests` fixtures)._

### Failure classes dismissed
- FC-001: re-traced. The check's span is unchanged and its errors fail closed (above).
- FC-015: one owner, see *Policy ownership*.
- FC-016: #7's sibling members were enumerated above, none fails for any input the validator produces.
- FC-031: every rewritten sentence describes the new command and count.
- FC-032: the re-run trigger is unchanged and covers every printed path.
- FC-037: not reached. The validator uses no proof, and the reduced audit uses the script.
- FC-002–FC-014, FC-017–FC-030, FC-033–FC-036, FC-038–FC-046: the delta is two process Markdown files. No analyzer, code fix, formatter phase, script logic, or test changed since f469f32.

## thoenissen/Reihitsu#2345

The validator item of `00-lead.md` row 10 holds.

- `validator.md` *Run* states the prefix `SQUAD_ROLE=validator REIHITSU_TIMING_LOG=<repository root>/sdd/work/<slug>/timing.log` as coming from the prompt. Every `scripts/build.sh` and `scripts/test.sh` block in the file spells it out: the architecture, self-hosting, build, and `--no-build` lines.
- The line-count rows and the *Failure on main* run are named as taking it.
- The line-count command lives in `scripts/README.md` and is covered by the sentence in *Run*.
- `scripts/prepare.sh` correctly carries no prefix, because the log records only `build.sh` and `test.sh`.
- `origin/main`'s `test.sh` and `build.sh` support `REIHITSU_TIMING_LOG`, so a *Failure on main* run in a worktree of `origin/main` logs too.
- The form matches `squad/README.md` line 77, `squad/lead.md` §4 (the spawn-prompt prefix of decision 2), and `scripts/README.md` *The timing log*.

Findings: none. Guard scope, policy ownership, assertion adequacy: _N/A — process text only. The single owner of the rule is `squad/README.md` *Rules for every role*, and the others link to it._

## Whole run

### The merge of origin/main 093c57ea

Main changed `AGENTS.md`, `sdd/policy.md`, `squad/README.md` (the follow-up line of *Rules for every role*), `squad/lead.md` (§3 lane text whitespace, §5 rare-shape questions, §8 step 6), `squad/maintainer.md`, `skeptic.md`, `spec-author.md`, and a note. None of its hunks overlaps this run's statements, and every statement of the run is intact on the head:

- `squad/README.md` line 19 (the validator row) and line 77 (the timing-log rule);
- `squad/lead.md` §4 (the spawn-prompt prefix), §8 step 1 (the re-run clause linking *When you run*), and §8 step 4 (the timing log as a source of the note).

`rg -i 'validator|timing|build-free|text-only|test\.sh|build\.sh'` over main's diff to `maintainer.md`, the role files, `policy.md`, and the notes finds only the new note `squad/notes/2026-12-20-ask-unless-example-decides.md`. That note reports a 33-minute validator stage for a Markdown-only diff, which is evidence for this run's build-free case. It states no rule, so nothing contradicts the run.

### Architecture findings
_None._

### Runs
- `scripts/lane-check.sh tooling`: confirmed.
- I constructed the cases in two temporary worktrees on temporary branches. Both are removed: `git worktree list` shows only the main tree.
- No build or test run, so there is nothing in the timing log. No finding turns on a test result.
- I trust the architecture runs of 17 and 18 (302/302). The validator runs on the merged head.

### Hints
- **The working directory.** Pathspecs resolve against the working directory, so the check depends on where it runs. The old pipeline did not, because `--name-only` prints root-relative paths.
  - Constructed: with `src/Reihitsu.Cli/README.MD` changed, the check prints the path from the root, but prints nothing from `src/Reihitsu.Cli/`. That is a fail-open.
  - From `squad/` it over-prints, which fails closed.
  - Not a finding, because no caller produces the input. Every command in `validator.md` is root-relative (`scripts/prepare.sh`, `scripts/test.sh`), so the role runs from the repository root, and the agent harness resets the working directory to the root between calls.
  - Fix if wanted: `:(top,icase)src`, `:(top,icase)tests`, and `:(top,exclude,icase)*.md` make the check independent of the directory. Constructed: `:(top,icase)src` prints the README from `src/Reihitsu.Cli/`.
- The `validator.md` wording "the timing-log prefix of your prompt" assumes the prompt carries it. `lead.md` §4 makes it do so, and the file spells the prefix out in any case.

### Follow-up candidates
_None._

### Memory
I used no user memory. The memory index held no note.
