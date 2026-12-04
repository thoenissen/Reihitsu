# Shared — Debug message text

| | |
|---|---|
| ID prefix | SHARED-DEBUG |
| Status | Active |
| Code owners | `DebugMessageTextAnalysisUtilities` |
| Uses | SHARED-DIAG-005 |

This spec covers the rules that require a call of a `System.Diagnostics.Debug` method to pass message text. It defines when the message argument of such a call has no text. Each rule that uses this spec states which method it checks and when a call without a message argument is reported.

## Non-goals

- Which method a rule checks, and how it finds the message argument of a call — each rule's spec.
- Whether the text of a message is helpful. Any text counts.
- A code fix: no rule of this kind offers one, because only the author knows what the message has to say.

## Requirements

### SHARED-DEBUG-001 — A constant without text is no message

A rule MUST treat a message argument as having no text when it is a compile-time constant whose value is `null`, the empty string, or a string of white-space characters only, as `string.IsNullOrWhiteSpace` decides. The constant MAY be written in any form the compiler folds: a literal, `default`, a cast of `null`, a `const` field or local, a concatenation of constants, or an interpolated string without holes or with constant holes only. A message whose value is not known at compile time MUST be treated as having text, except the forms SHARED-DEBUG-002, SHARED-DEBUG-003, SHARED-DEBUG-004, and SHARED-DEBUG-005 name.

Why: A message without text gives whoever hits the failure nothing more than a stack trace. The analyzer can judge only a value the compiler knows; a message computed at run time may well have text, and reporting it would be a guess.

Example — RH2006; the no-break space ` ` is white space for `string.IsNullOrWhiteSpace`:

```csharp
using System.Diagnostics;

class C
{
    const string Empty = "";

    string Describe() => "described";

    void M(bool condition, string message, int value)
    {
        {|RH2006:Debug.Assert(condition, null)|};
        {|RH2006:Debug.Assert(condition, default)|};
        {|RH2006:Debug.Assert(condition, (string)null)|};
        {|RH2006:Debug.Assert(condition, "")|};
        {|RH2006:Debug.Assert(condition, " \t\n")|};
        {|RH2006:Debug.Assert(condition, " ")|};
        {|RH2006:Debug.Assert(condition, Empty)|};
        {|RH2006:Debug.Assert(condition, "" + " ")|};
        {|RH2006:Debug.Assert(condition, $"")|};
        {|RH2006:Debug.Assert(condition, $"{Empty}")|};
        Debug.Assert(condition, "Condition must hold.");
        Debug.Assert(condition, message);
        Debug.Assert(condition, Describe());
        Debug.Assert(condition, $"Value {value}");
    }
}
```

### SHARED-DEBUG-002 — `string.Empty` is no message

A rule MUST treat a message argument that is the field `string.Empty` as having no text, however the field is written — `string.Empty`, `String.Empty`, `System.String.Empty`, or through `using static System.String` — and also inside parentheses or behind the null-forgiving operator `!` (SHARED-DIAG-005).

Why: `string.Empty` is the framework's spelling of the empty string. The compiler does not fold it, because it is a `static readonly` field, but its value is `""` in every program, and a failure that shows it gives no more text than `""` does.

Example:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        {|RH2006:Debug.Assert(condition, string.Empty)|};
        {|RH2006:Debug.Assert(condition, String.Empty)|};
        {|RH2006:Debug.Assert(condition, (string.Empty))|};
        {|RH2007:Debug.Fail(string.Empty)|};
    }
}
```

### SHARED-DEBUG-003 — A conditional without text on every path is no message

A rule MUST treat a message argument as having no text when it is a conditional expression both of whose branches have no text, or a `switch` expression all of whose arms have no text, where a branch or an arm has no text when SHARED-DEBUG-001, SHARED-DEBUG-002, this requirement, SHARED-DEBUG-004, or SHARED-DEBUG-005 says so for it as if it were the message argument. A branch or an arm that is a `throw` expression counts as producing no value (SHARED-DIAG-005), so the other branches or arms decide. A conditional or `switch` expression with one branch or arm that may have text MUST be treated as having text. A conditional or `switch` expression none of whose branches or arms produces a value — every one is a `throw` expression — has no branch or arm that decides, so this requirement does not apply to it and it MUST be treated as having text (SHARED-DEBUG-001: a message whose value is not known at compile time).

Why: Whichever path the program takes, the message has no text, so the failure shows no more than with `""`. The condition is not known at compile time, so the compiler does not fold the expression to a constant, but every value it can produce is one SHARED-DEBUG-001 or SHARED-DEBUG-002 already judges without text. A single path with text may be the one the program takes, so the message may well have text.

Example:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition, bool flag, int value, string message)
    {
        {|RH2006:Debug.Assert(condition, flag ? "" : "")|};
        {|RH2006:Debug.Assert(condition, flag ? "" : null)|};
        {|RH2006:Debug.Assert(condition, flag ? " " : string.Empty)|};
        {|RH2006:Debug.Assert(condition, flag ? "" : (value > 0 ? null : string.Empty))|};
        {|RH2006:Debug.Assert(condition, flag ? "" : throw new InvalidOperationException())|};
        {|RH2006:Debug.Assert(condition, value switch { 1 => "", _ => null })|};
        {|RH2006:Debug.Assert(condition, flag ? "" + string.Empty : null ?? "")|};
        {|RH2007:Debug.Fail(flag ? " " : "")|};
        Debug.Assert(condition, flag ? "" : "Condition must hold.");
        Debug.Assert(condition, flag ? "" : message);
        Debug.Assert(condition, value switch { 1 => "", _ => "Condition must hold." });
        Debug.Assert(condition, value switch { _ => throw new InvalidOperationException() });
        Debug.Assert(condition, flag ? throw new InvalidOperationException() : throw new ArgumentException());
        Debug.Fail(flag ? "" : "Unreachable branch.");
    }
}
```

### SHARED-DEBUG-004 — A `??` expression without text on both operands is no message

A rule MUST treat a message argument as having no text when it is a `??` expression both of whose operands have no text, where an operand has no text when SHARED-DEBUG-001, SHARED-DEBUG-002, SHARED-DEBUG-003, this requirement, or SHARED-DEBUG-005 says so for it as if it were the message argument; a chain such as `null ?? null ?? ""` is judged operand by operand. A right operand that is a `throw` expression produces no value, so the left operand alone decides, as a `throw` branch leaves the decision to the other branches (SHARED-DIAG-005). A `??` expression with one operand that may have text MUST be treated as having text, also when its left operand has no text and can never be null, such as `"" ?? message`.

Why: Whichever operand gives the value, it has no text, so the failure shows no more than with `""`. The compiler never folds a `??` expression to a constant, but every value it can produce is one the other requirements already judge without text. An operand with text may be the one that gives the value; whether a left operand without text can ever be null is not judged, because a `??` whose left operand is never null is code nobody writes for a value it uses.

Example:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition, string message)
    {
        {|RH2006:Debug.Assert(condition, null ?? "")|};
        {|RH2006:Debug.Assert(condition, string.Empty ?? " ")|};
        {|RH2006:Debug.Assert(condition, null ?? null ?? string.Empty)|};
        {|RH2006:Debug.Assert(condition, "" ?? throw new InvalidOperationException())|};
        {|RH2007:Debug.Fail(null ?? "")|};
        Debug.Assert(condition, message ?? "");
        Debug.Assert(condition, null ?? message);
        Debug.Assert(condition, "" ?? message);
        Debug.Assert(condition, message ?? throw new InvalidOperationException());
    }
}
```

### SHARED-DEBUG-005 — A concatenation or interpolation of parts without text is no message

A rule MUST treat a message argument as having no text when it is:

- a `+` expression that the compiler binds to the predefined string concatenation, both of whose operands have no text; a chain such as `"" + string.Empty + null` is judged operand by operand; or
- an interpolated string whose literal text is empty or white space only and each of whose holes holds an expression without text, whatever alignment or format the hole gives it,

where an operand or the expression of a hole has no text when SHARED-DEBUG-001, SHARED-DEBUG-002, SHARED-DEBUG-003, SHARED-DEBUG-004, or this requirement says so for it as if it were the message argument. A concatenation with one operand that may have text, and an interpolated string with literal text that is not white space or with a hole that may have text, MUST be treated as having text. A `+` expression that the compiler binds to a user-defined operator MUST be treated as having text, whatever its operands.

Why: Text joined from parts that have none is empty or white space, as the constant `"" + " "` is (SHARED-DEBUG-001); the compiler does not fold it only because a part, such as `string.Empty`, is not a constant. An alignment pads with spaces only, a format is not applied to a string, and a part that is `null` adds nothing, so none of them gives the message text. A user-defined operator decides on its own what it returns, so its operands say nothing about its result.

Example:

```csharp
using System.Diagnostics;

class C
{
    const string Empty = "";

    void M(bool condition, bool flag, string message, int value)
    {
        {|RH2006:Debug.Assert(condition, "" + string.Empty)|};
        {|RH2006:Debug.Assert(condition, string.Empty + " " + null)|};
        {|RH2006:Debug.Assert(condition, Empty + (flag ? "" : string.Empty))|};
        {|RH2006:Debug.Assert(condition, $"{string.Empty}")|};
        {|RH2006:Debug.Assert(condition, $" {string.Empty}{null ?? ""}")|};
        {|RH2006:Debug.Assert(condition, $"{string.Empty,4}{string.Empty:N2}")|};
        {|RH2007:Debug.Fail("" + string.Empty)|};
        {|RH2007:Debug.Fail($"{string.Empty}")|};
        Debug.Assert(condition, "" + message);
        Debug.Assert(condition, string.Empty + value);
        Debug.Assert(condition, $"{message}");
        Debug.Assert(condition, $"Value {string.Empty}");
        Debug.Assert(condition, $"{string.Empty}{value}");
        Debug.Assert(condition, (Text)null + (Text)null);
    }

    class Text
    {
        public static string operator +(Text left, Text right) => "Combined text.";
    }
}
```
