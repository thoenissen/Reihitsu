Role: spec author
Commit: 396d936a (specs and code as on `main`, `09564af0`)
Verdict: shape question

No change doc or spec is written yet. The answers below decide whether the inline elements (FMT-DOC-017), the `<code>` elements (FMT-DOC-018), RH8307, and the default XML namespace are part of the change.

## Why this is asked although a decision exists

The issue is `agent-filed`. The question the maintainer answered (thoenissen/Reihitsu#1310 Q1) showed only `<summary>`: `<Summary>Text</Summary>` is left alone, and `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` are not a summary. The issue extends that to every place the formatter recognizes a tag by name. There are exactly three: `summary`, the inline elements, and `code`. For the last two, the effect is reversed. A summary that is no longer recognized is left alone; an inline element or a `<code>` that is no longer recognized gets laid out, so the formatter starts to rewrite text it keeps today. No maintainer answer shows that output. For `<Code>`, an accepted decision points the other way: RH8205 treats the content of `<c>` and `<code>` in any casing as a sample shown as written.

## Changed requirements

_None yet._ Expected, depending on the answers: FMT-DOC-008, FMT-DOC-017, FMT-DOC-018, RH8305-001, RH8305-002, RH8307-002, and the examples of FMT-DOC-017.

## Examples for the tests

_None yet._

## Examples checked

- Every input below: `scripts/compile-fixture.sh` compiles it. *Before* is the output of `scripts/format.sh`, and `--check` finds it stable.
- *After, A* of every question: `scripts/format.sh` on the same input with each affected name replaced by an unknown name of the same length, stable under `--check`, then the names put back by hand. The kept outputs (B of 1, 2, and 4) are today's output.
- *After, B* of question 3 is the input unchanged; it was not run, because no code gives it today.
- Diagnostics: `scripts/apply-fix.sh --diagnostics-only` for RH8305 and RH8307 on the inputs, and for RH8307 also on the inputs with replaced names.
- Corpus: no such tag in `src/` or `thoenissen/Scruffy` (searched for the affected names in another casing, prefixed names, and `xmlns`).

## Output questions

**1 · Formatter · an inline tag in another casing, such as `<B>` or `<SEE/>`**

Input:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <B>bold
    /// still bold</B> and more.
    /// <para>First line.
    /// Second line.</para><SEE cref="C"/>
    /// </remarks>
    /// <EM>Top
    /// level</EM>
    int A;
}
```

Before (`main`): only `<para>` is laid out; `<B>`, `<SEE/>`, and `<EM>` keep their lines.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <B>bold
    /// still bold</B> and more.
    /// <para>
    /// First line.
    /// Second line.
    /// </para><SEE cref="C"/>
    /// </remarks>
    /// <EM>Top
    /// level</EM>
    int A;
}
```

After, A (recommended): the tags are unknown elements and are laid out like every other unknown element.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <B>
    /// bold
    /// still bold
    /// </B> and more.
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <SEE cref="C"/>
    /// </remarks>
    /// <EM>
    /// Top
    /// level
    /// </EM>
    int A;
}
```

RH8307 · Content after opening XML tag must be on same line as closing tag: `<EM>Top⏎level</EM>`, at the top level of the comment, is then reported as well. Today it is not.

After, B: the same as *Before*; RH8307 does not report it.

The list is complete: `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u` in any other casing. In lower case they keep their lines under both options, and on one line without a multi-line element in front of them they stay as written under both.

Why A: it follows your decision that the formatter reads tags case-sensitively, and only line breaks in running text change. The cost: when the formatter runs before the RH8205 fix, the tags stay on lines of their own after the fix has written `<b>`.

**2 · Formatter · elements inside `<Code>` in another casing**

Input:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <Code>
    /// <Grid><Text>Hello
    /// world</Text></Grid>
    /// </Code>
    int A;
}
```

Before (`main`): the input unchanged.

After, A: `<Code>` is an unknown element, so what stands inside it is laid out.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <Code>
    /// <Grid>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// </Grid>
    /// </Code>
    int A;
}
```

After, B (recommended): the input unchanged; a `code` element in any casing keeps its sample.

Both sides: inside `<code>`, the sample stays as written under both options; inside `<x:code xmlns:x="urn:x">`, elements are laid out today and stay so under both.

Why B: the line breaks of a sample are its content, and correcting the tag with RH8205 afterwards would not bring them back; RH8205 already treats the content of `<Code>` as a sample.

**3 · Formatter · a wrongly cased summary that is written on several lines**

`<Summary>Text</Summary>` on one line stays as written, as you decided. The question is whether "left untouched" also holds for the shapes the formatter lays out for every element.

Input:

```csharp
class C
{
    /// <Summary>Only line.
    /// </Summary>
    int A;

    /// <Summary>First line.
    /// Second line.</Summary>
    int B;
}
```

Before (`main`):

```csharp
class C
{
    /// <Summary>
    /// Only line.
    /// </Summary>
    int A;

    /// <Summary>
    /// First line.
    /// Second line.
    /// </Summary>
    int B;
}
```

After, A (recommended): laid out like every other element, such as `<remarks>`.

```csharp
class C
{
    /// <Summary>Only line.</Summary>
    int A;

    /// <Summary>
    /// First line.
    /// Second line.
    /// </Summary>
    int B;
}
```

After, B: the input unchanged. RH8307 · Content after opening XML tag must be on same line as closing tag, which reports both today, no longer reports them.

Why A: `<Summary>` is then treated like every other tag the formatter does not know, and once RH8205 has corrected the tag, the formatter writes the summary on three lines.

**4 · Formatter · inline and `<code>` elements in a default XML namespace**

`<summary xmlns="urn:x">Text</summary>` is not a summary, as you decided, so it stays on one line. The question is whether the namespace counts in the same way for the other tags the formatter knows.

Input:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="urn:x">
    /// Text <b>bold
    /// still bold</b>
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Before (`main`): the input unchanged.

After, A (recommended): in the namespace, `<b>` and `<code>` are unknown elements.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="urn:x">
    /// Text <b>
    /// bold
    /// still bold
    /// </b>
    /// <code>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// </code>
    /// </remarks>
    int A;
}
```

RH8307 · Content after opening XML tag must be on same line as closing tag: an inline element in a default namespace at the top level, such as `<b xmlns="urn:x">Bold⏎text</b>`, is then reported as well.

After, B: the input unchanged; the namespace counts for `<summary>` only.

Both sides: `<x:b xmlns:x="urn:x">` and the content of `<x:code xmlns:x="urn:x">` are laid out today and stay so under both options; without `xmlns`, or with an empty one, `<b>` and `<code>` keep their lines under both.

Why A: one rule for every tag, the one that already holds for a prefix and that RH8205 uses.

### Requirements the questions touch (not part of the questions)

| Question | Requirements |
|---|---|
| 1 | FMT-DOC-017 (its `<EM>` example pins B), FMT-DOC-020, RH8307-001, RH8307-002 |
| 2 | FMT-DOC-018, SHARED-DIAG-010 |
| 3 | FMT-DOC-008, FMT-DOC-009, FMT-DOC-016, RH8307-001, RH8307-002, RH8307-004 |
| 4 | FMT-DOC-017, FMT-DOC-018, RH8307-002; RH8205-003 states the namespace test |

## Internal choices

- RH8305 is part of this change. It reports `<x:summary xmlns:x="urn:x">Text</x:summary>` and `<summary xmlns="urn:x">Text</summary>` today, and its fix writes the formatter's layout. Once the formatter keeps both on one line, the fix would change nothing and the diagnostic would stay for good (SHARED-DIAG-010). The maintainer decided the result, "not reported", in thoenissen/Reihitsu#1310 Q1; it is tracked on the open thoenissen/Reihitsu#1091. Alternative: leave it to that issue, which would ship a fix without effect until then. That issue should learn that its RH8305 part is done here.
- `<x:summary>` and `<summary xmlns="urn:x">` stay as written on one line, and are laid out like every other element when they span lines. The issue leaves the statement to the squad; it follows from "not a summary".
- One change doc covers the formatter, RH8305, and RH8307.
- The `<auto-generated` header check is no documentation tag and stays case-insensitive (FMT-PIPE-006).

## Follow-up candidates

_None._ The analyzer rules that still match a documentation tag in any casing are covered by thoenissen/Reihitsu#1091, which is open.
