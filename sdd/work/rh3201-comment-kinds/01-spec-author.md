Role: spec author
Commit: 8059e5d
Verdict: shape question

No spec diff and no change doc yet: the answers to the four questions below decide whether RH3201-002 stays an exception for `//` lines or becomes one for ordinary comments of every kind. The full draft follows the answers.

## Changed requirements

_None yet._ RH3201-001 and RH3201-002 are the ones the answers touch. If any answer differs from today's output, a change doc is required.

## Examples for the tests

_None yet._

## Examples checked

Commands: `scripts/apply-fix.sh RH3201 <dir>` (LF and CRLF, same result in both) and `scripts/compile-fixture.sh <dir>`, on 12 fixtures in one directory outside the repository. All 12 compile; the run ended with 20 fixed, 4 no-diagnostic, 0 of every failure status. Every "Before" below is from that run. The "After" outputs that differ from "Before" are not built and leave the input text unchanged, or, in question 4, remove only the comment.

The 13 `csharp` blocks of the four questions were also run as written, marks removed, with `--diagnostics-only`: all compile, and every "Before" and boundary block reports exactly the marked spans.

## Output questions

In every block, `{|RH3201:…|}` marks a reported comment. Where a comment is reported, the code fix removes it, as it does today.

### 1 · RH3201 · Comments must contain text — an empty comment between `/* */` lines, and an empty `/* */` line

An empty `//` line between two `//` lines is a paragraph break today and is not reported. The question is whether `/* */` comments take part in that.

Input:

```csharp
class C
{
    /* First. */
    //
    // Second.
    int _a;

    /* First. */
    //
    /* Second. */
    int _b;

    // First.
    /* */
    // Second.
    int _c;

    /* First. */
    /* */
    /* Second. */
    int _d;
}
```

Before (`main`): all four empty comments are reported, and the fix removes their lines.

```csharp
class C
{
    /* First. */
    {|RH3201://|}
    // Second.
    int _a;

    /* First. */
    {|RH3201://|}
    /* Second. */
    int _b;

    // First.
    {|RH3201:/* */|}
    // Second.
    int _c;

    /* First. */
    {|RH3201:/* */|}
    /* Second. */
    int _d;
}
```

After, A (recommended): none of the four is reported; the code stays as the input shows it. `//` and `/* */` count alike, both as the empty line and as the lines around it.

After, B: unchanged from today; all four are reported and removed.

After, C: `/* */` lines count as the lines around an empty `//`, but an empty `/* */` is always reported:

```csharp
class C
{
    /* First. */
    //
    // Second.
    int _a;

    /* First. */
    //
    /* Second. */
    int _b;

    // First.
    {|RH3201:/* */|}
    // Second.
    int _c;

    /* First. */
    {|RH3201:/* */|}
    /* Second. */
    int _d;
}
```

The other side of the boundary: under A, B, and C alike, these stay reported as today. The empty comment is not alone on one line, or a line next to it holds code or no comment:

```csharp
class C
{
    // First.
    {|RH3201://|}
    /* Second. */ int _a;

    /* First. */ int _b;
    {|RH3201://|}
    // Second.
    int _c;

    // First.
    {|RH3201:/* */|} // Second.
    // Third.
    int _d;

    // First.
    {|RH3201:/*
    */|}
    // Second.
    int _e;

    // First.
    {|RH3201://|}
    int _f;
}
```

Why A: the empty line separates two paragraphs of a comment whichever delimiters its author uses.

_For the lead, not part of the question:_ RH3201-001, RH3201-002. The issue's text says "reported and removed" (B), its stated reason gives A.

### 2 · RH3201 · Comments must contain text — an empty `//` next to a comment that spans several lines

Only needed when question 1 is answered A or C; under 1B, both stay reported.

Input:

```csharp
class C
{
    /* First,
       continued. */
    //
    // Second.
    int _a;

    // First.
    //
    /* Second,
       continued. */
    int _b;
}
```

Before (`main`): both are reported, and the fix removes their lines.

```csharp
class C
{
    /* First,
       continued. */
    {|RH3201://|}
    // Second.
    int _a;

    // First.
    {|RH3201://|}
    /* Second,
       continued. */
    int _b;
}
```

After, A (recommended): neither is reported; the code stays as the input shows it.

After, B: unchanged from today; both are reported. Only a `/* */` comment that starts and ends on the line next to the empty comment counts.

The other side of the boundary: under A and B alike, a comment that shares its last line with code does not count, and the empty comment is reported as in the boundary block of question 1 (`_b` there).

Why A: a comment that spans several lines is as much a paragraph as one on a single line.

_For the lead, not part of the question:_ RH3201-001, RH3201-002.

### 3 · RH3201 · Comments must contain text — an empty `//` next to a `///` comment that documents nothing

In front of a statement, a `///` comment documents nothing; the compiler discards it.

Input:

```csharp
class C
{
    void M()
    {
        // First.
        //
        /// Second.
        M();

        /// First.
        //
        /// Second.
        M();
    }
}
```

Before (`main`): both are reported, and the fix removes their lines.

```csharp
class C
{
    void M()
    {
        // First.
        {|RH3201://|}
        /// Second.
        M();

        /// First.
        {|RH3201://|}
        /// Second.
        M();
    }
}
```

After, A (recommended): neither is reported; the code stays as the input shows it. A `/** Second. */` that documents nothing then counts as `/* Second. */` does under the answer to question 1.

After, B: unchanged from today; both are reported, and so is an empty `//` next to a `/** */` comment.

The other side of the boundary: under A and B alike, an empty `//` next to a comment that documents a declaration stays reported as today:

```csharp
class C
{
    // First.
    {|RH3201://|}
    /// <summary>Second.</summary>
    int _a;

    // First.
    {|RH3201://|}
    /** <summary>Second.</summary> */
    int _b;
}
```

Why A: a `///` that documents nothing is a remark like any `//` comment, and other comment rules already treat it so.

_For the lead, not part of the question:_ RH3201-001, RH3201-002; the boundary's `///` half is required by RH3201-002 today. SHARED-COMMENT-001 defines when a comment documents a declaration; RH3201 does not list it under `Uses` yet. The issue's text says "reported" (B), its stated reason gives A.

### 4 · RH3201 · Comments must contain text — an empty `//` behind code or behind another comment, between two `//` lines

Input:

```csharp
class C
{
    // First.
    int _a; //
    // Second.
    int _b;

    // Third.
    /* a */ //
    // Fourth.
    int _c;
}
```

Before (`main`): neither is reported.

After, A (recommended): both are reported, and the fix removes them.

```csharp
class C
{
    // First.
    int _a; {|RH3201://|}
    // Second.
    int _b;

    // Third.
    /* a */ {|RH3201://|}
    // Fourth.
    int _c;
}
```

```csharp
class C
{
    // First.
    int _a;
    // Second.
    int _b;

    // Third.
    /* a */
    // Fourth.
    int _c;
}
```

After, B: unchanged from today; neither is reported.

The other side of the boundary: under A and B alike, these stay reported as today, because the lines around them are not both comments or the comment is a `/* */`. The empty `//` alone on its line between two `//` lines stays unreported:

```csharp
class C
{
    int _a; {|RH3201://|}
    int _b;

    // First.
    int _c; {|RH3201://|}
    int _d;

    // First.
    int _e; {|RH3201:/* */|}
    // Second.
    int _f;

    // First.
    //
    // Second.
    int _g;
}
```

Why A: an empty comment behind code separates no paragraphs, and the same comment is already reported everywhere else.

_For the lead, not part of the question:_ RH3201-001, RH3201-002. Neither decides the case: RH3201-001 requires the report only when a neighbouring line does not start with a comment, and RH3201-002 exempts only a comment that stands alone on its line. The issue's text says "not reported" (B), its stated reason gives A.

## Internal choices

- A line between empty comments is judged like any other: in `// First.` / `//` / `//` / `// Second.`, neither empty line is reported today, and that stays. Under 1A, `// First.` / `/* */` / `//` / `// Second.` follows the same way (today the `/* */` is reported). Alternative: ask it separately; not recommended, since 1A's "count alike" gives exactly one output.
- The full draft is meant to reference SHARED-COMMENT-001 for what documents a declaration (question 3A), instead of restating it. Alternative: a definition of its own in RH3201.

## Follow-up candidates

- **RH3201 fix joins a detached `///` comment to the documentation of a member.** Diagnostic and output were run; the compiler's reading is taken from SHARED-COMMENT-001, not run. The diagnostic itself is required by RH3201-002 and is not in question here.

  Input:

  ```csharp
  class C
  {
      /// <summary>Old.</summary>
      //
      /// <summary>New.</summary>
      int _a;
  }
  ```

  Before (`main`): the `//` is reported, and the fix removes its line. `Old.` documented nothing before; it now documents `_a`, which has two summaries:

  ```csharp
  class C
  {
      /// <summary>Old.</summary>
      /// <summary>New.</summary>
      int _a;
  }
  ```

  After, A (recommended): the `//` is reported, no fix offered. After, B: unchanged from today.

  Filter facts: no text is dropped, and the result compiles, but a comment that documented nothing becomes part of the member's documentation. No corpus hit in `src/`; `thoenissen/Scruffy` not searched. Touches SHARED-FIX-003.

## Notes for the lead

- The issue's outputs and reasons contradict each other for all three instances, as the intake check says. The handover follows neither; the outputs are open.
- `src/` holds no empty `/* */` line, no empty `//` line directly next to a line with `/*`, `*/`, or `///`, and no empty `//` behind code, so no option changes a diagnostic there. `thoenissen/Scruffy` was not searched.
- The existing test `EmptyCommentsNextToBlockCommentLinesAreReportedAndRemoved` characterizes 1B without a requirement tag; 1A or 1C changes its expected values.
