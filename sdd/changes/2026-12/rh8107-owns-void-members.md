# RH8107 alone judges the `<returns>` elements of a `void` member

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8106-001 (changed), RH8106-002 (changed), RH8106-003 (added) |

## What

RH8106, which requires a `<returns>` element to have text, no longer reports anything on a method, delegate, operator, or conversion operator whose return type is the `void` keyword (RH8106-003). RH8107, which reports a `<returns>` element on such a member, is unchanged and is the only one of the two rules that judges it. A member with any other return type, a pointer to `void` or `Task` included, is reported by RH8106 as before.

## Why

An empty `<returns>` element on a `void` member got two diagnostics on the same span with contradicting advice: RH8106 asked for text, RH8107 asked to remove the element. Adding text left RH8107's diagnostic in place, while removing the element corrected both.

Every `void` member that loses an RH8106 diagnostic keeps an RH8107 diagnostic: both rules read the same documentation comment, and RH8107 reports the first top-level `<returns>` element of it whenever there is one. A project that turns RH8107 off gets no diagnostic for such an element any more.

## Visible output changes

### RH8106 and RH8107 — one empty `<returns>` element on a `void` member

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <returns/>
    public void Run()
    {
    }
}
```

Before: RH8106 and RH8107 both report the element.

```csharp
    /// {|RH8107:{|RH8106:<returns/>|}|}
    public void Run()
```

After: only RH8107 reports it.

```csharp
    /// {|RH8107:<returns/>|}
    public void Run()
```

### RH8106 and RH8107 — several `<returns>` elements on a `void` member

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// First
    /// </summary>
    /// <returns>Nothing</returns>
    /// <returns/>
    public void F()
    {
    }

    /// <summary>
    /// Second
    /// </summary>
    /// <returns></returns>
    /// <returns/>
    public void G()
    {
    }
}
```

Before: RH8107 reports the first element of each member; RH8106 reports each empty one.

```csharp
    /// {|RH8107:<returns>Nothing</returns>|}
    /// {|RH8106:<returns/>|}
    public void F()
```

```csharp
    /// {|RH8107:{|RH8106:<returns></returns>|}|}
    /// {|RH8106:<returns/>|}
    public void G()
```

After: RH8107 reports the first element of each member, and nothing reports the second one until the first is removed; RH8107 then reports it.

```csharp
    /// {|RH8107:<returns>Nothing</returns>|}
    /// <returns/>
    public void F()
```

```csharp
    /// {|RH8107:<returns></returns>|}
    /// <returns/>
    public void G()
```

### Rule page of RH8106

Before: "This rule requires the `<returns>` tag to contain descriptive text on methods, delegates, operators, and conversion operators."

After: "This rule requires the `<returns>` tag to contain descriptive text on methods, delegates, operators, and conversion operators that return a value."

## Decisions

### RH8107 owns `void` members

Maintainer answer of 2026-10-20 (thoenissen/Reihitsu#912, option A of question 1 of thoenissen/Reihitsu#1196): RH8107 owns `void` members, and RH8106 skips them. The question showed a single `<returns/>` element on a `void` method; the answer is about the member, so it covers every kind of declaration both rules check. What happens to several `<returns>` elements on one member is the next decision.

### Only the first of several `<returns>` elements on a `void` member is reported

Maintainer answer, batch 1 (question 1, option A, for thoenissen/Reihitsu#1293): RH8107 reports the first element and stays unchanged (RH8107-005). An empty element after it has no diagnostic until the first is removed; RH8107 then reports it.

The later answer for thoenissen/Reihitsu#1270 (`sdd/changes/2026-11/documentation-rules-reported-elements.md`) chose one RH8106 diagnostic per `<returns>` element without text, so that no element stays unmarked only because of its position. It still holds for RH8106 on every member that returns a value (RH8106-001, RH8106-002). It does not extend to `void` members: RH8106 does not judge them, and RH8107 reports one diagnostic per member.

### The RH8106 page states the scope, not an exception

Maintainer answer, batch 1 (question 2, option A, for thoenissen/Reihitsu#1293): the sentence of the page ends "... that return a value".

### "Returns `void`" is decided by the `void` keyword

RH8106 skips exactly the declarations RH8107 checks: those whose return type is the `void` keyword (RH8107-001, RH8107-002). With any other boundary, a member would be reported by both rules or by neither.

## Alternatives considered

- **RH8107 skips an element without text, and RH8106 keeps it** — rejected: the remaining advice, to add text, would lead to an element that RH8107 then reports.
- **RH8106 skips only the element RH8107 reports, and still reports the other empty ones of a `void` member** — rejected: its advice to add text is wrong for every `<returns>` element of a `void` member.
- **RH8107 reports every `<returns>` element of a `void` member** — rejected by the maintainer's answer (question 1 option B).
- **The RH8106 page adds "Members that return `void` are not checked; RH8107 reports their `<returns>` tag."** — rejected by the maintainer's answer (question 2 option B).
