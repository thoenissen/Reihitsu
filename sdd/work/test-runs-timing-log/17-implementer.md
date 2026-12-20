Role: implementer
Commit: 644c37a0
Verdict: #2341: tests pass; #2345: tests pass

Repair round 3 (the last): findings 6 and 7 of `16-auditor.md` and the #2345 item of `00-lead.md` *Decisions taken* row 10. The prompt carried no intended fix; the auditor's suggested change was taken as a suggestion and the command was re-derived and tested.

## thoenissen/Reihitsu#2341

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/validator.md` *Run* | Replaced the `grep -P` pipeline with a check that uses only `git` and POSIX shell syntax and fails closed: `{ git diff --name-only --no-renames origin/main...HEAD -- ':(icase)src' ':(icase)tests' && git diff --name-only --no-renames origin/main...HEAD -- ':(exclude,icase)*.md'; } 2>&1 \|\| echo "BUILD-FREE CHECK FAILED"`. The text now says that any output, an error included, means "not build-free". The `documentation/rules` trigger now reads `2>&1` "prints anything, an error included". The *Steps* row `build-free check` now records "the paths or the error the check printed". | Finding 7 (row 10) |
| `scripts/README.md` *The text-only proof* | "two places" became "three places". The added use is the shape check of a reduced audit, linked to `squad/roles/auditor.md#reduced-audit`. | Finding 6 (row 10) |

Why two calls rather than one: git pathspecs cannot say "not Markdown, or under `src/`/`tests/`" in a single call, because an exclude applies to every positive pathspec. The two calls together print every path the old regex printed. A path under both prints twice, which does not matter. `icase` on `src`/`tests` keeps the old `grep -i` parity.

Constructed cases: a temporary worktree at `origin/main`, the script run with `sh` (dash) and with bash. zsh is not installed here; the syntax is POSIX. The worktree and its temporary branch have been removed.

| Case | Output | Verdict |
|---|---|---|
| This branch (head 21054cb) | `scripts/test.sh` and the two Tooling test files, the same set as the old command | not build-free |
| Edit `documentation/cognitive-complexity.md` and rename `README.MD` → `x.MD` | nothing, exit 0 | build-free |
| Edit `src/Reihitsu.Cli/README.MD` | that path | not build-free |
| `git mv src/Reihitsu.Cli/README.MD documentation/cli.md` | `src/Reihitsu.Cli/README.MD` | not build-free |
| Edit `Directory.Build.props` | that path | not build-free |
| Markdown plus `.editorconfig` | `.editorconfig` | not build-free |
| Ref `origin/nonexistent` | `fatal: bad revision …` + `BUILD-FREE CHECK FAILED` | not build-free |
| Orphan HEAD (no merge base) | `fatal: origin/main...HEAD: no merge base` + `BUILD-FREE CHECK FAILED` | not build-free |
| Run outside a repository | git usage text + `BUILD-FREE CHECK FAILED` | not build-free |
| HEAD = `origin/main` | nothing | build-free |

### Policy owners
- The build-free case: `squad/roles/validator.md` *Run* stays the single owner. `rg -n "prints nothing|build-free check|grep -P" squad .claude scripts/README.md` finds only `validator.md`. Line 9 refers to "the build-free check of *Run*" and still holds.
- Uses of the text-only proof: `rg -n verify-text-only` finds `lead.md` §6 step 4/§7, `auditor.md` *Reduced audit*, `cleaner.md` step 5, and `lane-check.sh`. The summary in `scripts/README.md` now names all three uses.

### Production diff size
No `src` or script change (`git diff --shortstat origin/main...HEAD -- src` is empty). This round changes Markdown only: 2 files, +14/−10. No new type.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2345

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/validator.md` *Run*, *Failure on main* | A new paragraph at the head of *Run* says that every `build.sh`/`test.sh` command in the file starts with `SQUAD_ROLE=validator REIHITSU_TIMING_LOG=<repository root>/sdd/work/<slug>/timing.log`, and links to `../README.md#rules-for-every-role`. Every build and test command block now spells out the prefix. The line-count rows and the *Failure on main* run are named as taking it too. | Row 10, #2345 item (the validator missed the log despite its prompt) |

## Whole run

### Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 302, Skipped: 0, Total: 302`.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

### Memory
I used no user memory. The memory index held no note.
