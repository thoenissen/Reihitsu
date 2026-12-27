# RH8401 reports every `///` comment that documents nothing

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8401-002, RH8401-006 (changed), RH8401-007 (added), RH8401-004, RH8401-008 (clarified; RH8401-008 is a new requirement that applies SHARED-FIX-003) |
| Depends on | [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md) |

## What

RH8401 reports a `///` comment that documents no declaration, as the compiler reads it (SHARED-COMMENT-001), also when the comment holds XML. This holds in every position, on a line of its own and behind code, and in every documentation mode. The code fix writes `//` and keeps the text, XML included.

A `///` comment that documents a declaration is decided as before: it is reported when it holds no XML. A `/** */` comment is never reported.

The fix is withheld for a remark between two documentation comments of one declaration, because a `//` comment there would detach the first of them.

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

### 3. No fix for a remark between two documentation comments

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

### 4. The rule page names the comments that document nothing

The description of RH8401 gains this paragraph, the section on fixing it says to move a comment that was meant as documentation above its declaration, and the example gains a comment with XML:

> A `///` comment is a regular comment when it contains no XML. It is one as well, even if it contains XML, when it stands where it documents nothing, such as inside a method body, in front of a local function, or between an attribute and the declaration.

## Decisions

### Maintainer answers

1. RH8401 reports a `///` comment that documents nothing also when it holds XML, on a line of its own in a method body and behind code. The fix writes `//` and keeps the text, XML included.
2. The same holds, with the fix offered, where the comment looks like misplaced documentation: in front of a local function, behind an attribute list, and detached from the declaration's documentation by a remark. These three stand for every position where the compiler reads no documentation. One rule for every position is simpler, and no text is lost.
3. A `/** */` comment that documents nothing stays unreported, with or without XML: the rule is about single-line comments and slashes.

The sentence "RH8401 is unchanged" in the change doc this one depends on described the scope of that change; it did not decide this rule.

### The withheld fix belongs to this change

The fix for a remark between two documentation comments detached the first one before. With this change, RH8401 would report the detached documentation next, and a second application would turn it into an ordinary comment. The shape is rare, and the check reads only which comments document the declaration and which of them the rule reports.

## Alternatives considered

- **Leave a comment with XML that documents nothing unreported.** Rejected by answer 1: it is an ordinary comment like one without XML.
- **Report misplaced documentation without a fix, or not at all.** Rejected by answer 2: the author would have to know which positions the compiler reads, and the fix loses no text.
- **Report a `/** */` comment and write `/* */`.** Rejected by answer 3: the rule's subject is the three slashes.
- **Move the remark above the documentation instead of withholding the fix.** Rejected: where the remark belongs is the author's decision, and the shape is rare.
