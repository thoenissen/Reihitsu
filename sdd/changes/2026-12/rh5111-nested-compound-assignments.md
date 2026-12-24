# RH5111 reports every wrapped assignment, nested and compound ones included

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5111-001, RH5111-002, RH5111-003, RH5111-004, RH5111-005, RH5111-006, FMT-BREAK-016, FMT-UNSUP-020, SHARED-DIAG-010 |

## What

RH5111 reports a wrapped assignment expression whichever operator it has and wherever it stands. Two groups of assignments gain a report:

- a simple assignment that is the whole value of the `=` of a declarator or a property, such as `var b = x⏎= 4;`;
- a compound assignment, with any of the operators `+=`, `-=`, `*=`, `/=`, `%=`, `&=`, `|=`, `^=`, `<<=`, `>>=`, `>>>=`, and `??=`, in every place an assignment can stand.

The code fix treats both as it treats every other assignment: it lays out the reported assignment and leaves the code around it as written. A comment or a directive between the target and the operator, or between the operator and the value, keeps the report and withholds the fix. The non-goal *Compound assignments* is dropped.

The message of the rule names the assignment operator instead of the equals operator, for every report.

The changes of FMT-BREAK-016, FMT-UNSUP-020, and SHARED-DIAG-010 only bring their statements about RH5111 up to date; the formatter's output does not change.

## Why

An assignment is the construct RH5111 names. Leaving out a position or an operator is a gap inside that construct, which belongs to the rule (P11, `sdd/README.md`). `y = x⏎= 4;` was reported and `var y = x⏎= 4;` was not, although the same assignment is nested in both; `x⏎+= 1;` separates target and value exactly as `x⏎= 1;` does. The formatter lays all of them out alike (FMT-BREAK-016), so the rule accepted code that formatting the document changes.

## Visible output changes

### A simple assignment that is the whole value of a declaration's `=`

```csharp
class C
{
    static int s;
    static int F = s
        = 1;
    int P { get; } = s =
        2;

    void M()
    {
        int x;
        var b = x =
            4;
        var c = x
            = 5;
        for (var i = x
                 = 0; i < 1; i++)
        {
        }
    }
}
```

Before: not reported. After: each inner assignment is reported —

```csharp
class C
{
    static int s;
    static int F = {|RH5111:s
        = 1|};
    int P { get; } = {|RH5111:s =
        2|};

    void M()
    {
        int x;
        var b = {|RH5111:x =
            4|};
        var c = {|RH5111:x
            = 5|};
        for (var i = {|RH5111:x
                 = 0|}; i < 1; i++)
        {
        }
    }
}
```

— and the fix gives

```csharp
class C
{
    static int s;
    static int F = s = 1;
    int P { get; } = s = 2;

    void M()
    {
        int x;
        var b = x = 4;
        var c = x = 5;
        for (var i = x = 0; i < 1; i++)
        {
        }
    }
}
```

Where the declarator is wrapped as well, as in `var c⏎= x⏎= 4;`, the declarator was reported before and still is; the assignment that is its value gets a diagnostic of its own.

### Compound assignments

```csharp
using System;

class C
{
    event EventHandler E;

    void M(int x, int? n)
    {
        x
            += 1;
        x +=
            1;
        n
            ??= 1;
        var b = x
            += 1;
        E +=
            (o, e) =>
            {
                x = 1;
            };
    }
}
```

Before: not reported. After: each compound assignment is reported —

```csharp
using System;

class C
{
    event EventHandler E;

    void M(int x, int? n)
    {
        {|RH5111:x
            += 1|};
        {|RH5111:x +=
            1|};
        {|RH5111:n
            ??= 1|};
        var b = {|RH5111:x
            += 1|};
        {|RH5111:E +=
            (o, e) =>
            {
                x = 1;
            }|};
    }
}
```

— and the fix gives

```csharp
using System;

class C
{
    event EventHandler E;

    void M(int x, int? n)
    {
        x += 1;
        x += 1;
        n ??= 1;
        var b = x += 1;
        E += (o, e) =>
             {
                 x = 1;
             };
    }
}
```

### A comment or a directive in a gap of a newly reported assignment

```csharp
class C
{
    void M(int x)
    {
        int y;

        x // c
            += 1;
        x += // c
            1;
        var b = y // c
            = 1;
    }
}
```

Before: not reported. After: each of the three is reported, and no fix is offered.

```csharp
class C
{
    void M(int x)
    {
        int y;

        {|RH5111:x // c
            += 1|};
        {|RH5111:x += // c
            1|};
        var b = {|RH5111:y // c
            = 1|};
    }
}
```

### The message

Before, for every report of the rule:

```text
Assignment target and equals operator must be on the same line, and the equals operator and the start of the value must be on the same line.
```

After, for every report of the rule, also one for `=`:

```text
Assignment target and assignment operator must be on the same line, and the assignment operator and the start of the value must be on the same line.
```

### The rule page

`documentation/rules/RH5111.md` says "assignment operator" where it said "`=` operator", names compound and nested assignments among what the rule covers, and shows a compound assignment in its example:

```csharp
total
    += 1;
```

```csharp
total += 1;
```

### Unchanged

- A nested or a compound assignment on one line, such as `var d = x = 6;` and `x += 1;`, is not reported.
- A wrapped binary operator, `a = a⏎+ 1;`, is not reported.
- The `=` of an anonymous-object member, a `let` clause, a using alias, and an attribute's named argument is not reported.

## Decisions

### A nested simple assignment is reported in every position

The maintainer decided that a wrapped simple assignment that is the whole value of a declaration's `=` is reported and that the fix joins it. This position was the only one left out; the requirement therefore names the construct, every assignment expression, instead of a list of positions. A list would miss members.

### Compound assignments are reported like simple ones

The maintainer decided that every wrapped compound assignment is reported, for every compound operator and in every place an assignment can stand, that the fix joins it, and that a comment or a directive in a gap keeps the report without a fix.

### One message that fits every operator

The maintainer decided that the message says "assignment operator" instead of "equals operator", for every report of the rule. The title of the rule and the title of the code fix fit every operator already and stay as they are.

### One diagnostic per wrapped construct

A wrapped construct inside another reported construct gets its own diagnostic, as RH5111-003 states one diagnostic per construct and as `y =⏎x⏎= 4;` was reported before.

### An `=` that belongs to another construct stays out

An anonymous-object member, a `let` clause, a using alias, and an attribute's named argument write an `=` but are no assignments. Under P11 the rule is not widened to them, although the formatter joins their gaps too.

## Alternatives considered

- **Keep both groups unreported** — rejected: the rule would go on accepting some wrapped assignments and reporting others with the same shape.
- **Extend the list of reported positions** — rejected: the analyzer decides by the kind of the expression, and a list misses members.
- **Keep the message "equals operator", also for `+=`** — rejected: `+=` is no equals operator.
- **A second message for compound assignments** — rejected: one text fits every operator.
