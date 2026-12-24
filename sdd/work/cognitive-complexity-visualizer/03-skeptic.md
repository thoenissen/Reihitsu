Role: skeptic
Commit: a42bd71
Verdict: output question

The change is feasible as answered, and I found no reason to refuse it. All seven questions of `02-spec-author.md` are still open; two of them (3 and 7) offer an "after" that does not hold as written, and one new question (8) is added. No intended fix or suspected cause was handed to me.

## Premise

Real, as a missing feature. `CognitiveComplexityWalker.Compute` (`src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs:97`) returns one `int` and one `bool`; the increments are summed at six places and never kept apart, so no surface shows them. The caller is the Playground page itself.

### Do the .NET reference assemblies load in a browser? Yes

Probe: a worktree outside the repository (removed), the Playground plus a probe class, published as `deploy-pages.yml` does (`dotnet publish -c Release`, no `wasm-tools`), but with `RunAnalyzers=false`, `EnforceCodeStyleInBuild=false`, and `TreatWarningsAsErrors=false`. It was served as static files with gzip under `/Reihitsu/` and run in the preinstalled headless Chromium. The 176 files of `Microsoft.NETCore.App.Ref` 11.0.1 lay under `wwwroot/refs`; the page fetched them with `HttpClient` and passed the bytes to `MetadataReference.CreateFromImage`.

| Measurement | Result |
|---|---|
| Requests on page load for the reference assemblies | 0 |
| Download at the first tick | 2.96 MB on the wire, 177 requests (176 files and the probe's file list); 6.48 MB uncompressed; 2.54 MB as Brotli |
| The same 176 files as one `tar` with `gzip -9` | 2.17 MB |
| `System.Runtime.dll` alone | 0.29 MB |
| Page load today, on the wire | all published `.gz` files 12.64 MB, as the maintainer was told; a visit with the probe downloads 10.6 to 10.8 MB, because the translations of Roslyn stay unloaded |
| Fetch from the local server, then creating the references | 0.3 to 0.5 s, then 7 to 17 ms |
| One file answers 503 | `HttpRequestException`; a second attempt loads all 176 |

GitHub Pages compresses such files: the Playground's own `.wasm` files arrive with `content-encoding: gzip` (`Microsoft.CodeAnalysis.CSharp`: 2.49 of 7.10 MB), and `.dll` files of another public GitHub Pages site do too (`application/octet-stream`; `System.Text.Json.dll`: 105 of 268 KB). So about 2.9 MB holds on the real host. Not measured: the real host with these files, a phone, Firefox, Safari.

**The page freezes while it counts.** WebAssembly runs on the page's one thread. Times of the count, on this machine and with Chromium's fourfold CPU throttling:

| Step | 1x | 4x |
|---|---|---|
| Longest freeze while the files load | 0.17 s | 1.2 s |
| First count after loading (one small method) | 0.7 s (1.1 s in one run) | 4.0 s |
| Second count of the same code | 0.04 s | 0.17 s |
| `CognitiveComplexityWalker.cs`, 639 lines: first, second count | 0.54 s, 0.28 s | 2.6 s, 1.4 s |
| For comparison: pressing "Format" on that file | 1.4 s | 8.6 s |

So "stays usable" holds for the download, not for the first count behind it, and with the box ticked every "Format" takes about a sixth to two fifths longer. That is in the range the page already has.

### Can the page and the rule share one counting? Yes

`Reihitsu.Playground` can call the walker with the page's own compilation. The totals of the spec examples came out in the browser as the spec states them. The full RH2009 analyzer also runs there (`CompilationWithAnalyzers`, not concurrent) and agreed with every total it can report.

| How the counting is reached | Published page, all `.gz`, without the reference assemblies | Added |
|---|---|---|
| `main` | 12 640 611 bytes | |
| Project reference to `Reihitsu.Analyzer`, with `InternalsVisibleTo` | 12 817 258 | 177 KB, of which `Reihitsu.Analyzer` 170 KB; it is not trimmed |
| The same, plus running the analyzer itself | 12 818 326 | 178 KB |
| The two files moved to `Reihitsu.Core` | 12 649 768 | 9 KB |
| The two files linked into the Playground | 12 650 481 | 10 KB |

Each number includes the probe's own code. Facts that bear on every row:

- `Compute` exposes no increment, level, or position, so the walker has to change in any case.
- The analyzer's diagnostics alone cannot supply the page's totals: RH2009 reports only members with a nested structure and a total above the limit, and the smallest limit is 1. A test of the agreement through diagnostics therefore covers only such members.
- Four decisions about a judged member are private to `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer`: which initializers are judged (`TryGetInitializer`), which members can have recursion (`OnMember`), when a member is reported (`Judge`), and the default limit 15.
- `HomePageTests.FormattingRunsWithoutServicesOrJavaScriptInterop` renders `Home` without any registered service. A page that requires an `HttpClient` when it is rendered fails that test (read, not run).

## Mechanism and candidates

_N/A._ No bug is fixed.

## Breaking inputs

Failure classes that can reach the change: FC-002, FC-003, FC-015, FC-016, FC-023, FC-024, FC-027, FC-044, FC-046. Matrices: *Cost on the analyzer path* applies when the walker is changed (expression depth, parentheses, a list of increments per tree of operators). *Parents of the handled node* is pinned for the counting by the `RH2009…AnalyzerTests` and `…InitializerTests`; the notes read the same walk. The other matrices do not apply: nothing is rewritten.

No existing test pins any note, total, or line of the page, so "none found" holds for every row. `=n` is the counted total, run in the browser.

| Input | Result |
|---|---|
| `F(a \|\| b) && c` | 2. The walk reaches `&&` before `\|\|`; source order (PLAY-017) is `\|\|`, then `&&` |
| `Fib(n - 1) > 0 ? 1 : 0` | 2; both structures start at one token |
| 16 times `x = a && b;` inside one `if` | 17, not reported; see *Internal choices* 2 |
| Six `if` in one lambda, five with `&&` | 17, not reported |
| Totals 15 and 16, nested | not above, above |
| `(a & b) & order.IsPaid & (c & d)` | 2; with `Order` declared 1. The claim of question 6 is right |
| `a &= order.X` with `Order` unknown | 0, and never counted by RH2009, so no line |
| `Visit(node)` and `Visit(node.Next)` in `void Visit(Node node)`, `Node` unknown | 1 and 0. The second shape is ordinary recursion over a tree: the total is too low, and the line must show |
| `d & b` and `Own(d)` with `dynamic d` | 0 and 1, as in a project; no type is unknown, so no line |
| `return v > 0 ? 1 : 0;` inside `#if NET` | 0; a .NET project defines `NET` and counts 1 |
| A recursive local function in top-level statements | judged: 2 |
| `[GeneratedCode]` through an alias; on a partial method's defining or implementing part; on a property, indexer, constructor, or field | alias: bound only with the types loaded; the others: RH2009 reports nothing |
| `[GeneratedCode]` on a local function; on a type with several parts | RH2009 reports it; question 8 |
| Two attempts to load, the first with one failing file | the second succeeds |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Playground page, its styles and project file | must change |
| `CognitiveComplexityWalker` | must change (its increments are not reachable); the numbers must stay |
| `RH2009…Analyzer`, its diagnostics, its spec's requirements | must stay |
| `Reihitsu.Core`, `Reihitsu.Analyzer` assembly info | depends on *Internal choices* 1 |
| `deploy-pages.yml` | not involved: static files under `wwwroot` are published and compressed as they are |
| Formatter, code fixes, Fix All, CLI, rule page | not involved |
| `documentation/cognitive-complexity.md` | must change; done |
| Tests | must change |

## Refuse option

- **No visualizer.** Costs nothing and leaves RH2009's number unexplained beyond the guide's examples. The maintainer has chosen the feature, so I do not recommend it.
- **No type information.** Saves the download, the first count's freeze, and the lines of PLAY-023 to PLAY-025, but shows wrong totals for `&` on two `bool` and for plain recursion. The maintainer decided against it (5A), and the measurements give no reason to reopen it.
- Declaring a shape unsupported: not an option, nothing is formatted.

## Output questions

State of the questions in `02-spec-author.md`. None is resolved by an earlier answer.

| Question | State |
|---|---|
| 1 | Open. Lacks the code that the implicit usings make worse: row below |
| 2 | Open. Lacks the wrapped `?:`, `switch` expression, and recursion, which the draft treats as an internal choice although they are visible: rows below |
| 3 | Open. The reason for A does not hold on common inputs, and B's full note cannot be reached on a touch screen: rows below |
| 4 | Open. Lacks the siblings of the third row: rows below |
| 5 | Open. Its total of 17 is confirmed. Lacks one neighbour: row below |
| 6 | Open. The earlier answer lists "an operand of unknown type" and "a call that cannot be resolved" as triggers, which gives B for its rows 2 to 4, while its reason gives A. Its `Higher` example is confirmed (2 against 1). Lacks one neighbour: row below |
| 7 | Open. Row 3, A is not reachable for every input: below |

**Row for 1 · Playground · code without implicit usings**

```csharp
using System.Timers;

class C
{
    bool Tick(Timer timer, bool strict)
    {
        return timer.Enabled & strict;
    }
}
```

It compiles in a project without implicit usings, where RH2009 counts 1, and not in one with them (CS0104, `Timer` is ambiguous).

| | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `Tick` | nothing | `Tick: total 0`, with the line that some types are unknown | `Tick: total 1` |

Why A still: code without its usings is far more common than a name that they make ambiguous, and the line says that the number is uncertain.

**Rows for 2 · Playground · structures whose first token and operator are on different lines**

The code is the formatter's own output; the totals are `Depth` 1, `Kind` 2, `Choose` 1.

```csharp
class Node
{
    public Node Parent;

    public Node Next()
    {
        return this;
    }

    public int Depth(int start)
    {
        return Parent.Next()
                     .Next()
                     .Depth(start + 1);
    }

    public int Kind(bool first, bool second)
    {
        return first
               && second
                   ? 1
                   : 0;
    }

    public int Choose(int value)
    {
        return Parent.Next()
                     .Next()
                     .Kind(true, false) switch
               {
                   1 => value,
                   _ => 0
               };
    }
}
```

| Note | Before (`main`) | After, A (recommended) | After, B: the line where the structure starts |
|---|---|---|---|
| `+1 recursion` in `Depth` | nothing | at `.Depth(start + 1);` | at `return Parent.Next()` |
| `+1 ?:` in `Kind` | nothing | at `? 1` | at `return first` |
| `+1 switch` in `Choose` | nothing | at `.Kind(true, false) switch` | at `return Parent.Next()` |
| `+1 ?:` and `+1 ?:` in a chain `return value == 1` / `? 10` / `: value == 2` / `? 20` / `: 0` | nothing | at `? 10` and at `? 20` | at `return value == 1` and at `: value == 2` |

Why A: it is the reason question 2 gives for `&&` — the point stands next to the operator it is for. Answering `&&` with A and these rows with B would place operators by two different rules. With A, the example of PLAY-018 changes in its two `+1 ?:` lines, and `+1 ?:, +1 recursion` in the last row of question 2 stays as it is, because everything is on one line there.

**Rows for 3 · Playground · notes wider than assumed**

Measured in Chromium. Code and margin share 542 pixels in the output pane at most, 342 on a screen 800 pixels wide, and 316 on a phone 390 pixels wide. `Validate: total 17, not reported: nothing is nested` takes 428, but it is not the longest note: `GetCustomerOrdersByRegion: total 17, not reported: nothing is nested` takes 571, and several notes on one line add up.

| Case | Before (`main`) | After, A | After, B (recommended) |
|---|---|---|---|
| The 571-pixel note, on a large screen | the code fills the pane | the pane shows the margin only, no code on any line, until the user scrolls right, and then the notes are gone | margin 40 % of the pane, the code beside it |
| The `Validate` note, on a phone | the code fills the pane | the same: no code beside the notes | margin 40 % of the pane, the code beside it |
| Reading a cut note without a pointer, such as on a phone | nothing | not needed | not possible as B is worded; B needs "…or when it is tapped or reached with the keyboard" |

Why B: the notes exist to stand next to their code, and with A one long name separates them for the whole file.

**Rows for 4 · Playground · siblings of the explicit implementation**

| Member | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `int I<int>.Get()` | nothing | `I<int>.Get: total 0` | `Get: total 0` |
| `int I<int>.Count => 0;` | nothing | `I<int>.Count: total 0` | `Count: total 0` |
| `int I<int>.this[int index] => index;` | nothing | `I<int>.this: total 0` | `this: total 0` |
| `operator checked +`, next to `operator +` | nothing | `checked +: total 0` | `+: total 0`, the same as for `operator +` |
| `TItem Same<TItem>(TItem item)` | nothing | `Same: total 0` | `Same<TItem>: total 0` |

Why A: the first four follow question 4's reason; the type parameters add length and tell nothing apart that the line does not.

**Row for 5 · Playground · points inside an `if`, but no nested structure**

A method with one `if` whose block holds 16 statements such as `last = first && second;` has a total of 17. RH2009 does not report it: `&&` never carries nesting points.

Before (`main`): nothing. After, A (recommended): `M: total 17, not reported: nothing is nested`. After, B: `M: total 17, not reported: no nesting points`, and the same text for `Validate`.

Why A: no note of the method shows a nesting level, so the answered text agrees with what is on the screen.

**Row for 6 · Playground · a wrong total without an unknown type**

```csharp
partial class C
{
    int Get(object value)
    {
        return Get("a");
    }
}
```

Another file holds the other part of `C`, with `int Get(string value)`. The page shows `Get: total 1`; RH2009 counts 0 in the project.

Before (`main`): nothing. After, A (recommended): no line. After, B: the line at every call by the member's own name in a `partial` type.

Why A: the page cannot see that anything is missing, and B would show the line for correct totals.

**Correction to 7 · Playground · no scored member while the types are missing**

Whether `[GeneratedCode]` marks a member is known only with the .NET types: without them, the page's compilation counted `First` of PLAY-021 as scored. So for code whose only members are marked, row 3, A cannot be shown before the download is done.

| Case | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| Downloading or failed, code without any member that could be scored | nothing | only `This code has no member that RH2009 scores.` | only the line about the download |
| Downloading or failed, every member marked `[GeneratedCode]` | nothing | the line about the download; after the download, `This code has no member that RH2009 scores.` | the same |

**8 · Playground · `[GeneratedCode]` where RH2009 judges the code all the same**

The answer to the last batch gave marked code no notes, on the statement that RH2009 never analyzes it. That is not true for two shapes. RH2009 reports both `A` and `L` here:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("t", "1")]
partial class C
{
    int A(int value)
    {
        return value > 0 ? 1 : 0;
    }
}

partial class C
{
    int M(int value)
    {
        return L(value);

        [GeneratedCode("t", "1")]
        int L(int other)
        {
            return other > 0 ? 1 : 0;
        }
    }
}
```

| Code | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `A`, in a marked type that has several parts | nothing | `A: total 1`, `+1 ?:` | no notes |
| `L`, a marked local function | nothing | `L: total 1`, `+1 ?:` | no notes |
| A marked type with one part, or a marked method, property, or field | nothing | no notes, as answered | no notes, as answered |

Why A: the page explains the number RH2009 computes, and it computes one here.

Evidence: `scripts/apply-fix.sh --diagnostics-only --config <limit 1> RH2009 <dir>` on this code with nested `if` statements in the bodies: 3 diagnostics, on `A`, `M`, and `L`, under LF and CRLF.

## Internal choices

1. **Where the shared counting lives.** Reference `Reihitsu.Analyzer` (177 KB more, nothing moves) or move the counting to `Reihitsu.Core` (9 KB more, and the spec's code owners and the analyzer's usings change). The maintainer was told about 0.2 MB, so neither puts anything in question. Linking the files compiles the counting twice from one source. Recommendation: the project reference, unless the lead wants the smaller page.
2. **Boundaries stated as lists.** Each should be stated by its cause:
   - PLAY-020, second item: "none of its structures lies inside another structure or a lambda". The cause is RH2009-004: no structure *with nesting points* lies in the nested part of a construct other than a lambda. As written, neither item covers `&&`, `or`, `goto`, `else`, or recursion inside an `if`, nor the lambda of question 5.
   - PLAY-021, third item: "a type or member marked with `[GeneratedCode]`". The cause is the compiler's own decision of what is generated; question 8 shows where the list and the decision differ. A copy of that decision in the page is FC-044.
   - PLAY-022: "a NuGet package, another file, or another framework". The cause is that the compiler cannot bind the operand or the call, or binds it differently than in the project. The list misses members in another part of a partial type, a project's preprocessor symbols (`#if NET`), and its global usings. "MUST therefore equal" is false for these although every type is known.
   - PLAY-024: "an operand of unknown type" and "a call that cannot be resolved". The cause is that a count depends on something that does not bind; `&=` never does.
   - PLAY-019: the name list. The cause is the text at RH2009-006's token, with the exceptions question 4 decides.
3. **The loading line and the first count.** PLAY-023's example removes the line and lets the notes appear "then". The first count freezes the page for 0.7 s here and 4 s at a quarter of the speed. Recommendation: the line stays until the notes are shown. This follows the last batch's answer, where they are missing, the page says why.
4. **"MUST stay usable" (PLAY-023)** should be limited to the download; the count blocks the page as "Format" does.
5. **176 files or one packed file.** 2.96 or about 2.2 MB and one request. Either stays within what the maintainer was told.

## Issue goals

- "The totals match the RH2009 diagnostics for the same code": change to the condition of PLAY-022, restated by its cause. No new visible change; the maintainer has seen it in question 5 of the last batch.
- "A test covers that agreement": keep. It should compare with the shared counting where RH2009 reports nothing, because diagnostics exist only for nested members above the limit.
- "`src/Reihitsu.Analyzer` (expose the increments …)" is a prescribed place, not a goal; *Internal choices* 1 decides it.
- "For the code a user enters": the notes belong to the formatted output (answered in the last batch).

## Architecture findings

Risk, not a defect of today's code: which members are judged, by which initializer, with or without recursion, when a member is reported, and the default limit are decided inside the RH2009 analyzer class. A page that decides them again is a second owner (FC-015). `MemberBodyUtilities` already owns part of it.

## Follow-up candidates

- **`[GeneratedCode]` on a type with several parts, and on a local function, does not keep RH2009 from reporting**, although SHARED-DIAG-001 says that code marked with it is not analyzed. RH2009 only excludes generated code through `ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None)` in `DiagnosticAnalyzerBase`, so the other rules of that base may do the same (not run). Reached by any build of such code; the input is in question 8. It does not damage user code. Corpus: `no corpus hit` in this repository's `src/`; `thoenissen/Scruffy` was not searched.
