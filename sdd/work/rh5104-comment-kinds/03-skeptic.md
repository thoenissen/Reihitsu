Role: skeptic
Commit: 8015edf (production code as on 1787428)
Verdict: output question

The issue is real and the draft's direction holds. Before the tests, the maintainer's batch needs question 1 with a corrected *Before*, and question 2 (three-star comments), which the draft does not decide.

## Premise

Real, and a caller reaches it: `dotnet build` (mode `None`), the editor, and `dotnet format` (`Parse`, `Diagnose`) all run the analyzer.

- `RH5104CommentsMustBeOnTheirOwnLineAnalyzer.OnSyntaxTree` keeps only `SingleLineCommentTrivia` and `MultiLineCommentTrivia`, so a parsed `///` or `/** */` never reaches the check. The built analyzer on `M(); /// first` + `/// second` + `M();` and on `void N() { } /// last`: two reports in `None`, none in `Parse` and `Diagnose`.
- `IsInsideMultiLineInterpolatedStringHole` asks for the token that owns the comment. The issue and the change doc overstate the effect: a comment outside the string is exempt only when it is the leading trivia of the string's first token (it starts its line) or the trailing trivia of the last token. On the same line as the token in front of it, it is that token's trailing trivia and is reported and fixed today (question 1).
- P31 and FC-014 do not apply anew. `scripts/format.sh` moves `M(s); /// tail` onto a line below the statement and keeps `/** tail */`, `} /// last`, and comments next to a `$"""` string behind the code; the last three are the state every `//` comment is in today. The formatter's move of a `///` that documents nothing is the open issue thoenissen/Reihitsu#962.
- No conflict with thoenissen/Reihitsu#2290 (open, undecided): it withholds other fixes on lines RH5104 reports, and names the RH5104 fix as the way out. RH5104-008 adds reports without that way out; whoever works on that issue has to know it.

Corpus: neither this repository's `src/` nor `thoenissen/Scruffy` (6ec38e3) holds a `///` or `/** */` behind code, a `/***` comment, or a comment behind a multi-line string's closing delimiter (`rg`).

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

### Checked against the compiler

For 80 marked comments in 11 fixtures, a probe compared four things: the compiler's documentation file and CS1587 before the move, `CommentPositionUtilities.IsOrdinaryComment` on the parsed tree, the condition RH5104-008 states, and the documentation file after moving the comment as the fix does. Result:

- `IsOrdinaryComment` agrees with the compiler for every comment except the three-star ones.
- The condition of RH5104-008 agrees with the documentation file after the move for every comment that is reported and documents nothing, except the three-star ones and the first top-level statement (*Internal choices*). It is stated by its cause, not as a list; no missing member found. Its claim that a comment that starts its line keeps what it documents holds, also for `/** p */ /* q */ /** r */ void N() { }`.

### Defect the draft would introduce: a `/*** … */` comment (FC-003, FC-015, FC-044)

The compiler reads `/***` as an ordinary block comment in every mode. Both SHARED-COMMENT-001 (its clause for unparsed documentation comments) and `CommentPositionUtilities.IsMultiLineDocumentationText` count it as `/** */` by its text; `IsDocumentationComment` does so even on a parsed tree. SHARED-COMMENT-001 thereby contradicts itself: its main statement ("exactly when the compiler reads it as that declaration's documentation", in every mode) makes the comment ordinary.

```csharp
class C
{
    /*** lead ***/ void M() { }
    void N() { } /*** tail ***/
    void P() { M(); /*** stmt ***/ }
    /***/ void Q() { }
}
```

Today: all four reported in `None`, `Parse`, and `Diagnose`; `scripts/apply-fix.sh RH5104` moves `lead` and `tail` above their lines. No documentation file entry, no CS1587.

| Member | By the text clause or the existing helper | Fails |
|---|---|---|
| `/*** lead ***/`, `/***/` in front of a declaration on its line | documentation, not reported | yes |
| `/*** tail ***/` behind the last member | reported, fix withheld (RH5104-008) | yes |
| `/*** stmt ***/` on a line that starts with a declaration | reported, fix withheld | yes |
| the same in a statement line of a body | reported, fix offered | holds |
| `//// four` | ordinary by both | holds |
| `/**/` | ordinary by both | holds |

### Other failure classes that reach the change

FC-002, FC-003 (both sides of "documents", "starts the line", "in front of / behind the string"), FC-004, FC-007, FC-008, FC-021, FC-022, FC-031 (the summary of `IsInsideMultiLineInterpolatedStringHole` and of `RegisterCodeFixesCoreAsync`'s guards), FC-046.

### Inputs for the tests

"none found" means no test in `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` pins it. Every `///` and `/** */` input in the three documentation modes. No RH5104 test runs in `None` or `Diagnose` today.

| Input | Expected by the draft | Existing test |
|---|---|---|
| the examples of RH5104-001, -002, -003, -004, -006, -008 | as shown there | none found for the new blocks |
| `class C { /// x` in front of the first member; `} /// x` in front of the next type; `namespace A; /// x` or `using System; /// x` in front of a type; `[assembly: …] /// x` in front of a type | not reported (documents a type or member; the draft's examples show only fields, methods, enum members) | none found |
| `} /// x` in front of a namespace's `}`, `[assembly: …] /// x` or `using System; /// x` in front of a directive or the end of the file | reported, moved | none found |
| `int P { get; /// x` + `set; }`; `record R(int A, /// x` + `int B);`; `int _a = 1, /// x` + `_b = 2;`; `int /** x */ _a;`; `string M(string s) => $"{s /** x */}";` | reported, no fix: the line starts with a declaration | none found |
| `[Obsolete] /** x */ void M() { }` | reported, no fix | none found |
| `public /** x */ void P() { }` on a line below its attribute list | reported, moved | none found |
| `_b = 2; /// x` where `_b` starts the line | reported, moved | none found |
| `int _b; /// x`, then `#endregion`, then `/// <summary>c</summary>` and `int _c;` | reported, no fix | none found |
| `int _a; /// x`, then `#region X` and `int _b;` | not reported | none found |
| `/** p */ /* q */ /** r */ void N() { }` | `p` and `q` reported, `r` not; the fix moves `p`, then `q`; `r` still documents `N` | none found |
| `int _z; /** x */ /* n */ /** y */ void M() { }` | `x` and `n` reported, no fix for either | none found |
| `void M() { } /* a */ /// b` as the last member | `a` moved first; `b` then has no fix | none found |
| `/** <summary>N</summary> */ /* n */ void N() { }` | `n` reported, no fix (RH5104-007) | `VerifyNoCodeFixIsOfferedForACommentBehindAnUnreportedCommentOnItsLine` pins the rule with another unreported comment |
| a run `M(); /// first` + `/// second`: Fix All, LF and CRLF | only the first line reported and moved; the moved text holds no line break of the run | none found |
| `$"{s /** x */}"` in a statement; `{s /** x */}` in a multi-line `$"""` | reported and moved; not reported | twins with `/* */`: `VerifySingleLineInterpolatedStringHoleCommentIsStillDetectedAndFixed`, `VerifyHoleCommentInMultiLineRawInterpolatedStringDoesNotProduceDiagnostics` |
| behind the string and in front of it, each on a line of its own next to it and on the line of `(`, `)`, `=`, `+`; with `/* */` and `/** */` | question 1 | `VerifyNoCodeFixIsOfferedWhenTheLineStartsInsideAnInterpolatedRawString` pins `/* c */` behind the following `+` |
| a comment behind a nested one-line string inside a hole of a multi-line string: `{$"{x}" /* c */}` | not reported (between the outer string's tokens) | `VerifyHoleCommentInSingleLineInterpolatedStringNestedInMultiLineOuterStringDoesNotProduceDiagnostics` pins the comment inside the inner hole only |
| `/*** … */` as above | question 2 | none found |

In `None`, a location has to belong to the original tree: `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation` returns another tree. The `None` tests above cover it.

Matrix *Trivia in a gap* (the gap the fix edits is the comment's line): none, `/* */`, `/** */`, and `//` on the line are in the table; a directive cannot share the line; a directive between the comment and the next declaration is in the table. Matrix *Documentation-comment ownership*: the fix moves no declaration; its positions (in front of the first attribute list, behind it, among the modifiers, in front of a declaration without either) are in the table for both comment forms.

Matrix *Cost on the analyzer path*: the comment check is new work for every `///` and `/** */`. Cells to cover: many `///` lines that document nothing in one run (`IsInlineComment` enumerates tokens from the root per comment); many `/** */` comments in front of one declaration; a comment in front of a deep left-nested expression. Measured on the existing helper `IsOrdinaryComment` alone: 1000, 2000, 4000, 8000 comments `/** c */` in front of one field take 0.3, 0.4, 1.3, 5.2 s, so it grows quadratically there; a comment in front of a chain of 2000 calls takes 0.3 s including start-up. Today the analyzer skips these comments in `Parse`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change |
| Code fix, Fix All | must change (RH5104-008); `BatchFixer` stays |
| Formatter, CLI, Playground | not involved |
| `Reihitsu.Core` | not involved |
| `CommentPositionUtilities` (analyzer project) | holds the shared decision: `IsOrdinaryComment`, `GetCommentLocations`, `GetDeclarationStartingWith`; `IsDocumentationComment` must keep its answer for `/***` for its other callers, see *Architecture findings* |
| Spec | must change; also the points under *Internal choices* |
| Rule page | must stay: its statement and examples hold |
| Tests | must change |

## Refuse option

- Already chosen by answer 3A for the moved comment that would become documentation. The cheaper refusal, no fix for any `///` or `/** */`, would save one check of the line's first token, but contradicts the second half of that answer.
- Leaving the multi-line interpolated string as it is (option C of question 1) costs nothing and keeps a verdict that depends on a line break. The class is rare (no corpus hit), but the change is a comparison of positions in the analyzer, outside *Special cases do not grow the source*.
- Declaring a shape unsupported is no option: the formatter is not involved, and no special case would be deleted.

## Output questions

**1 · RH5104 · Comments must be on their own line — a comment next to an interpolated string that spans several lines**

This replaces the question in `02-spec-author.md`: its input omits the comment in front of the string that is reported today, and that decides the recommendation.

Input:
```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M(/* first */ $"""
            {x /* inside */}
            """ /* behind */);
        M(
            /* second */ $"""
                {x}
                """);
    }
}
```

Before (`main`): only `/* first */` is reported, and its fix moves it above `M(`:
```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M({|RH5104:/* first */|} $"""
            {x /* inside */}
            """ /* behind */);
        M(
            /* second */ $"""
                {x}
                """);
    }
}
```

After, A (recommended): every comment outside the string is reported:
```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M({|RH5104:/* first */|} $"""
            {x /* inside */}
            """ {|RH5104:/* behind */|});
        M(
            {|RH5104:/* second */|} $"""
                {x}
                """);
    }
}
```
No fix is offered for `/* behind */`. The fix for `/* second */` gives:
```csharp
        M(
            /* second */
            $"""
                {x}
                """);
```

After, B: `/* first */` and `/* behind */` are reported, `/* second */` is not.

After, C: unchanged from today.

Why A: all three comments share their line with code outside the string, and today only a line break in front of the comment decides whether it is reported.

**2 · RH5104 · Comments must be on their own line — a comment that starts with three stars**

Input:
```csharp
class C
{
    /*** first ***/ void M() { }

    void N() { } /*** second ***/
}
```

The compiler reads a comment that starts with `/***` as an ordinary comment, not as documentation, whatever the project setting.

Before (`main`): both reported everywhere, and the fix gives:
```csharp
class C
{
    /*** first ***/
    void M() { }

    /*** second ***/
    void N() { }
}
```

After, A (recommended): unchanged from today.

After, B: such a comment counts as a `/** */` comment. `/*** first ***/` is not reported; `/*** second ***/` is reported, and no fix is offered:
```csharp
class C
{
    /*** first ***/ void M() { }

    void N() { } {|RH5104:/*** second ***/|}
}
```

The other side of the boundary, the same under A and B — with two stars, the comment documents the method and is not reported, as answered before:
```csharp
class C
{
    /** first */ void M() { }
}
```

Why A: the comment documents nothing wherever it stands, so nothing changes for it.

Why it is asked: the main statement of SHARED-COMMENT-001 gives A, and A keeps the output of `main`; the same requirement's clause for unparsed documentation comments gives B. Should the lead read the main statement as deciding it, the draft still has to say so.

## Internal choices

- **Three-star comments, on answer A.** The draft must state that a `/***` comment is a `/* */` comment in every mode, because the clause of SHARED-COMMENT-001 it refers to says the opposite. Either RH5104-001 says it, or the clause is corrected to "starts with `/**`, followed by neither `*` nor `/`". RH7501-004 cites the clause and its test `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` pins the text reading, and `shared/empty-type-declarations.md` states it for itself. Recommended: say it in RH5104, leave the shared clause to the follow-up candidate below.
- **A `///` behind the first top-level statement.** `System.Console.WriteLine(); /// a` in front of a second statement is not in the documentation file; moved above the first statement, the compiler reports CS1587 and still writes `a` into the documentation of `T:Program`. The draft offers the fix, which follows SHARED-COMMENT-001 (CS1587 means it documents nothing) and the second half of answer 3A, but the `Why` of RH5104-008 ("change what the compiler generates") is then not true for it. Alternative: withhold the fix for the first top-level statement, an extra condition for a rare input. Recommended: keep the draft.
- **Change doc, *Why*:** "the compiler attaches a comment in front of or behind a string to the string's own tokens" holds in front of the string only for a comment that starts its line. Correct it together with question 1, and the *Before* of that case.
- **Change doc, *Decisions* and *Alternatives*:** "RH8303 reports its position and moves it" holds only for `///`, and not behind an opening brace. `scripts/apply-fix.sh --diagnostics-only RH8303` reports `int _a; /// x` but neither `int _b; /** c */ int _c;` nor `class C { /// x` + `int _a;`. Those are then reported by neither rule. Answer 1A covers them (it names `/** */` and every member), so only the text is wrong.
- **RH5104-008, last sentence** (documentation mode): no known host passes `None` to a code fix (`sdd/policy.md`, *Supported inputs*), so no code-fix test has to run in `None`. The sentence costs nothing, because the check reads tokens and the comment's text. Recommended: keep it, test the fix in `Parse` and `Diagnose`.

## Issue goals

- Q3 and Q5 serve the purpose and stay; Q5's "only comments inside an interpolation hole are exempt" is question 1.
- Q6 (blank line below a `/* */` line): dropped, already settled by RH5104-005. No output changes.
- The constraint on `GetStringLineIndices` and the change of RH5104-005: stale; RH5104 does not use the helper. No output changes.
- The issue says nothing about the fix for a `///` that would become documentation; answer 3A decides it, which goes beyond the issue.
- The RH5104 instance of thoenissen/Reihitsu#1077 (`/** tail */` as the last member) is done with this run; the pull request should say so with `Refs`.

## Architecture findings

One rule, stated in several places that already differ: what counts as a `/** */` comment by its text. SHARED-COMMENT-001 (main statement against its clause for unparsed comments), RH7501-004, `shared/empty-type-declarations.md`, and `CommentPositionUtilities.IsMultiLineDocumentationText`, which answers by text even where the parsed tree already holds the compiler's answer. The input that shows it is `/*** … */`. Changing the shared helper would flip the pinned RH7501 test, so for RH5104 the compiler's own classification of the parsed tree is the owner to read.

## Follow-up candidates

- **RH5034 misses a three-star comment.** Between a documentation comment and its declaration, `/* n */` is reported and `/*** note ***/` is not, in every documentation mode, because the helper takes it for documentation; the compiler does not. Damages no user code; no corpus hit. Same cause as the architecture finding; the shared clause and the helper would be corrected together.
```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M() { }
}
```

No intended fix, suspected cause, or hoped-for verdict was in the prompt.
