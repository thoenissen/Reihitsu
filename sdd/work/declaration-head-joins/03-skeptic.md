Role: skeptic
Commit: eee0710
Verdict: #2117: proceed (with spec amendments: a false "last head gap" claim, and two code-fix results missing from the change doc); #2118: proceed (one more spec case to state)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs read: thoenissen/Reihitsu#2117 and #2118 (both `agent-filed`), `00-lead.md` (answers 1a and 2a, decisions 1–9), `01-spec-author.md`, `02-spec-author.md`, and the spec diff and change doc of 082880a. The production code is unchanged from `main` (`git diff main...HEAD -- src tests` is empty), so every "today" below is `main`'s output.

How things were measured: fixtures live under `/tmp/sk/` (outside the repository). "Format" means `scripts/format.sh <dir>` on a copy, then `diff` against the original. For every "after" below, I joined the gap by hand. I then checked that the result compiles (`scripts/compile-fixture.sh`) and that `scripts/format.sh` leaves it unchanged, apart from the final newline, which the cleanup phase always removes. So each "after" is a fixed point that compiles. It is derived from the requirements. It is not measured on built code.

## thoenissen/Reihitsu#2117

### Premise

The premise is real. A caller reaches it: whole-document formatting (CLI `reihitsu-format`, `DefaultSourceFormatter.FormatSyntaxTree`). Node-level code fixes reach it too: RH5412–RH5418 format the type declaration, RH7101 the field, and RH5401/RH5419 a property or indexer, detached (see *Breaking inputs*).

- The issue's own input (`/tmp/sk/p1/issue2117.cs`, the spec's FMT-BREAK-066 first example) is unchanged by `scripts/format.sh` on this tree.
- `/tmp/sk/p7in/h.cs` (quoted under *Breaking inputs*, B2). On `main`, the modifiers join, but `class⏎C(int x)` keeps its break: the output is `public partial class⏎        C(int x)`. `namespace⏎A.B`, `enum⏎E : byte`, and `record⏎R(int X);` stay as written. `foreach (ref⏎int i in s)`, `foreach (scoped⏎ref int j in s)`, `scoped⏎System.Span<int> q`, and `ref readonly⏎(int, int) M()` stay split; only their continuation lines are re-indented.
- None of the joined gaps has a corpus hit. I searched this repository's `src/` and a shallow clone of `thoenissen/Scruffy` with `rg -P`. Patterns: a type or namespace keyword ending a line; `using`, `ref`, `ref readonly`, or `scoped` ending a line; a comment directly behind `class|struct|interface|enum|record|namespace`. All three gave 0 hits.

The issue's own claim is overstated. It says that with these gaps joined, "these would be the only head gaps still split". It is false after the change too (see *Output questions*, 1).

### Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

The candidates come from the dispatch, `JoinedGapUtilities.GetGap`. It looks at the gap behind the token in front first (`GetKeywordGapBehind`, `GetPunctuationGapBehind`, `GetModifierGap`, `GetDeclarationOfTypeEndingWith`) and only then at the gap in front of the token behind it (`GetGapInFrontOf`). The new gaps are keyed on these Roslyn types:

- the `Keyword` of `BaseTypeDeclarationSyntax` (`ClassDeclarationSyntax`, `StructDeclarationSyntax`, `InterfaceDeclarationSyntax`, `RecordDeclarationSyntax` with its `ClassOrStructKeyword`, `EnumDeclarationSyntax`, the union declaration). The `extension` block is an excluded `TypeDeclarationSyntax`;
- the `NamespaceKeyword` of `NamespaceDeclarationSyntax` and `FileScopedNamespaceDeclarationSyntax`;
- the `UsingKeyword` of `LocalDeclarationStatementSyntax`, `await using` included;
- `RefTypeSyntax.RefKeyword`/`ReadOnlyKeyword` and `ScopedTypeSyntax.ScopedKeyword`.

The same tokens also appear where they are **not** these gaps, which is the other side of the boundary:

- the `class`/`struct` of a `ClassOrStructConstraintSyntax`;
- the `ref`/`struct` of an `allows ref struct` constraint;
- the `ref`/`readonly`/`scoped` modifiers of a parameter or a function-pointer parameter;
- the `ref` of a `RefExpressionSyntax`;
- the `using` of a `UsingStatementSyntax`.

I checked where a `RefTypeSyntax` can stand without a syntax error (`/tmp/sk/ref/`, `scripts/compile-fixture.sh`). A type argument (`M<ref int>()`), a cast, `typeof`/`default`, a tuple element, `is ref int`, and `new List<ref int>()` all report CS1073, a parse error, so the formatter leaves them alone. `foreach (ref int x in s)`, `foreach (scoped ref int y in s)`, a local function's `ref int L()`, and `scoped System.Span<int> q` compile. `M(out ref int y)` parses and reports only CS8388, a semantic error.

Every place that parses is owned by an owner that FMT-UNSUP-024 checks: `JoinedGapUtilities.GetDeclaredType`, a parameter, `ParenthesizedLambdaExpressionSyntax.ReturnType`, or a conversion operator. So a whole document never brings a comment into a `ref`/`scoped` gap that the precheck does not refuse.

A node-level root that is a bare `RefTypeSyntax`/`ScopedTypeSyntax` would join the gap and not be refused. `LineBreakTriviaUtilities.JoinGaps` has no trivia guard, so `ref // c⏎int` would become `ref // cint`. No caller passes such a root, though. I checked all 16 `ReihitsuFormatter.Format*` call sites outside the formatter: they pass chains, construct parts, properties, indexers, lambdas, object creations, logical expressions, declarators, local functions, fields, and documents. Per `sdd/policy.md`, *Supported inputs*, this is not a defect. I state it so the auditor can try to break the claim.

### Breaking inputs

Failure classes that reach the change:

- FC-003: both sides of each boundary;
- FC-004, FC-005, FC-019, FC-020, FC-021: trivia in each new gap. FC-005 applies directly: FMT-UNSUP-004 refuses only a *comment* behind a using declaration's `using`;
- FC-010, FC-017: two passes, LF and CRLF;
- FC-016, FC-027: every owner and parent;
- FC-028: RH5401 and RH5419 format detached;
- FC-038, FC-039, FC-040, FC-041, FC-042: the new FMT-UNSUP-017 rows;
- FC-031: the summaries of `JoinedGapUtilities` and `ContinuationJoinRewriter` enumerate the requirements they serve.

The matrix *Trivia in a gap* applies to every new gap. *Parents of the handled node* is taken as the owner axis below. No other matrix of *Matrices for every change* applies, because no token is removed or moved and no declaration's first token changes.

**B1 · Trivia in a gap.** The axes are:

- Gap: (a) behind `class`, `struct`, `interface`, `enum`, `record`, or `union`, and behind a record's `class`/`struct`; (b) behind `namespace`, block-scoped or file-scoped; (c) behind `using` / `await using` of a using declaration; (d) behind `ref`, `readonly`, or `scoped` of a `ref`/`scoped` type.
- Trivia: `/* */`, `/** */`, `///` on its own line (documentation mode parsed and not parsed, FC-040), `#if X`…`#endif` (which holds disabled text), `#pragma`, and `#region` (FMT-UNSUP-023's reason loses to the new rows, change doc item 7).
- Line: one line; own line; an end-of-line `//`.

Expected result per gap:

- (a) and (b): refused with the new row's reason.
- (d): refused with FMT-UNSUP-024's reason. Pinned in part by `UnsupportedDeclarationTypeCommentTests`, DataRow "Behind the ref of a ref return type". The `readonly` and `scoped` gaps are not covered by an existing test I found.
- (c), comment: FMT-UNSUP-004's reason. Pinned by `UnsupportedVariableDeclarationTests.CommentBehindTheUsingKeywordOfAUsingDeclarationIsUnsupported`.
- (c), directive or disabled text: pending escalation 10 (`02-spec-author.md`, Q1). Under B, the type keeps its continuation line. Under A, the input is refused.

**B2 · Owners and parents** (each joined, two passes, LF and CRLF). Input `/tmp/sk/p7in/h.cs`, which compiles. Today it is unchanged except for the re-indentation stated in *Premise*:

```csharp
namespace
    A.B
{
    [System.Obsolete]
    public
        partial
            class
                C(int x)
    {
        enum
            E : byte
        {
            V
        }

        record
            R(int X);

        static int s_f;

        void N(System.Span<int> s)
        {
            foreach (ref
                         int i in s)
            {
            }

            foreach (scoped
                         ref int j in s)
            {
            }

            scoped
                System.Span<int> q = s;
        }

        ref readonly
            (int, int) M()
        {
            return ref s_t;
        }

        static (int, int) s_t;
    }
}
```

After the change, a fixed point that compiles (`/tmp/sk/p7out/h.cs`):

```csharp
namespace A.B
{
    [System.Obsolete]
    public partial class C(int x)
    {
        enum E : byte
        {
            V
        }

        record R(int X);

        static int s_f;

        void N(System.Span<int> s)
        {
            foreach (ref int i in s)
            {
            }

            foreach (scoped ref int j in s)
            {
            }

            scoped System.Span<int> q = s;
        }

        ref readonly(int, int) M()
        {
            return ref s_t;
        }

        static (int, int) s_t;
    }
}
```

This covers several neighbours that the spec examples do not show and no existing test pins:

- a qualified namespace name;
- the keyword gap behind joined modifiers and an attribute;
- a primary constructor;
- an enum with a base type;
- a positional record;
- `foreach (ref …)` and `foreach (scoped ref …)`;
- `scoped` in front of a type that is not a `ref` type;
- `ref readonly⏎(int, int)`, which decision 6's answered pattern covers.

The issue's and the spec's other cases are in FMT-BREAK-066's three examples. None of these is pinned by a test today ("none found"). `rg -U` for a type or namespace keyword, `using`, `ref`, or `scoped` ending a line in `tests/` found none.

**B3 · The other side, by token kind** (must stay as today). These tokens have the kind of a new gap's keyword but belong to another node. Input `/tmp/sk/p4/k.cs`, which compiles:

```csharp
class C<T, U> // c0
    where T : class // c1
    where U : allows ref // c2
        struct
{
    ref struct S
    {
    }
}

class D<T>
    where T : class
{
}
```

Today it is formatted, not refused: only FMT-STRUCT-017 turns `S` and `D` into `ref struct S;` and `where T : class;`, and the comments stay. After the change it must give the same output. Existing tests pin part of this side: `UnsupportedListSeparatorCommentTests` (`where T : class /* c2 */`, lines 60 and 85), `UnsupportedExpressionBodyArrowLeadingCommentTests` (DataRow "Method with a class constraint"), and `CliHiddenCodeEndToEndTests.ListSeparatorCommentSource` (`where T : class // k`). The comment in front of a type's body `{` behind a constraint's `class`, and the `allows ref⏎struct` gap, are pinned by none that I found.

The other boundary cells that the spec already names need tests too:

- `class C⏎<T>` and the using statement's `using⏎(`: FMT-BREAK-066's third example;
- `extension⏎(int i)`, already joined by FMT-BREAK-011 and keeping its parameter-list reason for a comment;
- `extension⏎<TA>(…)`, kept;
- `return ref⏎s_f`, not this requirement's;
- a parameter's `ref⏎int x` and `scoped⏎ref int x`, which are FMT-BREAK-015's. A comment there is refused with the modifier reason, pinned by `ListElementInteriorJoinTests.ParameterInteriorWrapHeldByLineCommentBehindAModifierIsUnsupported`.

Why `extension` needs a test: `GetGapBehind` is asked before `GetGapInFrontOf`. A type-keyword gap keyed on `TypeDeclarationSyntax.Keyword` alone would claim the gap behind `extension`. That would join `extension⏎<TA>` and change the reason for `extension /* c */ (int i)`.

**B4 · Code fixes** (FC-028, FC-043). The change doc's *Code-fix results* misses two fixes that go from **withheld to offered**. Fixture `/tmp/sk/rh5401/a.cs`:

```csharp
class C
{
    static int s_f;

    ref
        int P =>
        ref s_f;

    ref readonly
        int this[int i] =>
        ref s_f;
}
```

`scripts/apply-fix.sh RH5401 /tmp/sk/rh5401` and `scripts/apply-fix.sh RH5419 /tmp/sk/rh5401` both print `CODE-FIX RUN: 1 fixture(s) x 2 endings — 0 fixed, 2 no-fix-offered, …`. The diagnostics are reported, but the fix is withheld. RH5401-004 and RH5419-004 withhold the fix because `ReihitsuFormatter.FormatNode` keeps `ref⏎int` on two lines.

After FMT-BREAK-066, the formatter puts each declaration on one line, so RH5401-003 and RH5419-003 offer the fix. The expected results are `ref int P => ref s_f;` and `ref readonly int this[int i] => ref s_f;`. Both are derived, not measured.

No requirement changes for this, and nothing is in question: RH5401-003/004 and RH5419-003/004 decide by the formatter's result. But the change doc must list it, because it changes what a code fix offers. No test pins it.

The other fixes in the change doc (RH5412, RH5110, RH7101, RH5417, RH5302, RH5111) have no existing pin for these inputs either, by `rg` of their test classes for the split shapes.

**B5 · The withheld fix** (SHARED-FIX-010). This is the change doc's RH5412 case `class /* c */ C⏎{⏎}`, which is offered on `main`. Nothing pins it today.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase`: the join and the shared gap statement in `JoinedGapUtilities` | Must change (the four gap groups; the using gap is not joined across a directive while escalation 10 is open) |
| `PrecheckPhase`: FMT-UNSUP-017 rows for the type and namespace keywords | Must change |
| `PrecheckPhase`: FMT-UNSUP-004 and FMT-UNSUP-024 | Must stay (they already refuse a comment behind `using` and anything inside a `ref`/`scoped` type) |
| `ListElementInteriorJoinRewriter` (FMT-BREAK-015) | Must stay. Its `IsOwnedGap` already leaves every `JoinedGap` other than `None`/`ParameterModifier` to the continuation join, so `(ref⏎int () => …, 1)` changes owner, not output |
| `HorizontalSpacingPhase` | Not involved. `ref(int, int)` keeps FMT-SPACE-024's kept gap (see *Internal choices*) |
| `IndentationPhase` (FMT-INDENT-034) | Not involved in code. It stops being reached for these lines; only its spec list changed |
| Code fixes (RH5412–RH5418, RH5110, RH7101, RH5417, RH5401, RH5419) | Not involved in code; their results change through the formatter (B4, B5) |
| Analyzers | Not involved. No layout rule reports a type keyword, `using`, or `ref` split from what follows, so FC-013 does not arise; the joins are formatter-only (P11) |
| Rule pages | Not involved |
| CLI | Not involved in code. Exit code 2 and the reason line come through the existing unsupported path |
| `Reihitsu.Core` | Not involved |
| Tests | Must change: the new requirements, the B1–B5 cells, and the stale test named under #2118 |

### Refuse option

The refuse option is to leave every gap as written (option B of each question). That is `main`'s output, at zero cost.

The requested change costs:
- four new gap groups in one shared dispatch;
- two new precheck rows with two reasons;
- one guard arm that already exists (`WouldJoinAcrossUnjoinableTrivia`) for the using gap's directive, or a third declared row if escalation 10 is answered A.

No new type and no new mechanism. The input class is rare: no corpus hit, and every case is a rare shape that the lead decided (decisions 1, 2, 6, 8). The argument for the change rather than refusal is `sdd/policy.md`, *Formatter completeness*: the formatter decides each gap instead of keeping the author's break. The cost is small and has no special-case growth beyond the declared rows. I see no reason to refuse.

Declaring a shape unsupported: the type and namespace rows are declared by answer 1a. The ref/scoped gaps are already declared (FMT-UNSUP-024). The using gap's directive is already escalation 10 (`02-spec-author.md`, Q1), so I raise no new escalation 10.

A narrower option exists: join only the issue's three cases, without the neighbours. Decision 2 already rejected it as a rare-shape choice, and the narrower set would leave `record class⏎R` and `ref readonly⏎int` split next to joined siblings. I do not recommend it.

Before suggesting any guard, I searched `src/Reihitsu.Core` with `rg`. The only helper for the using-directive gap is `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, which `LineBreakTriviaUtilities` already wraps.

### Output questions

**1 · Formatter · the destructor's `~` and its name (rare shape, the lead's)**

The spec and the change doc both say these gaps are "the last gaps of a head that no requirement owned". FMT-BREAK-066's *Why* says it, and so does the change doc's *Why*: "The formatter already joined every other gap of a declaration's head". Decision 2 calls its list complete. A destructor's head still has an unowned gap.

Input (`/tmp/sk/p2/head.cs`, compiles):
```csharp
class C
{
    ~
        C()
    {
    }
}
```

Before (`main`): unchanged; `scripts/format.sh` leaves `~⏎        C()` as written.

After, A: `~C()`, joined like the other head gaps. A comment between `~` and `C` would then need its own decision: a further escalation 10, or a guard.

After, B (recommended): unchanged, kept out of this run. FMT-BREAK-066's *Why* and the change doc's *Why* then drop the claim that these were the last unowned head gaps. The neighbours `void M⏎<T>()` and `extension⏎<TA>(…)` are also still split on `main`; the first follows the spec's "the gap behind a type's name belongs to the name".

Why B: joining it would open a new comment question for a shape nobody writes; correcting the claim costs one sentence. Filter facts: no damage, since the break is kept; no corpus hit (`rg -P '^\s*~\s*$'` over `src/` and Scruffy: 0 hits).

### Internal choices

- **`ref⏎(int, int)` against thoenissen/Reihitsu#1550.** Decision 6 joins it to `ref(int, int)`. #1550 (`agent-filed`, open, milestone 1.9.0) asks this same "wrapped `ref`" question as its second part. Its text recommends keeping the wrap if its spacing question is answered A, because "the join would write `ref(int, int)`, which the author did not write". That text is a proposal, not an answer, so decision 6 stands. The output is consistent under either later spacing answer, since the join writes the minimal separator and FMT-SPACE-024 decides the space. I recommend keeping decision 6. The issue manager should note on #1550, at publishing time, that its wrapped-`ref` part is delivered, so a later run does not decide it again (see *Follow-up candidates*).
- **Join scope against refusal scope for the `ref`/`scoped` gaps.** The join covers "wherever the type stands". The refusal (FMT-UNSUP-024) covers only an owner's type. They coincide for every input a caller passes (see *Mechanism and candidates*). I recommend keeping the spec author's choice, and that the requirement or its tests state the fact, so the next reader does not take it for a gap.

### Issue goals

- The claim "a comment or directive in a gap stays kept under FMT-BREAK-001" is replaced by answer 1a for the type and namespace gaps. For the using gap's directive it waits on the open escalation 10. Answered, so no further visible change is in question here.
- The claim that these are the only head gaps still split is dropped; see Output question 1. It changes no visible output unless the lead picks A.
- The issue says case 1 was not measured. That item is stale: the lead's intake measured it, and so did I (*Premise*).

### Architecture findings

_None._ The scope difference between the join and FMT-UNSUP-024 is not reached by any caller (*Mechanism and candidates*).

### Follow-up candidates

- **Formatter · `~⏎C()` keeps its line break.** This applies only if the lead takes B on Output question 1. Facts: no damage; no corpus hit. That makes it a rare shape, so it goes to the deferred register.
- **Issue text · thoenissen/Reihitsu#1550.** Add a note that the join part of its "Wrapped `ref`" section is delivered by this run, as `ref(int, int)` under today's FMT-SPACE-024, and that the spacing question stays open. This is about the issue's text, not code behavior.

## thoenissen/Reihitsu#2118

### Premise

The premise is real. Whole-document formatting reaches it. So do RH5302's fix (it formats the `&&`/`||` chain that holds the `is` pattern) and RH5306's fix (it formats the `ListPatternSyntax`, whose span includes the designation; see below).

- The issue's input (`/tmp/sk/p1/issue2118.cs`) is unchanged by `scripts/format.sh` on this tree.
- `scripts/apply-fix.sh --diagnostics-only RH5306 /tmp/sk/rh5306` reports `a.cs(10,18)-(12,14): RH5306` on `if (a is [1,⏎2]⏎k)`. The span ends behind the designation `k`. `[1, 2]⏎l` written on one line is not reported. So the pattern node that the fix formats holds the gap, and the precheck (FMT-UNSUP-003) and the join see the same tokens.
- Corpus: no file holds a designation on the line after a pattern's `}`/`]`/`)`, or a comment in that gap. Designations behind one-line recursive patterns are common, and they are unaffected.

### Mechanism and candidates

_N/A._ This is a behavior change.

Dispatch: a designation (`SingleVariableDesignationSyntax`, or `DiscardDesignationSyntax` for `_`) whose parent is `RecursivePatternSyntax` or `ListPatternSyntax`. A `ParenthesizedVariableDesignationSyntax` stands only behind `var`.

The other side, handled by FMT-BREAK-056:
- the designation of a `DeclarationPatternSyntax`;
- the designation of a `VarPatternSyntax`;
- a declaration pattern whose array type ends in `]` (`o is int[]⏎x`), which must not be read as a list pattern.

Parents of the pattern: `IsPatternExpressionSyntax`, `CasePatternSwitchLabelSyntax`, `SwitchExpressionArmSyntax`, `SubpatternSyntax` of a property or positional clause, a list-pattern element, `SlicePatternSyntax`, `ParenthesizedPatternSyntax`, `BinaryPatternSyntax`, and an argument.

### Breaking inputs

Failure classes: FC-003, FC-004, FC-019, FC-020, FC-021, FC-010, FC-017, FC-027, FC-012, FC-038, FC-039, FC-040, FC-041.

**P1 · Parents and nesting.** Input `/tmp/sk/p1/pat_axes.cs`, which compiles:

```csharp
class C
{
    record R(int X, int Y)
    {
        public object P => null;
    }

    void M(object o, int[] a, R n, (int, int) p2)
    {
        if (o is { }
            _)
        {
        }

        if (n is { P: { }
            x })
        {
        }

        if (a is [{ }
            y, ..])
        {
        }

        if (o is ({ }
            z))
        {
        }

        if (o is { }
            w and not null)
        {
        }

        if (p2 is (1, 2)
            t)
        {
        }

        if (o is R(1, 2) { X: 1 }
            u)
        {
        }

        if (a is [1, .. []
            v])
        {
        }

        switch (o)
        {
            case { }
                c when c != null:
                break;
        }

        var k = o switch
                {
                    { }
                        s when s != null => 1,
                    _ => 0,
                };
    }
}
```

Today (`scripts/format.sh`):
- every designation stays on a continuation line;
- every enclosing pattern that holds the line break is exploded by FMT-BREAK-022, for example `n is⏎{⏎P: { }⏎x⏎}`;
- the case label becomes `case { }⏎    c⏎    when c != null:`.

After the change, a fixed point that compiles (`/tmp/sk/p6/j.cs`):

```csharp
class C
{
    record R(int X, int Y)
    {
        public object P => null;
    }

    void M(object o, int[] a, R n, (int, int) p2)
    {
        if (o is { } _)
        {
        }

        if (n is
              {
                  P: { } x
              })
        {
        }

        if (a is [
                     { } y,
                     ..
                 ])
        {
        }

        if (o is
              (
                  { } z
              ))
        {
        }

        if (o is { } w and not null)
        {
        }

        if (p2 is (1, 2) t)
        {
        }

        if (o is R(1, 2) { X: 1 } u)
        {
        }

        if (a is [
                     1,
                     .. [] v
                 ])
        {
        }

        switch (o)
        {
            case { } c when c != null:
                break;
        }

        var k = o switch
                {
                    { } s when s != null => 1,
                    _ => 0,
                };
    }
}
```

Three things in this input are not in the spec's examples, and none is pinned by an existing test:

1. A discard designation `_`.
2. Nested patterns. A removed line break *inside an enclosing* property, list, or parenthesized pattern still explodes that enclosing pattern. FMT-BREAK-063 states this: "It counts" for every construct FMT-BREAK-022 decides. So `{ P: { }⏎x }` becomes the exploded form with `P: { } x`, not `{ P: { } x }` on one line. FMT-BREAK-067's third condition speaks only of the pattern that declares the designation. The test implementer should pin the enclosing case, so that nobody reads that condition as covering it.
3. A case label with a `when`; see Output question 1.

**P2 · Trivia in a gap.** Gap: behind `}` of a property clause, `)` of a positional clause, `]` of a list pattern, and in front of a discard `_`. Trivia: `/* */`, `/** */`, own-line `///` in both documentation modes (FC-040), `#if`…`#endif`, `#pragma`, `#region`. Line: one line; own line; end-of-line `//`.

Every cell is refused with `a comment or directive in front of the designation of a pattern`. Add one nested cell (FC-039): `n is { P: { } /* c */ x }`. Two other-side cells stay supported: behind the designation (`{ } r // c`), and inside the clause (`{ /* c */ } r`), which FMT-UNSUP-017's other-side example covers. No existing test refuses this gap. The FMT-UNSUP-017 tests cover only the declaration pattern's designation.

**P3 · FC-038.** I looked for a phase that could carry a comment into the gap in front of a designation, because then the formatter would refuse its own output. I found none:

- FMT-BREAK-022 places the `}`, `]`, or `)` on its own line, and leaves a comment in the trailing trivia of the last element;
- trailing-comma insertion puts the comma in front of that comment.

The auditor should check one cell: `o is { X: 1,⏎Y: 2 /* c */ } r` must format without being refused.

**P4 · Existing test to update (coverage first).** `DeclarationTypeNameJoinTests.SpecExampleOnlyTheFirstDeclaratorJoinsAndADesignationBehindAPatternStays` asserts the old `if (o is { }⏎    r)`. It is the example the spec author removed from FMT-BREAK-056, so it changes rather than a new test being added.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` join, and the gap statement shared with the precheck | Must change |
| `PrecheckPhase` FMT-UNSUP-017 pattern-designation row | Must change |
| `SwitchCaseWhenLineBreakRewriter` (FMT-BREAK-028) | Must stay. It runs after `ContinuationJoinRewriter` (`LineBreakPhase` rewriter order, lines 48 and 59) and judges `pattern.ToString()`, designation included, so it decides on the joined line |
| FMT-BREAK-022 pattern layout | Must stay; see P1, item 2 |
| `HorizontalSpacingPhase` (`DeclaredNameSpacingRule`, FMT-SPACE-021) | Must stay |
| Code fixes RH5302, RH5306 | Not involved in code; results change through the formatter (change doc) |
| Analyzers (RH5306) | Not involved. Its span already includes the designation, and the joined output is analyzer-clean |
| Rule pages, CLI, `Reihitsu.Core` | Not involved |

### Refuse option

The refuse option is to keep the designation on its continuation line, which is `main`'s output, at zero cost. The change adds one gap kind and one precheck row; nothing else. The class is rare (no corpus hit). Declaring the comment unsupported is already answered (2a). There is no simpler option: a guard instead of the row was the alternative the maintainer rejected. Proceed.

### Output questions

**1 · Formatter · a `when` guard behind a designation joined onto a `case` pattern (rare shape, the lead's)**

FMT-BREAK-028 keeps a `when` on the label's line when "the pattern before it is on one line". It does not say whether a line break that a join removes counts, and FMT-BREAK-063 does not name this construct. The two readings give different output.

Input:
```csharp
switch (o)
{
    case { }
        c when c != null:
        break;
}
```

Before (`main`):
```csharp
switch (o)
{
    case { }
        c
        when c != null:
        break;
}
```

After, A (recommended):
```csharp
switch (o)
{
    case { } c when c != null:
        break;
}
```
This is what the current rewriter order gives.

After, B: the pattern is judged as written.
```csharp
switch (o)
{
    case { } c
        when c != null:
        break;
}
```

Why A: `main` already gives A for FMT-BREAK-056's `case int⏎i when i > 0:`, which becomes `case int i when i > 0:` (measured, `/tmp/sk/p3/w.cs`). B would treat two joins of the same label differently. Filter facts: no damage; no corpus hit.

If A, the spec author adds a sentence to FMT-BREAK-028 or FMT-BREAK-067, and the test implementer pins both `case int⏎i when` (no existing test, as far as I found: `CaseWhenClauseLayoutTests` has no join case) and `case { }⏎c when`.

### Internal choices

_None._

### Issue goals

_None to change._ The single goal ("join the designation") holds. The issue's "not re-measured" note is stale; it was measured at intake and here.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- Corpus search: this repository's `src/` and a shallow clone of `thoenissen/Scruffy` (`/tmp/sk/corpus/scruffy`, deleted after the run). No hit for any shape the run joins or declares. That covers a comment on the same line as a type or namespace keyword and its name, and a comment behind a pattern's closing token.
- Spec examples spot-checked: FMT-BREAK-066 (second example's output) and FMT-BREAK-067 (first example's output) are fixed points of `scripts/format.sh` under two runs.
- Amendments I ask the lead to route to the spec author before tests:
  1. Correct the "last head gaps" claim in FMT-BREAK-066's *Why* and the change doc's *Why* (#2117, Output question 1).
  2. Add RH5401 and RH5419 (withheld, then offered) to the change doc's *Code-fix results* (#2117, B4).
  3. Write the answer to #2118 Output question 1 into FMT-BREAK-028 or FMT-BREAK-067.
