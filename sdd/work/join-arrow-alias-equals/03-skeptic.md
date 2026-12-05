Role: skeptic
Commit: d3987ca
Verdict: #1648: output question (escalation 10), otherwise proceed; #1863: proceed; #1646: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. All three issues are `agent-filed` (labels read with `gh api repos/thoenissen/Reihitsu/issues/<n>`). Every "today" output below comes from `scripts/format.sh` on a copy of the fixture at d3987ca, which holds no production change, so it is `main`'s output. Fixtures are under `/tmp/skep/` and all compile with `scripts/compile-fixture.sh` unless noted. I read the earlier change doc `sdd/changes/2026-11/continuation-join.md` because the spec diff extends its requirement.

## thoenissen/Reihitsu#1648

### Premise

The premise is real, and the CLI and whole-document formatting reach it. The issue's Before is stale, as the coordinator note says: today `=>` and the expression body stand together on a continuation line. Fixture `/tmp/skep/lam/l1.cs`, `scripts/format.sh`, today's output (excerpt):

```csharp
        Func<int, int> e = int (int x)
            => x;
        Func<int, Func<int, int>> n = x
            => y
                => x + y;
        Func<int, int> k = x // c
            =>
                           {
                               return x;
                           };
        Func<int, int>[] arr = [
                                   x
                                       => x
                               ];
        t = x
            => x;
```

The gap is already joined inside an argument list (FMT-BREAK-015): `N(x⏎=> x + 1)` becomes `N(x => x + 1)`. It is not joined anywhere else: in a declarator, an assignment, a `return`, a field initializer, a nested lambda, a switch arm's expression, a collection-expression element, or an interpolation hole (`/tmp/skep/hole/h.cs`, which keeps `(x⏎=> x)` in a `$"…"` hole and in a `$$"""` hole).

### Mechanism and candidates

_N/A_ (behavior change). The dispatch is `JoinedGapUtilities.GetGap`, which decides by token role. The candidate node types are `SimpleLambdaExpressionSyntax` (the token in front is the parameter identifier) and `ParenthesizedLambdaExpressionSyntax` (the token in front is the `)` of its `ParameterListSyntax`). An explicit return type, attributes, and `static`/`async` modifiers do not change that token. `AnonymousMethodExpressionSyntax` has no arrow and is not involved.

### Breaking inputs

Failure classes: FC-004, FC-005, FC-019, FC-020, FC-021 (trivia in the new gap), FC-040 (`///` in front of `=>`), FC-010 and FC-017 (two passes, LF and CRLF), FC-015 (ownership of the gap inside an argument moves from FMT-BREAK-015 to FMT-BREAK-041), FC-016 and FC-027 (parents, nesting, multi-line forms), FC-022 (raw-string hole), FC-028 (node-level root through RH5205), FC-032 (fix results change).

**The decisive hazard (FC-004).** `ContinuationJoinRewriter` owns FMT-BREAK-041's joins. Its documented premise is that no gap it joins holds a comment, because the precheck refuses them. `LineBreakTriviaUtilities.JoinGaps` refuses nothing ("the caller ... has already refused every gap"). This new gap is joined but not refused (decision 2), so a join without a refusal turns `x // c⏎=> x + 1` into `x // c=> x + 1`, which comments out code. The refusal predicate already exists: `Reihitsu.Core` `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, wrapped by `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and used by `ListElementInteriorJoinRewriter.CanJoin` and `LineBreakTriviaUtilities.CollapseTokenToSameLine`.

**Trivia in a gap** (gap: last parameter token → `=>`). With no trivia the gap is joined. With any comment, directive, or disabled text it is not joined: the `=>` keeps a continuation line, and the precheck accepts the input (decision 2).

| Trivia \ Line | on one line (`x /* c */ => x`) | on a line of its own | end-of-line `//` on the joined line |
|---|---|---|---|
| none | unchanged | joined | — |
| `/* */` | unchanged, supported | kept; FMT-BLANK-011 inserts a blank line above the comment (see below) | — |
| `/** */` | unchanged, supported | kept, blank line as above | — |
| `//` | — | kept, blank line as above | kept (example `k`) |
| `///` | — | kept | kept: pinned by `StrandedDocumentationLineStartTests.WrappedLambdaArrowBehindStrayDocumentationCommentIsPlacedAsBehindSingleLineComment`; also with documentation mode None (FC-040): none found |
| `#pragma` | — | kept (`/tmp/skep/lam/l1.cs`, `q`) | — |
| `#if`…`#endif` with disabled text | — | kept | — |

Supported on one line is pinned by `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaIsSupported`, which also has a `//` row. Every other cell: none found.

Observed today with an own-line comment (`/tmp/skep/q/q.cs`, lambda `b`). This is FMT-BLANK-011 ("a comment behind ... any other token that opens nothing gets the blank line"), so it is decided, and the expected values must include it:

```csharp
        Func<int, int> b = x

            // add one
            => x + 1;
```

**Parents of the handled node.** Every cell is joined unless noted. Each must hold on two passes, under LF and CRLF.

- Equals-value clause of a local: covered by the spec example.
- Field initializer `_f = x⏎=> x + 1`: none found.
- Assignment `t = x⏎=> x`: none found.
- `return x⏎=> x`: none found.
- Property expression body `Func<int,int> P => x⏎=> x;`: none found.
- Argument `N(x⏎=> x + 1)`: already joined today. A pinning test with the arrow below its parameter in an argument: none found. This is the ownership-transfer cell.
- Argument with a `//` comment: today `N(x // c⏎  => x + 1);`, with `=>` aligned at the argument's column. It must stay so (none found).
- Collection-expression element `[x⏎=> x]`: becomes `[⏎x => x⏎]`, multi-line as written, as `[x =>⏎x]` does today (`/tmp/skep/coll/c.cs`): none found.
- Switch-arm expression `int => x⏎=> x`: none found.
- Nested lambda `x⏎=> y⏎=> x + y`: both gaps, none found.
- Interpolation hole, plain and raw (`/tmp/skep/hole/h.cs`): none found.
- Ternary branch with a target-typed lambda: none found.

**Forms.**

- A multi-line parenthesized parameter list `(int a,⏎int b)⏎=> a + b`: the arrow joins the `)` line, none found.
- A multi-line expression body `x⏎=> x⏎+ 1` (binary, chain, or ternary decided on the joined lines): none found.
- A block body from `x⏎=> {`, simple and parenthesized: covered by the spec example `h`. The `async` anchor (RH5205's rule page): none found.
- A blank line between the parameter and `=>`: none found. The blank line goes with the join (FMT-BREAK-030).
- `static` and `async` lambdas, and an explicit return type `int (int x)⏎=> x`: none found.

**Node-level root (FC-028).** `scripts/apply-fix.sh RH5205` formats the `LambdaExpressionSyntax` (`RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider.cs:35`), so the gap lies inside the root. The change doc's RH5205 example is the seed, under LF and CRLF.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (the gap statement and the join with its refusal) | must change |
| `PrecheckPhase` (FMT-UNSUP-017's `GetJoinedGapReason`) | must stay under decision 2: the new gap gives no reason. It must change if the maintainer takes A of question 1 below |
| `ListElementInteriorJoinRewriter` | must stay in output. It leaves every `GetGap` gap to its owner, so the gap inside an argument changes owner |
| `IndentationPhase` (FMT-INDENT-028, FMT-INDENT-034) | must stay |
| Analyzers (RH5205, RH5040, RH5104) | not involved. No rule reports a wrapped lambda arrow, and RH5205's anchor is unchanged |
| Code fixes | no code change. Results change wherever the formatted node holds the gap: RH5205 (the lambda), RH5404 (the type), RH5417 (the member), RH5111, and RH5305 (collection expressions) |
| `Reihitsu.Core` | not involved (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` is reused as it stands) |
| Rule docs | not involved |

### Refuse option

- **Leave as written** (today's output). Cost: none. The requested change costs one gap kind in `GetGap`, one refusal call, and a precheck that ignores the gap: a few lines and no new type. The class is not rare: a lambda below a declarator or assignment with its arrow wrapped is common in fluent code. Refusing fails the maintainer's answer 1A.
- **Declare the shape unsupported:** a comment, directive, or disabled text between a lambda's last parameter token and its `=>`. This is an option. The lead's decision 2 rests on "it deletes nothing", which holds against `main`. But the join's owner has no refusal of its own, so this run adds a guard for this one gap (above). The spec diff also adds three exception clauses for it: FMT-BREAK-041 twice, FMT-INDENT-034, and the Why of FMT-UNSUP-013. Declaring would make the guard and those clauses unnecessary. `continuation-join.md` also records that the maintainer rejected, for FMT-BREAK-041's gaps, "keep the join refusal and leave comment-kept lines as continuation lines" (answers 1d A and 6 B). That makes this gap the only arrow gap the formatter joins without refusing a comment there. The switch arm's `=>` (front), the lambda's `=>` (behind), and a member's or accessor's `=>` (both sides) are all refused. The policy's counterweight: for a single construct, leaving it as written is "usually enough". Per `sdd/policy.md` this is escalation 10 and not the lead's to drop, so it is question 1 below.
  - Span: from the trailing trivia of the parameter identifier or the `)` through the leading trivia of `=>`, also on one line.
  - Excepts: nothing.
  - Common code it would refuse: code that is formatted today. RH5104 already reports the end-of-line form, so the class is rare by definition. The one-line `x /* c */ => x` is refused too.
- Simpler option: B of question 1 (join only expression bodies). The maintainer rejected it.

### Output questions

**1 · Formatter — a comment in front of a lambda's `=>` (declare the shape unsupported?)**

Input:
```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = x // add one
            => x + 1;
        Func<int, int> b = x
            // add one
            => x + 1;
        Func<int, int> c = x /* add one */ => x + 1;
        // add one
        Func<int, int> d = x
            => x + 1;
    }
}
```

Before (`main`):
```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = x // add one
            => x + 1;
        Func<int, int> b = x

            // add one
            => x + 1;
        Func<int, int> c = x /* add one */ => x + 1;

        // add one
        Func<int, int> d = x
            => x + 1;
    }
}
```

After, A (recommended): the input unchanged.
`error: <path>(7,30): unsupported syntax: a comment or directive in front of the => of a lambda. The file was left unchanged.` (proposed reason text)
No formatting code fix is offered on that code any more: RH5205 on such a lambda, and RH5404 or RH5417 on a type or member that holds one.
Declared in this work.

After, B (the run's current plan, decision 2): `a`, `b`, and `c` as Before. `d` becomes `Func<int, int> d = x => x + 1;`.

Why A: every other gap the formatter joins around an arrow already refuses a comment, and a comment kept here leaves the arrow alone on a continuation line, behind an inserted blank line.
Deleted special cases: the comment check that the lambda-arrow join would otherwise need, and the exceptions for this one gap in the line-break and indentation rules.

The comment above the statement (`d`) stays supported under both options. That is the other side of the boundary.

### Internal choices

- FMT-BREAK-041's text is precise as written: "the last token of a lambda's parameter list". Recommend no change.

### Issue goals

- The Before is stale: `=>` and `1` do not each stand alone. Drop it; the spec author did. No visible effect.
- The Motivation reads FMT-PIPE-014 as making every `=>` one layout family. FMT-PIPE-014 unifies arrow spacing and leaves each construct its own layout choice. The maintainer's answer 1A carries the change, not FMT-PIPE-014. No visible effect.
- "Each input gets a regression test with the idempotency check": keep.

### Architecture findings

_None._ The ownership transfer of the gap inside an argument is stated by the spec (FMT-BREAK-041 is "the one owner of each gap of the list"). It is no defect as long as one component joins it.

### Follow-up candidates

**Formatter — the `=>` of an expression-bodied method the formatter keeps.** This is outside the run's issues: a different construct from an accessor or a lambda. FMT-STRUCT-025 keeps the expression body of an `async` method or local function whose return type is an alias or a custom task type. Its arrow, or the expression behind it, keeps a wrap. The CLI reaches it.

Input (`/tmp/skep/sib/m.cs`, `/tmp/skep/sib/m2.cs`):
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync()
        => await T.Delay(1);

    async T StartAsync() =>
        await T.Delay(1);

    void M()
    {
        async T LocalAsync()
            => await T.Delay(1);
    }
}
```

Before (`main`): unchanged, as written.

After, A (recommended):
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() => await T.Delay(1);

    async T StartAsync() => await T.Delay(1);

    void M()
    {
        async T LocalAsync() => await T.Delay(1);
    }
}
```

After, B: unchanged.

Why A: it is the one-line layout of every other member arrow the formatter keeps (FMT-BREAK-026). Requirement IDs: FMT-BREAK-026, FMT-STRUCT-025.

## thoenissen/Reihitsu#1863

### Premise

The premise is real; the CLI reaches it. The issue's Before (`=>` in the keyword's column) is stale. Today both gaps keep their wrap with a continuation indent. Fixture `/tmp/skep/acc/a1.cs`, today's output (excerpt):

```csharp
    int N
    {
        get
            =>
                _v;
        set
            => _v = value switch
                    {
                        1 => 2,
                        _ => 3
                    };
    }
```

The same holds for `private set`, `[A]⏎get`, `init`, the indexer's `get` and `set`, the event's `add` and `remove`, static properties, and a blank line in front of `=>`. A get-only accessor list (`int G { get⏎=> _v; }`, also in an interface) is lifted to `int G => _v;` by FMT-STRUCT-014 and is not this case. A comment in either gap is refused today. `/tmp/skep/acc/a2.cs` gives `unsupported syntax: a comment or directive between the arrow of an expression body and the code in front of it`, and `/tmp/skep/acc/a3.cs` gives `... and its expression`. That confirms FMT-BREAK-026's "never meets a comment".

### Mechanism and candidates

_N/A._ The node type is `AccessorDeclarationSyntax` with an `ExpressionBody`. Its parents are `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, and `EventDeclarationSyntax`. Today the arrow join of FMT-BREAK-026 runs only in `PropertyLayoutLineBreakRewriter.CollapseExpressionBody`, through `VisitPropertyDeclaration` and `VisitIndexerDeclaration`. The rewriter has no visitor for event declarations.

### Breaking inputs

Failure classes: FC-015 (the arrow join must keep one owner: a second copy of "join an expression body's arrow onto the token in front" would drift), FC-016 and FC-027 (every accessor kind and parent; multi-line expressions), FC-010 and FC-017, FC-030 (RH5417 formats the whole member, so a sibling accessor joins in the fix result; this predates the run, and the change doc names it), FC-032.

**Trivia in a gap:** every cell with trivia in either gap is refused (FMT-UNSUP-012, FMT-UNSUP-013). Pinned: `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfEveryExpressionBodyIsUnsupported` has get, set, init, indexer get, add, and remove rows. The directive and behind-arrow tests in `UnsupportedExpressionBodyArrowLeadingCommentTests` and `UnsupportedExpressionBodyArrowCommentTests` should be checked for accessor rows; add one only where none exists. A blank line between the keyword and `=>` goes with the join: none found.

**Parents and forms.** Each is joined, on two passes, under LF and CRLF. None found unless noted.

- Property `get` and `set`.
- `private set` (modifier).
- `[A]⏎get` (attribute list: FMT-BREAK-027 keeps the list on its own line, and the arrow joins `get`).
- `init`.
- Indexer `get` and `set`.
- Event `add` and `remove` (no current visitor; see Mechanism).
- Interface property with a default `get` and `set` (two accessors, so no lift).
- Static property, and an explicit interface implementation with two accessors.
- Expression forms, decided on the joined line: a binary continuation `get⏎=> _v⏎+ 1`, a switch expression whose braces anchor moves when `=>` joins (`N` above, RH5206's anchor), and a chain or ternary.
- Block-bodied sibling: keeps its braces (covered by the spec example).
- Already joined: `ExpressionBodiedAccessorTests.ExpressionBodiedAccessorsStayUnchanged` pins it.

**Code-fix seed:** the change doc's RH5417 example (`scripts/apply-fix.sh RH5417`).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (FMT-BREAK-026's arrow join) | must change |
| `PrecheckPhase` | must stay (FMT-UNSUP-012 and FMT-UNSUP-013 already refuse both gaps of an accessor's arrow) |
| `StructuralTransformPhase` (FMT-STRUCT-009, FMT-STRUCT-014) | must stay |
| `IndentationPhase` | must stay |
| Analyzers (RH5401, RH5419, RH5040, RH5417) | not involved. RH5401 and RH5419 register only on property and indexer declarations; no rule reports a wrapped accessor arrow (P11) |
| Code fixes | no code change. Results change where the formatted node holds a wrapped accessor arrow: RH5417 and RH5404, and RH5401 and RH5419 on accessor-list members |
| `Reihitsu.Core`, rule docs | not involved |

### Refuse option

Leave as written. Cost: none; the requested change extends an existing join to one more node kind. The class is not rare. Declaring is already done for comments (FMT-UNSUP-012, FMT-UNSUP-013), and nothing further could be declared. No simpler option: B (front gap only) was rejected by the maintainer.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

- The Before and the Motivation sentence "it lands in the accessor keyword's column" are stale. Drop them; no visible effect.
- The remaining goal matches the answer 2A. Keep it.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1646

### Premise

The premise is real; the CLI reaches it. The issue's Before (`=` at column 0) is stale. Fixture `/tmp/skep/ali/u1.cs`, today's output:

```csharp
global using G
    = System.Int32;

using Alias
    = System.String;
using Blank

    = System.Guid;
using Both
    =
    System.Uri;
using D =
    System.Collections.Generic.Dictionary<int, string>;
using K // c
    = System.Version;
using Other =
    System.Text.StringBuilder;
using Q /* c */
    = System.TimeSpan;

using P
    = (int X, int Y);

namespace N
{
    using Inner
        = System.Int64;
}
```

`/tmp/skep/ali/u2.cs` covers a `#pragma` in front of `=` and a file-scoped namespace. `/tmp/skep/ali/u3.cs` covers `using unsafe Ptr⏎= int*;`, which `compile-fixture.sh` reports as CS0227 only because unsafe code is off. All keep their wrap today. No code fix reaches the alias's gaps. The RH7201–RH7207 fixes run only the using-directive phase (FMT-PIPE-030, `UsingDirectiveCodeFixUtilities.cs:36`). No other formatting fix formats a node that holds a using directive: I ran `rg` over every `ReihitsuFormatter` caller in `src/Reihitsu.Analyzer.CodeFixes`. This confirms the change doc.

### Mechanism and candidates

_N/A._ The node type is `UsingDirectiveSyntax` with an `Alias` (`NameEqualsSyntax`). Its parents are `CompilationUnitSyntax`, `NamespaceDeclarationSyntax`, and `FileScopedNamespaceDeclarationSyntax`. The forms are `global`, `unsafe`, and the target kinds: namespace, type, generic, tuple, array, pointer, nullable, predefined, and `global::`.

### Breaking inputs

Failure classes: FC-004, FC-005, FC-019, FC-020, FC-021 (the front gap is joined but not refused), FC-010 and FC-017, FC-012 (the using-directive phase runs before the join; grouping is whitespace-insensitive, pinned by `UsingDirectiveNameValueTests.AliasTargetWithWhitespaceBelongsToTheSystemAliasGroupInOnePass`), FC-016 and FC-027.

**Trivia in a gap.** In the front gap, no trivia means joined; any trivia keeps the `=` on a continuation line (FMT-BREAK-001), and the input is supported. Cells, none found unless noted:

- `// c` at the end of the line: the spec example `Kept`.
- `/* c */` at the end of the line.
- An own-line `// c` gets a blank line above it (FMT-BLANK-011). Observed today (`/tmp/skep/bl/b.cs`): `using Alias⏎⏎    // c⏎    = System.String;`.
- `#pragma` in the gap (`u2.cs`).
- `#if`…`#endif` with disabled text in the gap.

The shared refusal that applies is `LineBreakAssignmentRewriter.cs:109` (`WouldJoinAcrossUnjoinableTrivia`), which already serves every front `=` gap. Behind gap: refused (FMT-UNSUP-022), pinned by `UnsupportedNameEqualsCommentTests.UsingAliasIsUnsupported`.

**Parents and forms.** Each is joined, on two passes, under LF and CRLF. None found unless noted.

- `global` (keeps its group and the blank line behind it).
- Plain, in a namespace block, and in a file-scoped namespace.
- Both gaps (`Both`).
- A blank line in front of `=` (FMT-BREAK-030).
- A tuple alias (it sorts into the last group).
- `using unsafe` (compile with unsafe enabled).
- A target with a multi-line type argument list (`D`, which FMT-BREAK-014 already joins).
- A using block that is not reordered (for example `UsingDirectiveNameValueTests.BlockEndingWithAnAliasOfAPredefinedTypeIsLeftUnchanged`, with a wrap added).

The RH7201–RH7207 fix results keep the wrap: none found. That is a characterization of FMT-PIPE-030, not a new requirement.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (FMT-BREAK-016's owner) | must change |
| `UsingDirectiveOrderingPhase` | must stay (the issue's "the using-directive phase must agree" holds without a change) |
| `PrecheckPhase` (FMT-UNSUP-022) | must stay |
| `IndentationPhase` | must stay |
| Analyzers (RH5111, RH5114, RH6023, RH7201–RH7207) | not involved. RH5111 registers no using directive, and no rule reports the wrap (P11) |
| Code fixes | not involved; no result changes (above) |
| `Reihitsu.Core`, rule docs | not involved |

### Refuse option

- Leave as written. Cost: none; the requested change adds one `=` to an existing owner whose front-gap refusal is shared. Wrapped alias `=` tokens are rare, but the maintainer answered 3A.
- Declaring a comment in front of an alias's `=` unsupported deletes nothing: the refusal at `LineBreakAssignmentRewriter.cs:109` stays for every other front `=`. Under the contract it is not an option, and I do not raise it.
- _None_ simpler.

### Output questions

_None._

### Internal choices

- FMT-BREAK-016 says "a using alias (...), whose target type is its value". The alias in its own example is a namespace alias (`using Text = System.Text;`), and "target" is overloaded: in the requirement's first sentence the target is the alias name; in the change doc ("the start of its target") it is the type. Recommend: "whose name is its target and the namespace or type it names its value". The example decides the output either way.
- FMT-UNSUP-022's new Why says that the FMT-BREAK-016 join "does not cross" a comment behind the alias's `=` and that the value "starts a continuation line". Two sentences later it says the join "never meets one, because the input is refused first". Recommend the counterfactual "would not cross it, so the value would start a continuation line".
- The change doc's `Affected requirements` row omits FMT-BREAK-031 (clarified), which `02-spec-author.md` lists and the diff changes. Recommend adding it.

### Issue goals

- Drop the stale Before; no visible effect.
- "The using-directive phase must agree": it holds as stated. Keep it; nothing to build.

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond the `global` and `using static` wrap the lead already recorded from `01-spec-author.md`.

## Whole run

- Conflict check (question 3). No analyzer reports any of the three new outputs, and none reports today's outputs, so FC-013 does not arise. RH5205's anchor (the parameter, `(`, or `async`) is unchanged by the lambda join. Each case is analyzer-clean code that the formatter changes, which P11 calls intended. Each is a different construct from the rules named (RH5401 and RH5419: property and indexer declarations only; RH5111: no using directive). No new-rule candidate is worth filing.
- Question 10: no node-level entry point changes, and no code fix predicts a phase.
- Coverage: the existing tests that must keep passing unchanged under decision 2 are `CommentInFrontOfTheArrowOfALambdaIsSupported` and `WrappedLambdaArrowBehindStrayDocumentationCommentIsPlacedAsBehindSingleLineComment`. Both would change if question 1 is answered A. `rg` over `tests/` found no formatter test whose expected output holds a lambda arrow, accessor arrow, or alias `=` on a line of its own without a comment, so I expect no existing expectation to flip. Several analyzer tests carry such inputs (`RH2001…FieldKeywordTests`, `RH5419…AnalyzerTests`) but format nothing.
- Fixtures: `/tmp/skep/{lam,acc,ali,sib,hole,coll,q,bl}`, inputs as written, with the `…1` copies formatted. Each was formatted once; `q` was also formatted a second time and stayed unchanged.
