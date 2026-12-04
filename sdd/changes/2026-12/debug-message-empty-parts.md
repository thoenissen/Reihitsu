# RH2006 and RH2007 treat a message built only from parts without text as no message

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-DEBUG-001, SHARED-DEBUG-003, SHARED-DEBUG-004, SHARED-DEBUG-005, RH2006-001, RH2007-001 |
| Depends on | [RH2006 and RH2007 treat `string.Empty` and a conditional without text as no message](../2026-11/debug-message-no-text-forms.md) |

## What

- The new requirement SHARED-DEBUG-004: a `??` expression both of whose operands have no text is a message without text. A `throw` right operand produces no value, so the left operand alone decides. One operand that may have text makes the message one with text, also when the left operand can never be null.
- The new requirement SHARED-DEBUG-005: a string concatenation both of whose operands have no text, and an interpolated string whose literal text is empty or white space and each of whose holes holds an expression without text, whatever its alignment or format, are messages without text. A `+` that binds to a user-defined operator is a message with text.
- Each part — a branch, an arm, an operand, the expression of a hole — is judged by SHARED-DEBUG-001 to SHARED-DEBUG-005 as if it were the message argument, so the forms nest and chain.
- SHARED-DEBUG-003 loses its coverage sentence, which left `??` expressions and concatenations unspecified, and judges its branches and arms by the two new requirements too. SHARED-DEBUG-001 names the two new requirements among the exceptions to "a message not known at compile time has text".
- RH2006-001 and RH2007-001 refer to the two new requirements.
- The rule pages of RH2006 and RH2007 name the `??` expression, the concatenation, and the interpolated string among the messages treated as missing text.

## Why

Every value such a message can produce lacks text, for the reason SHARED-DEBUG-003 already gives for conditionals: the failure shows no more than with `""`. The forms escaped only because the compiler does not fold them to a constant. Decided as option A of thoenissen/Reihitsu#2028.

## Visible output changes

### RH2006 · Debug.Assert must provide message text, and RH2007 · Debug.Fail must provide message text — the three forms of the issue

Input:

```csharp
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        Debug.Assert(condition, "" + string.Empty);
        Debug.Assert(condition, $"{string.Empty}");
        Debug.Assert(condition, null ?? "");
        Debug.Fail("" + string.Empty);
        Debug.Fail($"{string.Empty}");
        Debug.Fail(null ?? "");
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        {|RH2006:Debug.Assert(condition, "" + string.Empty)|};
        {|RH2006:Debug.Assert(condition, $"{string.Empty}")|};
        {|RH2006:Debug.Assert(condition, null ?? "")|};
        {|RH2007:Debug.Fail("" + string.Empty)|};
        {|RH2007:Debug.Fail($"{string.Empty}")|};
        {|RH2007:Debug.Fail(null ?? "")|};
    }
}
```

### RH2006 and RH2007 — chains, nesting, several holes, and white-space text

Input:

```csharp
using System.Diagnostics;

class C
{
    const string Empty = "";

    void M(bool condition, bool flag)
    {
        Debug.Assert(condition, string.Empty + " " + null);
        Debug.Assert(condition, Empty + (flag ? "" : string.Empty));
        Debug.Assert(condition, null ?? null ?? string.Empty);
        Debug.Assert(condition, string.Empty ?? " ");
        Debug.Assert(condition, $" {string.Empty}{null ?? ""}");
        Debug.Assert(condition, flag ? "" + string.Empty : null ?? "");
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System.Diagnostics;

class C
{
    const string Empty = "";

    void M(bool condition, bool flag)
    {
        {|RH2006:Debug.Assert(condition, string.Empty + " " + null)|};
        {|RH2006:Debug.Assert(condition, Empty + (flag ? "" : string.Empty))|};
        {|RH2006:Debug.Assert(condition, null ?? null ?? string.Empty)|};
        {|RH2006:Debug.Assert(condition, string.Empty ?? " ")|};
        {|RH2006:Debug.Assert(condition, $" {string.Empty}{null ?? ""}")|};
        {|RH2006:Debug.Assert(condition, flag ? "" + string.Empty : null ?? "")|};
    }
}
```

### RH2006 and RH2007 — a hole with alignment or format, and a `throw` right operand of `??`

Input:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        Debug.Assert(condition, $"{string.Empty,4}{string.Empty:N2}");
        Debug.Assert(condition, "" ?? throw new InvalidOperationException());
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        {|RH2006:Debug.Assert(condition, $"{string.Empty,4}{string.Empty:N2}")|};
        {|RH2006:Debug.Assert(condition, "" ?? throw new InvalidOperationException())|};
    }
}
```

### Unchanged, on the other side of the boundary

A part that may have text, literal text, a left operand that can never be null, a part that is not a string, and a user-defined `+`:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition, string message, int value)
    {
        Debug.Assert(condition, "" + message);
        Debug.Assert(condition, string.Empty + value);
        Debug.Assert(condition, "" + ' ');
        Debug.Assert(condition, $"{message}");
        Debug.Assert(condition, $"Value {string.Empty}");
        Debug.Assert(condition, $"{string.Empty}{value}");
        Debug.Assert(condition, message ?? "");
        Debug.Assert(condition, null ?? message);
        Debug.Assert(condition, "" ?? message);
        Debug.Assert(condition, message ?? throw new InvalidOperationException());
        Debug.Assert(condition, (Text)null + (Text)null);
    }

    class Text
    {
        public static string operator +(Text left, Text right) => "Combined text.";
    }
}
```

is not reported, before and after.

### Rule pages of RH2006 and RH2007

Before: "Constant `null`, empty, and whitespace-only messages, `string.Empty`, and a conditional or `switch` expression none of whose results has text are treated as missing text."

After: "Constant `null`, empty, and whitespace-only messages, `string.Empty`, a conditional, `switch`, or `??` expression none of whose results has text, and a concatenation or interpolated string none of whose parts has text are treated as missing text."

## Decisions

### A message built only from parts without text is no message

Option A of thoenissen/Reihitsu#2028, recorded in the triage comment of 2026-11-29 on that issue: `"" + string.Empty`, `$"{string.Empty}"`, and `null ?? ""` are reported like `""` by RH2006 and RH2007, and the rule pages name the forms.

### Parts are judged by the same requirements, so the forms nest and chain

Every branch, arm, operand, and hole is judged by SHARED-DEBUG-001 to SHARED-DEBUG-005 as if it were the message argument, as SHARED-DEBUG-003 already did for its branches. Open until the maintainer confirms it.

### Alignment and format of a hole do not give text

An alignment pads with spaces and a format is not applied to a string, so `$"{string.Empty,4}"` produces white space only. Open until the maintainer confirms it.

### `??` is judged on both operands; a `throw` right operand leaves the left operand to decide

`"" ?? throw new InvalidOperationException()` is reported, as `flag ? "" : throw new InvalidOperationException()` is. Whether a left operand without text can ever be null is not judged, so `"" ?? message` is not reported. Open until the maintainer confirms it.

### A part that is not a string is judged as SHARED-DEBUG-001 judges it

Only `null` and string constants without text count; any other constant, such as `' '` or `0`, has text, so `"" + ' '` is not reported. Open until the maintainer confirms it.

### Two requirements

The `??` expression picks one operand as its value, like a conditional picks a branch; a concatenation and an interpolated string join all their parts. The reasons differ, so `??` is SHARED-DEBUG-004 and the joined forms are SHARED-DEBUG-005; SHARED-DEBUG-003 keeps the conditional and `switch` expressions.

## Alternatives considered

- **Keep today's behavior and record the forms as deliberately unreported** — rejected: option B of thoenissen/Reihitsu#2028.
- **Report only some of the forms, such as concatenation and `??` but not the interpolation** — rejected: one reason split across three rules of thumb.
- **Judge whether the left operand of `??` can ever be null** (`"" ?? message` reported) — rejected: a second analysis for a shape nobody writes for a value it uses.
- **Extend SHARED-DEBUG-003 to `??`** — rejected: SHARED-DEBUG-003 carries the `throw`-only exception of conditional and `switch` expressions, whose wording does not fit an operator with a fixed left and right operand.
