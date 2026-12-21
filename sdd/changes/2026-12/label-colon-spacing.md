# One space behind a label's colon in front of the statement on its line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-004, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-042, RH6003-001, RH6003-005 |

## What

The formatter puts one space between the colon of a label and the statement behind it on the same line. The new requirement FMT-SPACE-042 decides it by the two tokens of the gap: the colon that ends a switch label or a labeled statement's label, and the first token of a statement.

- Behind every label's colon, an empty statement gets the space. Until now, the no-space rule for `;` (FMT-SPACE-004) removed it, so `case 1: ; break;` became `case 1:; break;` and `L: ;` became `L:;`. Now `case 1:;` becomes `case 1: ;`, and `L:;` becomes `L: ;`. FMT-SPACE-042 decides the pair before FMT-SPACE-004, and FMT-SPACE-002's order of rules names it there.
- Behind a labeled statement's colon, every statement on the label's line gets the space. Until now, that gap kept what the author wrote: `J:M(x);` stayed, and `K:  M(x);` became `K: M(x);`. Now `J:M(x);` becomes `J: M(x);`. A statement on the next line (`H:⏎M(x);`) stays there.
- Behind a switch label, the first statement of a section already starts its own line, except an empty statement (FMT-BREAK-035). So for a switch label, only the gap in front of an empty statement changes.
- A comment between the colon and the statement on the label's line gets one space on each side: `G:/* c */M(x);` becomes `G: /* c */ M(x);`, and `case 1:/* c */; break;` becomes `case 1: /* c */ ; break;`. Until now, the whitespace in front of a comment kept what the author wrote (FMT-SPACE-013, FMT-SPACE-014), and the gap behind it was the pair's (`G:/* c */M(x);` stayed, `default:/* c */ ;` became `default:/* c */;`). FMT-SPACE-013 and FMT-SPACE-014 name the label gap as their exception. A `//` comment ends its line, so `H: // c⏎M(x);` stays as written.

RH6003 no longer reports the whitespace between a label's colon and an empty statement (RH6003-005), because the formatter now writes a space there. RH6003-001 names the exception.

The non-goal of the horizontal-spacing spec that named the `case` colon as a pair no rule covers now names a cast's closing parenthesis instead.

## Why

Behind a label's colon, the formatter wrote one space in front of every statement that stays on the label's line, except an empty statement. The no-space rule for `;` glued that statement to the colon, because it treats a `;` as part of the token in front of it. Behind a label, though, the `;` is a statement of its own. Behind a labeled statement's colon, nothing decided the gap, so `J:M(x);` and `K: M(x);` could stand side by side. A label names the statement behind it, as the name of a named argument labels its value, and `name: value` already gets one space behind the colon (FMT-SPACE-019).

RH6003 reported the space that the formatter now writes. Its fix would remove the space, and the next format would put it back.

## Visible output changes

### Formatter — a label's colon in front of a statement on its line (FMT-SPACE-042)

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:; break;
            case int n when n > 9:  ; break;
            case 3:/* c */; break;
            default:  /* c */  /* d */; break;
        }

        goto L;
        L:;
        K:  M(x);
        J:M(x);
        I:if (x > 0) M(x);
        H:
        M(x);
        G:/* c */M(x);
        F: /* c */ M(x);
        E:// c
        M(x);
        D:C:;
    }
}
```

Before:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:; break;

            case int n when n > 9:; break;

            case 3:/* c */; break;

            default: /* c */ /* d */; break;
        }

        goto L;
        L:;
        K: M(x);
        J:M(x);
        I:if (x > 0)
        {
            M(x);
        }

        H:
        M(x);
        G:/* c */M(x);
        F: /* c */ M(x);
        E:// c
        M(x);
        D:C:;
    }
}
```

After:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: ; break;

            case int n when n > 9: ; break;

            case 3: /* c */ ; break;

            default: /* c */ /* d */ ; break;
        }

        goto L;
        L: ;
        K: M(x);
        J: M(x);
        I: if (x > 0)
        {
            M(x);
        }

        H:
        M(x);
        G: /* c */ M(x);
        F: /* c */ M(x);
        E:// c
        M(x);
        D: C: ;
    }
}
```

A comment in the gap gets one space on each side, and two comments get one space between them (`case 3: /* c */ ;`, `default: /* c */ /* d */ ;`, `G: /* c */ M(x);`); `F: /* c */ M(x);` already had them. The `//` comment behind `E:` ends its line, so that gap is kept, and the statements on the lines below `H:` and `E:` stay there.

### RH6003 · Semicolons must be spaced correctly — the space between a label's colon and an empty statement

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: ;
                break;
            default: /* c */ ;
                break;
        }

        L: ;
    }
}
```

Before: reported on the space in front of each of the three `;`. The fix removes it, giving `case 1:;` and `L:;`. In `default: /* c */ ;` the comment stands in the gap, so no fix is offered.

After: not reported, so no fix is offered. A run of several spaces or a tab in that gap is not reported either, and the formatter makes it one space. The `;` of any other statement behind a label (`L: M(x) ;`) and an empty statement behind another token (`M(x); ;`, `while (x > 0) ;`) are still reported.

RH3102 · Code must not contain empty statements still reports each of these empty statements, as before.

### Code fixes

A code fix writes the space only in the code it lays out as the formatter lays it out (SHARED-FIX-007). Code a fix keeps as written keeps the gap as written.

- RH5417 and RH5403 lay out a body or a block around its statements, and each statement is a part that keeps its own code (SHARED-FIX-013). The gap behind a label's colon lies inside such a part, so these fixes keep it as written, as before:

```csharp
class C
{
    void M(int x) { goto L; L:M(x); }
}
```

Before and after (RH5417):

```csharp
class C
{
    void M(int x)
    {
        goto L;
        L:M(x);
    }
}
```

- A fix that builds new code lays that code out as the formatter does, so a label inside it gets the space. For example, RH3202 lays out the block body it writes (SHARED-BODY-003), including a lambda's block inside it:

```csharp
using System;

class C
{
    void M() => Run(() => { goto L; L:M(); });

    void Run(Action a)
    {
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                goto L;
                L:M();
            });
    }

    void Run(Action a)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                goto L;
                L: M();
            });
    }

    void Run(Action a)
    {
    }
}
```

No rule page changes. The formatter is not described on rule pages. RH6003's page states the rule's normal case, and the label exception does not change it. RH6001, RH6002, and RH6004 through RH6024 report nothing on the formatter output above. RH5104 reports the two comments that stand behind code, as it does on the input.

## Decisions

### Every label's colon in front of an empty statement

The maintainer chose one space between a switch label's colon and an empty statement behind it (thoenissen/Reihitsu#1559, option A, recorded as question 6, row g, answer A of the 1.9.0 question round). In this run, the maintainer chose to space a labeled statement's colon in front of an empty statement in the same way.

### A labeled statement's colon in front of any statement on its line

The maintainer added and then confirmed a rule: exactly one space behind a labeled statement's colon whenever a statement of any kind follows on the same line (`J:M();` gives `J: M();`, `I:  M();` gives `I: M();`, `F:if (true) M();` gives `F: if (true)` with a block). A statement on the next line stays there and is not joined. Switch labels do not change beyond the empty statement, because their first statement that is not empty starts its own line.

### One space on each side of a comment in the gap

Asked whether a comment between a label's colon and the statement on its line gets the space behind it (A, as every other spacing rule places its space) or in front of it (B), the maintainer chose a space on both sides, and confirmed it on concrete inputs: `case 1:/* c */; break;` gives `case 1: /* c */ ; break;`, `G:/* c */M(x);` gives `G: /* c */ M(x);`, `F: /* c */M(x);` gives `F: /* c */ M(x);`, `E:  /* c */  M(x);` gives `E: /* c */ M(x);`, `D: /* c */ M(x);` is kept, and `H: // c⏎M(x);` is kept, because its statement stands on its own line. FMT-SPACE-042 states it as every run of whitespace in the gap becoming one space, which also puts one space between two comments.

### RH6003 does not report the space

The maintainer chose that RH6003 stops reporting the space between a label's colon and an empty statement, since the formatter writes it.

### Stated by the two tokens of the gap

FMT-SPACE-042 is stated by the colon that ends a label and the first token of a statement behind it, not by a list of label kinds or statement kinds. So a `default` label, a pattern label with `when`, and a stacked labeled statement (`F: E: ;`) are decided in the same way. RH6003-005 is stated by the same pair: the `;` of an empty statement and the label's colon in front of it.

## Alternatives considered

- **Switch labels only, goto labels unchanged (`L:;` kept)** — rejected by the maintainer, because `case 1: ;` and `L:;` would space the same pair of tokens differently.
- **Space behind a labeled statement's colon only in front of an empty statement (`J:M();` kept)** — rejected by the maintainer.
- **Join a statement on the next line onto the label's line (`H:⏎M();` → `H: M();`)** — rejected by the maintainer.
- **With a comment in the gap, the space only behind the comment (`G:/* c */ M(x);`)** — rejected by the maintainer in favor of a space on both sides.
- **With a comment in the gap, the space only in front of the comment (`G: /* c */M(x);`)** — rejected by the maintainer in favor of a space on both sides.
- **Keep reporting the space in RH6003** — rejected by the maintainer, because the warning would be reported on formatted code and its fix would be undone by the next format.
