Role: skeptic
Commit: 89fe326
Verdict: #1827: output question; #1739: output question

Both rules are worth making and the draft is sound in its main lines. Two new output questions (9, 10) come from a conflict with SHARED-COMMENT-012 and from an unsupported-shape option nobody has named; question 8 is supported by a run. Three spec statements are wrong or overlap and need an amendment that changes no output.

⏎ stands for a line break.

## thoenissen/Reihitsu#1827

### Premise

Real. Callers reach it: the analyzer runs on any file, and the fix formats through `FormatNodeInDocumentAsync`. Neither RH6006 nor RH5201, RH5203, RH5101, RH5102, or RH5112 reports the break in front of the `(` (`scripts/apply-fix.sh --diagnostics-only <rule>` on a file with an attribute, `: base⏎(4)`, `Foo⏎(4)`, `[with⏎(4)]`, `c.Bar⏎(1)⏎.Bar(2)`, and `class D() : B⏎(4)`).

One exception to "nothing reports it": RH5305 reports the whole collection for `[with⏎(4)]`, and also for `[F⏎(1)]`, because its brackets stand on different lines and its element shares their lines. It does so today for every element and next to RH5118 (`[with(4⏎), 1]` gets both), so answer 1A stands. It does not report `with⏎(4)` in a collection that is wrapped correctly.

The formatter owns the join for every construct of 1A (FC-014 does not apply). For attributes I ran all owners: assembly, type, type parameter, parameter, lambda, lambda inside an argument, local function, member, accessor, return and field target, enum member, generic attribute, `global::` name. `scripts/format.sh` joined every one, and a second pass changed nothing.

### Mechanism and candidates

_N/A_ (new rule). Dispatch: `AttachedPartGapUtilities.StartsAttachedPart` (`ArgumentListSyntax` under `InvocationExpressionSyntax`, `ObjectCreationExpressionSyntax`, `ImplicitObjectCreationExpressionSyntax`, `ConstructorInitializerSyntax`, `PrimaryConstructorBaseTypeSyntax`, `WithElementSyntax`) plus `AttributeArgumentListSyntax`.

### Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-027, FC-030, FC-043, FC-046.

"None found" holds for every row unless a test is named; the tests of RH5115 and RH5118 pin other tokens.

| # | Input | Expected | Source |
|---|---|---|---|
| 1 | `(` of each construct of RH5124-001, each attribute owner above | reported; fix joins | RH5124-001; the formatter side of the call constructs is pinned by `ArgumentListLineStartTests` |
| 2 | *Trivia in a gap*: none, blank lines, `//`, `/* */`, `/** */`, `#pragma`, `#if` with disabled text; trailing the name, on a line of its own, in front of the `(`; for a call and for an attribute | reported, fix only without trivia | RH5124-002, RH5124-006 |
| 3 | A comment that spans lines in the gap | question 9 | – |
| 4 | `Foo /* c */ (4)`, `[A /* c */ (1)]` | not reported | RH5124-002 |
| 5 | Every gap inside the list with each kind of trivia, the empty list `M⏎( /* c */ )` included | no fix outside a chain | RH5124-007 |
| 6 | In a chain: `c.Foo⏎(1, // one⏎2)⏎.Foo(3)` | no fix (SHARED-FIX-017). The RH5115 fix is withheld for the same chain behind an index, and is offered when `// one` has a line of its own | RH5124-007 |
| 7 | An argument that holds a shape the formatter refuses, such as `M⏎(F // c⏎(1))`; for a chain, one anywhere in the chain | no fix | SHARED-FIX-010 |
| 8 | Lambda from the line of the `(`: shift left, none, right; brace that lands exactly in the statement's column, and one column left of it | moved as one piece, or formatted | RH5124-004 |
| 9 | Raw, verbatim, and interpolated strings over several lines as an argument | text and value unchanged; one result for both line endings | RH5124-004 |
| 10 | List inside a `for` header and inside a tuple: `for (; i < F⏎(1,⏎2);)`, `(F⏎(1,⏎2), 3)` | one line, `F(1, 2)` (see thoenissen/Reihitsu#1739, *Whole-list joins*) | FMT-BREAK-099, FMT-BREAK-100 |
| 11 | Chain with `?.`, `!`, an index between the calls, and a chain in a `for` header or an interpolation | laid out as the RH5115 fix does | RH5124-005 |
| 12 | Object creation as a chain's root, with and without an initializer; a list nested deeper in the root: `(Make⏎(4)).Foo()⏎.Foo()`, `new B(Get⏎(3)).Foo()⏎.Foo()`, `$"{M⏎(4)}".Trim()⏎.Trim()` | the first is question 8; the nested ones only the list | RH5124-004 |
| 13 | `Make⏎(1)⏎(2)`, nested lists, two lists in one chain; Fix All over each | both corrected | RH5124-003, FC-008 |
| 14 | `M⏎(1⏎, 2)`, `M⏎(⏎1, 2⏎)` | one application clears RH5124, RH5125, RH5101, RH5102, RH5118 | FC-007 |
| 15 | `void M⏎(int a)`, tuple, cast, `typeof⏎(int)`, `default⏎(int)`, `checked⏎(a)` | not reported | RH5124-001 |
| 16 | 1,000 calls in one file; deeply nested calls | linear | FC-046 |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | new |
| Code fix, Fix All | new |
| `Reihitsu.Core` | `AttachedPartGapUtilities` decides the constructs and must keep its answers; its summary names RH5115 and RH5116 as its only analyzers and goes stale (FC-031) |
| Formatter | output must stay. The remark of `ListElementInteriorJoinRewriter` "no analyzer rule reports such an interior wrap" goes stale for an attribute's `(` |
| RH5105, RH5115, RH5116, RH5118 | must stay |
| Rule doc, package README | new, in the draft |

### Refuse option

- Withhold the RH5124 fix when an argument spans lines from the line of the `(`, as RH5105-005 does for a parameter. Refused class: a lambda as the argument, which is common. Answer 3A shows it with a fix, so this is not open.
- No chain fix, list only: answered by 3A.
- Declare a comment in front of an attribute's `(` unsupported: question 10.

Simpler option for the arguments that span lines: see *Internal choices*, item 1.

### Output questions

**8 · supported, with one more input.** I recommend A. `scripts/apply-fix.sh RH5115` on `new B(1+2)⏎[0].Add(3+4)⏎.Add(5)` already lays out and formats the chain behind an object creation, its initializer included, and leaves `(Make(1+2)⏎[0]).Add(3+4)⏎.Add(5)` unaligned, exactly the boundary of A. `scripts/apply-fix.sh --diagnostics-only RH5201` confirms that both `.Add(5)` are reported under B. Show the initializer as well, because A also formats it:

```csharp
var z = new B
    (1+2) { X = 1+2 }.Add(3+4)
         .Add(5);
```

After, A (output of `scripts/format.sh`):
```csharp
var z = new B(1 + 2)
        {
            X = 1 + 2
        }.Add(3 + 4)
         .Add(5);
```

After, B:
```csharp
var z = new B(1+2) { X = 1+2 }.Add(3+4)
         .Add(5);
```

**9 · RH5124 and RH5125 (new) · Opening parenthesis of an argument list must not start a line; Comma must be on same line as previous argument — behind a comment that spans lines**

Input:
```csharp
class C
{
    void M()
    {
        Foo /* fo
            ur */ (4);
        Foo
            /* fo
            ur */ (4);
        Bar(1 /* o
            ne */ , 2);
        Bar(1
            /* o
            ne */ , 2);
    }

    void Foo(int a)
    {
    }

    void Bar(int a, int b)
    {
    }
}
```

Before (`main`): not reported. `reihitsu-format` refuses the file.

After, A (recommended): only the second `(` and the second comma are reported, without a fix:
```csharp
        Foo /* fo
            ur */ (4);
        Foo
            /* fo
            ur */ {|RH5124:(|}4);
        Bar(1 /* o
            ne */ , 2);
        Bar(1
            /* o
            ne */ {|RH5125:,|} 2);
```

After, B: all four are reported, without a fix:
```csharp
        Foo /* fo
            ur */ {|RH5124:(|}4);
        Foo
            /* fo
            ur */ {|RH5124:(|}4);
        Bar(1 /* o
            ne */ {|RH5125:,|} 2);
        Bar(1
            /* o
            ne */ {|RH5125:,|} 2);
```

An attribute behaves like the call under both options.

Why A: RH5305 judges such a comma in a collection expression this way, since a comment belongs to the line it starts on; the first `(` and the first comma then stand on the line of the code in front of them.

*For the lead, not part of the question:* the draft chose B (RH5124-002, RH5125-002, and the change doc show the first form as reported). That contradicts the unchanged SHARED-COMMENT-012, which says that a token behind such a comment does not start a line, and RH5305-002, which applies it to a comma. Neither new spec names SHARED-COMMENT-012. The draft's precedent is RH5115, which reports `x /* o⏎ne */ [0]`. Both precedents were run: RH5115 reports, RH5305 does not report `1 /* o⏎ne */ ,` but reports the form on a line of its own. Answers 2B and 5A do not settle it: their reasons (the same mistake to a user; matches RH5305; the formatter refuses the file) point both ways.

**10 · `reihitsu-format` and RH5124 (new) · Opening parenthesis of an argument list must not start a line — declare a comment or a directive in front of an attribute's parenthesis unsupported**

Input:
```csharp
using System;

class C
{
    [Obsolete // old
        ("old")]
    int Foo() => 1;

    [Obsolete /* old */ ("old")]
    void Bar()
    {
    }
}
```

Before (`main`): the file is formatted; the parenthesis of the first attribute stays on its own line:
```csharp
using System;

class C
{
    [Obsolete // old
     ("old")]
    int Foo()
    {
        return 1;
    }

    [Obsolete /* old */("old")]
    void Bar()
    {
    }
}
```

After, A (recommended): the file is unchanged, and the CLI reports it, as it does for a call:
```text
error: C.cs(5,15): unsupported syntax: a comment or directive in front of an argument list, an element access, or a null-forgiving operator. The file was left unchanged.
```
No longer offered on such code: the fixes that format the code holding the attribute, such as those of RH3202, RH3203, and RH3208 on the member or local function, RH5506 on the attribute list, RH7101 on the field, and RH5201 on a chain with such an attribute on a lambda. RH5124 still reports the first parenthesis without a fix. Declared in this work.

After, B: the formatter stays as it is.

Under both options, RH5124 reports the first parenthesis and not the second, as already answered.

Why A: calls and attributes then behave alike, and a comment there is rare. It buys: the formatter's rule to keep the line break in front of an attribute's parenthesis, and the exception that lets RH5124 report a layout the formatter keeps.

*For the lead (escalation 10):*
- Span: the gap from the attribute name's last token to the `(` of its `AttributeArgumentListSyntax` — the trailing trivia of the one, the leading trivia of the other —, on one line or several, as FMT-UNSUP-014 has it for the other lists. Excepted: everything inside the parentheses and elsewhere in the attribute list.
- It deletes the second paragraph of FMT-BREAK-107, the RH5124 sentence of SHARED-DIAG-010, and the attribute's separate treatment in RH5124-002, and it reverses a bullet of FMT-UNSUP-014 that excludes the attribute. I found no production code it deletes: the guard in `ListElementInteriorJoinRewriter.CanJoin` serves other gaps. If the spec clauses do not count as what a declaration must delete (`sdd/policy.md`), B is the answer without asking.
- The fixes withheld were measured on a shape already refused in the same place (`[Obsolete(nameof // old⏎(C))]`): RH3202, RH3203, RH3208, RH5506, and RH7101 offered none. RH7101 and RH5506 offer none today either when the comment shares a line they change. RH3202, RH3203, RH3208, and RH5201 are offered today for `[Obsolete // old⏎("old")]`.
- No hit in `src/`; Scruffy was not available here.

### Internal choices

1. **How an argument that spans lines follows the parenthesis.** A list whose break stands behind the parenthesis already gets the exact result RH5124-004 shows: `scripts/apply-fix.sh RH5101` on `Run(⏎x =>⏎{ … })` with the two shifts of the spec example keeps `int  y = x` in the first call and formats the second, and it turns `F(⏎1+2,⏎3)` into `F(1+2,⏎3)` aligned. So the formatter's layout-only mode (FMT-PIPE-035) can do the whole move. A fix that shifts the later lines itself would be a second owner of that move. Recommendation: the layout-only mode stays the one owner, and the handover's "the implementation has to move such an argument's later lines" is not a requirement on the fix.
2. **RH5124-004 states an exception by the wrong relation.** "does not belong to an object creation that is the root" can be read to include a list nested in the root, `new B(Get⏎(3)).Foo()⏎.Foo()`. The cause is that the list is the argument list *of* that object creation. Recommendation: say that, and add `new B(Get⏎(3))` to the other side.
3. **FMT-BREAK-107 is broader than the code.** "A comment, a preprocessor directive, or disabled text in that gap keeps the line break" is false where another shape is refused: `[Obsolete /* o⏎ld */ ("old")]` is refused ("code behind the closing line of a comment that spans several lines", FMT-UNSUP-026), and so is a `#region` there on a member ("a region directive inside a member", FMT-UNSUP-023). Recommendation: except an input the formatter refuses. Moot on 10A.
4. **FMT-BREAK-107 and FMT-BREAK-015 overlap.** For an attribute inside a list element (`M([A⏎(1)] int a)`), FMT-BREAK-015 joins the same gap and does not name it among the gaps of other owners. Recommendation: FMT-BREAK-015 names FMT-BREAK-107 as the owner, as it names FMT-BREAK-039; its closing "No analyzer rule reports these wraps" is then true again.

### Issue goals

- "Join the `(`", with a fix withheld for trivia in the gap: changed by answer 3A (the fix lays out the list or the chain). Visible, decided.
- The construct list lacks the attribute: widened by 1A. Visible, decided.
- The open overlap with thoenissen/Reihitsu#892: gone; RH5115 leaves the `(` to this rule.

### Architecture findings

None in the code today. Two decisions would get a second owner if copied: which chain a part belongs to (`AttachedPartLineBreakCodeFixProviderBase.FindChainNodeWithLinks`, which knows only bracketed lists) and which gaps of a list hold a comment (`GapsContainCommentOrDirective`, private to the RH5118 fix, needed by RH5118, RH5124, and RH5125). Reuse or move them.

### Follow-up candidates

- RH5115 and RH5116 report a token behind a comment that spans lines (`x /* o⏎ne */ [0]`), against SHARED-COMMENT-012. Only on 9A. No damage to user code; `no corpus hit` in `src/`, so a case for the deferred register.

## thoenissen/Reihitsu#1739

### Premise

Real. RH5102 reports the list only when two arguments share a line, and RH5305 only the collection around a `with(4⏎, null)` whose brackets stand on different lines and whose element shares their lines; neither names the comma. The formatter moves the comma for every construct of 4A and, inside an interpolation, an index, a query, and a conditional expression, gives the same layout as elsewhere (second pass unchanged).

The refusal the draft relies on holds for every kind of trivia in front of the comma: `scripts/format.sh` refused a `//`, a `/* */` on its own line, one that spans lines, `#pragma`, `#if` with disabled text, a comma in an attribute, a `/** */` in an attribute, and one in an interpolation hole, each with "a comment or directive between a list element and the comma behind it".

### Mechanism and candidates

_N/A_ (new rule). Dispatch: the separators of `ArgumentListSyntax` and `AttributeArgumentListSyntax`, as in the RH5118 analyzer.

### Breaking inputs

Classes: FC-003, FC-004, FC-005, FC-007, FC-008, FC-013, FC-015, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-046.

**Whole-list joins — the spec is wrong here.** RH5125-004 says "The list never becomes one line". In a `for` header and in a tuple expression it does. `scripts/apply-fix.sh RH5118` on the same lists, LF and CRLF:

```csharp
class C
{
    void M(int[] xs)
    {
        for (var i = F(1
                       , 2
                       ); i < 3; i++)
        {
        }

        var t = (F(1
                   , 2
                   ), 3);
        var u = xs[F(1
                     , 2
                     )];
    }

    int F(params int[] v)
    {
        return 1;
    }
}
```

gives `for (var i = F(1, 2); i < 3; i++)`, `var t = (F(1, 2), 3);`, and, for the index, `F(1,⏎2)` on two lines. `scripts/format.sh` gives the same. The output is decided by FMT-BREAK-099 and FMT-BREAK-100, which take precedence over FMT-BREAK-012, so this is no question, but the statement, its reason, and "every further argument at the start of its own line" need the exception. State it by its cause: where the formatter joins every authored line break of the construct around the list. The sentence was taken over from RH5107-003, where it is wrong as well (*Follow-up candidates*).

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | Comma below its argument in each construct of RH5125-001; alone on its line, in front of the next argument, touching it | reported | none found |
| 2 | One, two, and three misplaced commas; only the first, the middle, or the last of three | one diagnostic each; one application corrects all | none found |
| 3 | *Trivia in a gap* in front of the comma, each kind and line | reported, no fix; a comment that spans lines is question 9 | formatter refusal: the FMT-UNSUP-009 tests |
| 4 | Trivia in every other gap of the list and in the leading trivia of the `(` | no fix | none found |
| 5 | Comment behind the name: `F // note⏎(1⏎, 2)` | fix offered (*Internal choices*, 1) | RH5118: `CommentBehindTheInvokedNameKeepsTheFix` |
| 6 | `F /* note */ (1⏎, 2)`, `/* note */ F(1⏎, 2)`, `F(1⏎, 2); // sum` | no fix (SHARED-FIX-017) | none found |
| 7 | The `for` header, the tuple, the index, the interpolation | as above | none found |
| 8 | Lambda as the first, the middle, and the last argument; shift left, none, right; brace in the statement's column and one left of it | moved as one piece, or formatted | none found |
| 9 | Raw, verbatim, and interpolated strings over several lines in front of and behind the comma | value unchanged | none found |
| 10 | Nested: `M(M(1⏎, 2)⏎, 3)`, `M(M(1⏎, 2), 3)`; Fix All | every comma corrected | none found |
| 11 | `M(1⏎, 2)⏎.Foo()` inside a chain | only the list changes | none found |
| 12 | Commas of a parameter list, a tuple, an initializer, an index, a type argument list, an attribute list (`[A⏎, B]`) | not reported | none found |
| 13 | 1,000 commas, each on its own line; deep nesting | linear | none found |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer, code fix, Fix All | new |
| `ConstructPartsCodeFixUtilities` | `GetArgumentParts` already covers both lists |
| Formatter, RH5102, RH5107, RH5118, RH5305, RH5307 | must stay |
| Rule doc, package README | new, in the draft |

### Refuse option

Withhold the fix in a `for` header and a tuple: costs a guard and buys nothing, because the formatter already gives the right layout there. Not recommended. No other refusal is open.

### Output questions

Question 9 above covers the comma. Otherwise _None._

### Internal choices

1. **RH5125-005 leaves one side of its boundary unstated.** It withholds the fix for a comment in the leading trivia of the `(`, but does not say what a comment behind the name does. RH5118-004 says that such a comment does not withhold the fix, and `scripts/apply-fix.sh RH5118` on `F // note⏎(1⏎);` offers it, while `F⏎/* note */ (1⏎);` and `F /* note */ (1⏎);` get none. Answer 6A ("what the RH5118 fix does for the same lists") decides it as the same. Recommendation: add the clause and the example.

### Issue goals

- "With the same exceptions as RH5107 (SHARED-JOIN-001)": dropped by 5A; visible, decided.
- "Insert the comma directly behind the previous argument": replaced by laying out the list (6A); visible, decided.

### Architecture findings

See thoenissen/Reihitsu#1827.

### Follow-up candidates

- RH5107-003 says "A list in parentheses always gets this layout, never a single line". `scripts/apply-fix.sh RH5107` on `((int a⏎, int b) => a, 3)` and on the same lambda in a `for` header gives `(int a, int b) => a` on one line, as FMT-BREAK-099 and FMT-BREAK-100 demand. Only the spec sentence is wrong, no output; it is small enough to correct with the RH5125-004 sentence.

## Whole run

- Requirement lists checked (question 12): the constructs of RH5124-001 and RH5125-001 are complete against the dispatch types, and the spec states the cause (the attached-part predicate plus the attribute). The other three boundaries that miss a member are RH5125-004 (single line), FMT-BREAK-107 (refused trivia), and RH5124-004 (object creation).
- The change doc follows the specs, so the amendments on 8, 9, 10, and the single-line statement apply there too.
- No rule page text contradicts these findings.
- The spec author's compile checks were not repeated.
