# The shared-line rule names the fixes it applies to and moves the list's closing brace

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007 (changed: *Shared line* lists the fixes it applies to, and separates the closing brace of the list), SHARED-FIX-002 (clarified: its `Why` names the closing braces in the claim about the order of the single fixes), SHARED-FIX-006 (*Shared line* bullet names the closing brace), RH5417-003 (changed: the closing brace behind the fixed member), SHARED-EMPTY-006 (changed: *Behind the semicolon* names the containing closing brace that SHARED-FIX-007 separates), SHARED-EMPTY-009 (clarified: the reason for withholding defers to SHARED-FIX-007) |

## What

SHARED-FIX-007 (*Shared line*) gives a member that a fix changes a line of its own where it shares its line with another member of the same list. Two things change in that rule:

- **Which fixes it applies to** (thoenissen/Reihitsu#1773). The rule said it applies to "every fix that formats the changed member, or code inside it". It now lists the fixes it applies to, and that list is complete: the fixes of RH2001, RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5110, RH5113, RH5401, RH5404, RH5408, and RH5412 to RH5419, and the RH5111 fix where it changes a property declaration. These are the fixes that lay out the member. Under every other fix, the members on the changed member's lines and the closing brace behind it stay — the spacing fixes, such as RH6023 and RH6024, a rename, such as RH4106, the RH5111 fix on a field declarator or an enum member, the parameter-list fixes of RH5105, RH5106, RH5107, and RH5109, and the RH7105 fix, which reorders modifiers, among them. This is what the code does on `main`; the requirement text now says so.
- **The closing brace of the list** (thoenissen/Reihitsu#1443). For those fixes, the closing brace of the type, the extension block, or the namespace that stands directly behind the changed member on its line after the fix now gets a line of its own, exactly where a member behind the changed member would: across a gap on one line of the text, only where the line where the changed member's chain starts begins with a member, and with the line break placed in the gap as *A comment in the gap* states. A closing brace directly behind a moved brace, of the list around it, moves too, and so on outward. The declaration that owns a brace — the type, the extension block, or the namespace — is a member of the list around it, and the brace moves only where that declaration's chain starts on a line that begins with a member, as *The line begins with a member* finds it for the changed member; it starts with the whitespace of that line. Where that declaration's chain starts on a line that begins with other code — the one-line header of the declaration around it, or the tail of a multi-line comment — the brace stays where it is, and the braces behind it stay with it. The brace moves also where the fix does not edit the line it stands on, as a member behind the changed member does. A brace that stands behind a multi-line comment, with the only line break inside the comment, does not share the changed member's line and stays. What stands behind the last moved brace on its line stays there.

The attribute-placement fixes (SHARED-ATTR-026) and the RH7101 fix (RH7101-004) state their own shared-line handling and are unchanged: they separate members, not the closing brace. No analyzer diagnostic changes, the formatter does not change, and no rule page changes: the brace case is a shape people seldom write, and the rule pages do not describe the shared-line handling.

## Why

thoenissen/Reihitsu#1773 found that the rule's text, read literally, also covers a fix that changes only a gap inside a member, while the fixes differ on `main`: the spacing fixes and RH5111 on a field declarator or an enum member keep the shared line, and the fixes that lay out the whole member separate it. A decision taken earlier, for thoenissen/Reihitsu#1363, already settled that a rename keeps the shared line, because a fix that does not lay out the member has no business with the member's line (SHARED-FIX-006). The same reason holds for a fix that changes a gap or a node inside the member, so the rule now names the fixes it applies to, and no output changes. It names them in a list rather than by that cause: the parameter-list fixes and the modifier fix also move a token of the declaration onto another line, or change direct children of it as a constraint-clause fix does, and keep the shared line on `main`, so a description by cause would have put them on the wrong side.

thoenissen/Reihitsu#1443 found that the RH5417 fix leaves the type's closing brace behind the member's new closing brace, a shape formatting the result changes again. A decision taken for thoenissen/Reihitsu#1363 settled that such a brace goes to a line of its own, as a member behind the changed member does. The brace ends the declaration that owns it, so it starts in that declaration's column, which is where formatting the document and the RH5404 fix put it, and which the rule finds as it finds the column of a member, from the line where the declaration's chain starts; the line that holds the opening brace may be a wrapped head line, whose column the layout rules report for a closing brace (RH5204). The rule is the same for every fix that lays out the member, so it is stated once, in SHARED-FIX-007.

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

RH5417, a type whose head spans two lines and whose opening brace stands on the second:

```csharp
class C : System.Exception,
    System.IDisposable {
    public void Dispose() { } }
```

```csharp
// before
class C : System.Exception,
    System.IDisposable {
    public void Dispose()
    {
    } }
```

```csharp
// after
class C : System.Exception,
    System.IDisposable {
    public void Dispose()
    {
    }
}
```

RH5113, where the fix itself brings the brace onto the member's line:

```csharp
class C
{
    int _a;
    int _b
        ; }
```

```csharp
// before
class C
{
    int _a;
    int _b; }
```

```csharp
// after
class C
{
    int _a;
    int _b;
}
```

RH5110, a namespace's closing brace on a line the fix does not edit — the fix moves only the constraint clause, and the brace shares its line with the type's closing brace:

```csharp
namespace N
{
    class D<T> where T : class
    {
        T _x;
    } }
```

```csharp
// before
namespace N
{
    class D<T>
        where T : class
    {
        T _x;
    } }
```

```csharp
// after
namespace N
{
    class D<T>
        where T : class
    {
        T _x;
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

RH5417, a type `D` that starts behind the continuation of a sibling's wrapped initializer: the chain of `D` starts on the line of `_a`, and the brace of `D` takes that line's column. The same holds where `D` starts behind a statement or the closing brace of a sibling's body, a token of a member nested in a sibling, or the later line of a sibling's verbatim string:

```csharp
class C
{
    int _a = 1 +
        2; class D
    {
        void N() { } } }
```

```csharp
// before
class C
{
    int _a = 1 +
        2; class D
    {
        void N()
        {
        } } }
```

```csharp
// after
class C
{
    int _a = 1 +
        2; class D
    {
        void N()
        {
        }
    }
}
```

RH5417, two diagnostics on such a chain: on `main` the braces never move behind `N`; now they move, and every order of the single fixes gives the result of Fix All, as SHARED-FIX-002's `Why` states for chains that start on a line that begins with a member. Fixing `N` first finds the chain of `D` on the line of `K`, whose whitespace is the column `K`'s fix later gives `D`:

```csharp
class C
{
    void K(
        int a) { } class D
    {
        void N() { } } }
```

```csharp
// before
class C
{
    void K(int a)
    {
    }
    class D
    {
        void N()
        {
        } } }
```

```csharp
// after, in every order of the single fixes and for Fix All
class C
{
    void K(int a)
    {
    }
    class D
    {
        void N()
        {
        }
    }
}
```

RH5412, the closing brace of the containing namespace behind an empty type converted to a semicolon declaration — the same for the RH5413 to RH5416 and RH5418 fixes; SHARED-EMPTY-006 (*Behind the semicolon*) now defers to SHARED-FIX-007 for the brace:

```csharp
namespace N
{
    class A { } }
```

```csharp
// before
namespace N
{
    class A; }
```

```csharp
// after
namespace N
{
    class A;
}
```

RH5412, the same brace behind a comment of the gap between the closing brace and the semicolon:

```csharp
namespace N
{
    class A
    {
    } /* note */; }
```

```csharp
// before
namespace N
{
    class A; /* note */ }
```

```csharp
// after
namespace N
{
    class A; /* note */
}
```

Unchanged: a closing brace whose owner's chain starts on a line that begins with other code than a member — RH5417 on a type `D` that starts behind the one-line header of the type around it:

```csharp
class C { class D
    {
        void N() { } } }
```

```csharp
// before and after
class C { class D
    {
        void N()
        {
        } } }
```

The same holds where `D` starts behind the tail of a multi-line comment, and where a namespace starts behind a `using` directive or an assembly attribute on its line. Where an inner brace moves and the chain of the owner of the next brace outward starts on such a line, the inner brace moves and the outer braces stay behind it: `namespace N { class C⏎{⏎    class D⏎    {⏎        void M() { } } } }` gives `    }` on its own line behind `M`'s closing brace, followed by ` } }` on that line.

Also unchanged: a closing brace behind another member than the changed one (RH5417 on `void M() { } int _x; }` still gives `int _x; }` on the line below `M`), a type written on one line (`class C { void M() { } }`), a brace behind a multi-line comment whose only line break lies inside the comment (RH5417 on `void M() { } /* a⏎    b */ }` still gives `    } /* a⏎    b */ }`), a fix that lays out no member (RH6024 on `int _c = 3+4; }` gives `int _c = 3 + 4; }`), a containing closing brace that the RH5412 fix's semicolon removal would put at the start of a line behind a `//` comment of the gap (`} // note⏎    ; }` is still reported without a fix, SHARED-EMPTY-009), and the attribute-placement fixes (RH5511 on `int _x; [Obsolete] C() { } }` gives `[Obsolete]⏎    C() { } }`).

## Decisions

### Which fixes the shared-line rule applies to

The rule applies to the fixes *What* lists, and the list is complete; every other fix keeps the shared line, unless its rule's spec states its own handling. The list, not a description of the fixes by cause, is the normative part; the cause — the fix lays out the member declaration — is the reason, given in the requirement's `Why`. Decided by the lead as a rare shape: no file of the corpus (this repository's `src/` and `thoenissen/Scruffy`) holds two members on one line or a member's end followed by a closing brace on its line, and no user code is damaged under any reading. It follows the decision for a rename taken for thoenissen/Reihitsu#1363 and changes no output on `main`. Before and after are the same; for RH6024:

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
- Each moved brace starts with the whitespace at the start of the line where the chain of the declaration that owns it starts, as written — the line on which that declaration starts, where it begins with a member: the type's column, as the issue asks. In Allman layout and in K&R layout with a head on one line this is also the column of the opening brace's line; where the head spans lines and the opening brace stands on a later one, it is not (the example with `System.IDisposable {` under *Visible output changes*). Where the owner's chain starts on a line that begins with other code, the brace does not move (*A brace moves only where its owner's chain starts on a line that begins with a member*, below).
- The brace moves also on a line the fix does not edit, such as the namespace's brace behind a type the RH5110 fix changes, as a member on that line moves today.
- A brace behind a multi-line comment whose only line break lies inside the comment stays, as on `main`.

### A brace moves only where its owner's chain starts on a line that begins with a member

The declaration that owns a moved brace is a member of the list around it, so the brace is decided by the rule that decides a member: it moves only where the chain of its owner starts on a line that begins with a member, found as *The line begins with a member* finds it, and it takes that line's whitespace. Where the chain starts on a line that begins with other code — the one-line header of the declaration around the owner, the tail of a multi-line comment, or code in front of a namespace — the whitespace is that code's column, a brace written there is one formatting the document moves again and RH5204 reports, and the fix leaves that brace, and the braces behind it, where they stand, as on `main`; a brace in front of it that the rule moved keeps its line. There is one column rule, the member rule's, for the changed member and for each brace.

This replaces two decisions taken earlier in the run. After the first audit, the lead had a brace move only where the line on which its owner starts, read as it stands, begins with a member, and refused every other owner line, a sibling's continuation, a statement or closing brace of a sibling's body, and a sibling's verbatim-string tail included. The second audit showed that a line read as it stands makes the result depend on the order of the single fixes: the fix of a sibling in front of the owner gives the owner a line that begins with it, so a brace fixed after that sibling moved and one fixed before it stayed behind for good (measured for RH5417, RH3202, and RH5113 on the chain shape of the example under *Visible output changes*), which the `Why` of SHARED-FIX-002 and of SHARED-FIX-007 rules out for members. Following the owner's chain gives one result in every order and uses the member rule's column instead of a second rule for the brace. Decided by the lead as a refusal of the class by its cause after the audit: the shape is rare (a type that starts behind other code on its line, and the `} }` shape, with no corpus hit), no user code is damaged, and every result compiles. Examples under *Visible output changes* and *Unchanged*.

### The empty-type fixes follow the rule for the brace

The fixes of RH5412 to RH5416 and RH5418 are on the list, so the containing type's or namespace's closing brace that stays on the converted declaration's line after the conversion — behind the new semicolon, or behind a comment of the gap between the old closing brace and the semicolon — goes to its own line as for every other listed fix. SHARED-EMPTY-006 (*Behind the semicolon*) said only that what stood behind the semicolon stays behind what precedes it on its line, and an existing test expected `class A; /* note */ }`; SHARED-EMPTY-006 now defers to SHARED-FIX-007 for the brace. SHARED-EMPTY-009 still withholds the fix where the removal puts the brace at the start of a line; its reason now says that SHARED-FIX-007 decides only the brace that shares the line. Decided by the lead as a rare shape (no corpus hit, no damage): one rule for every listed fix, without a guard for the empty-type fixes (`sdd/policy.md`, *Special cases do not grow the source*). Examples under *Visible output changes*.

## Alternatives considered

- **Every fix that writes or removes a line break in the member's code separates the member** — rejected: RH5111 on a field declarator or an enum member would then separate the member behind it, although the fix lays out only one declarator or one enum member, which is not the code its diagnostic names (SHARED-FIX-006); it would also change output on `main`.
- **Every fix separates, the spacing fixes included** (the literal reading of the old text) — rejected: a spacing fix lays out no line, and separating would be a second edit nobody asked for; the decision for a rename already rejected the same reading.
- **Only the type's closing brace moves, and a namespace's brace behind it stays** — rejected: the namespace's brace ends its list for the same reason, and leaving it behind gives a shape formatting the result changes again.
- **The list of fixes described by its cause** — the fixes whose diagnostic is about the member declaration and that format it, move a token of it onto another line, or replace it — rejected: the parameter-list fixes (RH5105, RH5106, RH5107, and RH5109) and the modifier fix (RH7105) also move a token of the declaration onto another line, and keep the shared line on `main`; the description would have put them on the separating side.
- **The brace starts in the column of the line on which its list's opening brace stands** — rejected: for a type whose head spans lines and whose opening brace stands on a later line, that is a continuation's column, which RH5204 reports, and it differs from where formatting the document and the RH5404 fix put the brace.
- **The brace moves only where the fix edits the line it stands on** — rejected: the member rule separates a member on such a line today, and a second condition for the brace would split one rule in two.
- **The brace starts in the column of the line where the changed member's chain starts** — rejected: that is a member's column, one level deeper than the brace's own list, where the formatter puts the brace.
- **The owner's line is read as it stands: the brace moves only where the line on which its owner starts begins with a member, in that line's column** — rejected after the second audit: the fix of a sibling in front of the owner rewrites that line, so whether the brace moves depended on the order of the single fixes, and the brace had a second column rule beside the member rule's.
- **The owner's line is read as it stands, and the order dependence is stated as an accepted consequence** — rejected: a brace left behind by one order stays behind for good with no diagnostic left, and the `Why` of SHARED-FIX-002 and SHARED-FIX-007 promises one result in every order for chains that start on a line that begins with a member.
- **The brace takes the whitespace of its owner's line wherever that line stands** — rejected after the first audit: where the owner starts behind other code, that whitespace is the other code's column, and the brace written there is reported by RH5204 and moved again by formatting the document.
- **The empty-type fixes keep the containing brace behind the converted declaration** — rejected: it would need a guard that only these fixes take, a special case of the one rule, and it leaves the shape formatting the result changes again.
- **A member of the list around behind a nested type's moved brace is separated too** — rejected: it belongs to another list than the changed member, and the rule separates only the changed member's own list.
