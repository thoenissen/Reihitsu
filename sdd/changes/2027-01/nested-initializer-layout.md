# RH5301 and RH5304 check initializers at every depth, and a brace, member, or element has to be the first code on its line

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH5301-005 (new); RH5301-001, RH5301-002, RH5301-003, RH5301-004, RH5303-001, RH5303-002, RH5304-001, RH5304-002, SHARED-INIT-001, SHARED-INIT-002 (changed); FMT-BREAK-021 (its reason only) |

## What

- **RH5301 (Object initializer should be formatted correctly) also checks an object initializer assigned inside another object initializer**, such as `Inner = { P = 1 }`, `Headers = { ["a"] = 1 }`, `Items = { }`, or `[0] = { P = 1 }`, at any depth. The closing brace belongs in the column of the opening brace and every member one level deeper. An initializer whose braces stand on one line is not reported.
- **RH5304 (Nested collection initializer assignments should be formatted correctly) also checks an assignment inside such an assigned initializer**, at any depth, by the conditions it has today.
- **RH5301, RH5303, and RH5304 report a brace, a member, or an element that stands in its column behind other code.** Each of them has to be the first code on its line, apart from the opening brace behind an `=`. A comment in front is judged as before.
- **The RH5301 fix lays out the assignment** where the diagnostic is about an assigned initializer or a member of one, and the object creation otherwise, as before.
- **One Fix All of RH5301 corrects every diagnostic it starts from**, also a misplaced member behind a member with a diagnostic of its own, as SHARED-FIX-002 requires of every Fix All.

Not changed: the formatter, the command-line tool, and the diagnostics' messages and severities.

## Why

RH5301 and RH5304 looked only at the initializer directly behind a `new`. The formatter lays out an initializer at every depth (FMT-BREAK-021, FMT-INDENT-023), and the construct is the one each rule names, so the silence was a gap of the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The rules also compared columns only, so a member that happened to reach its column behind the end of another one was accepted, although the layout they ask for puts each on a line of its own.

## Visible output changes

In every block, a marked span is one diagnostic after the change, unless the text calls the block the state before it. Entry by entry, the text says which of them are reported before it.

### 1. RH5301 · an object initializer assigned inside another one

Before: none is reported by RH5301. After: a brace out of its column is reported on the whole assignment, a member out of its column on that member.

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }
    List<int> Items { get; } = new();
    Dictionary<string, int> Headers { get; } = new();
    Dictionary<int, C> Map { get; } = new();

    void M()
    {
        var a = new C
                {
                    {|RH5301:Items = {
                      }|},
                    {|RH5301:Inner = { P = 1,
                              Q = 2 }|},
                    Headers = {
                                  ["a"] = 1,
                              {|RH5301:["b"] = 2|}
                              },
                    Map = {
                              {|RH5301:[0] = {
                                        P = 1
                              }|}
                          }
                };
    }
}
```

Each initializer is judged on its own, as nested object creations are, so an assignment inside a reported object creation has a diagnostic of its own. Before, only the object creation is reported:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = {|RH5301:new C
            {
                {|RH5301:Inner = {
                    P = 1
                }|}
            }|};
    }
}
```

Not reported, before and after — braces on one line, and the layout the rule asks for:

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }
    List<int> Items { get; } = new();
    Dictionary<string, int> Headers { get; } = new();
    Dictionary<int, C> Map { get; } = new();

    void M()
    {
        var a = new C
                {
                    Inner = { P = 1, Q = 2 },
                    Headers = { ["a"] = 1 },
                    Items = { }
                };
        var b = new C
                {
                    Inner = {
                                P = 1
                            },
                    Items = {
                            }
                };
    }
}
```

### 2. RH5301 · an opening brace below the `=`

Before and after, RH5111 (the value of an assignment starts on the line of its `=`) reports both assignments. After, RH5301 measures each block from its own opening brace and reports the second as well:

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }
    List<int> Items { get; } = new();
    Dictionary<string, int> Headers { get; } = new();
    Dictionary<int, C> Map { get; } = new();

    void M()
    {
        var a = new C
                {
                    Inner =
                    {
                        P = 1
                    },
                    {|RH5301:Headers =
                    {
                      ["a"] = 1
                        }|}
                };
    }
}
```

### 3. RH5301 · a member or a brace in its column behind other code

Before: none is reported. After:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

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
        var c = new C
                {   {|RH5301:P = 1|},
                    Q = 2
                };
        var d = new C
                {
                    Inner = {   {|RH5301:P = 1|},
                                Q = 2
                            }
                };
    }
}
```

The comma is code too, so a member behind a comma at the start of its line is reported wherever it stands. Before, the two diagnostics on `Q = 2` in `a` and `b` and the one on `P = 1` are reported already, because these members are out of their column; the one in `c`, where the member stands in its column and the comma two columns left of it, is new:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    P = 1
                    , {|RH5301:Q = 2|}
                };
        var b = new C
                {
                      {|RH5301:P = 1|}
                    , {|RH5301:Q = 2|}
                };
        var c = new C
                {
                    P = 1
                  , {|RH5301:Q = 2|}
                };
    }
}
```

The fix moves the comma behind the member in front of it, as it does today for `a` and `b`, and gives all three the same layout:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    P = 1,
                    Q = 2
                };
        var b = new C
                {
                    P = 1,
                    Q = 2
                };
        var c = new C
                {
                    P = 1,
                    Q = 2
                };
    }
}
```

Where a comment stands between the member in front and the comma (`P = 1 // one`, with `, Q = 2` on the next line), no fix is offered, as today for the layouts of `a` and `b`: the formatter refuses that code (SHARED-FIX-010).

### 4. RH5303 (Collection initializer should be formatted correctly) and RH5304 · an element or a closing brace in its column behind other code

Before: none is reported. After, RH5303 reports the element, or the whole object creation for the closing brace; an expression of a wrapped `{ key, value }` element is reported on that expression:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<int>
                {
                    int.Parse(
        "1"),       {|RH5303:2|}
                };
        var b = {|RH5303:new List<int>
                {
                    int.Parse(
        "1")    }|};
        var c = new Dictionary<int, int>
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

RH5304 reports the whole assignment:

```csharp
using System.Collections.Generic;

class C
{
    C Inner { get; } = new C();
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    {|RH5304:L = {
                            int.Parse(
        "1"),               2
                        }|}
                };
        var b = new C
                {
                    {|RH5304:L = {
                            int.Parse(
        "1")            }|}
                };
    }
}
```

An element behind a comma at the start of its line is reported like a member. Before, both rules report `a` and `b`, whose elements are out of their column, as after the change; only `c` is new:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<int>
                {
                    1
                    , {|RH5303:2|}
                };
        var b = new List<int>
                {
                      {|RH5303:1|}
                    , {|RH5303:2|}
                };
        var c = new List<int>
                {
                    1
                  , {|RH5303:2|}
                };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    {|RH5304:L = {
                            1
                            , 2
                        }|}
                };
        var b = new C
                {
                    {|RH5304:L = {
                              1
                            , 2
                        }|}
                };
        var c = new C
                {
                    {|RH5304:L = {
                            1
                          , 2
                        }|}
                };
    }
}
```

### 5. RH5304 · a collection initializer assigned inside a nested object initializer

Before: not reported. After:

```csharp
using System.Collections.Generic;

class C
{
    C Inner { get; } = new C();
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    Inner = {
                                {|RH5304:L = {
                                      1
                                    }|}
                            }
                };
    }
}
```

The fix gives the layout it gives at the first level:

```csharp
using System.Collections.Generic;

class C
{
    C Inner { get; } = new C();
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    Inner = {
                                L = {
                                        1
                                    }
                            }
                };
    }
}
```

On one line, `L = { 1 }` stays accepted.

### 6. RH5301 · what the fix lays out

Before: none of the two is reported. After, each fix lays out the assignment whose initializer is out of place, the code inside its members included, as the fix of an object creation does today: `1+2` gets its spaces, and the wrapped call is joined. The code around the assignment stays:

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }
    List<int> Items { get; } = new();
    Dictionary<string, int> Headers { get; } = new();
    Dictionary<int, C> Map { get; } = new();

    void M()
    {
        var  a = new C
                 {
                     {|RH5301:Inner = { P = 1+2,
                        Q = int.Parse(
                            "3") }|},
                     Headers = {
                                   ["a"] = 4, // four
                                 {|RH5301:["b"]=5|}
                               },
                     Q=5
                 };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }
    List<int> Items { get; } = new();
    Dictionary<string, int> Headers { get; } = new();
    Dictionary<int, C> Map { get; } = new();

    void M()
    {
        var  a = new C
                 {
                     Inner = {
                                 P = 1 + 2,
                                 Q = int.Parse("3")
                             },
                     Headers = {
                                   ["a"] = 4, // four
                                   ["b"] = 5
                               },
                     Q=5
                 };
    }
}
```

The fix is withheld where every fix is: where it would change a line that a comment shares with code (SHARED-FIX-017), and where the formatter refuses the code (SHARED-FIX-010). A comment behind a member on a line of its own, such as `// four` above, keeps the fix; here it does not, because the line has to be split:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    {|RH5301:Inner = {
                                P = 1, /* second */ Q = 2
                      }|}
                };
    }
}
```

### 7. RH5301 · an assignment that is misplaced and has a misplaced brace

Before: one diagnostic, because the assignment is a misplaced member; its braces are not checked. After: still one diagnostic, not two on the same code, and the fix lays out the object creation, as before, which corrects both:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                  {|RH5301:Inner = {
                        P = 1
                    }|},
                    Q = 2
                };
    }
}
```

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {
                                P = 1
                            },
                    Q = 2
                };
    }
}
```

### 8. RH5301 and RH5303 · a diagnostic that moves from a member or an element to the code around it

Where a brace stands in its column behind other code and a member, an element, or an expression of the same initializer is out of its column, the member, the element, or the expression is reported before, and the code the brace belongs to after: the brace is now out of place as well, and a misplaced brace is reported alone (RH5301-003, RH5303-004). The fix writes the same code before and after.

Before:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
          {|RH5301:P = 1|} };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var b = new List<int>
                {
                    1,
          {|RH5303:2|}     };
        var c = new Dictionary<int, int>
                {
                    {
              {|RH5303:3|},4   }
                };
    }
}
```

After:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = {|RH5301:new C
                {
          P = 1 }|};
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var b = {|RH5303:new List<int>
                {
                    1,
          2     }|};
        var c = new Dictionary<int, int>
                {
                    {|RH5303:{
              3,4   }|}
                };
    }
}
```

The fix, before and after:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    P = 1
                };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var b = new List<int>
                {
                    1,
                    2
                };
        var c = new Dictionary<int, int>
                {
                    {
                        3,
                        4
                    }
                };
    }
}
```

RH5304 reports the whole assignment for every part, so none of its diagnostics moves.

### 9. RH5301 · one Fix All corrects a misplaced member behind a member with a diagnostic of its own

Both diagnostics are reported before and after:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {|RH5301:new C
                    {
                        P = 1
                    }|},
                  {|RH5301:Q = 2|}
                };
    }
}
```

Before, one Fix All corrects `Inner` only, and a second one is needed for `Q = 2`, whose fix lays out the code around `Inner` as well and was dropped for that reason:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = new C
                            {
                                P = 1
                            },
                  {|RH5301:Q = 2|}
                };
    }
}
```

After, one Fix All corrects both, as the single fixes applied one after another do:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = new C
                            {
                                P = 1
                            },
                    Q = 2
                };
    }
}
```

The same holds where the first diagnostic is one of the new ones. Before, only `Q = 2` is reported here, and its fix lays out the whole object creation; after, both are, and one Fix All still writes that result:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    {|RH5301:Inner = {
                                P = 1
                    }|},
                  {|RH5301:Q = 2|}
                };
    }
}
```

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {
                                P = 1
                            },
                    Q = 2
                };
    }
}
```

### 10. The RH5301 rule page

The page `documentation/rules/RH5301.md` says that the rule also covers an initializer assigned to a member once it spans several lines, and shows its layout:

```csharp
var obj = new Foo
          {
              Options = {
                            Name = "test",
                            Age = 5
                        }
          };
```

## Decisions

### RH5301 covers every object initializer assigned to a member

The maintainer decided that RH5301 reports the empty initializer and the dictionary initializer like the one that sets members. The list is complete; an initializer with plain elements is RH5304's. RH5301 reports all three behind `new` already, so the same braces are judged alike. An earlier decision of the maintainer had settled the initializer that sets members, and that RH5304 checks its construct inside a nested object initializer. An initializer assigned to an index (`[0] = { … }`) follows for the same reason: what stands in front of the `=` is not what the rule judges.

### One line is accepted

The maintainer decided that a nested initializer whose braces stand on one line is not reported, as RH5304 accepts `Items = { 1, 2 }`.

### Where the diagnostic is

The maintainer decided that a misplaced brace is reported on the whole assignment and a misplaced member on that member, as RH5301 does for an object creation.

### An opening brace below the `=`

The maintainer decided that RH5301 measures the block from its own opening brace, wherever that stands, and that RH5111 alone reports the place of the brace, so each diagnostic names a problem of its own.

### The first code on the line

The maintainer decided that every member and both braces have to be the first code on their line, for an object creation and for a nested initializer, and that RH5303 and RH5304 treat an element and a closing brace alike; a comment in front is judged as before. The formatter moves each to a line of its own, and the right column behind other code is a coincidence. The expressions and the closing brace of a wrapped complex element (`{ 1, 2 }`) follow for the same reason. The opening brace of an assigned initializer belongs on the line of the `=`, so the decision does not reach it.

### An assignment that is misplaced and has a misplaced brace

The maintainer decided that it gets one diagnostic, and that its fix lays out the whole object creation, which corrects both. Two identical diagnostics on one piece of code would read as one reported twice. Where the initializer around the assignment is an assigned one itself, the fix lays out the assignment that initializer belongs to, for the same reason: it is the fix of the misplaced member and corrects both.

### The code inside the members

The maintainer decided that the fix of a nested initializer formats the whole assignment, the code inside its members included: `1+2` becomes `1 + 2`, and a wrapped call is joined. Code outside the assignment stays. The fix of the same braces behind `new` does the same.

### Comma-first code

The maintainer decided that a member or an element in its column behind a comma (`, Q = 2` with the comma two columns left) is reported, by RH5301, RH5303, and RH5304. The other two comma-first layouts, with the comma in the column of the member and with both members two columns further right, are reported as before. An expression of a wrapped complex element behind a comma follows for the same reason: the comma is code in front of it.

### Fix All

No decision of the maintainer was needed: SHARED-FIX-002, which this change leaves as it is, requires that one Fix All corrects every diagnostic whose fix is offered. RH5301 did not meet it where the fix of one diagnostic lays out code that holds another, and the diagnostics on nested initializers make that common.

### One statement of the check

The condition is part of SHARED-INIT-001, which already says when a brace or an element stands in its column and which all three rules use, so the conditions of RH5303-002, RH5304-002, and SHARED-INIT-002 about sharing a line with a brace or an earlier element follow from it and go.

## Alternatives considered

- **A new rule, or RH5304, for the object initializers** — rejected: RH5301 already names the construct and reports it behind `new`.
- **The closing brace under the member name, the members one level from it** — rejected: FMT-INDENT-023 puts the closing brace under the opening one, and RH5304 asks the same of a collection initializer.
- **Reporting only the initializer that sets members** — rejected by the maintainer's answer.
- **Reporting a nested initializer on one line** — rejected by the maintainer's answer.
- **One diagnostic on the whole assignment for every finding, or one on the braces without the target** — rejected by the maintainer's answer.
- **RH5301 reporting every opening brace below the `=`, or none of these blocks** — rejected by the maintainer's answer.
- **Reporting only a member on the line of the opening brace, and leaving RH5303 and RH5304 as they are** — rejected by the maintainer's answers.
- **Two diagnostics for an assignment that is misplaced and has a misplaced brace** — rejected by the maintainer's answer.
- **A fix of a nested initializer that moves only its braces and the lines of its members and keeps `1+2`** — rejected by the maintainer's answer.
- **Accepting comma-first code whose members or elements stand in their column** — rejected by the maintainer's answer; the other comma-first layouts are reported already.
