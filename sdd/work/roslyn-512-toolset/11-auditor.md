Role: auditor
Commit: 40940a49fee6c493aae8227f6236b8d145142be8
Verdict: pass

## Scope

Repair delta of round 1. Head `40940a49fee6c493aae8227f6236b8d145142be8`, previously audited `5fd79bbd6f0977fd3a3bd76cf0b95c5f2016ce8f`. `git ls-remote origin refs/heads/main` gives `bbc7731bd7876b3b1576a17854f0cdbb229ba3f2`, which is the merge base and so is merged; the merge commit ec7d4b55 holds no conflict resolution.

The repair is three specs (`cleanup.md`, `pipeline.md`, `tab-replacement.md`) and seven test files, as the handovers describe. `git diff 5fd79bbd HEAD` over `Directory.Build.props`, `scripts/`, `.github/`, and `binaries/` is empty, so the first audit's evidence for them stands. The scope did not grow: no production path changed, and `scripts/lane-check.sh tooling` confirms the lane.

Previous findings: none (04-auditor.md passed), so nothing is open and nothing repeats.

### What I checked

- **The spec statement holds.** FMT-PIPE-005 says 5.12 reports an error for *every* `#!` line in a branch the build does not compile. `scripts/format.sh` skipped all seven forms I built: the spec example, an indented `#!`, a bare `#!` in a nested `#if`, one in an `#else`, one in a branch at the start of the file, one on a string line of disabled text, and the example under CRLF. Without the line, the example is formatted.
- **One verdict.** The formatter and the code fixes ask `ReihitsuFormatterHelpers.HasSyntaxErrors`; the silent rules ask `SyntaxTreeErrorVerdictCache`, which reads the same error-level diagnostics of the tree. Neither changed, and no special case was built, as answer 1 wants.
- **The other specs still hold.** The RH5601 examples with an inactive `#!` stay true, because the rule and its fix work in a file with a syntax error. RH8402 speaks only of a `#!` line that starts the file.
- **The withheld RH5404 fix is caused by the `#!` line alone.** `scripts/apply-fix.sh RH5404` fixes the new test's input without that line, under LF and CRLF.
- **The merge brought no new case.** No test of RH5126 or RH5127 holds `#!`.

Roslyn 5.13 was not run; that it reports no error there is the measurement in 06-test-implementer.md. The default test run on this head is the validator's.

## Findings

_N/A — no confirmed finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Test helper `VerifyEachCodeFixWithEndOfLine`: which marked diagnostics need a fix | every markup key that does not start with `CS` | `RemoveMarkup` on the fixed source, which strips markup of every key | agree: compiler errors stay marked in both texts, and RH keys are still counted | ok |

No production predicate changed.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A file with an inactive `#!` line is skipped under Roslyn 5.12 | FMT-PIPE-005; the examples of FMT-CLEAN-011 and FMT-TAB-002 state the condition and point to it | ok |
| Removing markup from a fixture | `RemoveMarkup` in `AnalyzerTestsBase<TAnalyzer, TCodeFix>`; `StripMarkup` in `FormatterTestsBase<TAnalyzer>` | pre-existing; the repair only makes the second `protected`, and its class does not derive from the first. See *Follow-up candidates* |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FormatSyntaxTreeReturnsTreeWithShebangInInactiveBranchUnchanged` | the file is left untouched | another tree instance; `int   _a;` would be rewritten | `AreSame` | ok |
| `FormatSyntaxTreeFormatsTreeWithInactiveBranchWithoutShebang` | the `#!` line is the reason | `int   _a;` kept | exact text | ok |
| `NoFixIsOfferedInAFileWithAShebangInABranchTheBuildDoesNotCompile` | diagnostic reported, fix withheld | an action is registered, or RH5404 is missing | `VerifyNoCodeFixIsOffered` | ok |
| `FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembers...` | unchanged, without its `#!y` line | any other text | `VerifyCodeFixWithEndOfLine`, exact | ok: `#:x` and `#pragma foo "a` still cover whitespace in a token's own text, and the phase tests cover `#!` |
| RH5103, shebang row without a fix | the tab withholds the fix | an action is registered | `VerifyNoCodeFixIsOffered` | ok: the syntax error does not hide the reason, because the RH5103 fix does not format through the formatter, and the shebang row in `FixIsOfferedForATabInTheTextOfADirective` is offered with the same errors |
| RH5103 and RH5601, other repaired rows | unchanged RH diagnostics and texts | any other diagnostic, position, or text | exact; both errors are expected at their positions and no check is turned off | ok |
| `RH5601UseTabsCorrectlyFormatterTests`, two repaired tests | the phase replaces exactly the reported tabs | any other text | `FormatterPass`, `ObservedPipeline` | ok: they run the pipeline without the syntax-error check, so they pin the phase; the specs now say so, and decision 7 keeps phase tests. `FormatterPass` skips its round-trip check in a file with errors |

Visible output is decided (check 10): the skipped file and the withheld fix follow maintainer answer 1 together with the unchanged FMT-PIPE-005 and SHARED-FIX-011. No other expected output changed.

## Failure classes dismissed

- FC-017, FC-033, FC-034 — checked; see *Assertion adequacy*.
- FC-031 — checked: the changed summaries and comments describe the new tests and helpers, and none holds a tracker number.
- FC-015, FC-016 — checked; see *Policy ownership* and the forms above.
- FC-035 — the expected errors come from the compiler, not from a patched copy of the code.
- FC-032 — the cleaner's focused runs are on the merged tree; the validator's full run follows.
- FC-037 — no comment-only claim is made.
- FC-001 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046 — no production code changes, and the repair adds no guard to any. The class matrices do not apply for the same reason.

## Architecture findings

_None._

## Hints

- The repaired expectations depend on the compiler. The next Roslyn update that drops the errors has to remove the `CS9378` and `CS9314` markup, the two tests that pin the skipped file and the withheld fix, and the version clauses in FMT-PIPE-005, FMT-CLEAN-011, and FMT-TAB-002. The tests fail by themselves then; the spec text does not, so the PR should name the three requirements.

## Follow-up candidates

- Cleanup, no defect: `StripMarkup` (a regex) and `RemoveMarkup` (`TestFileMarkupParser`) in `tests/Reihitsu.Analyzer.Test/Base/` do the same job. Pre-existing.
