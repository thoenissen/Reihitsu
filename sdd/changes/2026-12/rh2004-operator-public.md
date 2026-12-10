# The RH2004 fix adds `public` to an operator or conversion operator

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH2004-007 (added; an exception to SHARED-FIX-003's first condition for this requirement only), SHARED-FIX-003 (clarified: a *Compile errors* bullet points to the RH2004-007 exception; no behavior change), RH2004-006 (coverage sentence points to RH2004-007; no behavior change) |

## What

The RH2004 code fix adds `public` to a reported operator declaration or conversion operator declaration, instead of the `private` it writes today. This holds for every declaration of those two syntax kinds the rule reports — unary and binary operators, their `checked` forms, the instance compound assignment, increment, and decrement operators, and implicit and explicit conversion operators — whether a class, struct, record, record struct, union, or extension block declares it, or it stands directly in a namespace or at file level. The fix is offered and writes `public` also when the operator's signature names a less accessible type, where the result reports an inconsistent-accessibility error instead of CS0558. The modifier stands where RH2004-006 places the default accessibility. What is reported does not change, and RH2004-006 still covers every other declaration.

Explicit interface implementations of operators and conversion operators are not reported (RH2004-003), and an operator declared directly in an interface is not reported (RH2004-004); neither is touched by this change.

## Why

C# allows only `public` on a user-defined operator. Without it, a static operator or conversion operator fails with CS0558 and an instance compound assignment, increment, or decrement operator with CS9308; compiling the examples below confirms both. A reported operator therefore never compiles. RH2004-006 adds the default accessibility of the declaration's context, `private` inside a type or extension block, which removes the diagnostic but leaves the compile error in place. `public` is the one accessibility the language allows on it — the only one under which it compiles, unless its signature names a less accessible type, where none does — so the fix can be delivered comprehensively instead of being withheld (thoenissen/Reihitsu#1435, split from thoenissen/Reihitsu#1288; the question was thoenissen/Reihitsu#1254 Q1).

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

4. The code-fix result for an operator whose signature names a less accessible type:

   ```csharp
   // input
   internal struct S
   {
   }

   public static class Extensions
   {
       extension(S)
       {
           static S operator -(S a) => a;
       }
   }
   ```

   ```csharp
   // before (CS0558 stays)
           private static S operator -(S a) => a;
   ```

   ```csharp
   // after (CS0558 is replaced by CS0056 and CS0057)
           public static S operator -(S a) => a;
   ```

5. The code-fix result for an operator declared directly in a namespace (the same at file level):

   ```csharp
   // input
   namespace N
   {
       static int operator -(int a) => a;
   }
   ```

   ```csharp
   // before
   namespace N
   {
       internal static int operator -(int a) => a;
   }
   ```

   ```csharp
   // after
   namespace N
   {
       public static int operator -(int a) => a;
   }
   ```

The code-fix title stays "Add default access modifier" for operators as well.

The rule page `documentation/rules/RH2004.md` does not change: a reported operator never compiles, so code people build never meets the case, and the page's advice for the normal case stays true.

## Decisions

### `public` for every operator and conversion operator the rule reports

The maintainer chose that the fix writes `public` on every reported operator and conversion operator — static, `checked`, instance compound assignment, increment, and decrement, implicit and explicit conversion — in every container: class, struct, record, record struct, union, and extension block (visible output changes 1 to 3). The condition is the declaration's syntax kind, not the operator it declares, because the language rule that forces `public` is stated for every user-defined operator. Limiting the change to the static operators the issue names would leave the instance compound assignment, increment, and decrement operators with a `private` that fails with CS9308 — the same defect.

### `public` also when the signature names a less accessible type

The maintainer chose that the fix is offered and writes `public` also when a parameter type, the return type, a type argument of either, or the extension block's receiver type is less accessible than the operator becomes (visible output change 4). The result then reports CS0056 or CS0057 instead of the input's CS0558; RH2004-007 states this as an exception to SHARED-FIX-003's first condition, for that requirement only. No accessibility compiles for such an input, `public` is the one the language allows, and the remaining error names the type to change. Telling the case apart would need the compiler's accessibility check inside the fix, for a shape that never compiles either way.

### `public` for an operator outside any type

The maintainer chose that an operator declared directly in a namespace or at file level also gets `public`, not `internal` (visible output change 5). The decision follows the declaration's kind; the error that an operator outside a type has anyway (CS0116 or CS9348) stays, and the fix adds none.

### The code-fix title stays

The maintainer chose to keep the one title "Add default access modifier" for operators too: the rule keeps one action, and the preview shows the `public` it writes. No resource text changes.

### The fix adds only the accessibility

An operator that lacks `static` as well as an accessibility keeps lacking it: RH2004 asks for a stated accessibility, and adding `static` is a different change that the compiler reports on its own.

## Alternatives considered

- **Withhold the fix on operators and conversion operators** — rejected by the maintainer: the only legal accessibility is known, so the fix can be delivered comprehensively (`sdd/policy.md`, *Code-fix coverage*).
- **Add `public static`** — rejected: the rule is about the accessibility only; see the decision above.
- **Cover only static operators and conversion operators** — rejected: the instance operators fail the same way; see the decision above.
- **Withhold the fix only where the signature names a less accessible type** — rejected by the maintainer: it needs the compiler's result inside the fix for a rare shape that does not compile either way.
- **Keep `internal` for an operator outside any type** — rejected by the maintainer: the decision follows the declaration's kind, and `internal` leaves CS0558 in place.
- **A separate code-fix title for operators, such as "Add access modifier 'public'"** — rejected by the maintainer: one title keeps the rule's one action, and the preview shows the keyword.
