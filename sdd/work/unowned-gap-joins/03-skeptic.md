Role: skeptic
Commit: 545b2ea
Verdict: #1927: output question; #1905: proceed; #1875: proceed; #1876: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the change doc `sdd/changes/2026-12/unowned-gap-joins.md`, the spec diff against `origin/main`, and the four issues, which I read with `gh api`. The branch holds no production change (`git diff origin/main --stat -- src tests` is empty), so every "today" output below is `main`'s output. Fixtures are in `/tmp/sk/*`; the inputs are copied to `/tmp/sk/*.orig.cs`.

## thoenissen/Reihitsu#1927

### Premise

The premise is real, and whole-document formatting (the CLI) reaches every gap. `scripts/format.sh /tmp/sk/b` on `/tmp/sk/all.orig.cs` keeps each of the issue's gaps as a continuation line. This is today's output, stable on a second pass:

```csharp
        foreach (var x
            in xs)
        ...
        var q = from x in
            arr
                join b in brr on x
                    equals b
                select x;
        var k = o is >
            1;
        var n = -
            a;

        i
            ++;
        ...
            return
                ;
```

`return⏎i;` is already joined (FMT-BREAK-041). The issue's own Before is outdated, as the coordinator note says: the lines now sit at the continuation column, not at the statement's column. The change doc's Befores come from `main`, so this needs nothing further.

### Mechanism and candidates

_N/A_ (behavior change). The candidate set comes from the dispatch, which is the Roslyn node that owns each gap's tokens. `JoinedGapUtilities.GetGap` (`src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs`) is the one table that the precheck and the joins read.

- `foreach`'s `in`: `ForEachStatementSyntax` and `ForEachVariableStatementSyntax` (deconstruction), both through `CommonForEachStatementSyntax.InKeyword`. `await foreach` is included.
- Query keywords: `FromClauseSyntax`, `JoinClauseSyntax`, `JoinIntoClauseSyntax`, `LetClauseSyntax`, `WhereClauseSyntax`, `OrderByClauseSyntax` with `OrderingSyntax` (`ascending` and `descending`), `SelectClauseSyntax`, `GroupClauseSyntax`, and `QueryContinuationSyntax`. The tokens `in` and `into` also occur outside queries (a `foreach`, a parameter modifier, variance), so the keyword has to be identified by its parent node, not by its token kind (FC-002).
- Relational pattern: `RelationalPatternSyntax`. The same token kinds `<`, `<=`, `>`, `>=` also appear in binary expressions and type argument lists.
- Prefix operator: `PrefixUnaryExpressionSyntax` with the kinds `UnaryPlus`, `UnaryMinus`, `LogicalNot`, `BitwiseNot`, `PreIncrement`, `PreDecrement`, `Index` (`^`), `AddressOf`, and `PointerIndirection`. The same token kinds have other roles too: binary `-`, `*`, `&`, `^`; the pointer type `int*`; postfix `++`/`--`; and the null-forgiving `!`.
- Statement `;`: the `SemicolonToken` of `ExpressionStatement`, `LocalDeclarationStatement` (`using`/`await using` included), `Return`, `Throw`, `Break`, `Continue`, `Goto` (`goto case` and `goto default` too), `Yield` (return/break), `Do`, and `LocalFunctionStatement` with an expression body. Each of these can stand inside a `GlobalStatement` (top level), a block, a switch section, a labeled statement, or the embedded statement of `if`/`while`/`for`/`foreach`/`lock`/`using`/`fixed`. `EmptyStatement` is excluded.
- Expression body `;` (refusal only): the `SemicolonToken` of a `BaseMethodDeclarationSyntax`, `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, or `AccessorDeclarationSyntax` that has an `ArrowExpressionClauseSyntax`.

### Breaking inputs

Failure classes that reach the change:

| ID | Where it applies |
|---|---|
| FC-002 | "Innermost" clause and "keyword of the clause" must be checked by parent identity |
| FC-003 | Both sides of each boundary below |
| FC-004, FC-005, FC-019, FC-020, FC-021 | Trivia in every new gap |
| FC-010, FC-017 | LF/CRLF and a second pass |
| FC-012 | A join against the list layout that runs after it (FMT-BREAK-012/022) |
| FC-015, FC-042 | Gaps that `ListElementInteriorJoinRewriter` and `GenericConstraintLineBreakRewriter` join today now have a new owner. A comment-refusal guard that only served these gaps can survive in the new owner |
| FC-016, FC-026 | The sibling token roles above, and several identical tokens (`- -a`, `i++ + ++i`) |
| FC-027 | Parents, nesting, multi-line forms |
| FC-028 | `FormatNode` against `FormatNodeInDocumentAsync` |
| FC-038 | A phase that writes a comment or directive into a new gap. The expression-body conversion does this today; that is question 10 and question 13 below |
| FC-039 | Nested occurrences: a lambda body, an initializer value, a nested query, a local function |
| FC-040 | `///` and `/** */` in front of a `;`, in both documentation modes |
| FC-041 | A node-level input that holds only the token in front of a gap, for example an expression without its statement's `;` |

FC-013 was checked with no conflict:

- RH6017 to RH6020 and RH6022 report spaces only, never line breaks, and RH6018 skips `- -a` (`UnaryOperatorSpacingUtilities.WouldGlueIntoDifferentOperator`). RH6022 registers `ImplicitArrayCreationExpression` only, so `stackalloc []` is not reported.
- RH5113 covers member declarations only (`FieldDeclaration`, `EventFieldDeclaration`, `DelegateDeclaration`, `PropertyDeclaration`), so it does not report a statement's `;`.

**Matrix *Trivia in a gap*.** This applies to every new gap of this issue: in front of a `foreach`'s `in`, next to each query keyword (both sides), behind a relational operator, behind each prefix operator, in front of a statement's `;`, and, for the refusal only, in front of an expression body's `;`. For each gap the cells are:

| Trivia | Line | Draft outcome |
|---|---|---|
| none | — | joined, also across blank lines |
| `/* */` | same line, own line | refused |
| `/** */` | same line, own line | refused, in both documentation modes (FC-040) |
| `#if`/`#endif` holding disabled text (symbol undefined) and holding active code (symbol defined) | — | refused in both builds; for a statement's `;`, see question 12 |
| `#pragma` | — | refused; for a statement's `;`, see question 12 |
| end-of-line `//` on the joined line | — | refused |

Each refused cell also checks the trivia on both sides: in the trailing trivia of the token in front, and in the leading trivia of the token behind. Existing tests: none found for the new gaps. FMT-BREAK-041's existing gaps are pinned in `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedJoinedGapCommentTests.cs`.

**Matrix *Parents of the handled node*.** These cells come from the dispatch, not from the examples:

- Each family as a statement, in an equals-value clause, behind `return`/`yield return`, as an argument (inside a list element, where FMT-BREAK-015 used to own the prefix-operator gap), in an attribute argument, an initializer, a lambda expression body, an interpolation hole, a switch-expression arm, and at the top level.
- Nesting: `-⏎-a`, `!⏎!b`, a nested query inside a `where` clause, `o is >⏎1 or <⏎9`.
- Form: one line, and a multi-line operand (`!⏎(a &&⏎b)`, `in⏎new[]⏎{ … }`).

Existing pins: `ListElementInteriorJoinTests.PrefixUnaryOperatorsAreNotMergedByTheJoin` pins the list-element prefix join, which keeps its output. No pins found for the other cells.

**Boundaries the test implementer must cover on both sides (FC-003, FC-016).** Each is my reading of the draft. "none found" means no existing test.

- Query, nested: in `where (from y in ys⏎select y).Any()`, the gap between the nested query's clauses stays, because the innermost clause holding both tokens is the outer `where` clause, and `select` is not its keyword. In the same nested query, `from⏎y` joins. None found.
- Query, the `into` of a continuation: `group y by y⏎into z` stays, because it lies between clauses. Compare `join … equals b⏎into g`, which joins (question 11). None found.
- Query, range variable: `from int⏎y` stays and `from⏎int y` joins. In the example.
- Prefix operator against other roles of the same token: `*⏎p = 1;` joins, while `int⏎* p` (pointer type, follow-up candidate 5 in `00-lead.md`) and `a⏎* b` (binary) do not. `&⏎x` joins and `a⏎& b` does not. `^⏎1` (index) joins and `a⏎^ b` does not. None found.
- Prefix operator, token merging (FMT-BREAK-031): `-⏎-a` gives `- -a`, `+⏎+a` gives `+ +a`, `-⏎--a` gives `- --a`, and `+⏎++a` gives `+ ++a`. Only the first is in the example.
- Relational pattern: `o is >⏎1` joins, and `x >⏎1` (a binary expression) does not. FMT-BREAK-017 decides the latter. None found.
- Relational pattern in a property pattern `{ Length: >⏎0 }` and in a list pattern `[>⏎1, ..]`. None found.
- Statement `;` against an empty statement: `while (x)⏎;`, `if (b)⏎;`, `for (;;)⏎;`, `foreach (…)⏎;`, `lock (o)⏎;`, and `L:⏎;` keep their `;` on its own line, because the `;` is an empty statement. `do { } while (x)⏎;` joins. Only the block-level `;` and the `do` case are in the examples.
- Statement `;` after a block-bodied lambda or an initializer: `Action a = () =>⏎{⏎}⏎;` and `var o = new C⏎{⏎}⏎;` become `};`. None found.
- Statement `;` at the top level (a `GlobalStatement`) and inside a switch section. None found.
- Statement `;` of a local function with an expression body whose conversion `BlocksRewrite` refuses. None found.
- Member `;` stays (outside 5B): `abstract void M()⏎;` and `record R(int X)⏎;`. Observed kept today in `/tmp/sk/h`; see the follow-up candidates.
- FC-041: a node-level target that is the expression `M() /* c */` without its `;` is not refused. None found.

**Existing tests whose input the draft now refuses or whose output it changes.** These are in addition to the ones `02-spec-author.md` lists. I found them with `rg`, the list is not exhaustive, and I did not run them. Coverage-first applies: each is updated, not duplicated.

- `ContinuationLineIndentationTests.SemicolonBehindAConditionalGroupIsAContinuationLine` (FMT-INDENT-034, about line 571): `return 42⏎#if DEBUG⏎+ 1⏎#endif⏎;`. Refused under question 12 A.
- `ExpressionBodyDirectiveGuardTests.MethodWithBalancedConditionalAfterExpressionIsStillConverted` (about line 107), `StructuralTransformRequirementTests.ExpressionBodyWhoseConversionWouldSplitAConditionalGroupIsKept` (about line 713), and `RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests.VerifyExpressionBodyWithBalancedGroupBeforeSemicolonIsFixed` (about line 293). Each has a group that closes in front of an expression body's `;`, so questions 10, 12, and 13 decide them.
- `UnsupportedLinkOperatorCommentTests.CommentNextToATokenThatIsNoLinkOperatorIsSupported`: the rows "Behind a logical negation" (`Use(! /* c */ b);`) and "Behind an alias qualifier" (`global:: /* c */ System.String.Empty`) assert *supported*. FMT-UNSUP-017 now refuses both. FMT-UNSUP-015's text still holds, because they are not *its* shape.
- `ArgumentContinuationLineAlignmentTests.TupleElementInteriorLineHeldByLineCommentIsAlignedWithTheElement` (`(- // keep`, about line 95): refused now.
- `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.FixIsNotOfferedAcrossDirectiveAndDisabledText` (`return !⏎#if FEATURE`): the outcome is still no fix, but the cause is now the precheck.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase`: `ContinuationJoinRewriter` with `JoinedGapUtilities.GetGap` | Must change (new gaps) |
| `PrecheckPhase`: rows read from `JoinedGapUtilities.GetGap` | Must change (new rows and reasons) |
| `ListElementInteriorJoinRewriter.IsOwnedGap` / `CanJoin` | Must change: the gaps of FMT-BREAK-049/050 (and 052/053/054) inside a list element pass to their owners, as FMT-BREAK-041's do |
| `StructuralTransformPhase` expression-body conversion, `ExpressionBodyRewriteUtilities.BlocksRewrite` (`Reihitsu.Core`) | Must stay under question 10 A, A', or B for directives. Changes only under question 10 B (a check in `BlocksRewrite`) |
| Analyzers RH3202, RH3203, RH3205 to RH3208 (SHARED-BODY-001) | Must stay (A/A'). Their reporting changes only under question 10 B |
| RH5113, RH6017 to RH6020 | Must stay; checked, no conflict |
| Code fixes | No code change. Their results change through the formatter, and fixes are withheld where the formatted node holds a refused gap (SHARED-FIX-010) |
| `IndentationPhase` (`ContinuationLineContributor`, FMT-INDENT-034) | Must stay. Under question 12 B it keeps placing a statement's `;` behind a conditional group |
| Rule pages | Not involved |
| CLI | Not involved in code. The reason texts are visible; see *Internal choices* |
| Tests | New tests for FMT-BREAK-048 to 051, updated existing tests (list above) |

### Refuse option

- **Leave each gap as written.** This is today's output, a stable continuation line, and costs 0 production lines. The requested change costs about one `GetGap` row per family, plus one small predicate for "the innermost query clause holding both tokens", plus one precheck reason per row. No new type and no new mechanism: the joins and the refusals read the existing table. The input class is rare: a `;` or an operand alone on its line is seldom written. The maintainer already rejected this option for every family (answers 1A to 5B), so it is not open.
- **Declare a shape unsupported.** This is already decided (9A). The draft's reach is wider than the shown example in one place that people do write, the conditional tail of a statement (question 12). It also refuses a gap that deletes nothing, a comment in front of the `;` of a property, an indexer, or an accessor (question 13). `sdd/policy.md`, *Special cases do not grow the source*, says: "A shape that deletes nothing is not declared."
- **Simpler option for question 12 B.** The join of a statement's `;` refuses across a directive with the existing `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`. Two joins that the change doc keeps already call it: `DeclarationSemicolonLineBreakRewriter` (FMT-BREAK-009) and `GenericConstraintLineBreakRewriter`. That is one call, not a new guard.

### Output questions

**12 · Formatter · a conditional group or a `#pragma` pair that ends in front of a statement's `;`**

Answer 9A refuses "a directive or disabled text" in front of a statement's `;`. The example asked in question 9 showed only `return // c6⏎;`. People write a conditional tail of a fluent call the way shown below, because the `;` must stand outside the group so that both builds compile. Today the formatter supports it, and the spec states it on purpose: FMT-INDENT-034 names "a `;` behind a conditional group", and a test pins it (`SemicolonBehindAConditionalGroupIsAContinuationLine`). The draft drops it from FMT-INDENT-034 and refuses it. The change doc's statement section shows no such case.

Input (`/tmp/sk/chain.orig.cs`, first part; it compiles):
```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder()
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

Before (`main`, `scripts/format.sh /tmp/sk/a`, stable on a second pass):
```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b.Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder().Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

After, A (as drafted): the input unchanged.
- The CLI reports `error: <file>(9,1): unsupported syntax: a comment or directive in front of the ; of a statement. The file was left unchanged.` and exits with code 2. Where `DEBUG` is defined, the location is (11,1), the `#endif`.
- The same holds for a `#pragma warning disable`/`restore` pair around a link, which is formatted on `main` (`/tmp/sk/pr.orig.cs`).
- Every code fix whose formatted node holds such a statement is no longer offered there. For example, RH3202 on the same chain written as an expression-bodied method (`=> b⏎.Append(1)⏎#if DEBUG⏎.Append(2)⏎#endif⏎;`) is offered on `main` (`scripts/apply-fix.sh RH3202 /tmp/sk/e`: "2 fixed") and would be withheld together with question 10.
- Declared in this work.

After, B (recommended): as Before. A directive or disabled text in front of a statement's `;` stays supported, and the `;` stays on its own line below the group, as today. A comment there stays refused in both options (`return x /* c */;`, `M() // c⏎;`). A group inside the expression, closed in front of a later token (`42⏎#if X⏎+ 1⏎#endif⏎+ 0;`), is formatted in both options.

Why B: a conditional group or a `#pragma` pair that ends a statement has to close in front of the `;` both builds share. It is the one way to write a conditional tail without repeating the statement, and refusing it refuses whole files of common configuration code to save one check in one join.

Special cases option A deletes: the check for a directive in the new join of a statement's `;`. The expression-body conversion keeps its handling of conditional groups in both options, because that handling also serves groups the conversion would split.

Lead notes:
- Under B, question 10 loses its directive half. A directive in front of an expression body's `;` then travels into the created statement as on `main` (FMT-STRUCT-007 unchanged), and question 10 is only about a comment there. Ask 10, 12, and 13 together.
- B touches FMT-UNSUP-017 (the statement-`;` row becomes comments only, and the "These gaps only" list gains the directive case), FMT-BREAK-051 (a directive keeps the line break, FMT-BREAK-001), FMT-INDENT-034 (restore "a `;` behind a conditional group" for statements), FMT-STRUCT-007, and SHARED-BODY-001.
- There is precedent for refusing comments but not directives: FMT-UNSUP-004.

**13 · Formatter · a comment in front of the `;` of an expression-bodied property, indexer, or accessor (amends question 10)**

Question 10 A refuses a comment, a directive, or disabled text in front of the `;` of *every* expression body. It covers properties, indexers, and accessors, whose body the formatter keeps (FMT-STRUCT-008) and never turns into a statement. No phase joins that gap either: `int P => 1⏎;` keeps its line break on `main` (`/tmp/sk/p.orig.cs`), as RH5113-001 decides ("may wrap onto its own line"). So for these members the refusal deletes no special case. The members the conversion turns into a block (methods, constructors, finalizers, operators, conversion operators) are what make question 10 necessary. A local function is already covered by answer 9A's statement row.

Input (`/tmp/sk/q.orig.cs`; it compiles):
```csharp
class C
{
    private int _v;

    int P => 1 /* c */;

    int this[int i] => i /* c */;

    int Q
    {
        get => _v /* c */;
        set => _v = value /* c */;
    }
}
```

Before (`main`): formatted, with no change.

After, A (question 10 A as drafted): the input unchanged.
- The CLI reports `error: <file>(5,16): unsupported syntax: a comment or directive in front of the ; of an expression body. The file was left unchanged.` and exits with code 2.
- Every code fix whose formatted node holds such a member is no longer offered there.
- Declared in this work.

After, A' (recommended): as Before. The refusal of question 10 covers only the members the formatter converts into a block. For `int M() => 1 /* c */;`, A' gives the same result as A.

After, B (question 10 B): as Before, and the members the formatter converts keep their expression body too.

Why A': these members keep their expression body, so a comment in front of their `;` never reaches a statement, and refusing it only refuses files.

Special cases option A deletes beyond A': none.

### Internal choices

- **Reason texts.** The draft's ten reason texts for the CLI (the change doc's table) differ from the one illustrative text question 9 showed for a name (`between the parts of a qualified name` there, `next to the . or :: of a name` in the draft). CLI messages are a visible surface. Recommendation: list the table in the next batch as a one-line confirmation. The texts follow the pattern of the existing FMT-UNSUP-017 rows.
- **Query predicate.** "Keyword of the innermost clause" can be read by token kind or by token parent. The two readings differ only in nested queries and in `in`/`into` outside queries, and the draft's wording ("a keyword of the innermost query clause that holds both") already means the parent. Recommendation: the parent reading; the nested-query cells above pin it.

### Issue goals

- "Decide per gap; Option A, refuse a comment or directive there": answered (1A to 5B, 9A). 5B widens the issue's `return⏎;`/`throw⏎;` to every statement, which the maintainer chose. The refusal's boundary at the conditional tail is question 12.
- "Observed behavior was not re-run": I re-ran it (Premise). The issue's Before is stale and the change doc uses `main`'s output. No visible effect.

### Architecture findings

_None._ `JoinedGapUtilities.GetGap` is already the one statement of the joined gaps, which the precheck and the joins read. Today the prefix-operator gap inside a list element is joined by `ListElementInteriorJoinRewriter` as one of the generic "every wrap inside an element" joins. That is not a second owner of a decision about prefix operators, and the draft hands the gap to FMT-BREAK-050 the same way FMT-BREAK-041's gaps already are.

### Follow-up candidates

1. **The `;` of a member or a directive on a line of its own** (outside answer 5B, which covers statements). Observed with `scripts/format.sh /tmp/sk/h` on `/tmp/sk/m.orig.cs` (it compiles): `using System⏎;`, `public abstract void M()⏎;`, and `record R(int X)⏎;` are kept as written, with the `;` on a continuation line. `get⏎;` is joined today. Options: A, join each `;` onto its declaration's line, as FMT-BREAK-009 does for fields and delegates (recommended: a `;` alone reads as an empty statement); B, keep.
2. **New-rule candidates (P11).** No analyzer reports any of the new joins. The nearest siblings are RH5113 (a member's `;` on its own line), whose sibling for statements would be "a statement's `;` must stay on the statement's line", and RH5116 (null-forgiving `!` on the expression's line), whose sibling would be a postfix `++`/`--`. The lead decides whether to file them.

## thoenissen/Reihitsu#1905

### Premise

The premise is real, and whole-document formatting reaches it. In `/tmp/sk/all.orig.cs`, `using static System.⏎Math;` stays split, and `System.⏎String P { get; set; }` stays split. In addition, its accessor list is broken over four lines (`P⏎{⏎get;⏎set;⏎}`), because the declaration spans two lines. That is a second visible effect of the same line break, and FMT-BREAK-052 removes it. The issue's Befores (column 1, member column) are outdated: the lines now sit at the continuation column.

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: `QualifiedNameSyntax` (`.`), `AliasQualifiedNameSyntax` (`::`), and `ExplicitInterfaceSpecifierSyntax` (its trailing `.`). The `.` of `MemberAccessExpressionSyntax` and `MemberBindingExpressionSyntax` is a chain link, not a name separator. So the same text gets two layouts depending on how the tree parses it: `o is A⏎.B b` is a declaration pattern with a `QualifiedName`, while `case A⏎.B:` is normally a constant pattern with a `MemberAccess` and keeps the chain layout. The tests must use the parse they name.

### Breaking inputs

Classes: as under thoenissen/Reihitsu#1927, plus FC-015. `GenericConstraintLineBreakRewriter.JoinUnstructuredWraps` joins every wrap inside a constraint, so name gaps in a constraint have two joiners unless one skips them. The output is the same, but the spec names one owner (FMT-BREAK-037 now defers to FMT-BREAK-052).

- **Trivia in a gap:** on both sides of `.` and `::`, the cells as listed for thoenissen/Reihitsu#1927. Directive cells: `using X = System.⏎#if NET⏎Text;⏎#else⏎IO;⏎#endif` (in the draft's example).
- **Parents:** a using directive (plain, static, alias), namespace (block and file-scoped), base list, constraint, attribute name, member type, return type, parameter type, local type (where FMT-UNSUP-004 gives the reason for a comment), pattern (declaration pattern and `is` type), cast, `typeof`, `default`, `sizeof`, object creation, array creation, type argument, and explicit interface specifier (method, property, event, indexer, operator), plus `void IFoo<int>⏎.M()`.
- **Nesting:** three or more parts (`System.⏎Collections.⏎Generic.List<int>`), and `global::` followed by `.`.

Existing pins that keep their output: `ListElementInteriorJoinTests.QualifiedTypeArgumentWrappedAfterDotIsJoined`, `ConstraintClauseLineBreakTests.WrappedQualifiedNameInsideConstraintJoins`, and `ConstraintClauseLineBreakTests.ClauseWithJoinedInnerWrapIsStillWrappedByCommaWrap`. Their requirement tags may need FMT-BREAK-052.

Existing tests whose input is now refused (found with `rg`, not exhaustive):

- `BaseListContinuationAlignmentTests` (`class B : System. // c`, `enum E : System. // c`, several methods)
- `MultiLineCommentGapSpacingTests.SpaceBehindMultiLineCommentAfterQualifiedNameDotIsRemovedAsBehindSingleLineComment`
- `MultiLineCommentGapSpacingTests.SpaceBehindMultiLineCommentInConstraintClauseIsRemovedAsBehindSingleLineComment`
- The `global:: /* c */` row named under thoenissen/Reihitsu#1927

### Surfaces

As under thoenissen/Reihitsu#1927, plus:

| Surface | Must change / must stay / not involved |
|---|---|
| `GenericConstraintLineBreakRewriter` | Must change or provably not double-own the name gaps (FC-015); its colon, `new()`, `class?`, and `<` joins stay |
| `BaseTypeListContributor` (FMT-INDENT-013) | Must stay (type argument lists) |
| `UsingDirectiveOrderingPhase` | Must stay. It orders the joined names (shown in the FMT-BREAK-052 example) |
| `NoSpaceSpacingRule` (no space around a name's `.`/`::`) | Must stay |

### Refuse option

Leave the names as written, which costs 0 lines. The maintainer rejected it (6A). The requested cost is `GetGap` rows for three node kinds and no new type. The comment cases are declared (9A); RH5044, RH5046, and RH5104 already report some of them as comment placements. The class is rare: a name split at its dot is seldom written. No simpler option.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

- Option A's "a gap that holds a comment keeps the split and needs a column rule": replaced by the maintainer's 9A (refuse), which changes the visible output for those inputs. Answered.
- "Not affected: parameter type, type argument, base list": these are now joined in every position (6A). Answered.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1875

### Premise

The premise is real: `i⏎++;` stays split today (Premise of thoenissen/Reihitsu#1927), and the issue's own observation shows `Baz(i⏎++, 2)` laid out one argument per line. Whole-document formatting and RH5102's fix reach it (change doc, `scripts/apply-fix.sh` run by the spec author).

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: `PostfixUnaryExpressionSyntax` with the kinds `PostIncrementExpression` and `PostDecrementExpression`. `SuppressNullableWarningExpression` (`!`) is FMT-BREAK-040's.

### Breaking inputs

Classes: as under thoenissen/Reihitsu#1927, and especially FC-012. The join has to happen before the list layout and FMT-BREAK-022's multi-line judgement, as FMT-BREAK-053 states.

- **Trivia in a gap:** the cells listed for thoenissen/Reihitsu#1927, in front of the operator.
- **Parents:** statement, argument (the list becomes one line), collection expression (keeps one element per line, as in the example), `for` incrementor, element access operand (`arr[⏎0]⏎++`), interpolation hole, and lambda body.
- **Nesting and identical tokens:** `i⏎++ + ++⏎j` (a postfix join next to a prefix join, FC-026).

Existing pins: none found for a postfix join. `ListElementInteriorJoinOwnershipTests` holds the list-element ownership table that FMT-BREAK-053 changes.

### Surfaces

As under thoenissen/Reihitsu#1927. RH5102's code is not involved; its result changes.

### Refuse option

Leave the line break as written, which costs 0 lines. The maintainer rejected it (7A). The requested cost is one `GetGap` row. Rare class. No simpler option.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

"No join across a comment (FMT-BREAK-001)": replaced by 9A's refusal, which the maintainer answered. No other change.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1876

### Premise

The premise is real for `new int⏎[3]` (kept today, Premise of thoenissen/Reihitsu#1927) and for `stackalloc⏎[]` (the spec author's run). `new⏎[]` is already joined (FMT-BREAK-041), as the coordinator note says.

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: `ArrayRankSpecifierSyntax` inside `ArrayTypeSyntax`; `StackAllocArrayCreationExpressionSyntax` and `ImplicitStackAllocArrayCreationExpressionSyntax` (`stackalloc` keyword). Other `[` tokens that are not this rule's: `ElementAccess`/`ElementBinding` (FMT-BREAK-040), `AttributeList`, `CollectionExpression`, `ListPattern`, `ImplicitElementAccess`, `BracketedParameterList`, and `FunctionPointerUnmanagedCallingConventionList`.

### Breaking inputs

Classes: as under thoenissen/Reihitsu#1927.

- **Trivia in a gap:** in front of each rank specifier's `[`, and behind `stackalloc`.
- **Parents:** array creation, `stackalloc` array creation, field, local (where FMT-UNSUP-004 gives the reason for a comment), parameter, return type, cast, `typeof`, `default`, pattern, and type argument.
- **Nesting:** a jagged array (`int[]⏎[]`), and an element type that is nullable (`int?⏎[]`, whose token in front is `?`).
- **Boundary:** `int[]⏎?` and `int⏎?` stay (follow-up candidate 5), and `[,⏎]` inside a specifier stays.
- **Spacing:** `stackalloc [] { 1 }` keeps today's space. RH6022 does not report it (checked: it registers only `ImplicitArrayCreationExpression`).

Existing pins:

- `AttachedPartLineStartTests.RequirementExampleKeepsBracketsThatStartNoAttachedPart` (FMT-BREAK-040): written on one line, so its output stays.
- `PrefixKeywordSpacingTests.StackallocGetsOneSpaceInFrontOfItsBracket` (`N(stackalloc⏎[] { 1 })`, inside an argument, already joined): its output stays, and it may gain the FMT-BREAK-041 tag.

Existing tests whose input is now refused: `UnsupportedAttachedPartCommentTests.CommentInFrontOfATokenThatStartsNoSuchPartIsSupported`, the rows "Array rank specifier" (`new int /* c */ [3]`) and "Implicit stackalloc array creation" (`stackalloc /* c */ [] { 1 }`). These rows assert *supported*, which FMT-UNSUP-017 now refuses.

### Surfaces

As under thoenissen/Reihitsu#1927. Rule pages and RH6022 are not involved.

### Refuse option

Leave the line break as written, which costs 0 lines. The maintainer rejected it (8A). The requested cost is `GetGap` rows for two node kinds. Rare class. No simpler option.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

The issue's After writes `stackalloc[] { 1 }` with no space. The draft keeps today's `stackalloc [] { 1 }`, which question 8 showed to the maintainer and answer 8A covers. "No join across a comment" is replaced by 9A (answered). The `new⏎[]` goal is already met on `main`. No visible output is in question.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

Commands and results:

- `scripts/format.sh /tmp/sk/b` (input `/tmp/sk/all.orig.cs`): today's continuation lines, quoted under thoenissen/Reihitsu#1927; stable on a second pass.
- `scripts/format.sh /tmp/sk/a` (input `/tmp/sk/chain.orig.cs`): formatted, with `;` kept below `#endif`; stable on a second pass. The expression-bodied method in the same file is converted, and the group travels into `return b.Append(1) … ;`.
- `scripts/format.sh /tmp/sk/g` (input `/tmp/sk/pr.orig.cs`, `#pragma` pair in front of `;`): formatted, not refused.
- `scripts/apply-fix.sh RH3202 /tmp/sk/e`: "1 fixture(s) x 2 endings — 2 fixed".
- `scripts/format.sh /tmp/sk/c` (accessor conversions with a comment around the statement): no supported input produces a comment in front of an accessor's or a property's `;`. `return _value /* c2 */;` is already refused by answer 9A's statement row. So the accessor conversion (FMT-STRUCT-009) and the get-only property conversion meet no new FC-038 case.
- `scripts/format.sh /tmp/sk/d` (input `/tmp/sk/p.orig.cs`): `int P => 1⏎;` and `int Q => 1 // c⏎;` are kept, and `int M() => 1⏎;` becomes `return 1⏎;`.
- `scripts/format.sh /tmp/sk/i` (input `/tmp/sk/q.orig.cs`): unchanged apart from the final newline.
- `scripts/format.sh /tmp/sk/h` (input `/tmp/sk/m.orig.cs`): the member and directive `;` are kept.
- `scripts/compile-fixture.sh` on `chain`, `p`, `pr`, `q`, and `m`: all compile.
