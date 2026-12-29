# RH5207 reports a misplaced opening brace of an anonymous method

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5207-001 to RH5207-004 (new spec `analyzer/RH5207.md`); pointers to RH5207 in the non-goals of RH5205 and RH5204 and in the reason of the RH5204 requirement about lines it does not report; rule page `documentation/rules/RH5207.md` (new). RH5205's Fix All is brought back to the unchanged SHARED-FIX-002 |

## What

A new rule, RH5207 (*Anonymous method opening braces should be aligned*; Layout, warning, enabled by default), reports the opening brace of an anonymous method's block that spans several lines when the brace does not start a line in the column of the anonymous method's anchor: `async`, otherwise `delegate`, also behind `static`. A brace that does not start its line — on the line of `delegate` or of the closing parenthesis of the parameter list, or behind the last line of a comment that spans several lines — is reported like one that starts its line in another column. A block whose braces are on one line is not reported.

The code fix, with Fix All, formats the anonymous method in place, so its block gets the layout FMT-INDENT-031 gives it. The formatter's output, what RH5205 reports, its single fix, and RH5417 do not change. RH5205's Fix All now corrects neighbouring lambdas in one application.

## Why

thoenissen/Reihitsu#1988 found that the formatter lays out an anonymous method's block like a block lambda's, while no rule checks it: RH5205 names lambdas only. The anonymous method is another construct than RH5205's lambda, so it gets a rule of its own instead of widening RH5205 ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

RH5207 reports with the message "Anonymous method opening brace should be on its own line, aligned with the anonymous method anchor." No rule places these braces today: RH5204, RH5205, and RH5417 report none of the inputs in 1 and 2 (measured with `scripts/apply-fix.sh --diagnostics-only`).

### 1. A brace that starts a line in another column

```csharp
// input
Func<int> a = static delegate
{
    return 1;
};
Func<Task<int>> b = async delegate
                          {
                              return await Task.FromResult(1);
                          };
```

Before: not reported.

```csharp
// after: RH5207 on each opening brace; the fix gives
Func<int> a = static delegate
                     {
                         return 1;
                     };
Func<Task<int>> b = async delegate
                    {
                        return await Task.FromResult(1);
                    };
```

### 2. A brace on the line of `delegate`

```csharp
// input
Func<int> a = delegate {
    return 1;
};
```

Before: not reported.

```csharp
// after: RH5207 on the opening brace; the fix gives
Func<int> a = delegate
              {
                  return 1;
              };
```

### 3. A block on one line

```csharp
// input
Func<int> a = delegate { return 1; };
Action b = delegate { };
Func<int> c = delegate
{ return 1; };
```

Before and after: RH5417 on each opening brace, without a fix; RH5207 does not report them. In `c`, the brace starts a line in another column, but the block is on one line.

### 4. A comment on the line of the brace

```csharp
// input
Func<int> a = delegate { // c
    return 1;
};
```

Before: RH5104 on the comment. After: RH5207 on the opening brace as well, and no RH5207 fix, as for every fix that would split a line a comment shares with code (SHARED-FIX-017). Once the RH5104 fix has moved the comment, the RH5207 fix is offered.

A brace behind the last line of a comment that spans several lines does not start its line (SHARED-COMMENT-012), so it is reported also in the anchor's column. Before: RH5104 on the comment. After: RH5207 on the opening brace as well, without a fix, because the formatter refuses the shape (FMT-UNSUP-026):

```csharp
// input
Func<int> a = delegate /* c
         d */ {
                  return 1;
              };
```

### 5. A directive between `delegate` and the brace, or inside the block

```csharp
// input; X is not defined
Func<int> a = delegate
{
#if X
    Console.WriteLine();
#endif
    return 1;
};
```

Before: not reported.

```csharp
// after: RH5207 on the opening brace; the fix gives
Func<int> a = delegate
              {
#if X
    Console.WriteLine();
#endif
                  return 1;
              };
```

The directive and the excluded code stay as written (SHARED-DIAG-008). With a `#region` inside the block, RH5207 reports the brace without a fix, because the formatter refuses the shape (SHARED-FIX-010).

### 6. Fix All of RH5205 on neighbouring lambdas

```csharp
// input
M(() =>
{
    a();
}, () =>
{
    b();
});
```

```csharp
// before: one Fix All application; RH5205 still reports the second brace
M(() =>
  {
      a();
  }, () =>
   {
       b();
   });
```

```csharp
// after: one Fix All application
M(() =>
  {
      a();
  }, () =>
     {
         b();
     });
```

RH5207's Fix All gives neighbouring anonymous methods the same layout, each block under the anchor of its own anonymous method.

### 7. The rule page

`documentation/rules/RH5207.md` is new, and the package README lists the rule.

## Decisions

### A rule of its own

The maintainer decided to add RH5207 with a code fix instead of widening RH5205 or leaving the construct unchecked.

### A brace on the line of `delegate` is reported

The maintainer decided that an opening brace on the line of `delegate` is reported when its block spans several lines. What RH5205 reports stays unchanged: a lambda's brace on the line of the `=>` is still not reported.

### A block on one line stays with RH5417

The maintainer decided that a block written completely on one line is not reported by RH5207. This covers such a block on a line of its own below `delegate` as well. "On one line" means that both braces are on the same line, the condition RH5417-001 decides by, so at most one of the two rules reports a block. Neither does where RH5417-005 leaves the block unreported, inside a non-verbatim interpolation before C# 11.

### ID, title, message, and anchor

The maintainer accepted the ID, the title, the category, the severity, and the message with that boundary. The anchor is FMT-INDENT-031's, unchanged: `async`, otherwise `delegate`, also behind `static`.

### The fix formats the whole anonymous method

As the RH5205 fix does for a lambda (RH5205-003), the fix formats the anonymous method, its parameter list and statements included, and leaves the code around it as written. The maintainer decided that the fix gives the formatter's layout.

### Fix All follows the fixes in front

SHARED-FIX-002 asks for one Fix All application that gives the result of the single fixes applied one after another. An anonymous method or a lambda that starts on the line of another one's closing brace moves with that brace, so its column is read after the fix in front of it has run. RH5207 follows this from the start. RH5205 did not and needed a second application; it is the lambda's counterpart of the new rule, so its bug is fixed with this change. SHARED-FIX-002 itself does not change.

### Comments and directives follow the shared requirements

A comment that spans several lines and a directive in front of the brace or inside the block get no rule of their own: SHARED-COMMENT-012, SHARED-DIAG-008, and SHARED-FIX-010 give the outputs shown under 4 and 5.

## Alternatives considered

- **Widening RH5205** — rejected: the anonymous method is another construct than the lambda (P11), and the two rules differ for a brace on the line in front of the block.
- **Not adding a rule** — rejected by the maintainer.
- **Leaving a brace on the line of `delegate` unreported, as RH5205 does for a lambda** — rejected by the maintainer.
- **Reporting a block on one line as well** — rejected by the maintainer: RH5417 already reports it.
