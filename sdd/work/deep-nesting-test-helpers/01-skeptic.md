Role: skeptic
Commit: 6076a274e25c11d6889c12208eba37dc170683de
Verdict: proceed

## Premise

Real. The issue is a cleanup of test code, not a behavior report, so *Supported inputs* has no caller question to answer. Each claim was checked against the tree by hashing the method bodies of the three `*ScriptDeepNestingTests` classes in `tests/Reihitsu.Tooling.Test/Unit/`:

- `CreateNestedSource(int)`: byte-identical in all three.
- `SplitLines(string)` (`List<string>`): byte-identical in all three.
- `RunScriptAsync`: byte-identical in all three once the `$0` label (`apply-fix-stack`, `compile-fixture-stack`, `trace-stack`) is masked. The script name comes from each class's `Script` constant. The label is only the prefix of Bash's own error messages (`lbl: line 1: ulimit: abc: invalid number`); no test reads it.

The issue's severity statement is right: nothing fails today. Baseline: `scripts/test.sh --project tooling --filter "FullyQualifiedName~DeepNesting"` passes 7 of 7 in 4 min 26 s.

The issue misses one copy: `ExtractListing` (`ApplyFixScriptDeepNestingTests`) and `ExtractReport` (`CompileFixtureScriptDeepNestingTests`) have the same one-line body under two names. The trace class has no counterpart; it compares the whole output.

## Mechanism and candidates

_N/A._ No bug. The line splits of captured output in `tests/Reihitsu.Tooling.Test`:

| Place | Form | Same decision? |
|---|---|---|
| the three `*ScriptDeepNestingTests` | `SplitLines` returning `List<string>` | yes |
| `CodeFixRunCommandDiagnosticsOnlyTests`, `CodeFixRunCommandLanguageVersionTests` | `SplitLines` returning `string[]`; the two are identical | yes, only the return type differs |
| `TriviaFreeCommandAcceptedGapTests.GetSection` | the same expression inline, needs an array (`Array.FindIndex`) | yes |
| `CompileFixtureCommandTests` | `Normalize(output).Split('\n')` twice | same result, through its own helper |
| `CodeFixRunCommandSeveralDiagnosticsTests` | `Replace("\r", "")` before the split | no, drops a lone CR |
| `UsageScriptDurationTests`, `Helpers/TimingLogLine` | plain `Split('\n')` | no |

No other test uses `ulimit` or a stack-limited launcher.

## Breaking inputs

No formatter, analyzer, or code-fix matrix applies. The classes that can reach the change:

- **FC-033 / FC-017, the launcher silently stops limiting the stack.** No existing test notices it. Shown in a temporary worktree: with `ulimit -s "$1" &&` removed from all three launchers, all 7 tests still pass (4 min 24 s). A failing `ulimit` is noticed, because `&&` then ends the run with exit code 1. So "the three classes pass" does not show that the shared launcher still limits the stack. Existing test that pins it: none found. The limit is cheap to observe: `bash -c 'ulimit -s "$1" && shift && exec bash "$@"' lbl 1024 -c 'ulimit -s'` prints `1024`.
- **FC-031, stale summaries.** The summaries of the three classes describe `ulimit -s`; they stay true as long as the classes still run through such a launcher.
- **The fixture source** must stay the same text (LF only, `dynamic` local, `(` × n, `a`, ` + 1)(0)` × n). The tests do not pin its depth, so a changed shape could parse shallowly and stay green; comparing the moved body with the old one settles it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `tests/Reihitsu.Tooling.Test/Helpers/` | must change |
| the three `*ScriptDeepNestingTests` | must change; test names, data rows, and assertions must stay |
| `CodeFixRunCommandDiagnosticsOnlyTests`, `CodeFixRunCommandLanguageVersionTests` | change recommended, see Issue goals; assertions must stay |
| `src/Reihitsu.Tooling`, `scripts/` | must stay |
| Analyzer, code fixes, formatter, CLI, Core, specs, rule pages | not involved |

## Refuse option

Making no change breaks nothing today and leaves the three copies. The change adds no production line and removes test code, so it is worth making. No unsupported shape is involved.

An existing helper looks usable and is not equivalent: `FixtureLineEndings.SplitLines` in `src/Reihitsu.Tooling` also splits on a lone CR and drops the last empty line. A test that used it could no longer tell a stray CR or a missing final line break in the output, and the production `UnifiedDiffWriter` uses it too. Not recommended.

## Output questions

_None._

## Internal choices

1. **Return type of the shared `SplitLines`:** `string[]` or `List<string>`. `string[]` needs no change to how any of the five classes uses the result: the three deep-nesting classes compile without a warning and pass with it (the worktree run above also carried this change), and the other two already use it. `List<string>` would leave two redundant `.ToList()` calls in `CodeFixRunCommandDiagnosticsOnlyTests`. Recommended: `string[]`.
2. **A test for the launcher's limit.** After the change, one edit can disable the limit for all three classes unnoticed. Recommended: one small test that runs a probe script through the shared launcher and reads the limit back; it needs a launcher that accepts a script outside `scripts/`. Without it, only reading the diff shows that the limit survived.
3. **The `$0` label:** one fixed label or one per script changes only the prefix of a Bash error message. Recommended: one fixed label, no parameter.
4. **`ExtractListing` / `ExtractReport`:** one shared declaration or left alone. Recommended: share it, since the run edits the `SplitLines` call in both anyway; leaving it is harmless.
5. **The splits in `TriviaFreeCommandAcceptedGapTests` and `CompileFixtureCommandTests`:** recommended to leave both. The first is a single inline expression, the second goes through the class's own helper; the issue names neither.

## Issue goals

- "The fixture builder, the stack-limited launcher, and the line splitting of these three test classes are each declared once": keep.
- "The three classes pass": keep, but it is not sufficient evidence for the launcher (Breaking inputs, first item).
- Open question, whether the shared `SplitLines` should serve `CodeFixRunCommandDiagnosticsOnlyTests` and `CodeFixRunCommandLanguageVersionTests` too: yes. Their expression is the same and only the return type differs; a shared helper beside two private copies would leave the duplication the issue is about.

None of this changes visible output.

## Architecture findings

_None._ The copies are the issue's own subject.

## Follow-up candidates

_None._
