Role: auditor
Commit: 1122a771146052f464422d87279e402ae0577370
Verdict: findings (#2341: findings; #2345: pass)

My prompt named the recorded decision (`00-lead.md` row 6) and asked whether it closes finding 4 by its cause. It carried no intended fix, suspected cause, or hoped-for verdict beyond that, so there was nothing to ignore. I derived the answer below from the files.

## Scope

- **State.** Head is 1122a77, and the checkout matches it. `origin/main` was fetched; it and `git ls-remote origin refs/heads/main` both give ec9afaa6d7eb36adbe0a9c77732fbbcd7d202344, the SHA in the prompt. It is an ancestor of the head.
- **What I audited.** The change e7a57e7..HEAD outside `sdd/work/`, which is the architecture-finding change of decision 6 (6df6e9b). It is five Markdown files: `squad/roles/validator.md`, `squad/lanes.md`, `squad/README.md`, `.claude/agents/validator.md`, and `scripts/README.md`. That matches `09-implementer.md`.
- **What I left out.** The merge 1122a77 brings in ec9afaa, which touches `squad/roles/skeptic.md`, `squad/roles/spec-author.md`, and `squad/notes/2026-12-20-cause-first-draft.md` (`git diff --stat 1122a77^1..1122a77`). The prompt excludes these files, and I did not audit them.
- **Kind of audit.** Delta audit of the change against e7a57e7. Evidence for `scripts/test.sh` and the Tooling tests is byte-identical to 05 and 08 and is reused.
- **Checks 9, 10, 11.**
  - Check 9 (scope): every changed path is tooling or text.
  - Check 10 (visible output): N/A, no visible surface.
  - Check 11 (cost of special cases): N/A, no code within *Special cases do not grow the source*.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Unchanged since 08. A rule-page or package-README edit still triggers the Analyzer self-hosting filter. |
| 2 | closed | Untouched by this change. |
| 3 | closed | Untouched by this change. |
| 4 | closed | Every member it listed now holds. A text-only `.cs` edit under `src/Reihitsu.Playground/`, `tests/Reihitsu.Playground.Test/`, or `tests/Reihitsu.SelfHosting.Test/` gets `scripts/build.sh` and the default run, because the build-free branch now requires `git diff --name-only origin/main...HEAD -- '*.cs'` to print nothing. The line-count paragraph no longer has a build-free path. 08's hint about `LayoutContributorOwnershipTests` and proof-passing layout edits is moot for the same reason. However, the class #1/#4 share (the shortcut's predicate against what the default run checks) is not closed: see #5. |

## thoenissen/Reihitsu#2341

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `squad/roles/validator.md` *Run*, first paragraph after the code block: "the diff changes no compiled file and no file the build reads … which the proof never passes — so no input of the Release build changed". The same claim is in `squad/lanes.md` *Order*: "no C# file changed, so no file the build reads changed either". | FC-001 | #4 (and #1) | PR-introduced | Decision 6 limits the build-free branch to a diff that changes "no C# file and no file the build reads". The check the rule implements (proof passes, no `*.cs` changed) does not match that cause. The Release build also reads the two Markdown files in project directories: both `src/Reihitsu.Cli/Reihitsu.Cli.csproj` and `src/Reihitsu.Analyzer.Package/Reihitsu.Analyzer.Package.csproj` set `GeneratePackageOnBuild=true` and pack `README.MD` (`PackageReadmeFile`, `None Include="README.MD" Pack="true"`). The proof passes every `.md` file, deletions included (`IsNonCompiledPath`). Only renames are behavioral. **Counterexample (constructed and run):** in a worktree of 1122a77, commit `git rm src/Reihitsu.Cli/README.MD`. `scripts/verify-text-only.sh --base HEAD~1 --head HEAD` prints `TEXT-ONLY PROOF: PASS … 1 changed file(s) (1 non-compiled, 0 C# comment/layout-only)` (exit 0), and no `*.cs` changed. So the validator takes the build-free branch, and only `--project architecture` runs. The default run's `scripts/build.sh` on the same tree fails: `NuGet.Build.Tasks.Pack.targets(232,5): error NU5019: File not found: '…/src/Reihitsu.Cli/README.MD'`. The failure would first show in CI. Before this run, the validator always built in the tooling, bug-fix, and behavior lanes. **Members:** <br>• Deleting `src/Reihitsu.Cli/README.MD` **fails**: build error, and no test reads the file. <br>• Deleting `src/Reihitsu.Analyzer.Package/README.MD` **holds**: the same pack error is skipped, but the self-hosting filter fires and `AnalyzerMetadataDiscovery.ParsePackageReadmeRules` throws on the missing file, so the run fails locally. <br>• Renaming either README **holds**: the proof reports `BEHAVIORAL … renamed from`, which leads to the default run (constructed). <br>• Deleting Markdown that is a solution item (`documentation/cognitive-complexity.md`, listed in `Reihitsu.sln`) **holds**: `scripts/build.sh` exits 0 with 0 errors (constructed). <br>• A content edit of either README holds as far as traced: pack copies the file and does not validate its content. I traced this and did not construct it. <br>• No other `.md` file is tracked under `src/` or `tests/` (`git ls-files`), and no project, `.props`, or `.targets` file references Markdown outside them. <br>• Non-Markdown files the proof passes (under `.claude/`, `.github/ISSUE_TEMPLATE/`, `documentation/`, `plans/`) are referenced by no project. <br>Plausibility: a run that deletes the CLI package README without changing its project file is a mistake. Catching such mistakes before publishing is the reason the validator runs at all, and its own rule claims this case is covered. | Refuse by the cause the decision names: "no file the build reads". The check should be on location, not on a list of extensions. The build-free branch applies only when the diff changes no path under `src/` or `tests/` and no `*.cs` file (`git diff --name-only origin/main...HEAD -- src tests '*.cs'` prints nothing). Project directories hold every file a project build reads: sources, resources, and packed READMEs. Every other file the build reads (`Directory.Build.props`, `.editorconfig`, `reihitsu.json`, `binaries/`) fails the proof. A package-README edit then gets the default run, which includes the Analyzer self-hosting tests, so the self-hosting branch narrows to `documentation/rules`. Drop or correct the parenthetical "which the proof never passes" claim, and align the `lanes.md` *Order* summary. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Validator takes the build-free branch | Proof passes, and `git diff --name-only origin/main...HEAD -- '*.cs'` is empty (merge base, the same base as the proof). | What the default run's Release build reads: every `.cs` file of the 16 projects, the project, `.props`, and `.targets` files, `.editorconfig`, `reihitsu.json`, `binaries/`, and the two packed `README.MD` files (`GeneratePackageOnBuild`). | Agree for C# and for every non-Markdown build input, all of which fail the proof. Disagree for the packed READMEs, which the proof passes as Markdown. | finding #5 |
| Also run the Analyzer self-hosting tests | `git diff --name-only origin/main...HEAD -- documentation/rules src/Reihitsu.Analyzer.Package/README.MD` | Files those tests read (08: `documentation/rules/RH*.md`, `general-notes.md`, the package README) | Agree (unchanged since 08) | ok |
| Line-count rows | Lines added to a C# file of a test project | Such a diff changes a `.cs` file, so it always gets the default run and its Release build | Agree | ok |
| Docs-lane validator trigger (`lanes.md` row: "only if a compiled file changed") | A compiled file in the diff | `validator.md` *When you run* | Agree. A text-only `.cs` edit in the docs lane now gets the default run, which is what closes #4. | ok |

Tests in the default run that read text the proof passes were re-checked for this tree (the class of #1). `rg` over `tests/` outside `Reihitsu.ArchitectureTests` and `Reihitsu.Analyzer.Test/SelfHosting` for repository reads finds:
- Formatter `LayoutContributorOwnershipTests` reads `src/**/*.cs`, which now always leads to the default run.
- Tooling tests read scripts and root Markdown. 08 checked the root Markdown reads, and they hold.
- `Reihitsu.Playground.Test` `PlaygroundStyles` reads files under `src/`, which the proof does not pass.
- `Reihitsu.SelfHosting.Test` is not in the default run.

No new member.

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| When the validator skips the build | `squad/roles/validator.md` *Run* is the owner. Summaries are in `squad/lanes.md` *Order*, `squad/README.md` role table, and `.claude/agents/validator.md`. `scripts/README.md` *The text-only proof* and `squad/roles/implementer.md` step 7 link to it (`rg -n -i "text-only\|no compiled file" squad .claude AGENTS.md CLAUDE.md scripts/README.md sdd/README.md`). No "or every changed C# file is proven text-only" wording is left. | Single owner, and the summaries agree with it. They share #5's wrong claim. |
| Which files the build reads | `squad/lanes.md` *Order*, cleaner skip (pre-existing): "a project, solution, `.props`, `.targets`, or `.editorconfig` file". `squad/roles/validator.md` *Run* (added by this change): the same list plus `.ruleset`. | Two statements of one fact, which already differ (`.ruleset`). Neither names the packed READMEs. The repository tracks no `.ruleset`, so the difference causes no defect of its own, and I report it as part of #5's structure (below), not as a separate finding. |

### Assertion adequacy
_N/A — the change adds or changes no test (Markdown only)._

### Failure classes dismissed
- FC-001: not dismissed, see #5.
- FC-015: a second statement of "files the build reads". No defect beyond #5 (see *Policy ownership*).
- FC-016: the sibling shapes of #4 were enumerated in #5.
- FC-031: every sentence the change rewrote describes the new rule. The only wrong sentence is #5's.
- FC-032: holds. Any `.cs` change now gets the default run on the final tree.
- FC-037: not reached. The proof is used, not a `grep`.
- FC-002, FC-003, FC-017, FC-033–FC-036, FC-044, and every formatter, analyzer, code-fix, trivia, and semantics class (FC-004–FC-014, FC-018–FC-030, FC-038–FC-043, FC-045, FC-046): the change is process Markdown only, and no script, compiled file, or test reaches them.

## thoenissen/Reihitsu#2345

Nothing to audit. Decision 6 concerns #2341 only, and this change touches nothing of #2345 (`squad/lead.md` is unchanged since 08, where #3 closed). Verdict: pass.

## Whole run

### Architecture findings
#5 repeats the class of #1 and #4. The validator's build-free branch (`squad/roles/validator.md` *Run*) stands in for "no local check of the default run can fail", and the predicate it uses disagrees with what the default run checks.
- #1: tests reading Markdown.
- #4: the Release build of trivia-only C# outside the architecture closure.
- #5: the Release build's pack step reading Markdown inside a project directory.

Decision 6 named the right cause ("no file the build reads"), but the rule implements it as "proof passes and no `*.cs`" and asserts that the proof never passes a build input. That assertion is false for `src/Reihitsu.Cli/README.MD` and `src/Reihitsu.Analyzer.Package/README.MD`.

The fact "which files the build reads" is also stated twice: in the `lanes.md` cleaner skip and in the `validator.md` build-free branch, with lists that already differ. A location check (no change under `src/` or `tests/`) states the cause once and needs no list of extensions.

The lead decides this under `squad/findings.md`, *Architecture findings*.

### Runs
- `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/build.sh` in a temporary worktree of 1122a77 with `src/Reihitsu.Cli/README.MD` deleted: failed with `error NU5019`, 1 error, 0 warnings (timing log: 57 s, failure).
- The same build with `documentation/cognitive-complexity.md` deleted instead: succeeded, 0 errors, 0 warnings.
- `scripts/verify-text-only.sh --base HEAD~1 --head HEAD` in the same worktree:
  - README deletion: PASS, exit 0.
  - README rename: FAIL, `BEHAVIORAL … renamed from`.

  The proof is not a build or test, so it is not in the timing log.
- Both worktrees were removed. No test was run. I trust the implementer's architecture run (302/302) and the spec checker's verdict.

### Hints
_None._

### Follow-up candidates
_None new._ The docs-lane gap already recorded in `00-lead.md` (a Markdown-only docs-lane diff gets no validator) also covers a deletion of a packed README there. That is pre-existing behavior this run did not change. The lead may add it to the existing candidate's facts: `NU5019` in the Release build, CI only.

### Memory
I used no user memory. The memory index held no note.
