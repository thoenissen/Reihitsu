# The shared-line rule names the fixes it applies to and moves the list's closing brace

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007 (changed: *Shared line* names the fixes it applies to, and separates the closing brace of the list), SHARED-FIX-006 (*Shared line* bullet names the closing brace), RH5417-003 (changed: the closing brace behind the fixed member) |

## What

SHARED-FIX-007 (*Shared line*) gives a member that a fix changes a line of its own where it shares its line with another member of the same list. Two things change in that rule:

- **Which fixes it applies to** (thoenissen/Reihitsu#1773). The rule said it applies to "every fix that formats the changed member, or code inside it". It now applies to a fix that lays out the member: one whose diagnostic is about the member declaration itself — its body and braces, its accessor list, its expression body, its semicolon, its constraint clauses, an initializer the declaration holds itself, such as a property's — and that formats the declaration, moves a token of it onto another line, or replaces it with a declaration it creates. A fix that changes only the whitespace in a gap (the spacing fixes, such as RH6023 and RH6024), only the text of a token (a rename, such as RH4106), or a node nested in the declaration or formatted within a larger node (RH5111 on a variable declarator of a field, or on an enum member) lays out no member, and the members on the changed member's lines stay. Today these are the fixes of RH2001, RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5110, RH5111 for a property, RH5113, RH5401, RH5404, RH5408, and RH5412 to RH5419. This is what the code does on `main`; the requirement text now says so.
- **The closing brace of the list** (thoenissen/Reihitsu#1443). For those fixes, the closing brace of the type, the extension block, or the namespace that stands directly behind the changed member on its line after the fix now gets a line of its own, exactly where a member behind the changed member would: across a gap on one line of the text, only where the line where the changed member's chain starts begins with a member, and with the line break placed in the gap as *A comment in the gap* states. A closing brace directly behind a moved brace, of the list around it, moves too, and so on outward. Each brace starts with the whitespace of the line on which its own list's opening brace stands. What stands behind the last moved brace on its line stays there.

The attribute-placement fixes (SHARED-ATTR-026) and the RH7101 fix (RH7101-004) state their own shared-line handling and are unchanged: they separate members, not the closing brace. No analyzer diagnostic changes, the formatter does not change, and no rule page changes: the brace case is a shape people seldom write, and the rule pages do not describe the shared-line handling.

## Why

thoenissen/Reihitsu#1773 found that the rule's text, read literally, also covers a fix that changes only a gap inside a member, while the fixes differ on `main`: the spacing fixes and RH5111 on a field declarator or an enum member keep the shared line, and the fixes that lay out the whole member separate it. A decision taken earlier, for thoenissen/Reihitsu#1363, already settled that a rename keeps the shared line, because a fix that does not lay out the member has no business with the member's line (SHARED-FIX-006). The same reason holds for a fix that changes a gap or a node inside the member, so the rule now names the fixes it applies to by that cause, and no output changes.

thoenissen/Reihitsu#1443 found that the RH5417 fix leaves the type's closing brace behind the member's new closing brace, a shape formatting the result changes again. A decision taken for thoenissen/Reihitsu#1363 settled that such a brace goes to a line of its own, as a member behind the changed member does. The brace ends its list, so it starts in the column of the line on which its list opens, which is where formatting the document puts it. The rule is the same for every fix that lays out the member, so it is stated once, in SHARED-FIX-007.

## Visible output changes

Every *before* below is the output of `main` (e9b2395) through `scripts/apply-fix.sh`, the same under LF and CRLF.

**thoenissen/Reihitsu#1773:** none — no output an end user sees changes. On `main`, for example, RH6024 on `int _a = 1+2; int _b;` gives `int _a = 1 + 2; int _b;`, and RH5111 on a field declarator keeps the member behind it, as the requirement now states.

**thoenissen/Reihitsu#1443:** the code-fix results of the fixes that lay out the member — RH2001, RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5110, RH5111 for a property, RH5113, RH5401, RH5404, RH5408, and RH5412 to RH5419 — where the closing brace of the list stands behind the changed member on its line.

RH5417, the closing brace of the type:

```csharp
class C
{
    int _a; void M() { } }
```

```csharp
// before
class C
{
    int _a;
    void M()
    {
    } }
```

```csharp
// after
class C
{
    int _a;
    void M()
    {
    }
}
```

RH3202, the same for an expression body:

```csharp
class C
{
    int M() => 1; }
```

```csharp
// before
class C
{
    int M()
    {
        return 1;
    } }
```

```csharp
// after
class C
{
    int M()
    {
        return 1;
    }
}
```

RH5404, the closing brace of a namespace behind a type:

```csharp
namespace N
{
    class D { int _x; } }
```

```csharp
// before
namespace N
{
    class D
    {
        int _x;
    } }
```

```csharp
// after
namespace N
{
    class D
    {
        int _x;
    }
}
```

RH5417, several closing braces behind the member:

```csharp
namespace N
{
    class C
    {
        void M() { } } }
```

```csharp
// before
namespace N
{
    class C
    {
        void M()
        {
        } } }
```

```csharp
// after
namespace N
{
    class C
    {
        void M()
        {
        }
    }
}
```

RH5417, a type whose opening brace stands on its head line:

```csharp
class C {
    void M() { } }
```

```csharp
// before
class C {
    void M()
    {
    } }
```

```csharp
// after
class C {
    void M()
    {
    }
}
```

RH5417, a comment in the gap, and a comment behind the brace:

```csharp
class C
{
    void M() { } /* c */ }
```

```csharp
// before
class C
{
    void M()
    {
    } /* c */ }
```

```csharp
// after
class C
{
    void M()
    {
    } /* c */
}
```

```csharp
class C
{
    void M() { } } // c
```

```csharp
// before
class C
{
    void M()
    {
    } } // c
```

```csharp
// after
class C
{
    void M()
    {
    }
} // c
```

RH5417, a member of the list around behind the closing brace of a nested type:

```csharp
class C
{
    class D
    {
        void N() { } } int _x; }
```

```csharp
// before
class C
{
    class D
    {
        void N()
        {
        } } int _x; }
```

```csharp
// after
class C
{
    class D
    {
        void N()
        {
        }
    } int _x; }
```

Unchanged: a closing brace behind another member than the changed one (RH5417 on `void M() { } int _x; }` still gives `int _x; }` on the line below `M`), a type written on one line (`class C { void M() { } }`), a fix that lays out no member (RH6024 on `int _c = 3+4; }` gives `int _c = 3 + 4; }`), and the attribute-placement fixes (RH5511 on `int _x; [Obsolete] C() { } }` gives `[Obsolete]⏎    C() { } }`).

## Decisions

### Which fixes the shared-line rule applies to

The rule applies to a fix that lays out the member, as *What* states; every other fix keeps the shared line, unless its rule's spec states its own handling. Decided by the lead as a rare shape: no file of the corpus (this repository's `src/` and `thoenissen/Scruffy`) holds two members on one line or a member's end followed by a closing brace on its line, and no user code is damaged under any reading. It follows the decision for a rename taken for thoenissen/Reihitsu#1363 and changes no output on `main`. Before and after are the same; for RH6024:

```csharp
class C
{
    int _a = 1+2; int _b;
}
```

```csharp
// before and after
class C
{
    int _a = 1 + 2; int _b;
}
```

### The closing brace follows the member rule

The closing brace of the list goes to its own line exactly where a member behind the changed member would, under every condition of *Shared line*, for the fixes the rule applies to; it applies to the closing brace of a type, a namespace, or an extension block. This is the decision taken for thoenissen/Reihitsu#1363, applied to its pattern. Examples under *Visible output changes*.

### Several braces, a member behind a nested type's brace, and the column

Decided by the lead as rare shapes (no corpus hit, no damage):

- Several closing braces in a row behind the member each get a line of their own, as formatting the document gives them.
- Behind the moved closing brace of a nested type, a member of the list around and that list's closing brace stay behind the moved brace on its line: they belong to another list than the changed member.
- Each moved brace starts with the whitespace at the start of the line on which its own list's opening brace stands, as written. That is the type's column in Allman and in K&R layout alike.

Examples under *Visible output changes*.

## Alternatives considered

- **Every fix that writes or removes a line break in the member's code separates the member** — rejected: RH5111 on a field declarator or an enum member would then separate the member behind it, although the fix lays out only one declarator or one enum member, which is not the code its diagnostic names (SHARED-FIX-006); it would also change output on `main`.
- **Every fix separates, the spacing fixes included** (the literal reading of the old text) — rejected: a spacing fix lays out no line, and separating would be a second edit nobody asked for; the decision for a rename already rejected the same reading.
- **Only the type's closing brace moves, and a namespace's brace behind it stays** — rejected: the namespace's brace ends its list for the same reason, and leaving it behind gives a shape formatting the result changes again.
- **The brace starts in the column of the line where the changed member's chain starts** — rejected: that is a member's column, one level deeper than the brace's own list, where the formatter puts the brace.
- **A member of the list around behind a nested type's moved brace is separated too** — rejected: it belongs to another list than the changed member, and the rule separates only the changed member's own list.
