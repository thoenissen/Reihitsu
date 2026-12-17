# A comment or directive in front of an accessor list's opening brace is unsupported

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-UNSUP-025 (new), FMT-BREAK-024 (changed: a comment, a directive, or disabled text in front of the list's opening brace refuses the input; the sentence that left it undecided is replaced), FMT-STRUCT-015 (changed: the same in front of the opening brace refuses the input instead of keeping the list; example changed), SHARED-GETONLY-003 (clarified: the formatter refuses such a comment, the member is still reported without a fix), SHARED-GETONLY-007 (clarified: the same for a directive or disabled text) |
| Depends on | [An auto-accessor list joins the line a wrapped declaration ends on](accessor-list-wrapped-declaration.md), [A comment or directive in a declaration's head is unsupported](unsupported-declaration-head-trivia.md) |

## What

The formatter declares a comment, a directive, or disabled text between the `{` of a property's or an indexer's accessor list and the token in front of it — the property's name or the indexer's `]` — unsupported (FMT-UNSUP-025): in the trailing trivia of that token or in the leading trivia of the `{`, on one line and on lines of their own alike. Every accessor list of a property or an indexer counts, whatever its accessors — auto accessors, accessors with a body, accessors with an attribute, the members of an interface and abstract members — and an initializer behind the list does not matter.

Every formatting entry point refuses an input that holds the shape, returns it unchanged, and reports it with the reason `a comment or directive in front of the { of an accessor list` and the location of the first comment, directive, or disabled text in that place; the CLI leaves the file unchanged and reports it; every code fix whose formatted node holds the shape is withheld (SHARED-FIX-010), its diagnostic staying. A node-level input holds the shape only when it holds the declaration (FMT-UNSUP-003). A region directive in the gap gives this shape's reason, not that of a region directive inside a member (FMT-UNSUP-023).

FMT-BREAK-024 no longer leaves such a list undecided: the join of a list onto the declaration's line never meets a comment there. FMT-STRUCT-015 no longer keeps a get-only member's accessor list for a comment in front of its opening brace, and its example of one moves the comment behind the brace. SHARED-GETONLY-003 and SHARED-GETONLY-007 state that the formatter now refuses such a member's input; RH3209 and RH3210 still report it without a fix.

Not refused: a comment above the declaration, behind the `{` or elsewhere inside the list, or behind the declaration's last token, and a comment in front of an event's accessor list.

No analyzer rule is added or changed, no diagnostic changes, and no rule page changes.

## Why

thoenissen/Reihitsu#2136 carries the maintainer's answer from an earlier run: the shape is declared unsupported, in a change of its own, instead of its layout being decided. [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md) left such a list out of FMT-BREAK-024.

On `main` the line-break phase joins a list of auto accessors onto the line the declaration ends on (FMT-BREAK-024), but refuses to join across a comment, a directive, or disabled text in front of the `{` and lays the list out over several lines instead, as a case of its own: `int Q /* q */ { get; set; }` becomes four lines, while `int Q { get; set; }` stays one. With the shape refused, the accessor-list layout loses that refusal (*Special cases*).

The shape is stated for every property's and indexer's list, not only for the lists FMT-BREAK-024 joins, so that the precheck decides it from the declaration's tokens alone, without restating which lists the line-break phase joins. An event's accessor list is never joined onto its declaration's line (FMT-BREAK-025); no case of the formatter serves a comment in front of it, so declaring it would delete nothing, and the answer names properties and indexers only.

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

### 2. A directive, and a comment in front of a list with bodies or with an attribute, refuse the file

Input:

```csharp
using System;

class C
{
    private int _r;

    int P
#if X
        // x
#endif
    {
        get;
        set;
    }

    int B /* b */ { get { return _r; } set { _r = value; } }

    int W /* w */ { [Obsolete] get; set; }
}
```

Before: `P` and `W` are unchanged; the list of `B` is laid out over several lines, its accessor bodies becoming expression bodies (FMT-STRUCT-009).

```csharp
using System;

class C
{
    private int _r;

    int P
#if X
        // x
#endif
    {
        get;
        set;
    }

    int B /* b */
    {
        get => _r;
        set => _r = value;
    }

    int W /* w */ { [Obsolete] get; set; }
}
```

After: the input unchanged, and the CLI reports `error: <path>(8,1): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

Input — a get-only property:

```csharp
class C
{
    private int _r;

    int G /* g */ { get { return _r; } }
}
```

Before: the accessor list is kept (FMT-STRUCT-015) and laid out over several lines.

```csharp
class C
{
    private int _r;

    int G /* g */
    {
        get => _r;
    }
}
```

After: unchanged, and the CLI reports `error: <path>(5,11): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.`

### 3. Neighbours that stay formatted

A comment above the declaration, behind the `{`, behind the declaration's last token, and in front of an event's accessor list:

```csharp
using System;

class C
{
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

    event Action E /* e */ { add { _h += value; } remove { _h -= value; } }
}
```

Before and after:

```csharp
using System;

class C
{
    private Action _h;

    // p
    int P { get; set; }

    int Q
    { // q
        get;
        set;
    }

    int R { get; set; } // r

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

### 4. Code fixes that format a node holding the shape are withheld

Their diagnostics stay (SHARED-FIX-010).

RH5111 (`Assignments must have proper line breaks`), input:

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

RH5417 (`Function and accessor body braces must not share line`), input:

```csharp
class C
{
    private int _r;

    int P /* p */ { get { return _r; } set { _r = value; } }
}
```

Before: the fix is offered and gives

```csharp
class C
{
    private int _r;

    int P /* p */
    {
        get
        {
            return _r;
        }
        set
        {
            _r = value;
        }
    }
}
```

After: no fix offered.

RH7101 (`Do not combine fields`), input:

```csharp
class C
{
    private int _a, _b;

    int P /* p */ { get; set; }
}
```

Before: the fix is offered and splits the field into `private int _a;` and `private int _b;`. After: no fix offered; the fix formats the whole type, so the shape anywhere in the type withholds it.

RH5417 formats the whole property also for an accessor whose list already stands over several lines, so the same holds there; input:

```csharp
class C
{
    private int _r;

    int P /* p */
    {
        get { return _r; }
    }
}
```

Before: the fix is offered and puts the getter's braces on lines of their own (`get`, `{`, `return _r;`, `}`). After: no fix offered.

The same holds for every other fix that formats through the formatter, wherever the node it formats holds the declaration with the shape; a fix whose formatted node holds the accessor list or an accessor without the declaration keeps its fix (FMT-UNSUP-003). Unchanged as well: RH5408 does not report a property with the shape (RH5408-003); RH3209 and RH3210 report a get-only member with it and withhold the fix already, because the conversion would delete the comment (SHARED-GETONLY-003, SHARED-GETONLY-007); RH2001 withholds its fix already, because the field it builds would not carry the comment (RH2001-007). No rule page changes: the rules lose their fix only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

## Special cases

### Deleted

- **The accessor-list layout's refusal to join across the gap** — `AccessorListLayout.Apply` collapses a list of auto accessors onto the declaration's line only when `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text between the token in front of the `{` and the `{`, and lays the list out over several lines otherwise. `Apply` receives the property or indexer declaration, which holds both tokens of the gap, so the precheck refuses every input in which the collapse would meet one.
- **The spec text that left the case undecided or kept the list** — FMT-BREAK-024's sentence that it does not decide a list with trivia in the gap, FMT-STRUCT-015's "after the signature" and the opening brace's leading trivia among the places that keep a get-only member's list, and FMT-STRUCT-015's example of a comment in front of the brace.

### Checked and kept

- **The gap check of `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams`** — the trailing trivia of the token in front of the list and the leading trivia of the `{` are seams the conversion deletes. The formatter's conversion no longer meets a comment there, but RH3209's and RH3210's fixes convert the member as written and format the converted member, which no longer holds the gap; the check is what withholds those fixes (SHARED-GETONLY-003, SHARED-GETONLY-007).
- **`SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`** — it decides what RH5408 reports, not how anything is formatted, and it keeps RH5408 silent on the shape (RH5408-003).
- **The gap normalization in front of a spread list's `{` in `LineBreakBlockRewriter`** — it places the brace of every list laid out over several lines, an event's included, and holds no case for the shape.

## Decisions

### Declare the shape (maintainer, earlier run, carried by thoenissen/Reihitsu#2136)

The maintainer decided to declare a comment, a directive, or disabled text between the token in front of a property's or an indexer's accessor-list `{` and the `{` unsupported, in a change of its own, instead of deciding its layout.

### Every accessor list of a property or an indexer

The answer names the accessor list of a property or an indexer, and the shape is stated by that cause: the precheck refuses the list of every property and indexer, not only a list FMT-BREAK-024 would join. Narrowing it to those lists would make the precheck restate the line-break phase's conditions — accessor kinds, bodies, attributes, comments inside the list — on top of the gap. The visible changes of section 2 are listed for the maintainer.

### Not an event's accessor list

The answer names properties and indexers. An event's list is laid out over several lines whatever stands in front of its `{`, so no special case serves the gap, and a shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*).

### A requirement of its own

The shape is FMT-UNSUP-025, not a row of FMT-UNSUP-017: FMT-UNSUP-017 lists gaps the line-break phase joins, and this gap is joined only for some lists.

## Alternatives considered

- **Keep the list on one line wherever its `{` stands, and join the `{` onto the declaration's line only when no comment is between them; or leave a list that cannot join as written** — rejected by the maintainer, who chose to declare the shape unsupported.
- **Refuse only the lists FMT-BREAK-024 joins** — rejected: the precheck would restate the line-break phase's conditions (*Every accessor list of a property or an indexer*).
- **Refuse the gap in front of an event's accessor list too** — rejected: it deletes no special case, and the answer does not name it.
