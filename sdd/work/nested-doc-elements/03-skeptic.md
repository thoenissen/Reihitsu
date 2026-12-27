Role: skeptic
Commit: 2ebb726d
Verdict: proceed

The draft holds. The rule decides nothing the maintainer's answers 1A to 4A leave open. One open question gets a new fact (the fix title), and one cost cell needs a design that is not a copy of RH8307.

How it was run: RH8310 does not exist, so the runs used a throwaway copy of the tree outside the repository. In it, RH8310 is the RH8307 analyzer with "nested in another `XmlElementSyntax`" and "not inside `<code>`", and the RH8307 fix provider under the new ID; the formatter is unchanged. Expected test values come from the spec, not from that copy (FC-035).

## Premise

Real as a feature request. `RH8307...Analyzer.OnXmlElement` returns for every element whose parent is not the comment itself, so no rule reports the example of the issue, while the formatter lays it out. The CLI and an IDE both reach it with ordinary documentation. The accepted decision that limits RH8307 leaves this to a feature of its own, which 1A settles.

No conflict found:

- **Formatter output is not reported (FC-013).** 39 fixtures formatted with `scripts/format.sh --force`; `scripts/apply-fix.sh --diagnostics-only` for RH8310, RH8307, and RH8305 on the result: no diagnostic. A second format changed nothing. The one exception is a nesting deeper than 64 levels, see *Follow-up candidates*.
- **The fix agrees with the formatter.** Formatting the fixed files gave the same text as formatting the originals in 37 of 38 formatted fixtures. The 38th differs in white space only and is the case FMT-DOC-019 excludes (cell 9 below).
- **P11.** An end tag behind the last content line and content behind a wrapped start tag are analyzer-clean and changed by the formatter. That is the rule's own construct, decided by 4A, as for RH8307. No new candidate.

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-007, FC-008, FC-013, FC-015, FC-016, FC-026, FC-027, FC-046; FC-004 for the content the fix moves. No failing member was found in the fix or in the reports. FC-046 fails in a rule built like RH8307.

### Cost on the analyzer path (FC-046) — fails in a copy of the RH8307 check

`RH8307` calls `DocumentationCommentUtilities.IsLeftAsWritten` for each half-wrapped element, and that walks the whole comment. `time scripts/apply-fix.sh --diagnostics-only <id>` (LF and CRLF, start-up of about 4 s included):

| Input, N reported elements | N = 1,000 | N = 4,000 |
|---|---|---|
| RH8307 today, N top-level `<item>a⏎b</item>` in one comment | 5.9 s | 19.4 s |
| RH8307 today, N members with one such element each | 4.4 s | 5.2 s |
| RH8205 today, N nested elements in one comment | 4.1 s | 4.5 s |
| RH8310 built as RH8307, N `<item>a⏎b</item>` side by side in one `<remarks>` | 6.4 s | 20.6 s |
| RH8310 built as RH8307, N elements nested in each other, each half-wrapped | 6.1 s | 23.2 s |

So the cost is quadratic in the reported elements of one comment. Cells to cover: many siblings in one element; deep nesting. The namespace and the `<code>` question must not read all ancestors per element either (deep nesting shows both). RH8205's cost tests are the pattern; none exists for this rule. A new cost test class is also named in `CostTestCategoryTests`.

### Parents of the handled node

`XmlElementSyntax` stands only in the content of the comment or of another `XmlElementSyntax`. Every cell below that was run behaved as the spec states. Existing test: none found for any cell, because no rule reports a nested element today; the tests of `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests` pin top-level elements only.

| # | Input (inside `/// <remarks>` … `/// </remarks>` unless noted) | Reported | Fix |
|---|---|---|---|
| 1 | top level: `<b>Text <para>First⏎second</para></b>` | `<para>` | block form behind `Text` |
| 2 | `<c><code>if (x)⏎    M();</code></c>` | `<code>` | block form |
| 3 | `<para><!-- c -->⏎text</para>`; `<para><!-- a⏎b --></para>`; the same with a CDATA section and a processing instruction | yes | block form, node kept |
| 4 | `<para>&#32;⏎</para>` | yes | `<para>&#32;</para>` |
| 5 | `<para>First⏎second</para⏎>` (end tag spans lines) | yes | block form, end tag kept on two lines |
| 6 | `<para>First</para⏎>` | no (the end tag starts on the start tag's line) | – |
| 7 | `<para>` + no-break space, then `x</para>`; `<para>` + U+200B, then `x</para>` | no; yes | the second in block form |
| 8 | `<para>Only⏎///⏎</para>` | yes | `<para>Only</para>`, the empty line goes (FMT-DOC-011) |
| 9 | `<note⏎   type="x"><para>First⏎second</para></note>` | `<para>` only | `First` and `</para>` take the three spaces of the line `   type="x">`; the later format keeps them |
| 10 | `lead <para>First⏎second</para> tail <note>N⏎</note> end` | both | neighbours stay on their lines |
| 11 | `<item><summary>Only</summary>⏎</item>` | `<item>` only | `<item>`, three-line summary, `</item>` (the first join is undone in the same fix) |
| 12 | `<item><summary>Only⏎</summary></item>` | both | same result from the outer and from the inner fix first |
| 13 | `<remarks xmlns="urn:x">` around `<code><Text>First⏎second</Text></code>` and `<b>First⏎second</b>` | `<code>`, `<Text>`, `<b>` | block form (the namespace is inherited; the spec's examples only declare it on the element itself) |
| 14 | `<x:b>`, and `<T>` inside `<x:code>` | all | block form |
| 15 | top level: `<code>` around `<a1><b1>First⏎second</b1></a1>` | no | – |
| 16 | `///<para>First` without a space; `///→<para>First` with a tab behind `///` | yes | added lines start with `/// ` |
| 17 | a tab in front of `///` (tab-indented file) | yes | none offered (SHARED-FIX-015); the RH8307 sibling is `ATabInFrontOfALaterDocumentationLineWithholdsTheFix` |
| 18 | first comment line behind a byte order mark, and a file that ends behind `class C;` | yes | mark not repeated |
| 19 | second of two comments of one declaration; enum member; comment above `#pragma`; primary and explicit constructor in one type | yes, once each | block form |
| 20 | `/** … */ /// <remarks>` on one line | yes | none offered |
| 21 | comment detached by `// note`; between attribute list and member; in front of a parameter; at the end of the file; `/** */` | no | – |
| 22 | documentation mode `None` | no (SHARED-DOC-008) — not run; pin it, as `VerifyNoDiagnosticsWhenDocumentationModeIsNone` does for RH8307 | – |

### Malformed XML

| Input | Reported | Formatter |
|---|---|---|
| `First < second`, `a=b`, a repeated attribute, in a complete nested element | yes | lays it out |
| `<Para>…</para>`, or any element of the comment without its own end tag | no | keeps the comment |
| a stray `</b>` at the top level **behind** the elements | yes | lays them out |
| a stray `</b>` at the top level **in front of** the elements | no | keeps them |

The last row holds although every element is complete: the parser reads no element behind the stray tag. Report and formatter agree.

### Order of the fixes and Fix All

Inner fix first, each run to the end (a copy that reports only the innermost element), against outer first (LF and CRLF, all converged):

| Input | Inner first | Outer first, so Fix All |
|---|---|---|
| `<item><description>First⏎second</description></item>` | block form | the same |
| `<item><description>a⏎b</description><description>c⏎d</description></item>` | block form, separated by the later `<item>` fix | the same |
| `<item><description>Only⏎</description></item>` | one line | three lines |
| `<item><description>a⏎</description><description>c⏎</description></item>` | one line | `<item>`, both on one line, `</item>` |
| `<item>x <description>a⏎</description>⏎</item>` | one line | three lines |

RH8310-005's claims about the inner fix alone, which the spec author could not run as shown, are thereby confirmed. The difference is allowed: SHARED-FIX-002 fixes the document order. The Fix All scenario to cover holds an outer and an inner reported element, because the outer fix consumes the span of the inner diagnostic (FC-008). Fix All itself was not run.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8310 analyzer, code fix, Fix All, resources, `.editorconfig`, `Reihitsu.sln` | must change |
| `Reihitsu.Core` | must change when the shared decision moves there (*Architecture findings*) |
| Rule page, package README | must change (done) |
| RH8307 reports and fixes, RH8305 | must stay |
| Formatter output and `FormatDocumentationElementInDocumentAsync` | must stay; it already accepts a nested element and predicts nothing |
| `DocumentationCommentCodeFixUtilities.CanLayOutElement` / `LayOutElementAsync` | must stay; both work for nested elements as they are |
| CLI, Playground | not involved |

## Refuse option

Not adding the rule. The shape would stay silent for users without the formatter; cost zero. The requested change costs one analyzer, one thin provider, and the shared element walk, with no new mechanism in the fix. The input is common syntax (`<para>`, `<item>`), not a rare class, and 1A already chose the rule. No shape has to be declared unsupported: the fix needs no special case.

Narrower options (a fixed list of block names; outermost only) were rejected by 2A and 3A.

## Output questions

None new. For the open question 1 of `02-spec-author.md`, the code fix title, one fact is missing, and because of it I recommend B instead of A:

```csharp
class C
{
    /// <remarks>Text
    /// <para>First
    /// second</para>
    /// </remarks>
    int A;
}
```

With the caret on `<para>`, RH8307 and RH8310 are both reported there. Under A, two offered actions carry the same title, `Normalize XML documentation element text layout`, and give different results: one lays out the whole `<remarks>`, the other only `<para>`. Under B, the second reads `Normalize nested XML documentation element text layout`. The cost is the same, since each rule has a resource entry of its own. Shared titles do exist in the repository (for example six rules use `Convert to block body`). Two nested RH8310 elements share a title under both options.

## Internal choices

- **Stray end tag in front of the elements.** RH8310-001 covers a comment "whether or not the XML of the comment is well-formed otherwise". Read literally, that demands a report in the last malformed row above. Recommendation: add "as the parser reads them" there, the wording SHARED-DOC-025 uses. No output changes.
- **List of refusals in RH8310-003 (question 12).** It is stated by its cause, "the formatter does not lay it out"; the five entries follow from it. No reachable member with another output is missing. RH8310-006 states its cause as well (any text in front of the first `///`).
- **RH8310-005 and SHARED-FIX-015.** The fix is also withheld in a file with a tab that RH5601 reports. The shared requirement decides it, and RH8307-004 does not repeat it either. Recommendation: leave it out.
- **Two non-goals were missed.** RH8301 and RH8309 still name "RH8304, RH8305, RH8307, and RH8308" for the layout of the elements. Recommendation: add RH8310, as the draft did in RH8304 and RH8308.

## Issue goals

- "Yes, if it can be delivered comprehensively" (code fix): met; every reported fixture that starts its own line in a file without tabs was fixed in LF and CRLF.
- "inline … which the formatter does not yet decide": stale. FMT-DOC-017 decides it now. Nothing to drop; 2A covers it.
- The two open questions of the issue are answered by 1A and 2A.

## Architecture findings

**Which nested elements the formatter lays out is about to get a second owner (FC-015).** `DocCommentElementNormalizer.GetLaidOutElements` with `HasCodeName`, in `Reihitsu.Formatter`, decides it: no inline element, nothing inside a `<code>` element, the default namespace handed down. RH8310-003 needs exactly that decision, and `Reihitsu.Analyzer` references only `Reihitsu.Core`. `Core` owns the inline names and the namespace check, not the `<code>` rule. A second walk in the analyzer would be a copy that can drift into permanent diagnostics (SHARED-DIAG-010), and the third such walk after RH8205 (`squad/deferred/documentation-element-stack-walk-copies.md`). A single walk per comment, shared through `Core`, also answers the cost cells above. It looks small and needs no new type.

## Follow-up candidates

- **RH8307 is quadratic in the reported elements of one comment** (table above; 4,000 elements add about 15 s for two runs). Cause: the check of the whole comment per element. Damages no user code; `no corpus hit`. A shared helper of this run may fix it on the way.
- **The formatter needs a second run for half-wrapped elements nested deeper than 64 levels.** `MaximumNormalizationRounds` is 64 in `DocumentationCommentFormattingPhase`. 100 nested `<item>a` … `b</item>`, each half-wrapped: after one `scripts/format.sh`, 36 elements are still in the old shape (RH8310 would report them); the second run fixes them, the third changes nothing. 60 levels need one run. The formatter is the one of `main`. The RH8310 fix converges there too. Damages no user code; `no corpus hit`.
