# RH5305 and RH5306 check every bracket and element of a wrapped list

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5305-001, RH5305-002, RH5305-004, RH5306-001, RH5306-002, RH5306-004 (changed), SHARED-FIX-019 (new), FMT-BREAK-022 (`Why:` only) |

## What

- **Every element's place is checked.** RH5305 and RH5306 report a wrapped collection expression or list pattern when an element does not start its line, or starts it in another column than four to the right of the opening bracket. Until now only an element on the line of a bracket or on a line on which another element starts was reported.
- **A comma belongs to the line of the element in front of it.** Both rules report a wrapped list with a comma on a later line than the one on which that element ends, whether the comma stands alone or in front of the next element.
- **The closing bracket has to start its line.** Until now only its column was checked, and RH5305 skipped the check when a comment starts the bracket's line. That comment is now judged in the bracket's place, as SHARED-COMMENT-011 states for every other rule.
- **RH5306 has no exemptions any more.** An inner pattern that spans several lines, a comment of any kind, and a preprocessor directive no longer keep a list pattern from being reported.
- **A misplaced comment in front of `[` withholds the fix of both rules** (SHARED-FIX-019): one that another rule reports for the place it stands at. A comment there that only RH5104 reports, and one behind the closing bracket whose line the fix does not change, leave the fix offered.

## Why

The two rules exist to put each element of a wrapped list on a line of its own, one level deeper than brackets that share a column. They checked only a part of that, so a list that violates it stayed unreported although the formatter lays it out again. These are gaps in the construct the rules name ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). Comments and directives do not change where the brackets and the elements belong; whether a comment may stand where it does is what the rules about comments decide.

Measured with both rules changed this way but without the check of the commas, neither reports anything in this repository's `src/` and `tests/` and in `thoenissen/Scruffy`. With that check, neither reports what the formatter writes for the inputs below, and RH5305 reports nothing in `src/`, where no line starts with a comma.

## Visible output changes

### 1. RH5305 · Collection expressions should be formatted correctly — elements in another column

```csharp
class C
{
    void M()
    {
        int[] a = [
              1,
                        2
                  ];
    }
}
```

Before: not reported. After: the collection expression is reported, and the fix gives

```csharp
class C
{
    void M()
    {
        int[] a = [
                      1,
                      2
                  ];
    }
}
```

RH5306 reports and fixes a list pattern with inner patterns in another column in the same way.

In a tuple and in a `for` header, the fix writes such a list on one line where the formatter does:

```csharp
class C
{
    void M(int[] v)
    {
        (int, int[]) a = (1, [
                                 1,
                               2
                             ]);
        var b = (1, v is [
                             1,
                           2
                         ]);

        for (var i = 0; v is [
                                 1,
                               2
                             ]; i++)
        {
        }
    }
}
```

Before: none of the three is reported. After: all three are reported, and the fix gives

```csharp
class C
{
    void M(int[] v)
    {
        (int, int[]) a = (1, [1, 2]);
        var b = (1, v is [1, 2]);

        for (var i = 0; v is [1, 2]; i++)
        {
        }
    }
}
```

A list there that was reported before is already fixed to one line.

### 2. RH5305 and RH5306 — an element behind the last line of another one, and a comma on a later line than its element

```csharp
class C
{
    void M()
    {
        int[] a = [
                      N(1,
                        2), 3
                  ];
        int[] b = [
                      1
                      , 2
                  ];
        int[] c = [
                      1
                      ,
                      2
                  ];
        int[] d = [
                      1,
                      2
                      ,
                  ];
    }

    int N(int a, int b)
    {
        return a;
    }
}
```

Before: none is reported. After: all four are reported, and the fix gives

```csharp
class C
{
    void M()
    {
        int[] a = [
                      N(1,
                        2),
                      3
                  ];
        int[] b = [
                      1,
                      2
                  ];
        int[] c = [
                      1,
                      2
                  ];
        int[] d = [
                      1,
                      2,
                  ];
    }

    int N(int a, int b)
    {
        return a;
    }
}
```

With a comment or a directive between the element and such a comma, as in `1 // one⏎,⏎2`, the list is reported without a fix: the formatter refuses that code (FMT-UNSUP-009).

### 3. RH5305 and RH5306 — a closing bracket behind an element, in the column of the opening one

```csharp
class C
{
    void M()
    {
        int[] a = [
                      N(1,
              2)  ];
    }

    int N(int a, int b)
    {
        return a;
    }
}
```

Before: not reported. In any other column, the bracket is reported already. After: reported, and the fix puts the bracket on a line of its own:

```csharp
class C
{
    void M()
    {
        int[] a = [
                      N(1,
              2)
                  ];
    }

    int N(int a, int b)
    {
        return a;
    }
}
```

### 4. RH5305 and RH5306 — a comment that starts the line of the closing bracket or of an element

```csharp
class C
{
    void M()
    {
        int[] a = [
                      1
            /* end */ ];
        int[] b = [
                  /* one */   1,
                      2
                  ];
    }
}
```

Before: neither is reported. After: both are reported, because the comment stands in the wrong column, and the fix gives

```csharp
class C
{
    void M()
    {
        int[] a = [
                      1
                  /* end */ ];
        int[] b = [
                      /* one */   1,
                      2
                  ];
    }
}
```

With the comment in the right column, neither is reported, wherever the bracket or the element behind it stands. An element or a closing bracket behind the end of a comment that starts on an earlier line is reported, without a fix: it does not start its line (SHARED-COMMENT-012), and the formatter refuses such code (FMT-UNSUP-026).

### 5. RH5306 · List patterns should be formatted correctly — an inner pattern over several lines

```csharp
class C
{
    bool M(string[] v)
    {
        return v is [{ Length: 1,
                       Length: > 0 }, "b",
                     "c"];
    }
}
```

Before: not reported. After: reported, and the fix gives

```csharp
class C
{
    bool M(string[] v)
    {
        return v is [
                        { Length: 1,
                          Length: > 0 },
                        "b",
                        "c"
                    ];
    }
}
```

### 6. RH5306 — a comment or a directive

```csharp
class C
{
    bool M(int[] v)
    {
        var a = v is [1,
                      // two
                      2];
        var b = v is [
#pragma warning disable
                         1, 2
#pragma warning restore
                     ];
        var c = v is [1, // one
                      2];
        var d = v is [1,
                      2] /* two */;
        var e = v is
                // own line
                [1,
                 2];

        return a;
    }
}
```

Before: none of the five is reported. After: all five are. The fix is offered for `a` and `b`. It is withheld for `c` and `d`, whose comment shares a line with code the fix changes (SHARED-FIX-017), and for `e` (change 8):

```csharp
class C
{
    bool M(int[] v)
    {
        var a = v is [
                         1,

                         // two
                         2
                     ];
        var b = v is [
#pragma warning disable
                         1,
                         2
#pragma warning restore
                     ];
        var c = v is [1, // one
                      2];
        var d = v is [1,
                      2] /* two */;
        var e = v is
                // own line
                [1,
                 2];

        return a;
    }
}
```

A `///` and a `/** */` comment behave like `//` and `/* */` in every place. A comment above a switch arm or above an element of a surrounding list, which is a valid place, no longer keeps the list pattern from being reported either, and there the fix is offered.

### 7. RH5305 and RH5306 — a comment behind the closing bracket

```csharp
class C
{
    bool M(int[] v)
    {
        int[] a = [
                      1, 2
                  ] /* two */;
        bool b = v is [
                          1, 2
                      ] /* two */;
        int[] c = [1,
                   2] /* two */;

        return b;
    }
}
```

Before: RH5305 reports `a` and `c`; the fix is offered for `a` and not for `c`. RH5306 does not report `b`. After: all three are reported. The fix is offered for `a` and `b`, because it does not change the comment's line, and not for `c`, whose last line it would split (SHARED-FIX-017):

```csharp
class C
{
    bool M(int[] v)
    {
        int[] a = [
                      1,
                      2
                  ] /* two */;
        bool b = v is [
                          1,
                          2
                      ] /* two */;
        int[] c = [1,
                   2] /* two */;

        return b;
    }
}
```

### 8. RH5305 and RH5306 — a misplaced comment in front of the opening bracket

```csharp
class C
{
    void M(int[] v)
    {
        var a = v is // same line
                [1,
                 2];
        int[] b =
            // in front
            [1,
             2];

        N(
            // argument
            [1,
             2]);
    }

    void N(int[] v)
    {
    }
}
```

Before: all three are reported, and the fix is offered for each. After: all three are reported, and no fix is offered. RH5049, RH5042, and RH5038 report the comments. The same holds for every comment in front of the bracket that a rule reports for its place, such as one behind a `?` (RH5045), behind the arrow of an expression-bodied member (RH5040), or inside a statement's header (RH5039).

This holds also where the rule that forbids the comment is turned off:

```csharp
class C
{
    void M(int[] v)
    {
#pragma warning disable RH5042, RH5049
        int[] a =
            // in front
            [1,
             2];
        var b = v is // same line
                [1,
                 2];
#pragma warning restore RH5042, RH5049
    }
}
```

Before: both are reported, and the fix gives

```csharp
class C
{
    void M(int[] v)
    {
#pragma warning disable RH5042, RH5049
        int[] a =
            // in front
            [
                1,
                2
            ];
        var b = v is // same line
                [
                    1,
                    2
                ];
#pragma warning restore RH5042, RH5049
    }
}
```

After: both are reported, and no fix is offered, so the code stays as written.

The fix stays offered, as before, for a comment that only RH5104 reports, because it shares its line with code, such as one behind the previous switch arm. The same holds for a comment on the line of a `return`, `not`, `and`, `or`, or `case`, of a cast, or of a lambda's `=>` in front of the bracket:

```csharp
class C
{
    bool M(int[] v)
    {
        return v switch
               {
                   [] => false, // none
                   [1,
                    2] => true,
                   _ => false
               };
    }
}
```

### 9. The rule pages

The pages of RH5305 and RH5306 say that each element or inner pattern is on its own line between the brackets, indented four spaces deeper than the brackets. Before, they did not name the indentation.

## Decisions

### Maintainer answers

- **The rules check the whole list.** Multi-line inner patterns and the column of the elements are gaps of the rules, the exemption for a comment or a directive goes, and every kind of comment is treated alike.
- **RH5306 reports a list pattern with a comment**, wherever the comment stands: inside on its own line, behind an inner pattern, behind the closing bracket, or on its own line between `is` and the opening bracket. This replaces answer 9 of [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md). The fix is offered for a comment inside on its own line and not for one between `is` and the bracket, which does not belong there. No new rule is needed for that comment: RH5049 reports it, and RH5104 reports the one behind the closing bracket.
- **No fix is offered when another rule reports the comment in front of the opening bracket as misplaced.** This holds for RH5305 and RH5306. Above a switch arm, a valid place, the fix is offered. This also replaces what [Comments and directives behind an assignment operator, an `=`, or a switch arm's `=>` are unsupported](../2026-11/assignment-and-arm-comment-unsupported.md) says about RH5305: the fix no longer stays offered for a collection expression behind a commented `=`, which RH5042 reports.
- **The fix is withheld whether the rule that forbids the comment is on or off** (change 8). Turning that rule off does not make the place a valid one.
- **Both rule pages name the indentation** (change 9): each element or inner pattern is indented four spaces deeper than the brackets, which the rules now check.
- **A comment that starts the line of the closing bracket in the wrong column is reported, and the fix is offered** (change 4). The formatter moves it there, and a comment in front of an element is judged alike.
- **A comment in front of the opening bracket that only RH5104 reports leaves the fix offered** (change 8), also on the line of a `return`, `not`, `and`, `or`, or `case`, of a cast, or of a lambda's `=>`. RH5104 asks for a line of its own, not for another place in the code.
- **An element behind a comma that starts the line, and a closing bracket behind an element also in the column of the opening one, are reported, and the fix is offered** (changes 2 and 3). Neither starts its line.
- **A comment behind the closing bracket withholds the fix only when the fix would change its line** (change 7), also when another rule forbids the comment there.
- **A comma alone on its line is reported, and the fix is offered** (change 2). The comma belongs to the list the rules are about, and the formatter moves it.

### A list in a tuple or a `for` header follows the formatter's one-line layout

The formatter keeps a tuple and a `for` header on one line where it can, and the lists in them with it (FMT-BREAK-099, FMT-BREAK-100, unchanged). RH5305-004 and RH5306-004 now say so: the fix writes one line there, or one element per line where a line break has to stay. The fixes did this before for the lists the rules reported.

### The withheld fix has one statement for both rules

Both fixes withhold for the same reason, so SHARED-FIX-019 states it once and the two specs name it. It names the cause, the verdict of the rule that forbids the comment, and not a list of places, so that a place a comment rule starts or stops reporting changes the fix with it.

### The blank line above a comment inside the list is the formatter's

The issue asked that the fix write no blank line above a `///` comment, as it wrote none above a `//` comment. Both kinds now get the blank line the formatter writes above a comment on its own line, so they are alike without a change here (SHARED-FIX-007).

## Alternatives considered

- **Compare the elements only with each other, not with the bracket** — rejected: elements that share a wrong column would stay unreported, and the formatter moves them.
- **Keep RH5305's exemption for a comment in front of the closing bracket, and give it to RH5306** — rejected: the rules judge a comment at the start of an element's line, and SHARED-COMMENT-011 treats a bracket's line no differently.
- **Withhold the fix for every comment in front of the opening bracket** — rejected: a comment above a switch arm or above an element is where it belongs.
- **Count RH5104 among the rules that withhold the fix** — rejected: a comment behind the previous arm describes that arm, the fix does not touch its line, and SHARED-FIX-017 already states when such a comment withholds a fix.
