# RH5117 and RH5118: analyzer rules for arms that share a line and for the closing parenthesis of an argument list

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | the new specs RH5117 and RH5118; RH5106 (title and message only) |
| Depends on | [One switch-expression arm per line, and argument lists that end like parameter lists](switch-arms-argument-lists.md) |

## What

Two new layout rules, both warnings that are enabled by default and both with a code fix that supports Fix All:

- **RH5117 — Switch expression arms must be placed on separate lines** reports each arm of a switch expression that starts on the line on which the arm in front of it ends. Its fix lays out the whole switch expression.
- **RH5118 — Closing parenthesis must be on line of last argument** reports the closing parenthesis of an argument list or of an attribute argument list that stands on a line below the last argument, or below the opening parenthesis of an empty list. Its fix lays out the whole list.

Both fixes keep the code of the parts they lay out as written: the code of an arm, and the code of an argument.

The title and the message of RH5106 now say "parameter" instead of "argument", because the rule checks parameter lists.

## Why

The formatter already writes both layouts (FMT-BREAK-059, FMT-BREAK-060), but no rule reported code that departs from them, so code that is not run through the formatter could keep it. An arm that shares a line is a different construct from the braces RH5206 names, and the closing parenthesis of an argument list a different one from the parameter list RH5106 names, so each gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, neither RH5117 nor RH5118 exists: none of the marked places below is reported by them. Each *after* of a fix is the result of one application per diagnostic.

### RH5117 — which arms are reported

```csharp
class C
{
    int M(int x, int y)
    {
        int a = x switch
                {
                    1 => 10, {|RH5117:2 => 20|},
                    _ => 0
                };
        int b = x switch
                {
                    1 => y switch
                         {
                             2 => 3,
                             _ => 4
                         }, {|RH5117:5 => 6|}, {|RH5117:_ => 0|}
                };
        int c = x switch { 1 => 10, {|RH5117:2 => 20|}, {|RH5117:_ => 0|} };
        int d = x switch
                { 1 => 10,
                    _ => 0
                };
        int e = x switch
                {
                    1 => 10
                    , _ => 0
                };

        return a + b + c + d + e;
    }
}
```

RH5206 reports the switch expression of `c` as before. An arm inside an interpolation that cannot hold a line break before C# 11 is not reported, as RH5206 does not report the switch expression there.

### RH5117 — what the fix writes

Input:

```csharp
class C
{
    int M(int x)
    {
        int a = x switch
                {
                    1 => 1+2, {|RH5117:2 => 20|}, {|RH5117:3 => 30|},
                      _ => 0
                };

        return x switch { 1 => a, {|RH5117:_ => 0|} };
    }
}
```

After:

```csharp
class C
{
    int M(int x)
    {
        int a = x switch
                {
                    1 => 1+2,
                    2 => 20,
                    3 => 30,
                    _ => 0
                };

        return x switch
               {
                   1 => a,
                   _ => 0
               };
    }
}
```

### RH5118 — which closing parentheses are reported

```csharp
using System;

[A(1, 2
   {|RH5118:)|}]
class C
{
    void N()
    {
        M(1,
          null
          {|RH5118:)|};
        M(1,
          () =>
          {
          }
          {|RH5118:)|};
        O(
            {|RH5118:)|};
        M(1, null // c
          );
    }

    void M(int a, Action b)
    {
    }

    void O()
    {
    }
}

class A : Attribute
{
    public A(int a, int b)
    {
    }
}
```

The list of the constructs is complete: the argument list of a call, of `new C(…)` and `new(…)`, of `: this(…)` and `: base(…)`, of the base type of a primary constructor, of `with(…)` in a collection expression, and of an attribute.

### RH5118 — what the fix writes

Input:

```csharp
class C
{
    void N()
    {
        M(1+2,
            3
            {|RH5118:)|};
        M(
            {|RH5118:)|};
    }

    void M(params int[] values)
    {
    }
}
```

After:

```csharp
class C
{
    void N()
    {
        M(1+2,
          3);
        M();
    }

    void M(params int[] values)
    {
    }
}
```

### RH5118 — a comment inside an argument, and one between the arguments

Input:

```csharp
using System;

class C
{
    void N()
    {
        M(1,
          () =>
          {
              // note
              Console.WriteLine();
          }
          {|RH5118:)|};
        M(1, // first
          null
          {|RH5118:)|};
    }

    void M(int a, Action b)
    {
    }
}
```

After — the fix is offered for the first call only:

```csharp
using System;

class C
{
    void N()
    {
        M(1,
          () =>
          {
              // note
              Console.WriteLine();
          });
        M(1, // first
          null
          {|RH5118:)|};
    }

    void M(int a, Action b)
    {
    }
}
```

### Texts

| Text | Before | After |
|---|---|---|
| RH5106 title and message | `Closing parenthesis or bracket must be on line of last argument` | `Closing parenthesis or bracket must be on line of last parameter` |
| RH5117 title and message | none | `Switch expression arms must be placed on separate lines` |
| RH5117 code fix | none | `Place each arm on its own line` |
| RH5118 title and message | none | `Closing parenthesis must be on line of last argument` |
| RH5118 code fix | none | `Move closing parenthesis` |

The heading of the RH5106 rule page and its row in the package's rule table change with the title, and both new rules get a page and a row. What RH5106 reports and what its fix writes stay the same. No formatter output changes.

## Decisions

### An arm is reported only behind another arm

The maintainer decided that RH5117 reports only an arm that starts on the line on which another arm ends, whatever comment stands between them. The rules for statements and for using directives draw the same line. Code behind an opening brace, and a comma at the start of a line, are misplaced braces and commas, not two arms sharing a line.

### A switch expression on one line gets both diagnostics

The maintainer decided that RH5117 reports it next to RH5206: correcting the braces by hand leaves the arms on one line, and either fix corrects both.

### One diagnostic per arm, on the whole arm

The maintainer decided this, as for statements and using directives that share a line: each mark names an arm that has to move.

### The fixes lay out the construct and keep the code of its parts

The maintainer decided for both rules that one application gives the final layout of the switch expression or of the argument list, while the code of each arm and of each argument stays as written. The value that is switched on keeps its code for the same reason: the diagnostic is not about it (SHARED-FIX-006). The RH5206 fix keeps formatting the arms as it does today (RH5206-003).

### Attribute argument lists, empty lists, and multi-line last arguments are covered

The maintainer decided that RH5118 covers an attribute's argument list as well: the mistake, the text, and the correction are the same, and a new rule can name both constructs from the start, where P11 keeps an existing rule from being widened. An empty list and a last argument over several lines are reported too, as the rule for parameter lists reports an empty list and the formatter moves the parenthesis in both cases. A parenthesis that a comment holds on its line is not reported.

### RH5106 says "parameter"

The maintainer decided it: the rule covers parameters, and RH5118 would otherwise have nearly the same text. The type names of the rule stay, since nobody outside the repository sees them.

### Texts and severity

The maintainer confirmed the texts in the table above, the severity Warning, and that both rules are enabled by default.

## Alternatives considered

- **Widen RH5206 to arms that share a line, and RH5106 to argument lists** — rejected: each is a different construct from the one the rule names (P11), and a project could not turn one of them off alone.
- **Report an arm behind the opening brace, or behind a comma that starts the line** — rejected: no other arm shares its line.
- **Report a switch expression on one line by RH5206 alone** — rejected: a project that turns RH5206 off would get no diagnostic for the arms.
- **Format the code inside the arms, as the RH5206 fix does, or move only the reported arm** — rejected: the first changes code the diagnostic is not about, and the second leaves the layout unfinished.
- **Move only the closing parenthesis** — rejected: the arguments would keep columns that RH5203 reports.
