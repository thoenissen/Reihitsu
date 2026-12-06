Role: skeptic
Commit: 0c2c7b4
Verdict: #2115: output question; #2119: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I read the spec diff and change doc at 0c2c7b4 (`git diff origin/main...HEAD -- sdd/specs sdd/changes`), `00-lead.md`, and `02-spec-author.md`. All probes ran at 0c2c7b4. Fixtures were under `/tmp/sk/` (deleted afterwards). Each fixture compiled with `scripts/compile-fixture.sh`; the only exception was `extern alias@A;`, which gives CS0430 and parses. Each was formatted with `scripts/format.sh` on a copy, then on a copy of that output for the second pass.

## thoenissen/Reihitsu#2115

### Premise

Real and reachable. Callers: whole-document formatting and the CLI, for code written `where@T` on one line, and for code the line-break phase joins. Code fixes reach it too: RH5110 formats the declaration that owns the clause, and the spec author ran it with `scripts/apply-fix.sh`.

- No spacing rule decides a keyword followed by a verbatim identifier unless the keyword is in one of the earlier rules' lists. `SpacingPolicy._rules` (`src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs`) returns `null` for `(WhereKeyword, @T)`, and FMT-SPACE-002 keeps the empty gap. No rule returns 0 for a keyword followed by an identifier. I checked every `return 0` under `Rules/`: `NoSpaceSpacingRule` keys on parentheses, brackets, `,`, `;`, angle brackets, `?`, member-access tokens, and unary operators; `KeywordSpacingRule` keys on `;`, `(`, `[`; `AttributeTargetColonSpacingRule` and `NameColonSpacingRule` key on a colon; `WithSpacingRule` keys on `with` and its argument list.
- `HorizontalSpacingRewriter` is a plain `CSharpSyntaxRewriter`, so it never descends into structured trivia. Directives and documentation comments are out of reach of the new rules.
- Probe `/tmp/sk/one/a.cs`, a one-line form of every keyword below. After formatting, these stay tight: `namespace@N`, `class@C<@T>`, `struct@S`, `interface@I<in@T, out@U>`, `enum@E`, `record@R1`, `record struct@R2`, `record class@R3`, `public delegate@R D<@R>()`, `where@T : class`, `where@V : struct` (method), `public@T G;`, `public static@T H;`, `public readonly@T J;`, `public const@X Q`, `const@X q` (local), `public event@System.Action E1;`, `public required@T P`, `public@T M<@V>()`, `ref@T r`, `ref readonly@T s`, `public async@System.Threading.Tasks.Task W(...)`, `using static@N.K;`, `extern alias@A;`, `case@N.K.V:`, `goto@L;`, `goto case@N.K.V;`, `case 2 when@B:`, and `1 when@B => 1` in a switch expression. In `/tmp/sk/pat/p.cs`, `scoped@S t = default;` (local) also stays tight.
- Already spaced today by an earlier rule: `return @G`, `return @x`, `await @t`, `global using @System.Text`, `using @System`, `is @C<@T>`, `as @C<@T>`, `is not @C<@T>`, `and @B`, `or @B`, every query keyword (`from @x in @xs`, `where @x`, `let @y`, `orderby @y`, `select @y`, `group @x by @x into @g select @g`), `foreach (var @z in @xs)`, and the parameter `scoped @S s`.
- Joined (`/tmp/sk/join/j.cs`): `where⏎@T : class` becomes `where@T : class`, `public⏎@T G;` becomes `public@T G;`, `public event⏎@Action E;` becomes `public event@Action E;`, and `public delegate⏎@T D();` becomes `public delegate@T D();`. `explicit operator⏎@Q(...)` becomes `operator @Q(` (FMT-SPACE-012). The second pass is stable.
- Extension block (`/tmp/sk/ext/e.cs`): `extension<@T>(@T t)⏎    where@T : class` stays tight.

The issue's own claims hold. FMT-SPACE-012 has no `where`, and FMT-SPACE-030 covers only the query `where`. One wording point: "collapses the gap" in the issue is loose, because nothing collapses; the empty gap is kept.

### Mechanism and candidates

_N/A_ (behavior change). The dispatch is `SpacingPolicy._rules`, decided by token pair. The candidate set is "Roslyn keyword-kind token, then an `IdentifierToken` whose text starts with `@`". The left-hand members are listed under *Breaking inputs*.

### Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-010, FC-012, FC-016, FC-017, FC-019, FC-021, FC-023, FC-027, FC-028, FC-032.
- FC-002: "directly behind" and "keyword token" must be explicit conditions.
- FC-003: test both sides — `@` and plain identifier, keyword and its own `(`, keyword token and identifier-kind contextual word.
- FC-010 and FC-017: two passes, LF and CRLF.
- FC-012: the join writes no space and spacing writes one. A second pass must not flip it back.
- FC-016 and FC-023: sibling shapes and verbatim identifiers, including keyword-named ones such as `@int`.
- FC-027: the joined and multi-line forms.
- FC-028: whole document compared with a code fix's node formatting.
- FC-032: existing tests change.

Matrices that apply:
- *Trivia in a gap*: the phase decides the gap.
- *Parents of the handled node*: read as the constructs the keyword belongs to.
- The other matrices do not apply. No token is removed, no fix builds a node, nothing is picked by position, and no declaration is moved.

Candidate inputs, with existing coverage (`coverage-first.md`):

| # | Input | Today | Covering test |
|---|---|---|---|
| 1 | Left keyword, one line: `namespace@N` (block and file-scoped), `class@C`, `struct@S`, `interface@I`, `enum@E`, `record@R`, `record struct@R`, `record class@R`, `delegate@R D()`, `event@T E;`, `where@T` (type, method, delegate, extension block), modifiers `public@T`/`static@T`/`readonly@T`/`required@T`/`async@Task`, `const@X` (field and local), `ref@T`/`ref readonly@T`/`scoped@S` (locals), variance `in@T`/`out@U`, `using static@N.K;`, `extern alias@A;`, `case@N.K.V:`, `goto@L;`, `goto case@X;`, `when@B` (case guard and switch-expression arm) | tight | none found |
| 2 | Already spaced by an earlier rule (must stay): `return@x`, `using@N`, `global using@N`, `await@t`, `is@T`, `as@T`, `not@T`, `and@B`, `or@B`, query keywords, foreach `in@xs`, parameter/lambda/argument modifiers | spaced | `PrefixKeywordSpacingTests` pins `static@x`, `async@y`, `ref@x`, `out@y`, `in@z`, `await@u`, `not@o`; FMT-SPACE-030 tests for query keywords; the others none found |
| 3 | Keyword followed by its own parenthesis (must stay tight): `typeof(@T)`, `default(@T)`, `checked(@x + 1)` | tight (spec author, example 3) | none found |
| 4 | Right token not an identifier: `case@"y":` (verbatim string literal) | tight (`02-spec-author.md`) | none found. It must stay tight under FMT-SPACE-031; the lead's follow-up candidate covers it |
| 5 | Keyword-named verbatim identifier on the right: `public@int Second;` | tight in the source | RH2005's fix test `VerifyFixRemovesAOneLinePublicWithVerbatimTypeBehindPublic` already expects `private static @int Second;`. A whole-document test is none found |
| 6 | Joined: `where⏎@T` (FMT-BREAK-037) | `where@V : IDisposable` | **must be updated:** `ConstraintClauseWhereJoinTests.VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` asserts `where@V : IDisposable`, and its `<summary>` describes the tight result (FC-031) |
| 7 | Joined: `public⏎@T G;` (FMT-BREAK-041), `event⏎@Action E;` and `delegate⏎@T D();` (FMT-BREAK-057) | tight | none found |
| 8 | Trivia: `where/* a */@T : class` | unchanged. FMT-SPACE-013 gives `where/* a */ @T` | none found |
| 9 | Trivia: `where /** b */@U : class` | the documentation-comment phase moves the comment to its own line behind a blank line (`where⏎⏎        /** b */@U : class`), so the pair is no longer on one line. Stable on pass 2 | none found. The test should pin that FMT-SPACE-031 writes nothing across that line |
| 10 | Trivia: `where // e⏎@T`, `where⏎/* f */⏎@T`, a directive in the gap | keeps the line break | none found for `@T` |
| 11 | Anchored: `where@T : class,⏎ IDisposable,⏎ new()`. The continuation constraints are aligned under `class` today; the indentation phase re-aligns them when they are misplaced (`/tmp/sk/wrap/w2.cs`). The space moves the anchor one column, so the continuation lines must follow in one pass | aligned at column 14 | none found |
| 12 | Line endings and passes: rows 1, 6, 8, and 11 under CRLF, each with a second pass | — | none found |
| 13 | Entry point: RH5110 fix `class C<@T> where@T : class { T _x; }` → `where @T : class` (the spec author's `apply-fix.sh` result). The same pair through `FormatNode` on a detached node (FC-028) | `where@T` | none found |
| 14 | Identifier-kind contextual word: `o is var@v`, `case var@t:`, `{ P: var@w }`, `var@u =>` | tight | none found. See *Output questions* |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` (`SpacingPolicy._rules` and its `<summary>` order list, a rule for FMT-SPACE-031) | Must change |
| `LineBreakPhase` (FMT-BREAK-031 minimal separator, FMT-BREAK-037/041/057 joins) | Must stay |
| `IndentationPhase` | Must stay. It reads the spaced line (row 11) |
| `DocumentationCommentFormattingPhase` | Must stay (row 9) |
| Analyzers | Not involved. No analyzer reports `keyword@identifier`; `rg` for `WhereKeyword` and `CheckedKeyword` in analyzers finds only RH5110's line check. RH6001 covers eleven keywords in front of `(`, and RH6005 covers only `operator` |
| Code fixes (RH5110 and every fix that formats a node holding such a pair) | No code change. Results change through the formatter |
| Fix All | Not involved in code. Results follow the fixes |
| `Reihitsu.Core` | Not involved. No keyword-kind helper exists there (`rg IsKeywordKind`) |
| Rule docs | Not involved |
| Spec | FMT-SPACE-031's `var@v` sentence and the FMT-SPACE-021 out-of-scope bullet at `horizontal-spacing.md` line 1016 are wrong (see *Output questions*) |
| Tests | Row 6's test must change. New tests for rows 1, 7–14 |

### Refuse option

Leave the construct as written (option B of the batch-1 question). That costs nothing and is today's output, but the maintainer rejected it. The requested change is one spacing rule decided by two token kinds: a few dozen production lines, no new mechanism, no new phase interaction. Only the rule type, if the implementer adds one, is new. The input class is rare, since people seldom write a keyword glued to an `@` identifier, but a join produces it (rows 6 and 7).

Declaring `keyword@identifier` unsupported is not a real option. The shape is valid, it costs no special case, so there is nothing to delete, and a declaration that deletes nothing is not made (`sdd/policy.md`, *Special cases do not grow the source*). No narrower or existing-helper option exists that the maintainer has not already ruled out.

### Output questions

**shape — Does the principle cover `var` in a `var` pattern?** FMT-SPACE-031 is stated by Roslyn token kind. `var` is an `IdentifierToken` in the tree, but the C# language lists it as a contextual keyword. The maintainer's answer covers "every keyword directly followed by an identifier written with `@`". The two readings give different output for the same input.

The spec draft also rests on a false fact. It says `var@v` "gets its space as a type in front of the name it declares (FMT-SPACE-021)". FMT-SPACE-021 explicitly leaves out the designation of a `var` pattern, on the premise that "two identifiers always keep a whitespace run between them" (`horizontal-spacing.md` line 1016). That premise is false for `var@v`. A declaration (`var @v = 1;`, `foreach (var @z in …)`) does get the space, but the pattern form does not.

Input (`/tmp/sk/pat/p.cs`, compiles):

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var c = o is var@v;
        var d = o is @A { P: var@w };
        var e = o switch
                {
                    var@u => 1
                };

        switch (o)
        {
            case var@t:
                break;
        }
    }
}
```

Output today (0c2c7b4): unchanged in all four places (`var@v`, `var@w`, `var@u`, `case var@t`).

- **A (recommended): one space** — `o is var @v`, `{ P: var @w }`, `var @u => 1`, `case var @t:`. A reader sees `var` as a keyword, and the declaration form `var @v = 1;` already gets the space. Without it, the pattern form is the one place where `var` stays glued, which the maintainer's "the output does not depend on which keyword it is" argues against.
- **B: keep as written** — the token-kind reading: `var` is no keyword token, so FMT-SPACE-031 does not apply and FMT-SPACE-002 keeps the empty gap.

Either way, the sentence in FMT-SPACE-031 and the FMT-SPACE-021 bullet at line 1016 must be corrected. That correction is internal. I found no other identifier-kind contextual word that can stand glued in front of an `@` identifier outside a declaration: `nameof` is followed by `(`, and `dynamic` and `nint` occur as types, where FMT-SPACE-021 already spaces them.

### Internal choices

- How "keyword token" is decided (for example `SyntaxFacts.IsKeywordKind(token.Kind())`, as opposed to a token's `ContextualKind()`) changes the result for `var` only. Under answer B, the test of row 14 must pin the tight form, so an implementation through `ContextualKind()` fails it. Under answer A, either implementation can be made to cover it. I make no recommendation on the mechanism; row 14 decides.
- The order of FMT-SPACE-031 at the end of FMT-SPACE-002's list changes no output. I confirmed that no earlier rule returns 0 for a keyword followed by an identifier (*Premise*).

### Issue goals

- "Done when: the maintainer has picked A or B; for A, a FMT-SPACE requirement and its covering test exist." Met in substance. The maintainer widened option A from the constraint clause's `where` to every keyword, so the PR states that the change is wider than the issue's option A. No goal to drop. The *Today's output* note in the issue ("this issue's own input above was not run separately") is closed: a constraint clause written `where@T : class` stays tight (`/tmp/sk/one/a.cs`).

### Architecture findings

_None._ The join's minimal-separator decision (FMT-BREAK-031) and the spacing decision are separate, owned decisions, and neither predicts the other. Several earlier rules give 1 for some of these pairs. They decide first and agree, so no output can drift between them.

### Follow-up candidates

- P11, new-rule candidate: no analyzer reports a keyword glued to an `@` identifier, which the formatter now spaces. RH6001 covers eleven keywords in front of `(` only, so this is a different construct. I have low confidence it is worth a rule; the class is rare.
- Out of scope, observed: `where /** b */@U : class` gets its `/** */` moved by the documentation-comment phase onto its own line behind a blank line, inside the constraint clause (row 9). The same comment in `operator checked/** d */+` stays in place. The input is rare, with a delimited documentation comment mid-clause. I name it only so the lead can decide whether it is worth an issue.

## thoenissen/Reihitsu#2119

### Premise

Real and reachable. Callers: whole-document formatting and the CLI (one-line `checked+`), the FMT-BREAK-057 join (`checked⏎+`), and the code fixes RH3205 and RH3206 (the spec author's `apply-fix.sh` runs).

- Probe `/tmp/sk/chk/c.cs`, at 0c2c7b4, stable on pass 2. These stay tight: `static abstract TSelf operator checked+(...)` (interface), `static C I<C>.operator checked+(C a, C b)` (explicit implementation), `operator checked-`, `operator checked/* c */*`, `operator checked /* c */ /`, `void operator checked++()`, and `explicit operator checked@Q(C c)`. `explicit operator checked   int` becomes `checked int`, and `explicit operator checked⏎long` becomes `checked long`. `operator checked // c⏎--()` and a `#if`/`#else`/`#endif` behind `checked` keep their line breaks. The checked statement, `checked(a + 1)`, and `unchecked(a - 1)` are unchanged. `<see cref="operator checked+(C, C)"/>` is unchanged; documentation trivia is never visited.
- Extension block (`/tmp/sk/ext/e.cs`): `operator checked+` inside `extension(C) { … }` stays tight.
- `DeclarationHeadKeywordJoinTests.CheckedOperatorKeywordsJoinTheTokensBehindThem` pins today's joined `operator checked-(C a, C b)`.

### Mechanism and candidates

_N/A_ (behavior change). The `checked` token belongs to `OperatorDeclarationSyntax.CheckedKeyword` or `ConversionOperatorDeclarationSyntax.CheckedKeyword`. In a doc comment, the cref nodes `OperatorMemberCrefSyntax` and `ConversionOperatorMemberCrefSyntax` carry one too, but the phase does not reach it.

### Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-010, FC-012, FC-016, FC-017, FC-019, FC-021, FC-027, FC-032.
- FC-002: "of an operator head" must be a parent-kind condition.
- FC-003: test the head and the expression/statement `checked`.
- FC-010 and FC-017: two passes, LF and CRLF.
- FC-012: the join writes no space and spacing writes one.
- FC-016: siblings — conversion, cref, extension block.
- FC-019 and FC-021: comment in the gap.
- FC-027: joined.
- FC-032: an existing test changes.

Matrices: *Trivia in a gap*, and *Parents of the handled node* (`OperatorDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`).

| # | Input | Today | Covering test |
|---|---|---|---|
| 1 | Parent: class, struct, interface `static abstract … operator checked+(…);` (no body), explicit implementation `I<C>.operator checked+`, extension block | tight | none found |
| 2 | Token behind `checked`: binary `+ - * /`, unary `-`, `++`/`--` (C# 14 instance and static), compound `+=` | tight | none found for whole-document one-line input. `RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyFormatterTests` already holds `operator checked ++` as formatter output and must stay green |
| 3 | Conversion: `checked(int, int)` gets the space; `checked   int` already becomes one space; `checked@Q` gets one space (FMT-SPACE-031 first) | tight / collapsed / tight | `CheckedOperatorKeywordsJoinTheTokensBehindThem` pins `checked int` (joined); others none found |
| 4 | Must stay tight: `checked(a + 1)`, `unchecked(a - 1)`, the checked statement, `cref="operator checked+(C, C)"` | unchanged | none found for the cref |
| 5 | Joined `checked⏎-(` (FMT-BREAK-057) | `checked-(` | **must be updated:** `DeclarationHeadKeywordJoinTests.CheckedOperatorKeywordsJoinTheTokensBehindThem` |
| 6 | Trivia: `checked/* c */*` → `checked/* c */ *` (FMT-SPACE-013); `checked /* c */ /` → only collapsed in front of the comment; `checked/** d */+` → `checked/** d */ +` (FMT-SPACE-014; today the comment is not relocated); `checked // c⏎--()` and `#if` in the gap keep their line breaks | unchanged | none found |
| 7 | Anchored: `operator checked+(C<@T, @U> a,⏎ C<@T, @U> b)` with the second parameter aligned under the first. The space moves the anchor one column (`/tmp/sk/wrap/w.cs`; the indentation phase re-aligns misplaced parameters, `w2.cs`) | aligned | none found |
| 8 | Rows 1, 3, 5, and 7 under CRLF, each with a second pass | — | none found |
| 9 | Code fixes: RH3205 `operator checked+(C a, C b) => a;` and RH3206 `explicit operator checked(int, int)(C c) => default;` (results quoted in `02-spec-author.md`) | tight | none found |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` (a rule for FMT-SPACE-032, `SpacingPolicy` order and `<summary>`) | Must change |
| `LineBreakPhase` (FMT-BREAK-057) | Must stay |
| `IndentationPhase` | Must stay (row 7) |
| Analyzers | Not involved. RH6005 reports only the `operator` keyword; RH6006 looks only behind `(`; RH6017 is keyed on `PostfixUnaryExpressionSyntax`; RH6018 and RH6019 on `PrefixUnaryExpressionSyntax`. None sees the operator token of a declaration, so `checked +` and `checked (int, int)` raise nothing (no FC-013) |
| Code fixes RH3205, RH3206, and every fix that formats such a head | No code change. Results change |
| Fix All, `Reihitsu.Core`, rule docs, CLI | Not involved |
| Tests | Row 5's test must change. New tests for rows 1–4 and 6–9 |

### Refuse option

Keep `checked+` as written (option B). That was rejected by the maintainer. The requested change is one parent-kind check on one token: a handful of production lines. The class is rare, since checked user-defined operators are a C# 11 feature, but the FMT-BREAK-057 join produces it. Declaring a shape unsupported is not an option: there is no special case to delete. No simpler option.

### Output questions

_None._

### Internal choices

- Whether FMT-SPACE-032 is a rule of its own or a branch of `KeywordSpacingRule` changes no output, as long as FMT-SPACE-031 decides `checked@Q` before FMT-SPACE-032 or both give 1. Either way the result is one space.

### Issue goals

- No "Done when". The issue's option A (`checked +`) was widened by the maintainer to every operator head's `checked`, whatever follows, including `checked (int, int)`. The PR states it. Nothing to drop.

### Architecture findings

_None._

### Follow-up candidates

- P11, new-rule candidate: no analyzer reports `operator checked+`. RH6005 names the `operator` keyword, so the `checked` behind it is a different token, and widening RH6005 only because it roughly fits is what P11 rules out. Rare; low value.

## Whole run

- Lane check and tests: not run by me (no change of mine but this handover).
- Existing tests whose expected values flip, both covered by batch-1 answers: `ConstraintClauseWhereJoinTests.VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (#2115) and `DeclarationHeadKeywordJoinTests.CheckedOperatorKeywordsJoinTheTokensBehindThem` (#2119).
