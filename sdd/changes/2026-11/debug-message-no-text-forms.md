# RH2006 and RH2007 treat `string.Empty` and a conditional without text as no message

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | SHARED-DEBUG-001, SHARED-DEBUG-002, SHARED-DEBUG-003, RH2006-001, RH2007-001 |

## What

- SHARED-DEBUG-001 judged a message to have no text exactly when it is a compile-time constant without text, and left `string.Empty` and a conditional or `switch` expression without text on every path out of its coverage. It now names the two new requirements as the exceptions to "a message not known at compile time has text".
- The new requirement SHARED-DEBUG-002: the field `string.Empty`, however it is written, is a message without text.
- The new requirement SHARED-DEBUG-003: a conditional expression both of whose branches, and a `switch` expression all of whose arms, have no text — each judged by SHARED-DEBUG-001 to SHARED-DEBUG-003 — is a message without text; a `throw` branch or arm produces no value (SHARED-DIAG-005). One branch or arm that may have text makes the message one with text. Other combinations, such as `??` or a concatenation with `string.Empty`, stay unspecified.
- RH2006-001 and RH2007-001 refer to all three requirements.
- The rule pages of RH2006 and RH2007 name `string.Empty` and the conditional or `switch` expression among the messages treated as missing text.

A `const` field or local whose value is `""` was already reported before this change (SHARED-DEBUG-001, `Debug.Assert(condition, Empty)` in its example); it is unchanged.

## Why

`string.Empty` is the framework's spelling of `""`, and a conditional whose every path gives no text gives the failure no more text than `""`. Both escaped only because the compiler does not fold them to a constant. Decided as option A of thoenissen/Reihitsu#1250 Q1 (relayed in thoenissen/Reihitsu#1298).

## Visible output changes

### RH2006 · Debug.Assert must provide message text, and RH2007 · Debug.Fail must provide message text — `string.Empty` and conditionals

Input:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M(bool condition, bool flag, int value)
    {
        Debug.Assert(condition, string.Empty);
        Debug.Assert(condition, flag ? "" : null);
        Debug.Assert(condition, flag ? " " : string.Empty);
        Debug.Assert(condition, flag ? "" : throw new InvalidOperationException());
        Debug.Assert(condition, value switch { 1 => "", _ => null });
        Debug.Fail(string.Empty);
        Debug.Fail(flag ? " " : "");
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
    void M(bool condition, bool flag, int value)
    {
        {|RH2006:Debug.Assert(condition, string.Empty)|};
        {|RH2006:Debug.Assert(condition, flag ? "" : null)|};
        {|RH2006:Debug.Assert(condition, flag ? " " : string.Empty)|};
        {|RH2006:Debug.Assert(condition, flag ? "" : throw new InvalidOperationException())|};
        {|RH2006:Debug.Assert(condition, value switch { 1 => "", _ => null })|};
        {|RH2007:Debug.Fail(string.Empty)|};
        {|RH2007:Debug.Fail(flag ? " " : "")|};
    }
}
```

Unchanged, on the other side of the boundary — one branch or arm may have text:

```csharp
using System.Diagnostics;

class C
{
    void M(bool condition, bool flag, int value, string message)
    {
        Debug.Assert(condition, flag ? "" : "Condition must hold.");
        Debug.Assert(condition, flag ? "" : message);
        Debug.Assert(condition, value switch { 1 => "", _ => "Condition must hold." });
        Debug.Fail(flag ? "" : "Unreachable branch.");
    }
}
```

is not reported, before and after.

### Rule pages of RH2006 and RH2007

Before: "Constant `null`, empty, and whitespace-only messages are treated as missing text."

After: "Constant `null`, empty, and whitespace-only messages, `string.Empty`, and a conditional or `switch` expression none of whose results has text are treated as missing text."

## Decisions

### `string.Empty` and a conditional without text on every path are no message

Option A of thoenissen/Reihitsu#1250 Q1, decided in question round 7b of thoenissen/Reihitsu#912.

### The `switch` expression is included

thoenissen/Reihitsu#1250 Q1 asked about a conditional "(or `switch`)" expression and SHARED-DEBUG-001's coverage sentence left out both; the relayed answer names conditionals. This doc includes the `switch` expression as the same case. Pending the maintainer's confirmation in this run.

### Two requirements

`string.Empty` and the conditional have different reasons — a spelling of `""` versus no text on any path — so they are SHARED-DEBUG-002 and SHARED-DEBUG-003; SHARED-DEBUG-001 keeps the constants.

## Alternatives considered

- **Judge every non-constant expression by every value it can produce** (`??`, concatenations, interpolations with `string.Empty` holes) — rejected for this change: the decision names `string.Empty` and conditionals, and the other forms are left unspecified rather than decided on the way.
- **Only conditionals, not `switch` expressions** — open as an output question of this run.
