Role: spec author
Commit: fff72b7
Verdict: change doc written

Spec diff, change doc `sdd/changes/2027-01/array-initializer-element-lines.md` (`Draft`), and the RH5310 rule page are written. The issue's report of a maintainer decision was treated as a proposal; batch 1 decides its case.

## Changed requirements

**New numbers:** the draft needs one new `FMT-*` number, **FMT-BREAK-108** (the ledger on this branch ends at FMT-BREAK-107), and no `SHARED-*` number.

- FMT-BREAK-108 — An element that spans several lines gives every element of its array initializer a line of its own — added (1A, 2A)
- FMT-BREAK-046 — the exception that only a row moves the element behind it is removed; the lines of the elements are left to 021 and 108 — changed
- FMT-BREAK-021, FMT-BREAK-038, FMT-BREAK-063, FMT-BREAK-077, FMT-BREAK-095, FMT-BREAK-104, FMT-PIPE-014 — "the author's line breaks between elements stay" now ends where an element spans several lines — changed
- RH5310-005 — the fix puts every element on its own line when one spans several lines in the code the fix gives — changed
- RH5310-002 (3A: reports as before), RH5310-006, two non-goals of RH5310 — text, reasons, and examples — clarified
- `sdd/formatter-architecture.md`, row `LineBreakPhase` — follows FMT-BREAK-108

Rule page `documentation/rules/RH5310.md`, *How to fix it*:

- Old: `You decide how the elements are distributed over the lines between the braces.`
- New: `You decide how the elements are distributed over the lines between the braces, as long as each of them stands on one line. When an element spans several lines, the code fix puts every element on a line of its own.`

## Examples for the tests

FMT-BREAK-108 (three pairs), FMT-BREAK-104 (array `e`), RH5310-005 (the jagged array, the single inner creation, the elements), RH5310-006 (`d`). Sections 1 to 6 of the change doc hold further cases with both sides.

Not shown as a pair, only stated: FMT-BREAK-108 under FMT-BREAK-044 (interpolation before C# 11) and in a `for` header.

## Examples checked

How the new outputs were made: in a scratch copy outside the repository, FMT-BREAK-108 was tried out, and every new output is what that copy wrote. It is no part of the branch. *Before* is the output of `main`'s production code.

- FMT-BREAK-108 and sections 1 to 5 of the change doc: `scripts/format.sh --force`, twice; the second run changes nothing, on `main` and in the copy. `scripts/compile-fixture.sh`: all 72 files, inputs and outputs, compile.
- FMT-BREAK-104: the output matches and compiles.
- RH5310-002, -005, -006: `scripts/apply-fix.sh RH5310` on every marked example of the spec, in the copy: each of the 15 pairs gives the block shown, and the withheld ones give `no-fix-offered`. All compile except the one that is about the missing type `Missing` (CS0246, intended).
- RH5310-006, `d`: fix offered on `main`, `no-fix-offered` in the copy. RH5310-006 is unchanged in what it asks.
- Change doc section 7: `scripts/apply-fix.sh` with 18 rules on an array with an object initializer, on `main` and in the copy; the 12 named there change, RH5102, RH5303, and RH5305 do not. My inputs for RH3004, RH5112, and RH5205 were not reported, so these three are unchecked and not named.
- Stale examples: every `csharp` and `text` block of `sdd/specs` was scanned for an array initializer with an element over several lines and another one on its line, and the 219 blocks with an array in them were formatted by `main` and by the copy. Stale outputs were those of FMT-BREAK-104 and RH5310-005 only; both are updated. `d` in RH5310-002 is an input and stays.
- `scripts/test.sh --project architecture`: 374 pass, 1 fails: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers FMT-BREAK-108 yet.
- Existing formatter tests run in the copy: 11 of 15570 fail, all on expected outputs with an element behind a multi-line one: `MultiLineRawStringElementMovesWithItsOpeningQuotes`, `LineBreakInsideAVerbatimStringMakesTheInitializerMultiLine`, `ElementBehindAMultiLineImplicitArrayCreationInAJaggedArrayStaysOnTheBracesLine`, `ElementBehindAMultiLineArrayCreationInAJaggedArrayStaysOnTheBracesLine`, `ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpread`, `SpecExampleConstructsAroundAQueryAreLaidOutAroundSeveralLines`, rows `if statement, array initializer` and `while statement, array initializer` of `ConstructOutsideAForHeaderIsNotStacked`, row `Array initializer` of `OrderByClauseLayoutTests.ClauseIsJoinedInsideAConstructThatIsLaidOutAroundTheQuery`, and rows `Implicit array` and `Two-dimensional array` of `QueryInAnInitializerOrACollectionGetsOneClausePerLine`. Of the 18521 analyzer tests with `Formatting` or `RH5310` in their name, 4 fail, for the same reason: `ArrayCreationsOfAJaggedArrayAreFixedEachByItsOwnFix`, `ElementsOnSeveralLinesMoveAsAWhole`, `FormatterPutsTheBracesOfArraysAndRowsOnLinesOfTheirOwn`, `FormatterKeepsArraysWhoseBracesAreInPlace`. No test pins row 2 of output question 1.

## Output questions

**1 · Formatter · array initializers — an element behind a comment that starts its line**

Principle: when every element of an array gets a line of its own, does an element leave a comment in front of it that starts the line?

- **A (recommended)** — no: the comment and the element stay on their line.
- **B** — yes: the element goes to the line below the comment.
- **C** — as today: only an element directly behind a multi-line row goes below its comment.

| Row | Comment in front of | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| 1 | an element, other than row 2 | stays on the comment's line | as before | below the comment | as before |
| 2 | a one-line row directly behind a multi-line row | below the comment | on the comment's line | as before | as before |
| 3 | a multi-line row | below the comment | as before | as before | as before |
| 4 | a comment behind the comma on its line: `1, /* c */ 2` | decided in batch 1 (question 1, row 11; question 2, row 4) | the element on the line below | as A | as A |

The rows are complete: the gap in front of the element holds a line break in front of the comment (1 to 3) or none (4), and the element is a multi-line row or not. Where the comment is a `//` comment or spans several lines, the element is on a later line already or the file is refused.

Rows 1 and 2, input:

```csharp
var a = new object[]
        {
            new X { A = 1 },
            /* two */ 2
        };
int[,] b = {
               {
                   1,
                   2
               },
               /* second */ { 3, 4 }
           };
```

Before (`main`), and after, C:

```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            },
            /* two */ 2
        };
int[,] b = {
               {
                   1,
                   2
               },

               /* second */
               { 3, 4 }
           };
```

After, A:

```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            },
            /* two */ 2
        };
int[,] b = {
               {
                   1,
                   2
               },
               /* second */ { 3, 4 }
           };
```

After, B:

```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            },

            /* two */
            2
        };
int[,] b = {
               {
                   1,
                   2
               },

               /* second */
               { 3, 4 }
           };
```

On the fix of RH5310: under A it is now offered for row 2, where it was withheld, because the line with the comment no longer changes; under B it is withheld for row 1 as well; under C nothing changes.

Why A: such a comment labels the element, and `new List<X> { … }` and `[ … ]` keep the two together. The draft is written on A: FMT-BREAK-108 (*A comment keeps its line* and the second example, `r`), and the last cases of sections 4 and 6 of the change doc.

**2 · RH5310 · Braces of multi-line array initializers should be on their own lines — the sentence on the rule page**

Before and after: the old and new sentence above. Why: the old one is no longer true for the code fix. Alternative B: `You decide how elements that each stand on one line are distributed over the lines between the braces.`, without naming what the fix does.

## Internal choices

- A requirement of its own (FMT-BREAK-108) instead of a longer FMT-BREAK-046: the two decisions have different reasons. Alternative without a new number: both in FMT-BREAK-046.
- FMT-BREAK-108 reads an element of a part a code fix keeps as the part keeps it, so RH5310's fix leaves `new X { A = 1 }, null` on one line, as today. Alternative: count the lines formatting would write; rejected, the fix would then separate elements that look like one-line elements in its result.
- RH5310-006 gets the newly withheld fix only as an example and an explanation: its unchanged statement and SHARED-FIX-017 already ask for it.
- The change doc replaces the entry *Only a row moves the element behind it* of `region-column-nested-rows.md`; that doc is history and is not edited.

## Follow-up candidates

_None._
