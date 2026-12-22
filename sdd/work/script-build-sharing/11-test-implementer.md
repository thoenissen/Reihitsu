Role: test implementer
Commit: 247a439 (tests)
Verdict: tests written

Repair round 2, finding 5 of `10-auditor.md`. A refactoring of test helpers; no test was added, no assertion, script, or production code changed. No test carries a requirement tag: no spec covers the repository tooling.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptConcurrentBuildTests`, every existing test (file unchanged) | FC-015, finding 5 | `ScriptCheckoutFixture` on the new `GitRepositoryFixture` | pass |
| `TextOnlyProofPathClassTests`, every existing test (only the private `RunProofAsync` changed) | FC-015, finding 5 | `TextOnlyProofFixture` on the new `GitRepositoryFixture` | pass |

**Repair.** `GitRepositoryFixture` now owns the temporary repository directory, the environment that keeps the machine's git configuration away, the git call that asserts exit code 0, the inconclusive result where git is missing, and the cleanup of git's read-only files. Both fixtures hold one and keep only their own work.

**Differences in behavior of the helpers:**

- `ScriptCheckoutFixture` uses the empty configuration file instead of `/dev/null`. Its checkout is the `repository` directory below the temporary root, so that file stays outside the checkout.
- `TextOnlyProofFixture.RequireGit` is gone. A missing git ends the test as inconclusive at the first git call instead of before the fixture is created.

## Check that the isolation holds

With `GIT_CONFIG_GLOBAL` naming a configuration that signs commits with `/bin/false`, a plain `git commit` fails with exit code 128, and all 48 tests of the two classes pass.

## Not covered, and why

- **The inconclusive result without git.** It moved unchanged; no run without git was made.
- **`TriviaFreeCommandArgumentTests`**, which also runs git: it passes `-c` options for another need, as the auditor states, and is not a copy.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptConcurrentBuildTests|FullyQualifiedName~TextOnlyProofPathClassTests"
scripts/test.sh --project architecture
```

48 passed and 331 passed, on the content of the test commit.

## Follow-up candidates

_None._
