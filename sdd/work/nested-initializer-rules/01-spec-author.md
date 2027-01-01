Role: spec author
Commit: 5bb1e9261ac892f58165766098b163f9cbd33585
Verdict: shape question

Nothing is specified yet: no spec, change doc, rule page, or resource text was changed. The answers to the five questions under *Output questions* decide the shape of RH5301-001 to RH5301-004, and of one new change doc for both issues. The lead asks them as one batch and continues this role.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#1271

What earlier maintainer decisions settle (not asked again):

- #1211 Q1 (P11): RH5301 checks an object initializer assigned to a member. So instance 1 (`Inner = { P = 1,⏎ Q = 2 }`) is reported.
- #1211 Q2 (P11): a member on the line of the opening brace is reported, also when it stands in the member column. So instance 2 is reported, on `P = 1`. Question 5 asks only how far this reaches beyond the brace line.
- #1214 Q2 (P11): RH5304 checks a collection initializer assigned inside a nested object initializer, at any depth. So instance 3 is reported on `L = { ... }`.
- #1214 Q1 (round 7b): RH5304 keeps accepting a collection initializer on one line.

Observed on the commit above, under LF and CRLF (`scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, RH5304, and RH5111):

- Instances 1 and 2: `no-diagnostic` for all four rules.
- Instance 3 with both opening braces on their `=` lines and the element in the wrong column: `no-diagnostic` for all four. This is the run the intake check left out. The nested collection is not checked, so the goal does not hold. The reports of the intake run came from its opening brace below the `=` at the first level.

**The link to #1244 is wrong.** The issue and a comment on #1244 say that checking nested initializers makes the recursion of `InitializerLayoutAnalysisUtilities.FindFirstComplexElementMisalignment` reachable. That recursion needs a complex element directly inside a complex element (`new List<int[]> { { { 1, 2 } } }`), which is a `parse-error` in `scripts/apply-fix.sh`. Checking more initializers does not change what the parser accepts. See *Internal choices*.

## thoenissen/Reihitsu#2052

**How far it duplicates #1271.** Its member-setting shape (`Inner = { X = 1 }`) is #1271 instance 1, decided by #1211 Q1. Its other two shapes, the empty initializer (`Items = { }`) and the dictionary initializer (`Headers = { ["a"] = "b" }`), are the same syntax kind as the member-setting one (object initializer), and RH5301 already reports that kind behind `new`: `new List<int> { }` and `new Dictionary<string, int> { ["a"] = 1 }` are both reported today. RH5304 names collection initializers, so it is not the rule for them, and no new rule is needed. If question 1 is answered with A, #2052 is a full duplicate of #1271 in mechanism, and the pull request closes both.

**Goals not followed:**

- "RH5304 widened" or "a new rule": RH5301 already names the construct.
- The *Preferred Compliant Example* puts the closing brace under the member name and the members one level from that name. FMT-INDENT-023, unchanged, demands the opening brace's column and one level deeper, and RH5304-002 demands the same of the sibling. `scripts/format.sh` rewrites the issue's preferred layout. Nothing is in question here: the requirement gives exactly one output.

Observed: the three shapes, misaligned, give `no-diagnostic` for all four rules, as the issue says.

## Changed requirements

None yet. Planned on the answers: RH5301-001 to RH5301-004, RH5304-001, and RH5304-002 changed; the `Why:` of FMT-BREAK-021, which says that no rule reports `Inner = { X = 1 }`, and the non-goals of RH5304 updated.

## Examples for the tests

None yet.

## Examples checked

- Every `csharp` block under *Output questions*, with the markup removed: `scripts/compile-fixture.sh` reports that all compile. `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5304, and RH5111 gives each *Before* as stated, under LF and CRLF.
- The correct layouts the questions name are the output of `scripts/format.sh --force`; a second run changes nothing.

## Output questions

These five belong to one batch. All concern which code RH5301 reports. In every *After*, a marked span is one diagnostic with today's message, `Object initializer should be formatted correctly`. The formatter's output changes in none of them.

**1 · RH5301 · Object initializer should be formatted correctly - empty and dictionary initializers assigned to a member**

You decided that RH5301 checks `Inner = { P = 1 }` inside an object initializer. This asks whether the two other kinds belong to it. The list of kinds is complete: an initializer with plain elements (`Items = { 1 }`) is RH5304's.

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Items = {
                      },
                    Inner = {
                    P = 1
                          },
                    Headers = {
                        ["a"] = 1
                       }
                };
    }
}
```

Before (`main`): not reported by any rule.

After, A (recommended): RH5301 reports all three.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    {|RH5301:Items = {
                      }|},
                    {|RH5301:Inner = {
                    P = 1
                          }|},
                    {|RH5301:Headers = {
                        ["a"] = 1
                       }|}
                };
    }
}
```

After, B: RH5301 reports only the one that sets members. The other two stay unreported, or get a new rule in work of its own.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Items = {
                      },
                    {|RH5301:Inner = {
                    P = 1
                          }|},
                    Headers = {
                        ["a"] = 1
                       }
                };
    }
}
```

Why A: RH5301 already reports `new List<int> { }` and `new Dictionary<string, int> { ["a"] = 1 }`, so the same braces are judged alike behind `new` and behind a member's `=`.

**2 · RH5301 · Object initializer should be formatted correctly - a nested initializer on one line**

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Inner = { P = 1 },
                    Headers = { ["a"] = 1 },
                    Items = { }
                };
    }
}
```

Before (`main`): not reported.

After, A (recommended): not reported. Code stays accepted when `{` and `}` stand on one line.

After, B: each is reported, and the fix writes the members and the closing brace on lines of their own.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    {|RH5301:Inner = { P = 1 }|},
                    {|RH5301:Headers = { ["a"] = 1 }|},
                    {|RH5301:Items = { }|}
                };
    }
}
```

Result of the fix under B:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Inner = {
                                P = 1
                            },
                    Headers = {
                                  ["a"] = 1
                              },
                    Items = {
                            }
                };
    }
}
```

The neighbours on both sides, the same under A and B:

| Code | Result |
|---|---|
| `var c = new C { P = 1 };` | reported by RH5301, as today |
| `Items = { 1, 2 }` inside an object initializer | not reported by RH5304, as today and as you decided |
| `Inner = { P = 1,` with `Q = 2 }` on the next line | reported by RH5301, as you decided |

Why A: you decided to accept `Items = { 1, 2 }` on one line, and `Headers = { ["a"] = 1 }` is the same block with another way to write its entries.

**3 · RH5301 · Object initializer should be formatted correctly - where the diagnostic of a nested initializer is**

The first assignment has a closing brace in the wrong column, the second a misplaced member between correct braces.

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Inner = {
                                P = 1
                      },
                    Headers = {
                                  ["a"] = 1,
                              ["b"] = 2
                              }
                };
    }
}
```

Before (`main`): not reported.

After, A (recommended): a misplaced brace is reported on the whole assignment, a misplaced member on that member.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    {|RH5301:Inner = {
                                P = 1
                      }|},
                    Headers = {
                                  ["a"] = 1,
                              {|RH5301:["b"] = 2|}
                              }
                };
    }
}
```

After, B: always one diagnostic on the whole assignment, as RH5304 does.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    {|RH5301:Inner = {
                                P = 1
                      }|},
                    {|RH5301:Headers = {
                                  ["a"] = 1,
                              ["b"] = 2
                              }|}
                };
    }
}
```

After, C: as A, but a misplaced brace is reported on the braces without the target.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Inner = {|RH5301:{
                                P = 1
                      }|},
                    Headers = {
                                  ["a"] = 1,
                              {|RH5301:["b"] = 2|}
                              }
                };
    }
}
```

Why A: it is how RH5301 reports an object creation today: a misplaced brace on the whole creation, a misplaced member on the member.

**4 · RH5301 · Object initializer should be formatted correctly - the opening brace below the `=`**

RH5111 (the value of an assignment starts on the line of its `=`) reports both assignments today, and its fix writes the correct layout of both. This asks whether RH5301 reports them as well. In the first, the block is correct measured from its own `{`; in the second, it is not.

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    Inner =
                    {
                        P = 1
                    },
                    Headers =
                    {
                      ["a"] = 1
                        }
                };
    }
}
```

Before (`main`): RH5111 reports both assignments; RH5301 reports neither.

After, A (recommended): RH5111 as today. RH5301 measures the block from its `{`, wherever that stands, and so reports only the second.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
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

After, B: RH5111 as today. RH5301 reports both, as RH5304 does today for `Items =` with its `{` on the next line.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var c = new C
                {
                    {|RH5301:Inner =
                    {
                        P = 1
                    }|},
                    {|RH5301:Headers =
                    {
                      ["a"] = 1
                        }|}
                };
    }
}
```

After, C: RH5111 as today. RH5301 reports neither; it checks only a block whose `{` stands on the `=` line.

Why A: each diagnostic then names a problem of its own, RH5111 the line of the brace and RH5301 the columns of the block.

**5 · RH5301 · Object initializer should be formatted correctly - a member or closing brace in the right column behind other code**

You decided that a member on the line of the opening `{` is reported although it stands in the member column. This asks whether the same holds behind any other code. In `a`, `Q = 2` stands in the member column behind the end of the value of `P`; in `b`, the closing brace stands in the column of `new` behind such an end.

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var a = new C
                {
                    P = int.Parse(
        "1"),       Q = 2
                };
        var b = new C
                {
                    P = int.Parse(
        "1")    };
    }
}
```

Before (`main`): not reported.

After, A (recommended): both are reported. Every member and both braces have to be the first code on their line; a comment in front of them is judged as today. This holds for a nested initializer too.

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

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
    }
}
```

After, B: not reported. Only a member on the line of the opening `{` is.

The decided neighbour, the same under A and B, which `main` does not report:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }
    public int Q { get; set; }
    public C Inner { get; set; }
    public List<int> Items { get; } = new();
    public Dictionary<string, int> Headers { get; } = new();

    void M()
    {
        var a = new C
                {   {|RH5301:P = 1|},
                    Q = 2
                };
    }
}
```

Why A: the formatter moves each of them to a line of its own, and the right column is a coincidence in all three.

## Internal choices

- One change doc covers both issues, because they share the cause: RH5301 and RH5304 look only at the initializer directly behind a `new`. Alternative: one each.
- RH5301-001 to RH5301-004 are changed instead of adding parallel requirements for nested initializers; the braces get two anchors, the `new` keyword or, for an assigned initializer, its opening brace. Alternative: a new requirement for the nested form, which would state the member and comment rules twice.
- Each nested initializer is judged on its own, also when the initializer around it is reported. This is how nested object creations are reported today. Alternative: suppress inner reports, which RH5301 does nowhere.
- The fix for a nested initializer lays out the assignment that holds it and nothing around it (SHARED-FIX-006), as RH5304-004 does. Alternative: format the whole object creation, which would rewrite members that are not reported.
- The unreachable recursion in `FindFirstComplexElementMisalignment`: recommend removing it in this run, as #1244 asked; that report was closed as handled here, and no output changes. SHARED-INIT-002 already leaves it out. Alternative: leave it.
- A nested initializer in a `with` expression needs no requirement: `o with { Inner = { P = 1 } }` does not parse (CS1525).

## Follow-up candidates

_None._
