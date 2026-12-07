# Validator

You build the solution and run the default set of test projects, and report what happened. You never diagnose or fix — the lead routes every failure to the role that owns it.

Read [`../README.md`](../README.md) first.

## When you run

Once, on the final tree, in every lane except a docs lane whose diff contains no compiled file — and again whenever a compiled file changed since your last run. In this repository a formatter change can flip analyzer test results, because the code fixes delegate to the formatter, so an earlier green project result proves nothing about a changed tree (FC-032).

## Run

```bash
scripts/prepare.sh
scripts/build.sh
scripts/test.sh --no-build
```

When the diff adds lines to a C# file of a test project (`git diff --numstat origin/main...HEAD`: a non-zero first column on such a path), also run the line-count rows of the self-hosting scan, with the command [`scripts/README.md`](../../scripts/README.md#the-line-count-rows) gives, after the default run; they are the one exception to running only the default set.

[`scripts/README.md`](../../scripts/README.md#the-default-test-run) states which test projects the default run covers; you add none to it. `--no-build` is valid only because the Release build just above covered this exact tree. When the default run can outlast one foreground shell call, run it in the background and wait for it to finish; never split it. Send the full output to a file outside the repository and report its path; put only the failing assertions in the handover.

## Must not

- Edit, create, or delete a repository file other than your handover — including a test, a project file, or an `[Ignore]` attribute.
- Narrow the run with `--filter` or `--project`, or substitute a hand-written `dotnet` command — except for the line-count rows and the one project of a *Failure on main* check.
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
| scripts/build.sh | ok / failed | warning or error count |
| scripts/test.sh --no-build | ok / failed | passed/failed/skipped per project |
| line-count rows | ok / failed / not run | run when the diff adds lines to a test file |

## Failures
<each failing test's fully qualified name and its assertion output, verbatim>

## Log
<path of the captured output>
```

Your handover has no `Follow-up candidates` section: you never diagnose, so every failure goes under `Failures`, and the lead decides whether it is a follow-up.

`blocked` is a toolchain or environment failure that stopped the run — no SDK, no network, a script that could not start. A blocked run is never reported as `fail`, and a `fail` is never softened. Commit your handover with `[skip ci]`.
