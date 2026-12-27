# RH8401 reports every `///` comment that documents nothing

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8401-002, RH8401-006 (changed), RH8401-007, RH8401-008, RH8401-009 (added), RH8401-004 (clarified) |
| Depends on | [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md) |

## What

RH8401 reports a `///` comment that documents no declaration, as the compiler reads it (SHARED-COMMENT-001), also when the comment holds XML. This holds in every position, on a line of its own and behind code, and in every documentation mode. The code fix writes `//` and keeps the text, XML included.

A `///` comment that documents a declaration is decided as before: it is reported when it holds no XML. A `/** */` comment is never reported.

The fix is withheld when the reported comment documents a declaration and a `/** */` comment, or a `///` comment with XML, stands in front of it at the same declaration. A `//` comment in its place can detach that earlier comment from the declaration, or attach it again when it was detached.

The fix is also withheld next to a conditional directive (`#if`, `#elif`, `#else`, `#endif`), with no code between the two, when the reported comment holds XML or documents a declaration. The comment, or an earlier one that it detaches, can be the documentation of a declaration in another build.

## Why

A comment that documents nothing is an ordinary comment for the formatter and for the other rules. RH8401 is the rule that asks for two slashes on an ordinary comment, yet one element in the text kept it silent, so `/// Call it <c>twice</c>` in a method body stayed as something that looks like documentation and is none.

## Visible output changes

*Before* is the output on `main`, *After* the output of this change.

### 1. A comment with XML in a method body and behind code

Before, RH8401 reports nothing here. After:

```csharp
class C
{
    void M()
    {
        {|RH8401:///|} Call it <c>twice</c>
        M();
        int b = 0; {|RH8401:///|} <c>x</c> behind code
        b++;
    }
}
```

The fix gives:

```csharp
class C
{
    void M()
    {
        // Call it <c>twice</c>
        M();
        int b = 0; // <c>x</c> behind code
        b++;
    }
}
```

### 2. A comment with XML that looks like misplaced documentation

Before, RH8401 reports nothing here. After:

```csharp
using System;

class C
{
    [Obsolete]
    {|RH8401:///|} <summary>Behind the attribute list</summary>
    void M()
    {
        {|RH8401:///|} <summary>Local</summary>
        void L()
        {
        }

        L();
    }

    {|RH8401:///|} <summary>Old</summary>
    // Reworded
    /// <summary>New</summary>
    void N()
    {
    }
}
```

The fix gives:

```csharp
using System;

class C
{
    [Obsolete]
    // <summary>Behind the attribute list</summary>
    void M()
    {
        // <summary>Local</summary>
        void L()
        {
        }

        L();
    }

    // <summary>Old</summary>
    // Reworded
    /// <summary>New</summary>
    void N()
    {
    }
}
```

The same holds in every other position where the compiler reads no documentation, such as in front of an accessor, a parameter, or a namespace.

### 3. No fix where it would detach documentation

Input, reported before and after:

```csharp
class C
{
    /// <summary>First</summary>

    {|RH8401:///|} Remark

    /// <remarks>Second</remarks>
    int A;
}
```

Before, the fix gives the code below, in which the compiler ignores the summary:

```csharp
class C
{
    /// <summary>First</summary>

    // Remark

    /// <remarks>Second</remarks>
    int A;
}
```

After, no fix is offered. SHARED-FIX-003 always demanded this, so it is a bug fix.

### 4. No fix where it would attach an old comment again

Input, reported before and after:

```csharp
class C
{
    /** <summary>Old</summary> */
    // Reworded
    {|RH8401:///|} New
    int A;
}
```

Before, the fix gives the code below, in which the old summary documents `A` again:

```csharp
class C
{
    /** <summary>Old</summary> */
    // Reworded
    // New
    int A;
}
```

After, no fix is offered. SHARED-FIX-003 always demanded this too. The same holds when a preprocessor directive stands in place of `// Reworded`, and when several remarks follow it, whose fixes together attach the old comment.

When the old comment is a `///` comment, it is reported now (entry 2), and only its own fix is offered at first. Before, only `New` is reported in the input below, and its fix attaches the old summary:

```csharp
class C
{
    /// <summary>Old</summary>
    // Reworded
    {|RH8401:///|} New
    int A;
}
```

```csharp
class C
{
    /// <summary>Old</summary>
    // Reworded
    // New
    int A;
}
```

After, both comments are reported, and the first fix gives:

```csharp
class C
{
    // <summary>Old</summary>
    // Reworded
    {|RH8401:///|} New
    int A;
}
```

The fix for `New` is offered then.

### 5. No fix for a remark that is the last comment behind documentation

Input, reported before and after:

```csharp
class C
{
    /// <summary>First</summary>

    {|RH8401:///|} Remark
    int A;

    /// <summary>First</summary>

    {|RH8401:///|} One

    {|RH8401:///|} Two
    int B;
}
```

Before, the fix gives this code, in which the documentation stays intact:

```csharp
class C
{
    /// <summary>First</summary>

    // Remark
    int A;

    /// <summary>First</summary>

    // One

    // Two
    int B;
}
```

After, no fix is offered. This gives up a safe result for a rare shape, so that one check covers entries 3 to 5 (`sdd/policy.md`, *Code-fix coverage*).

### 6. No fix next to a conditional directive

A comment with XML that documents nothing in the analyzed build can document a declaration in another one. Before, RH8401 reports nothing in this input. After, without `X` defined, it is reported, and no fix is offered:

```csharp
using System;

class C
{
    {|RH8401:///|} <summary>Documents A when X is defined</summary>
#if !X
    /// <remarks>Documents A when X is not defined</remarks>
#endif
    int A;

#if !X
    [Obsolete]
#endif
    {|RH8401:///|} <summary>Documents M when X is defined</summary>
    void M()
    {
    }
}
```

A remark that documents a declaration is reported before and after:

```csharp
class C
{
#if X
    /** <summary>Old</summary> */
#endif
    {|RH8401:///|} Remark
    int A;
}
```

Before, the fix gives the code below, in which the old summary documents `A` again when `X` is defined:

```csharp
class C
{
#if X
    /** <summary>Old</summary> */
#endif
    // Remark
    int A;
}
```

After, no fix is offered. SHARED-DIAG-008, SHARED-FIX-003, and SHARED-FIX-009 demand this. No condition is evaluated and no excluded code is read, so the fix is withheld for such a remark next to any conditional directive, also where the result would be harmless; the shape is rare (`sdd/policy.md`, *Code-fix coverage*).

A remark that documents nothing, such as one in a method body, keeps its fix:

```csharp
class C
{
    void M()
    {
#if X
        M();
#endif
        {|RH8401:///|} Call it again
        M();
    }
}
```

Before and after, the fix gives:

```csharp
class C
{
    void M()
    {
#if X
        M();
#endif
        // Call it again
        M();
    }
}
```

### 7. The rule page names the comments that document nothing

The description of RH8401 gains this paragraph, the section on fixing it says to move a comment that was meant as documentation above its declaration, and the example gains a comment with XML:

> A `///` comment is a regular comment when it contains no XML. It is one as well, even if it contains XML, when it stands where it documents nothing, such as inside a method body, in front of a local function, or between an attribute and the declaration.

## Decisions

### Maintainer answers

1. RH8401 reports a `///` comment that documents nothing also when it holds XML, on a line of its own in a method body and behind code. The fix writes `//` and keeps the text, XML included.
2. The same holds, with the fix offered, where the comment looks like misplaced documentation: in front of a local function, behind an attribute list, and detached from the declaration's documentation by a remark. These three stand for every position where the compiler reads no documentation. One rule for every position is simpler, and no text is lost.
3. A `/** */` comment that documents nothing stays unreported, with or without XML: the rule is about single-line comments and slashes.

The sentence "RH8401 is unchanged" in the change doc this one depends on described the scope of that change; it did not decide this rule.

### The withheld fix belongs to this change

The fix takes one comment out of the documentation comments in front of a declaration and puts an ordinary comment there. That could already detach documentation, or attach a comment that was detached, before this change. With this change, RH8401 would report detached documentation next, and a second application would turn it into an ordinary comment.

### One check for both directions

The fix is withheld for every reported comment that documents a declaration and has a `/** */` comment, or a `///` comment with XML, in front of it. The check asks neither whether the earlier comment documents the declaration nor what follows the reported one. Its answer therefore does not change when another remark is fixed, and a single fix and Fix All agree. The safe results it gives up (entry 5) are rare: none of 3677 files in `src/`, `tests/`, and `thoenissen/Scruffy` holds two documentation comments in front of one declaration.

### One check for every conditional directive

The report follows the analyzed build (SHARED-DIAG-008), but the fix writes `//` in every build. The fix is withheld by the place of the directive alone: it stands in the leading trivia of the token that the reported comment belongs to. This covers a branch in front of the comment and one behind it, whatever the branch holds.

## Alternatives considered

- **Leave a comment with XML that documents nothing unreported.** Rejected by answer 1: it is an ordinary comment like one without XML.
- **Report misplaced documentation without a fix, or not at all.** Rejected by answer 2: the author would have to know which positions the compiler reads, and the fix loses no text.
- **Report a `/** */` comment and write `/* */`.** Rejected by answer 3: the rule's subject is the three slashes.
- **Move the remark above the documentation instead of withholding the fix.** Rejected: where the remark belongs is the author's decision, and the shape is rare.
- **Withhold the fix only where the documentation really changes.** Rejected: it needs a second condition over all comments in front of the declaration, because two fixes that are each harmless can attach an old comment together, and the shape is rare.
- **Withhold the fix only for a remark between two documentation comments.** Rejected: the fix would still attach a detached comment again, which SHARED-FIX-003 forbids.
- **Do not report a comment with XML next to a conditional directive.** Rejected: a rule judges the code of the analyzed build, and an excluded branch does not keep a construct from being reported (SHARED-DIAG-008).
- **Withhold the fix next to a conditional directive only where another build reads the comment as documentation.** Rejected: that means working out the other build, which no fix does (SHARED-FIX-009).
- **Withhold the fix for every remark next to a conditional directive.** Rejected: a remark without XML next to an `#if` in a method body would lose its fix.
