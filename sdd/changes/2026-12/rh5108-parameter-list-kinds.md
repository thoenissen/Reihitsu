# RH5108 checks every parameter list in parentheses

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5108-001 (changed), RH5108-003 (example added); rule page `documentation/rules/RH5108.md` (*Description*, *Why is this a problem?*) |

## What

RH5108 reports a first parameter that starts below the opening parenthesis in every parameter list in parentheses. Until now it checked methods, constructors, local functions, operators, conversion operators, delegates, records, record structs, and unions. It now also checks:

- the primary constructor of a class or a struct;
- a parenthesized lambda;
- an anonymous method;
- an extension block;
- an interface, whose parameter list parses but does not compile (CS9122).

The code fix is the one RH5108 offers today: it lays out the parameter list (RH5108-003) and is withheld in the same cases (RH5108-004, RH5108-005). The diagnostic's location, message, and severity and the title of the fix do not change.

What stays unreported: a first parameter that a comment, a directive, or disabled text keeps off the line of the opening parenthesis (SHARED-JOIN-001), the parameter of a simple lambda, and the bracketed parameter list of an indexer.

## Why

thoenissen/Reihitsu#1158 and thoenissen/Reihitsu#1843 found that the formatter joins the first parameter in these lists (FMT-BREAK-011, FMT-BREAK-012) while no rule reports them. RH5108 names the parameter list as its construct, so a list it skips is the rule's own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). RH5105, RH5106, RH5107, and RH5109 already report the other parts of these lists; only RH5105 leaves out the parenthesized lambda, which has no name in front of its opening parenthesis. That reason does not reach RH5108: the first parameter of a lambda has an opening parenthesis to stand behind.

Since RH5109 does not report a list whose parameters all start on one line, no rule reports a lambda's or an anonymous method's list that is wrapped only behind its opening parenthesis.

## Visible output changes

The "before" states were measured on dedcf313 with `scripts/apply-fix.sh` (LF and CRLF alike). The "after" code was derived before the change was built: it is what the RH5106 fix, which lays out the same list the same way (RH5106-003), gives for the same input with the closing parenthesis on a line of its own. Each "after" list is also the list `scripts/format.sh` writes.

### 1. The primary constructor of a class or a struct

```csharp
// input
class P(
    int a)
{
    public int A => a;
}

struct S(
    int a, int b,
    int c)
{
    public int A => a + b + c;
}
```

Before: RH5108 does not report either list.

```csharp
// after: RH5108 on the first `int` of each list; the fix gives
class P(int a)
{
    public int A => a;
}

struct S(int a,
         int b,
         int c)
{
    public int A => a + b + c;
}
```

### 2. A parenthesized lambda and an anonymous method

```csharp
// input
using System;

class C
{
    void M()
    {
        Func<int, int> f = (
            int x) => x;
        Func<int, int, int> g = (
            int a, int b) => a + b;
        Func<int, int, int> h = delegate (
            int a, int b) { return a + b; };
    }
}
```

Before: RH5108 does not report any of the three lists.

```csharp
// after: RH5108 on the first `int` of each list; the fix gives
using System;

class C
{
    void M()
    {
        Func<int, int> f = (int x) => x;
        Func<int, int, int> g = (int a, int b) => a + b;
        Func<int, int, int> h = delegate (int a, int b) { return a + b; };
    }
}
```

The fix lays out the list and nothing behind it, as RH5108-003 states and as the RH5106 fix does for the same lists: the block of the anonymous method stays on its line, and a lambda expression that continues on a further line keeps that line's column. Once the fix has joined the list, RH5201 or RH5203 can therefore report such a line, for example a `.ToList()` that was aligned under the `.Select(...)` above it (RH5201) or an argument that was aligned under the first one (RH5203).

### 3. An extension block

```csharp
// input
static class E
{
    extension(
        int value)
    {
        public int Twice() => value * 2;
    }
}
```

Before: RH5108 does not report the list.

```csharp
// after: RH5108 on `int`; the fix gives
static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;
    }
}
```

### 4. An interface

```csharp
// input, which does not compile (CS9122)
interface I(
    int a)
{
}
```

Before: RH5108 does not report the list. RH5105, RH5106, RH5107, and RH5109 report theirs in such a list.

```csharp
// after: RH5108 on `int`; the fix gives
interface I(int a)
{
}
```

### 5. The rule page

`documentation/rules/RH5108.md`, *Description*:

> Before: The parameter list must begin on the same line as the declaration, immediately following the opening parenthesis. This applies to methods, constructors, local functions, operators, conversion operators, delegate declarations, record (and record struct) primary constructors, and the case-type lists of unions.
>
> After: The first parameter of a parameter list must be on the same line as the opening parenthesis. This applies to methods, constructors, local functions, operators, conversion operators, delegate declarations, the primary constructors of classes, structs, records, and record structs, the case-type lists of unions, extension blocks, anonymous methods, and parenthesized lambdas.

*Why is this a problem?*:

> Before: Starting the parameter list on the next line separates the declaration from its parameters and makes the signature harder to read at a glance.
>
> After: Starting the parameter list on the next line separates the parameters from the declaration or lambda they belong to and makes the signature harder to read at a glance.

## Decisions

### The maintainer's answers

On 2026-12-23, the maintainer decided every visible output change above as recommended:

- **Class and struct primary constructors** (change 1): both are reported and fixed.
- **Parenthesized lambdas and anonymous methods** (change 2): both are reported and fixed, not the anonymous method alone.
- **Extension blocks** (change 3): reported and fixed.
- **Interfaces** (change 4): reported and fixed, although the list does not compile.
- **The rule page** (change 5): the first sentences of *Description* and *Why is this a problem?* change and the list of kinds grows, instead of the list alone. The page does not name interfaces.

### The parentheses decide, not a list of owners

RH5108-001 is stated for every parameter list in parentheses and names the owners only as explanation. A requirement that listed the owners the rule checks is how the lists in 1 to 4 were missed.

### One change for both issues

The class and struct primary constructors of thoenissen/Reihitsu#1843 are one of the four kinds thoenissen/Reihitsu#1158 names, so one change doc covers both.

## Alternatives considered

- **Leave a parenthesized lambda out, as RH5105 does** — rejected with the answer to change 2: RH5105 leaves it out because no name stands in front of its opening parenthesis, and RH5106, RH5107, and RH5109 check it.
- **Leave an interface out, because its list does not compile** — rejected with the answer to change 4: the other four parameter-list rules report it, and the exception would need a case of its own.
- **A new rule for these lists** — rejected: they are the construct RH5108 names, not a different one (P11).
