Role: skeptic
Commit: 1b6a329
Verdict: output question

The change itself holds (proceed). Three outputs that the draft decides, or extends to, are not covered by an answer; they belong in the batch with question 1 of 02-spec-author.md.

## Premise

Real, and reached by whole-document formatting and the CLI, by the RH8305 and RH8307 fixes, and by every fix that formats a node holding a `///` comment.

- End tag: `DocCommentElementNormalizer.NeedsLineAlignmentNormalization` looks at the first content only; `RequiresNormalization` adds the end tag only for a `<summary>` whose tags are less than two lines apart. `scripts/format.sh` leaves `/// <remarks>` / `/// First.` / `/// Second.</remarks>` unchanged.
- Inline elements: `RequiresNormalization` never reads the name, except `summary`. `scripts/format.sh` turns `/// <B>Bold` / `/// text</B>` into the block form.
- No regression is claimed. FMT-DOC-010 kept the first shape and FMT-DOC-009 left the second undecided, so the lane (behavior change) is right and the issue's label "bug" is not.
- Severity: low. 01-spec-author.md found no hit in `src/` and `thoenissen/Scruffy`. I did not repeat the Scruffy scan (no access from here).

## Mechanism and candidates

_N/A._ (behavior change). Dispatch: every `XmlElementSyntax` of a `SingleLineDocumentationCommentTrivia` (`BuildOutermostReplacements`). The possible last content is every `XmlNodeSyntax`: `XmlTextSyntax`, `XmlElementSyntax`, `XmlEmptyElementSyntax`, `XmlCDataSectionSyntax`, `XmlCommentSyntax`, `XmlProcessingInstructionSyntax`.

The shapes are spanned by three axes: the first content is on the line where the start tag ends, or below; the last content is on the end tag's line, or above; the start tag is on one line, or spans lines. All cells with a one-line start tag are decided by the draft. The open cells are those where the start tag spans lines and the content starts beside its end (question 1).

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-007, FC-010, FC-013, FC-015, FC-017, FC-027, FC-031. The matrix *Parents of the handled node* applies. *Both sides of a removed token*, *Trivia in a gap*, and *Documentation-comment ownership* do not: the edit replaces text inside one comment, and no token of the code moves. *Cost on the analyzer path*: the RH8307 change is a name check per top-level element, so no cell is needed; one rebuild round per nesting level (at most 16) exists today.

Candidate inputs beyond the spec examples; "none" means no existing test was found:

| # | Input (inside `/// `) | Expected under the draft | Pinned by |
|---|---|---|---|
| 1 | last content a CDATA section: `<code>` / `<![CDATA[` / `if (x)` / `    M();` / `]]></code>` | `</code>` on its own line, CDATA text and indentation unchanged | none |
| 2 | last content an XML comment that spans lines (`Text <!-- a` / `b --></remarks>`), a processing instruction (`<?pi a` / `b?></returns>`), an empty element that spans lines (`See <see` / `cref="C"/></value>`) | the end tag on its own line | none |
| 3 | `<list>` with `<item><description>First` / `Second</description></item>`, and `<item><term>A</term>` / `<description>B</description></item>` | every end tag on its own line; the indentation depends on question 1 of 02-spec-author.md | none for the output; RH8307 silence: `VerifyElementsNestedTwoLevelsDeepDoNotProduceDiagnostics` |
| 4 | a nested element that is joined inside an inline one: `<remarks><i><note>A` / `</note></i></remarks>` | `<remarks>` / `<i><note>A</note></i>` / `</remarks>`, stable on the second pass | none |
| 5 | `<remarks><b>Bold` / `</b></remarks>` | `<remarks>` / `<b>Bold` / `</b>` / `</remarks>`; RH8307 still reports the `<remarks>` | none |
| 6 | two elements on one line: `Second.</remarks><param name="x">A` / `B</param>` | `</remarks><param name="x">` on one line, each other part on its own | none |
| 7 | white space between the last content and the end tag, and an end tag alone but indented behind `/// ` (`///   </remarks>`) | the first is rebuilt, the second is canonical and unchanged | none |
| 8 | end tag behind the content, in a comment behind code that documents nothing, and in one holding an element without its own end tag | unchanged | `StrandedDocumentationCommentTextTests`, `DocumentationCommentWithoutOwnEndTagTests` (nearest shapes) |
| 9 | tab as separator: `///<tab><note>` / `///<tab>First.` / `///<tab>Second.</note>`, and `///  <tab><note>` | separators normalized. Under option A of question 1 in 02-spec-author.md, the first tab is the separator and not indentation, so the first element's end tag has none | none |
| 10 | top-level `<B>Bold` / `text</B>` and `<x:b xmlns:x="urn:x">Bold` / `text</x:b>` for RH8307 | the first silent, the second reported and fixed; today `--diagnostics-only RH8307` reports both | none |
| 11 | 1 to 6 under CRLF | the same, stable | none |

Existing tests whose premise the change removes:

- `DocCommentElementNormalizerTests.BuildReplacementDoesNotDuplicateLeadingSentenceText` rebuilds a `<c>`, which no caller does any more. Its point (text in front of the start tag is not repeated) needs an element that is not inline.
- `ReihitsuFormatterDocumentationElementTests.EverythingOutsideTheElementStaysAsWritten`, only under A of question 1 in 02-spec-author.md, as stated there.

Not a failing member: the outputs under the draft and under option A of the indentation question raise no RH8301, RH8304, RH8307, or RH8308 (`--diagnostics-only` on hand-written outputs, LF and CRLF, no diagnostic).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `DocCommentElementNormalizer` | must change |
| `DocumentationCommentFormattingPhase` (rounds, read-back), `UsingDirectiveOrderingPhase` (calls the same text normalization) | must stay; output follows |
| RH8307 analyzer | must change (inline name at the top level) |
| RH8307 and RH8305 fixes, Fix All | code must stay; output follows through FMT-PIPE-032 |
| RH8305 analyzer, RH8301, RH8304, RH8308 | must stay |
| `Reihitsu.Core` | the inline decision belongs here (*Architecture findings*) |
| Rule page RH8307, resources, CLI, Playground code | must stay |

## Refuse option

- Leaving both shapes as written costs nothing and the class is rare, but the answers 1A, 2A, and 3A rule it out.
- For the shapes of question 1 below, leaving them as written is C there; for question 2, it is A there. Each costs one condition, and neither needs a new mechanism.
- Declaring a shape unsupported: not an option worth asking. It would delete no special case, and `sdd/policy.md` does not declare such a shape.
- Existing helper: `DocumentationCommentUtilities` in `Reihitsu.Core` has none that decides inline elements. The tag list in the RH8205 analyzer answers another question (the known names).

## Output questions

All blocks compile (`scripts/compile-fixture.sh`). "Before" is the output of `scripts/format.sh` on `main`. Every After block is stable on `main`, except question 2 A. No question depends on the indentation question: no element here is indented behind `/// `.

**1 · shape · Formatter · content beside the end of a start tag that spans lines**

Input:
```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">First line.
    /// Second line.</param>
    /// <param
    /// name="b">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.
    /// </param>
    void M(int a, int b, int c)
    {
    }
}
```

Before (`main`): the input unchanged.

After, A (recommended) — the same as for a start tag on one line:
```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.</param>
    void M(int a, int b, int c)
    {
    }
}
```

After, B — only `a`, whose end tag stands behind the content, is laid out:
```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.
    /// </param>
    void M(int a, int b, int c)
    {
    }
}
```

After, C — only the end tag of `a` moves:
```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.
    /// </param>
    void M(int a, int b, int c)
    {
    }
}
```

Under all three, `name="c">Only line.</param>` with its end tag on the same line stays as written, and RH8307 · Content after opening XML tag must be on same line as closing tag stays silent on all of them, as today.

Why A: an element gets the same shape whether or not its start tag wraps.

For the lead: the draft is B (FMT-DOC-016, last example), taken as an internal choice in 02-spec-author.md and accepted in decision 2, and `b` and `c` are its second follow-up candidate. The choice changes visible output. The answers 1A and 2A show only start tags on one line, and the reason of 1A (the start tag already has a line of its own) does not hold for `a`. B moves the content of `a` and keeps that of `b`, which differ only in the end tag.

**2 · Formatter · an element inside a `<code>` sample**

Input:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>Hello
    /// world</Text>
    /// <Text>Hello
    /// </Text></code>
    /// </example>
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
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// <Text>Hello</Text></code>
    /// </example>
    int A;
}
```

After, A (recommended) — everything inside `<code>` stays as written; the tags of `<code>` itself are laid out:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>Hello
    /// world</Text>
    /// <Text>Hello
    /// </Text>
    /// </code>
    /// </example>
    int A;
}
```

After, B — an element inside `<code>` is laid out like every other element:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// <Text>Hello</Text>
    /// </code>
    /// </example>
    int A;
}
```

Why A: the lines inside `<code>` are the sample itself, so a line break added there changes what the documentation shows.

For the lead: the wording of 1A (nested ones included) and 3A (unknown ones included) gives B, but none of their inputs holds a `<code>`, and the run newly rewrites the first `<Text>`. Under A, two outputs of today's formatter go back to the input. A sample inside CDATA or with escaped `&lt;` holds no elements and is the same under both. No `<code>` in `src/` holds such an element; Scruffy was not searched. The class under A by its cause: every element with a `<code>` element around it, at any depth.

**3 · Formatter · an empty first line of an element whose end tag moves**

Input (`B` is the neighbour, whose end tag already has its own line):
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

Before (`main`): the input unchanged.

After, A (recommended) — the empty line of `A` goes, that of `B` stays:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// First line.
    /// Second line.
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

After, B — both keep it, and only the end tag moves; `A` becomes the same as `B` in the input.

Why A: every other element the formatter lays out loses its empty first line as well.

For the lead: the draft is A (FMT-DOC-011 extended to FMT-DOC-016; change-doc item 1). The unchanged FMT-DOC-011 covers only FMT-DOC-008 and FMT-DOC-009, and the reason of answer 2A (only the end tag is out of place) points to B.

**Question 1 of 02-spec-author.md (indentation)** stands. I agree with A. Two additions:

- Neighbour, two start tags on one indented line: `///   <item><description>First line.` / `///   Second line.</description></item>`. Under A, `<item>`, `<description>`, both lines, `</description>`, and `</item>` each stand on their own line with the same three spaces behind `///`. That output is stable on `main` and raises no RH8301.
- For a start tag that spans lines, "the line the start tag is on" has to be the line on which it starts, which the reason of A (the end tag stands under its start tag) gives.

**Checked and resolved, not to be asked:** text beside a moved end tag (`</note> and more.`) — the unchanged second paragraph of FMT-PIPE-032 keeps it on that tag's line; a name with a prefix, and an inline name in another casing — 3A's complete list, and today's comparison for `summary`.

## Internal choices

- **"The line of its start tag" is undefined where the start tag spans lines.** FMT-DOC-009 and RH8307-001 use it, FMT-DOC-016 says "ends on an earlier line", and the list of kept shapes in FMT-DOC-010 leaves out exactly the shapes in which the start tag spans lines. Recommendation: after the answer to question 1, state FMT-DOC-009, -010, and -016 by the line on which the start tag **ends**, and RH8307-001 by the line on which it **starts**, as the analyzer reads it.
- FMT-DOC-012 names FMT-DOC-017 among the requirements that do not apply; FMT-DOC-003, -004, and -013 do not. Either is correct, since FMT-DOC-017 only forbids. Recommendation: treat it the same way in all four.
- RH8305's fix result changes for nested elements (change-doc item 4), but RH8305.md names neither FMT-DOC-016 nor FMT-DOC-017. It holds through FMT-PIPE-032. Recommendation: add both to its fix requirement and `Uses`, as RH8307-004 does.
- The eleven names are a list, but the maintainer's complete one (3A), so no cause replaces it.

## Issue goals

- Goal 1, "whenever content ends on the end-tag line, whatever its length": taken literally it covers an element on one line. The draft excludes it; right, and no visible change against today.
- Goal 2 names the elements to rebuild and leaves unknown ones as written. 3A replaced it by a list of inline names. Already answered; state it in the PR.
- "Squad lane: bug fix" is stale; see *Premise*.

## Architecture findings

**The analyzer and the formatter would each own the inline decision.** RH8307 (`ViolatesRule`) and `DocCommentElementNormalizer` (`NeedsLineAlignmentNormalization`) already hold copies of one predicate and of both `TryGetFirstMeaningfulContentPosition` overloads (register entry `rh8307-misaligned-element-predicate-copy`). The change adds a second shared decision, the eleven names and their comparison. If the two sides disagree on a name, RH8307 reports an element its fix cannot change. Input that shows it: top-level `<B>Bold` / `text</B>`; the spec author's throwaway build, which changed only the formatter, ended the RH8307 fix of a top-level `<b>` as `no-progress`. Both projects already use `DocumentationCommentUtilities` in `Reihitsu.Core`. The run changes both holders of the registered copy, so that cleanup qualifies as an adjacent fix.

## Follow-up candidates

- **RH8307 is silent on content beside the end of a start tag that spans lines** (`/// <param` / `/// name="b">First line.` / `/// Second line.` / `/// </param>`; `--diagnostics-only RH8307`: no diagnostic). It matters only if question 1 is answered A or B: the formatter then does more than the rule (P11, the rule's own gap). Damages no user code; no corpus hit in `src/`, Scruffy not searched.
- The spec author's second candidate (content beside the end of such a start tag, formatter) is question 1 above and is no longer a follow-up.
- I agree with the spec author's first candidate (RH8307 silent on an end tag behind the last content line).
