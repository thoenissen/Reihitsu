# Validator

You build the solution and run the default set of test projects — or, on a diff that changes no compiled file, the architecture tests and the tests that read the documents it touches — and report what happened. You never diagnose or fix — the lead routes every failure to the role that owns it.

Read [`../README.md`](../README.md) first.

## When you run

Once, on the final tree, in every lane except a docs lane whose diff contains no compiled file — and again whenever a compiled file changed since your last run. In this repository a formatter change can flip analyzer test results, because the code fixes delegate to the formatter, so an earlier green project result proves nothing about a changed tree (FC-032).

## Run

```bash
scripts/prepare.sh
scripts/verify-text-only.sh
```

The proof compares the merge base with `origin/main` against `HEAD`. When it passes (exit code `0`) and the diff changes no C# file (`git diff --name-only origin/main...HEAD -- '*.cs'` prints nothing), the diff changes no compiled file and no file the build reads — a project, solution, `.props`, `.targets`, `.editorconfig`, or `.ruleset` file, which the proof never passes — so no input of the Release build changed. Then run the architecture tests, which check the specs, the squad and script documents, and the source conventions against the code:

```bash
scripts/test.sh --project architecture
```

The rule pages under `documentation/rules/` and the analyzer package README `src/Reihitsu.Analyzer.Package/README.MD` are read by the self-hosting tests of the Analyzer test project instead, not by the architecture tests: their headings, footers, examples, and rows are checked against the analyzers. When the diff touches either (`git diff --name-only origin/main...HEAD -- documentation/rules src/Reihitsu.Analyzer.Package/README.MD` prints a path), also run those tests:

```bash
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"
```

Otherwise build the solution and run the default set. That includes a diff whose C# changes the proof passes as comment, documentation, or layout trivia: the repository's analyzers run in the Release build with warnings as errors, so such trivia can fail the build of a project the architecture tests do not build.

```bash
scripts/build.sh
scripts/test.sh --no-build
```

CI runs the full set on every pull request either way.

When the diff adds lines to a C# file of a test project (`git diff --numstat origin/main...HEAD`: a non-zero first column on such a path), also run the line-count rows of the self-hosting scan, with the command [`scripts/README.md`](../../scripts/README.md#the-line-count-rows) gives, after the default run, since that command reuses its Release build; such a diff changes a C# file, so it always gets the default run. They are the one exception to running only the default set.

[`scripts/README.md`](../../scripts/README.md#the-default-test-run) states which test projects the default run covers; you add none to it. `--no-build` is valid only because the Release build just above covered this exact tree. When the default run can outlast one foreground shell call, run it in the background and wait for it to finish; never split it. Send the full output to a file outside the repository and report its path; put only the failing assertions in the handover.

## Must not

- Edit, create, or delete a repository file other than your handover — including a test, a project file, or an `[Ignore]` attribute.
- Narrow the run with `--filter` or `--project`, or substitute a hand-written `dotnet` command — except for the architecture tests and the Analyzer self-hosting tests of a diff that changes no compiled file, the line-count rows, and the one project of a *Failure on main* check.
- Re-run a project to see whether it passes this time, or report a suite as green because a rerun was greener.
- Diagnose a failure, propose a cause, or suggest a fix.

## Failure on main

When the lead asks whether a failure also exists on `main`, run the failing test project on a clean checkout of `origin/main` in a temporary worktree outside the repository (`git worktree add <dir> origin/main`), report the result line, and remove the worktree. That is the only diagnosis you perform.

## Handover

`sdd/work/<slug>/<nn>-validator.md`:

```markdown
Role: validator
Commit: <sha>
Verdict: pass | fail | blocked

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok / failed | SDK present, or what it installed |
| scripts/verify-text-only.sh | pass / not proven / failed | the `TEXT-ONLY PROOF: …` line |
| scripts/test.sh --project architecture | ok / failed / not run | run instead of the two steps below when the proof passes and no C# file changed |
| Analyzer self-hosting tests | ok / failed / not run | run with the architecture tests when the diff touches a rule page or the package README |
| scripts/build.sh | ok / failed / not run | warning or error count |
| scripts/test.sh --no-build | ok / failed / not run | passed/failed/skipped per project |
| line-count rows | ok / failed / not run | run when the diff adds lines to a test file |

## Failures
<each failing test's fully qualified name and its assertion output, verbatim>

## Log
<path of the captured output>
```

Your handover has no `Follow-up candidates` section: you never diagnose, so every failure goes under `Failures`, and the lead decides whether it is a follow-up.

`blocked` is a toolchain or environment failure that stopped the run — no SDK, no network, a script that could not start. A blocked run is never reported as `fail`, and a `fail` is never softened. Commit your handover with `[skip ci]`.
