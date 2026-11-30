# RH2009 judges the initializers of fields, properties, and events

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH2009-002, RH2009-005, RH2009-006, RH2009-007 |
| Depends on | [method-complexity-rule.md](method-complexity-rule.md) |

## What

RH2009 judges the initializer of a field (a `const` field included), of a field-like event, and of a property as it judges the expression body of a property (RH2009-007). The value behind `=` is scored from nesting level 0, the bodies of its lambdas and anonymous methods count toward it one level deeper, the no-nesting exception of RH2009-004 applies, and the diagnostic stands on the member's name with the existing message (RH2009-006). An initializer without a lambda is judged too. Each variable of a declaration with several variables is judged on its own.

A lambda in a constructor initializer (`: base(…)`, `: this(…)`), in the arguments of a primary constructor's base type, or in top-level statements stays unjudged (RH2009-005). A lambda is still never judged on its own.

## Why

Until now, an initializer was the one place where complex code escaped every complexity limit. A deeply nested lambda in a field initializer was never reported, while the same code written as an expression-bodied property (`Func<int[], int> Score => values => { … };`) was judged and reported. The rule's first version left the initializer lambda as a follow-up. That version decided that a lambda is read as part of its member and has no name to report on, so the member that holds the initializer is judged, not the lambda.

## Visible output changes

All of the following were checked against the current analyzer: every input compiles, and none of the fields, properties, or events below is reported today. The "after" scores equal what the current analyzer reports for the same code written as an expression-bodied property.

### A lambda in a field initializer

Input, without a `reihitsu.json` (limit 15):

```csharp
using System;

class C
{
    private static readonly Func<int[], int> Score = values =>
    {
        int total = 0;

        foreach (var value in values)
        {
            if (value > 0)
            {
                if (value % 2 == 0)
                {
                    for (int i = 0; i < value; i++)
                    {
                        if (i % 3 == 0)
                        {
                            total += i;
                        }
                        else if (i % 5 == 0)
                        {
                            total -= i;
                        }
                    }
                }
            }
        }

        return total;
    };
}
```

Before: not reported.

After: reported on the field's name, "This member has a cognitive complexity of 21, which exceeds the limit of 15.":

```csharp
    private static readonly Func<int[], int> {|RH2009:Score|} = values =>
```

### A `const` field, a property, and an event field initializer

Input, with `{ "design": { "maximumMethodComplexity": 2 } }`:

```csharp
using System;

class C
{
    private const bool Strict = true;

    private const bool Upper = false;

    private const int Mode = Strict ? (Upper ? 2 : 1) : 0;

    private int _start = Strict ? 1 : 0;

    public Func<int, int> Next { get; } = value =>
    {
        if (value > 0)
        {
            if (value > 1)
            {
                return value - 1;
            }
        }

        return 0;
    };

    public event Action<int> Changed = value =>
    {
        foreach (var digit in value.ToString())
        {
            if (digit == '0')
            {
                Console.WriteLine(value);
            }
        }
    };
}
```

Before: not reported.

After: `Mode` is reported with a cognitive complexity of 3, and `Next` and `Changed` are reported with 5 each. `_start` has 1 and no nesting increment, so it is not reported:

```csharp
    private const int {|RH2009:Mode|} = Strict ? (Upper ? 2 : 1) : 0;

    public Func<int, int> {|RH2009:Next|} { get; } = value =>

    public event Action<int> {|RH2009:Changed|} = value =>
```

### Several lambdas in one initializer

Input, without a `reihitsu.json`. Each lambda nests three `if` statements (`if (value > 0) { if (value > 1) { if (value > 2) { return 3; } } } return 0;`, and the same with `<` for `[2]`):

```csharp
private static readonly Dictionary<int, Func<int, int>> Handlers = new()
{
    [1] = value => { /* three nested if statements */ },
    [2] = value => { /* three nested if statements */ },
};
```

Before: not reported.

After: both lambdas count toward the field, 9 each. The field is reported, "This member has a cognitive complexity of 18, which exceeds the limit of 15.":

```csharp
private static readonly Dictionary<int, Func<int, int>> {|RH2009:Handlers|} = new()
```

### Two variables in one declaration

Input, with `{ "design": { "maximumMethodComplexity": 1 } }`:

```csharp
private static readonly Func<int, int> Clamp = value =>
                                       {
                                           if (value > 0)
                                           {
                                               if (value > 10)
                                               {
                                                   return 10;
                                               }
                                           }

                                           return 0;
                                       },
                                       Sign = value =>
                                       {
                                           if (value > 0)
                                           {
                                               return 1;
                                           }

                                           if (value < 0)
                                           {
                                               return -1;
                                           }

                                           return 0;
                                       };
```

Before: not reported.

After: `Clamp` is reported with a cognitive complexity of 5. `Sign` has 4, but its only nesting comes from the lambda, so it is not reported:

```csharp
private static readonly Func<int, int> {|RH2009:Clamp|} = value =>
```

### A property with an initializer and accessor bodies

Input, with `{ "design": { "maximumMethodComplexity": 2 } }`:

```csharp
class C
{
    private const int Default = 2;

    public int Level
    {
        get => field > 0 ? (field > 1 ? 2 : 1) : 0;
        set => field = value;
    } = Default > 0 ? (Default > 1 ? 2 : 1) : 0;
}
```

Before: only `get` is reported, with a cognitive complexity of 3.

After: `get` is still reported, and the property is now reported on its name with the initializer's complexity of 3:

```csharp
    public int {|RH2009:Level|}
    {
        {|RH2009:get|} => field > 0 ? (field > 1 ? 2 : 1) : 0;
```

### Unchanged

- A lambda in a constructor initializer or in a primary constructor's base-type arguments: not reported before or after (RH2009-005 example).
- An initializer whose only nesting comes from its lambdas, such as `Sign` above: not reported before or after.
- Two variables of one declaration whose lambdas score 9 each, `Up = value => { … }, Down = value => { … };`, without a `reihitsu.json`: not reported before or after, since each variable is judged on its own and the scores are not summed to 18.
- A local function declared in an initializer's lambda: judged on its own before and after, and it does not count toward the field.

### Documentation

- `documentation/rules/RH2009.md`: the description names the initializers of fields, properties, and events as checked, and says that a lambda in one counts toward that field, property, or event.
- `documentation/cognitive-complexity.md`: *What is scored* names the initializers, and the sentence "A lambda in a field, property, or event initializer belongs to no method and is not scored." becomes a statement that such a lambda counts toward its field, property, or event, while one in `: base(…)` or `: this(…)` is not scored.

## Decisions

### An initializer is judged like a property's expression body

Maintainer answer 1A, in the shape batch of this run. A field (`const` included), property, or event field initializer is judged like a property's expression body. Its lambdas count one nesting level deeper, the no-nesting exception applies, and the diagnostic stands on the member's name with the existing message. An initializer without a lambda is judged too.

### Constructor initializers, primary-constructor base-type arguments, and top-level statements stay unjudged

Maintainer answer 2A, in the shape batch of this run.

### Each variable of a declaration is judged on its own

Maintainer answer A, in the pre-test batch of this run. In a declaration with several variables (`Up = …, Down = …`), each field is judged on its own, by its own initializer, with its own score and its own diagnostic on its own name; the complexities are not summed across the declaration. Each variable has its own name, which RH2009-006 needs as its location, and its own initializer, and the same code written as two expression-bodied properties is judged the same way.

Both sides of the boundary, without a `reihitsu.json` (limit 15), with two lambdas that each nest three `if` statements and score 9:

- In two variables of one declaration, `Up = value => { … }, Down = value => { … };`, `Up` and `Down` have 9 each and neither is reported (RH2009-007 example).
- In the initializer of one field, the `Handlers` dictionary, both lambdas count toward that field, which has 18 and is reported (RH2009-007 example).

### An initializer scores nothing for recursion

A field, an event, and a property are not a method or a local function. When a lambda in the initializer invokes the delegate that its own member holds, this is not recursion under RH2009-003, as it is not for an expression-bodied property today.

## Alternatives considered

- **Each lambda judged on its own, scored from nesting level 0 and reported on its `=>` with a new message** (the issue's proposal) — rejected by answer 1A. It needs a new location and a new message. It scores the same code differently from the expression-bodied property it equals. It also lets an initializer with several lambdas stay under the limit, because no lambda reaches the limit on its own.
- **Leave initializers unjudged** — rejected by answer 1A. Complex code would keep escaping the rule by moving behind `=`.
- **Judge constructor initializers toward their constructor** — rejected by answer 2A. A constructor initializer is not part of the body, as RH2008 decides for line counts, and a complex lambda there is rare.
- **Judge a declaration with several variables as one, summing their scores and reporting on the first variable** — rejected by the maintainer's answer A. The diagnostic needs one name to stand on, and the same code written as two expression-bodied properties is judged one property at a time.
- **Judge only initializers that hold a lambda** — rejected by answer 1A. The condition is the initializer, as for an expression body, not its content. An initializer without a lambda practically never reaches the limit.
