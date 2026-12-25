Role: spec author
Commit: 3c332b4
Verdict: shape question

No spec or change doc is written yet; the answers to the three questions below decide the shape of the changes to FMT-DOC-009, FMT-DOC-010, and FMT-DOC-011. The decisions in thoenissen/Reihitsu#915 (Q2, Q3), which the issue cites, carry the agent footer and are treated as proposals.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Questions 1 to 3, inputs and every After block except question 3's diagnostic lines: `scripts/compile-fixture.sh` — all compile.
- Questions 1 to 3, inputs: `scripts/format.sh` on a copy — the Before blocks are its output.
- Questions 1 and 2, After A: `scripts/format.sh` on `main` leaves them unchanged, so both shapes are stable today. Question 2 B's element has the shape of `B` in the same example, also unchanged. Question 3's After blocks are the intended output, written by hand: `main` rewrites their inline elements.
- RH8307 on a top-level `<b>Bold` / `text</b>`: `scripts/apply-fix.sh RH8307` — reported and fixed today, into the block form.

## Output questions

**1 · Formatter · documentation element whose end tag stands behind its last content line**

Input:
```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.</summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.</para>
    /// </remarks>
    int A;
}
```

Before (`main`): the input unchanged.

After, A (recommended) — for every laid-out element, nested ones included, whatever its length:
```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int A;
}
```

After, B: the input unchanged, as today.

Why A: the start tag already gets a line of its own in this shape, and a two-line summary already gets its end tag moved.

**2 · Formatter · the same shape with only one content line, in an element other than `<summary>`**

Input (`A` is the case; `B` is the neighbour on the other side):
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Only line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.
    /// </remarks>
    int B;
}
```

Before (`main`): `A` unchanged; `B` becomes `/// <remarks>Only line.</remarks>`, which stays so under both options.

After, A (recommended) — the end tag moves down:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Only line.
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.</remarks>
    int B;
}
```

After, B — the element is joined, as `B` is:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.</remarks>
    int B;
}
```

Why A: the author already put the content on a line of its own, so only the end tag is out of place.

**3 · Formatter · which elements keep their wrap inside running text**

Input:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <c>a
    /// </c>
    /// <note>First line.
    /// Second line.</note>
    /// </remarks>
    int A;
}
```

Before (`main`):
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>
    /// bold
    /// still bold
    /// </b> and <see cref="C">
    /// the
    /// type
    /// </see>.
    /// <c>a</c>
    /// <note>
    /// First line.
    /// Second line.
    /// </note>
    /// </remarks>
    int A;
}
```

After, A (recommended) — the inline elements stay as written, wherever they stand on the line. The list is complete: `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, `u`. Every other element is laid out, also `seealso` and an unknown one such as `<note>`:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <c>a
    /// </c>
    /// <note>
    /// First line.
    /// Second line.
    /// </note>
    /// </remarks>
    int A;
}
```

After, B — only the block elements are laid out. The list is complete: `code`, `description`, `example`, `exception`, `item`, `list`, `listheader`, `para`, `param`, `permission`, `remarks`, `returns`, `seealso`, `summary`, `term`, `typeparam`, `value`. Every other element stays as written, also an unknown one such as `<note>`:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <c>a
    /// </c>
    /// <note>First line.
    /// Second line.</note>
    /// </remarks>
    int A;
}
```

Under both options, RH8307 · Content after opening XML tag must be on same line as closing tag changes with it: an element that stays as written is no longer reported when it stands outside every other element.
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <b>Bold
    /// text</b>
    int A;
}
```
Before (`main`): `<b>Bold` … `text</b>` is reported, and the fix puts both tags on lines of their own. After, A and B: not reported. An unknown element such as `<note>` in the same place is still reported under A and no longer reported under B.

Why A: it changes only elements that belong to a sentence and keeps today's layout for everything else.

For the lead, not part of the question:

- Requirements touched: question 1 FMT-DOC-010; question 2 FMT-DOC-009 and FMT-DOC-010; question 3 FMT-DOC-009 (its sentence that inline elements are undecided), FMT-DOC-011, RH8307-001, RH8307-002, RH8307-004.
- RH8307's change in question 3 follows from SHARED-DIAG-010, which is unchanged: the rule must not report a shape the formatter keeps, and its fix would change nothing. B also narrows RH8307-001 for unknown elements, which it covers today; A does not.
- Option A's list: the inline elements the issue names, plus `a`, `em`, `strong`, `tt`, and `u`. Those five names occur in the string table of the SDK 11.0.101's `Microsoft.CodeAnalysis.Features.dll`; what the IDE does with them was not checked.
- Occurrence: a text scan of the `///` comments, nested elements included, in this repository's `src/` and `thoenissen/Scruffy` found neither an element whose content ends on the end tag's later line nor a wrapped inline element, so nothing in the corpus is reformatted. `src/` is kept formatted, so it could not hold a wrapped inline element today; it could hold an end tag behind the content. `tests/` holds five of the first shape (a `<remarks>` and four `<summary>`), all in analyzer tests.
- The issue's own expected outputs are 1A and, for the elements it names, both options of 3. It does not show case 2; its text ("the end tag on its own line, whatever its length") reads as 2A.

## Internal choices

The draft will be written on these unless the lead decides otherwise:

- An element is judged by its name, not by its position in the line, as the issue does; the name is compared case-insensitively, as FMT-DOC-008 does for `summary`.
- The end side applies when the last content that is not white space is on the end tag's line and the start tag ends on an earlier line. An element whose start tag itself spans lines and whose content and end tag all follow on the line where it ends therefore stays as it is today.
- A block element nested in an inline one is still judged by its own name.
- RH8307 is not widened to the end-tag side (RH8307-002 states that shape as not reported); the formatter may do more than the rules (P11). The `Why` of RH8307-002, which calls that shape a complete layout, is corrected.
- Code-fix results that change with the formatter: RH8305 and RH8307, for a wrapped inline element inside the element they lay out (question 3) and for a nested element of the shapes in questions 1 and 2. The change doc will list them.

## Follow-up candidates

_None._
