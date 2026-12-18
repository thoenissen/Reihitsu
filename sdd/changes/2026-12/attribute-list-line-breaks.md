# A lambda keeps its attribute lists on its line, and an attribute list is joined inside its brackets

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-027 (changed: every own list of a lambda stays on its line), FMT-BREAK-068 (new: a line break behind `[`, around the target's colon, and in front of `]` is joined), FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-062 (changed: the exceptions for the line break behind a lambda's list are deleted; a line break FMT-BREAK-068 joins does not count), FMT-BREAK-024 (clarified: names the new join among those that do not count), FMT-BREAK-031, FMT-BREAK-063 (pointer only), FMT-STRUCT-028, FMT-STRUCT-029 (changed: a lambda's own lists are merged by target and never split), SHARED-ATTR-027 (new: the placement and list-shape rules of the method and return-value targets do not check a lambda's own lists), SHARED-ATTR-013 (pointer to SHARED-ATTR-027), SHARED-ATTR-017 (changed: a line break in the target specifier is written as the specifier reads on one line), SHARED-ATTR-023 (changed: a line break in the target specifier no longer withholds the split fix), SHARED-ATTR-024 (examples only), RH5513-001, RH5514-001, RH5527-001, RH5528-001 (changed: a lambda's own list is not reported), RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006 (title and `Why:` only) |
| Depends on | [A parameter's attribute lists joined onto its line leave its list on one line](attribute-join-list-unwrap.md) |

## What

**A lambda's own attribute lists stay on its line** (FMT-BREAK-027). Every attribute list of a parenthesized lambda itself, in front of its parameter list, stays on the lambda's line, whatever its target — none, `return:`, `method:`, `param:`, `typevar:`, or one the compiler does not know — and whatever the lambda's body. A line break the author wrote behind such a list is removed; a comment, a directive, or disabled text there keeps it (FMT-BREAK-001). Before, only `param:` and `typevar:` lists stayed on the lambda's line, and the phase wrote a line break behind every other list. The lambda's parameters' lists, and the lists of a local function, also one in a lambda's block, are unchanged.

With that line break gone, three exceptions for it are deleted. FMT-BREAK-013 no longer states that it makes an argument list one argument per line. FMT-BREAK-014 no longer judges a list that holds an index as if the lambda's list stayed on the lambda's line, with its paragraphs and its two examples. FMT-BREAK-062 no longer leaves the line break behind a list of another target undecided. An attributed lambda is now an element on one line of every list around it, as a lambda without attributes is.

**A lambda's own lists of one target are merged** (FMT-STRUCT-029). Like a parameter's lists, they are merged into the first list of their target and never split (FMT-STRUCT-028). A list without a specifier and a `method:` list name the lambda's method target, and a `return:` list names its return value. Before, the formatter split a lambda's list into one list per attribute, each on its own line, although FMT-STRUCT-028 left the lists of a lambda unspecified.

**RH5513, RH5514, RH5527, and RH5528 do not report a lambda's own list** (SHARED-ATTR-027). A list on the lambda's line is no longer reported by the placement rules, and a list with several attributes is no longer reported by the list-shape rules. The fixes of those diagnostics are therefore no longer offered for a lambda.

**A line break inside an attribute list's brackets and target specifier is joined** (FMT-BREAK-068). In every attribute list, wherever it stands, the phase joins a line break in these gaps: between `[` and the token behind it, between the target name and its colon, between the colon and the first attribute, and in front of `]`. A comment, a directive, or disabled text keeps its line break. A line break between two attributes, or inside an attribute, is not joined by this requirement. Before, these line breaks were kept on every owner: a declaration, a parameter, an accessor, and a lambda. FMT-BREAK-062 and FMT-BREAK-024 now name this join among those that do not count, so `void P([⏎A] int a, int b)` stays on one line, and `int S { [return:⏎A] get; set; }` joins its accessor list onto the property's line.

**The split fix is offered for a list with a line break in its target specifier** (SHARED-ATTR-017, SHARED-ATTR-023). The split of RH5502 to RH5531 writes such a specifier as it reads on one line: no whitespace between the target name and its colon, and one space behind the colon. A specifier written on one line keeps its whitespace as written. Before, the fix was withheld for such a list. It is still withheld for a line break in another line ending.

Unchanged:

- The placement of a declaration's attribute lists, each on its own line (FMT-BREAK-027), and of a parameter's lists on the parameter's line.
- A line break between two attributes, which the split of a declaration's list drops (FMT-STRUCT-028), and which a parameter's list keeps (FMT-BREAK-062).
- The column of a lambda's block, under the lambda's `(` or `async` (FMT-INDENT-028).
- The withholding of RH5205's fix for a lambda with an attribute list (RH5205-004).
- Every rule that checks another target, also on a lambda's parameters (RH5523, RH5524).

## Why

thoenissen/Reihitsu#1549 and thoenissen/Reihitsu#2237 ask how a lambda's attribute list is laid out. #1549 also asks about a line break inside a declaration's attribute list, and about the split fix that is withheld for `[method:⏎A, B]`. No requirement decided the lambda's list of a target other than `param:` or `typevar:`, nor a line break behind `[`, around the colon, or in front of `]`. The phase's output for them looked wrong:

- an attributed lambda split onto two lines;
- a list around such a lambda made one element per line, which an index list then had to except again;
- the RH5513 fix put the lambda at the statement's column, where the formatter put it four columns deeper;
- `[A⏎]` became `[A⏎ ]`.

The issues' text says the maintainer decided the join for `[method:⏎A, B]`. No change doc or spec records that answer, so it was decided again in this change. The split fix was withheld for that shape by a lead decision (SHARED-ATTR-023, [brace-fix-layout-line-endings.md](../2026-11/brace-fix-layout-line-endings.md)), not by a maintainer answer.

## Visible output changes

Every *before* is the output of `main` at 6500e32, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. LF and CRLF give the same result. Every *after* is derived from the requirements and is not built yet. The formatter *afters* take the column of a lambda's block from FMT-INDENT-028. They take every other line from today's output for the same code without the attribute lists.

### 1 · Formatter, RH5513, RH5527 — a lambda's own attribute list

Input:

```csharp
using System;

class A : Attribute;

class C
{
    void P(Func<int, int> f, int i)
    {
    }

    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) => { return x; };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;
        P([A] (int x) => x, 1);
        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
    }
}
```

Before, formatter (`M`'s body):

```csharp
        Func<int, int> a = [A]
            (int x) => x;
        Func<int, int> b = [A]
            (int x) =>
            {
                return x;
            };
        Func<int, int> r = [return: A]
            (int x) => x;
        Func<int, int> s = [method: A]
            static (int x) => x;

        P([A]
          (int x) => x,
          1);

        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
```

Before, diagnostics:

- RH5513 is reported on `[A]` of `a`, `b`, and `P(...)`, and on `[method: A]` of `s`. Its fix puts the lambda at the statement's column: `Func<int, int> a = [A]⏎        (int x) => x;`.
- RH5527 is reported on `[return: A]` of `r`.
- `w` and `k` are not reported.

After, formatter:

```csharp
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) =>
                               {
                                   return x;
                               };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;

        P([A] (int x) => x, 1);

        Func<int, int> w = [A] (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
```

After, diagnostics: not reported by RH5513 or RH5527, so no fix is offered.

### 2 · Formatter, RH5514, RH5528 — several attributes on a lambda

Input:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A] [B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
    }
}
```

Before, formatter:

```csharp
        Func<int, int> g = [A]
            [B]
            (int x) => x;
        Func<int, int> h = [A]
            [B]
            (int x) => x;
        Func<int, int> t = [return: A]
            [B]
            (int x) => x;
        Func<int, int> u = [return: A]
            [return: B]
            (int x) => x;
```

Before, diagnostics:

- RH5514 is reported on `[A, B]` of `g`. Its fix writes `Func<int, int> g = [A]⏎        [B] (int x) => x;`.
- RH5528 is reported on `[return: A, B]` of `u`.
- RH5513 and RH5527 are reported on every list that has code behind it on its line.

After, formatter:

```csharp
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A, B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
```

After, diagnostics: not reported by RH5513, RH5514, RH5527, or RH5528, so no fix is offered.

### 3 · Formatter — a line break behind `[`, around the target's colon, or in front of `]`

Input:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [return
        : A]
    int M() => 1;

    [return:
        A]
    int N() => 1;

    [A
    ]
    void K()
    {
    }

    [
        A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([
        A] int a, int b)
    {
    }

    void Q([A,
        B] int a, int b)
    {
    }

    int S { [return:
        A] get; set; }

    void T()
    {
        Func<int, int> f = [param:
            A] (int x) => x;
    }
}
```

Before:

```csharp
class C
{
    [return
        : A]
    int M()
    {
        return 1;
    }

    [return:
        A]
    int N()
    {
        return 1;
    }

    [A
     ]
    void K()
    {
    }

    [
        A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([
           A] int a,
           int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    int S
    {
        [return:
            A]
        get;
        set;
    }

    void T()
    {
        Func<int, int> f = [param:
            A] (int x) => x;
    }
}
```

After (`O` and `Q` unchanged):

```csharp
class C
{
    [return: A]
    int M()
    {
        return 1;
    }

    [return: A]
    int N()
    {
        return 1;
    }

    [A]
    void K()
    {
    }

    [A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([A] int a, int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    int S { [return: A] get; set; }

    void T()
    {
        Func<int, int> f = [param: A] (int x) => x;
    }
}
```

### 4 · RH5502 to RH5531, the split fix, and the formatter — a line break in the target specifier

Shown with RH5514. The split is shared by every list-shape rule from RH5502 to RH5531.

Input:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [method:
        A, B]
    void M()
    {
    }
}
```

Before:

- The diagnostic is reported, and no fix is offered.
- The formatter writes:

```csharp
    [method:
        A]
    [method:
        B]
    void M()
    {
    }
```

After: the fix and the formatter both write:

```csharp
    [method: A]
    [method: B]
    void M()
    {
    }
```

Two neighbouring shapes stay as they are. For `[method: // c⏎A, B]`, the diagnostic is reported and no fix is offered. For `[method:A, B]`, the fix writes `[method:A]⏎[method:B]`, and the specifier keeps its whitespace as written.

### 5 · Code fixes that format an attributed lambda

A fix that formats a node holding an attributed lambda gives the new layout of item 1.

The RH5111 fix on `Func<int, int> a =⏎[A] (int x) => x;`:

- before: `Func<int, int> a = [A]⏎            (int x) => x;`
- after: `Func<int, int> a = [A] (int x) => x;`

The RH3202 fix on `int M() => N([A] (int x) => x);`:

- before: `return N([A]⏎                 (int x) => x);`
- after: `return N([A] (int x) => x);`

### 6 · Rule pages

The pages of RH5513 and RH5514 no longer list lambdas among what the rule reports. Each now says that a lambda's attributes stay on the lambda's line.

## Decisions

All four outputs were decided by the lead as rare shapes, under *Rare shapes are the lead's* in `squad/maintainer.md`. A search of this repository's `src/` and of `thoenissen/Scruffy` found no attributed lambda and no attribute list wrapped behind `[`, behind a target's colon, or in front of `]`. The pull request lists each case under *Review notes* so the maintainer can overrule it.

### 1 · A lambda's own lists stay on its line, for every lambda body

Lead decision on a rare shape. The list is part of the lambda, as its `param:` list already was. It is not the head of a declaration a reader scans for. This applies to block-bodied lambdas as well: an expression-bodied-only rule would split one construct by its body. The three exceptions for the line break behind the list are deleted with it. A line break the author wrote there is removed, as behind a `param:` list. RH5513 and RH5527 stop reporting a lambda's list, so neither asks for a layout the formatter does not give.

### 2 · A lambda's own lists of one target are merged

Lead decision on a rare shape. On the lambda's line, a second list of one target only repeats the brackets. The same holds for a parameter's lists and for the lists of an accessor on its property's line. RH5514 and RH5528 stop reporting a lambda's list. Splitting the attributes onto the lambda's line, or keeping the lists as written, was rejected.

### 3 · The gaps behind `[`, around the colon, and in front of `]` are joined on every owner

Lead decision on a rare shape. The wrap separates nothing, and the list reads the same whatever owns it. Joining only a declaration's lists would leave the same wrap kept on a parameter, an accessor, and a lambda. A line break between two attributes is not part of the decision and is left as it was.

### 4 · The split fix writes a specifier with a line break as it reads on one line

Lead decision on a rare shape. The fix then writes what the formatter writes. The line break it used to copy into every list carries nothing.

### The exemption is one shared requirement

Internal choice. SHARED-ATTR-027 states the exemption once, for the four rules that check the method and return-value targets of a lambda. It is not a property of every attribute rule. A list of another target on a lambda, such as `[field: A]`, which the compiler warns about, keeps the behavior of its rule.

### FMT-BREAK-014's lambda examples are deleted

Internal choice. The two examples showed only the exception this change deletes. The index list with a lambda in its first example now shows the lambda on its line.

## Alternatives considered

- **Keep a lambda's list on a line of its own** (#2237's recommendation, today's output) — rejected. It splits a one-line lambda and needs an exception in the index-list layout. The RH5513 fix and the formatter also disagree on the lambda's column.
- **Keep the list on the line only for an expression-bodied lambda** (#2237's open sub-question) — rejected. One construct would get two placements, decided by its body.
- **One list per attribute on the lambda's line, or the lists as written** — rejected. A second list on one line only repeats the brackets, as on a parameter.
- **Join only the gaps of a declaration's list** — rejected. The same wrap would stay on a parameter, an accessor, and a lambda.
- **Keep the split fix withheld for a line break in the specifier** — rejected. The fix would stay without output where the formatter now writes `[method: A]⏎[method: B]`.
