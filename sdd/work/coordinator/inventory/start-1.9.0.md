# Start of 1.9.0 (milestone 17): decision status, round 2, run graph

Planned 2026-12-20 against `origin/main` `5007f25f` (v1.8.0 bump merged). Issues read with their comments (`gh api` REST). Today's outputs come from the CLI built from `origin/main` (`scripts/format.sh`, then the built `Reihitsu.Cli.dll`) in a detached worktree. Claim PRs read by their changed files: #2307 (`#1440 #2179 #2153`), #2308 (#2227), #2309 (`#2177 #2065`), #2310 (#2231). Rules: at most three issues per run, one lane, one mechanism (`squad/several-issues.md`). A run that shares a file with a claim PR waits for that PR to merge. `sdd/specs/requirement-ids.txt` is ignored as a shared file.

## Findings that change the plan

- **#2172 is done on `main`.** FMT-BREAK-068 (1.8.0) joins the line break in front of `]`. Checked on `main` for every case the decision names: `[B⏎]` on a member, `[A⏎]` on an accessor, the split `[A, B⏎]`, and `[return: A⏎]`. Each gives `[B]`, `[A]`, `[A]`⏎`[B]`, and `[return: A]`. This is a close candidate. Run R10 shrinks to #2098.
- **The join part of #1550 is done on `main`.** The declaration-head join of #2117 and #2118 already turns `ref⏎(int, int) r2 = ref t;` into `ref(int, int) r2 = ref t;`, and the issue's own update says the join needs no further change. Only the spacing is left (row c). So R4 carries `Closes #1550`.
- **#2236 no longer reproduces without a comment.** Since #2237 and #2234 (1.8.0), a lambda's attribute list stays on the lambda's line (FMT-BREAK-027): `_ = m[c ? [A] (int y) => N(y) : null,⏎ 1];` formats to `_ = m[c ? [A] (int y) => N(y) : null, 1];`. The block-bodied lambda and the authored wrap of the conditional also keep `[A] (int y) =>` on one line. The odd column remains only when a comment stands behind the list (`[A] // k⏎(int y) => N(y)` puts `(int y)` at the element's column). That is trivia in an unusual gap, so it is a rare case under *Formatter completeness*. Close candidate, or move it to the deferred register. No round-2 question.
- **#1659 is done by decision.** Round 1 Q8 B: today's output stays, and `main` already indents the braces under the label. Nothing changes. All that is left is the regression test the decision comment names, which goes in run R12 together with #1538. The issue could be closed only if the maintainer drops that test. It should not be closed before R12.
- **#2340 cannot start.** The release metadata (`dotnetcli.blob.core.windows.net/.../11.0/releases.json`, read 2026-12-20) names 11.0.101 (2026-12-08) as the latest stable SDK. The SDK in this sandbox, 11.0.101, ships `Microsoft.CodeAnalysis` 5.12.0 (`5.12.0-1.26569.104`), while `Directory.Build.props` pins `RoslynVersion` 5.13.0. No stable SDK with Roslyn 5.13 exists yet. Check again at each batch, and move the issue to 1.10.0 at the finish if none has shipped.
- **#2309 touches many specs.** Besides `blank-lines.md`, it edits these spec files: `line-breaks-declarations.md`, `line-breaks-joins.md`, `line-breaks-lists-expressions.md`, `line-breaks-statements.md`, `horizontal-spacing.md`, `pipeline.md`, `structural-transforms.md`, `switch-case-braces.md`, `using-directives.md`, and `RH5110.md`. The edits are example blank lines and `Uses` rows. It also edits `sdd/formatter-architecture.md`, and its implementation will change the expected output of many formatter tests. As a result, every formatter run waits for #2309. Nothing user-visible can start now.
- **A new spacing gap.** On `main`, trivia-free `L:if(a)…` gives `L:if (a)`, with no space behind a statement label's colon. No rule covers it, and question 2 below decides it.

## Decision status

| Issue | Decided? | Where |
|---|---|---|
| #2340 | yes (no visible output) | build only; blocked on the SDK |
| #2315 | yes (tooling) | triage 2026-12-13 |
| #2300 | yes (docs) | issue text, `sdd/asking-the-maintainer.md` *Surfaces that are not code* |
| #2293 | yes (tooling) | triage 2026-12-13 |
| #2288 | yes (no visible output) | dead-code deletion |
| #2287 | yes (docs) | `create-rule-doc` rule (no withheld fixes on rule pages) |
| #2271 | yes (tooling; the lead decides stop-or-continue internally) | triage + maintainer move 2026-12-13 |
| #2250 | **no**: (a) embedded statement on its own line, (b) stacked `using`/`lock`/`fixed`, (c) space behind `)` | round 2, Q1 |
| #2236 | moot | premise gone on `main` (see above); close candidate |
| #2232 | **partly**: the embedded `if` of a `while` is the maintainer's layout as #2233 records it, which is agent text. The braces of `L: if` and RH5204's result are not decided | round 2, Q1 (the `while` shape) and Q2 (label) |
| #2231 | yes | Q4 A; claim PR #2310 |
| #2230 | yes | Q3/Q4 A, decision comment on #2176 and issue body |
| #2229 | yes | Q3/Q4 A |
| #2228 | yes | Q3/Q4 A |
| #2227 | yes | Q2 A; claim PR #2308 (the run asks only where the CLI spec does not decide an invalid `reihitsu.json`) |
| #2179 | yes | Q6 A, rows a, b, d, f; claim PR #2307 |
| #2177 | yes | Q1 A with the field exception; claim PR #2309 |
| #2176 | yes (umbrella) | Q2–Q4 A; close after #2230 |
| #2172 | yes, **and already done on `main`** | Q7 row h; close candidate |
| #2153 | yes | Q6 row e; claim PR #2307 |
| #2108 | yes | Q7 row g |
| #2106 | yes | Q7 row f |
| #2105 | yes | Q7 row e |
| #2104 | yes | Q7 row d (`1..2`, tight per Q6 row f) |
| #2103 | yes | Q7 row c |
| #2098 | yes | Q7 row b |
| #2097 | yes | Q7 row a |
| #2065 | yes | Q1 A; claim PR #2309 |
| #1659 | yes, done by decision | Q8 B; only the pinning test is left (R12) |
| #1559 | yes | Q6 row g |
| #1550 | yes (join already on `main`) | Q6 row c, Q7 row i |
| #1538 | yes (docs, no output) | issue text |
| #1440 | yes | Q6 A plus the earlier decided rows; claim PR #2307 |
| #1095 | yes | question round 4 (2026-10-18), #1001 Q1 reading B |
| #950 | yes (no output change) | decisions on #919 Q2 and #921 Q4 |

## Round 2

Ready to post as one message.

---

Question round 2 of milestone 1.9.0. Round 1 decided everything except the layout of a statement that shares its line with the statement that owns it (#2250, #2232). These two questions are the last open output decisions of the milestone. Answer like `1A, 2A`.

Two issues need no answer and are closed unless you object. #2172 (`[B⏎]` becomes `[B]`) already ships in 1.8.0. #2236 no longer occurs since 1.8.0, because a lambda's attribute list now stays on the lambda's line. Only a comment behind that list still gives the odd column, and that shape is rare.

**1 · Formatter · an unbraced embedded statement on the line of its loop, `using`, `lock`, or `fixed`** (#2250, #2232)

Input (no line breaks, as generated code writes it):
```csharp
class C{void M(bool x,bool b,object o,int[] a){while(x)x=false;foreach(var i in a)x=true;lock(o)x=true;do x=false;while(x);while(b)if(x){}else if(b){M(x,b,o,a);}using(var s=new MemoryStream())using(var t=new MemoryStream()){}}}
```

Before (`main`):
```csharp
class C
{
    void M(bool x, bool b, object o, int[] a)
    {
        while (x)x = false;

        foreach (var i in a)x = true;

        lock (o)x = true;

        do x = false;while (x);

        while (b)if (x)
            {
            }
            else if (b)
            {
                M(x, b, o, a);
            }

        using (var s = new MemoryStream())using (var t = new MemoryStream())
            {
            }
    }
}
```

After, A (recommended): the embedded statement starts its own line, one level deeper than its owner. A nested `using` is indented like every other embedded statement, which is what `main` already writes when the author broke the line:
```csharp
class C
{
    void M(bool x, bool b, object o, int[] a)
    {
        while (x)
            x = false;

        foreach (var i in a)
            x = true;

        lock (o)
            x = true;

        do
            x = false;
        while (x);

        while (b)
            if (x)
            {
            }
            else if (b)
            {
                M(x, b, o, a);
            }

        using (var s = new MemoryStream())
            using (var t = new MemoryStream())
            {
            }
    }
}
```

After, B: as A, but a `using` whose embedded statement is another `using` stacks the inner one at the outer one's column, and the same holds for `lock` in `lock` and `fixed` in `fixed`. This also changes today's output for code an author has already written on separate lines:
```csharp
        using (var s = new MemoryStream())
        using (var t = new MemoryStream())
        {
        }
```

After, C: the line breaks stay as written. Only one space is inserted behind `)` and in front of `while`: `while (x) x = false;`, `do x = false; while (x);`, `while (b) if (x)`, `using (…) using (…)`.

In each option the list is complete: the embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, and the `while` of a `do` whose body is unbraced. These neighbouring shapes are unchanged in each option:
- an `if` or `else` body is braced anyway;
- an `else if` stays on the line of its `else`;
- a block body already starts its braces on their own line;
- `while (x) x = false;` written with a space today stays on one line, and under A and B it is broken like the input above.

Why A: trivia-free input then gets the same layout as code whose author broke the line, which is the indentation the formatter already gives an embedded statement, and it is the `while (b)⏎if (x)` layout recorded for #2232. B changes today's output for authored nested `using` statements.

**2 · Formatter · an `if` behind a statement label** (#2232)

Input:
```csharp
class C{void M(bool a,bool b){L:if(a)M(a,b);goto L;}}
```

Before (`main`):
```csharp
class C
{
    void M(bool a, bool b)
    {
        L:if (a)
        {
            M(a, b);
        }

        goto L;
    }
}
```

After, A (recommended): the braces stand under the `if` keyword, and the body is one level deeper than the braces. This is the layout #2232 records as yours, and the RH5403 fix already writes it. RH5204 does not report these brace columns:
```csharp
        L: if (a)
           {
               M(a, b);
           }
```

After, B: the braces stay at the statement's column, as today. RH5204 stays unchanged, and the RH5403 fix is changed to write this layout too:
```csharp
        L: if (a)
        {
            M(a, b);
        }
```

In both options one space stands behind the statement label's colon (`L: if`), as behind a switch label's colon. A label with any other statement, such as `L: return;`, keeps its line. An `if` that starts its own line, and an `else if`, keep their braces under `if` and under `else`, as today.

Why A: it is the layout recorded from the RH5403 review for an `if` that does not start its line, and the fix and whole-document formatting then agree. Pick B if a brace off the four-column grid is unwanted. Labels are rare in the corpus.

---

## Runs

In progress (claim PRs): P1 = #2307 `#1440 #2179 #2153`, P2 = #2308 `#2227`, P3 = #2309 `#2177 #2065`, P4 = #2310 `#2231`.

| Run | Issues | Lane | Files (on `origin/main`) | Predecessors |
|---|---|---|---|---|
| D1 | #2300 | docs (the issue says tooling; the diff is text only) | `sdd/README.md` (Example bullet), `squad/roles/spec-author.md`, `sdd/templates/spec.md` | none |
| B1 | #2288 | bug-fix | `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` (method and two `<see cref>`s at lines 71 and 211), `tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs` | none |
| D2 | #2287 | docs (tests if a spec gains a requirement) | `documentation/rules/RH5103.md` and pages with a withheld-fix sentence (RH3005, RH4001–RH4012, RH4101–RH4106, …), their `sdd/specs/analyzer/*.md` | none, provided it leaves `RH0001.md`, `RH2009.md`, and `RH5110.md` (P2, P3) alone. The "no code fix … design decision" sentences of RH2008, RH2009, and RH2111 describe a rule without a fix, not a withheld one |
| T1 | #2271 | tooling | `scripts/test.sh`, `scripts/README.md` | P4 (`scripts/README.md`) |
| T2 | #2293 #2315 | tooling | `src/Reihitsu.Tooling/FixtureRunner.cs` and runner, `scripts/apply-fix.sh`, `scripts/README.md`, `tests/Reihitsu.Tooling.Test` | P4 (`scripts/README.md`, Tooling tests), T1 (`scripts/README.md`) |
| R4 | #1559 #1550 (`Closes` both) | behavior-change | `horizontal-spacing.md`, `HorizontalSpacingPhase` / `SpacingPolicy`, change doc | P1, P3 (`horizontal-spacing.md`) |
| R8 | #2103 #2104 #2108 | behavior-change | `line-breaks-joins.md` (009, 051, new IDs), `JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, `DeclarationSemicolonLineBreakRewriter`, precheck joined-gap check | P3 (`line-breaks-joins.md`), P1 (#2104's tight `1..2` is P1's row f) |
| R9 | #2097 #2105 #2106 | behavior-change | `line-breaks-joins.md` (041, 048, 052/054, new IDs), the same join code; `using-directives.md` possibly | R8 (join code), P3 |
| R10 | #2098 | behavior-change | `structural-transforms.md` (FMT-STRUCT-025), `line-breaks-attributes-accessors.md` (FMT-BREAK-026), `PropertyLayoutLineBreakRewriter` | P3 (`structural-transforms.md`). It shares no file with R8 or R9 on `main`. If its arrow join turns out to go through `JoinedGap` or the precheck, it runs after R9 instead |
| R11 | #950 | bug-fix | `SwitchCaseBraceRewriter.cs` (`RemoveBraces`), `SwitchExpressionContributor`, `switch-case-braces.md` (non-goal line 18 names the removal path), `Unit/SwitchCaseBraces/SwitchCaseBraceRewriterTests.cs`, `Regression/Indentation/IndentationTests.cs` (rename) | P3 (`switch-case-braces.md`) |
| R12 | #1659 #1538 | tests | new regression test under `Regression/SwitchCaseBraces/`, `structural-transforms.md` (FMT-STRUCT-003 Why) | P3 (`structural-transforms.md`; its switch-section blank line is part of the pinned output). It shares no file with R11 |
| R13 | #1095 | behavior-change | RH5029, RH5021 (analyzers, specs, pages), `BlankLinePhase`, `blank-lines.md`, change doc | P3 (`blank-lines.md`, `BlankLinePhase`) |
| R15 | #2250 #2232 | behavior-change | `line-breaks-statements.md` (non-goal "Unbraced embedded statements", FMT-BREAK-006), `indentation.md`, `LineBreakBlockRewriter`, `BracePlacer`, `horizontal-spacing.md` (label colon, Q2), `pipeline.md` (FMT-PIPE-036), `statement-braces.md` (SHARED-BRACE-002), RH5204 (spec, analyzer) and the RH5403/RH5405–RH5407 fixes depending on Q2 | **round 2**; P3 (`line-breaks-statements.md`, `pipeline.md`, `horizontal-spacing.md`), P2 (`pipeline.md`), P1 and R4 (`horizontal-spacing.md`, if Q2 adds the label-colon space); not concurrently with R7a (`indentation.md`) |
| R7a | #2228 | behavior-change | wrap engine, `LineBreakListRewriter`, `ChainLineBreakRewriter`, `line-breaks.md` (non-goal "Starting a wrap…"), `line-breaks-lists-expressions.md`, `fluent-chain-layout.md` (SHARED-CHAIN-002), `indentation.md`, the formatter options from P2 | P2 (the limit), P3 (`line-breaks-lists-expressions.md`), R8, R9, R10 (joins before wrapping); R15 preferred first (statement line starts settle before width; shared `indentation.md`) |
| R7b | #2229 | behavior-change | engine, `BinaryOperatorLineBreakRewriter`, `TernaryLineBreakRewriter`, `PatternLineStartUtilities`, `line-breaks-lists-expressions.md` | R7a |
| R7c | #2230 | behavior-change | engine, `LineBreakInitializerRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `line-breaks-lists-expressions.md` | R7b; then close #2176 |
| R16 | #2340 | tooling | `Directory.Build.props`, `scripts/lib/dotnet-env.sh`, `env:` of `SonarCloud.yml`, `deploy-pages.yml`, `release.yml` | a stable SDK with Roslyn ≥ 5.13 (none on 2026-12-20) |

The longest path is P3 → R8 → R9 → R7a → R7b → R7c. R10 and R15 run beside R8 and R9 and must merge before R7a.

## Start-now set

None of these runs shares a file with #2307, #2308, #2309, or #2310. No formatter run qualifies: every one shares a spec with #2309, and most share one with #2307 or #2308 too.

```text
/squad 2300        # D1 docs: the spec Example rule, which every later spec author reads
/squad 2288        # B1 bug-fix: delete dead Core code
/squad 2287        # D2 docs: rule pages without withheld-fix sentences (leave RH0001/RH2009/RH5110 specs alone)
```

## After-merge list

```text
after #2310:                 /squad 2271              # T1
after T1:                    /squad 2293 2315         # T2
after #2307 and #2309:       /squad 1559 1550         # R4 (Closes #1550; its join is on main)
after #2307 and #2309:       /squad 2103 2104 2108    # R8
after #2309:                 /squad 2098              # R10
after #2309:                 /squad 950               # R11
after #2309:                 /squad 1659 1538         # R12
after #2309:                 /squad 1095              # R13
after R8:                    /squad 2097 2105 2106    # R9
after #2308, #2309, R8, R9, R10 (and R15):  /squad 2228   # R7a
after R7a:                   /squad 2229              # R7b
after R7b:                   /squad 2230              # R7c, then close #2176
when a stable SDK ships Roslyn 5.13: /squad 2340      # R16, else move to 1.10.0 at the finish
```

Close candidates: #2172, which ships in 1.8.0 (FMT-BREAK-068), and #2236, whose premise is gone and whose comment-only remainder is rare. #1659 stays open until R12 unless the maintainer drops its pinning test.

## After round 2

```text
after round 2, #2309, #2308, #2307 and R4:  /squad 2250 2232   # R15, before R7a
```

R15 needs the answers to Q1 and Q2. Under Q1 C, only spacing and the label colon remain, and R15 becomes a spacing run that follows R4. Under Q2 B, R15 also changes the RH5403 fix output for `L: if`.
