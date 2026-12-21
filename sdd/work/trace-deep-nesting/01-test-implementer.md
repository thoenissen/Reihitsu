Role: test implementer
Commit: 7f4a5cc
Verdict: reproduced

Tooling lane: no spec author or skeptic handover exists; the test is derived from the issue's "Done when" (thoenissen/Reihitsu#2389, `agent-filed`, so it is a proposal) and the sibling tests `ApplyFixScriptDeepNestingTests` and `CompileFixtureScriptDeepNestingTests`. The issue's prescribed fix is not used as input.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Tooling.Test.Unit.TraceScriptDeepNestingTests.TraceReportsADeeplyNestedFileTheSameWayUnderEveryStackSize(6400)` | none (tool); FC-033 / FC-034 (the issue's own fixture shape) | `RepositoryScriptRunner.RunProcessAsync` under `ulimit -s` 1024, 2048, 8192 | fails: under 1024 KB `Stack overflow.` in `SyntaxParser.FetchCurrentToken`, exit code 2 |
| `...TraceReportsADeeplyNestedFileTheSameWayUnderEveryStackSize(1600)` | none (tool) | same | fails: under 1024 KB `Skipped (syntax errors): .../Deep.cs`, exit code 0, no `Pass 1` |

What each run asserts, per stack size: standard error holds neither `Stack overflow` nor `Insufficient stack`; standard output holds a `Pass 1` line; its last non-empty line is a closing line (`Stable after pass ...` or `Not stable after 1 pass(es).`); the exit code is 0 for the stable closing line and 1 otherwise. Across the three stack sizes: identical exit code and byte-identical standard output (the fixture path is the same in all three). The file is valid C#, so a `Skipped (syntax errors)` answer or a phase failure is a stack artefact, not a result.

## Scenarios (bug fix)
Observed on `main`-equivalent tree (484d6aa) with `scripts/trace.sh <file> --passes 1 --no-install`:

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| 6400 levels, `ulimit -s 1024` | LF | trace.sh | reproduced | `Stack overflow.`, exit 2, no pass report vs a pass report and closing line |
| 6400 levels, `ulimit -s 2048` | LF | trace.sh | reproduced | `Skipped (syntax errors)`, exit 0 vs a pass report |
| 6400 levels, `ulimit -s 8192` | LF | trace.sh | reproduced | `trace: pass 1: Formatting phase 'StructuralTransformPhase' failed. Insufficient stack ...`, exit 2 |
| 6400 levels, `ulimit -s 65536` (observation only, not asserted) | LF | trace.sh | full report | `Pass 1`, CleanupPhase diff, exit 1 (not stable after 1 pass) |
| 1600 levels, `ulimit -s 1024` | LF | trace.sh | reproduced | `Skipped (syntax errors)`, exit 0 |
| 1600 levels, `ulimit -s 2048` | LF | trace.sh | reproduced | `StructuralTransformPhase failed. Insufficient stack`, exit 2 |
| 1600 levels, `ulimit -s 8192` | LF | trace.sh | full report | `Pass 1`, `Pass 1 changed source in 1 phase(s).`, `Not stable after 1 pass(es).`, exit 1 |

So the answer differs per stack size in three ways — crash, a false syntax-error skip, and a phase failure — not only the crash the issue names; the test catches all three.

## Not covered, and why
- CRLF: the change under test sets where the work runs and with which stack; no line-ending condition is added, removed, or moved, and the trace preserves the input's line ending only after parsing. The sibling stack tests also pin LF only for `compile-fixture.sh`.
- More than one pass: the stack fix applies to the process as a whole; `--passes 1` keeps each run's output (one multi-kilobyte line per diff) and runtime small. Each test case takes about 1-2 s per stack size.
- No exact report text is pinned (only header, closing line, exit-code consistency, and equality across stacks): the formatter's output on this shape is not what the issue is about, and pinning it would tie a tooling test to formatter layout.
- `scripts/trivia-free`: out of the issue's scope (named "not checked" in the issue).
- Failure classes: the catalog's formatter, code-fix, trivia, and unsupported-shape classes cannot reach a change to a script's thread and stack setup; FC-046 (recursion per nesting level) is the underlying cause in Roslyn/formatter, not changed here.

## Commands
```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/trace-deep-nesting/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TraceScriptDeepNestingTests" --no-install
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/trace-deep-nesting/timing.log scripts/test.sh --project architecture --no-install
```
Architecture tests: 331 passed on 7f4a5cc.

## Follow-up candidates
_None._
