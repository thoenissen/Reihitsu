# One space behind a label's colon in front of the statement on its line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-004, FMT-SPACE-042, RH6003-001, RH6003-005 |

## What

The formatter puts one space between the colon of a label and the statement behind it on the same line. The new requirement FMT-SPACE-042 decides it by the two tokens of the gap: the colon that ends a switch label or a labeled statement's label, and the first token of a statement.

- Behind every label's colon, an empty statement gets the space. Until now, the no-space rule for `;` (FMT-SPACE-004) removed it, so `case 1: ; break;` became `case 1:; break;` and `L: ;` became `L:;`. Now `case 1:;` becomes `case 1: ;`, and `L:;` becomes `L: ;`. FMT-SPACE-042 decides the pair before FMT-SPACE-004, and FMT-SPACE-002's order of rules names it there.
- Behind a labeled statement's colon, every statement on the label's line gets the space. Until now, that gap kept what the author wrote: `J:M(x);` stayed, and `K:  M(x);` became `K: M(x);`. Now `J:M(x);` becomes `J: M(x);`. A statement on the next line (`H:⏎M(x);`) stays there.
- Behind a switch label, the first statement of a section already starts its own line, except an empty statement (FMT-BREAK-035). So for a switch label, only the gap in front of an empty statement changes.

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
            default:/* c */; break;
        }

        goto L;
        L:;
        K:  M(x);
        J:M(x);
        I:if (x > 0) M(x);
        H:
        M(x);
        G:/* c */M(x);
        F:E:;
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

            default:/* c */; break;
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
        F:E:;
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

            default:/* c */ ; break;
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
        G:/* c */ M(x);
        F: E: ;
    }
}
```

A comment in the gap keeps its place, and the space goes between the comment and the statement (`default:/* c */ ;`, `G:/* c */ M(x);`), as for every spacing rule (FMT-SPACE-013, FMT-SPACE-014). The statement on the line below `H:` stays there.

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

A code fix that formats a node through the formatter writes the space inside the part it formats, as formatting the document does. RH5417 and RH5403 format the body they lay out. For example, RH5417:

```csharp
class C
{
    void M(int x) { goto L; L:M(x); }
}
```

Before:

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

After:

```csharp
class C
{
    void M(int x)
    {
        goto L;
        L: M(x);
    }
}
```

No rule page changes. The formatter is not described on rule pages. RH6003's page states the rule's normal case, and the label exception does not change it. RH6001, RH6002, and RH6004 through RH6024 report nothing on the formatter output above. RH5104 reports the two comments that stand behind code, as it does on the input.

## Decisions

### Every label's colon in front of an empty statement

The maintainer chose one space between a switch label's colon and an empty statement behind it (thoenissen/Reihitsu#1559, option A, recorded as question 6, row g, answer A of the 1.9.0 question round). In this run, the maintainer chose to space a labeled statement's colon in front of an empty statement in the same way.

### A labeled statement's colon in front of any statement on its line

The maintainer added and then confirmed a rule: exactly one space behind a labeled statement's colon whenever a statement of any kind follows on the same line (`J:M();` gives `J: M();`, `I:  M();` gives `I: M();`, `F:if (true) M();` gives `F: if (true)` with a block). A statement on the next line stays there and is not joined. Switch labels do not change beyond the empty statement, because their first statement that is not empty starts its own line.

### RH6003 does not report the space

The maintainer chose that RH6003 stops reporting the space between a label's colon and an empty statement, since the formatter writes it.

### Stated by the two tokens of the gap

FMT-SPACE-042 is stated by the colon that ends a label and the first token of a statement behind it, not by a list of label kinds or statement kinds. So a `default` label, a pattern label with `when`, and a stacked labeled statement (`F: E: ;`) are decided in the same way. RH6003-005 is stated by the same pair: the `;` of an empty statement and the label's colon in front of it.

## Alternatives considered

- **Switch labels only, goto labels unchanged (`L:;` kept)** — rejected by the maintainer, because `case 1: ;` and `L:;` would space the same pair of tokens differently.
- **Space behind a labeled statement's colon only in front of an empty statement (`J:M();` kept)** — rejected by the maintainer.
- **Join a statement on the next line onto the label's line (`H:⏎M();` → `H: M();`)** — rejected by the maintainer.
- **Keep reporting the space in RH6003** — rejected by the maintainer, because the warning would be reported on formatted code and its fix would be undone by the next format.
