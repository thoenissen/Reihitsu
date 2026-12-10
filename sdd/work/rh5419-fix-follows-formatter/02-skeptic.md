Role: skeptic
Commit: d59eea4f8417d814ba9a2f6b80636d713809df1a
Verdict: output question

My prompt named the issue, the slug, and the handovers to read. It carried no intended fix or suspected cause. I read the issue's option A as a proposal and did not take it as decided.

## Premise

The issue is real, and one of the repository's own callers reaches it. The caller is the RH5419 code fix (`RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider`) on any reported expression-bodied indexer. `JoinParameterList` (lines 72–88) removes every line break between `[` and `]` by its own edit (`LineBreakTriviaUtilities.JoinGaps`), and only then formats through the formatter. The formatter joins the same brackets in `LineBreakListRewriter.VisitBracketedParameterList` (FMT-BREAK-058) only when `CanSafelyCollapseInteriorList(..., IsMultiLineAfterLaterJoins)` holds. Two components therefore own one decision.

Evidence for the issue's input (fixture `/tmp/sk2141/iss/Example.cs`, the issue's code byte for byte):

- `scripts/apply-fix.sh RH5419 /tmp/sk2141/iss` gives `fixed (1 action(s), 1 iteration(s))` under LF and under CRLF, with the result `    int this[int a, int b = 1 + 2] => a;`.
- `scripts/format.sh --force` on the same input gives:

```csharp
internal class Example
{
    int this[int a,
             int b = 1
                     + 2] => a;
}
```

The status quo is safe. The fix's result compiles, keeps every comment, and the formatter leaves it unchanged (SHARED-FIX-007). The issue is about consistency on a rare class, not a defect a user sees as damage (question 9).

## Mechanism and candidates

This is a behavior change, not a bug. The disagreement it removes is decidable as follows: the fix joins a wrapped list where the formatter keeps it split exactly when a parameter still spans lines after the line-break phase's own joins, because the fix removes line breaks the formatter keeps.

The defining types:
- The parameter is `ParameterSyntax`: attribute lists, modifiers, type, identifier, and `EqualsValueClauseSyntax`.
- The list is `BracketedParameterListSyntax`; its parent is always `IndexerDeclarationSyntax`.
- The fix dispatches on `IndexerDeclarationSyntax { ExpressionBody: not null }` in `RegisterCodeFixesCoreAsync`.

The candidates below come from the parts of `ParameterSyntax` and the constant expressions a default value may hold, not from the issue's text.

**Sweep.** 29 fixtures in `/tmp/sk2141/fx`. All compile, except that the function-pointer member was dropped (CS0227 without `/unsafe`). Commands: `scripts/apply-fix.sh RH5419`, `scripts/format.sh --force` run twice (idempotent), and `scripts/trace.sh --passes 3` on the agreeing shapes (all "Stable after pass 2", so the formatter joins them in one pass).

The fix joins but the formatter keeps the list split. Under RH5419-004 as drafted, all of these are withheld:

| Fixture | Parameter shape | Formatter output (indexer) |
|---|---|---|
| s01 | the only parameter, `int b = 1 +⏎2` | `int this[int b = 1⏎+ 2] => b;` |
| f1 | first of two, `int a = 1 +⏎2, int b = 3` | one parameter per line, `1⏎+ 2` |
| s24 | middle, `int b = 1 +⏎2, int c = 3` | one parameter per line |
| s22 | leading operator, `int b = 1⏎+ 2` | one parameter per line |
| s25 | every parameter on the `[` line, `int this[int a, int b = 1 +⏎2]⏎=> a;` | the formatter splits it: `int this[int a,⏎int b = 1⏎+ 2] => a;` |
| s02 | `(1 +⏎2)` | kept |
| s18 | `"x" +⏎"y"` | kept |
| s19 | `checked(1⏎+ 2)` | kept |
| s26 | `true⏎? 1⏎: 2` | kept |
| s03 | attribute argument list `[A(1,⏎2)] int b` | kept |
| s10 | array rank `int[⏎] b` | kept (FMT-BREAK-054 excludes the gaps inside a rank specifier; FMT-BREAK-015 excludes nested bracketed constructs) |
| s17 | interpolation hole `$"{"x"⏎}"` | kept |
| spec example | tuple type `(int X,⏎int Y)`, attribute list `[A,⏎B]`, conditional | kept |

Where both join (offered before and after): s04 `[A(⏎1)]`, s05 `in⏎int`, s06 `params⏎int[]`, s07 `Dictionary<int,⏎int>`, s08 `System⏎.Int32`, s09 `int⏎?`, s11 `nameof(⏎C)`, s12 `(long)⏎1`, s13 `-⏎1`, s14 `default(⏎int)`, s15 `=⏎1`, s16 `⏎= 1`, s20 `sizeof(⏎int)`, s27 `[A]⏎[B]`, s28 `[A(X =⏎1)]`, s29 `scoped⏎…`, s30 `global::⏎…`. Each gives the same one-line result as the fix today. Five list-level shapes in `/tmp/sk2141/ls` also agree: `[⏎int a]`, `[long a⏎]`, `[⏎short a⏎]`, a leading comma across a blank line, and three parameters on three lines.

Withheld today and after: s23, a verbatim string over lines.

The spanning-parameter class is complete as RH5419-004 states it. Every member the sweep found is covered by "a line break the formatter keeps inside the parameter". The spec names four of them as examples; s03, s10, s17, and s19 are further members.

## Breaking inputs

The failure classes that reach the change:

- FC-003 (both sides of the new boundary)
- FC-015 and FC-016 (two owners of the join; sibling shapes)
- FC-019, FC-020, FC-021 (trivia in the list's gaps: the fix's own guard is folded into the formatter's outcome)
- FC-028 (the fix measures through detached `FormatNode` but applies through `FormatMemberOnLinesOfItsOwnAsync` → `FormatNodeInDocumentAsync`; FMT-BREAK-058's join now decides both)
- FC-007 and FC-009 (an offered fix converges in one iteration, and a withheld one is not offered)
- FC-008 (Fix All)
- FC-031 (the XML summaries of `ApplyCodeFixAsync`, `JoinParameterList`, `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`, and `FormatsOnOneLineKeepingBlankLines` describe the fix's own join)
- FC-013 (the formatter's output stays reported; this is SHARED-DIAG-010's existing RH5419 exception and is unchanged)

Matrices of *Matrices for every change*:

- **Trivia in a gap.** It applies because the gaps inside the list are now judged by the formatter's outcome, not the fix's guard. The cells are below, under "Comment class".
- **Parents of the handled node.** The change does not read the parent. The existing tests `VerifyFixPutsIndexersOfAStructAndAnInterfaceOnOneLine`, `VerifyFixPutsAnIndexerOfANestedTypeOnOneLine`, and `VerifyFixPutsAnExplicitInterfaceImplementationOnOneLine` pin the cells. Nothing new is needed.
- **Not applicable:**
  - *Both sides of a removed token*: no token is removed or replaced.
  - *Documentation-comment ownership*: nothing is moved.
  - *Tokens that touch once elastic trivia is removed*: no `SyntaxFactory` node is built.
  - *Picking the last element* and *Converted type*: neither is involved.
  - *Cost on the analyzer path*: the change removes a walk and adds none.
  - *What stands in front of an anchor token* and *A directive in the span an ordering fix moves*: neither is involved.

**Spanning-parameter class.** The axes and members:
- Kind of kept line break: binary with a trailing operator, binary with a leading operator, a parenthesized binary, string concatenation, `checked(…)`, conditional, tuple type, attribute list, attribute argument list, empty array rank, interpolation hole, multi-line literal.
- Position of the spanning parameter: only, first, middle, last.
- Other line breaks in the list: none (s25, s01), or between parameters (the issue's input).
- Line ending: LF and CRLF. Both were observed identical in every arm.

Every member is withheld after the change. Existing tests that pin a member's fix: none found (`rg` on the RH5419 analyzer tests finds no `1 +`, `? ` wrap, tuple, or `[A,` wrap). `VerifyFormatterKeepsAReportedParameterListThatACommentADirectiveOrASpanningParameterHolds` pins only the formatter's kept output, not the fix. The test implementer covers at least:
- the issue's input;
- the four spec examples;
- s01, f1, s25;
- one member of a kind the spec does not name (s03 or s19).

**Offered neighbours (FC-003, the other side).** Pin one member per owner requirement that joins inside a parameter:
- FMT-BREAK-019: `byte⏎.MaxValue`
- FMT-BREAK-015: `uint⏎a`
- FMT-BREAK-016: `=⏎1` or `⏎= 1`
- FMT-BREAK-027: `[A]⏎[B]`
- FMT-BREAK-041: `in⏎int`

The spec example pins the first two. Existing tests: `VerifyFixJoinsParametersWithAttributesModifiersAndDefaultValues` has no wrap inside a parameter. None found for the others.

**Comment class.** The trivia axis has `/* */`, `/** */`, `//`, and directives, each on one line, on a line of its own, or at the end of a line. Fixtures are in `/tmp/sk2141/bd`, `/tmp/sk2141/bd2`, `/tmp/sk2141/bd3`, `/tmp/sk2141/tv`. Every one of them is withheld today. Under the drafted spec, some become offered (see *Output questions*). The formatter results below come from `scripts/format.sh --force`, run twice, idempotent:

| Fixture | Input indexer | Formatter output | Under the drafted spec |
|---|---|---|---|
| c6 | `int this[int a, /* c */ int b⏎] => a;` | `int this[int a, /* c */ int b] => a;` | **offered** |
| d1 | `int this[⏎int a, /* c */ int b] => a;` | `int this[int a, /* c */ int b] => a;` | **offered** |
| d3 | `int this[⏎int a, /* c */ int b⏎] => a;` | `int this[int a, /* c */ int b] => a;` | **offered** |
| e4 | as d3 with `⏎=> a;` | `int this[int a, /* c */ int b] => a;` | **offered** |
| d5 | `int this[⏎int /* c */ a] => a;` | `int this[int /* c */ a] => a;` | **offered** |
| d8 | `int this[int a /* c */, int b⏎] => a;` | `int this[int a /* c */, int b] => a;` | **offered** |
| e1 | `int this[int /* c */ a, uint⏎b] => a;` | `int this[int /* c */ a, uint b] => a;` | **offered** |
| e3 | `int this[int a /* c */, int b = byte⏎.MaxValue] => a;` | `int this[int a /* c */, int b = byte.MaxValue] => a;` | **offered** |
| c1, c3, c10 | a comment right before the line break in front of `]` | kept on two lines | withheld |
| c2, c5, c9, c7, d4 | a comment in the gap behind `[` | kept (c7 is split one parameter per line) | withheld |
| t1, t2, t3, d7 | `/** c */` inside the list | kept; t1 and d7 are relocated onto a line of their own by FMT-DOC-001 | withheld |
| t4 | `#if DEBUG … #else … #endif` | kept | withheld |
| c8, d9, t5 | comment in front of `=>`, behind a parameter's `=`, or behind a binary operator | refused as unsupported (FMT-UNSUP-013, -020, -011) | withheld |

The "offered" rows are all the same cause. The list holds a block comment between two tokens of one line, and every line break in it is one the formatter removes outside FMT-BREAK-058's list join:
- behind the `[` (FMT-BREAK-012);
- in front of the `]` (FMT-BREAK-013);
- inside a parameter (FMT-BREAK-015, FMT-BREAK-019).

FMT-BREAK-058 declines to join such a list, yet the list ends on one line. The withheld neighbours keep the class bounded. Existing tests already pin them: `VerifyFixIsWithheldForACommentAtEitherEndOfAParameterListOnSeveralLines`, `VerifyFixIsWithheldForABlockCommentInsideAParameterListOnSeveralLines`, `VerifyFixIsWithheldForADirectiveOrDisabledTextInsideTheParameterList`, `VerifyMultiLineBlockCommentInsideTheParameterListIsReportedWithoutAFix`, and the `#if DEBUG` and `// note` members of `VerifySpecificationExampleOfWithheldFixes`. Those tests stay green under either reading. `/** */` inside the list: none found. One cell (t1 or d7) as withheld is enough.

**Fix All (FC-008).** `VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld` holds no spanning-parameter member. One Fix All cell is needed that mixes a spanning-parameter indexer (left reported) with an offered one.

**Convergence and entry points (FC-007, FC-028).** Each offered cell, run through the code-fix test (the real path: detached measure, document-scoped apply), converges in one iteration and leaves no RH5419 diagnostic.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5419 analyzer | Must stay: every fixture above is reported before and after |
| RH5419 code fix | Must change: no join of its own. Offered or withheld by the formatted indexer's lines. The comment guard's fate depends on the output question |
| Fix All (`DocumentOrderFixAllProvider`) | Must stay; it follows the single fix. Needs one new cell |
| Formatter (`LineBreakListRewriter.VisitBracketedParameterList`, FMT-BREAK-058) | Must stay. Its decision becomes what the fix's offer reads |
| `LineBreakTriviaUtilities.JoinGaps` | Must stay. Five formatter rewriters use it |
| `Reihitsu.Core` (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`) | Not involved. It has other callers |
| Rule page `documentation/rules/RH5419.md` | Not involved. It does not describe the join, and `general-notes.md` covers a withheld fix |
| Specs | Changed by the spec author. RH5419-004's explanation needs a correction (see *Output questions*) |
| Change doc | Must list the comment-class change under the reading the maintainer chooses |
| Tests | New cells as listed. No existing test asserts the fix joining a spanning parameter |

## Refuse option

**Withholding the fix for the reported class is the requested change itself (option A).** Its cost is negative. It deletes `JoinParameterList` (about 17 lines) and the formatter-utility import. If the comment guard goes too, it deletes `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` (about 28 lines) as well. It adds no type and no mechanism, and the fix then reads the formatter's result instead of predicting it. The class is rare: it needs a default value, a tuple type, or an attribute or its arguments wrapped inside an indexer parameter.

**Unchanged (option B).** It costs nothing in code. The fix keeps a second owner of the join and writes a layout the formatter never gives the same brackets.

**Declaring a shape unsupported.**
- A parameter that spans lines: cannot be declared. The formatter produces the shape itself (`1 +⏎2` becomes `1⏎+ 2`, and s25 is split), which FMT-UNSUP-005 forbids. The check would be a prediction of the line-break phase, not a cheap check.
- A comment, directive, or disabled text inside an indexer's wrapped parameter list, from the `[` through the `]` excepting the leading trivia of the `[` and the trailing trivia of the `]`: it deletes nothing. The fix's guard goes away with this change anyway, and the formatter's check is `CanSafelyCollapseInteriorList`, which the argument-list and delimited-list joins share. It would refuse whole files that hold such a comment (rare: RH5035 reports it).

Under *Special cases do not grow the source*, a shape that deletes nothing is not declared. I name it here, and do not recommend escalating it.

**Simpler options.** None. There is no `Reihitsu.Core` helper that decides "the formatter keeps this list split": the formatter's result is the helper.

## Output questions

**shape — RH5419 · Expression style get-only indexers should be single lined — a block comment inside a wrapped parameter list that the formatter puts on one line**

This question is within the run's issue. The change doc says "Nothing else changes", and the spec-author handover says the old comment guard's inputs "keep their outcome". Both are false for this class. The drafted RH5419-004 also contradicts itself on it:
- its measure ("laid out as RH5419-003 states … would still span several lines") offers the fix;
- its explanation ("a parameter list that the formatter keeps on several lines is one FMT-BREAK-058 does not join: one that holds a comment …") reads as withholding it.

FMT-BREAK-058 does not join these lists, but FMT-BREAK-012, -013, -015, and -019 still put them on one line. The fix's result would not move the comment: it stays between the same two tokens (SHARED-FIX-003 holds), and the formatter keeps the result.

Input:

```csharp
class C
{
    int this[
        int a, /* c */ int b] => a;

    int this[int a /* c */, int b
        ] => a;

    int this[int /* c */ a, uint
                 b] => a;
}
```

Today (`scripts/apply-fix.sh RH5419`): each indexer is reported, and no code fix is offered.

**A (recommended):** each indexer is still reported, and the fix is offered and gives the formatter's output:

```csharp
class C
{
    int this[int a, /* c */ int b] => a;

    int this[int a /* c */, int b] => a;

    int this[int /* c */ a, uint b] => a;
}
```

**B:** unchanged. The fix stays withheld for any comment, directive, or disabled text inside a wrapped list, as a requirement of its own.

Why A: one boundary, the formatter's, is the purpose of the change. With the fix's own join gone, the guard no longer protects anything. It would refuse input the formatter already rewrites safely (`sdd/policy.md`, *Code-fix coverage*: "a fix that refuses inputs it could rewrite safely is still worth narrowing").

B changes nothing visible, so it needs no answer. The cost is that the second statement of the trivia condition stays.

Under A, the change doc lists this as a second visible output change, and RH5419-004's explanation sentence is narrowed to the lists the formatter actually leaves on several lines. Under B, the old first MUST of RH5419-004 returns. The comment cells c6, d1, d3, d5, d8, e1, e3, e4 above are the members to pin under either answer.

The spec author's question (a parameter that spans lines: withheld) stands as written. I agree with its recommendation A.

## Internal choices

- **Spec wording.** Whatever the answer, RH5419-004's sentence that defines "a parameter list that the formatter keeps on several lines" should be stated by its outcome (the formatted list still spans lines), not as "one FMT-BREAK-058 does not join". As written, the two differ for the comment class. Recommend correcting it once the answer is in. It changes no output beyond the answer.
- **Measure through detached `FormatNode`, apply through the document.** This already exists today; the change only makes FMT-BREAK-058's join part of the detached measure. I recommend no change in structure. The code-fix tests on the real path cover the agreement (FC-028).

## Issue goals

The issue (thoenissen/Reihitsu#2141) is `agent-filed`.

- **Drop option B, "move the formatter's boundary".** The maintainer already decided that boundary (`sdd/changes/2026-12/indexer-parameter-list-join.md`, *Decisions*, "A parameter that spans lines"). Dropping it changes no visible output.
- **Correct the Motivation's claim** that the fix "is withheld only for a comment, a directive, or disabled text (RH5419-004)". It is stale and incomplete: RH5419-004 also withholds wherever the formatted indexer still spans lines, such as a multi-line literal or a wrapped expression. No output effect.
- **Option A's "the fix's own join goes away and it formats through the formatter only"** is a prescribed implementation. Its unstated side effect is the comment class above, which becomes offered unless a guard is kept. That is the output question, not a goal to drop.

## Architecture findings

**Two components own the same decision.**
- The components: the RH5419 code fix's `JoinParameterList` and `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`, and the formatter's `LineBreakListRewriter.VisitBracketedParameterList` (FMT-BREAK-058, with FMT-BREAK-012/013 for a list it does not join).
- The shared decision: whether and how an indexer's wrapped parameter list is put on one line.
- They disagree in both directions:
  - the spanning-parameter class: the fix joins, the formatter keeps (s01, s24, the issue's input, and the rest of the table above);
  - the comment class: the fix is withheld, the formatter gives one line (c6, d1, d5, e1).

This is the run's own subject. The change resolves the first direction by design; the second depends on the output question. The class is rare, and option A is itself the refusal, so *Refuse the class first* and the requested change coincide.

## Follow-up candidates

_None._

- The formatter keeps `int[⏎]` inside a parameter (s10). That is specified: FMT-BREAK-054 excludes the gaps inside a rank specifier, and FMT-BREAK-015 excludes nested bracketed constructs.
- The formatter relocates a `/** */` comment written behind code inside a parameter list (t1, d7). That is FMT-DOC-001.
- No other code fix calls `LineBreakTriviaUtilities.JoinGaps` (`rg`), so no second fix joins on its own here.

The fixtures under `/tmp/sk2141/` have been deleted. Every input is quoted inline above, and the reproduction commands are `scripts/apply-fix.sh RH5419 <dir>` and `scripts/format.sh --force <dir>`, the latter run twice.
