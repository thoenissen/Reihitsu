Role: auditor
Commit: 1d599ce484aacf163559b6c005e69b1383905662
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Head 1d599ce (checked out, matches the prompt); base `origin/main` a3b5b2559ed525d6fe18617bdc1a9003458cb3c0, an ancestor of head (merged). Full audit of the whole diff against the base. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`; its proof line `TEXT-ONLY PROOF: FAIL — base=a3b5b25 head=1d599ce — 2 of 7 changed file(s) carry compiled behavior`. Changed paths: `.editorconfig` (tooling), `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs` (test), and five handovers under `sdd/work/editorconfig-local-functions/` (text). The diff is what the handovers describe.

Check 1 (thoenissen/Reihitsu#2379, `agent-filed`):
- The contradiction is resolved on the build side. `.editorconfig:88` is now `csharp_style_expression_bodied_local_functions = false:silent`, in `[*.cs]` (line 70). This agrees with RH3208-001, which reports every expression-bodied local function (`dotnet_diagnostic.RH3208.severity = warning`, `.editorconfig:249`), and with FMT-STRUCT-005. At `silent`, EnforceCodeStyleInBuild never reports IDE0061, so neither body form can fail the build through IDE0061. The issue left the choice of value open ("for example `false:silent` (or `never`)"), and `false` is the value Roslyn parses.
- "No other build setting asks for expression-bodied local functions" holds. `rg -i 'expression_bodied_local|IDE0061|when_on_single_line'` outside `sdd/work/` hits only `.editorconfig:87-88`, the test file, and a run note. No nested `.editorconfig` or `*.globalconfig` exists. No `.props`, `.targets`, or `.csproj` file sets an IDE0061 severity, `NoWarn`, or `WarningsAsErrors` for it. `scripts/CodeStyle.props` sets only EnforceCodeStyleInBuild, and the `[scripts/**.cs]` section sets only IDE0005.
- "Done when": the implementer checked it by hand. A probe was formatted to a block body, and the Debug build then reported no IDE0061. The cleaner's Release build of cc137fa, which comes after the `.editorconfig` change at a57fae4, succeeded with 0 warnings. No requirement is out of scope.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs:406-413` and `:419` (new), copying `:358-365` and `:369` | FC-015 (test-side duplication; check 7) | – | PR-introduced | `NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions` copies two things from `NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity`. The first is the whole selection of nested `.editorconfig` files: enumerate, exclude the root, `RepositoryRoot.IsInBuildOutputPath`, and `.git`. The second is the `root = true` cut-off check. The rule for which nested files are checked therefore has two owners in one class. A later change to one exclusion (for example, skipping test-data directories) drifts from the other. The `root = true` check is also asserted twice, so a nested `root = true` fails both tests with near-identical messages. Nothing is wrong today. | Extract one private helper, e.g. `FindNestedEditorConfigs(string repositoryRoot)`, that both tests call. Keep the `root = true` check in one test, or move it into a test of its own that both summaries point to. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Root test: which entries count | every entry of the root `.editorconfig` whose key equals `csharp_style_expression_bodied_local_functions` (case-insensitive), in any section, `[scripts/**.cs]` included | the editorconfig resolution, where the last matching section wins: any second entry in any section, broader or narrower, could override line 88 | agrees. Every section is inspected, and `HasCount(1)` rejects a second entry wherever it stands | ok |
| Root test: section covers every C# file | `MatchesEveryCSharpFile` (shared with the IDE0005 test): no `/`, and `*`, `*.cs`, `**`-prefixed, or `*.{..,cs,..}` | the sections that set the key: `[*.cs]` | agrees | ok |
| Root test: option value | `GetOptionValue`: the text before the first `:`, trimmed, compared case-insensitively with `false` | Roslyn's parse of the expression-body preference: `bool` parse, case-insensitive, then the `:severity` suffix | agrees. The severity is deliberately unchecked, and every severity of `false` agrees with RH3208 | ok |
| Nested test: violation | a nested entry with the key and a value other than `false`, or a top-level `root` key | IDE0005 nested test (same file selection) | spans agree because the code is copied. See finding #1 | ok (duplication, #1) |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Build preference for local function bodies | `.editorconfig:88` only. No nested `.editorconfig`, no `.globalconfig`, no build file with IDE0061 (`rg -i 'IDE0061\|expression_bodied_local'`) | one owner, ok |
| Local functions take block bodies (behavior) | RH3208 (`sdd/specs/analyzer/RH3208.md`, RH3208-001) and FMT-STRUCT-005. The `.editorconfig` value now agrees with both, and the tests pin that agreement | ok. The build setting is a consumer of the policy, not a second statement of it |
| Which nested `.editorconfig` files the build-configuration tests check | `BuildConfigurationTests.NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity` (`:358-365`) and `BuildConfigurationTests.NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions` (`:406-413`) | two owners, finding #1 |
| Parsing `.editorconfig` entries | `ReadEditorConfigEntries` (existing, reused). `GetOptionValue` is new, and `rg "IndexOf\(':'"` in the test project finds no other copy | one owner each, ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RootEditorConfigPrefersBlockBodiedLocalFunctionsInEveryCSharpFile` | the root sets the key exactly once, in a section that matches every C# file, with option value `false` | base value `when_on_single_line` (red, recorded in 01 against 57d4bc2); a second entry in any section; a section limited to a directory | `ReadEditorConfigEntries`, `GetOptionValue`, `MatchesEveryCSharpFile` | adequate. The severity is left unchecked by design, and every severity of `false` agrees. The expected `false` comes from the issue, not from patched code (FC-035) |
| `NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions` | no nested `.editorconfig` sets the key to anything but `false`, or sets `root` | a nested file with `when_on_single_line:silent` (watched red by the test implementer with a temporary `tests/tmpnested/.editorconfig`) | same, plus the copied file selection | adequate (duplication is #1) |

## Failure classes dismissed
- FC-001, FC-002, FC-003: no production guard or predicate changed. The test predicates are traced under *Guard scope*. The boundary of the value check (value with a severity suffix, value without one, mixed case) is handled by `GetOptionValue` plus `ignoreCase`, and the base value exercised the failing side.
- FC-015: the one member that applies is the test-side duplication, finding #1. No production policy has a second owner.
- FC-016: one setting, and the only sibling options are the other `csharp_style_expression_bodied_*` lines (87, and 81-86). Those at `silent` cannot fail a build. Line 87 (lambdas, `when_on_single_line:warning`) is a different construct, which neither RH3208 nor FMT-STRUCT-005 covers. No rule or formatter phase in the issue's premise turns an expression-bodied lambda into a block, so it is not a sibling with the same hazard.
- FC-044, FC-004 through FC-014, FC-018 through FC-030, FC-036, FC-038 through FC-043, FC-045, FC-046: these are classes of analyzers, code fixes, formatter phases, the precheck, or renames. The diff changes no file under `src/` (`git diff --shortstat` against the base, `-- src`, is empty), so no class can reach it.
- FC-017: see *Assertion adequacy*. Neither test asserts a weaker property than its guarantee.
- FC-031: the class summary, both new method summaries, both new constant summaries, and the `GetOptionValue` summary describe the new code. IDE0061 is the local-function code-style ID.
- FC-032: the Release build that proves "Done when" (cleaner, cc137fa) ran after the `.editorconfig` change (a57fae4). No earlier result is reused.
- FC-033, FC-034: not a bug-fix reproduction. The tests read the configuration file directly, with no harness normalization.
- FC-035: expected values come from the issue and the specs.
- FC-037: no text-only claim is made. The proof line above reads FAIL, and a full audit was run.

## Architecture findings
_None._ Finding #1 is a local duplication in one test class with no defect, not a structural cause in production.

## Hints
- The class summary of `BuildConfigurationTests` ends with the limit "these checks read files and build nothing, so they cannot show that a build reports IDE0005". The same limit applies to the new checks, which cannot show that a build does not report IDE0061, but the sentence still names IDE0005 only. It is not wrong, so this is a hint.

## Follow-up candidates
_None._
