Role: spec author
Commit: 63b8d568
Verdict: shape question

No spec, change doc, or rule page is written yet; the four questions below decide which file the requirements go into and what they cover.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- The inputs of questions 1 to 4: `scripts/compile-fixture.sh` compiles all four; `scripts/apply-fix.sh --diagnostics-only RH8307` on `main` reports only the `<remarks>` of `B` in question 1 (LF; the other three `no-diagnostic`); `scripts/format.sh` gave the formatter layouts quoted below.
- Diagnostics and fix results of rules that do not exist yet were run on a throwaway copy of the tree outside the repository, in which the RH8307 analyzer also judged nested elements, without inline elements and without elements inside `<code>`. The existing fix was not changed. 21 further fixtures were run under LF and CRLF: every one of the 16 reported fixtures was fixed completely, and the result equalled the formatter's in all 16. A nested element directly behind another one is the known exception, listed below. Nothing of that copy is committed.
- The same copy on this repository's `src/` and `tests/` (2659 files) and `thoenissen/Scruffy` (1062 files): 0 diagnostics. Both are already laid out by the formatter, so this says that neither gets new warnings, not that the shape is rare elsewhere.

## Output questions

Questions 2 to 4 write `RH8310`; it stands for the new rule under 1A and for RH8307 under 1B.

**1 · New rule RH8310, or RH8307 · Content after opening XML tag must be on same line as closing tag — nested elements**

Input:
```csharp
class C
{
    /// <remarks>
    /// <para>First
    /// second</para>
    /// </remarks>
    int A;

    /// <remarks>Text
    /// <para>First
    /// second</para>
    /// </remarks>
    int B;
}
```

Before (`main`): `<para>` is not reported; the `<remarks>` of `B` is reported by RH8307.

After, A (recommended) — a new rule RH8310, `Content after opening tag of nested XML element must be on same line as closing tag`, warning, on by default, with a code fix and Fix All; RH8307 is unchanged:
```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}
    /// </remarks>
    int A;

    /// {|RH8307:<remarks>Text
    /// {|RH8310:<para>First
    /// second</para>|}
    /// </remarks>|}
    int B;
}
```

After, B — RH8307 also checks nested elements; no new rule, and nested elements cannot be turned off on their own:
```csharp
class C
{
    /// <remarks>
    /// {|RH8307:<para>First
    /// second</para>|}
    /// </remarks>
    int A;

    /// {|RH8307:<remarks>Text
    /// {|RH8307:<para>First
    /// second</para>|}
    /// </remarks>|}
    int B;
}
```

The fixes give the same result under A and B:
```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second
    /// </para>
    /// </remarks>
    int A;

    /// <remarks>
    /// Text
    /// <para>
    /// First
    /// second
    /// </para>
    /// </remarks>
    int B;
}
```

Why A: you limited RH8307 to top-level elements in an earlier answer, and B would undo that; a rule of its own can be turned off by itself.

**2 · RH8310 (new) — which nested elements are checked**

Input:
```csharp
class C
{
    /// <remarks>
    /// <para>First
    /// second</para>
    /// <list type="bullet">
    /// <item>First
    /// second</item>
    /// </list>
    /// <code>if (x)
    ///     M();</code>
    /// <note>First
    /// second</note>
    /// <example>First
    /// second</example>
    /// See <seealso cref="C">the
    /// type</seealso> for more.
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Before (`main`): nothing is reported.

After, A (recommended) — every nested element except the inline elements and everything inside `<code>`, which is exactly what the formatter lays out. The list of inline elements is the existing, complete one: `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, `u`:
```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}
    /// <list type="bullet">
    /// {|RH8310:<item>First
    /// second</item>|}
    /// </list>
    /// {|RH8310:<code>if (x)
    ///     M();</code>|}
    /// {|RH8310:<note>First
    /// second</note>|}
    /// {|RH8310:<example>First
    /// second</example>|}
    /// See {|RH8310:<seealso cref="C">the
    /// type</seealso>|} for more.
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

After, B — only the block elements `para`, `list`, `listheader`, `item`, `term`, `description`, and `code`, outside `<code>`. This list is complete:
```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}
    /// <list type="bullet">
    /// {|RH8310:<item>First
    /// second</item>|}
    /// </list>
    /// {|RH8310:<code>if (x)
    ///     M();</code>|}
    /// <note>First
    /// second</note>
    /// <example>First
    /// second</example>
    /// See <seealso cref="C">the
    /// type</seealso> for more.
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Under both, the fix lays each reported element out like the `<para>` in question 1, for example:
```csharp
    /// See <seealso cref="C">
    /// the
    /// type
    /// </seealso> for more.
```

Why A: the rule then reports the same elements as RH8307 does at the top level, and no second list of names has to be kept.

**3 · RH8310 (new) — a reported element inside another reported one**

Input:
```csharp
class C
{
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>First
    /// second</description></item>
    /// </list>
    /// </remarks>
    int A;
}
```

Before (`main`): nothing is reported.

After, A (recommended) — each element is judged on its own, so there are two diagnostics:
```csharp
    /// {|RH8310:<item>{|RH8310:<description>First
    /// second</description>|}</item>|}
```

After, B — only the outermost one is reported, so there is one diagnostic; in question 1, the `<para>` of `B` is then not reported beside its reported `<remarks>`:
```csharp
    /// {|RH8310:<item><description>First
    /// second</description></item>|}
```

Under both, the fix on `<item>`, and Fix All, give:
```csharp
    /// <item>
    /// <description>
    /// First
    /// second
    /// </description>
    /// </item>
```

Under A, the fix on `<description>` alone leaves `<item>` reported:
```csharp
    /// {|RH8310:<item><description>
    /// First
    /// second
    /// </description></item>|}
```

The neighbour, two reported elements that do not contain each other, is the same under both: each is reported.

Why A: each element has the wrong shape by itself, and turning off or fixing the outer one must not hide or reveal the inner one.

**4 · RH8310 (new) — the neighbouring shapes that RH8307 leaves alone at the top level**

Input:
```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second</para>
    /// <note
    /// type="tip">First
    /// second</note>
    /// </remarks>
    int A;
}
```

Before (`main`): nothing is reported.

After, A (recommended): nothing is reported, as RH8307 does for the same shapes at the top level.

After, B — an end tag behind the last content line, and content beside the end of a start tag that spans lines, are reported as well:
```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>
    /// First
    /// second</para>|}
    /// {|RH8310:<note
    /// type="tip">First
    /// second</note>|}
    /// </remarks>
    int A;
}
```

and the fixes give:
```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second
    /// </para>
    /// <note
    /// type="tip">
    /// First
    /// second
    /// </note>
    /// </remarks>
    int A;
}
```

Why A: a nested element would otherwise be judged more strictly than a top-level one.

### Not asked, because a recorded decision settles it

- **Inline elements** (`<b>`, `<c>`, `<see>`, …) are not reported. The issue calls this undecided for the formatter; it has been decided since (FMT-DOC-017), and SHARED-DIAG-010 forbids reporting a shape the formatter keeps. The same holds for elements inside `<code>` (FMT-DOC-018), `/** */` comments (FMT-DOC-012), comments with an element without an end tag of its own (FMT-DOC-013), and comments that document nothing (FMT-DOC-003).
- **A non-inline element inside an inline one**, such as `<i>Text <para>First⏎second</para></i>`, is judged on its own under 2A and 2B, as the formatter judges it (FMT-DOC-017).
- **One content line** beside the start tag, with the end tag below it, is reported and joined: `<para>Only line.⏎</para>` becomes `<para>Only line.</para>` (FMT-DOC-009). A nested `<summary>` gets three lines instead (FMT-DOC-008).
- **A comment that starts behind code** is reported without a fix, as RH8307-005 states: `int A; /// <remarks>⏎/// <para>First⏎/// second</para>⏎/// </remarks>` gave `no-fix-offered`.
- **The fix changes only the reported element** (SHARED-FIX-006, FMT-PIPE-032). Two reported elements directly behind each other therefore stay so after Fix All, `</para><para>`, as RH8307 does at the top level; the formatter then separates them (FMT-DOC-020).

## Internal choices

- Under 1A, the ID is RH8310, the next free one of the range; RH8307's requirements stay, and its non-goal and Why point to the new rule. Under 1B, RH8307-001 and RH8307-002 change.
- Under 1A, the new spec references the fix behavior that RH8307 states (RH8307-004, RH8307-005) instead of restating it. The alternative, moving both to a new shared spec, is weighed when the draft is written.
- A change doc is required under every answer: diagnostics are added.

## Follow-up candidates

_None._
