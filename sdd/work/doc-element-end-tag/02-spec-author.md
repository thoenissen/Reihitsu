Role: spec author
Commit: 6b77fe0
Verdict: spec written

One output question is open (below). Nothing in the spec or the change doc states or hints at its case. Only the tests for an indented nested element depend on it; every other requirement can be tested now.

## Changed requirements

Change doc: `sdd/changes/2026-12/documentation-element-tags-and-inline-elements.md` (`Status: Draft`).

- FMT-DOC-016 — An end tag behind the last content line starts its own line — added (answers 1A, 2A)
- FMT-DOC-017 — Inline elements keep their line breaks — added (answer 3A)
- FMT-DOC-009 — Content that starts on the start-tag line and continues is moved off it — changed: inline elements excluded, the "does not yet decide" sentence removed
- FMT-DOC-010 — Elements already in a canonical shape are left alone — changed: the kept shapes no longer include an end tag behind the last content line; an element without content is named
- FMT-DOC-011 — Rebuilding keeps the content — changed: covers FMT-DOC-016; states that text beside the element's tags stays there (today's behavior)
- FMT-DOC-003, FMT-DOC-004, FMT-DOC-012, FMT-DOC-013, FMT-PIPE-037 — clarified: they name the new requirements beside the old ones
- FMT-PIPE-032 — changed: the element's text follows FMT-DOC-016 and FMT-DOC-017
- RH8307-001, RH8307-002 — changed: a top-level inline element is not reported; the `Why` of RH8307-002 no longer calls an end tag behind the content a complete layout
- RH8307-004 — changed: elements nested in the reported one follow FMT-DOC-016 and FMT-DOC-017

Rule page `documentation/rules/RH8307.md`: left alone. The narrowed report is a corner case, and the page's text stays true for the elements it describes. No resource text changes.

## Examples for the tests

FMT-DOC-010 (the empty `<example>`), FMT-DOC-011 (text beside the tags), FMT-DOC-016, FMT-DOC-017, RH8307-002 (inline element at the top level), RH8307-004 (nested elements). For FMT-PIPE-032 and the fixes: items 4 and 5 of the change doc.

## Examples checked

- All C# blocks of FMT-DOC-009, -010, -011, -016, -017, RH8307-001, -002, -004, and of the change doc: `scripts/compile-fixture.sh` — 54 fixtures, all compile.
- `scripts/format.sh` on `main`: the examples of FMT-DOC-009, -010, -011 give the outputs shown; the *Before* blocks of change-doc items 1 and 2 are its output; the After blocks of FMT-DOC-016 and items 1 are stable, except where they hold a wrapped inline element.
- `scripts/apply-fix.sh` on `main` for RH8305, RH8307, RH5205: the *Before* blocks of items 4 and 5 are their output. `--diagnostics-only RH8307` on the RH8307 examples: as marked, except that the top-level `<b>` of RH8307-002 is still reported, which is the change.
- After outputs: compared with a throwaway build of the two formatter decisions in a separate worktree, since deleted and not committed. Every formatter example and change-doc items 1 and 2 matched and were stable; the fix results of RH8305, RH8307 (nested case), and RH5205 matched. In that build the unchanged RH8307 analyzer still reported the top-level `<b>`, and its fix ended as `no-progress`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names FMT-DOC-016 and FMT-DOC-017, which have no test yet.

## Output questions

**1 · Formatter · indentation of the lines a nested, indented element gains**

Input (the first `<item>` is the shape of the earlier answer; the second is the neighbour, with content beside the start tag):
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.</item>
    ///     <item>First line.
    ///     Second line.</item>
    /// </list>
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
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.</item>
    ///     <item>
    /// First line.
    ///     Second line.
    /// </item>
    /// </list>
    /// </remarks>
    int A;
}
```

After, A (recommended) — a moved end tag and a moved first content line take the indentation of the line the start tag is on:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.
    ///     </item>
    ///     <item>
    ///     First line.
    ///     Second line.
    ///     </item>
    /// </list>
    /// </remarks>
    int A;
}
```

After, B — both start directly behind `/// `, as the second `<item>` does today:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.
    /// </item>
    ///     <item>
    /// First line.
    ///     Second line.
    /// </item>
    /// </list>
    /// </remarks>
    int A;
}
```

After, C — the first `<item>` as in A, the second as today:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.
    ///     </item>
    ///     <item>
    /// First line.
    ///     Second line.
    /// </item>
    /// </list>
    /// </remarks>
    int A;
}
```

An element whose start tag is not indented behind `/// ` looks the same under A, B, and C.

Why A: the end tag stands under its start tag, and the first line keeps its place next to the second.

For the lead, not part of the question:

- Not covered by 1A: its examples hold no indented element, and its reason leaves the indentation open. FMT-DOC-011 states the indentation of content lines, not of the end tag.
- Requirements touched: FMT-DOC-009, FMT-DOC-011, FMT-DOC-016, FMT-PIPE-032, RH8307-004. Under A, the results of the RH8307 and RH8305 fixes change too, where the element is indented behind `/// `. The change doc gets the answer as a further visible change and decision.
- Under A and C, text in front of the start tag does not count: the end tag takes the indentation of that line.
- A's output is stable on `main` (`scripts/format.sh`) and compiles. B's is the output of the throwaway build. Files that `main` already formatted keep their unindented end tags under every option, because that shape is canonical.
- One existing test pins B's shape for content beside the start tag: `ReihitsuFormatterDocumentationElementTests.EverythingOutsideTheElementStaysAsWritten` (FMT-PIPE-032), whose `///   <summary>Total` gets its content and end tag directly behind `/// `. A would change its expected value. No spec example shows the shape.
- Occurrence: no line in `src/` holds an indented block element in a `///` comment; Scruffy was not searched for this.

## Internal choices

- A name with a prefix, such as `x:b`, is not in the list of 3A and is laid out as today. Alternative: compare the local name only. Reason: the list is complete, 3A keeps today's layout for everything else, and SHARED-DOC-017 and RH8205-004 already treat a prefixed name as another name.
- Text behind a moved end tag stays beside it (`/// </note> and more.`), and text in front of the start tag stays as well. Alternative: move the text to a line of its own. Reason: the non-goal "does not reflow prose", FMT-PIPE-032, and today's output for content beside the start tag. Shown in change-doc item 1.
- An empty first content line of an element rebuilt under FMT-DOC-016 is dropped, as FMT-DOC-011 demands for every rebuilt element. Shown in change-doc item 1.
- An element whose start tag spans lines and whose content begins beside the end of that tag becomes the full block form when FMT-DOC-016 applies. Alternative: move only the end tag. Reason: the rebuild has one block form (FMT-DOC-009).
- "The last content" counts by the line on which it ends, so a wrapped nested or inline element at the end counts.
- The end-tag and the inline decision are two requirements, because they have different reasons.

## Follow-up candidates

- **RH8307 is silent on an end tag behind the last content line**, which the formatter now moves (P11: the rule's own gap or a new rule). Input: `/// <remarks>`, `/// Remarks</remarks>`. Today: not reported (RH8307-002). Readings: stay silent (recommended), or report. Damages no user code; no corpus hit in `src/` or `thoenissen/Scruffy` (scan in 01-spec-author.md).
- **Content beside the end of a start tag that spans lines.** Input: `/// <param`, `/// name="y">Only line.`, `/// </param>`. Today: left unchanged by the formatter, although the same element with a one-line start tag is joined. Readings: `/// name="y">Only line.</param>` (recommended), or unchanged. Requirement: FMT-DOC-009, whose "line of its start tag" does not say which line of the tag counts. Damages no user code; no corpus file is known to hold it (not searched), so rare.

For the lead: `squad/deferred/rh8307-misaligned-element-predicate-copy.md` records that the analyzer and the formatter each hold a copy of the predicate this run changes.
