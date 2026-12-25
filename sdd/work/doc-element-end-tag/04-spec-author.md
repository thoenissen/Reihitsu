Role: spec author
Commit: f08ed34
Verdict: spec written

The change doc is `Accepted`: every visible output change it lists has the maintainer's answer. One further output question is open (below); it blocks no test but the one for its own case. This handover replaces 02-spec-author.md.

## Changed requirements

Change doc: `sdd/changes/2026-12/documentation-element-tags-and-inline-elements.md`.

- FMT-DOC-016 — An end tag behind the last content line starts its own line — added (1A, 2A)
- FMT-DOC-017 — Inline elements keep their line breaks — added (3A)
- FMT-DOC-018 — Elements inside `<code>` stay as written — added (6A)
- FMT-DOC-019 — Moved lines take the indentation of the start tag's line — added (4A)
- FMT-DOC-008 — A summary spans at least three lines — changed: counted from the line on which the start tag ends (5A); not inside `<code>` (6A)
- FMT-DOC-009 — Content that starts on the start-tag line and continues is moved off it — changed: judged by the line on which the start tag ends (5A); inline elements and elements inside `<code>` excluded
- FMT-DOC-010 — Elements already in a canonical shape are left alone — changed: the end tag behind the last content line is no longer canonical; shapes stated by the line on which the start tag ends; an empty first line and a differently indented end tag stay in an element that is not rebuilt
- FMT-DOC-011 — Rebuilding keeps the content — changed: covers FMT-DOC-016, with the empty first line (7A); text beside the tags stays there
- FMT-DOC-003, -004, -012, -013 — clarified: all four name FMT-DOC-016 to FMT-DOC-019 alike (decision 4)
- FMT-PIPE-032 — changed: the element's text follows FMT-DOC-016 to FMT-DOC-019; example with an indented summary
- FMT-PIPE-037 — clarified: names FMT-DOC-016
- RH8305-004 — changed: names FMT-DOC-016 to FMT-DOC-019 (decision 4); example with an indented summary and a wrapped inline element
- RH8307-001 — changed: "the line on which its start tag starts" (decision 4); a top-level inline element is not reported
- RH8307-002 — changed: a top-level inline element is not reported; states that content beside the end of a start tag that spans lines is not reported (today's behavior, 5A)
- RH8307-004 — changed: nested elements and indentation follow FMT-DOC-016 to FMT-DOC-019

Rule pages RH8305 and RH8307 and all resource texts: left alone. The narrowed report is a corner case, and the pages stay true for what they describe.

## Examples for the tests

| Requirement | Examples |
|---|---|
| FMT-DOC-008 | the summary whose start tag spans lines (new) |
| FMT-DOC-009 | `a`, `b`, `c` with a start tag that spans lines (new) |
| FMT-DOC-010 | the empty `<example>` |
| FMT-DOC-011 | the empty first line, both sides (new); text beside the tags |
| FMT-DOC-016 | all four pairs |
| FMT-DOC-017 | all three: inside a rebuilt element, at the top level, and the other side (`note`, `para` in `i`, `x:b`, `seealso`) |
| FMT-DOC-018 | both pairs |
| FMT-DOC-019 | all three pairs |
| FMT-PIPE-032 | the indented summary (new) |
| RH8305-004 | the indented summary and the wrapped inline element (new) |
| RH8307-002 | content beside the end of a start tag that spans lines (new); the inline element at the top level |
| RH8307-004 | nested elements; indented elements and an element inside `<code>` (new) |

For fixes that format code: change-doc item 9 (RH5205).

Existing tests:

- `ReihitsuFormatterDocumentationElementTests.EverythingOutsideTheElementStaysAsWritten` asserts the output before 4A. Its summary lines become `///   <summary>`, `///   Total`, `/// sum`, `///   </summary>`, as in the new FMT-PIPE-032 example. It was the only failure in the throwaway build (next section).
- `DocCommentElementNormalizerTests.BuildReplacementDoesNotDuplicateLeadingSentenceText` rebuilds a `<c>`, which no caller does any more (03-skeptic.md). It still passed.

The breaking inputs 1 to 11 of 03-skeptic.md stay valid. For 3 and 9, FMT-DOC-019 now gives the indentation; the first tab in 9 is the separator, not indentation.

## Examples checked

- Every C# block of FMT-DOC-008, -009, -010, -011, -016 to -019, FMT-PIPE-032, RH8305-004, RH8307-001, -002, -004, and the change doc: `scripts/compile-fixture.sh`, 106 fixtures, all compile.
- *Before* blocks of the formatter items (1 to 6) of the change doc: the output of `scripts/format.sh` on `main`. Those of item 8 that are new: the output of `scripts/apply-fix.sh` on `main`. The others of items 7 to 9 are unchanged from 02-spec-author.md and were checked there.
- *After* blocks: a throwaway build of the formatter decisions in a separate worktree, deleted and not committed. Every FMT-DOC example and change-doc items 1 to 6 match and are stable on a second pass. The results of RH8305 and RH8307 on the examples of FMT-PIPE-032, RH8305-004, and RH8307-004 match, under LF and CRLF.
- `--diagnostics-only RH8307` on `main`: the RH8307 examples are as marked, except the top-level `<b>` of RH8307-002, still reported, which is the change. In the throwaway build, which left the analyzer alone, the fix of that `<b>` ended as `no-progress`.
- Tests in the throwaway build: formatter tests with `Documentation` or `DocComment` in the name, 2218 passed, 1 failed (named above); RH8305 and RH8307, 116 passed.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names FMT-DOC-016 to FMT-DOC-019, which have no test yet.

## Output questions

**1 · Formatter · empty lines at the edge of a `<code>` sample whose tags are laid out**

Input:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();</code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>if (x)
    ///     M();
    ///
    /// </code>
    int B;
}
```

Before (`main`):
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();</code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    int B;
}
```

After, A (recommended) — both empty lines go:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    int B;
}
```

After, B — both empty lines stay, as part of the sample:
```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();
    /// </code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    /// if (x)
    ///     M();
    ///
    /// </code>
    int B;
}
```

Under both, a `<code>` that already has each tag on a line of its own keeps its empty lines.

Why A: every other element that is laid out loses such a line, and `<code>` loses it today when its content starts beside the start tag.

For the lead, not part of the question:

- Two answers of this run give different outputs: 7A drops the empty first line of an element whose end tag moves; 6A keeps everything inside `<code>` as written. The example of 6A holds no empty line, that of 7A no `<code>`.
- Requirements touched: FMT-DOC-011, FMT-DOC-018. The general sentence of FMT-DOC-011 (on `main` already for FMT-DOC-009) gives A. FMT-DOC-018 is written about the elements inside `<code>`, so neither it nor the change doc shows the case. Under A, only an example is added. Under B, FMT-DOC-011 gets an exception, and the change doc a further visible change, because `B` of the input changes against `main`; `<code>M();` with an empty line and then `</code>` would then become the block form instead of being joined.
- Tests to hold back until the answer: a `<code>` with an empty line next to one of its tags. Nothing else depends on it.
- Occurrence: not searched.

## Internal choices

Cases that follow an answered pattern, for the lead to record:

- The end tag of a rebuilt element is indented under its start tag also when it already had a line of its own (third `<item>` of FMT-DOC-019). Reason of 4A: the end tag stands under its start tag. Today such an end tag is rewritten too, directly behind `/// `.
- A summary whose start tag spans lines gets its three lines, also when its end tag starts two or more lines below the start of its start tag; an empty one as well. Reason of 5A: the same shape whether or not the start tag wraps. Change-doc item 4.
- Several empty first lines all go, as one does (7A).

Choices:

- FMT-DOC-018 and FMT-DOC-019 are requirements of their own, because each has its own reason. Alternative: conditions of FMT-DOC-010 and FMT-DOC-011.
- `<code>` is compared like the inline names: case-insensitively, and `x:code` is another name. Alternative: exact comparison. Reason: decisions 1 and 2.
- Prefixed inline names are laid out as today, and text beside a moved tag stays beside it (accepted in decision 2).
- RH8307-002 states the silence on start tags that span lines, so a test can pin it.
- Decision 3 has one line in the change doc: the names have one definition, FMT-DOC-017. Code owners are unchanged, since a new owner type does not exist yet; `DocumentationCommentUtilities` is already an owner of the spec.

For decision 3: after 5A the two predicates are no longer the same. The formatter compares the first content with the line on which the start tag **ends**, RH8307 with the line on which it **starts**. They differ only where the start tag spans lines.

## Follow-up candidates

- **RH8307 is silent on an end tag behind the last content line**, which the formatter moves. Input: `/// <remarks>`, `/// Remarks</remarks>`. Readings: stay silent (recommended), or report. Damages no user code; no corpus hit (scan in 01-spec-author.md). Already in `00-lead.md` as `register`.
- **RH8307 is silent on content beside the end of a start tag that spans lines.** Damages no user code; no corpus hit in `src/`, Scruffy not searched (03-skeptic.md). 5A decided it for this run. Already in `00-lead.md` as `register`.
