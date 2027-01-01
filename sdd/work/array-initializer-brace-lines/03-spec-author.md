Role: spec author
Commit: 0793b26
Verdict: change doc written

The maintainer has answered nothing; the change doc stays `Status: Draft`, and the spec stands on the recommended options. Files: `sdd/specs/analyzer/RH5310.md`, `sdd/changes/2027-01/rh5310-array-initializer-braces.md` (*Visible output changes* now lists cases 1 to 7 under the numbers of the questions), and FMT-BREAK-046 in `sdd/specs/formatter/line-breaks-lists-expressions.md`. The rule page is unchanged.

Decisions carried out, each re-derived from the specs and the real output:

- Decision 1, all five points of `02-skeptic.md`: correct. Point 2 has two consequences it does not name: a comma in front of an `#endif` stays (FMT-STRUCT-020), and removing the comma of `2, // two` changes the comment's line, so SHARED-FIX-017 withholds the fix. The second is in RH5310-006 and in question 5.
- Decision 2, SHARED-FIX-019: correct. With the check switched off, the fix was offered for a comment in front of `new[]` below `=`, behind `=`, in front of an argument, and in front of the `=` itself; with it, for none of them.
- Decision 3: correct. Today `scripts/format.sh` leaves `new[] { @"a⏎b" }` on one line for U+0085, U+2028, and U+2029. With `LineEndingUtilities.IsLineTerminator` in `HoldsLineBreak`, it lays out all three, a second pass changes nothing, and the RH5310 fix converges; without that change the fix is offered and changes nothing. So the implementer's formatter fix has to come with the rule.

One output of `01-spec-author.md` was wrong: option B of question 3. See *Internal choices*.

## Changed requirements

- RH5310-001 — An opening brace that shares its line is reported — changed (initializers without elements, example)
- RH5310-003 — Only an initializer that spans several lines is reported — changed (line terminators, U+2028 example)
- RH5310-005 — The fix lays out the braces of the whole array — changed (last comma, brace below `new[]` inside a list element, initializers without elements; three examples)
- RH5310-006 — When a comment or a directive withholds the fix — changed and retitled (stated by cause: the formatter's refusal, a changed line, a misplaced comment in front; blank line above a comment; seven examples)
- FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own — clarified (every line terminator counts inside a token; example)

`Uses` of RH5310 gained FMT-BLANK-011, FMT-STRUCT-020, SHARED-FIX-010, and SHARED-FIX-019.

## Examples for the tests

RH5310-001, RH5310-002, RH5310-003, RH5310-005, RH5310-006; RH5310-004 through the examples of RH5310-001 and RH5310-002. FMT-BREAK-046: the new U+2028 example, with U+0085 and U+2029, is the regression test of decision 3.

## Examples checked

RH5310 is not built. A throwaway prototype of the analyzer and the fix, in a clone outside the repository, ran the examples. Its fix is built like the RH5305 fix: `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, `MisplacedCommentUtilities`, `FindUnsupportedSyntax`. The clone also held the change of decision 3.

- RH5310-001 to RH5310-003, RH5310-005, RH5310-006 (22 inputs, 12 results) — `apply-fix.sh --diagnostics-only RH5310`, `apply-fix.sh RH5310`, `compile-fixture.sh`: every marked position matches, every result matches character for character, every withheld fix is `no-fix-offered`, all compile.
- Change doc (13 inputs with results) — the same commands: matches, compiles.
- Rule page example — not re-run; neither the page nor the behavior it shows changed.
- FMT-BREAK-046, U+2028 example — `format.sh` in the clone, twice: matches, second pass unchanged.
- `format.sh` on the results: no change to the lines of a brace, apart from RH5111's `=`, the withheld cases, and a tuple the formatter wraps around the array.
- Diagnostics of today's rules on the question inputs, for *Before* — all analyzers of the assembly run over them by a throwaway script.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as before, because the rule and its tests do not exist yet.

## Output questions

How each shown output was checked: all options A with the prototype above. B of 1, 2, 6, and 7 with a switched prototype. B of 3: the input unchanged, and the output of today's RH5111 fix, run. B of 4: the input unchanged. B of 5: derived from the outputs of A, array by array. Inputs stood in a method of a class and compile; `y` is an `int` parameter, `Use` takes `params object[]`, and `X` has a property `A`.

Text to post:

---

A new analyzer rule is proposed in issue #2001. The formatter already puts the braces of a multi-line array initializer on lines of their own, but no rule reports them. Question 1 is the rule itself; questions 2 to 7 settle its details and apply only if the answer to 1 is not C.

**1 · RH5310 (new rule) · Braces of multi-line array initializers should be on their own lines — whether and how it reports**

Input:
```csharp
int[,] b = { {
    1, 2
}, { 3, 4 } };
var d = new[]
        {
            1,
            2, };
int[][] e = { new[] { 1,
                      2 } };
```

Before (`main`): no rule reports a brace. RH5410 reports the last comma of `d`.

After, A (recommended): a new warning, enabled by default, with one diagnostic on each brace that is out of place:
```csharp
int[,] b = {|RH5310:{|} {|RH5310:{|}
    1, 2
{|RH5310:}|}, { 3, 4 } {|RH5310:}|};
var d = new[]
        {
            1,
            2, {|RH5310:}|};
int[][] e = {|RH5310:{|} new[] {|RH5310:{|} 1,
                      2 {|RH5310:}|} {|RH5310:}|};
```
Fixed; one application corrects an array with all its rows, and the `new[]` inside `e` takes an application of its own (or one Fix All for everything). The last comma goes, as in the formatter:
```csharp
int[,] b = {
               {
                   1, 2
               },
               { 3, 4 }
           };
var d = new[]
        {
            1,
            2
        };
int[][] e = {
                new[]
                {
                    1,
                    2
                }
            };
```

After, B: the same rule and the same fix, with one diagnostic on each whole array initializer instead of one per brace: one on `b`, one on `d`, and two on `e` (the outer and the inner array).

After, C: no new rule; only the formatter lays out these braces.

Not reported under A and B:
```csharp
var a = new[] { 1, 2 };
int[,] c = {
               { 1, 2 }, { 3, 4 },
               { 5, 6 }
           };
int[][] f = {
                new[]
                {
                    1
                }, new[] { 2 }
            };
```

A side effect of A and B: the existing RH5301 fix on `var g = new[] { new X { A = 1 } };` writes the object over several lines, and RH5310 then reports the two braces of the array around it:
```csharp
var g = new[] {|RH5310:{|} new X
                {
                    A = 1
                } {|RH5310:}|};
```

Why A: the mark stands on exactly what has to move, and the fix gives the layout the formatter already writes.

**2 · RH5310 · Braces of multi-line array initializers should be on their own lines — an opening brace at the end of the `new[]` line**

Input:
```csharp
var e = new[] {
    1, 2
};
var g = new int[] {
};
int[] f = {
              1, 2
          };
int[] h = {
};
var i = new[] { 1,
                2 };
```

Before (`main`): not reported.

After, A (recommended): the opening braces of `e`, `g`, and `i` and the closing brace of `i` are reported; `f` and `h`, whose brace stands behind the `=`, are not. Fixed:
```csharp
var e = new[]
        {
            1, 2
        };
var g = new int[]
        {
        };
int[] f = {
              1, 2
          };
int[] h = {
};
var i = new[]
        {
            1,
            2
        };
```

After, B: an opening brace is reported only when it shares its line with an element or another brace. `e`, `g`, `f`, and `h` are not reported and stay as they are; `i` is reported and fixed as under A.

`stackalloc int[] {` is treated like `new int[] {` under both options.

Why A: the formatter moves this brace, and RH5303 already reports the same brace of a collection initializer.

**3 · RH5310 · Braces of multi-line array initializers should be on their own lines — a declaration's opening brace below the `=`**

Input:
```csharp
int[] a =
{ 1,
  2
};
int[] b =
{
    1,
    2
};
```

Before (`main`): RH5111 reports the value below the `=` in `a` and `b`, and its fix gives both the layout shown for `a` under A. No rule reports the brace in front of `1`.

After, A (recommended): RH5310 reports the opening brace of `a` and nothing in `b`. Its fix also joins the brace of `a` to the `=`:
```csharp
int[] a = {
              1,
              2
          };
int[] b =
{
    1,
    2
};
```

After, B: the same diagnostic, but RH5310 offers no fix while the brace stands below the `=`; the code stays as in the input until the RH5111 fix is applied.

Why A: it is the formatter's layout, reached with the fix of either rule.

**4 · RH5310 · Braces of multi-line array initializers should be on their own lines — an array the formatter puts on one line**

Input:
```csharp
var a = new[] { (int)
                  y };
(int, int[]) b = (1, new[] { 1,
                             2 });
Use(new[]
    { (int)
      y }, 3);

for (int[] c = { 1,
                 2 }; c.Length > 0; c = new int[0])
{
}

var d = new[] { y +
                2 };
(int, string[]) e = (1, new[] { @"a
b" });
```

Before (`main`): no rule reports a brace.

After, A (recommended): both braces of each of the six arrays are reported. The fix writes `a`, `b`, `c`, and the array in `Use` on one line, and lays out `d` and `e`, where a line break has to stay, over several lines:
```csharp
var a = new[] { (int)y };
(int, int[]) b = (1, new[] { 1, 2 });
Use(new[] { (int)y }, 3);

for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
{
}

var d = new[]
        {
            y +
            2
        };
(int, string[]) e = (1, new[]
                        {
                            @"a
b"
                        });
```

After, B: `a`, `b`, `c`, and the array in `Use` are not reported and stay as they are; `d` and `e` are reported and fixed as under A.

The list of one-line cases is complete: arrays whose only line breaks are ones the formatter removes from inside an element, and arrays in a tuple or in a `for` header. In a tuple or a `for` header, a multi-line string or a comment on its own line, for example, keeps the array on several lines, as in `e`.

Why A: RH5305 treats a collection expression in a tuple and in a `for` header the same way.

**5 · RH5310 · Braces of multi-line array initializers should be on their own lines — comments and directives in the array**

Input:
```csharp
var a = new[] {
    // one
    1
};
var b = new[] {
#pragma warning disable CS0618
    1
};
var c = new[] { // numbers
    1
};
var d = new[] {
    1,
    // two
    2
};
var e = new[] {
    1,
    2, // two
};
int[] f = { // numbers
              1 };
var g = new[] {
    1,
#region Two
    2
#endregion // Two
};
```

Before (`main`): no rule reports a brace. RH5104 reports the comments behind code in `c`, `e`, and `f`, RH5020 the missing blank line above `// two` in `d`, RH5410 the last comma of `e`, and RH7303 and the rules for the lines around a region the region in `g`.

After, A (recommended): one brace of each array is reported: the closing brace of `f`, the opening brace of all others. The fix is offered for `a`, `b`, `d`, and `f`. It is not offered for `c` and `e`, where it would change a line that a comment shares with code (in `e` by removing the last comma), nor for `g`, because the formatter does not support a region inside a member.
```csharp
var a = new[]
        {
            // one
            1
        };
var b = new[]
        {
#pragma warning disable CS0618
            1
        };
var c = new[] { // numbers
    1
};
var d = new[]
        {
            1,

            // two
            2
        };
var e = new[] {
    1,
    2, // two
};
int[] f = { // numbers
              1
          };
var g = new[] {
    1,
#region Two
    2
#endregion // Two
};
```

After, B: the same braces are reported, but the fix is also not offered where a comment or directive stands directly next to a brace that moves. `a` and `b` then stay as in the input too; `c` to `g` are as under A.

Why A: a comment or directive on a line of its own keeps its place when the brace moves, and a comment above the first element is common.

**6 · RH5310 · Braces of multi-line array initializers should be on their own lines — two closing braces on one line**

Input:
```csharp
int[,] a = {
               {
                   1, 2
               } };
int[,] c = {
               {
                   1, 2
               }, { 3, 4 } };
```

Before (`main`): not reported.

After, A (recommended): of `} }`, only the last brace is reported. In `c`, the first row's brace is reported because the next row starts behind it:
```csharp
int[,] a = {
               {
                   1, 2
               } {|RH5310:}|};
int[,] c = {
               {
                   1, 2
               {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
```

After, B: both braces of `} }` are reported; `c` is as under A:
```csharp
int[,] a = {
               {
                   1, 2
               {|RH5310:}|} {|RH5310:}|};
int[,] c = {
               {
                   1, 2
               {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
```

Fixed, under A and B:
```csharp
int[,] a = {
               {
                   1, 2
               }
           };
int[,] c = {
               {
                   1, 2
               },
               { 3, 4 }
           };
```

Why A: the first brace already starts its line; moving the last one corrects the code.

**7 · RH5310 · Braces of multi-line array initializers should be on their own lines — the code inside a row on one line**

Input:
```csharp
int[,] b = { {1,2+3}, {4,5,}, {6,
                               7+8} };
```

Before (`main`): no rule reports the line of a brace. RH6002, RH6009, RH6010, and RH6024 report the missing spaces, and RH5410 the last comma in `{4,5,}`.

After, A (recommended): the fix leaves `{1,2+3}` and `{4,5,}` as written and lays out only the array and the row on several lines:
```csharp
int[,] b = {
               {1,2+3}, {4,5,},
               {
                   6,
                   7+8
               }
           };
```

After, B: the fix also writes the spaces at the braces and commas of a row on one line and removes its last comma. The code of an element, such as `2+3`, stays under both options:
```csharp
int[,] b = {
               { 1, 2+3 }, { 4, 5 },
               {
                   6,
                   7+8
               }
           };
```

The reported braces are the same under A and B: the outer two and the two of the last row.

Why A: nothing is out of place in a row on one line, so the fix leaves its code alone, and the spacing rules report it.

---

## Internal choices

- Question 3, option B: `01-spec-author.md` showed the fix leaving the brace below the `=` with the closing brace under it. The layout-only mode does not write that: with the initializer alone as the target, or with `= {` kept as a part, the closing brace lands four columns right of the opening one. That output would need layout code of its own, so B is now "reported, no RH5310 fix"; the RH5111 fix already corrects the code. Alternative: ask the old B and build that layout.
- Question 5, option B is stated as "directly next to a brace that moves", the wording of the issue's comment, so `d` gets its fix under both options.
- Question 6, option B covers rows only. For an array creation as the last element of a jagged array, reporting the inner brace would offer a fix that changes nothing, because the inner array is in order.
- RH5310-006 cites SHARED-FIX-010 as the cause of a refusal and names the shapes without their FMT-UNSUP IDs; alternative: list FMT-UNSUP-009, FMT-UNSUP-017, and FMT-UNSUP-023 and put them under `Uses`.
- The bug of decision 3 is stated in the change doc's *What* as a bug fix under the unchanged FMT-BREAK-046, not under *Visible output changes*; alternative: list it there, which would make it a question.

## Follow-up candidates

_None._
