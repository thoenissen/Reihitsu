# An initializer assigned inside an object initializer keeps its opening brace on the `=` line, whatever it holds

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | FMT-BREAK-016 (changed: owns the gap in front of the opening brace of every initializer assigned inside an object initializer, not only of a collection initializer), FMT-BREAK-021 (changed: names those initializers, the empty one, the one that sets members, and the one that sets entries through an index included), FMT-INDENT-023 (changed: such a brace no longer starts a line, so no column of the assigned member is decided for it), RH5111-002 (changed: reports every such initializer whose opening brace stands below the `=`, not only a collection initializer), RH5111-004 (example added: the fix joins such a brace). RH5304-001 and RH5304-004 point at FMT-BREAK-016 for the brace's line; their behavior does not change. |

## What

An initializer that is the right operand of an assignment inside an object initializer — to a member (`Inner = { … }`) or to an index (`[0] = { … }`) — keeps its opening brace on the line of the `=`, and FMT-BREAK-016 joins it there when the author wrote it on a later line, whatever the initializer holds: a collection initializer (`Items = { 1 }`, `Headers = { { "a", "b" } }`), as on `main`, and now also an object initializer that sets members (`Inner = { X = 1 }`) or entries through an index (`Headers = { ["a"] = "b" }`), and an empty initializer (`Items = { }`), which the parser reads as an object initializer. Its elements and its closing brace stay on lines of their own (FMT-BREAK-021); the closing brace takes the opening brace's column, and the elements one level deeper (FMT-INDENT-023). An object creation behind the `=` (`Next = new D { X = 3 }`) is not such an initializer and keeps its own layout.

RH5111 reports every such assignment whose opening brace stands below the `=`, not only one whose initializer is a collection initializer, and its code fix joins the brace to the `=`. The rule page of RH5111 loses its *Exceptions* section.

## Why

On `main` the formatter puts the opening brace of such an initializer on the `=` line only when the parser reads it as a collection initializer, so the brace of `Items = { 1 }` stays on the `=` line, while the brace of `Items = { }` and of `Inner = { X = 1 }` goes on a line of its own: adding or removing an element, or an assignment inside the braces, moves the brace. The two ways of writing the entries of a dictionary differ the same way: `Headers = { { "a", "b" } }` keeps its brace on the `=` line, `Headers = { ["a"] = "b" }` does not. The line of that brace also depends on what the initializer holds further down: `Inner = { X = 1, Inner = { X = 2 } }` keeps its outer brace on the `=` line in a first run, and a second run moves it onto a line of its own, so the output is not stable (input `e` and `f` below). The maintainer decided that every such initializer is laid out like the collection initializer (*Decisions*). FMT-BREAK-016 already requires the value of every assignment to start on the operator line; with those answers, no exception from it remains for these initializers, and RH5111, which reports a value below its `=` (RH5111-002), loses the exception it made for them, whose stated reason was the brace's own line.

## Visible output changes

### Formatter output

Input:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }

    public D Inner { get; set; } = new D();
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; set; } = new D();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    void M()
    {
        var a = new C { Items = { } };
        var b = new C { Inner = { X = 1 } };
        var c = new C
                {
                    Inner =
                    {
                        X = 1
                    }
                };
        var d = new C { Inner =

            { X = 1 } };
        var e = new C { Inner = { X = 1, Inner = { X = 2 } } };
        var f = new C { Map = { [0] = { X = 1 } } };
        var g = new C { Headers = { ["a"] = "b" } };
        var h = new C { Headers = { { "a", "b" } } };
    }
}
```

Before (`main`, first run of `scripts/format.sh`; a second run moves the outer brace of `e` and of `f` onto a line of its own below its `=`, with the lines inside it one level below that brace; `g` and `h` are stable):

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }

    public D Inner { get; set; } = new D();
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; set; } = new D();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    void M()
    {
        var a = new C
                {
                    Items =
                    {
                    }
                };
        var b = new C
                {
                    Inner =
                    {
                        X = 1
                    }
                };
        var c = new C
                {
                    Inner =
                    {
                        X = 1
                    }
                };
        var d = new C
                {
                    Inner =
                    {
                        X = 1
                    }
                };
        var e = new C
                {
                    Inner = {
                                X = 1,
                                Inner =
                                {
                                    X = 2
                                }
                            }
                };
        var f = new C
                {
                    Map = {
                              [0] =
                              {
                                  X = 1
                              }
                          }
                };
        var g = new C
                {
                    Headers =
                    {
                        ["a"] = "b"
                    }
                };
        var h = new C
                {
                    Headers = {
                                  { "a", "b" }
                              }
                };
    }
}
```

After (`h` unchanged; `g` laid out like `h`):

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }

    public D Inner { get; set; } = new D();
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; set; } = new D();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    void M()
    {
        var a = new C
                {
                    Items = {
                            }
                };
        var b = new C
                {
                    Inner = {
                                X = 1
                            }
                };
        var c = new C
                {
                    Inner = {
                                X = 1
                            }
                };
        var d = new C
                {
                    Inner = {
                                X = 1
                            }
                };
        var e = new C
                {
                    Inner = {
                                X = 1,
                                Inner = {
                                            X = 2
                                        }
                            }
                };
        var f = new C
                {
                    Map = {
                              [0] = {
                                        X = 1
                                    }
                          }
                };
        var g = new C
                {
                    Headers = {
                                  ["a"] = "b"
                              }
                };
        var h = new C
                {
                    Headers = {
                                  { "a", "b" }
                              }
                };
    }
}
```

The same output follows for the code a node-level code fix formats. Every code fix that formats a node holding such an assignment through the formatter writes the new layout; four that format it directly:

### Code-fix results

The class `D` of these inputs:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }

    public D Inner { get; set; } = new D();

    public List<D> All { get; } = new List<D>();
}
```

RH5301 (object initializer of the object creation) — input, result before, result after:

```csharp
class C
{
    void M()
    {
        var b = new D { Inner = { X = 1 } };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    Inner =
                    {
                        X = 1
                    }
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    Inner = {
                                X = 1
                            }
                };
    }
}
```

RH5111 (the value below the declarator's `=`) — input, result before, result after:

```csharp
class C
{
    void M()
    {
        var b =
            new D
            {
                Inner =
                {
                    X = 1
                }
            };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    Inner =
                    {
                        X = 1
                    }
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    Inner = {
                                X = 1
                            }
                };
    }
}
```

RH5303 (collection initializer of the object creation) — input, result before, result after:

```csharp
class C
{
    void M()
    {
        var b = new List<D> { new D { Inner = { X = 1 } } };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new List<D>
                {
                    new D
                    {
                        Inner =
                        {
                            X = 1
                        }
                    }
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new List<D>
                {
                    new D
                    {
                        Inner = {
                                    X = 1
                                }
                    }
                };
    }
}
```

RH5304 (the assignment `All = { … }`) — input, result before, result after:

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    All =
                    {
                        new D { Inner = { X = 1 } }
                    }
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    All = {
                              new D
                              {
                                  Inner =
                                  {
                                      X = 1
                                  }
                              }
                          }
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var b = new D
                {
                    All = {
                              new D
                              {
                                  Inner = {
                                              X = 1
                                          }
                              }
                          }
                };
    }
}
```

### Diagnostics

RH5111 (a value below its `=`) — an empty initializer, one that sets members, one that sets entries through an index, and one assigned to an index, each with its opening brace below the `=`.

Input:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; } = new D();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    void M()
    {
        var c = new C
                {
                    Items =
                    {
                    },
                    Inner =
                    {
                        X = 1
                    },
                    Headers =
                    {
                        ["a"] = "b"
                    },
                    Map = {
                              [0] =
                              {
                                  X = 1
                              }
                          }
                };
    }
}
```

Before (`main`): not reported. RH5111 reports a collection initializer below its `=` (`L =⏎{ 1 }`), not these four.

After: each of the four assignments is reported; `Map`, whose brace stands on its `=` line, is not:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; } = new D();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    void M()
    {
        var c = new C
                {
                    {|RH5111:Items =
                    {
                    }|},
                    {|RH5111:Inner =
                    {
                        X = 1
                    }|},
                    {|RH5111:Headers =
                    {
                        ["a"] = "b"
                    }|},
                    Map = {
                              {|RH5111:[0] =
                              {
                                  X = 1
                              }|}
                          }
                };
    }
}
```

The fix joins each brace to its `=` and lays out the initializer from it (Fix All shown):

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    public List<int> Items { get; } = new List<int>();

    public D Inner { get; } = new D();

    public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    public Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    void M()
    {
        var c = new C
                {
                    Items = {
                            },
                    Inner = {
                                X = 1
                            },
                    Headers = {
                                  ["a"] = "b"
                              },
                    Map = {
                              [0] = {
                                        X = 1
                                    }
                          }
                };
    }
}
```

No other diagnostic changes: no layout or spacing rule with a code fix reports the new layout of the inputs above, before or after the fix.

### Rule pages

`documentation/rules/RH5111.md` loses its *Exceptions* section. Before:

```markdown
## Exceptions

An object-initializer member whose value is itself a nested initializer (`Member = { ... }`) is not required to start its value on the `=` line, because that opening brace belongs on a line of its own. See RH5304 for how those nested initializers are laid out.
```

After: the section is removed; the rest of the page, its examples included, is unchanged.

## Decisions

### The empty initializer and the initializer that sets members join the `=` like a collection initializer

The maintainer chose this layout for `Items = { }` and `Inner = { X = 1 }` (option B of the first output question of this change), over keeping their opening brace on a line of its own.

### The dictionary initializer and an initializer assigned to an index join the `=` too

The maintainer chose the same layout for `Headers = { ["a"] = "b" }` and for `[0] = { X = 1 }` inside an object initializer (option A of the second batch's first question), so the two ways of writing a dictionary's entries share one layout.

### A brace the author wrote below the `=` is joined

The maintainer chose to join the brace wherever the author wrote it (option A of the second batch's third question), as the brace of `Items = { 1 }` is joined on `main` (input `c` and `d`, `c` being the layout `main` writes).

### RH5111 reports these initializers below the `=`

The maintainer chose that RH5111 reports an empty initializer, one that sets members, one that sets entries through an index, and one assigned to an index, whose opening brace stands below the `=`, and that its fix joins the brace to the `=` (option B of the second batch's second question). The rule page's *Exceptions* section, whose reason no longer holds, is removed. RH5111-002 states it.

### The code fixes write the new layout

The maintainer accepted the changed results of the RH5301, RH5111, RH5303, and RH5304 fixes listed above (option A of the second batch's fourth question).

### One owner for the gap, whatever the initializer holds

FMT-BREAK-016 owns the gap between the assignment operator and the opening brace for every initializer assigned inside an object initializer, as it already did for a collection initializer, and FMT-BREAK-021 leaves that gap to it. The parser's kind of the initializer does not decide the brace's line.

## Alternatives considered

- **The opening brace of an empty initializer and of one that sets members starts its own line** — rejected by the maintainer (option A of the first output question of this change).
- **The dictionary initializer and an initializer assigned to an index keep their opening brace on a line of its own** — rejected by the maintainer (option B of the second batch's first question): `Headers = { ["a"] = "b" }` and `Headers = { { "a", "b" } }` would keep different layouts.
- **Only a brace the author wrote on the `=` line stays there** — rejected by the maintainer (option B of the second batch's third question).
- **RH5111 keeps its exception for these initializers, with a new reason on its rule page** — rejected by the maintainer (option A of the second batch's second question).
- **Decide the brace's line by the parser's kind of the initializer, as on `main`** — rejected: the same `{ }` would move when the first element is added, and the outer brace of a nested initializer is not stable across two runs.
