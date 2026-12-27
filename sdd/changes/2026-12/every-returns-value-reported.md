# RH8107 and RH8202 report every element, and each fix removes its own

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8107-001 (changed), RH8107-003 (changed), RH8107-005 (changed), RH8107-007 (examples and scope extended), RH8202-001 (changed), RH8202-002 (changed), RH8202-003 (changed), RH8202-004 (examples and scope extended), SHARED-DOC-018 (extended) |
| Depends on | [RH8107 alone judges the `<returns>` elements of a `void` member](rh8107-owns-void-members.md) |

## What

RH8107 reports a `<returns>` element on a `void` member, and RH8202 a `<value>` element on any declaration. Both rules marked one element per documentation comment, however many it holds.

- **Each element gets a diagnostic of its own** (RH8107-001, RH8107-005, RH8202-001, RH8202-002), wherever it stands in the comment. This reverses the decision *Only the first of several `<returns>` elements on a `void` member is reported* of [RH8107 alone judges the `<returns>` elements of a `void` member](rh8107-owns-void-members.md). The other decisions of that change stay: RH8107 owns `void` members, and RH8106 reports none of their `<returns>` elements.
- **A nested element is reported next to a top-level one** (RH8107-003, RH8202-001), also when it lies inside another element of the same kind. An element inside `<code>` or `<example>` is sample text and stays unreported.
- **The RH8202 fix removes only the element its diagnostic marks** (RH8202-003, SHARED-DOC-018), as the RH8107 fix does.
- **Fix All of either rule removes every element whose fix is offered, in one application** (RH8107-006, SHARED-DOC-018). For RH8107 it removed one per comment.

What the two rules report on a comment that holds one such element, and what the fix makes of it, does not change.

## Why

Every one of these elements has to be removed, so an unmarked one is hidden from the user only because of where it stands, which SHARED-DIAG-006 rules out. RH8106 and RH8306 already report each element ([Documentation rules: which elements and parts are reported](../2026-11/documentation-rules-reported-elements.md)). On a `void` member, an empty `<returns>` element behind another one had no diagnostic at all since RH8106 leaves such members to RH8107.

The RH8202 fix removed every `<value>` element because one diagnostic stood for all of them. With one diagnostic per element, it would delete text that other diagnostics mark.

## Visible output changes

In every block, the marked spans are what the two rules report.

### 1. RH8107 — several `<returns>` elements

Before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>A</returns>|}
    /// <returns/>
    public void Run()
    {
    }
}
```

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>A</returns>|}
    /// {|RH8107:<returns/>|}
    public void Run()
    {
    }
}
```

The fix of each diagnostic removes its element, as before. Change 6 shows Fix All.

### 2. RH8202 — several `<value>` elements, and the fix

Before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8202:<value>A</value>|}
    /// <value>B</value>
    public void Run()
    {
    }
}
```

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8202:<value>A</value>|}
    /// {|RH8202:<value>B</value>|}
    public void Run()
    {
    }
}
```

The fix of the first diagnostic, before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }
}
```

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8202:<value>B</value>|}
    public void Run()
    {
    }
}
```

Fix All gives, before and after, the comment without any `<value>` element when each stands on lines of its own, as here. Change 5 shows elements that share a line.

### 3. RH8107 and RH8202 — a nested element next to a top-level one

Before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>Top</returns>|}
    /// <remarks><returns>Nested</returns></remarks>
    /// <example><code><returns>Sample</returns></code></example>
    public void Run()
    {
    }

    /// <summary>
    /// Gets the size
    /// </summary>
    /// {|RH8202:<value>Outer <value>Inner</value></value>|}
    public int Size { get; }
}
```

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>Top</returns>|}
    /// <remarks>{|RH8107:<returns>Nested</returns>|}</remarks>
    /// <example><code><returns>Sample</returns></code></example>
    public void Run()
    {
    }

    /// <summary>
    /// Gets the size
    /// </summary>
    /// {|RH8202:<value>Outer {|RH8202:<value>Inner</value>|}</value>|}
    public int Size { get; }
}
```

Both rules treat both shapes alike. Several nested elements without a top-level one, of which only the first was reported, are each reported too. The fix of an outer element removes the inner one with it.

### 4. RH8107 and RH8202 — an element inside one without an end tag

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <returns>First
    /// <returns>Second</returns>
    public void Run()
    {
    }
}
```

The compiler reads the second element as a part of the first, which has no end tag.

Before: one diagnostic, from the first `<returns>` to the end of the comment, and no code fix is offered.

After: that diagnostic without a fix, and a second one on `<returns>Second</returns>`, whose fix gives

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <returns>First
    public void Run()
    {
    }
}
```

RH8202 does the same for `<value>`. Fix All of either rule gives this text too, where it changed nothing before.

### 5. RH8202 — Fix All on elements that share a line

Input, without marks (which elements are reported changes as in change 2):

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <value>A</value> <value>B</value>
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// <value>A</value><value>B</value>
    public void Stop()
    {
    }
}
```

The line of `Run` has a space between the elements, the line of `Stop` has none.

One application of Fix All, before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8202:<value>B</value>|}
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// 
    public void Stop()
    {
    }
}
```

The second element of `Run` was left, and `Stop` kept an empty documentation line, `///` with a space behind it.

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    public void Stop()
    {
    }
}
```

The same holds for every line that holds nothing but reported elements, also when one of them starts on an earlier line or ends on a later one. A line that holds other content keeps it.

### 6. RH8107 — Fix All on several `<returns>` elements

Input, without marks (which elements are reported changes as in changes 1 and 3):

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <returns>A</returns>
    /// <returns>B</returns>
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// <returns>A</returns> <returns>B</returns>
    public void Stop()
    {
    }

    /// <summary>
    /// Pauses
    /// </summary>
    /// <returns>A</returns>
    /// <remarks>See <returns>B</returns></remarks>
    public void Pause()
    {
    }
}
```

One application of Fix All, before:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>B</returns>|}
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// {|RH8107:<returns>B</returns>|}
    public void Stop()
    {
    }

    /// <summary>
    /// Pauses
    /// </summary>
    /// <remarks>See {|RH8107:<returns>B</returns>|}</remarks>
    public void Pause()
    {
    }
}
```

Only the first element of each comment had a diagnostic, so Fix All removed that one and left the other, which then was reported.

After:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    public void Stop()
    {
    }

    /// <summary>
    /// Pauses
    /// </summary>
    /// <remarks>See</remarks>
    public void Pause()
    {
    }
}
```

## Decisions

### RH8107 reports each `<returns>` element of a `void` member

Maintainer answer, batch 1 (question 1, option A, for thoenissen/Reihitsu#1709). It reverses the answer given for thoenissen/Reihitsu#1293, which kept one diagnostic per member. Change 6 follows from it: each element has a diagnostic, and Fix All gives the result SHARED-FIX-002 already requires, that of the single fixes applied one after another.

### RH8202 reports each `<value>` element

Maintainer answer, batch 1 (question 2, option A, for thoenissen/Reihitsu#1709).

### Nested elements are reported next to top-level ones

Maintainer answer, batch 1 (question 3, option A, for thoenissen/Reihitsu#1709), for both rules: outside `<code>` and `<example>`, and including an element inside another one of the same kind. Change 4 follows from it: the inner element is one of the same kind inside another, it has an end tag of its own, and so nothing withholds its fix (SHARED-DOC-017).

### The RH8202 fix removes only its own element

Maintainer answer, batch 1 (question 4, option A, for thoenissen/Reihitsu#1709); Fix All removes all of them. Change 5 follows from it: Fix All removes all of them also when they share a line, with the result SHARED-FIX-002 already requires, that of the single fixes applied one after another.

### What several fixes in one comment give is stated once

SHARED-DOC-018 holds it for both rules, since their fixes remove an element in the same way. It adds no result of its own: SHARED-FIX-002 already requires Fix All to give the result of the single fixes applied one after another, and the examples show it for elements that share a line or lie inside each other.

### The rule pages stay as they are

They forbid the tag and say to remove it, which holds for each element as before.

## Alternatives considered

- **RH8107 keeps one diagnostic per member** — rejected by the maintainer's answer (question 1 option B).
- **RH8202 keeps one diagnostic per declaration** — rejected by the maintainer's answer (question 2 option B).
- **Only top-level elements are reported when the comment has one** — rejected by the maintainer's answer (question 3 option B).
- **Each RH8202 fix removes every `<value>` element of the comment** — rejected by the maintainer's answer (question 4 option B).
