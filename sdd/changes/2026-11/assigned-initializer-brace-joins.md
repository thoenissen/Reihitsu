# An initializer assigned inside an object initializer keeps its opening brace on the `=` line, whatever it holds

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | FMT-BREAK-016 (changed: owns the gap in front of the opening brace of every initializer assigned inside an object initializer, not only of a collection initializer), FMT-BREAK-021 (changed: names those initializers, the empty one and the one that sets members included), FMT-INDENT-023 (changed: such a brace no longer starts a line, so no column of the assigned member is decided for it). RH5304-001 and RH5304-004 point at FMT-BREAK-016 for the brace's line; their behavior does not change. |

## What

An initializer that is the right operand of an assignment inside an object initializer — to a member (`Inner = { … }`) or to an index (`[0] = { … }`) — keeps its opening brace on the line of the `=`, and FMT-BREAK-016 joins it there when the author wrote it on a later line, whatever the initializer holds: a collection initializer (`Items = { 1 }`), as on `main`, and now also an object initializer that sets members (`Inner = { X = 1 }`) and an empty initializer (`Items = { }`), which the parser reads as an object initializer. Its elements and its closing brace stay on lines of their own (FMT-BREAK-021); the closing brace takes the opening brace's column, and the elements one level deeper (FMT-INDENT-023). An object creation behind the `=` (`Next = new D { X = 3 }`) is not such an initializer and keeps its own layout.

## Why

On `main` the formatter puts the opening brace of such an initializer on the `=` line only when the parser reads it as a collection initializer, so the brace of `Items = { 1 }` stays on the `=` line, while the brace of `Items = { }` and of `Inner = { X = 1 }` goes on a line of its own: adding or removing an element, or an assignment inside the braces, moves the brace. The line of that brace also depends on what the initializer holds further down: `Inner = { X = 1, Inner = { X = 2 } }` keeps its outer brace on the `=` line in a first run, and a second run moves it onto a line of its own, so the output is not stable (input `e` and `f` below). The maintainer decided that the empty initializer and the one that sets members are laid out like the collection initializer (their answer to the first output question of this change). FMT-BREAK-016 already requires the value of every assignment to start on the operator line; with that answer, no exception from it remains for these initializers.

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
    }
}
```

Before (`main`, first run of `scripts/format.sh`; a second run moves the outer brace of `e` and of `f` onto a line of its own below its `=`, with the lines inside it one level below that brace):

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
    }
}
```

After:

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

### Diagnostics and rule pages

No diagnostic changes in this draft: no layout or spacing rule with a code fix reports the new layout of the inputs above, and RH5111 and RH5304 report neither the old nor the new layout of an empty initializer or an initializer that sets members assigned inside an object initializer. Whether RH5111 reports such an initializer whose opening brace stands below the `=` is an open output question of this run; the rule page of RH5111 and RH5111-002 follow its answer.

## Decisions

### The empty initializer and the initializer that sets members join the `=` like a collection initializer

The maintainer chose this layout for `Items = { }` and `Inner = { X = 1 }` (option B of the first output question of this change), over keeping their opening brace on a line of its own.

### One owner for the gap, whatever the initializer holds

FMT-BREAK-016 owns the gap between the assignment operator and the opening brace for every initializer assigned inside an object initializer, as it already did for a collection initializer, and FMT-BREAK-021 leaves that gap to it. The parser's kind of the initializer does not decide the brace's line.

### A brace below the `=` and an index target follow from FMT-BREAK-016

FMT-BREAK-016's unchanged first sentence requires the value of every assignment to start on the operator line; with the exception for these initializers gone, it joins a brace the author wrote below the `=` (input `c` and `d`, `c` being the layout `main` writes) and the brace of an initializer assigned to an index (input `f`).

## Alternatives considered

- **The opening brace of an empty initializer and of one that sets members starts its own line** — rejected by the maintainer (option A of the first output question of this change).
- **Decide the brace's line by the parser's kind of the initializer, as on `main`** — rejected: the same `{ }` would move when the first element is added, and the outer brace of a nested initializer is not stable across two runs.
