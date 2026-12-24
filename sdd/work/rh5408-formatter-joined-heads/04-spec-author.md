Role: spec author
Commit: 8a13714
Verdict: change doc written

Change doc: `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`, `Accepted`: every visible change it lists has an answer. One new output question is open (thoenissen/Reihitsu#2120, question 1). It does not block a test; the specs leave its case out.

This amendment carries out answers 1A, 2A, and 3A of batch 2 and decisions 7, 8, 9, 11, and 12. Work from this file, the specs, and 03; 02 is superseded as follows:

- **Function-pointer types.** Every example, reason, and internal choice of 02 in which the formatter keeps a line break in a head no longer holds. No line break of a head is kept, so RH5401-004 withholds no fix for one, and RH5408-002 has no head case.
- **SHARED-JOIN-003** no longer asks what the formatter joins: two neighbouring tokens of the head on different lines, nothing else.
- **RH5408-003** no longer keeps the rule silent for a comment inside the initializer's value (02, thoenissen/Reihitsu#2124, *Internal choices*). 03's question 2 and answer 2A replace it.
- **Tuple types with a comment** get one element per line (02, question 1, is answered with A).
- 02's *Changed requirements*, *Examples for the tests*, and *Examples checked* are replaced by the ones below. Its corpus result and its table of cases covered by an answer still hold (decisions 3 to 6).

The outputs of changed behavior come from a throwaway copy of the repository outside this tree, in which the formatter's join also names tuple types, function-pointer types, and rank specifiers without a size, and the three analyzers follow the specs. It is deleted. Expected test values come from the spec examples, not from it.

## thoenissen/Reihitsu#2120

### Changed requirements

- FMT-BREAK-102 — A function-pointer type and the brackets of an array type hold no line break — added (`formatter/line-breaks-joins.md`)
- SHARED-JOIN-003 — The head of a property or an indexer is wrapped when it spans several lines — added in this run, restated and retitled now
- FMT-BREAK-100 — A tuple is on one line or one element per line — changed: tuple types, and one element per line for a tuple type a comment keeps on several lines
- FMT-BREAK-097 — A tuple type is not broken because of its length — changed: an authored line break is no longer kept
- FMT-BREAK-076 — changed: its *other side* example no longer holds the function-pointer type
- RH5401-001, RH5401-003, RH5401-004 — changed: the head
- RH5419-001, RH5419-003, RH5419-004 — changed: the head, the gap between `this` and the `[`, and parameters with a tuple, function-pointer, or array type
- RH5408-001, RH5408-005 — changed: the head
- FMT-BREAK-014, FMT-BREAK-015, FMT-BREAK-031, FMT-BREAK-037, FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-058, FMT-BREAK-063, FMT-BLANK-019, FMT-INDENT-034, FMT-SPACE-043 — clarified: they name the new join or its owner, and FMT-SPACE-043 no longer names the calling conventions as a gap that stays. FMT-BREAK-083's sentence on lists that are no break points names the calling conventions
- FMT-BREAK-011, FMT-BREAK-024, FMT-BREAK-026, FMT-UNSUP-017 — rationale only
- FMT-INDENT-012 is unchanged: a comment still keeps calling conventions on several lines in a type inside an expression
- `sdd/formatter-architecture.md`, line-break phase row
- Rule pages RH5401, RH5408, RH5419: as 02 left them. The comment inside an initializer's value is a corner case and does not go on the page
- `squad/deferred/function-pointer-type-head-line-breaks.md` — deleted (decision 12)

### Examples for the tests

FMT-BREAK-102 (both examples), FMT-BREAK-100 (*tuple types in the positions a type can take*, *a comment keeps its line break*, and `box` in *constructs around a wrapped tuple*), FMT-BREAK-097, FMT-BREAK-058, FMT-BREAK-076 (*the other side*), SHARED-JOIN-003, RH5401-001, RH5401-003, RH5401-004, RH5408-001, RH5408-005, RH5419-001, RH5419-003, RH5419-004.

From the change doc, no requirement of their own: section 1, the base list behind a primary constructor (FMT-BREAK-087) and the attributed accessor list (FMT-BREAK-024); section 6, RH5108 and RH5109.

FMT-BREAK-102 and SHARED-JOIN-003 have no covering test yet, so `EveryRequirementOfAnEnforcedSpecIsCovered` fails until one is tagged.

Existing tests that flip, measured with the formatter project on the copy (19 of 13360 cases) — 12 are those 03 lists, and answer 1A adds:

- `OpeningBracketSpacingTests.GapThatKeepsALineBreakIsLeftAsWritten`, row *Calling convention*
- `TypePartJoinTests.SpecExampleTheSameTokensOfOtherNodesAreNotJoined` (FMT-BREAK-076's example) and `TypePartJoinTests.SameTokenOfAnotherNodeKeepsItsLineBreak`, row *Parameter list of a function-pointer type*
- `ZeroWidthTokenLineStartTests`: `ClosingBracketBehindOmittedArraySizeIsAContinuationLine`, `SeparatorBehindOmittedArraySizeIsAContinuationLine`, `ClosingBracketOfArrayCreationBehindOmittedArraySizeIsAContinuationLine`, `ClosingBracketOfSecondRankBehindOmittedArraySizeIsAContinuationLine` (SHARED-BLANK-008, FMT-INDENT-034). A bare line break there no longer reaches the indentation phase; a comment in an expression still does (`typeof(int[, // c⏎])`, the example of SHARED-BLANK-008)

In the analyzer project (filter `Formatting` or `Layout`), 8 methods flip, 10 of 10600 cases:

- RH5408: `VerifyWrappedSignatureAutoPropertyIsNotFlagged`, `VerifyAutoPropertyWithMultiLineInitializerIsNotFlagged`, `VerifyMultiLineInitializerValueWithTrailingCommentIsNotReported`, `VerifyPropertyThatIsNotSimpleOrCannotBeJoinedIsNotReported`
- RH5419: `VerifySpecificationExampleOfReportedAndUnreportedIndexers`, `VerifyLineBreakBetweenThisAndTheOpeningBracketIsNotReported`, `VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix`, `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines`

### Examples checked

Every added or changed example block of the specs and the change doc was extracted. `scripts/compile-fixture.sh`: all compile, except those with `unsafe class`, for which it reports only CS9401, because it compiles without `/unsafe`.

- FMT-BREAK-102, FMT-BREAK-100, FMT-BREAK-076: input to output matches on the copy; the second run changes nothing; today's `scripts/format.sh` leaves every output unchanged.
- FMT-BREAK-097, FMT-BREAK-058: the outputs are unchanged since 02 and stay unchanged on the copy.
- SHARED-JOIN-003, RH5401-001, RH5401-003, RH5401-004, RH5408-001 to RH5408-003, RH5408-005, RH5419-001, RH5419-003, RH5419-004: `scripts/apply-fix.sh` on the copy reports exactly the marked spans, gives the shown results, and offers no fix where the text says so, under LF and CRLF.
- Change doc: every *before* is today's output, every *after* the copy's, sections 3 to 5 through `scripts/apply-fix.sh`.

### Output questions

**1 · Formatter · a function-pointer type inside an expression, with a comment in its calling conventions or its parameter list**

Input:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition,
                                     MemberFunction]<int, void>)p;
        var b = (delegate*<int, // c
                           int, void>)p;
    }
}
```

Before (`main`): unchanged.

After, A (recommended):

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition,
                                     MemberFunction]<int, void>)p;
        var b = (delegate*<int, // c
                           int,
                           void>)p;
    }
}
```

After, B:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition, MemberFunction]<int, void>)p;
        var b = (delegate*<int, // c
                           int, void>)p;
    }
}
```

After, C: unchanged, as today.

The neighbours, the same under every option:

| Input (`⏎` is a line break) | After |
|---|---|
| `(delegate*<int, // c⏎void>)p`, two elements | unchanged |
| `(delegate* // c⏎unmanaged⏎[Cdecl]<int, void>)p`, a comment outside the two lists | `(delegate* // c⏎unmanaged[Cdecl]<int, void>)p` |
| `delegate*<int, // c⏎int, void> P { get; set; }`, a declaration's type | refused as unsupported syntax, as today |
| `new Dictionary<int, // c⏎int, string>()`, a type argument list | unchanged, as today |

Why A: a tuple type that a comment keeps on several lines gets one element per line, as you decided, and these lists read the same way.

Requirement IDs (for the lead): FMT-BREAK-102, FMT-BREAK-014. Why it is a question: answer 1A joins the line breaks inside a function-pointer type, which read literally gives B; the reason of answer 3A gives A; FMT-BREAK-014 keeps such a parameter list as written today, which gives C. No answer showed such a list with a comment that the formatter does not refuse. FMT-BREAK-102 decides the calling conventions only where none of their gaps holds a comment, and leaves the parameter list to FMT-BREAK-014, which is unchanged. The join of FMT-BREAK-100, extended to the whole function-pointer type, gives B, so until the answer the implementation must not touch the parameter list of such a type. Inside a tuple and in a `for` header, FMT-BREAK-100 and FMT-BREAK-099 already give B.

**Cases drafted as covered by an answer** — for the lead to confirm and record:

| Case | Drafted as | Answer it follows |
|---|---|---|
| `int[⏎]` or a function-pointer type as an indexer's parameter type | joined; RH5419 offers its fix | 1A, *wherever the type stands* |
| `new int[3][⏎]`: the second brackets hold no size | joined | 1A: only brackets that hold a size stay |
| A comment inside an array's brackets in an expression (`typeof(int[ // c⏎])`) | the line break stays, the type's other gaps are joined | 1A and FMT-BREAK-001 |

### Internal choices

- FMT-BREAK-102 holds both the function-pointer type and the array brackets. Alternative: extend FMT-BREAK-054; rejected, because lists of gaps in which a comment is refused name FMT-BREAK-054, and a comment between the brackets is not refused in an expression.
- The parameter list of a function-pointer type stays with FMT-BREAK-014 and FMT-BREAK-015, which already join it.
- FMT-BREAK-015 no longer claims the gap between a tuple element's type and its name; FMT-BREAK-100 owns every gap of a tuple type (decision 8).

### Architecture findings

_None new._ Decision 11 is carried out: the analyzers need no formatter knowledge. `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` in `Reihitsu.Core` serves RH5408 only and states a one-line condition the spec no longer has.

### Follow-up candidates

**The brackets of an implicitly typed creation** (`new[⏎] { 1, 2 }`, `stackalloc[⏎] { 1, 2 }`): the formatter keeps the line break, while with 1A it joins `new int[⏎] { 1, 2 }`. These brackets belong to no array type, so 1A does not name them, and no spec states them. It damages no user code; `no corpus hit` in this repository's `src/`; `thoenissen/Scruffy` is not available here.

- A (recommended): `new[] { 1, 2 }` and `stackalloc[] { 1, 2 }`, as with an element type.
- B: unchanged.

## thoenissen/Reihitsu#2124

### Changed requirements

- RH5408-001, RH5408-002, RH5408-003, RH5408-005 — changed: line breaks, comments, and directives inside the initializer's value hide nothing and stay; a comment in the head does not silence the rule
- SHARED-JOIN-003 — as above, bullet on comments and directives

### Examples for the tests

RH5408-001 (third example), RH5408-002, RH5408-003 (all three blocks), RH5408-005 (*a line break, a comment, and a directive inside the initializer's value*, and the last example with `Sum` and `Branch`), SHARED-JOIN-003 (second example). Change doc, section 5, the table of neighbours.

`Sum` in RH5408-005 is the example of decision 9. 03 lists the existing tests that flip.

### Examples checked

As for thoenissen/Reihitsu#2120. Also run on the copy: a value whose `#if` group stands inside it is reported, and the fix leaves the disabled text as written.

### Output questions

_None._ One case is drafted as covered by an answer, for the lead to confirm and record: a comment inside the value at a place where the formatter refuses it (`= true ? // c⏎1 : 2;` behind a wrapped accessor list) is reported, no fix offered. It follows answer 2A for the report and decision 9 for the withheld fix (SHARED-FIX-010).

### Internal choices

- A comment between the `=` and the value's first token counts as *in front of the value* and keeps the rule silent, on one line too, as today.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 366 passed, 1 failed: the missing coverage of FMT-BREAK-102 and SHARED-JOIN-003 named above.
- Code fixes that format a function-pointer type or array brackets with a line break: the 119 rules of RH20xx, RH21xx, RH3xxx, RH51xx to RH59xx, and RH71xx with a code fix were run with `scripts/apply-fix.sh` on one fixture, on this tree and on the copy. Changed, each only by the join: RH3004, RH5101, RH5102, RH5107, RH5108, RH5109, RH5111, RH5301, RH5305, RH5308, and RH5401 and RH5419, which now offer a fix. No `not-converged`, `no-progress`, `invalid-result`, or `line-ending-drift`. The change doc names them in section 6.
- Corpus: with every join of this run, formatting `src/` and `tests/` changes one file, `RH4115LocalVariableCasingAnalyzerTests.cs`, as 02 found; its four method heads were shown to the maintainer. The function-pointer and array joins change none.
