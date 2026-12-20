Role: implementer
Commit: 812adfa (base; this commit carries the change and this handover)
Verdict: #2341: tests pass; #2345: tests pass (nothing to do)

Carries out `00-lead.md` *Decisions taken* row 7 (architecture finding from `11-auditor.md` finding 5); not a repair round. The prompt named the recorded decision and the files to change, and carried no other intended fix, suspected cause, or hoped-for verdict; the wording is derived from row 7 and the files.

## thoenissen/Reihitsu#2341

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/validator.md` | *Run* is now the one statement of the **build-free case**: every changed path is a Markdown file outside `src/` and `tests/`, checked by `git diff --name-only --no-renames origin/main...HEAD \| grep -Piv '^(?!src/\|tests/).*\.md$'` printing nothing (`--no-renames` lists both paths of a rename, so moving a README out of `src/` does not escape; quoted non-ASCII paths fail the pattern and so get the default run). The `scripts/verify-text-only.sh` step is removed from the run; the paragraph says the paths alone decide and states that other documents link here. The self-hosting run narrows to `documentation/rules` (also with `--no-renames`). The *Otherwise* paragraph names the proof-passing C# and packed-README cases and that the default run covers the package README through the Analyzer self-hosting tests. Line-count paragraph, intro, *Must not* exception, and *Steps* table (proof row replaced by a `build-free check` row) aligned. | Decision 7 |
| `squad/lanes.md` | *Order*: the validator summary no longer restates a condition; it links to `roles/validator.md#run`. | Decision 7 |
| `squad/README.md`, `.claude/agents/validator.md` | Role summaries say "in its build-free case" and link/point to `validator.md` *Run*. | Decision 7 |
| `squad/roles/implementer.md` | Step 7 names its own trigger (a rule page or the package README; the implementer never runs the default run, so it keeps covering both locally) and takes only the command from `validator.md#run`, no longer "the check". | Decision 7 |
| `scripts/README.md` | *The text-only proof*: the validator is removed from the proof's uses; one sentence says its run is decided by paths, with the link. | Decision 7 (consistency) |

`squad/roles/test-implementer.md` has no reference to the build-free case (line 60 names only focused runs and the architecture tests) and is unchanged.

### Policy owners
- The validator's build-free case: owner `squad/roles/validator.md` *Run*; links from `squad/lanes.md` *Order*, `squad/README.md`, `.claude/agents/validator.md`, `squad/roles/implementer.md` step 7, `scripts/README.md` *The text-only proof*. Found with `rg -n -i "text-only|no compiled file|build-free|files? the build reads|validator.md#run|self-hosting" squad .claude scripts/README.md AGENTS.md CLAUDE.md sdd/README.md sdd/policy.md`. Remaining proof uses (`lead.md` line 151, `cleaner.md`, `spec-author.md`, `AGENTS.md`, FC-037) are lane and comment-cleanup uses, unchanged.

### Production diff size
No `src` or script change: 6 Markdown files. No new type.

### Deleted special cases
_N/A._

### Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- The path filter was checked by hand on a list holding `squad/lanes.md`, `src/Reihitsu.Cli/README.MD`, `documentation/rules/RH0001.md`, `README.md`, `scripts/test.sh`, `tests/x/README.md`, `foo.MD`: it printed exactly the `src/`, `tests/`, and `.sh` paths.

### Disputed tests or scope
- `squad/lanes.md` *Order* still lists "files the build reads" (project, solution, `.props`, `.targets`, `.editorconfig`) for the tooling-lane **cleaner** skip, the second statement the auditor named under *Policy ownership*. It is a different decision (when the cleaner has nothing to format or build, e.g. Bash-only diffs), not the validator's build-free case, so I left it: linking it to the validator's case would make the cleaner run on Bash-only diffs. A packed-README deletion that skips the cleaner is now caught by the validator's default run. The lead decides whether it needs its own wording.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2345

Nothing to do: decision 7 concerns #2341 only.
