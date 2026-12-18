# A lambda keeps its attribute lists on its line, and an attribute list is joined inside its brackets

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-027 (changed: every own list of a lambda stays on its line), FMT-BREAK-068 (new: a line break behind `[`, around the target's colon, and in front of `]` is joined), FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-062 (changed: the exceptions for the line break behind a lambda's list are deleted; a line break FMT-BREAK-068 joins does not count), FMT-BREAK-024 (clarified: names the new join among those that do not count), FMT-BREAK-031, FMT-BREAK-063 (pointer only), FMT-STRUCT-028, FMT-STRUCT-029 (changed: a lambda's own lists are merged by target and never split), SHARED-ATTR-027 (new: no rule of `shared/attribute-targets.md` checks a lambda's own lists, whatever their target), SHARED-ATTR-001, SHARED-ATTR-013, SHARED-ATTR-015 (pointer to SHARED-ATTR-027), SHARED-ATTR-022, SHARED-ATTR-024 (examples only: a lambda's own list is replaced by a local function's), RH5513-001, RH5514-001, RH5527-001, RH5528-001 (changed: a lambda's own list is not reported) |
| Depends on | [A parameter's attribute lists joined onto its line leave its list on one line](attribute-join-list-unwrap.md) |

## What

**A lambda's own attribute lists stay on its line** (FMT-BREAK-027). Every attribute list of a parenthesized lambda itself, in front of its parameter list, stays on the lambda's line, whatever its specifier — none, a known target such as `method:`, `return:`, `param:`, `typevar:`, or `field:`, or one the compiler does not know — and whatever the lambda's body. A line break the author wrote behind such a list is removed; a comment, a directive, or disabled text there keeps it (FMT-BREAK-001). Before, only `param:` and `typevar:` lists stayed on the lambda's line, and the phase wrote a line break behind every other list. The lambda's parameters' lists, and the lists of a local function, also one in a lambda's block, are unchanged.

With that line break gone, three exceptions for it are deleted. FMT-BREAK-013 no longer states that it makes an argument list one argument per line. FMT-BREAK-014 no longer judges a list that holds an index as if the lambda's list stayed on the lambda's line, with its paragraphs and its two examples. FMT-BREAK-062 no longer leaves the line break behind a list of another target undecided. An attributed lambda is now an element on one line of every list around it, as a lambda without attributes is.

**A lambda's own lists of one target are merged** (FMT-STRUCT-029). Like a parameter's lists, they are merged into the first list of their target and never split (FMT-STRUCT-028). A list without a specifier and a `method:` list name the lambda's method target, and a `return:` list names its return value. Before, the formatter split a lambda's list into one list per attribute, each on its own line, although FMT-STRUCT-028 left the lists of a lambda unspecified.

**No attribute rule reports a lambda's own list** (SHARED-ATTR-027). The rules RH5501 to RH5531 do not check an attribute list whose parent is a lambda, whatever its target: neither for sharing the lambda's line or starting a line of its own, nor for holding several attributes, nor for repeating a target. The fixes of those diagnostics are therefore no longer offered for a lambda's own list. The lists still resolve to their target. The rules this changes are RH5513, RH5514, RH5527, and RH5528 for a list without a specifier or with `type:`, `method:`, or `return:`, and, for a list of another target written on a lambda, RH5501 to RH5504 (`assembly:`, `module:`), RH5515 to RH5520 (`property:`, `field:`, `event:`), RH5523 and RH5524 (`param:`), and RH5529 (`typevar:`). The lists of a lambda's parameters are checked as before.

**A line break inside an attribute list's brackets and target specifier is joined** (FMT-BREAK-068). In every attribute list, wherever it stands, the phase joins a line break in these gaps: between `[` and the token behind it, between the target name and its colon, between the colon and the first attribute, and in front of `]`. A comment, a directive, or disabled text keeps its line break. A line break between two attributes, or inside an attribute, is not joined by this requirement. Before, these line breaks were kept on every owner: a declaration, a parameter, an accessor, and a lambda. FMT-BREAK-062 and FMT-BREAK-024 now name this join among those that do not count, so `void P([⏎A] int a, int b)` stays on one line, and `int S { [return:⏎A] get; set; }` joins its accessor list onto the property's line.

**The split fix stays withheld for a line break in the target specifier** (SHARED-ATTR-023, unchanged). The formatter now writes `[method: A]⏎[method: B]` for `[method:⏎A, B]`, because the lists the split of FMT-STRUCT-028 creates hold the specifier and FMT-BREAK-068 joins its line break in each. The code fix of RH5502 to RH5531 is not offered for that list, as on `main`; the diagnostic is still reported.

Unchanged:

- The placement of a declaration's attribute lists, each on its own line (FMT-BREAK-027), and of a parameter's lists on the parameter's line.
- A line break between two attributes, which the split of a declaration's list drops (FMT-STRUCT-028), and which a parameter's list keeps (FMT-BREAK-062).
- The column of a lambda's block, under the lambda's `(` or `async` (FMT-INDENT-028).
- The withholding of RH5205's fix for a lambda with an attribute list (RH5205-004).
- Every attribute rule on the lists of a lambda's parameters (RH5523, RH5524) and of a local function, also one in a lambda's block.
- The split fix of RH5502 to RH5531, also where it is withheld (SHARED-ATTR-017, SHARED-ATTR-023).

## Why

thoenissen/Reihitsu#1549 and thoenissen/Reihitsu#2237 ask how a lambda's attribute list is laid out. #1549 also asks about a line break inside a declaration's attribute list, and about the split fix that is withheld for `[method:⏎A, B]`. No requirement decided the lambda's list of a target other than `param:` or `typevar:`, nor a line break behind `[`, around the colon, or in front of `]`. The phase's output for them looked wrong:

- an attributed lambda split onto two lines;
- a list around such a lambda made one element per line, which an index list then had to except again;
- the RH5513 fix put the lambda at the statement's column, where the formatter put it four columns deeper;
- `[A⏎]` became `[A⏎ ]`.

The maintainer raised the lambda's list on the lambda's line before and deferred it to its own issue, which is #2237 ([index-list-lambda-attribute-line-break.md](index-list-lambda-attribute-line-break.md), answer "D later"). It is also code people write: the authorization sample of the ASP.NET Core documentation on minimal APIs registers an endpoint as `app.MapGet("/auth", [Authorize] () => "This endpoint requires authorization.");`. So it was asked, not decided as a rare shape.

#1549's text also says the maintainer decided the split fix's output for `[method:⏎A, B]`. No change doc or spec records that answer. The fix was withheld for that shape by a lead decision (SHARED-ATTR-023, [brace-fix-layout-line-endings.md](../2026-11/brace-fix-layout-line-endings.md)), and this change keeps it withheld (decision 4).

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

### 4 · Formatter — a line break in the target specifier of a list it splits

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

Before, the formatter writes:

```csharp
    [method:
        A]
    [method:
        B]
    void M()
    {
    }
```

After, the formatter writes:

```csharp
    [method: A]
    [method: B]
    void M()
    {
    }
```

The diagnostics and fixes stay as on `main` (decision 4): RH5514 reports the list, and its split fix is not offered for a list with a line break in its target specifier (SHARED-ATTR-023). For `[method:A, B]`, written on one line, the fix still writes `[method:A]⏎[method:B]`.

### 5 · Code fixes that format an attributed lambda

A fix that formats a node holding an attributed lambda gives the new layout of item 1.

The RH5111 fix on `Func<int, int> a =⏎[A] (int x) => x;`:

- before: `Func<int, int> a = [A]⏎            (int x) => x;`
- after: `Func<int, int> a = [A] (int x) => x;`

The RH3202 fix on `int M() => N([A] (int x) => x);`:

- before: `return N([A]⏎                 (int x) => x);`
- after: `return N([A] (int x) => x);`

### 6 · Rule pages

The pages of RH5513 and RH5514 no longer list lambdas among what the rule reports. Each now says that a lambda's attributes stay on the lambda's line. No other rule page names lambdas, so none changes.

### 7 · RH5501 to RH5531 — a lambda's own list of another target

Input:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [field: A] (int x) => x;
        Func<int, int> g = [field: A, B] (int x) => x;
        Func<int, int> q = [param: A] [param: B] (int x) => x;
        Func<int, int> v = [param: A]
            (int x) => x;
    }
}
```

Before, formatter (`M`'s body):

```csharp
        Func<int, int> f = [field: A]
            (int x) => x;
        Func<int, int> g = [field: A]
            [field: B]
            (int x) => x;
        Func<int, int> q = [param: A, B] (int x) => x;
        Func<int, int> v = [param: A] (int x) => x;
```

Before, diagnostics:

- RH5517 on `[field: A]` of `f` and `[field: A, B]` of `g`, and RH5518 on `[field: A, B]` of `g`.
- RH5524 on `[param: B]` of `q`, and RH5523 on `[param: A]` of `v`.
- The same holds for the other targets: `assembly:` (RH5501, RH5502), `module:` (RH5503, RH5504), `property:` (RH5515, RH5516), `event:` (RH5519, RH5520), and `typevar:` (RH5529).

After, formatter:

```csharp
        Func<int, int> f = [field: A] (int x) => x;
        Func<int, int> g = [field: A, B] (int x) => x;
        Func<int, int> q = [param: A, B] (int x) => x;
        Func<int, int> v = [param: A] (int x) => x;
```

After, diagnostics: none of these lists is reported by any attribute rule, so no fix is offered. The `param:` and `typevar:` lists were already laid out this way; only their diagnostics on code the formatter has not run over go.

## Decisions

Decisions 1 and 2 are maintainer answers. Decisions 3, 4, and the exemption's scope were taken by the lead as rare shapes, under *Rare shapes are the lead's* in `squad/maintainer.md`: a search of this repository's `src/` and of `thoenissen/Scruffy` found no attribute list wrapped behind `[`, behind a target's colon, or in front of `]`, no list with a line break in its target specifier, and no lambda with a list of a target other than none, `method:`, or `return:`. The pull request lists each of those cases under *Review notes* so the maintainer can overrule it.

### 1 · A lambda's own lists stay on its line, for every lambda body

Maintainer answer (output question 1, answer A). Every lambda keeps its own attribute lists — no target, `return:`, `method:` — on its line, whatever its body. A line break the author wrote behind a list is joined; a comment keeps it. RH5513 and RH5527 no longer report a lambda's list. The braces of a block body follow FMT-INDENT-028, anchored at the lambda's first token behind its lists.

The list is part of the lambda, as its `param:` list already was, and a one-line endpoint stays on one line. An expression-bodied-only rule would split one construct by its body. The three exceptions for the line break behind the list are deleted with it.

### 2 · A lambda's own lists of one target are merged

Maintainer answer (output question 2, answer A). A lambda's own lists of one target are merged into one, as on a parameter: `[A] [B]` becomes `[A, B]`, and `[return: A] [B]` stays two lists. RH5514 and RH5528 no longer report a lambda's list.

On the lambda's line, a second list of one target only repeats the brackets, as for a parameter's lists and for the lists of an accessor on its property's line.

### 3 · The gaps behind `[`, around the colon, and in front of `]` are joined on every owner

Lead decision on a rare shape. The wrap separates nothing, and the list reads the same whatever owns it. Joining only a declaration's lists would leave the same wrap kept on a parameter, an accessor, and a lambda. A line break between two attributes is not part of the decision and is left as it was.

### 4 · The split fix stays withheld for a line break in the target specifier

Lead decision. #1549's addendum asked for the split fix of `[method:⏎A, B]` to write `[method: A]⏎[method: B]`. It is dropped, and SHARED-ATTR-017 and SHARED-ATTR-023 keep the text of `main`: the fix is withheld for that list, and the diagnostic is reported. This keeps the output of `main`, and a diagnostic without a fix is a supported end state (`sdd/policy.md`, *Code-fix coverage*). The addendum's claimed maintainer answer is recorded nowhere, and offering the fix would cost a rewrite branch in the shared split fix, a second statement of the target colon's spacing next to the horizontal-spacing phase, and edits to the fourteen list-shape rule specs, for a rare shape. The formatter writes `[method: A]⏎[method: B]` for the list (item 4).

### 5 · No attribute rule reports a lambda's own list, whatever its target

Lead decision on a rare shape, following answer 1A. The formatter keeps every list of a lambda on its line and merges its lists by target, whatever the target (FMT-BREAK-027, FMT-STRUCT-029). Had only RH5513, RH5514, RH5527, and RH5528 left a lambda's lists alone, the rules of the other targets would report the formatter's output, and their fixes' output would be taken back by the formatter (item 7). SHARED-ATTR-027 therefore exempts a list by its parent, the lambda, for every rule of `shared/attribute-targets.md`. A list of another target on a lambda — `assembly:`, `module:`, `field:`, `property:`, or `event:` — names no part of it and has no corpus hit. A `param:` or `typevar:` list was already laid out on the lambda's line; its rules now leave it alone as well, so one exemption covers every list a lambda carries.

### FMT-BREAK-014's lambda examples are deleted

Internal choice. The two examples showed only the exception this change deletes. The index list with a lambda in its first example now shows the lambda on its line.

## Alternatives considered

- **Keep a lambda's list on a line of its own** (#2237's recommendation, today's output) — rejected. It splits a one-line lambda and needs an exception in the index-list layout. The RH5513 fix and the formatter also disagree on the lambda's column.
- **Keep the list on the line only for an expression-bodied lambda** (#2237's open sub-question) — rejected. One construct would get two placements, decided by its body.
- **One list per attribute on the lambda's line, or the lists as written** — rejected. A second list on one line only repeats the brackets, as on a parameter.
- **Join only the gaps of a declaration's list** — rejected. The same wrap would stay on a parameter, an accessor, and a lambda.
- **Offer the split fix for a line break in the specifier, writing `[method: A]⏎[method: B]`** (#1549's addendum) — rejected (decision 4). It adds a rewrite branch to the shared split fix and states the colon's spacing a second time, for a rare shape the formatter already lays out.
- **Exempt a lambda's lists only from the rules of the method and return-value targets** — rejected (decision 5). The rules of the other targets would report the formatter's output.
- **Keep the lists of the other targets on a line of their own** — rejected. FMT-BREAK-027 and FMT-STRUCT-029 would need an exception by target, and one construct would get two layouts.
