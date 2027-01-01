Role: spec author
Commit: 3b9bc90da15c3a01b0c773c136f24affdc813e09
Verdict: change doc written

Files: `sdd/changes/2027-01/rh5310-array-initializer-braces.md` (Draft), `sdd/specs/analyzer/RH5310.md` (new), `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, the non-goals of `RH5303.md` and `RH5305.md`, the reason of FMT-BREAK-046, `documentation/rules/RH5310.md` (new). RH5310 is the next free ID on `main`; renumbering touches these files.

For the implementer: type names `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer` / `…CodeFixProvider`; title and message `Braces of multi-line array initializers should be on their own lines.`; code-fix title `Put the braces of the array initializer on their own lines`. The package README row, `.editorconfig`, `Reihitsu.sln`, and the resource entries are not written yet.

The comment on the issue was used as a proposal only, as `00-lead.md` states. It differs from the draft in two places, both asked below: it does not clearly cover `new[] {` (question 2), and it withholds the fix next to any comment or directive (question 5).

## Changed requirements

- RH5310-001 — An opening brace that shares its line is reported — added
- RH5310-002 — A closing brace that shares its line is reported — added
- RH5310-003 — Only an initializer that spans several lines is reported — added
- RH5310-004 — The diagnostic is on the brace — added
- RH5310-005 — The fix lays out the braces of the whole array — added
- RH5310-006 — A comment or a directive on a line of its own does not withhold the fix — added
- FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own — clarified (one sentence in `Why:`, no output change)

## Examples for the tests

RH5310-001, RH5310-002, RH5310-003, RH5310-005, RH5310-006. RH5310-004 has no example of its own; the brace of `var a = new[] { 1,⏎2 }`, for which both conditions of RH5310-001 hold, covers it.

## Examples checked

The rule is not built, so a throwaway prototype of analyzer and fix in a clone outside the repository ran the examples; nothing of it is committed. It reads line starts through `SyntaxTokenPositionUtilities` and lays the construct out through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`.

- RH5310-001, RH5310-002, RH5310-003 — `apply-fix.sh --diagnostics-only RH5310`: reported positions match; `compile-fixture.sh`: compiles.
- RH5310-005 (5 examples) — `apply-fix.sh RH5310`: diagnostics and results match; inputs and results compile. `format.sh` on the results changes only what the spec says it would: the spacing in the second example, and `b` in the fourth (RH5111's).
- RH5310-006 (2 examples) — the first matches and compiles; the second is `no-fix-offered` and compiles.
- Rule page example and every change-doc example — reported and fixed as written; compile.
- `apply-fix.sh --diagnostics-only RH5310` on a copy of `src/` (1100 files): no diagnostic.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, all because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. A second run, to read the names, went without the timing variables, so the timing log lacks it.

## Output questions

### 1 · RH5310 (new rule) · Braces of multi-line array initializers should be on their own lines

Requirements: RH5310-001 to RH5310-005.

Input:
```csharp
int[,] b = { {
    1, 2
}, { 3, 4 } };
var d = new[]
        {
            1,
            2 };
```

Before (`main`): not reported by any rule.

After, A (recommended): a new warning, enabled by default, with one diagnostic on each brace that is out of place; one application of the fix corrects the whole array.
```csharp
int[,] b = {|RH5310:{|} {|RH5310:{|}
    1, 2
{|RH5310:}|}, { 3, 4 } {|RH5310:}|};
var d = new[]
        {
            1,
            2 {|RH5310:}|};
```
Fixed:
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
```

After, B: the same rule and fix, with one diagnostic on the whole array initializer instead of one per brace.

After, C: no new rule; only the formatter lays out these braces.

Not reported under A and B:
```csharp
var a = new[] { 1, 2 };
int[,] c = {
               { 1, 2 }, { 3, 4 },
               { 5, 6 }
           };
int[][] e = {
                new[]
                {
                    1
                }, new[] { 2 }
            };
```

Why A: the mark stands on exactly what has to move, and the fix gives the layout the formatter already writes.

### 2 · RH5310 · an opening brace at the end of the `new[]` line

Requirement: RH5310-001.

Input:
```csharp
var e = new[] {
    1, 2
};
int[] f = {
              1, 2
          };
```

Before (`main`): not reported.

After, A (recommended): the brace of `e` is reported, the brace of `f` behind the `=` is not. Fixed:
```csharp
var e = new[]
        {
            1, 2
        };
int[] f = {
              1, 2
          };
```

After, B: neither is reported; a brace is reported only when it shares its line with an element or another brace.

Why A: the formatter moves this brace, and RH5303 reports the same brace of a collection initializer.

### 3 · RH5310 · a declaration's opening brace below the `=`

Requirement: RH5310-005.

Input:
```csharp
int[] a =
{ 1,
  2
};
```

Before (`main`): RH5111 reports the value below the `=`; no rule reports the brace in front of `1`.

After, A (recommended): the brace is reported, and the fix also joins it to the `=`:
```csharp
int[] a = {
              1,
              2
          };
```

After, B: the brace is reported, and the fix leaves it below the `=`, where RH5111 still reports the value:
```csharp
int[] a =
{
    1,
    2
};
```

Neighbour, under A and B: with `1` already on the line below the brace, RH5310 reports nothing.

Why A: it is the formatter's layout, reached with one fix.

### 4 · RH5310 · an array the formatter puts on one line

Requirements: RH5310-003, RH5310-005. The list of cases is complete: a line break the formatter removes from an element, a tuple, and a `for` header.

Input:
```csharp
var a = new[] { (int)
                  y };
(int, int[]) b = (1, new[] { 1,
                             2 });

for (int[] c = { 1,
                 2 }; c.Length > 0; c = new int[0])
{
}
```

Before (`main`): not reported.

After, A (recommended): both braces of each array are reported, and the fix writes the array on one line:
```csharp
var a = new[] { (int)y };
(int, int[]) b = (1, new[] { 1, 2 });

for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
{
}
```

After, B: not reported in these three cases.

Why A: RH5305 treats a collection expression in a tuple and a `for` header the same way.

### 5 · RH5310 · comments and directives next to a brace

Requirement: RH5310-006.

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
```

Before (`main`): not reported.

After, A (recommended): all three are reported. The fix is offered for `a` and `b` and withheld for `c`:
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
```

After, B: all three are reported, and no fix is offered for any of them.

Why A: a comment or directive on a line of its own keeps its place when the brace moves; only the comment on the brace's line would have to be assigned to one side.

## Internal choices

- RH5310-001/-002: a brace or element behind a comment that leads its line (`/* c */ {`) is not reported, as SHARED-COMMENT-011 demands, although the formatter moves a row's brace below that comment.
- RH5310-002: of `} }`, only the second brace is reported; alternative: both.
- RH5310-005: a row on one line is a part as a whole, so `{1,2}` keeps its spacing; alternative: its elements are the parts, and the fix writes `{ 1, 2 }`.
- RH5310-005: SHARED-FIX-019 is not named, as in RH5303, so a comment on another line in front of `new` does not withhold the fix; alternative: name it, as RH5305 does.
- RH5310-006: code that an inactive `#if` branch in the array excludes keeps its column while the active elements move, as the RH5305 fix already does; alternative: withhold the fix for an array that holds a conditional directive.
- Columns of braces and elements are a non-goal; alternative: report them as RH5303 does.

## Follow-up candidates

_None._
