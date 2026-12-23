Role: skeptic
Commit: 4516f49
Verdict: output question

Two output questions (1 and 2 below), next to the open one of 02. The rest of the draft holds. Question 1 decides whether SHARED-JOIN-003 can be built as written, so it comes first.

`main` means this branch's production code (`main`'s at dedcf31). "Prototype" means a throwaway clone in which `JoinedConstructUtilities.IsTuple` also names `TupleTypeSyntax`; it is deleted. Its outputs show reachability and stability and are no source for expected test values (FC-035). In inline shapes, `⏎` is a line break.

# thoenissen/Reihitsu#2120

## Premise

Real. A build reaches it through the three analyzers, the CLI through whole-document formatting. On the issue's input, `scripts/apply-fix.sh --diagnostics-only` gives `no-diagnostic` for RH5408, RH5401, and RH5419 (LF and CRLF), and `scripts/format.sh` writes `public int P { get; set; }`, `int R => 1;`, `int this[int i] => i;`. The code agrees: `IsEligibleSimpleAutoProperty` asks `CanJoinSignatureOntoAccessorList`, which wants a one-line signature; RH5401 and RH5419 compare lines only from the name or the `]` on. It is a gap of the rules' own construct (P11).

## Mechanism and candidates

_N/A_ (behavior change). For the head, the dispatch is `JoinedGapUtilities.GetGap`, `ListElementInteriorJoinRewriter`, the list layouts, and FMT-BREAK-100. I put one line break into every gap of 19 heads (168 fixtures: array, nullable, pointer, generic, qualified, `global::`, tuple, nested tuple, function pointer with `managed` and `unmanaged[…]`, `ref readonly`, explicit interface specifier, several modifiers) and formatted them. On `main`, tuple types apart, these gaps are kept:

| Gap | Kept |
|---|---|
| Inside an array rank specifier | `int[⏎]`, `int[⏎,]`, `int[,⏎]`, also behind `?`, behind a function pointer, and as a type argument |
| A function-pointer type at the top of the head | `delegate⏎*`, `delegate*⏎<`, `delegate*⏎managed`, `managed⏎<`, `unmanaged⏎[`, `[⏎Cdecl`, `Cdecl⏎,`, `,⏎SuppressGCTransition`, `⏎]`, `]⏎<` |
| The same type as a type argument | only `Cdecl⏎,`, `,⏎SuppressGCTransition`, `⏎]`; every other gap measured there is joined |
| Every other gap of the 19 heads | joined |

So 02's list of kept gaps ("between the calling conventions, inside an array rank specifier, and in a type argument list around one of these") misses the gaps next to a function-pointer type's `delegate`, `*`, `managed` or `unmanaged`, and `<`. The spec's examples stay right.

**Whether a gap is joined is no property of the gap.** `Func<⏎string, int>` is joined, but in `Func<int[⏎],⏎string>` the line break behind the comma stays, because the list holds an element that stays on two lines.

## Breaking inputs

Classes: FC-003, FC-004, FC-005, FC-007, FC-010, FC-013, FC-015, FC-019 to FC-021, FC-027, FC-028, FC-030, FC-044. Matrices that apply: *Trivia in a gap*, *Parents of the handled node* (tuple type), *Cost on the analyzer path* (only if the head walk becomes a per-gap model). The change removes no token, moves no declaration, and picks no element.

Candidates, each under LF and CRLF:

- **Head gaps, RH5408, RH5401, RH5419 (indexer: also `this⏎[`)**: behind a modifier, between two modifiers, type to name, on either side of the `.` of an explicit interface specifier, inside its type arguments, in front of `<`, `?`, `*`, `[` of a rank, in front of a type argument list's `>`, behind `ref` and `readonly`, inside a tuple type (behind `(`, on either side of the comma, between element type and name, in front of `)`), two wrapped gaps at once. The fix results for a modifier, type to name, `ref`, and `<` are pinned in RH5401's and RH5419's tests behind a wrapped arrow; the reports are not (none found).
- **Trivia in a head gap**: `// c`; `/* c */` in front of the line break; `/* a⏎b */` across it; `/** c */`; a comment on its own line; `#pragma`; `#if`/`#endif` with and without disabled text; `/* c */` with no line break (not a wrap). For a modifier written in a conditional group (`#if DEBUG⏎public⏎#else⏎internal⏎#endif⏎int R { get; set; }`), `format.sh` refuses the file (`a comment or directive behind a modifier`); answer 3A reports it without a fix. That is the member of this class people are most likely to write.
- **Not in the head**: a line break, a comment, or a directive behind an attribute list, and an `#if` in front of the first modifier.
- **RH5401**: the head wrapped and the expression wrapped too (reported, no fix).
- **Tuple type, parent axis**: field, attributed field, local, `for` declaration, parameter, attributed parameter, lambda parameter, return type, `ref` return, indexer parameter, conversion operator, event, delegate, using alias, base type, constraint, cast, `typeof`, `default`, array creation, object creation, invocation type argument, type test, recursive pattern type, `out` declaration, `foreach`, interpolation hole, conditional, collection element, nested tuple. I formatted all of them with the prototype: joined, stable on a second pass, the same under CRLF. A `cref` over two lines in a `///` comment stays as written. None found for most; the FMT-BREAK-100 example covers eleven.
- **Tuple type with trivia inside an expression**: `// c`, own-line comment, `/* x⏎y */`, `#if`, `#pragma`, each with two and with three elements. The three-element layout is question 1 of 02.
- **What a joined tuple type changes around it, by unchanged requirements**; the change doc shows only the parameter list. Measured on `main` and with the prototype:
  - `class D((int A,⏎int B) p) : Base2(p)`: `main` puts `: Base2(p)` on a line of its own, afterwards it stays on the line (FMT-BREAK-087).
  - `(int X,⏎int Y) S1 { [Obsolete] get; set; }`: `main` writes the accessors on five lines, afterwards `(int X, int Y) S1 { [Obsolete] get; set; }` (FMT-BREAK-024), as for `int⏎S2 { [Obsolete] get; set; }` today.
  - `N(new List<(int A,⏎int B)>(), 1)` and `s is Dictionary<(int A,⏎int B), int> ? 1 : 2`: `main` stacks them, afterwards one line.
- **Node-level entry points (FC-028)**: `ReihitsuFormatterHelpers` derives `RootConstruct.JoinedConstruct` from `WidthConstructSurroundings`, which asks `IsTuple`; a target inside a tuple type must give the document's result.

Existing tests that change and are updated, not duplicated (`scripts/test.sh` on the prototype): formatter 12 of 13360 — `TupleLayoutTests.SpecExampleTheConstructsAroundAWrappedTuple`, `WrapByWidthListTests.SpecExampleATupleTypeStays`, `IndexerParameterListJoinTests.SpecificationExampleLineBreakInsideAParameterThatThePhaseJoinsDoesNotKeepTheListSplit`, and nine in `NestedListInParameterAlignmentTests`; analyzer, filter RH3, RH5, RH20, RH4116, 2 methods of 11521 cases — RH5419's `VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix` and `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines`. With the reports, also (read, not run) RH5419 `VerifyLineBreakBetweenThisAndTheOpeningBracketIsNotReported`. The nine alignment tests pin the column of a tuple element that is no longer wrapped; the alignment stays reachable only behind a comment inside an expression, so they are rebuilt on that shape or on a construct that still wraps.

I found nothing that breaks up a head again: with `--max-line-length 70`, no line of nine long heads was broken in front of the name or in front of the initializer's value.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5401, RH5408, RH5419 | must change |
| Code fixes RH5401, RH5419 | must stay: they already format, measure, and ask `FindUnsupportedSyntax` |
| Code fix RH5408 | must stay; it follows the analyzer's eligibility |
| Fix All | must stay; needs a scenario with a wrapped head |
| Formatter, line-break phase | must change (tuple type; with 1A, two more type shapes) |
| Formatter, precheck | must stay |
| `Reihitsu.Core` | `CanJoinSignatureOntoAccessorList` serves RH5408 only and loses its one-line condition, or goes; its 17 tests in `SyntaxNodeUtilitiesTests` follow |
| Rule pages | must change, as drafted; with 1B, "the type … on one line" is not true of a kept line break |
| Specs outside the diff | see *Internal choices* |

## Refuse option

- Not reporting the heads, or not joining tuple types: refused by the maintainer's answers.
- Declaring a comment inside a tuple type in an expression unsupported: already decided. FMT-UNSUP-024's `Why` records that the maintainer kept a type inside an expression formatted, and `00-lead.md` confirms the wrap of `new List<(int A, // c⏎int B)>()`. No escalation 10.
- The tuple join itself costs one node kind in `IsTuple`, plus one in `GetTokensThatEndLines` if 02's question gets A.
- **Simpler option for the head: question 1, option A.** When the formatter joins every gap of a head, SHARED-JOIN-003 becomes "two neighbouring tokens of the head stand on different lines", one line check. Naming the function-pointer type and the array rank specifier in the same formatter predicate did it: all 168 heads came out on one line. (A rank specifier that holds a size, `new int[⏎3]`, has to be left out.) It removes the "keeps" half of SHARED-JOIN-003, RH5408-001, RH5408-002, RH5408-005, and RH5401-004, and their function-pointer examples.

## Output questions

**1 · Formatter, and RH5408 · Simple auto-properties should be single lined, RH5401 · Expression style get-only properties should be single lined, RH5419 · Expression style get-only indexers should be single lined — a line break inside a function-pointer type or between an array type's brackets**

Input:

```csharp
using System;

unsafe class C
{
    public int[
        ] A { get; set; }

    delegate*
        <int, void> B { get; set; }

    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> D { get; set; }

    Func<int[
         ],
         string> E { get; set; }
}
```

Before (`main`): the formatter leaves it unchanged, and RH5408 reports none of the four.

After, A (recommended): the formatter joins these line breaks wherever such a type stands, RH5408 reports all four, and the formatter and the fix give:

```csharp
using System;

unsafe class C
{
    public int[] A { get; set; }

    delegate*<int, void> B { get; set; }

    delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> D { get; set; }

    Func<int[], string> E { get; set; }
}
```

After, B: unchanged and not reported, as today.

The neighbours:

| Input (`⏎` is a line break) | After, A | After, B |
|---|---|---|
| `delegate*<int,⏎void> F { get; set; }` (the formatter joins it today) | RH5408, fix: `delegate*<int, void> F { get; set; }` | the same |
| `delegate*⏎<int, void> G => null;` | RH5401, fix: `delegate*<int, void> G => null;` | not reported |
| `int[ // c⏎] H { get; set; }` (the formatter refuses it) | RH5408, no fix offered | not reported |
| `int[⏎] x = null;` as a local | `int[] x = null;` | unchanged |
| `new int[⏎3]`, brackets that hold a size | unchanged | unchanged |

Why A: every line break in front of the name is then treated alike, as every other part of a type is joined already.

For the lead: A also ends the case of question 4 of 01 (accessors behind a line break that stays), because no line break in a head stays. A changes FMT-BREAK-054 and FMT-BREAK-076 (whose example shows `delegate⏎*<int, void>` kept) and FMT-INDENT-012 (calling conventions). It takes in the recorded candidate `int[⏎]` and `squad/deferred/function-pointer-type-head-line-breaks.md`, which already recommends the join and which this independent run sights again. With B, see *Architecture findings*.

**2** is under thoenissen/Reihitsu#2124.

Question 1 of 02 is well formed, and I agree with A. `scripts/format.sh` on `main` confirms its reason: `var t = (1, // c⏎2, 3);` gets one element per line. One neighbour to add, unnamed there: with a comment inside a nested tuple type, `new List<((int A, // c⏎int B) X, int Y)>()`, A puts `int Y` on a line of its own as well; B leaves the input unchanged.

## Internal choices

- **Name the consequences in the change doc.** Section 1 shows only the parameter list. Add the base list behind a primary constructor and the attributed accessor list (*Breaking inputs*). They follow unchanged requirements, so they are no question; the PR's reviewer should see them. Recommended.
- **Statements the diff leaves stale.** FMT-BREAK-015 and FMT-BREAK-056 still say that FMT-BREAK-015 joins the gap between a tuple element's type and its name in a tuple type; FMT-BREAK-054 says the gaps inside a rank specifier are not joined, while FMT-BREAK-100 joins them inside a tuple type (`(int X, int[⏎] Y)`, "at any depth"). Point them at FMT-BREAK-100. No output differs.
- **Stated by cause or as a list (question 12).** No new requirement is a list of cells. SHARED-JOIN-003's cause, "the formatter joins the gap", is right as a goal, but the analyzer cannot decide by it. With 1A, restate it as the line check. FMT-BREAK-097, FMT-BREAK-100, and RH5401-004 are stated by cause.
- **Decisions 3 to 6 of `00-lead.md`** follow their answers; I found no input on which a stated reason gives another output.

## Issue goals

Both options of the issue concern only the gap between type and name; the maintainer's answers widen it. The PR should say that the run also changes the formatter. No goal is dropped.

## Architecture findings

**"The formatter joins this gap" has two owners.** The formatter decides it across `JoinedGapUtilities`, `ListElementInteriorJoinRewriter`, the list layouts, and FMT-BREAK-100, partly from the other gaps of the type (`Func<int[⏎],⏎string>`). SHARED-JOIN-003 makes three analyzers decide the same, and `Reihitsu.Analyzer` references `Reihitsu.Core` only, not the formatter. For a gap with a comment it even asks what the formatter would do to other text. That is a model of a computed result (FC-044): each kept cell it misses is a diagnostic that never goes away (FC-013, SHARED-DIAG-010), and each joined cell it misses is this issue again. The way out:

- **1A** removes the decision instead of sharing it. Recommended.
- With **1B**, refuse by a cheap check on the cause: a line break inside a function-pointer type or an array rank specifier, and every line break of a type argument list or a function-pointer type around one, does not count. This stays silent for `delegate*<int,⏎void> F`, which answer 1A reports, so that row of question 1 then goes to the maintainer as well. Do not build the per-gap model.

**Cleanup next to the change**: `squad/deferred/joined-accessor-list-condition-three-copies.md` names the RH5408 analyzer, whose eligibility this run rewrites; `findings.md`, *Scope*, lets the run take it in and delete the entry. The lead decides.

## Follow-up candidates

_None._ With 1B, the function-pointer entry of the deferred register gets a sighting, and `int[⏎]` an entry.

# thoenissen/Reihitsu#2124

## Premise

Partly real. The issue's own input is not reported, but `scripts/format.sh` refuses it: `A.cs(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.` The output the issue quotes no longer occurs, as `00-lead.md` states. What remains real: accessors on several lines behind a kept line break (after 1A, no input holds one) or in front of a wrapped initializer value.

## Mechanism and candidates

_N/A_ (behavior change).

## Breaking inputs

Classes as above. The new area is RH5408 next to a wrapped initializer value:

- The value as object, collection, and array initializer, collection expression, raw string (plain and interpolated), verbatim string, lambda with a block, query, switch expression, conditional, and chain, each with `=⏎value`, with a wrapped accessor list, and with neither (not reported). I formatted all eleven kinds: the value always starts on the line of the `=`, so the third bullet of RH5408-001 asks for nothing the formatter does not do.
- A comment or a directive inside the value: question 2.
- `int A⏎{⏎get;⏎} = // c⏎1;`: not reported, refused by the formatter. Pinned by `VerifyCommentBetweenEqualsAndInitializerValueIsNotReported`.
- A wrapped head next to each silencing comment of RH5408-003 (`get; // c`, `P // c⏎{`, `} // c⏎= 5`): not reported. None found.

Tests that flip by requirement (read, not run): `VerifyWrappedSignatureAutoPropertyIsNotFlagged`, `VerifyAutoPropertyWithMultiLineInitializerIsNotFlagged`, `VerifyPropertyThatIsNotSimpleOrCannotBeJoinedIsNotReported` (member `B`), and `VerifyMultiLineInitializerValueWithTrailingCommentIsNotReported` (`= 1⏎+ 2 /* note */;` behind a wrapped accessor list). The last one becomes reported without a fix: only the wrapped value kept it silent, and RH5408-003 silences a comment in front of the `;` only at a line break. The spec does not show it; add the example to RH5408-005.

## Surfaces

As above.

## Refuse option

The issue's option B (not reported) is refused by answers 3A to 5A. For question 2, refusing is option B: no code, and the diagnostic stays silent.

## Output questions

**2 · RH5408 · Simple auto-properties should be single lined — a comment inside the initializer's value**

Input:

```csharp
using System.Collections.Generic;

class C
{
    public Dictionary<int, string> A
    {
        get;
        set;
    } = new Dictionary<int, string>
        {
            // The default name
            [0] = "none"
        };

    int B
    {
        get;
        set;
    } = N(/* first */ 1, 2);

    static int N(int a, int b) => a;
}
```

Before (`main`): neither is reported. The formatter already puts the accessors on the line of the name.

After, A (recommended): both are reported, from the first modifier or the type to the `;`, and the fix gives:

```csharp
using System.Collections.Generic;

class C
{
    public Dictionary<int, string> A { get; set; } = new Dictionary<int, string>
                                                     {
                                                         // The default name
                                                         [0] = "none"
                                                     };

    int B { get; set; } = N(/* first */ 1, 2);

    static int N(int a, int b) => a;
}
```

After, B: neither is reported, as today.

A directive inside the value is treated like the comment. The neighbours, the same under both options:

| Input (`⏎` is a line break) | Today and after |
|---|---|
| `int D { get; set; } = N(/* first */ 1,⏎2);` | not reported: the only line break is inside the value |
| `int E⏎{⏎get; // c⏎set;⏎} = 1;` | not reported |
| `int F⏎{⏎get;⏎set;⏎} = // c⏎1;` | not reported |

Why A: the comment stays inside the value, and what the value looks like says nothing about the accessors, as you decided for its line breaks.

For the lead: the draft keeps B, because RH5408-003 says "inside its initializer". It is a question all the same: that requirement's `Why:` (the join would move the comment into the line) does not hold for a comment inside the value, and until now nearly every such value was silent for its line breaks anyway. The draft makes the comment alone decide whether a property like `A` is reported, against the reason of answer 5A. RH5408-003 would then keep only the comment in front of the value.

## Internal choices

_None_ beyond those above.

## Issue goals

- The issue's option A "offers the fix" on its literal input. Dropped by answer 3A: the formatter refuses the input. The change is visible and answered; the PR should say so.
- "Reports the list span": replaced by answer 4A, the whole declaration.

## Architecture findings

As above.

## Follow-up candidates

_None._
