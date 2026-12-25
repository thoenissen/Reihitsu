Role: auditor
Commit: fa99e59b79351a0dd870e35d289279ad148e5e1b
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `fa99e59` against `origin/main` at `c0c1e29392e856cfdf1bf42682351c0591f0f386` (`git ls-remote` gave the same SHA; it is an ancestor of the head). The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

Not run: the unit tests and the Release build (taken from 12-implementer.md and 13-cleaner.md).

Run, all outside the repository:

- A property check over 4500 generated comments (1500 LF and 1500 CRLF with every tag on one line, 1500 LF with start tags that span lines), formatted twice with `scripts/format.sh`. Checked on the output: the text without white space is unchanged; no laid-out element is half-wrapped; a summary has its three lines; content in `<code>` and in inline elements keeps its line breaks; adjacent elements are separated exactly when one spans lines; every end tag, first content line, and separated element that moved has the indentation FMT-DOC-019 and FMT-DOC-020 give it; second pass unchanged. The first two sets: no deviation. The third: only the class of finding 1.
- `scripts/apply-fix.sh RH8305` and `RH8307` over 120 generated comments, LF and CRLF: all fixed. RH8307 needs `--max-iterations 400`, because one file holds up to 34 diagnostics.
- `--diagnostics-only RH8305` and `RH8307` on 3000 formatted comments, LF and CRLF: no diagnostic.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs`, `BuildChanges`, `lineIndentations[endLine.LineNumber] = indentation` | FC-002, FC-027 | – | same requirement (FMT-DOC-019) | After a rebuild, the line on which the rebuilt element ends is recorded with the indentation of that element's first line. That is wrong when one of its tags spans lines: the line then starts with the tag's own later line. An element behind it on that line is indented by the wrong value, so the output breaks FMT-DOC-019 and depends on whether the element in front was written joined. White space only, stable, no text lost; the shape is rare. Counterexamples and members below | Refuse the class by its cause, a tag that spans lines and ends in front of the element on the element's line. Two forms: (a) FMT-DOC-019 excludes an element that starts on such a line, with no code; (b) one condition: behind a rebuilt element with such a tag, the rest of that line waits for the next round, which reads the line again. (b) does not reach member 5. No computing of the later line |
| 2 | low | same file, `NormalizeElementsUntilStable` and `NormalizeDocumentationComment`, XML documentation | FC-031 | – | PR-introduced | `<returns>` says `null` "if no element required rebuilding", but the method also returns text when it only separated two elements, which FMT-DOC-020 does not call a rebuild. `endOfLine` is described as "written between the lines of an expanded element" in both methods and in `LayOutElement`; it is now also written in front of a separated element. The summary of `NormalizeDocumentationComment` ("if any supported XML element requires it") leaves the separation out as well | Name the separation in these texts, as the comment of `BuildChanges` does. Confined to comments |

### Finding 1: counterexamples

`A` and `B` differ only in whether `</note>` was already joined. Input:

```csharp
    /// <remarks>
    /// <note
    ///      type="tip">Only.
    /// </note> and <note>First.
    /// Second.</note>
    /// </remarks>
    int A;

    /// <remarks>
    /// <note
    ///      type="tip">Only.</note> and <note>First.
    /// Second.</note>
    /// </remarks>
    int B;
```

Output of `scripts/format.sh`, stable on a second run:

```csharp
    /// <remarks>
    /// <note
    ///      type="tip">Only.</note> and <note>
    /// First.
    /// Second.
    /// </note>
    /// </remarks>
    int A;

    /// <remarks>
    /// <note
    ///      type="tip">Only.</note> and <note>
    ///      First.
    /// Second.
    ///      </note>
    /// </remarks>
    int B;
```

The second `<note>` begins on the same laid-out line in both. FMT-DOC-019 ("The line is read as it is laid out") gives the output of `B` for `A`.

With `<br/>` in between, the start tag and the end tag of one element end up in different columns:

```csharp
    /// <note
    ///      type="tip">Only.
    /// </note> text<br/><para>First.
    /// Second.</para>
```

becomes

```csharp
    /// <note
    ///      type="tip">Only.</note> text<br/>
    ///      <para>
    /// First.
    /// Second.
    /// </para>
```

The RH8307 fix gives the output of `A` too, when the shape is nested in the reported element (`scripts/apply-fix.sh RH8307`, LF and CRLF).

### Finding 1: the class

Decision: the indentation of the line on which an element starts, when an element in front of it on that line changes.

| Member | Element in front | Result |
|---|---|---|
| 1 | expanded, both tags on one line | holds |
| 2 | collapsed, start tag on one line | holds |
| 3 | collapsed, start tag spans lines; text, an inline element, or a one-tag element in between | **fails** |
| 4 | expanded, end tag spans lines (`</note` / `     >`), text in between | **fails**: `/// </note` / `///      > and <note>` gets its content and end tag without indentation |
| 5 | not in front but around: a `<summary>` on one line inside an element whose start tag spans lines (`<a` / `     x="1"><summary>s</summary></a> and <note>First.` …) | **fails** where `<a>` is rebuilt in the next round: `<summary>` moves to the indentation of `<a>`, its lines and those behind it keep that of the attribute line. Shown by the property check (`<item` / `  a="1"><summary a="1"> <b></b></summary></item>`) |
| 6 | expanded, start tag spans lines | holds |
| 7 | not rebuilt, any tag spans lines | holds |
| 8 | directly behind, so separated (FMT-DOC-020), any of the above | holds: the start tag of the element in front decides, not the line |

No test covers members 3 to 5. A repair of the code needs one for 3; an exclusion in the spec needs its sentence.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| End tag or content beside a tag (`NeedsLineAlignmentNormalization`) | end of the start tag, first and last content, start of the end tag | RH8307 `ViolatesRule`: start of the start tag, first content, start of the end tag | Differ on purpose (5A; RH8307-002 states it). Everything RH8307 reports is a candidate of the formatter | ok |
| Summary on three lines (`SpansAtLeastThreeLines`) | end of the start tag to start of the end tag | RH8305: start of the start tag | The formatter does more; everything RH8305 reports is a candidate; candidate registered | ok |
| Inline element (`IsInlineElement`) | prefix and local name, with or without an end tag | the same method in RH8307 | Same method | ok |
| Element inside `<code>` (`IsInsideCodeElement`) | every enclosing element, not out of the comment | RH8305 and RH8307 judge the top level only | No reported element stands inside `<code>` | ok |
| Directly behind (`GetGapStart`, `elementsByEnd`) | white space on the element's line up to the end of the previous laid-out element | RH8304: also counts `&#32;` as white space and judges inline elements | Differ on purpose (SHARED-DIAG-010, RH8304-001) | ok |
| Spans lines | first to last line of an element that is no candidate; a candidate waits a round | none | Judged as laid out (10A) | ok |
| Indentation of a line (`GetLineIndentation`, `lineIndentations`) | the written line, replaced by what the round changes | none | Wrong for a tag that spans lines | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Names of inline elements | `DocumentationCommentUtilities._inlineElementNames`. The lists in `RH8205...Analyzer` and `DirectDocumentationSyntaxChecker` answer other questions | one owner |
| First and last content | `DocumentationCommentUtilities.GetContentSpan`; both former copies are gone. `RH8308...Analyzer.TryGetFirstMeaningfulTextSpan` looks for text behind a tag, another question | one owner |
| `<code>` as the enclosing element, which elements are laid out | `DocCommentElementNormalizer` | one owner |
| Separation of adjacent elements | `DocumentationCommentFormattingPhase.BuildChanges`, for the phase and the entry point alike | one owner |
| Separator behind `///` | `DocumentationCommentUtilities.NormalizeExteriorSuffix`, used by `GetLineIndentation` | one owner |
| Fix All in document order | `DocumentOrderFixAllProvider`, as in the other providers | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationAdjacentElementTests` (19) | FMT-DOC-020 with its exceptions, order of join and split, indentation, BOM, moved comment | any other text | `AssertRuleResult`: exact text, LF and CRLF, second pass, each phase alone | adequate |
| `DocumentationElementTagLayoutTests` | FMT-DOC-008 to -011 and -016, both sides of each boundary | any other text | as above | adequate |
| `DocumentationMovedLineIndentationTests` | FMT-DOC-019 | any other column | as above | adequate for what they cover; members 3 to 5 of finding 1 are missing |
| `DocumentationInlineElementTests`, `DocumentationCodeElementTests` | FMT-DOC-017, FMT-DOC-018, every name, other casing, prefix | a changed line break | as above | adequate |
| `ReihitsuFormatterDocumentationElementTests` (new and changed) | FMT-PIPE-032: only the element changes, its line is read as written | any change outside, another column | `AssertLaysOut`: exact text, LF and CRLF, second pass | adequate |
| RH8305 and RH8307 fix tests, the two Fix All tests | exact fix result; Fix All equals the single fixes | another text, one more iteration | `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine` | adequate |
| RH8307 silence tests, `VerifyFormatterLeavesTopLevelInlineElementsUnchanged` | inline and wrapped start tag not reported; formatter agrees | a diagnostic | `Verify`, `VerifyFormatter` | adequate |
| RH8304 `VerifyElementsOnTheLineOfThePreviousElementAreReported` | the pairs the formatter keeps stay reported | a missing location | `Verify` | adequate |
| RH5205 `FixLaysOutTheDocumentationElementsInsideTheLambda` | a node-level fix lays the comment out as the formatter does | another text | `VerifyCodeFixWithEndOfLine` | adequate |
| `DocumentationCommentUtilitiesTests` (new) | names; content span, `null` without content | another name or span | exact text of the span | adequate |

Check 10: the new and changed expected values follow the answers 1A to 14A, the decisions 8 to 10, 13, 16, 17, and 20, or an unchanged requirement (decision 14, SHARED-FIX-002). `&#32;` between two elements keeps the output of `main` (decision 18). None is undecided. No rule page changes.

Checks 9 and 11: no edit outside the run's scope, no new type, no special case that serves only a rare class. The entry `squad/deferred/rh8307-misaligned-element-predicate-copy.md` is still there; `00-lead.md` lists its deletion at publishing.

## Failure classes dismissed

- FC-001, FC-003, FC-016: guards compared above; both sides of each boundary are tested; both copies of the content search are gone.
- FC-004, FC-005, FC-019 to FC-021: the edit stays inside one `///` comment, which holds no directive and no other trivia; the property check finds no lost text. The moved comment's ownership is not touched.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no C# token, name, or type is rewritten.
- FC-007, FC-009: the fixes converge; every reported element is a candidate, so no action without effect.
- FC-008: Fix All runs in document order and is tested on adjacent reported elements.
- FC-010 to FC-012: second pass unchanged in 4500 comments; a round only expands, joins, or splits, and a joined element is judged after the join.
- FC-013: no RH8305 or RH8307 on formatted output; RH8304 is an exception by requirement.
- FC-014: no new rule.
- FC-015: see *Policy ownership*.
- FC-017, FC-033 to FC-035: exact text, LF and CRLF; expected values come from the specs.
- FC-028, FC-030: phase and entry point share `BuildChanges`; the entry point changes nothing outside the element.
- FC-032: the RH8305, RH8307, and RH5205 tests ran after the last formatter change.
- FC-037: no claim of a comment-only change.
- FC-038 to FC-043: no shape is declared, and the precheck is unchanged.
- FC-044: the indentation is read, not modelled, once finding 1 is refused; the entry point reads the written line.
- FC-046: one walk of the comment per round, one round per nesting level as before; `GetContentSpan` reads the direct content of a top-level element once per element on the analyzer path. 12-implementer.md ran 20000 elements on one line and 14 levels.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._ The registered candidates in `00-lead.md` cover the gaps of RH8304, RH8305, and RH8307 seen here.
