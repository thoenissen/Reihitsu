# A comment or directive in front of an accessor list's opening brace is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-UNSUP-025 (new), FMT-BREAK-024 (changed: a comment, a directive, or disabled text in front of the opening brace of a list the requirement's first sentence joins refuses the input; the sentence that left it undecided is replaced) |
| Depends on | [An auto-accessor list joins the line a wrapped declaration ends on](accessor-list-wrapped-declaration.md), [A comment or directive in a declaration's head is unsupported](unsupported-declaration-head-trivia.md), [Parenthesized nested conditionals are spread, and a `case` label keeps the parenthesis of its pattern](parenthesized-conditionals-and-case-patterns.md) |

## What

The formatter declares a comment, a directive, or disabled text between the `{` of an accessor list that the line-break phase joins onto its declaration's line and the token in front of that `{` — the property's name or the indexer's `]` — unsupported (FMT-UNSUP-025): in the trailing trivia of that token or in the leading trivia of the `{`, on one line and on lines of their own alike. Such a list is the accessor list of a property or an indexer in which every accessor has neither a block body nor an expression body, no accessor carries an attribute, and nothing — no comment, directive, or disabled text — stands between the list's braces (FMT-BREAK-024's first sentence). The members of an interface and abstract members count like any other, and an initializer behind the list does not matter.

Every formatting entry point refuses an input that holds the shape, returns it unchanged, and reports it with the reason `a comment or directive in front of the { of an accessor list` and the location of the first comment, directive, or disabled text in that place; the CLI leaves the file unchanged and reports it; every code fix whose formatted node holds the shape is withheld (SHARED-FIX-010), its diagnostic staying. A node-level input holds the shape only when it holds the declaration (FMT-UNSUP-003). A region directive in front of such a list gives this shape's reason, not that of a region directive inside a member (FMT-UNSUP-023).

FMT-BREAK-024 no longer leaves such a list undecided: the join of a list onto the declaration's line never meets a comment there.

Not refused, and formatted as today: a comment above the declaration, behind the `{` or elsewhere inside the list, or behind the declaration's last token; a comment in front of a list with an accessor body (a get-only member's included), of a list with an attributed accessor, of a list that holds a comment or directive between its braces, and of an event's accessor list.

No analyzer rule is added or changed, no diagnostic changes, and no rule page changes.

## Why

The maintainer decided, in the first batch of questions on thoenissen/Reihitsu#1442 (answer C), to declare the remaining shape of that issue's item 15 — "an accessor list that cannot be joined", `int Q /* q */ { get; set; }` — unsupported in a change of its own instead of deciding its layout; [parenthesized-conditionals-and-case-patterns.md](parenthesized-conditionals-and-case-patterns.md) records the answer under *Decisions*, *Item 15*. This change is that change; thoenissen/Reihitsu#2136 is its issue. [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md) left such a list out of FMT-BREAK-024.

On `main` the line-break phase joins a list of auto accessors without attributes and without anything between its braces onto the line the declaration ends on (FMT-BREAK-024), but refuses to join across a comment, a directive, or disabled text in front of the `{` and lays the list out over several lines instead, as a case of its own: `int Q /* q */ { get; set; }` becomes four lines, while `int Q { get; set; }` stays one. With the shape refused, the accessor-list layout loses that refusal (*Special cases*).

Every other accessor list is laid out the same way whatever stands in front of its `{` — a list with a body, one that holds a comment between its braces, and an event's list over several lines, one with an attributed accessor on its line or over several lines by the declaration's own lines — so no case of the formatter serves a comment in front of it, and declaring it would delete nothing (`sdd/policy.md`, *Special cases do not grow the source*).

## Visible output changes

Every *before* below is the output of `main` at e9b2395, produced with `scripts/format.sh` for the formatter and with `scripts/apply-fix.sh` for the code fixes. The final newline that the formatter removes is left out. The CLI's line has the form it prints today for the other unsupported shapes; as for them, the run then counts the file as skipped with unsupported syntax and exits with 2.

### 1. A comment in front of a list of auto accessors refuses the file

Input — the issue's example, with the class and the indexer abstract so that it compiles:

```csharp
abstract class C
{
    int Q /* q */ { get; set; }

    int R // r
    { get; set; }

    int S /* s */
    {
        get;
        set;
    }

    int T /* t */ { get;
        set; }

    int V /* v */ { get; set; } = 5;

    public abstract int this[int a] /* i */ { get; }
}
```

Before: every list is laid out over several lines.

```csharp
abstract class C
{
    int Q /* q */
    {
        get;
        set;
    }

    int R // r
    {
        get;
        set;
    }

    int S /* s */
    {
        get;
        set;
    }

    int T /* t */
    {
        get;
        set;
    }

    int V /* v */
    {
        get;
        set;
    } = 5;

    public abstract int this[int a] /* i */
    {
        get;
    }
}
```

After: the file is unchanged, and the CLI reports `error: <path>(3,11): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

Input — the members of an interface:

```csharp
interface I
{
    int P /* p */ { get; }

    int this[int a] // a
    {
        get;
    }
}
```

Before:

```csharp
interface I
{
    int P /* p */
    {
        get;
    }

    int this[int a] // a
    {
        get;
    }
}
```

After: unchanged, and the CLI reports `error: <path>(3,11): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

### 2. A directive in front of a list of auto accessors refuses the file

Input:

```csharp
class C
{
    int P
#if X
        // x
#endif
    {
        get;
        set;
    }
}
```

Before: unchanged — the list stays over several lines.

After: unchanged, and the CLI reports `error: <path>(4,1): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

### 3. A region directive in front of a list of auto accessors gives the new reason

The input is refused already today, as a region directive inside a member (FMT-UNSUP-023); only the reason changes.

Input:

```csharp
class C
{
    int P
    #region r
    #endregion
    { get; set; }
}
```

Before: unchanged, and the CLI reports `error: <path>(4,5): unsupported syntax: a region directive inside a member. The file was left unchanged.`

After: unchanged, and the CLI reports `error: <path>(4,5): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

In front of a list this change does not refuse, such as `int G⏎#region r⏎#endregion⏎{ get { return _r; } }`, the CLI reports `a region directive inside a member`, before and after.

### 4. Neighbours that stay formatted

A comment above the declaration, behind the `{`, behind the declaration's last token, in front of a list that holds a comment between its braces, in front of a list with accessor bodies, a get-only one included, in front of a list with an attributed accessor, and in front of an event's accessor list:

```csharp
using System;

class C
{
    private int _r;

    private Action _h;

    // p
    int P
    {
        get; set;
    }

    int Q
    { // q
        get; set;
    }

    int R { get; set; } // r

    int X /* x */
    {
        get; // g
        set;
    }

    int B /* b */ { get { return _r; } set { _r = value; } }

    int G /* g */ { get { return _r; } }

    int W /* w */ { [Obsolete] get; set; }

    event Action E /* e */ { add { _h += value; } remove { _h -= value; } }
}
```

Before and after:

```csharp
using System;

class C
{
    private int _r;

    private Action _h;

    // p
    int P { get; set; }

    int Q
    { // q
        get;
        set;
    }

    int R { get; set; } // r

    int X /* x */
    {
        get; // g
        set;
    }

    int B /* b */
    {
        get => _r;
        set => _r = value;
    }

    int G /* g */
    {
        get => _r;
    }

    int W /* w */ { [Obsolete] get; set; }

    event Action E /* e */
    {
        add
        {
            _h += value;
        }
        remove
        {
            _h -= value;
        }
    }
}
```

### 5. Code fixes that format a node holding the shape are withheld

Their diagnostics stay (SHARED-FIX-010). The node a fix formats decides: a fix that formats the property, the type that declares it, or the statement or member around a chain in its initializer is withheld wherever that node holds the declaration with the shape.

RH5111 (`Assignments must have proper line breaks`), which formats the property; input:

```csharp
class C
{
    int V /* v */ { get; set; } =
        5;
}
```

Before: the fix is offered and gives

```csharp
class C
{
    int V /* v */
    {
        get;
        set;
    } = 5;
}
```

After: no fix offered.

RH7101 (`Do not combine fields`), which formats the type; input:

```csharp
class C
{
    private int _a, _b;

    int P /* p */ { get; set; }
}
```

Before: the fix is offered and splits the field into `private int _a;` and `private int _b;`. After: no fix offered; the shape anywhere in the type withholds it.

RH5404 (`Element must not be on a single line`), which formats the type; input:

```csharp
class C { int P /* p */ { get; set; } }
```

Before: the fix is offered and gives

```csharp
class C
{
    int P /* p */ { get; set; }
}
```

After: no fix offered.

RH5110 (`Generic type constraints should be on their own line with proper indentation`), which formats the type; input:

```csharp
class C<T> where T : class
{
    int P /* p */ { get; set; }
}
```

Before: the fix is offered and gives

```csharp
class C<T>
    where T : class
{
    int P /* p */ { get; set; }
}
```

After: no fix offered.

RH5201 (`Member-access chains should be aligned.`), which formats the member around the chain — here the property; input:

```csharp
class C
{
    string P /* p */ { get; } = "a".Trim()
        .ToUpper()
            .ToLower();
}
```

Before: the fix is offered and gives

```csharp
class C
{
    string P /* p */ { get; } = "a".Trim()
                                   .ToUpper()
                                   .ToLower();
}
```

After: no fix offered.

RH5112 (`Wrapped chains should keep the first member access on the original line.`), through the same chain formatting; input:

```csharp
class C
{
    string P /* p */ { get; } = "a"
        .Trim()
        .ToUpper();
}
```

Before: the fix is offered and gives

```csharp
class C
{
    string P /* p */ { get; } = "a".Trim()
                                   .ToUpper();
}
```

After: no fix offered.

RH5115 (`Index access must stay on the line of its expression`) and RH5116 (`Null-forgiving operator must stay on the line of its expression`) format the chain the same way when the part they join ends a chain with links; their plain join, outside a chain, does not go through the formatter and stays offered. RH5115, input:

```csharp
class C
{
    char P /* p */ { get; } = "ab".Trim()
                                  .ToUpper()
        [0];
}
```

Before: the fix is offered and gives

```csharp
class C
{
    char P /* p */ { get; } = "ab".Trim()
                                  .ToUpper()[0];
}
```

After: no fix offered. RH5116, input:

```csharp
#nullable enable
class C
{
    static string? S;

    string P /* p */ { get; } = S!.Trim()
                                  .ToUpper()
        !;
}
```

Before: the fix is offered and gives

```csharp
#nullable enable
class C
{
    static string? S;

    string P /* p */ { get; } = S!.Trim()
                                 .ToUpper()!;
}
```

After: no fix offered.

The same holds for every other fix that formats through the formatter, wherever the node it formats holds the declaration with the shape; a fix whose formatted node holds the accessor list or an accessor without the declaration keeps its fix (FMT-UNSUP-003). RH5417 (`Function and accessor body braces must not share line`) is not affected: it formats the member that holds the body, and a property whose accessor has a body is not refused. Unchanged as well: RH5408 does not report a property with the shape (RH5408-003); RH3209 and RH3210 do not report a list of auto accessors (SHARED-GETONLY-001) and keep withholding their fix for a get-only member with a body and a comment in front of the `{` (SHARED-GETONLY-003, SHARED-GETONLY-007); RH2001 withholds its fix already, because the field it builds would not carry the comment (RH2001-007). No rule page changes: the rules lose their fix only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

## Special cases

### Deleted

- **The accessor-list layout's refusal to join across the gap** — `AccessorListLayout.Apply` collapses a list of auto accessors without attributes and without anything between its braces onto the declaration's line only when `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text between the token in front of the `{` and the `{`, and lays the list out over several lines otherwise. `Apply` receives the property or indexer declaration, which holds both tokens of the gap, and the precheck refuses exactly the lists that reach that branch — the ones `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` accepts and `SyntaxNodeUtilities.HasAttributedAccessor` rejects — so the collapse never meets one.
- **The spec text that left the case undecided** — FMT-BREAK-024's sentence that it does not decide a list with trivia in the gap.

### Checked and kept

- **The gap check of `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams`** — the trailing trivia of the token in front of the list and the leading trivia of the `{` are seams the get-only conversion deletes. The conversion applies to a getter with a body, whose list this change does not refuse, so the check still keeps the list in the formatter (FMT-STRUCT-015) and withholds RH3209's and RH3210's fixes (SHARED-GETONLY-003, SHARED-GETONLY-007).
- **`SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`** — it decides what RH5408 reports, not how anything is formatted, and it keeps RH5408 silent on the shape (RH5408-003).
- **The gap normalization in front of a spread list's `{` in `LineBreakBlockRewriter`** — it places the brace of every list laid out over several lines — a list with a body, one with something between its braces, an event's — and holds no case for the shape.

## Decisions

### Declare the shape (maintainer, first batch of thoenissen/Reihitsu#1442, answer C)

The maintainer decided to declare a comment, a directive, or disabled text between the token in front of an accessor list's `{` and the `{` unsupported, in a change of its own, instead of deciding its layout. The accepted record of the answer is [parenthesized-conditionals-and-case-patterns.md](parenthesized-conditionals-and-case-patterns.md), *Decisions*, *Item 15*; thoenissen/Reihitsu#2136 is the agent-filed issue that carries it.

### Only the lists the line-break phase joins (maintainer, this change, first batch, answer B)

Asked which accessor lists a comment in front of `{` refuses, the maintainer chose B: only the lists the deleted refusal served — lists of a property or an indexer whose accessors all have no body, none with an attribute, and with no comment or directive between the braces — are refused. Lists with accessor bodies, get-only members with a body, lists with an attributed accessor, and lists with a comment or directive inside stay formatted as today and keep their fixes; an event's list stays formatted. The CLI line is `error: <path>(L,C): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.` The fixes withheld on refused code are those of section 5. The precheck decides the scope with the two predicates `AccessorListLayout.Apply` reads, so the precheck does not restate the line-break phase's conditions.

### A region directive in front of such a list gives this shape's reason

A region directive in the gap of a list FMT-UNSUP-025 refuses is also one inside a member (FMT-UNSUP-023). FMT-UNSUP-023 is listed after every other shape, so the reason and location are FMT-UNSUP-025's, as for FMT-UNSUP-024 (section 3). The input is refused before and after; only the reason text changes, and the shape is rare — no find in this repository's `src/` or in `thoenissen/Scruffy`.

### A requirement of its own

The shape is FMT-UNSUP-025, not a row of FMT-UNSUP-017: FMT-UNSUP-017's gaps are stated once in `JoinedGapUtilities.GetGap`, which is not what `AccessorListLayout.Apply` reads, and this gap is joined only for some lists.

## Alternatives considered

- **Keep the list on one line wherever its `{` stands, and join the `{` onto the declaration's line only when no comment is between them; or leave a list that cannot join as written** — rejected by the maintainer, who chose to declare the shape unsupported.
- **Refuse the gap in front of every property's and indexer's accessor list, with bodies, attributed accessors, and comments inside included** — rejected by the maintainer (first batch, answer A not chosen): it refuses lists whose layout no special case decides by the gap, so it deletes nothing for them.
- **Refuse the gap in front of an event's accessor list too** — rejected: it deletes no special case, and the answer does not name it.
