Role: skeptic
Commit: e23eaf7
Verdict: output question

Scope: the amendment for 9C alone (`git show 01f8293`). FMT-DOC-020 can stand. The four questions of 08-spec-author.md are all open; three of them need one more case each, one offers an option that existing answers rule out, and one question is missing (question 5). Ask the five below instead of the four of 08; they are written to be posted as they stand.

## Premise

9C is the maintainer's own rule, confirmed on concrete outputs, so there is no premise to check. The shapes are reachable through the CLI (`scripts/format.sh`) and, for question 5, through the RH8307 fix (`scripts/apply-fix.sh`). They are rare: a search of the `///` lines of `src/` and `thoenissen/Scruffy` for an element directly behind another one found six lines, all of them pairs of `<see>` inside a sentence, which 9C does not touch.

## The four questions of 08

| 08 | Open? | Change |
|---|---|---|
| 1 joined element | Yes. "Spans several lines" and "fits on one line" are both true of it, and both options are stable on a second run, so decision 17's reason does not decide it | It shows only the joined element in front. Added: the joined element behind, and the other side of the boundary (an element in block form with one line, which moves under both options) |
| 2 no end tag | Half. `</para><br/>` is resolved: `<br/>` starts right behind an end tag, and 9C's exceptions do not name it (3A: its list of inline elements is complete). Only `<hr/><para>` is open | Option C contradicts 9C and is dropped. Added: that the list is complete, and `<include>` with a wrapped tag |
| 3 inline element in front | Yes. Read word for word, 9C gives B: `<para>` is no inline element, starts right behind an end tag, and spans lines. A rests on reading "inline elements are not affected" as covering the pair | Added: a wrapped inline element in front of a one-line element, an inline element without an end tag in front, and the RH8304 consequence of A |
| 4 indentation | Yes | Stated by the end tag's position it misses an element in front whose **start tag** spans lines: its end tag starts no line, yet the line it stands on is indented differently. The last sentence of FMT-DOC-020's indentation paragraph leaves that case open too. Added |

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Failure classes: FC-002 (the "directly before" and "one of the two" conditions), FC-003 (both sides of each boundary), FC-010 and FC-012 (join and split of one pair), FC-013 (RH8304), FC-027 (nesting, inline parent), FC-030 (the fixes and their neighbours). No matrix of *Matrices for every change* applies: no token is removed, and the white space between two elements holds no C# trivia. The axes of 9C itself:

| Axis | Members | State |
|---|---|---|
| element in front | laid out; joined onto one line; no end tag; inline; inside `<code>` | decided; 1; 2; 3; decided (6A) |
| element behind | the same | decided; 1; decided by 9C; decided (3A); decided (6A) |
| why it spans lines | content; start tag alone; only once laid out (a one-line summary); only as written | decided; decided by 9C's wording; decision 17; 1 |
| between | nothing, spaces; text, XML comment, CDATA; `&#32;` | decided; decided by "nothing but white space"; decision 18 |
| parent | top level; laid-out element; inline element | decided; decided; see *Internal choices* |
| indentation in front | end tag on the start tag's line or indented alike; end tag indented differently; start tag that wraps | decided; 4; 4 |
| surface | formatter; the fix, elements inside the reported one; the fix, lines of the reported element | decided; decided; 5 |

No existing test covers any of these, except `DocumentationElementTagLayoutTests.ElementThatStartsBehindAMovedEndTagStaysOnItsLine`, which changes (08 names it). Beyond the examples of 08 the test implementer needs, whatever the answers are:

- a joined pair is judged only after the join: `<term>Name⏎</term><description>Text.</description>` in both orders. An implementation that splits before it joins gives 1B, one that splits afterwards gives 1A; both are stable, so a stability check does not find a wrong order.
- a pair inside an inline element: `<i><para>First line.⏎Second line.</para><para>Third line.</para></i>`.
- a one-line summary **behind** another element: `<remarks>Text.</remarks><summary>Total</summary>` (the summary spans lines only once laid out).
- three elements of which only the middle one spans lines, in an indented list, under LF and CRLF, with a second pass.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, documentation-comment phase | must change |
| Entry point of the RH8305 and RH8307 fixes | must change for nested elements; the reported element's own lines: question 5 |
| RH8304 analyzer and fix | must stay |
| RH8305, RH8307 analyzers | must stay |
| Rule pages, resources | not involved |

## Refuse option

9C rules out leaving the shape as written. For each question the refusing option is the one with today's output: 1A, 2B, 3A. In question 5, A needs nothing new, while B makes the fix work out where the formatter will put the elements in front, a prediction `sdd/policy.md` does not justify for a rare shape. Declaring a shape unsupported: not an option worth asking, it would delete no special case.

## Output questions

The blocks show the documentation comment alone. "Before" is the output of `scripts/format.sh` or `scripts/apply-fix.sh` on `main`.

**1 · Formatter · an element written on two lines that the formatter joins onto one, next to another element**

Input — the joined element in front, the joined element behind, and, as the neighbour, an element that keeps its three lines:
```csharp
/// <remarks>
/// <term>Name
/// </term><description>Text.</description>
/// <term>Name</term><description>Text.
/// </description>
/// <term>
/// Name
/// </term><description>Text.</description>
/// </remarks>
```

Before (`main`):
```csharp
/// <remarks>
/// <term>Name</term><description>Text.</description>
/// <term>Name</term><description>Text.</description>
/// <term>
/// Name
/// </term><description>Text.</description>
/// </remarks>
```

After, A (recommended) — both elements are on one line in the result, so they stay together:
```csharp
/// <remarks>
/// <term>Name</term><description>Text.</description>
/// <term>Name</term><description>Text.</description>
/// <term>
/// Name
/// </term>
/// <description>Text.</description>
/// </remarks>
```

After, B — one of them was written on two lines, so the second one moves:
```csharp
/// <remarks>
/// <term>Name</term>
/// <description>Text.</description>
/// <term>Name</term>
/// <description>Text.</description>
/// <term>
/// Name
/// </term>
/// <description>Text.</description>
/// </remarks>
```

Why A: the result does not depend on how an element was written that ends up on one line.

**2 · Formatter · an element that spans several lines behind an element without an end tag, such as `<br/>`, `<hr/>`, or `<include/>`**

Input:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para><br/>
/// <hr/><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

Before (`main`): the input unchanged.

After, A (recommended) — an element without an end tag counts like every other element:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para>
/// <br/>
/// <hr/>
/// <para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

After, B — an element behind one stays, because there is no end tag in front of it:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para>
/// <br/>
/// <hr/><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

The question covers every element without an end tag except the inline ones, such as `<see cref="C"/>` (question 3). Under both options, `<br/>` moves as shown, by your rule for elements behind an end tag, and `<hr/><para>Text.</para>` stays on one line. An `<include …/>` whose own tag wraps over two lines spans several lines: an element behind it moves under A and stays under B.

Why A: RH8304 · XML documentation elements must be on separate lines already treats an element without an end tag like every other one.

**3 · Formatter · an element directly behind an inline element, when one of the two spans several lines**

Input:
```csharp
/// <remarks>
/// <b>Note</b><para>First line.
/// Second line.</para>
/// <b>Bold
/// text</b><para>Third line.</para>
/// </remarks>
```

Before (`main`):
```csharp
/// <remarks>
/// <b>Note</b><para>
/// First line.
/// Second line.
/// </para>
/// <b>
/// Bold
/// text
/// </b><para>Third line.</para>
/// </remarks>
```

After, A (recommended) — the inline element counts as text, so the element behind it stays on its line:
```csharp
/// <remarks>
/// <b>Note</b><para>
/// First line.
/// Second line.
/// </para>
/// <b>Bold
/// text</b><para>Third line.</para>
/// </remarks>
```

After, B — the inline element stays as written, but the element behind it moves:
```csharp
/// <remarks>
/// <b>Note</b>
/// <para>
/// First line.
/// Second line.
/// </para>
/// <b>Bold
/// text</b>
/// <para>Third line.</para>
/// </remarks>
```

An inline element without an end tag in front, such as `<see cref="C"/><para>`, follows A in the same way; under B it moves the element behind it only if you choose 2A. The neighbours, the same under both: `</para><b>Note</b>` stays, because an inline element never moves, and `See <para>` stays, because text stands in front. Under A, RH8304 · XML documentation elements must be on separate lines keeps reporting such a pair when it is not nested, such as `<c>x</c><remarks>`, and its fix separates the two.

Why A: an inline element marks words of a sentence, and an element behind words stays on their line.

**4 · Formatter · the indentation of the moved element when the element in front of it ends on a line that is indented differently from its first line**

Input — an end tag that is indented differently, and a start tag that wraps:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item><item>
///     Second line.
///   </item>
/// </list>
/// <remarks>
///   <note
///       type="tip">Text.</note><para>Text.</para>
/// </remarks>
```

Before (`main`): the input unchanged.

After, A (recommended) — as the start tag of the element in front:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item>
///   <item>
///     Second line.
///   </item>
/// </list>
/// <remarks>
///   <note
///       type="tip">Text.</note>
///   <para>Text.</para>
/// </remarks>
```

After, B — as the line on which the element in front ends:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item>
///     <item>
///     Second line.
///   </item>
/// </list>
/// <remarks>
///   <note
///       type="tip">Text.</note>
///       <para>Text.</para>
/// </remarks>
```

Under both, the first `</item>` keeps its place, because its element already has each tag on a line of its own.

Why A: the two start tags stand under each other.

**5 · RH8307 · Content after opening XML tag must be on same line as closing tag — the fix on an element that starts behind another one's end tag**

Input (`<example>` is reported):
```csharp
///   <remarks>
///       First line.
///       Second line.</remarks><example>Third line.
///   Fourth line.</example>
```

Before (`main`), the result of the fix:
```csharp
///   <remarks>
///       First line.
///       Second line.</remarks><example>
/// Third line.
///   Fourth line.
/// </example>
```

After, A (recommended) — the moved lines are indented as the line on which `<example>` stands:
```csharp
///   <remarks>
///       First line.
///       Second line.</remarks><example>
///       Third line.
///   Fourth line.
///       </example>
```

After, B — the moved lines are indented as the formatter indents them, which also puts `</remarks>` and `<example>` on lines of their own:
```csharp
///   <remarks>
///       First line.
///       Second line.</remarks><example>
///   Third line.
///   Fourth line.
///   </example>
```

The neighbours, the same under both: the fix changes nothing in front of `<example>`, and where the line `<example>` stands on is indented like `<remarks>`, A and B are the same. The fix of RH8305 · XML documentation summary must span at least three lines gets the same answer.

Why A: the fix changes only the reported element, so its lines fit the line it stands on.

For the lead, not part of the questions:

- Checked: every block, put into a class, compiles (`scripts/compile-fixture.sh`); every After block of questions 1 to 4 is unchanged by `scripts/format.sh` on this branch (ae57c08, without 9C); 5A is the output of `scripts/apply-fix.sh RH8307` on this branch; 5B is written by hand.
- **Question 5 is new.** The amendment opened it: FMT-PIPE-032 demands "the text the documentation-comment phase gives that element when it formats the comment", which with the new sentence in FMT-DOC-019 is B; the same FMT-PIPE-032 lets the fix move neither the end tag in front nor the element, so the start tag's line is still the one written, which is A and the output of ae57c08 (run, LF and CRLF). 4A names the fixes, but its question showed no element behind another one.
- What A costs: the formatter leaves a laid-out element's end tag alone (FMT-DOC-010), so formatting the result of 5A moves `<example>` to three spaces and leaves `</example>` at seven, while formatting the input directly puts both at three (derived from the spec; no build contains 9C). It loses nothing and raises no diagnostic.
- The same question arises where the end tag in front already has a line of its own that is indented differently (`///       </remarks><example>Third line.`; the fix on this branch indents by that line). Under 5A nothing more is open; under 5B its indentation follows the answer to question 4.
- After the answer to 5, the losing reading must go: under A, the first paragraph of FMT-PIPE-032 needs the exception and FMT-DOC-019 should say what the entry point reads; under B, only the entry point changes.
- Questions 1, 2, and 3 reach the top level too, where RH8304 reports the pairs the formatter keeps.
- Hold back the tests of these cases, as 08 lists, plus a wrapped start tag in front of a moved element, and the RH8305 and RH8307 fixes on an element behind a deeper indented end tag.

## Checked and resolved, not to be asked

- Text behind the moved element stays with its end tag (FMT-DOC-011, unchanged). An XML comment, CDATA section, or processing instruction between the two is not "nothing but white space" (9C).
- An element in block form with one content line moves the element behind it: it spans lines, and 2A keeps it so.
- The fixes do not move the reported element or its neighbour (SHARED-FIX-006, unchanged).
- `<summary>Total</summary><remarks>…` (decision 17) and text between the two (decision 16): I agree. Any other output would change on the second run, or put the end tag under nothing.

## Internal choices

- **A pair nested in an inline element** (`<i><para>…</para><para>…</para></i>`) is separated. 9C says "nested or not", and FMT-DOC-017 already lays out an element inside an inline one. The spec states it nowhere by example, and `00-lead.md` does not record it. Recommendation: record it as following 9C, and add one sentence or example to FMT-DOC-020, because FMT-DOC-017's opening sentence ("its content stays on the lines on which they were written") reads against it.
- **The RH8304 exception is stated by one instance, not by its cause.** SHARED-DIAG-010 and RH8304-001 name only two elements that are each on one line. The formatter also keeps an inline element behind an end tag, and an element behind `&#32;`, and RH8304 reports both (`--diagnostics-only RH8304` on `</summary><c>x</c>` and `</summary>&#32;<remarks>Text.</remarks>`: reported); 3A and 2B would add more. Cause: RH8304 judges every pair of top-level elements, whatever the formatter does with it. Recommendation: say that in both places. No output changes.
- FMT-DOC-020's indentation paragraph names two places of the end tag as decided. Recommendation: after question 4, state one rule and drop the list.

## Issue goals

_N/A_ for this pass.

## Architecture findings

_None._ Question 5 B would introduce one (the fix predicting the formatter's placement of other elements).

## Follow-up candidates

_None_ beyond the RH8304 indentation in 08, which I agree with.
