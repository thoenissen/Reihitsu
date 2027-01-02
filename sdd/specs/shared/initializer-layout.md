# Shared — Initializer layout

| | |
|---|---|
| ID prefix | SHARED-INIT |
| Status | Active |
| Code owners | `InitializerLayoutAnalysisUtilities` |
| Uses | FMT-INDENT-023, FMT-INDENT-030, SHARED-COMMENT-011, SHARED-DIAG-011 |

This spec covers what the rules that check the layout of object and collection initializers share: when a brace or an element stands at the column it belongs in, also with a comment or other code in front of it on its line, and when a complex element initializer (`{ 1, 2 }` inside a collection initializer) is laid out correctly. Each rule that uses this spec states which initializers it checks, the columns it expects, and where it reports.

## Non-goals

- Which initializers a rule checks, the column it expects for a brace or an element, and where its diagnostic is — each rule's spec, such as RH5301, RH5303, and RH5304.
- Array initializers, anonymous object creations, collection expressions, and list patterns.

## Requirements

### SHARED-INIT-001 — The first code on a line is checked, and a comment in front of it anchors the line

A rule that uses this requirement and checks the column at which a brace or an element of an initializer starts MUST check a token in front of which comments may stand as follows, with every comment in the token's leading trivia taken into account:

- A comment that starts an earlier line than the token's — only whitespace stands in front of it on that line — MUST start at the expected column; in front of a closing brace, one level (four columns) deeper. This holds whether the comment ends above the token's line or on it. A further comment that starts on an earlier line, behind a comment that starts that line or behind the end of a comment that started on a line above it, MUST NOT be checked, also when it ends on the token's line: the comment that starts its line is that line's first element (SHARED-COMMENT-011).
- A comment that starts the token's line — only whitespace stands in front of it on that line — MUST start at the expected column. Every further comment on the token's line in front of the token, whether behind that comment or behind the end of a comment that started on an earlier line, MUST NOT be checked, for the same reason.
- Every further line of a `///` comment MUST start its `///` at the same column as the comment's first line.
- When a comment ends on the token's line, the token itself MUST NOT be checked: it may follow the comment anywhere on that line. Otherwise the token MUST start at the expected column.
- A token behind other code on its line MUST be treated as not starting at the expected column, whatever column it stands in. Other code is any token that ends on that line in front of it, a brace and a comma included, also when that token started on an earlier line. A comment is no code: a token with nothing but comments and whitespace in front of it on its line is judged by the points above.

Why: The formatter indents the first thing on a line, and a comment that starts the line is that first thing; the code after it on the same line, a further comment included, keeps its distance to that comment. A comment that starts above a closing brace belongs to the last element of the block, so it is indented like the elements, also when it ends on the brace's line. Each element and each brace starts a line of its own in the formatter's layout, so a token behind other code is out of place, and the right column there is a coincidence; the maintainer decided that it is reported, also behind a comma at the start of the line.

Example — RH5301, whose braces belong at the column of `new` and whose members one level deeper:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }

    void M()
    {
        var c = new C
                /* open */ {
                    // first
                    P = 1,
                    /* second */ Q = 2
                    // end
                };
        var d = new C
                {
                    P = 1
                    /* last
                       one */ };
    }
}
```

is not reported, while a comment that starts its line in the wrong column is reported on the member behind it, and a comment that starts above a closing brace in the column of the brace instead of one level deeper is reported on the object creation:

```csharp
class C
{
    int P { get; set; }

    void M()
    {
        var c = new C
                {
            /* shifted */ {|RH5301:P = 1|}
                };
        var d = {|RH5301:new C
                {
                    P = 1
                /* last
                   one */ }|};
    }
}
```

Example — RH5301, with several comments in front of a member on its line: only the comment that starts the line is checked, so

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }

    void M()
    {
        var c = new C
                {
                    /* a */ /* b */ P = 1,
                    Q = 2
                };
    }
}
```

is not reported, while the same comments starting their line in the wrong column are reported on the member behind them:

```csharp
class C
{
    int P { get; set; }

    void M()
    {
        var c = new C
                {
            /* a */ /* b */ {|RH5301:P = 1|}
                };
    }
}
```

Example — RH5301, with a further comment behind the comment that starts an earlier line: only the comment that starts that line is checked, also when the further comment ends on the member's line, so

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    int R { get; set; }

    void M()
    {
        var c = new C
                {
                    /* a */ /* b */
                    P = 1,
                    /* c */ /* d
            */ Q = 2,
                    R = 3
                };
    }
}
```

is not reported: `/* b */` and `/* d` are not checked, and `Q = 2` stands behind a comment that ends on its line.

Example — RH5301, with a member, a closing brace, and an opening brace in their columns behind other code:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }

    C()
    {
    }

    C(int p)
    {
    }

    void M()
    {
        var a = new C
                {
                    P = int.Parse(
        "1"),       {|RH5301:Q = 2|}
                };
        var b = {|RH5301:new C
                {
                    P = int.Parse(
        "1")    }|};
        var c = {|RH5301:new C(int.Parse(
        "1"))   {
                    P = 1
                }|};
    }
}
```

while a member that only the end of a comment stands in front of is the first code on its line, so its column decides:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }

    void M()
    {
        var a = new C
                {
                    P = 1, /* one
                two */  {|RH5301:Q = 2|}
                };
        var b = new C
                {
                    P = 1, /* one
            two */  Q = 2
                };
    }
}
```

`Q = 2` starts in column 24 in `a` and in column 20, the member column, in `b`. The comment stands behind the comma, not in the member's leading trivia, so the member's own column is checked.

### SHARED-INIT-002 — A wrapped complex element is laid out as a block

A rule that uses this requirement MUST accept a complex element initializer (`{ 1, 2 }` inside a collection initializer) that is on one line. A complex element initializer that spans several lines MUST be treated as misaligned when:

- its closing brace does not start at the column of its opening brace; or
- one of its expressions does not start one level (four columns) deeper than the opening brace.

The columns follow SHARED-INIT-001, so an expression or a closing brace behind other code on its line — the opening brace or an earlier expression — is out of its column. The column of the opening brace is the column at which the brace itself stands on its line. When a comment ends on the opening brace's line in front of it, SHARED-INIT-001 checks the comment's column and not the brace's, and the brace stands behind the comment: the closing brace and the expressions MUST then be measured from the column the brace stands in behind the comment, not from the comment's column. When no comment ends on that line in front of the brace — the comment, if any, stands on a line above, or there is none — the brace starts its line, and its column is the column of that line.

Why: A complex element is a small initializer of its own. On one line it reads as one value; once it is wrapped, its braces and its expressions follow the same block layout as the initializer around it, so the nesting stays visible. The formatter measures the opening brace where it stands, also behind a comment that leads its line (FMT-INDENT-023, FMT-INDENT-030); measuring it from the comment instead would report the formatter's output.

Example — RH5303, which reports a misaligned complex element on its first misplaced part:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = new Dictionary<int, int>
                {
                    { 1, 2 },
                    {
                        3,
                        4
                    },
                    {
                        5,
                      {|RH5303:6|}
                    },
                    {
                        7, {|RH5303:8|}
                    },
                    {|RH5303:{
                        9,
                        10
                  }|}
                };
    }
}
```

Example — RH5303, an expression in its column behind the last line of the one in front of it, and one in its column behind a comma:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = new Dictionary<int, int>
                {
                    {
                        int.Parse(
        "1"),           {|RH5303:2|}
                    },
                    {
                        3
                      , {|RH5303:4|}
                    }
                };
    }
}
```

Example — RH5303, a comment leads the line of a complex element's opening brace, which stands in column 28; the expressions start one level deeper than the brace, and the closing brace starts under it:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = new Dictionary<int, int>
                {
                    /* e */ {
                                1,
                                2
                            },

                    // f
                    {
                        3,
                        4
                    }
                };
    }
}
```

is not reported — the comment `// f` stands on a line of its own above the second element, so that element's brace starts its line and is measured at that line's column, 20. Measured from the comment `/* e */` instead, the first element is misaligned: its closing brace does not start at the brace's column, so RH5303 reports the whole complex element:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = new Dictionary<int, int>
                {
                    /* e */ {|RH5303:{
                        1,
                        2
                    }|}
                };
    }
}
```

### SHARED-INIT-003 — An initializer inside a non-verbatim interpolation is not reported before C# 11

A rule that uses this requirement MUST NOT report an object creation, a brace, or an element of its initializer when the object creation stands, at any depth, inside an interpolation of an interpolated string that is not verbatim — one that starts with `$"`, not with `$@"` or `@$"` — and the code is compiled with C# 10 or earlier. This holds also when a verbatim interpolated string lies between the object creation and that interpolation. An object creation inside an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains, an object creation that only contains an interpolated string, such as the value of one of its members, and every object creation when the code is compiled with C# 11 or later MUST be reported as the rule's own requirements state.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break (CS8967), so the braces and elements of an initializer inside it cannot start lines of their own, and the layout the rule asks for cannot be written there (SHARED-DIAG-011). An interpolation of a verbatim interpolated string accepts line breaks in every language version, and an interpolated string inside the initializer holds none of the lines the rule checks.

Example — RH5301 and RH5303:

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }

    string M() => $"a {new C { P = 1 }.P} b {new List<int> { 1, 2 }.Count}";

    string N() => $@"x {$"a {new C { P = 1 }.P} b"} y";

    void O()
    {
        var a = {|RH5301:new C { P = $"{1}".Length }|};
    }
}
```

is reported only at `O` when the code is compiled with C# 10 or earlier. When it is compiled with C# 11 or later, the object creations in `M` and `N` are reported as well:

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }

    string M() => $"a {{|RH5301:new C { P = 1 }|}.P} b {{|RH5303:new List<int> { 1, 2 }|}.Count}";

    string N() => $@"x {$"a {{|RH5301:new C { P = 1 }|}.P} b"} y";
}
```

In an interpolation of a verbatim interpolated string, the object creation is reported in every language version:

```csharp
class C
{
    int P { get; set; }

    string M() => $@"a {{|RH5301:new C { P = 1 }|}.P} b";
}
```
