# The RH7101 fix no longer depends on the members off the declaration's lines

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7101-004, RH7101-005, RH7101-007, RH7101-008, FMT-PIPE-023, FMT-PIPE-029, FMT-PIPE-039, FMT-UNSUP-002, FMT-UNSUP-007, SHARED-FIX-010 |

## What

- **The RH7101 fix is offered whatever the type's other members hold.** Up to now, the fix formatted the reported field declaration with its whole type as context and asked the formatter about the whole type, so a shape the formatter refuses anywhere in the type — in a method, a property, another field, or a nested type — withheld the fix for every combined field of the type. Now a member on lines of its own decides neither whether the fix is offered nor what it writes (RH7101-008).
- **What still withholds it.** A shape the formatter refuses in the declaration itself (RH7101-005, RH7101-007), in a member that shares a line with the declaration, or among the type's own tokens — its attribute lists, modifiers, keyword, name, type parameters, parameters, base list, constraint clauses, and braces — still withholds the fix, and so do the documentation comment of RH7101-006 and the conditions that hold for the whole document (SHARED-FIX-011, SHARED-FIX-012). The diagnostic is reported as before.
- **What the fix writes does not change.** Where the fix is offered today, it writes what it writes today. Where it is offered now for the first time, it writes the fields it writes for the same type without the refused shape.
- **The formatter's context entry point.** For a field declaration that the split splits, `FormatNodeInDocumentWithContextAsync` gives the phases the type without the members that do not share a line with the target (FMT-PIPE-039). The precheck runs on that input (FMT-UNSUP-002), and `FindUnsupportedSyntax` answers for it when it is given the target and the context (FMT-UNSUP-007), which the fix asks (SHARED-FIX-010). The entry point's other targets, and the other fixes that use it, are unchanged.

The caller that reaches the change is the RH7101 code fix, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*). The CLI and whole-document formatting do not use the context entry point and are unchanged: a file that holds a refused shape is still refused as a whole.

## Why

The RH7101 fix writes back only the fields the split makes of the declaration (FMT-PIPE-029). Their layout is decided from the declaration, the facts about the type's place in the document (FMT-PIPE-017, FMT-PIPE-024), and, where another member shares the declaration's line, from the formatter's layout of that member and of the gap. A member on lines of its own decides none of it, yet a refused shape in it withheld the fix, because the formatter refuses an input as a whole and the fix asked about the whole type. The maintainer wants the split of a field not to depend on the rest of its type: a refused shape in a method has nothing to do with the field.

Letting the phases see the refused shape and only ignoring the precheck would break the formatter's contract that no phase receives a shape it no longer guards against (FMT-UNSUP-001, FMT-UNSUP-002). Leaving the members that decide nothing out of what the phases receive keeps that contract: the precheck still runs on exactly what the phases receive, and the fix still asks about exactly that input (SHARED-FIX-010).

## Visible output changes

Every change is a code-fix result: the RH7101 fix is offered where it was withheld. The "before" outputs were measured on `main` (42be2137) with `scripts/apply-fix.sh RH7101`, under LF and CRLF alike; every one is "no fix offered". The "after" outputs are derived from the requirements, because the change is not built yet: each is the result `main` gives for the same input without the refused shape, which `scripts/apply-fix.sh` showed, with the shape put back, and each compiles.

### 1. A comment behind a binary operator in a method (the issue's case)

```csharp
// input
class C
{
    private int _a, _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
    private int _a;
    private int _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

### 2. A comment inside a local declaration in a method

```csharp
// input
class C
{
    private int _a, _b;

    void M()
    {
        int /* c */ x = 1;
    }
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
    private int _a;
    private int _b;

    void M()
    {
        int /* c */ x = 1;
    }
}
```

### 3. A comment behind the `=>` of an expression body

```csharp
// input
class C
{
    private int _a, _b;

    int A => // c
        _a;
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
    private int _a;
    private int _b;

    int A => // c
        _a;
}
```

### 4. A refused shape in a nested type

```csharp
// input
class C
{
    private int _a, _b;

    class D
    {
        int M(int x)
        {
            return x + /* c */ 1;
        }
    }
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
    private int _a;
    private int _b;

    class D
    {
        int M(int x)
        {
            return x + /* c */ 1;
        }
    }
}
```

### 5. Another combined field with a refused shape

The fix of `_p, _q` is offered; `_a, _b` keeps its directive and stays without a fix, as before.

```csharp
// input
class C
{
    private int _p, _q;

    private int _a,
#pragma warning disable CS0169
                _b;
#pragma warning restore CS0169
}
```

```csharp
// before
no fix offered for either declaration
```

```csharp
// after
class C
{
    private int _p;
    private int _q;

    private int _a,
#pragma warning disable CS0169
                _b;
#pragma warning restore CS0169
}
```

The same holds for a declaration whose own initializer holds a refused comment, such as `private int _a = 1 + /* c */ 2, _b;`: it stays without a fix, and another combined field of the type, on lines of its own, is split.

### 6. A conditional group that holds the declaration and ends in front of a member with a refused shape

```csharp
// input
class C
{
#if !RELEASE
    private int _a, _b;
#endif
    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
#if !RELEASE
    private int _a;
    private int _b;
#endif
    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

### 7. Both sides of the boundary: a member on the declaration's line, and the type's own tokens

These inputs keep today's output, no fix offered; the first shows the other side of the boundary as well.

```csharp
// input — a member that shares the declaration's line holds a refused comment
class C
{
    private int _p = 1 + /* c */ 2; private int _x, _y;
}
```

```csharp
// before and after
no fix offered
```

```csharp
// input — the same member on a line of its own
class C
{
    private int _p = 1 + /* c */ 2;
    private int _x, _y;
}
```

```csharp
// before
no fix offered
```

```csharp
// after
class C
{
    private int _p = 1 + /* c */ 2;
    private int _x;
    private int _y;
}
```

```csharp
// input — a refused comment among the type's own tokens
class /* c */ C
{
    private int _a, _b;
}
```

```csharp
// before and after
no fix offered
```

## Decisions

The maintainer answered the run's two output questions in batch 1: question 1 with A, question 2 with B.

### Offer the fix whatever the members on lines of their own hold (maintainer, batch 1, question 1: A)

The maintainer chose to make the change of visible output changes 1–7: the RH7101 fix is offered when the refused shape stands in a member on lines of its own or in a nested type, and is still withheld for a shape in the declaration itself, in a member on its line, or among the type's own tokens. This reverses the maintainer's earlier answer A to question 8 of [`binary-operator-comment-unsupported.md`](../2026-11/binary-operator-comment-unsupported.md), which withheld RH7101's fix wherever the shape stood in the type.

### Do not declare a combined field that shares a line with another member unsupported (maintainer, escalation 10; batch 1, question 2: B)

The whole-document formatter splits such a declaration with no special case; the special case lives only in the code fix's write-back (FMT-PIPE-029). Declaring the shape would refuse, as a whole and in the CLI, files the formatter formats correctly today, to simplify one code-fix path. So the shape stays supported, and the shared-line write-back of FMT-PIPE-029 stays.

### A member that shares the declaration's line still withholds the fix

Whether such a member, or the first field, starts the next line is the formatter's decision, read from its layout of that member (FMT-PIPE-029); predicting it instead would restate a phase's rule. So the member reaches the formatter with the declaration, and a refused shape in it still withholds the fix. Two members on one line next to a refused shape is a rare shape.

### A refused shape among the type's own tokens still withholds the fix

The field split works only on a member of a type, so the type's header and braces reach the formatter with the declaration; standing in for them with tokens the document does not hold would be a type the formatter makes up. A refused comment in a type's header next to a combined field is a rare shape.

## Alternatives considered

- **Keep the type-wide refusal** (question 1, B) — rejected by the maintainer: the fix writes back only the fields, so a refusal elsewhere in the type has nothing to do with them, and every newly declared unsupported shape would further widen where RH7101 has no fix.
- **Declare a combined field that shares a line with another member unsupported** (escalation 10; question 2, A) — rejected by the maintainer: it would delete FMT-PIPE-029's shared-line write-back, FMT-PIPE-039's keeping of same-line members, and RH7101-008's same-line withholding clause, but it would refuse whole files, such as `class P { public int X, Y; public int Z; }` on one line, that the CLI formats correctly today.
- **Precheck only the declaration and let the phases format the whole type** — rejected: the phases would receive refused shapes they no longer guard against, which breaks FMT-UNSUP-001 and FMT-UNSUP-002 and could damage the layout or throw.
- **Format the declaration without any other member, and decide the shared line by a rule of the fix's own** — rejected: it predicts the line-break and documentation-comment phases, which FMT-PIPE-029 forbids, and it would move a member document-level formatting leaves, or leave one it moves.
- **Change the context entry point for every target** — rejected: the other fixes that use it — RH3208, RH5111, and the fixes of fluent chains — pass no field declaration the split splits, and their layout reads the context around the target, and no issue asks for a change of theirs.
