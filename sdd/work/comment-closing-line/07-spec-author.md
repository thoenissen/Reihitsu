Role: spec author
Commit: 71dbeaa2a958cb1cc49b1d9412d5656993e5a456
Verdict: nothing changed — the last bullet of FMT-PIPE-029 still decides an output, and e1d71dc changed that output

My session carried background lines ("declare the shape unsupported in this work", "as recommended"). I did not use them.

## Answer

An input exists that the RH7101 fix passes, for which the question arises and the first field keeps its place. FMT-PIPE-029 and the change doc stay as they are, and `TargetWriteBackUtilities.StartsLineInLayout` is needed for the first field.

Input (compiles, `scripts/compile-fixture.sh`):

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ; /* d */ [System.Obsolete("a",
                               false)]
    private int _x, _y;
}
```

The fix is offered. Output with the code at e1d71dc~1:

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ; /* d */ [System.Obsolete("a",
                               false)]
    private int _x;
    [System.Obsolete("a",
                     false)]
    private int _y;
}
```

Output now (HEAD): the same, except that the second line of the first attribute list moves two columns to the left and is no longer aligned with `"a"`:

```csharp
    ; /* d */ [System.Obsolete("a",
                             false)]
    private int _x;
```

## Why the field keeps its place

1. In the document, the gap between the `;` of `D` and `[` holds no line break, so the question arises (`MayShareLineWithPrecedingMember`). It holds no comment over several lines, so FMT-UNSUP-026 does not refuse the input.
2. The structural phase removes the `;` behind the closing brace (FMT-STRUCT-031, `DeclarationClosingBraceSemicolonRemovalTransform`). The gap in the phases' tree is now the one between `}` and `[`, and it holds the line break behind `// c`.
3. The line-break phase starts no line there, because the gap holds a line break (FMT-BREAK-007). `/* d */` starts the line, `[` does not, and `/* d */` is no documentation comment. `StartsLineInLayout` answers `false`. `scripts/trace.sh` shows steps 2 and 3.
4. SHARED-FIX-017 does not withhold the fix: the field keeps its place, so the line of `/* d */` does not change.

The cause is a gap in the document that is not the gap the phases lay out: the token in front of it is removed, and an ordinary comment then stands between the line break and the target. The same happens in these variants, all run:

- the comment in front of the `;` on its line, with none behind it (`}⏎/* c */ ; [System.Obsolete]`);
- `/* c */` or a comment over several lines behind the brace, a `//` comment on its own line, or a `#pragma` in front of the `;`;
- an empty class, a struct, and an enum in front.

An attribute list on a line of its own, or another target whose first line the split leaves alone, is what keeps the fix offered. With the target on one line, the split changes the comment's line, and SHARED-FIX-017 withholds the fix.

## What this means for e1d71dc

The second layout that e1d71dc removed from `FormatSplitFieldInContext` was not reached only by the refused shape, as 06 says. It laid out exactly this case from the document column (FMT-PIPE-017). Without it, the first field keeps its document column while its other lines are aligned for the member column. This is a changed output that no answer and no requirement covers; FMT-PIPE-017 and FMT-PIPE-029 demand the old one.

For the implementer, as facts:

- The removed block, and the comment above `firstLineColumn` ("so one layout serves both"), rest on the wrong claim.
- No existing test covers the case: 06 reports the field-split tests as passing without the block. A regression test is needed first; the input above is its seed, and the variant `/* c */ ; [System.Obsolete("a",⏎false)]` a second one.
- The change doc's `Deleted` list names only the placement of a member behind such a comment, not the second layout, so it needs no correction.

## The member behind the target

I found no input for which that member keeps its place. By reading the code: the split keeps the target's `;` and its trailing trivia, so the gap stays the document's gap and holds no line break. The documentation-comment phase or the line-break phase then always starts the line of the member or of its documentation comment. `GetTokenBehind`, and the second call of `StartsLineInLayout`, seem to answer `true` always. This is a reading of the code with a few runs, not a full proof. I did not split the clause for it: the read stays for the first field, and one rule for both sides is the simpler text.

## How it was checked

- `scripts/apply-fix.sh RH7101` over 99 fixtures outside the repository, each under LF and CRLF: 43 one-line gaps, 33 with an attribute list or a value on lines of its own, 20 with aligned lines in the target, and the 3 compiled ones.
- The last three sets also ran with an export of e1d71dc~1. The 33 give the same output. Of the 20, four differ, under both line endings, always in the column of the first field's second attribute line. Of the 3 compiled ones, two differ in the same way; the third has no comment behind the line break, and its field starts the next line.
- `scripts/trace.sh` and `scripts/format.sh` on the compiled inputs. Whole-document formatting removes the `;`, so there `/* d */ [System.Obsolete("a",` starts a line of its own.

## Changed requirements

_None._

## Examples for the tests

The input and the e1d71dc~1 output above, for FMT-PIPE-029 and FMT-PIPE-017.

## Examples checked

- FMT-PIPE-029, the input above: compiles; the fix is offered; the output matches the requirement at e1d71dc~1 and not at HEAD.

## Output questions

_None._ The old output is demanded by unchanged statements (FMT-PIPE-017, and the last bullet of FMT-PIPE-029).

## Internal choices

- I did not add the counterexample to FMT-PIPE-029, because the task says to change nothing when one exists. Recommendation: add it as an example with the repair, since the requirement has no example of a first field that keeps its place, and that is how the case was missed.

## Follow-up candidates

_None._
