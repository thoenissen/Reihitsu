Role: skeptic
Commit: a852867
Verdict: output question

The change can proceed after the batch. Question 1 must be reworded before it goes out: its reason does not match the code. Questions 2 and 6 get one more option each, and question 7 is new. Questions 3, 4, and 5 can go out as `01-spec-author.md` words them.

The issue is `agent-filed`; its "Decided by round 8" lines are agent text and were treated as proposals. No prompt text carried an intended fix.

How the outputs were produced: "today" is `scripts/apply-fix.sh` on the branch. Outputs of a changed behavior come from the same script in a throwaway worktree (since deleted), where the analyzer also registered `MultiLineDocumentationCommentTrivia` and, for the custom elements, the fix moved blocks. All runs gave the same result under LF and CRLF, with no `parse-error`, `invalid-result`, or `line-ending-drift`; every fixture compiles (`scripts/compile-fixture.sh`). The outputs show what each option means; expected test values are derived from the spec, not from them (FC-035).

## Premise

Real, both parts. Callers: the analyzer in a build or IDE, and the RH8309 code fix.

- `/** */`: the analyzer registers `SingleLineDocumentationCommentTrivia` only. `/** <remarks>R</remarks> <summary>E</summary> */` on a field: `no-diagnostic`.
- Custom elements: `CreateReorderChanges` swaps only the elements whose names are in the order; every other element keeps its slot. The issue's input gives the order the issue reports.
- The issue's reason "no canonical `/** */` rewrite exists" does not support withholding the fix. The RH8309 fix writes no layout: it swaps the elements' text as written and leaves everything between them (RH8309-004). With only the analyzer's registration changed, the unchanged fix sorted all of these correctly: elements on separate ` * ` lines, elements that span several lines, elements on one line, elements that share a line with `/**` or `*/`, and lines without a leading `*`. RH8309-008's `Why:` and the change doc ("A fix would have to write a layout for the `/** */` comment, and none is defined") state this wrong reason.

## Mechanism and candidates

_N/A._

## Breaking inputs

Classes that reach the change: FC-003, FC-007, FC-008, FC-009, FC-015, FC-016, FC-026, FC-027, FC-031, FC-033, FC-034, FC-035, FC-046. The matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, and *Converted type* do not apply: no code token, declaration, or built node changes.

No member below fails the draft spec. Expected results follow the recommended options; "analyzer" cells follow RH8309-001, -002, -003, -009.

**`/** */` comments, reporting** — no existing test covers any of these:

| Candidate | Expected |
|---|---|
| elements on one line; on separate lines; one element spanning several lines; lines without a leading `*` | reported once, on the first element out of order |
| starts behind code: `int D; /** ... */` with the declaration on the next line, and on the same line (`int F; /** ... */ int G;`) | reported |
| followed by `// note`, then the declaration | reported (a comment that only follows does not detach) |
| blank line, then another `/** */`, then the declaration | reported in both |
| `// note` or `#pragma` between it and a later documentation comment | not reported (009) |
| on an accessor; in a method body; behind an attribute list; on a parameter; on a local function; on a namespace; behind the last member | not reported (009) |
| on a class with a primary constructor, and on a positional record (the compiler runs trivia actions twice there) | reported once. `///` is pinned by `VerifyElementOutOfOrderOfPositionalRecordIsReportedOnce` and `VerifyElementOutOfOrderOfClassWithPrimaryConstructorIsReportedOnce` |
| on an enum and an enum member | reported |
| in order; a custom element; a nested element | not reported |
| documentation mode `None` | not reported; `///` is pinned by `VerifyNoDiagnosticsWhenDocumentationModeIsNone` |
| text or an XML comment beside the elements | reported, no fix. `///` is pinned by `VerifySpecificationExampleWithholdsFixForTextAndNodesBesideTheElements` |
| an element without an end tag of its own | reported, no fix (SHARED-DOC-017). `///` is pinned by `VerifySpecificationExampleWithholdsFixForElementsWithoutEndTag` |

**`/** */` comments, fix:** withheld alone; a `///` comment next to it on the same declaration is fixed, in both orders of the two; Fix All over a document that holds both kinds leaves `/** */` as written. With 1C: sorted, except behind code (withheld today and in the trial run), as a later comment, and beside text.

**Custom elements, fix** — `VerifyFixSortsTheElementsAroundACustomElement` and `VerifyCustomElementBetweenCanonicalElementsStaysPinnedWhileCanonicalElementsAreReordered` pin the old result and change; for the rest, none found:

| Candidate | Expected |
|---|---|
| custom element behind the first, a middle, and the last sorted element (at least three sorted elements) | moves with that element |
| two in a row, also two identical ones (FC-026); empty and closed by an end tag; spanning several lines | one block, as written |
| opening the comment, alone and together with a second one further down | the opening one stays, the other moves |
| blank `///` line before it; behind it; both | inside the block moves, behind it stays |
| `&#32;` between the element and its custom element | moves with the block |
| text between an element and its custom element | no fix (RH8309-005) |
| CRLF; a second application of the fix | same result; no diagnostic left |

**Cost (FC-046):** a comment with several thousand sorted and custom elements; one declaration with several thousand `/** */` comments in its leading trivia. The second matters because `CommentPositionUtilities.IsDocumentingComment` scans the leading trivia again for every comment; its own summary tells a caller that checks every comment to get the position once.

**FC-031:** the inline comment and summary in `CreateReorderChanges` and the summary of `CanReorderElements` describe the pinned slots.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH8309 | must change |
| Code fix RH8309 | must change (custom elements; with 1A also a refusal of `/** */`) |
| Fix All | must stay `BatchFixer`; the scenario needs a `/** */` comment and a custom element |
| `Reihitsu.Core` | not involved; `XmlDocumentationElementOrderingUtilities` keeps the order and the name comparison |
| Formatter | not involved. The order is content, which it keeps without judging, so SHARED-DIAG-010 allows the diagnostic; no FC-013 or FC-014 |
| Rule page | question 5; `create-rule-doc` forbids both additions ("not written on the rule page at all") |
| Specs | RH8309-008 and the change doc need another reason, or fall away (question 1) |
| Tests | the two tests named above change; the rest is added |
| Other rules | not involved. RH8304, RH8305, RH8307, and RH8308 judge layout and stay with `///` |

## Refuse option

- **`/** */`:** refusing the report is 1B. Refusing only the fix (1A) costs more than offering it (1C): one extra condition, a requirement, and tests, against none in the fix. `/** */` documentation is rare: no `.cs` file under `src/` holds one.
- **Custom elements:** withhold the fix when the comment holds a custom element. This is one condition in `CanReorderElements`; RH8309-010 and questions 3 and 4 fall away. The requested change costs about 20 lines in `CreateReorderChanges`, no new type. The class is rare: no file under `src/` has a custom top-level element; `thoenissen/Scruffy` was not checked. RH8309-005 already refuses text beside an element for the same doubt (what it belongs to). It takes a fix away that is offered today, so it is visible and stands as 2C.
- **Declaring a shape unsupported:** no option. The formatter handles neither case specially, so nothing would be deleted.

## Output questions

**1 · RH8309 · XML documentation elements must follow a prescribed order — `/** */` comments** (replaces question 1 of `01-spec-author.md`)

Input:
```csharp
class C
{
    /** <remarks>R</remarks>
     * <summary>E</summary> */
    int A;

    /** <remarks>R</remarks> <summary>E</summary> */
    int B;

    /**
     * <remarks>
     * R
     * </remarks>
     * <summary>
     * E
     * </summary>
     */
    int D;

    int F; /** <remarks>R</remarks> <summary>G</summary> */ int G;
}
```

Before (`main`): not reported.

After, A: all four `<summary>` elements are reported, no fix offered:
```csharp
class C
{
    /** <remarks>R</remarks>
     * {|RH8309:<summary>E</summary>|} */
    int A;

    /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
    int B;

    /**
     * <remarks>
     * R
     * </remarks>
     * {|RH8309:<summary>
     * E
     * </summary>|}
     */
    int D;

    int F; /** <remarks>R</remarks> {|RH8309:<summary>G</summary>|} */ int G;
}
```

After, B: not reported, as today.

After, C (recommended): reported as in A, and the fix gives the following. The comment behind `int F;` gets no fix, like a `///` comment behind code today:
```csharp
class C
{
    /** <summary>E</summary>
     * <remarks>R</remarks> */
    int A;

    /** <summary>E</summary> <remarks>R</remarks> */
    int B;

    /**
     * <summary>
     * E
     * </summary>
     * <remarks>
     * R
     * </remarks>
     */
    int D;

    int F; /** <remarks>R</remarks> {|RH8309:<summary>G</summary>|} */ int G;
}
```

Why C: the fix only swaps the elements as they are written and lays nothing out, so it works for `/** */` exactly as for `///`.

Note for the lead, not for the question: the issue reports A as chosen in round 8, with the reason that no `/** */` rewrite exists. The trial run shows that this reason does not hold for this fix, so the maintainer should see C with its real output. With 1C, RH8309-008 falls away, RH8309-004 to RH8309-007 apply to both comment forms, and option 5B loses its second sentence.

**2 · RH8309 · XML documentation elements must follow a prescribed order — where the fix puts a custom element** (question 2 of `01-spec-author.md` with one more input member and one more option)

Add this member to the input; it is the common place of such an element, at the end:
```csharp
class D
{
    /// <summary>S</summary>
    /// <returns>R</returns>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <threadsafety static="true"/>
    int M(int a, int b) => a + b;
}
```

Before (`main`), and After, B, the fix gives:
```csharp
class D
{
    /// <summary>S</summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <returns>R</returns>
    /// <threadsafety static="true"/>
    int M(int a, int b) => a + b;
}
```

After, A (recommended), the fix gives:
```csharp
class D
{
    /// <summary>S</summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <threadsafety static="true"/>
    /// <returns>R</returns>
    int M(int a, int b) => a + b;
}
```

After, C: reported, and no fix is offered for a comment that holds a custom element.

Why A: unchanged from `01-spec-author.md`. This member shows its price: a custom element written last does not stay last. With 2C, questions 3 and 4 fall away as with 2B.

**6 · RH8309 · XML documentation elements must follow a prescribed order — a comment that documents nothing** (replaces question 6 of `01-spec-author.md`; falls away with 1B)

Input:
```csharp
using System;

class C
{
    int A
    {
        get
        {
            /** <remarks>R</remarks> <summary>E</summary> */
            return 1;
        }
    }

    [Obsolete]
    /** <remarks>R</remarks> <summary>E</summary> */
    int B;

    [Obsolete]
    /// <remarks>R</remarks>
    /// <summary>E</summary>
    int D;

    /// <remarks>R</remarks>
    /// <summary>E</summary>
    // An ordinary comment
    /// <summary>Documents F</summary>
    int F;
}
```

Before (`main`): the two `/** */` comments are not reported. The `<summary>E</summary>` of both `///` comments is reported; no fix is offered at `D`, and at `F` the fix sorts the upper comment, although it documents nothing.

After, A: as today.

After, B: all four `<summary>E</summary>` elements are reported.

After, C (recommended): none of them is reported.

Why C: the compiler discards all four comments, so none is documentation, and one rule for both forms is simpler than a difference between them.

Note for the lead: the `///` half is thoenissen/Reihitsu#1341 (open; its blocker #1139 is closed). C takes over only its RH8309 part. It needs the same check as A without the test for the comment form. No existing RH8309 test expects a report on a comment that documents nothing. If the `///` half should stay out of the run, A is the fallback.

**7 · RH8309 · XML documentation elements must follow a prescribed order — tag names in another case or namespace in `/** */`** (new; falls away with 1B)

Input:
```csharp
class C
{
    /** <Remarks>R</Remarks> <summary>E</summary> */
    int A;

    /** <x:remarks xmlns:x="u">R</x:remarks> <summary>E</summary> */
    int B;
}
```

Before (`main`): not reported. The same elements in a `///` comment are reported.

After, A (recommended): both `<summary>` elements are reported, as in a `///` comment.

After, B: not reported; the same elements in a `///` comment stay reported.

Why A: both comment forms compare tag names the same way; whether such a name counts at all is planned separately for both forms.

Note for the lead: RH8309-001 leaves these names uncovered, but registering `/** */` makes them newly reported, so the draft changes an output nobody decided. The separate plan is thoenissen/Reihitsu#1091 (open).

## Internal choices

- **Who decides "documents nothing".** `CommentPositionUtilities.IsDocumentingComment` and `GetDocumentingCommentsStart` already make the decision of SHARED-COMMENT-001. Recommend: use them, no new check in RH8309 (FC-015).
- **Reason for 1A.** If the maintainer picks A, RH8309-008's `Why:` and the change doc must state the maintainer's reason. "No canonical form is defined" describes the formatter, not this fix.
- **RH8309-009 and RH8309-010** are stated by their cause, not as lists; no member is missing. RH8309-008 names the comment kind, which is what the code can check; its `Why:` is the only problem.
- **RH8309-010's definition of a custom element**, "a top-level element whose name is not in the order", can be read to include `<Remarks>`, which the fix sorts as `<remarks>` today (`/// <Custom>`, `<Remarks>`, `<summary>` gave `<Custom>`, `<summary>`, `<Remarks>`). RH8309-001 leaves such names uncovered, but RH8309-010 refers to RH8309-004, which does not say so. Recommend one clause that takes RH8309-001's coverage of names.
- **RH8309-006** speaks of the comment's "first `///`"; with 1C it also has to cover `/**`.

## Issue goals

- "RH8309 reports the order in `/** */` and offers no fix": the first half serves the purpose; the second rests on a wrong reason. Visible, so it is question 1.
- "The rule page states both cases": contradicts `create-rule-doc` (withheld fixes and corner cases are "not written on the rule page at all"). Recommend dropping it; visible, so it is question 5.
- "Each input has a regression test" and the change doc: keep.

## Architecture findings

_None._

## Follow-up candidates

_None._ The `///` half of question 6 and the tag names of question 7 already have open issues (thoenissen/Reihitsu#1341 and thoenissen/Reihitsu#1091).
