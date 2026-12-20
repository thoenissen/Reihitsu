Role: auditor
Commit: f469f32da41dac51a6dc7c24632e31e162b951a2
Verdict: findings (#2341: findings, low only; #2345: pass)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the decisions (`00-lead.md` rows 7–9) and the questions to answer, and I derived the answers below from the files.

## Scope

- **State.** The checkout is f469f32 on `claude/keen-goodall-2ydbqz`. I fetched `origin/main`. It and `git ls-remote origin refs/heads/main` both give af8657e9c75e060df6daa734b9b9993e4442cfc9, the SHA in the prompt. It is an ancestor of the head. The merge f469f32 is clean: `git show --cc` shows no conflict resolution, and `git diff e6e6c204 f469f32` is exactly af8657e9's seven files.
- **The run's own change since 1122a77 outside `sdd/work/`.** This is f567869 (decision 7) and 11f34c4 (repair round 2, decision 9). It covers seven Markdown files: `squad/roles/validator.md`, `squad/lanes.md`, `squad/lead.md` (§8 step 1), `squad/README.md`, `squad/roles/implementer.md` (step 7), `.claude/agents/validator.md`, and `scripts/README.md` (*The text-only proof*). That matches `12-implementer.md` and `14-implementer.md`. `scripts/test.sh` and the Tooling tests are unchanged since 1122a77, so the evidence from 05, 08, and 11 is reused.
- **Kind of audit.** A delta audit at full depth, not a reduced one. I also checked af8657e9's statements against this run's statements on when and how the validator runs.
- **Lane.** `scripts/lane-check.sh tooling` on the head prints `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- **Checks 9, 10, 11.**
  - Check 9 (scope): every changed path is tooling, text, or a Tooling test.
  - Check 10: N/A, no visible surface.
  - Check 11: N/A, no code within *Special cases do not grow the source*.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | A rule-page edit still triggers the self-hosting run. Under the narrowed self-hosting check, a package-README edit is no longer build-free, so it gets the default run, which includes `Reihitsu.Analyzer.Test`'s `SelfHosting` namespace. |
| 2 | closed | Untouched. |
| 3 | closed | Untouched. |
| 4 | closed | Unchanged since 11. Any `.cs` path lies under `src/` or `tests/`, so the check prints it. |
| 5 | closed | Closed by its cause, see below. |

## thoenissen/Reihitsu#2341

### Does decision 7 close #5 by its cause, and does the class stay closed

Yes. The build-free case is now decided by the changed paths alone: every changed path must be `*.md` (case-insensitive) outside `src/` and `tests/`. The text-only proof is no longer the predicate. The class shared by #1, #4, and #5 is "the build-free predicate admits a diff on which a default-run check fails". I enumerated it again along its axes.

**Build inputs outside `src/` and `tests/`.**
- `rg '\.md'` over every `*.csproj`, `*.props`, `*.targets` finds only the two `README.MD` files packed from their own project directories.
- Includes that reach outside a project directory (`Include="..\..`) are `ProjectReference`s and `..\..\LICENSE` (not Markdown).
- `git ls-files` outside `src/` and `tests/` lists `Directory.Build.props`, `.editorconfig`, `reihitsu.json`, `binaries/`, `Reihitsu.sln`, `LICENSE`, scripts, and `.github/` as the only non-Markdown files. None is Markdown, so each is printed and leads to the default run.
- Markdown solution items (`AGENTS.md`, `CLAUDE.md`, `README.MD`, `documentation/**`) are not built. 11 constructed a deletion that builds with 0 errors.
- Result: the sentence "every other build input is not Markdown" holds.

**Default-run tests that read Markdown outside `src/` and `tests/`.** I searched with `rg` over `tests/` outside `Reihitsu.ArchitectureTests` and `Reihitsu.SelfHosting.Test` for repository reads.
- `Reihitsu.Analyzer.Test` `SelfHosting` reads `documentation/rules/RH*.md` and `general-notes.md`. The `--no-renames … -- documentation/rules` trigger covers it.
- `LaneClassifierTests.ClassifyPathClassifiesEveryRootMarkdownFile` reads root `*.md`. It holds, because `IsRootMarkdownText` classifies every root `.md`.
- `AnalyzerMetadataDiscovery` reads `src/Reihitsu.Analyzer.Package/README.MD`, which is now under `src/` and therefore printed.
- No script reads repository Markdown (`rg '\.md' scripts/*.sh`: comments only).

**Renames.** These are newly admitted: before decision 7 the proof failed on every rename. I constructed three cases in a temporary worktree.
- `git mv src/Reihitsu.Cli/README.MD documentation/cli.md`: the check prints `src/Reihitsu.Cli/README.MD`, so the change is not build-free. Without `--no-renames` it would print nothing, so the flag is load-bearing and present.
- `git mv documentation/cognitive-complexity.md documentation/cc.MD`: the check prints nothing, so the change is build-free. That is correct: it is only a solution item, and no default-run test reads it.
- A rename of a rule page lists both paths under `documentation/rules`, so the self-hosting run fires.

**Path encoding.** A non-ASCII path is quoted by `core.quotePath` and ends in `"`, so it fails the pattern and is printed. That is the conservative direction.

The only gap I found is in how the check is executed, not in the set of paths it admits: see #7.

### Is the repair of `13-spec-checker.md` sound

Yes.
- `validator.md` *When you run*, the `lanes.md` docs-lane cell, and `lead.md` §8 step 1 all take their condition from *Run*. None restates it.
- The docs-lane cases decide as follows:
  - build-free with no rule page: no validator.
  - build-free with a rule page: architecture tests plus self-hosting.
  - packed README or text-only `.cs`: full run.
- These cases agree with *Run*. They also close the follow-up candidate superseded by decision 9.
- When the docs lane skips the validator, the first run is still decided "on the final tree", so a rule page added later is caught.
- The re-run trigger (a path the check would print, or one under `documentation/rules/`) is broader than the old "compiled file" trigger and never narrower.
- `rg -n -i "compiled file|compiled change"` finds only the auditor clause in `lead.md` §8 step 1 and FC-032. Neither is a validator condition.

### Consistency with af8657e9 (reduced audit)

- `lead.md` §6 step 4 and `auditor.md` *Reduced audit* decide the audit's depth by the proof plus "Markdown or C# the proof covers". The validator decides its run by paths. These are separate decisions, and they compose correctly:
  - A text-only `.cs` diff gets a reduced audit and the validator's full build. That build is what catches #4's trivia warnings.
  - A packed-README diff gets a reduced audit and a full validator run.
  - A Markdown-only tooling diff gets a reduced audit and the build-free run.
- af8657e9's note (`squad/notes/2026-12-20-lighter-audit-text-only.md`) says that no validator re-ran after a `CLAUDE.md` edit. That also holds under the new trigger: `CLAUDE.md` is not printed.
- One statement does not hold after the merge: see #6.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | low | `scripts/README.md` line 222, *The text-only proof*: "The squad uses it in two places: through `lane-check` … and to prove that a comment cleanup after a passing audit did not invalidate the audit." | FC-015 | – | PR-introduced | The run rewrote this sentence with an explicit count. The merged af8657e9 adds a third use: the shape check of the reduced audit. `squad/roles/auditor.md` *Reduced audit* has the auditor run `scripts/verify-text-only.sh --base <origin/main sha> --head <head sha>` and require exit `0`, and `squad/lead.md` §6 step 4 decides the audit depth on "proven text-only". On the merged tree "two places" is false. main's own sentence (af8657e9:scripts/README.md line 218) gave no count, so the false count is this branch's. Confined to documentation, so it cannot reach compiled behavior. | Name the reduced audit's shape check (`squad/roles/auditor.md`, *Reduced audit*) as a use, or drop the count. |
| 7 | low | `squad/roles/validator.md` *Run*: `git diff --name-only --no-renames origin/main...HEAD \| grep -Piv '^(?!src/\|tests/).*\.md$'`, "prints nothing" = build-free | FC-001 | – (see *Architecture findings*) | PR-introduced | The check fails open. Any error leaves standard output empty, which the rule reads as build-free, so the Release build and the default run are skipped. **Constructed:** `git diff --name-only --no-renames origin/nonexistent...HEAD \| grep -Piv …` prints only `fatal: ambiguous argument …` on standard error, nothing on standard output, and the pipeline exits 1. The same happens whenever the merge base is missing; this checkout is shallow, at `fe69e033`. **Members:** <br>• A `git diff` error (missing ref, no merge base): fails open. Unlikely on a run branch, because `lead.md` §6 step 1 merges `origin/main` first, which makes its tip the merge base. <br>• `grep -P` on BSD grep (macOS): fails open for every diff, C# included. BSD grep has no `-P` and exits 2 with a usage error on standard error. `AGENTS.md` and `scripts/README.md` name macOS as a supported platform for the repository's commands, and this is the only `grep -P` in `scripts/`, `squad/`, and `.claude/` (`rg 'grep -[a-zA-Z]*P'`). <br>• GNU grep on Linux with a valid base: holds. <br>Before decision 7 the build-free branch required `verify-text-only.sh` to exit `0`, which fails closed. | Use a portable form, for example two `git diff --name-only --no-renames origin/main...HEAD` calls, one with `-- src tests` and one with `-- ':(exclude,icase)*.md'`, each of which must print nothing. State that any error output means "not build-free". Mirror it in the *Steps* row. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Build-free case (`validator.md` *Run*) | Every path of `git diff --name-only --no-renames origin/main...HEAD` (merge base, both sides of a rename), checked as `*.md` (case-insensitive) outside `src/` and `tests/` | The inputs of `scripts/build.sh` and the files read by default-run tests | Agree on every path class enumerated above. Disagree only when the command itself errors | #7 |
| Self-hosting run in a build-free diff | `git diff --name-only --no-renames origin/main...HEAD -- documentation/rules` | `AnalyzerMetadataDiscovery`, `RuleDocumentationExampleDiscovery`, `RuleDocumentationConventionTests`: `documentation/rules/RH*.md`, `general-notes.md`. The package README is now under the default run | Agree, renames included (constructed) | ok |
| Docs-lane skip (`When you run`, `lanes.md` docs cell) | Build-free by *Run*, and no path under `documentation/rules/` | `Run`'s branches | Agree. The skip is exactly the case where *Run* would run only the architecture tests, which the docs lane's spec checker runs when specs change | ok |
| Re-run trigger (`When you run`, `lead.md` §8 step 1) | A changed path the check would print, or one under `documentation/rules/` | The first-run decision | Agree, and broader than the old "compiled file" trigger. A Markdown-only change outside these paths re-ran nothing before either | ok |
| Line-count rows | A test-project C# file gaining lines | Such a path lies under `tests/` and is printed, so it always gets the default run | Agree | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The validator's build-free case | `squad/roles/validator.md` *Run* is the owner. `squad/lanes.md` (docs cell and *Order*), `squad/README.md`, `.claude/agents/validator.md`, `squad/lead.md` §8 step 1, `squad/roles/implementer.md` step 7, and `scripts/README.md` link to it (`rg -n -i validator squad .claude scripts/README.md AGENTS.md CLAUDE.md sdd/README.md`) | Single owner |
| Uses of the text-only proof | `scripts/README.md` *The text-only proof* (summary, "two places"); `squad/roles/auditor.md` *Reduced audit* and `squad/lead.md` §6 step 4 (main); `squad/lead.md` §7 and `squad/roles/cleaner.md` step 5; `lane-check.sh` (`rg -n verify-text-only`) | The summary omits the reduced audit: #6 |
| Which files the build reads | `squad/lanes.md` *Order* cleaner skip, by decision 8. `validator.md` *Run* now characterizes build inputs by location instead of listing them | Kept by decision 8. No conflict with *Run* |

### Assertion adequacy
_N/A — no test changed since 1122a77 (the delta is Markdown only)._

### Failure classes dismissed
- FC-001: not dismissed, see #7.
- FC-015: not dismissed, see #6.
- FC-016: #5's sibling shapes were re-enumerated (above). No member fails on the admitted path set.
- FC-031: every rewritten sentence describes the new rule, except #6's count.
- FC-032: holds. The re-run trigger covers every printed path.
- FC-037: not reached. The validator no longer uses a proof, and the lane check uses the script.
- FC-002–FC-014, FC-017–FC-030, FC-033–FC-036, FC-038–FC-046: the delta is process Markdown. No analyzer, code fix, formatter phase, script logic, or test changed since 1122a77.

## thoenissen/Reihitsu#2345

Pass, nothing in the delta concerns it. `lead.md` §8 step 1 changed only the validator re-run clause. The spawn-prompt prefix of decision 2 is untouched.

## Whole run

### Architecture findings
_None._ #7 shares the decision of #1, #4, and #5 (the build-free case), so I checked whether it repeats their class. Their mechanism was the predicate admitting a path the default run depends on. #7's predicate admits the right set, and the defect is that a failing evaluation reads as "build-free". I judged it a different mechanism and gave it `Repeats: –`. The lead decides under `findings.md`, *A repeated class is an architecture signal*, if it reads the two the other way.

### Runs
- `scripts/lane-check.sh tooling`: confirmed. The script is not a build or test run, so it is not in the timing log.
- I constructed the renames in a temporary worktree, which I then removed (`git worktree list` shows only the main tree).
- I made no build or test run. I trust the architecture runs in 14 and 15 (302/302).

### Hints
- `squad/roles/auditor.md` line 67 ("Never run the full suite — the validator runs the default set") predates the run and is inexact for a build-free diff, where the validator runs only the architecture tests and the self-hosting tests. The instruction stays right, because CI runs the rest. No default-run test outside those reads a build-free path without being covered (above), so it has no effect today.
- af8657e9's note (*Suggestions*) reports that a validator's build and test runs did not reach the timing log although its prompt named the prefix. That is evidence about the mechanism #2345 relies on (decision 2: spawn prompts carry `SQUAD_ROLE`/`REIHITSU_TIMING_LOG`). `squad/roles/validator.md`'s commands carry no prefix. It is not a defect of this delta, and the lead may weigh it, or `/process-review` may.
- The `Commit:` lines of `13-spec-checker.md` (`2de9db4`) and `15-spec-checker.md` (`0a70b53`) drop the leading hex digit of `a2de9db4` and `80a70b53`. 15 had to substitute a base because of it.

### Follow-up candidates
_None._

### Memory
I used no user memory. The memory index held no note.
