# Batch of 1.9.0 (milestone 17): run graph after the claim PRs

Planned 2026-12-20 against `origin/main` `4826d711`. All 31 open issues of milestone 17 were read with their comments (`gh api` REST). Today's outputs come from the CLI built from `origin/main` in a detached worktree (`Reihitsu.Cli.dll`, run on probe files). Rules: `.claude/commands/coordinator.md` section 6 and `squad/several-issues.md`. `sdd/specs/requirement-ids.txt` is ignored as a shared file. No pull request is open, so no run is in progress. The earlier start-now set (#2300, #2288, #2287) has not started, so it is planned again here.

## Merged since last plan

| PR | Issues | What it changed that matters for the plan |
|---|---|---|
| #2307 | #1440 #2179 #2153 | `horizontal-spacing.md` FMT-SPACE-034 to 041, new spacing rules registered in `SpacingPolicy.cs`; a modifier in front of a tuple type gets one space (`public (int, int) G;`), but a `ref` type's `ref` does not: `ref(int, int) _f;` is still kept (row c of #1550 is open). Follow-ups filed: #2357, #2358, #2359, #2360 |
| #2308 | #2227 | `formatting.maximumLineLength` and `--max-line-length`. R7a's limit exists |
| #2309 | #2177 #2065 | Blank lines between members and groups, plus many spec edits. Every formatter run that waited for it is free |
| #2310 | #2231 | The trivia-free measurement counts kept authored wraps and blank lines as accepted gaps. `scripts/README.md` is free |
| #2364 | — | A typo in an FMT-BLANK-020 example |

Also merged before them, on `origin/main` since `5007f25f`: #2350 (#2341 #2345), #2351 (#2342), #2347–#2349, #2352, #2354 (squad and script tooling).

## Obsolete candidates

- **#2271: done by #2350.** `scripts/test.sh` no longer stops at the first failing project. It runs every selected project, lists the failing ones, and exits non-zero. `scripts/README.md` documents this under *Failing projects*, and the overview row of `test.sh` says "reporting every failing project at the end". That is exactly the issue's *Done when*. Propose closing it as completed (by #2350). T2 then no longer waits for it.
- **#1550: not obsolete.** Its join already works on `main` (`ref⏎(int, int) r2` gives `ref(int, int) r2`), but the space is still missing: `ref(int, int) _f;` and `ref readonly(int, int) M()` are kept, because #2307's modifier rule does not cover a `ref` type. R4 still carries `Closes #1550`.
- **Re-checked and all still reproduce on `main` 4826d711:** #1559 (`case 1:;break;` kept); #2103 (`yield⏎return`); #2104 (`1⏎..⏎2`); #2108 (`M()⏎;`); #2097 (`global⏎using`); #2105 (`orderby y,⏎-y`); #2106 (`int⏎?`); #2098 (`async T RunAsync()⏎=> …`); #2250 (`while (true)x = 1;`); #2232 (`L:if (true)`); #1095 (blank line still put behind `var (b, c) = …;`).
- Unchanged: #1659 stays open until R12 pins its layout. #2176 is closed after #2230.

## Output-decision status

Every runnable run has its outputs decided, except `#2357 #2358`, which goes to round 3.

- **#2360: decided by the spec, so no question.** FMT-BREAK-031 already requires a join to "write exactly one space" wherever the two tokens would not read back as the same two tokens. The join in an index (`a[1 ..⏎..2]`) is already decided, so keeping the line break is not an option. Today `main` writes `a[1....2]` and `a[....]`, which breaks FMT-BREAK-031. That makes it a plain bug fix. Expected output: one space at the join, then FMT-SPACE-040 as #2307 shipped it (the left gap is tightened, the dot-touching gap is kept), so `a[1.. ..2]` and `a[.. ..]`. Reachability: the CLI formats such a file, because it has no syntax error, only a semantic one. The lead checks this at intake.
- Decided: R4 (round 1 Q6 rows c and g), R8 and R9 (Q7 rows a and c–g), R10 (Q7 row b), R13 (round 4, #1001 Q1 B), R15 (round 2, 1A 2A), R7a–R7c (round 1 Q2–Q4).
- No visible output: R11 #950 (dead path), R12 (tests and docs), B1 #2288, D1 #2300 and D2 #2287 (docs), T2, #2355, #2356 (tooling).
- #2357 and #2358: **not decided.** Round 3 below.

## Runs

| Run | Issues | Lane | File set on `origin/main` 4826d711 | Predecessors | Outputs decided |
|---|---|---|---|---|---|
| D1 | #2300 | docs | `sdd/README.md` (Example bullet), `squad/roles/spec-author.md`, `sdd/templates/spec.md` | none | yes (docs) |
| B1 | #2288 | bug-fix | `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` (`ComputeStatementIndentLevel`, line 62, and its crefs), its tests in `tests/Reihitsu.Core.Test/` | none | yes (no output) |
| D2 | #2287 | docs | Rule pages with a withheld-fix sentence: `documentation/rules/RH3005.md`, RH4001–RH4006, RH4010–RH4012, RH4101–RH4115, RH4117, RH4120, RH4121, RH4128, `RH5103.md`, `RH7301.md`, `RH8202.md`. Also their `sdd/specs/analyzer/*.md`, only where the behavior is not yet a requirement. The RH5033–RH5049, RH8203, and RH8501 sentences describe a rule that has no fix at all, not a withheld one | none | yes (docs) |
| T2 | #2293 #2315 | tooling | `src/Reihitsu.Tooling/FixtureRunner.cs` and the runner behind `scripts/apply-fix/apply-fix.cs`, `scripts/apply-fix.sh`, `scripts/README.md` (apply-fix section), `tests/Reihitsu.Tooling.Test/` | none (#2310 merged; #2271 obsolete) | yes (tooling) |
| T3 | #2356 | tooling | `Microsoft.NET.Test.Sdk` 18.12.0 in each `tests/*/*.csproj` (8 projects), `scripts/test.sh` | none | yes (tooling) |
| T4 | #2355 | tooling | `tests/Reihitsu.Analyzer.Test/Verifiers/CSharpCodeFixVerifierTest.cs` | none | yes (tooling) |
| B2 | #2360 | bug-fix | `src/Reihitsu.Core/TokenSeparationUtilities.cs` (`WouldMergeIntoOneToken`), its test in `tests/Reihitsu.Core.Test/`, and a formatter regression test. No spec change, because FMT-BREAK-031 decides it. Callers of the predicate (unchanged): `LineBreakTriviaUtilities.CreateJoinSeparator`, `ExpressionBodyToBlockConverter`, and the RH3002 analyzer. The `RangeOperatorSpacingRule` dot-check cleanup is not part of the bug fix | none | yes (FMT-BREAK-031) |
| R4 | #1559 #1550 | behavior-change | `sdd/specs/formatter/horizontal-spacing.md` (FMT-SPACE-024 non-goal bullet at line 1373 and examples at lines 1473 and 1501; the switch-label colon), `HorizontalSpacing/Utilities/SpacingPolicy.cs`, the rule files (`ModifierTupleTypeSpacingRule.cs` / `PrefixKeywordSpacingRule.cs`, the label-colon rule), `tests/Reihitsu.Formatter.Test` spacing tests, and a change doc under `sdd/changes/` | none (#2307, #2309 merged) | yes |
| R10 | #2098 | behavior-change | `structural-transforms.md` (FMT-STRUCT-025), `line-breaks-attributes-accessors.md` (FMT-BREAK-026), `line-breaks.md` (the FMT-BREAK-031 list, which names every join of the phase), `LineBreaks/Rewriter/PropertyLayoutLineBreakRewriter.cs`, and a change doc | none (#2309 merged) | yes |
| R11 | #950 | bug-fix | `SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs` (`RemoveBraces`, lines 477 and 760), `Indentation/Contributors/SwitchExpressionContributor.cs`, `switch-case-braces.md`, `Unit/SwitchCaseBraces/SwitchCaseBraceRewriterTests.cs`, `Regression/Indentation/IndentationTests.cs` | none (#2309 merged) | yes (no output) |
| R13 | #1095 | behavior-change | The `RH5021` and `RH5029` analyzers (`src/Reihitsu.Analyzer/Rules/Layout/`), `sdd/specs/analyzer/RH5021.md` and `RH5029.md`, `shared/statement-blank-lines.md`, `shared/blank-line-spacing.md`, `blank-lines.md` (FMT-BLANK-002), `BlankLines/BlankLinePhase.cs` and its helpers, their tests, and a change doc | none (#2309 merged) | yes |
| R8 | #2103 #2104 #2108 | behavior-change | `line-breaks-joins.md` (FMT-BREAK-009, FMT-BREAK-051, new IDs), `line-breaks.md` (the FMT-BREAK-031 list), `Core/Enumerations/JoinedGap.cs`, `Core/Utilities/JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, the member and directive `;` join, and a change doc | R10 (`line-breaks.md` FMT-BREAK-031 list) | yes |
| R12 | #1659 #1538 | tests | A new regression test under `Regression/SwitchCaseBraces/`, `structural-transforms.md` (FMT-STRUCT-003 Why) | R10 (`structural-transforms.md`) | yes (pins today's output) |
| R9 | #2097 #2105 #2106 | behavior-change | `line-breaks-joins.md` (FMT-BREAK-041, 048, 052, 054, new IDs), `line-breaks.md` (FMT-BREAK-031 list), the same join code as R8, and `using-directives.md` possibly | R8 (join code, specs) | yes |
| R15 | #2250 #2232 | behavior-change | `line-breaks-statements.md` (non-goal at line 15), `indentation.md` (FMT-INDENT-004), `horizontal-spacing.md` (label colon), `pipeline.md` (FMT-PIPE-036), `shared/statement-braces.md`, `LineBreakBlockRewriter`, `BracePlacer`, RH5204 (analyzer and spec), the RH5403 fix | R4 (`horizontal-spacing.md`, `SpacingPolicy.cs`) | yes (round 2) |
| RS | #2357 #2358 | behavior-change | `horizontal-spacing.md` (FMT-SPACE-024 `stackalloc` boundary, FMT-SPACE-040), `SpacingPolicy.cs`, `RangeOperatorSpacingRule.cs` and new rule files, spacing tests, and a change doc | round 3; R15 (`horizontal-spacing.md`, after R4); B2 (logical: `RangeOperatorSpacingRule`'s own dot check duplicates the predicate B2 fixes, and its cleanup belongs in RS) | **no**: round 3, Q1 and Q2 |
| R7a | #2228 | behavior-change | The wrap engine, `LineBreakListRewriter`, `ChainLineBreakRewriter`, `line-breaks.md` (non-goal at line 19), `line-breaks-lists-expressions.md`, `shared/fluent-chain-layout.md` (SHARED-CHAIN-002), `indentation.md` | R8, R9, R10 (joins before wrapping; `line-breaks.md`), R15 (`indentation.md`) | yes |
| R7b | #2229 | behavior-change | The engine, `BinaryOperatorLineBreakRewriter`, `TernaryLineBreakRewriter`, `PatternLineStartUtilities`, `line-breaks-lists-expressions.md` | R7a | yes |
| R7c | #2230 | behavior-change | The engine, `LineBreakInitializerRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `line-breaks-lists-expressions.md` | R7b; then close #2176 | yes |
| R16 | #2340 | tooling | `Directory.Build.props`, `scripts/lib/dotnet-env.sh`, the `env:` blocks of the `SonarCloud.yml`, `deploy-pages.yml`, and `release.yml` workflows | A stable SDK with Roslyn ≥ 5.13. Checked 2026-12-20: `releases.json` for 11.0 names 11.0.101 (11.0.1, 2026-12-08) as the latest SDK, and it ships `Microsoft.CodeAnalysis` 5.12.0-1.26569.104. Still blocked | yes |

### Why the join runs serialize

FMT-BREAK-031 in `line-breaks.md` lists every join the line-break phase makes. Each new join run adds to that list: R8 adds `yield`, the range operator, and a member's `;`; R9 adds the joins inside a type; R10 adds a kept async arrow. So R10, R8, and R9 cannot be open at the same time. R10 starts first because it is a single issue and frees R12 (`structural-transforms.md`). The chain R10 → R8 → R9 → R7a is as long as the old chain R8 → R9 → R7a with R10 beside it, so the order costs nothing on the critical path.

### Other pairs checked and found disjoint

- B1 and B2: both in Core, different files and tests.
- R4 and R13, R10 and R11, R10 and R13, R11 and R13: no shared file.
- D2 and R13: D2 leaves the RH5021 and RH5029 pages and specs alone.
- T2 and T3: T2 does not edit `Reihitsu.Tooling.Test.csproj`. T3 names `scripts/test.sh`, not `scripts/README.md`. If T3 ends up documenting a variable in `scripts/README.md`, it rebases on T2; both are small.
- T4 and T3: T3 edits only the `.csproj` of the analyzer test project, and T4 only its verifier.
- R15 and R8: R15 adds line breaks, not joins, so it does not edit FMT-BREAK-031. It also shares no spec file with R8.
- No start-now run touches a registry file (`*.resx`, `Resources.Designer.cs`, `.editorconfig`, the spec index, the package `README.MD`).

## Start-now set

These runs are mutually file-disjoint, and none shares a file with a run in progress, because none is in progress:

```text
/squad #2300
/squad #2288
/squad #2287
/squad #2293 #2315
/squad #2356
/squad #2355
/squad #2360
/squad #1559 #1550
/squad #2098
/squad #950
/squad #1095
```

## After-merge list

```text
after #2098:                          /squad #2103 #2104 #2108   # R8 (line-breaks.md FMT-BREAK-031 list)
after #2098:                          /squad #1659 #1538         # R12 (structural-transforms.md)
after R8:                             /squad #2097 #2105 #2106   # R9
after #1559 #1550:                    /squad #2250 #2232         # R15 (horizontal-spacing.md)
after round 3, R15, and #2360:        /squad #2357 #2358         # RS (horizontal-spacing.md; RangeOperatorSpacingRule)
after R8, R9, #2098, and R15:         /squad #2228               # R7a
after R7a:                            /squad #2229               # R7b
after R7b:                            /squad #2230               # R7c, then close #2176
when a stable SDK ships Roslyn 5.13:  /squad #2340               # R16, else move it to 1.10.0 at the finish
```

Close proposal: #2271 (completed by #2350).

## Round 3

Ready to post as one message.

---

Question round 3 of milestone 1.9.0. It covers the two spacing issues triaged today (#2357, #2358), which run together. All other outputs of the milestone are decided. Answer like `1A, 2A`.

One issue needs no answer and is closed unless you object. #2271 (the test run stops at the first failing project) was done by #2350: `scripts/test.sh` now runs every project and reports each failing one at the end.

**1 · Formatter · a space in front of the `(` or `[` of a declaration, a type, or an attribute** (#2357)

Input:
```csharp
using System;

class C
{
    int [] _a = new int [3];

    int this [int i] => i;

    [Obsolete ("x")]
    C (int x) { }

    void N (params int [] xs, (int, int) [] t)
    {
        Span<int> s = stackalloc int [3];
        Action<int> a = delegate (int x) { };
        void L (int y) { }
        int[] [] j = new int [2] [];
        object o = typeof (int []);
        Span<int> u = stackalloc [] { 1, 2 };
    }

    delegate void D (int x);

    public static C operator + (C a, C b) => a;

    public static implicit operator int (C c) => 0;

    ~C () { }
}

static class E
{
    extension (string s) { }
}

record R (int X);
```

Before (`main`): every gap in front of a `(` or `[` above is kept as written, including the spaced ones. Bodies are laid out as usual, and `typeof (` already becomes `typeof(`. The same code written without the spaces stays tight.

After, A (recommended): no space in front of the `(` or `[`, the same output `main` already gives for the code written without the spaces:
```csharp
using System;

class C
{
    int[] _a = new int[3];

    int this[int i] => i;

    [Obsolete("x")]
    C(int x)
    {
    }

    void N(params int[] xs, (int, int)[] t)
    {
        Span<int> s = stackalloc int[3];
        Action<int> a = delegate(int x)
                        {
                        };
        void L(int y)
        {
        }

        int[][] j = new int[2][];
        object o = typeof(int[]);
        Span<int> u = stackalloc [] { 1, 2 };
    }

    delegate void D(int x);

    public static C operator +(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }

    ~C()
    {
    }
}

static class E
{
    extension(string s)
    {
    }
}

record R(int X);
```

After, B: unchanged from today. Each gap keeps what the author wrote.

The list under A is complete:
- an array rank specifier anywhere in a type or an array creation (`int[]`, `int[][]`, `(int, int)[]`, `new int[3]`, `stackalloc int[3]`);
- an indexer declaration's `[`;
- an attribute's argument list;
- the parameter list of a method, constructor, destructor, local function, operator, conversion operator, delegate, record or class primary constructor, and extension block;
- the parameter list of an anonymous method (`delegate(int x)`).

These neighbouring shapes are unchanged under both options:
- `stackalloc [] { 1, 2 }` keeps its space;
- `new (int, int)[2]` keeps the space between `new` and the tuple;
- invocations, `new C(1)`, `new(1)`, `new[] { 1 }`, and `arr[0]` are already tight;
- the space between an operator keyword and its symbol stays (`operator +`).

Why A: the output no longer depends on whether the author typed a space, it matches what the formatter already writes for an invocation and for `typeof(`, and this repository's own code uses the tight form throughout.

**2 · Formatter · the gap behind the `..` of a spread element or a slice pattern** (#2358)

Input:
```csharp
class D
{
    void M(int[] arr, int[] items)
    {
        int[] a = [..items, .. arr];
        var c = arr is [1, ..var rest];
        var e = arr is [1, ..[2, ..]];
        var d = arr is [.., var last];
        var g = arr[..1];
        int[] h = [.. ..5];
    }
}
```

Before (`main`): unchanged. Each gap behind a spread's or a slice pattern's `..` keeps what the author wrote (several spaces become one): `[..items, .. arr]`, `[1, ..var rest]`, `[1, ..[2, ..]]`.

After, A (recommended): one space behind the `..` of a spread element and of a slice pattern that has a pattern behind it:
```csharp
        int[] a = [.. items, .. arr];
        var c = arr is [1, .. var rest];
        var e = arr is [1, .. [2, ..]];
        var d = arr is [.., var last];
        var g = arr[..1];
        int[] h = [.. ..5];
```

After, B: unchanged from today.

The list under A is complete: a spread element in a collection expression, and a slice pattern with a pattern behind its `..`. These neighbouring shapes are unchanged under both options:
- a slice pattern with nothing behind it (`[.., var last]`, the inner `..]`);
- a range operator, which stays tight (`arr[..1]`);
- the spread of a range (`[.. ..5]`), which keeps its space.

Why A: the space you decided for a spread (`[.. items]`) then also comes out of input written without it, and a slice pattern reads the same way.

---

## Notes for the coordinator

- Before outputs in round 3 come from the CLI built from `origin/main` 4826d711. Q1's After A is what `main` writes for the same code without the spaces, checked line by line except `int[][] j = new int[2][];`, `typeof(int[])`, `extension(string s)`, and the conversion operator, each also checked on `main`. The `delegate(int x)` body layout under A is today's layout.
- B2 (#2360) and RS (#2357 #2358) meet in the range spacing rule: the bug fix belongs to B2, and the cleanup of `RangeOperatorSpacingRule`'s own dot check belongs in RS, after B2.
