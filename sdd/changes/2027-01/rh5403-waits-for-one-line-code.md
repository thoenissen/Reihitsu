# The RH5403 fix waits inside code that RH5417 or RH5405 reports for standing on one line

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | RH5403-005 (new: the fix is withheld inside code that RH5417 or RH5405 reports for standing on one line), RH5403-003 (points to it) |
| Depends on | [New rules report an embedded statement and an `else` that share a line with the code in front, and RH5403 reports an empty block on one line](../2026-12/embedded-statement-own-line.md) |

## What

RH5403 still reports every block it reported. Its fix is no longer offered when the statement of the block is, or stands at any depth in, one of these:

- the body of a function or an accessor that RH5417 reports;
- the body of an `if` or an `else` without braces that RH5405 reports and that starts on the last line of its header.

It does not matter whether that rule offers a fix there, or whether it is turned off or suppressed. Once the code around the block is laid out, the RH5403 fix is offered. A block inside another block that RH5403 reports is fixed as before.

## Why

The fix writes line breaks into the code around the block. That ended the report of the other rule, which is about code on one line, and left the code around the block in a layout that its rule no longer reported (thoenissen/Reihitsu#2613). The fixes of RH5120, RH5121, and RH5122 are withheld in the same code for the same reason (RH5120-008, RH5121-007, RH5122-007).

## Visible output changes

In each case below, RH5403 reports the block before and after the change.

1. The body of a method, a constructor, a finalizer, an operator, a conversion operator, or an accessor on one line, with an empty block or one that holds statements:

   ```csharp
   class C
   {
       void F(bool a, int c) { if (a) { c--; } }

       void G(bool a) { while (a) { } }
   }
   ```

   Before, the RH5403 fix gave this result, on which RH5417 reports nothing:

   ```csharp
   class C
   {
       void F(bool a, int c) { if (a)
                               {
                                   c--;
                               } }

       void G(bool a) { while (a)
                        {
                        } }
   }
   ```

   After, no RH5403 fix is offered on the input. The RH5417 fix is, and with the RH5403 fix behind it, the two give:

   ```csharp
   class C
   {
       void F(bool a, int c)
       {
           if (a)
           {
               c--;
           }
       }

       void G(bool a)
       {
           while (a)
           {
           }
       }
   }
   ```

2. The body of a local function, a lambda, or an anonymous method on one line, which RH5417 reports without a fix (RH5417-004):

   ```csharp
   using System;

   class C
   {
       void M(bool a, int c)
       {
           Action f = () => { if (a) { c--; } };
           Action g = delegate { if (a) { c--; } };
       }
   }
   ```

   Before, the RH5403 fix gave:

   ```csharp
   using System;

   class C
   {
       void M(bool a, int c)
       {
           Action f = () => { if (a)
                              {
                                  c--;
                              } };
           Action g = delegate { if (a)
                                 {
                                     c--;
                                 } };
       }
   }
   ```

   RH5417 reports nothing there. RH5207 reports the anonymous method, and its fix lays out the whole body. After, no RH5403 fix is offered until the body is laid out by hand or the file is formatted, so the anonymous method no longer reaches the RH5207 fix through the RH5403 fix.

3. The body of an `if` or an `else` without braces, on the last line of its header:

   ```csharp
   class C
   {
       void H(bool a, bool b, int c)
       {
           if (a) while (b) { c--; }
       }
   }
   ```

   Before, the RH5403 fix gave this result, on which RH5406 reports the `while` without a fix, and RH5405 nothing:

   ```csharp
   class C
   {
       void H(bool a, bool b, int c)
       {
           if (a) while (b)
                  {
                      c--;
                  }
       }
   }
   ```

   After, no RH5403 fix is offered on the input. The RH5405 fix is, and with the RH5403 fix behind it, the two give:

   ```csharp
   class C
   {
       void H(bool a, bool b, int c)
       {
           if (a)
           {
               while (b)
               {
                   c--;
               }
           }
       }
   }
   ```

4. The same body where RH5405 offers no fix either, because other code stands in front of the `if` on its line (SHARED-BRACE-003):

   ```csharp
   class C
   {
       void H(bool a, bool b, int c)
       {
           try { if (a) while (b) { c--; } } finally { c++; }
       }
   }
   ```

   Before, the RH5403 fix gave:

   ```csharp
   class C
   {
       void H(bool a, bool b, int c)
       {
           try { if (a) while (b)
                        {
                            c--;
                        } } finally { c++; }
       }
   }
   ```

   After, no RH5403 fix is offered until the `if` starts its line, by hand, by formatting the file, or by the fix of a rule that reports its place, and the RH5405 fix has run.

5. The same code with RH5417 or RH5405 turned off or suppressed:

   ```csharp
   class C
   {
   #pragma warning disable RH5417
       void F(bool a, int c) { if (a) { c--; } }
   #pragma warning restore RH5417
   }
   ```

   Before, the RH5403 fix gave the result of case 1 for `F`. After, no RH5403 fix is offered until the body is laid out by hand or the file is formatted.

## Decisions

### The fix waits wherever RH5417 or RH5405 reports the code around the block

The maintainer decided that the fix waits in all five cases, whether or not the other rule offers a fix there. No report of another rule is lost this way. The price is that a local function, a lambda, or an anonymous method on one line gets no fix until its body is laid out by hand or the file is formatted, which for an anonymous method gives up the two fixes that laid it out before.

### A block inside another RH5403 block is fixed as before

The maintainer decided that a block inside another block that RH5403 reports does not wait, unlike for the fixes of RH5120, RH5121, and RH5122: one Fix All still corrects both blocks (SHARED-FIX-013). Fixing the inner block alone first still ends the report of the outer one.

### Code that loses no fixable report does not withhold the fix

The maintainer decided that the fix stays as it was for a body below the header of its `if` or `else`, which RH5406 then reports with its fix; for a one-line block that no rule reports, such as the block of a `try`; for the body of a loop, which RH5120 still reports; for an `else if`; and for code whose braces stand on different lines.

### The rule page stays as it is

A withheld fix does not change what a rule page says (`sdd/policy.md`, *Code-fix coverage*).

## Alternatives considered

- **The fix lays out the code around the block as well** — rejected: that is code the diagnostic is not about (SHARED-FIX-006).
- **The fix also waits inside another RH5403 block** — rejected by the maintainer: a Fix All would correct only the outer block, and a second one the inner block.
- **The fix waits only where the other rule offers a fix** — rejected by the maintainer: the report of a lambda's or a local function's body would still be lost.
