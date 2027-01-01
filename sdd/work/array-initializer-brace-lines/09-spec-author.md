Role: spec author
Commit: f13780b
Verdict: spec written

8A is the new requirement RH5310-007, and case 8 with decision 8 of the change doc. 9A is case 9 with decision 9 of the change doc. The change doc stays `Accepted`; `documentation/rules/RH5310.md` is unchanged, because unfinished code is a corner case.

9A is not in the spec: `sdd/README.md`, *Analyzer specs*, keeps the code-fix title out of requirements. The title in `CodeFixResources.resx` already equals 9A.

The prompt and the handovers carried no intended fix I had to ignore.

## Changed requirements

- RH5310-007 — Each written brace of an initializer with a missing brace is reported — added. `Uses` gains SHARED-FIX-011 (no fix in a file with a syntax error). RH5310-001 to -006 are unchanged.

## Examples for the tests

- RH5310-007, its one block: `a` to `d` reported, `e` and `f` not.

## Examples checked

Both are parsed only: `apply-fix.sh` answers `parse-error`, and `compile-fixture.sh` prints only the missing braces. The diagnostics were run with a scratch copy of the repository outside it, in which the analyzer has no early return for a missing brace and marks no missing one, and the runner does not refuse a parse error.

- RH5310-007: reported spans equal the markup (6), LF and CRLF. Errors: CS1513 at `a`, `b`, `c`, `e`, `f`, CS1514 at `d`.
- Change doc, case 8: reported spans equal the markup (5), LF and CRLF. Errors: CS1513 at `a`, `b`, `c`.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test is tagged RH5310-007 yet. The tests accept the examples of unfinished code.

## Output questions

**1 · RH5310 · Braces of multi-line array initializers should be on their own lines — a missing closing brace behind code on one line**

Not blocking for the examples above. 8A does not decide it: its examples all have a line break inside the written code, and "as in complete code" fits both options, since the brace could be meant at the end of the line or below it. RH5310-007 leaves the case out; it touches RH5310-003 and RH5310-007.

Input (unfinished code):

```csharp
class C
{
    void M()
    {
        var a = new[] { 1, 2
        var b = 3;
    }
}
```

Before (`main`): not reported. The code of this branch does not report it either.

After, A (recommended): the brace is reported, because the line ends before the initializer is closed.

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|} 1, 2
        var b = 3;
    }
}
```

After, B: not reported, because everything written of the array stands on one line.

The neighbours are the same under both: `var a = new[] { 1, 2;` is not reported, and `var a = new[] { 1,⏎2;` is reported (8A).

Why A: RH5305 reports `List<int> a = [1, 2` in front of the same next line, and the rule needs no check of its own. The cost is a warning, next to the compiler error, while a one-line array is being typed without its closing brace.

Removing the early return of the analyzer gives A (run with the scratch copy); B needs a check of the last written token's line.

## Internal choices

- A requirement of its own, RH5310-007, instead of a paragraph in RH5310-001 to -003: the decision has its own reason. It stands at the end of the spec, behind the requirements about the fix, so no number of the branch changes; alternative: renumber it to follow RH5310-004.
- A written row inside a broken initializer is judged by what the compiler reads: an unclosed row takes the rows behind it as its elements. Alternative: none that the syntax tree offers cheaply.

## Follow-up candidates

_None._
