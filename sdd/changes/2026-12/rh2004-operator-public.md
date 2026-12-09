# The RH2004 fix adds `public` to an operator or conversion operator

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH2004-007 (added), RH2004-006 (coverage sentence points to RH2004-007; no behavior change) |

## What

The RH2004 code fix adds `public` to a reported operator declaration or conversion operator declaration, instead of the `private` it writes today. This holds for every declaration of those two syntax kinds the rule reports — unary and binary operators, their `checked` forms, the instance compound assignment, increment, and decrement operators, and implicit and explicit conversion operators — whether a class, struct, record, record struct, union, or extension block declares it. The modifier stands where RH2004-006 places the default accessibility. What is reported does not change, and RH2004-006 still covers every other declaration.

Explicit interface implementations of operators and conversion operators are not reported (RH2004-003), and an operator declared directly in an interface is not reported (RH2004-004); neither is touched by this change.

## Why

C# allows only `public` on a user-defined operator. Without it, a static operator or conversion operator fails with CS0558 and an instance compound assignment, increment, or decrement operator with CS9308; compiling the examples below confirms both. A reported operator therefore never compiles. RH2004-006 adds the default accessibility of the declaration's context, `private` inside a type or extension block, which removes the diagnostic but leaves the compile error in place. `public` is the one accessibility under which the declaration compiles, so the fix can be delivered comprehensively instead of being withheld (thoenissen/Reihitsu#1435, split from thoenissen/Reihitsu#1288; the question was thoenissen/Reihitsu#1254 Q1).

## Visible output changes

1. The code-fix result for an operator and two conversion operators:

   ```csharp
   // input
   public struct S
   {
       static S operator -(S a) => a;

       static implicit operator int(S value) => 0;

       static explicit operator S(int value) => default;
   }
   ```

   ```csharp
   // before
   public struct S
   {
       private static S operator -(S a) => a;

       private static implicit operator int(S value) => 0;

       private static explicit operator S(int value) => default;
   }
   ```

   ```csharp
   // after
   public struct S
   {
       public static S operator -(S a) => a;

       public static implicit operator int(S value) => 0;

       public static explicit operator S(int value) => default;
   }
   ```

2. The code-fix result for a `checked` operator and the instance compound assignment and increment operators:

   ```csharp
   // input
   public class C
   {
       public static C operator -(C a) => a;

       static C operator checked -(C a) => a;

       void operator +=(C other)
       {
       }

       void operator ++()
       {
       }
   }
   ```

   ```csharp
   // before
   public class C
   {
       public static C operator -(C a) => a;

       private static C operator checked -(C a) => a;

       private void operator +=(C other)
       {
       }

       private void operator ++()
       {
       }
   }
   ```

   ```csharp
   // after
   public class C
   {
       public static C operator -(C a) => a;

       public static C operator checked -(C a) => a;

       public void operator +=(C other)
       {
       }

       public void operator ++()
       {
       }
   }
   ```

3. The code-fix result for an operator in an extension block:

   ```csharp
   // input
   using System;

   public struct S
   {
   }

   public static class Extensions
   {
       extension(S)
       {
           /// <summary>Adds.</summary>
           [Obsolete]
           static S operator +(S a, S b) => a;
       }
   }
   ```

   ```csharp
   // before
   using System;

   public struct S
   {
   }

   public static class Extensions
   {
       extension(S)
       {
           /// <summary>Adds.</summary>
           [Obsolete]
           private static S operator +(S a, S b) => a;
       }
   }
   ```

   ```csharp
   // after
   using System;

   public struct S
   {
   }

   public static class Extensions
   {
       extension(S)
       {
           /// <summary>Adds.</summary>
           [Obsolete]
           public static S operator +(S a, S b) => a;
       }
   }
   ```

The rule page `documentation/rules/RH2004.md` does not change: a reported operator never compiles, so code people build never meets the case, and the page's advice for the normal case stays true.

## Decisions

### `public` for every operator and conversion operator the rule reports

The condition is the declaration's syntax kind, not the operator it declares, because the language rule that forces `public` is stated for every user-defined operator. Limiting the change to the static operators the issue names would leave the instance compound assignment, increment, and decrement operators with a `private` that fails with CS9308 — the same defect.

### The fix adds only the accessibility

An operator that lacks `static` as well as an accessibility keeps lacking it: RH2004 asks for a stated accessibility, and adding `static` is a different change that the compiler reports on its own.

## Alternatives considered

- **Withhold the fix on operators and conversion operators** — rejected: the only legal accessibility is known, so the fix can be delivered comprehensively (`sdd/policy.md`, *Code-fix coverage*).
- **Add `public static`** — rejected: the rule is about the accessibility only; see the decision above.
- **Cover only static operators and conversion operators** — rejected: the instance operators fail the same way; see the decision above.
