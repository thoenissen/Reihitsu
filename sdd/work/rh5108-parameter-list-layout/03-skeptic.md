Role: skeptic
Commit: df671a8b9599415994321ef70bf8b4454f7fb389
Verdict: output question

The run can go ahead with answers 1A and 2A as they stand. The premise of answer 3C does not hold, though. Batch 1's question 3 called a trailing comment on a parameter "common code". But every comment of every 3C shape is reported by RH5035 (*Comments must not be placed inside a parameter list*, enabled, Warning), and each end-of-line one is reported by RH5104 as well. `sdd/policy.md` (*Code-fix coverage*) therefore counts the class as rare by definition. Withholding the fix for it, as the RH5107 and RH5109 fixes do on the same list, deletes the fallback path, the trivia-position predicate, and two of the open batch-2 questions. I put this to the lead as output question 1 below. The prompt carried no intended fix or verdict.

## Premise

**Real, but overstated.** The caller is the RH5108 code fix in the IDE, through the analyzer package. `scripts/apply-fix.sh` reaches the same surface. The CLI runs no fixes.

`scripts/apply-fix.sh RH5108 /tmp/sk5108/issue`, run on the issue's input (`void M(⏎int a,⏎int b)` in `class C`), fixed under LF and CRLF:

```diff
-    void M(
-        int a,
+    void M(int a,
         int b)
```

`int b` stays at column 8, while `scripts/format.sh` puts it at 11. This matches the lead's intake check on `main` 851157a. The code on this commit equals `main`.

The issue claims "the fix has to be applied twice (or the document formatted)". That holds only for the formatter. I ran `apply-fix.sh --diagnostics-only` for RH5105, RH5106, RH5107, RH5108, and RH5109 on the single-gap result `void M(int a,⏎        int b)`:

- None of the five rules reports it. No Reihitsu rule checks how parameters are aligned; I searched `documentation/rules/RH5*.md` for "align".
- A second fix has nothing to correct. Only formatting moves `int b`. This is a P11 difference between the analyzer and the formatter, not a defect.
- The one exception is the shared-line shape `void P(int a, int b,⏎        int c)`, where RH5109 still reports at (8,11). RH5109 already reports the same list before the RH5108 fix.

So the issue is a consistency enhancement, not a bug. Answers 1A and 2A decide it, and the change goes ahead on them.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug. The candidates come from the dispatch code:

- **RH5108** (`RH5108ParameterListMustFollowDeclarationAnalyzer.Initialize`): `MethodDeclaration`, `ConstructorDeclaration`, `LocalFunctionStatement`, `OperatorDeclaration`, `ConversionOperatorDeclaration`, `DelegateDeclaration`, `RecordDeclaration`/`RecordStructDeclaration`, `UnionDeclaration`.
- **RH5105** (`ParameterListParentPolicy.IsOpeningParenthesisCovered`): the RH5108 set plus `DestructorDeclaration`, `ClassDeclaration`, `StructDeclaration`, `InterfaceDeclaration`, and `ExtensionBlockDeclaration`. It excludes the parenthesized lambda.
- **RH5106** (`IsClosingParenthesisCovered`): the RH5105 set plus `ParenthesizedLambdaExpression` and `AnonymousMethodExpression`.

RH5108 does not report class or struct primary constructors and extension blocks. Open issues thoenissen/Reihitsu#1843 and thoenissen/Reihitsu#1158 already track that, so it is no new follow-up.

## Breaking inputs

**What `scripts/format.sh` gives for each parent kind.** Fixtures `/tmp/sk5108/fmt/{r05,r06,r08}/*.cs` all compile (`scripts/compile-fixture.sh`). I formatted them twice, and the second pass was identical. In every case below, the formatter aligns the further parameters under the first:

- class and struct primary constructors (`class P(int a,⏎        int b)`);
- a union case-type list (`union U(int,⏎        string)`; `union V(⏎int, string,⏎long)` becomes one case type per line);
- an extension block and a destructor;
- an anonymous method (`delegate(int x,⏎ <col 38>int y)`) and an implicitly typed lambda (`(x,⏎ <col 30>y) =>`);
- a generic method with a `where` clause, which stays on its own line;
- a constructor with `: this()` on the next line, which stays;
- a local function;
- records;
- an attribute on its own line, which is joined: `void M([NotNull] object a,⏎           object b)`.

Every kind is reported as expected by `apply-fix.sh --diagnostics-only`: RH5105 5, RH5106 5, and RH5108 8 diagnostics in these fixtures.

**The layout-only mode with comments in the gaps.** The spec author noted that no caller has exercised this. I settled it in a throwaway worktree, since deleted. I added cases to the existing helper `ReihitsuFormatterLayoutOnlyModeTests.AssertFormatsParameterListOfMAroundItsParameters`, which runs LF and CRLF with two passes. The target was `M`'s parameter list, with its parameters as parts. Each case below passed with the output the spec states:

- `void M(⏎int a, // first⏎int b)` gives `void M(int a, // first⏎           int b)`.
- `/* first */` behind the comma, with `int b) // after`, gives `int b) // after` aligned at column 11.
- `int b // last⏎)` gives `)` on its own line at column 11.
- `void M( // all⏎int a,⏎int b⏎)` gives both parameters at column 11, with `)` joined. This is RH5106 example `P`.
- `void M(int a, // first⏎        int b)` gives `int b` at column 11. This is the RH5105 path after its own edit of the gap.
- `int a, // first⏎int b, int c` splits `int b` and `int c` onto their own lines.
- A blank line behind `// first` stays.
- Option A of batch-2 question 1 (`int // type⏎    a,`) gives `void M(int // type⏎               a,⏎           int b)`, which is stable.
- Option A of batch-2 question 2 (a multi-line `/* first⏎second */` behind the comma) gives the stated output, with `second */` keeping its column. It is stable.
- `string b = nameof(C // c⏎.M)` keeps the comment, and the `.M` line moves with the part.

One probe produced output the spec does not state. A list with an own-line comment, `int a, // first⏎int b,⏎// own line⏎int c`, in layout-only mode gives `int b,⏎⏎           // own line⏎           int c)`. The comment stays with `int c`, but a blank line is inserted in front of it. So layout would not "move such a comment against the code around it", which is what the `Why:` of RH5108-004 claims (see *Internal choices*).

**Failure classes:**

- FC-001, FC-002, FC-003: the comment boundary has two sides.
- FC-004, FC-005, FC-019, FC-020, FC-021: trivia in every gap of the list.
- FC-007: the fix result must not be reported by RH5105–RH5109. The formatter output above is clean.
- FC-008: Fix All moves from `WellKnownFixAllProviders.BatchFixer` to a formatter-based provider.
- FC-013: the output must stay clean under SHARED-DIAG-010.
- FC-016 and FC-027: every parent kind and both forms.
- FC-017 and FC-033: LF and CRLF, with two applications.
- FC-030: the fix formats only the list.
- FC-031: stale comments. The `GetFixAllScenario` comment in the RH5105 tests calls the fix a "gap-only fix", and `CollapseTokenGapCodeFixProviderBase` keeps its doc comments.
- FC-040: `///` at the end of a parameter's line is trailing trivia only in documentation mode `None`. The Roslyn lexer stops trailing trivia in front of a documentation comment in `Parse` and `Diagnose`.
- FC-043: RH5105 must ask `FindUnsupportedSyntax` about the list the formatter receives after its own edit.
- FC-046: the cost of a Fix All.

**Matrices and the cells the test implementer covers.** I found no existing test that pins any of these new outputs. The existing tests pin today's single-gap results.

- *Trivia in a gap.* Each gap of the list: `(` to the first parameter, a parameter to its comma, a comma to the next parameter, the last parameter to `)`, and for RH5105 the gap in front of `(`. Trivia kinds: none, `/* */`, `/** */`, `#if`/`#endif` with disabled text, `#pragma`, and an end-of-line `//`. Each cell's expected output follows from RH5108-003 and RH5108-004 as answered. Under question 1 A below, every non-empty cell is "no fix offered". The reported gap itself is not reported, by SHARED-JOIN-001; existing tests pin that, for example `VerifyNoDiagnosticWhenCommentPrecedesTheFirstParameter`.
- *Parents of the handled node.* Every parent kind listed under *Mechanism and candidates*, once on one line and once spanning lines. Nesting gives only non-overlapping lists, because no parameter list can sit inside another's parameters: a default value cannot hold a lambda.
- *Picking the last element.* RH5108 picks the first parameter and RH5106 the last. Cover 0 parameters (RH5106 `~C(⏎)`), 1, 2, and 3 or more.
- *Documentation-comment ownership.* Parameters are not documented, so the cell holds if a `///` or `/** */` in front of a parameter keeps its place. That is the fallback today, and "no fix" under question 1 A. Cover both documentation modes.
- *Cost on the analyzer path.* A document with many reported lists, under Fix All, compared with RH5109's Fix All on the same document.

**Existing tests whose values change** (`coverage-first.md`: update them, do not add twins):

- `RH5105…AnalyzerTests.VerifyFixKeepsTheLayoutOfTheRemainingParameters` pins `int second` at the old column 15.
- The RH5105, RH5106, and RH5108 `VerifyIssueIsDetectedAndFixed` and `VerifyIssueIsFixedWithCrLf` tests, the union tests, and the `GetFixAllScenario` overrides must be rechecked wherever their list spans lines after the fix.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5105, RH5106, RH5108 analyzers | Must stay (RH5105-001/002, RH5106-001/002, RH5108-001/002 unchanged) |
| RH5105, RH5106, RH5108 code fixes | Must change: they lay out through `FormatNodeInDocumentAsync` in layout-only mode, with the tab, `FindUnsupportedSyntax`, and syntax-error withholdings. RH5105 deletes the gap in front of `(` first |
| `CollapseTokenGapCodeFixProviderBase` | Its only three users change. Under 3C it stays as the fallback; under question 1 A it has no user left |
| Fix All | Must change: `BatchFixer` cannot merge three formatter results on overlapping text, so the fixes move to a document-order provider, as RH5107 and RH5109 use |
| Formatter (`FMT-PIPE-035` layout-only mode) | Must stay. The probes above show it already gives the spec's outputs, comments in gaps included |
| `Reihitsu.Core` | Not involved under question 1 A, which reuses `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective`. Under 3C, a new predicate is needed, built from `SyntaxTriviaUtilities.IsCommentTrivia` and `EndsLine`. No existing helper decides "a trailing comment that ends its line" |
| RH5107, RH5109 fixes | Not involved (see *Follow-up candidates* under 3C) |
| Rule pages RH5105/RH5106/RH5108 | Must change (*How to fix it*, batch-2 question c) |
| Tests | Must change (above) |

## Refuse option

**No change (B of questions 1 and 2).** It costs nothing, and the result it leaves is analyzer-clean (see *Premise*). Answers 1A and 2A rejected it.

**Withhold the fix for any comment, directive, or disabled text in the list.** This is option A of batch-1 question 3, and what RH5107-004 and RH5109-004 do. The class is rare by definition: RH5035 reports every one of these comments, and SHARED-JOIN-001 / RH5035 cover the directives in the reported gap. Compared with 3C it costs:

- *code:* one existing guard (`LeadingAndInteriorContainsCommentOrDirective`), against 3C's new trivia-position predicate plus a second, single-gap path kept in each of three fixes;
- *requirements:* each of RH5105-004, RH5106-004, and RH5108-004 shrinks to one withholding sentence;
- *RH5108-005:* its two-path rationale goes away;
- *open questions:* batch-2 questions 1 and 2 and the `( // all` answered-pattern case disappear;
- *visible output:* the single-gap fix that works today on a list holding a comment is withheld.

This is output question 1 below.

**Declare a shape unsupported (escalation 10).** The shape would be a comment, a preprocessor directive, or disabled text from the trailing trivia of a parameter list's `(` through the leading trivia of its `)`.

- *It would delete:* the fallback path of the three fixes and the comment/directive guards of the RH5107 and RH5109 fixes.
- *It would refuse:* every file with a commented parameter or an `#if` inside a parameter list. RH5035 reports those comments already, but the formatter would refuse the whole file, which is much heavier than withholding one fix.
- *Recommendation:* do not declare. The policy calls withholding the usual answer for a single construct. This is output question 2 below.

**A narrower option.** None beyond the above.

## Output questions

**1 · RH5108 · Parameter list must follow declaration (also RH5105, RH5106) — a list that holds a comment (re-asks batch-1 question 3)**

Batch 1's question 3 called a trailing comment on a parameter common code. In fact, every comment in these lists is reported by RH5035 *Comments must not be placed inside a parameter list* (enabled, Warning), and each end-of-line one is reported by RH5104 *Comments must be on their own line* too. I checked both with `scripts/apply-fix.sh --diagnostics-only RH5035` and `RH5104` on `/tmp/sk5108/c35/c.cs`: RH5035 reported 7 comments and RH5104 reported 7, under LF and CRLF.

In addition, thoenissen/Reihitsu#2290 (agent-filed, opened today) describes, in agent text, a maintainer decision that "a code fix is withheld where a comment shares a line with code". The layout path of 3C runs against that.

Input:
```csharp
class C
{
    void M(
        int a, // first
        int b)
    {
    }

    void R(
        int a,
        // second
        int b)
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int a, // first
        int b)
    {
    }

    void R(int a,
        // second
        int b)
    {
    }
}
```

After, A (recommended): no fix offered for either list, and the RH5108 diagnostics stay, next to the RH5035 diagnostic on each comment. Once the comment is moved out of the list, the fix lays the list out as in answer 1A.

After, C (as answered):
```csharp
class C
{
    void M(int a, // first
           int b)
    {
    }

    void R(int a,
        // second
        int b)
    {
    }
}
```

Why A: these comments are already reported as misplaced, and the RH5107 and RH5109 fixes on the same list are already withheld for them. With A, all five parameter-list fixes give one of two results: the formatter's layout, or no fix.

**2 · Parameter lists — declare a comment or directive inside a parameter list unsupported (escalation 10)**

Input:
```csharp
class C
{
    void M(int a,
#if DEBUG
           int b,
#endif
           int c)
    {
    }
}
```

Before (`main`): the formatter formats the file. The RH5107 and RH5109 fixes are withheld for this list, and the RH5105, RH5106, and RH5108 fixes are offered wherever their own gap is clean.

After, A: the input is unchanged.
`error: <path>(4,1): unsupported syntax: <reason>. The file was left unchanged.`
The RH5105, RH5106, RH5107, RH5108, and RH5109 fixes are no longer offered on such a list. Declared in a change of its own.

After, B (recommended): not declared. The fixes are withheld for such a list (question 1), and the formatter keeps formatting the file.

Why B: a commented parameter or an `#if` around a parameter refuses one fix under B, but would make the formatter refuse the whole file under A.
Special cases it would delete: the comment and directive checks of the five parameter-list fixes.

**Batch-2 questions 1 and 2 of `02-spec-author.md`, only if the lead keeps 3C.** I recommend A for both, against the spec author's B.

The spec author gave two reasons for B on question 1:

- The formatter lays the parameter out differently. But RH5108-003's own example already gives up formatter parity inside a parameter: `1 +⏎2` is kept.
- RH5107 and RH5109 refuse such a comment. They refuse every comment, the end-of-line comment behind a comma included, so that does not set this comment apart.

Under A for both questions, the predicate reduces to one condition: every comment of the list is trailing trivia, with only whitespace before the line break that ends it. That drops the "last token of a parameter" condition and the "no line break inside a `/* */`" condition. The A outputs are verified above.

## Internal choices

- **RH5108-004 `Why:`.** It says that laying out the list would move a comment or directive "against the code around it". The own-line-comment probe shows the comment stays with its parameter, and only a blank line is added in front of it. If 3C stays, I recommend resting the `Why:` on the maintainer's answer and on that added blank line, or on RH5035.
- **RH5108-005, one syntax-error condition for both paths.** I recommend accepting it. RH5105 and RH5106 do not report in such a document at all (SHARED-JOIN-002), and RH5107 and RH5109 withhold there (SHARED-FIX-011). It becomes moot under question 1 A.
- **The FMT-UNSUP-009 shape (`int a // first⏎, int b`) under 3C.** It is withheld through SHARED-FIX-010 instead of falling back to the single-gap edit. I recommend accepting it as written, as a rare class that RH5107 reports.
- **The RH5105 fix's own edit of the gap in front of `(` (question 10).** This is not a prediction of a phase's decision. It is the rule's correction, SHARED-WS-003 as today: it is exactly the analyzer's reported gap, which SHARED-JOIN-001 keeps free of comments. It has to be written before the formatter runs, because `FormatNodeInDocumentAsync` writes back the target's leading trivia as in the document (FMT-PIPE-017). The phases then read the result, as the probe of the RH5105 path shows. The alternative target, the whole declaration, would format more than the list (FC-030). I recommend the edit-then-format shape.

## Issue goals

- **"The fix has to be applied twice":** drop it as a premise. Only formatting changes the result (see *Premise*); the goal itself stands on answers 1A and 2A. This changes no output.
- **"With the same guard for comments, directives, tabs, and syntax errors":** the issue's proposed solution is the RH5107/RH5109 guard, which is question 1 A. Answer 3C departed from it. Question 1 above decides it.
- **"Check RH5105 and RH5106 first":** done by the lead's intake check and answer 2A.

## Architecture findings

_None._ The five parameter-list fixes delegate the layout to one owner, the layout-only mode. Under 3C, however, two comment policies would apply to one list: the RH5107/RH5109 fixes would refuse a list with an end-of-line comment that the RH5105/RH5106/RH5108 fixes lay out. That is a sibling inconsistency (FC-016), not a structural one; question 1 A removes it.

## Follow-up candidates

- **Only if 3C stays:** the RH5107 and RH5109 fixes, and by the same reason the RH5101 and RH5102 argument-list fixes, refuse a list whose only comment is an end-of-line comment that the RH5105/RH5106/RH5108 fixes lay out. This is an output question for an agent-filed follow-up issue: input `void M(int a, int b, // first⏎    int c)` for RH5109; today no fix is offered; A would lay out the list with the comment in place, B would keep no fix. Search first, because thoenissen/Reihitsu#2290 may absorb it.
- RH5108 does not report class or struct primary constructors and extension blocks: already thoenissen/Reihitsu#1843 and thoenissen/Reihitsu#1158. No new issue.
