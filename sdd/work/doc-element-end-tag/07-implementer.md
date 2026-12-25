Role: implementer
Commit: ae57c08
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | New public members: `IsInlineElement` (the one list of the eleven names) and `GetContentSpan` (first to last content of an element) | FMT-DOC-016, FMT-DOC-017, decisions 3 and 7 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | Judges by the line on which the start tag ends; the end-tag side; skips inline elements and everything inside `<code>`; indents the moved lines; its private content search is gone | FMT-DOC-008 to FMT-DOC-011, FMT-DOC-016 to FMT-DOC-019, FMT-PIPE-032 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer.cs` | Does not report an inline element; its private content search is gone; still compares with the line on which the start tag starts (5A) | RH8307-001, RH8307-002 |

The code fix providers, the phase class, and the entry point are unchanged. No new type, so no code-owner entry changes: `DocumentationCommentUtilities` is an owner of the spec already.

The registered cleanup `squad/deferred/rh8307-misaligned-element-predicate-copy.md` is done; the lead can delete its entry. What stays with each caller is the comparison with the start-tag line, which differs on purpose (decision 7).

The analyzer's two cancellation checks inside the content search are gone with it. The search walks the direct content of one element.

## Policy owners

`rg -n -g '*.cs' "TryGetFirstMeaningfulContent|IsInlineElement|GetContentSpan|\"typeparamref\"|LocalName.ValueText, \"code\"" src`

- Inline names and content span: `DocumentationCommentUtilities` only; used by the normalizer and RH8307.
- `<code>` as the enclosing element: `DocCommentElementNormalizer.IsInsideCodeElement` only.
- Other lists of tag names, each another policy: `RH8205...Analyzer` (known tags and their casing) and `DirectDocumentationSyntaxChecker` (samples, `code` and `example`).

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 171 insertions(+), 174 deletions(-); net -3 lines. No new type.

## Deleted special cases

_N/A._

## Tests run

In Debug, with `--filter`. Before the change: formatter 48 failed, 35 passed; analyzer 11 failed, 156 passed, as handed over.

- Formatter, the classes 06-test-implementer.md names: 83 passed, 0 failed.
- Formatter, those and every other test with `DocumentationComment` in its name: 2015 passed, 0 failed. Run before a last change to the notation of the name set and to a comment; the 83 ran after it.
- Analyzer, RH8307, RH8305, RH5205: 167 passed, 0 failed.
- Core, `DocumentationCommentUtilitiesTests`: 43 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/format.sh --check src`: 0 of 1050 files need formatting.

## Disputed tests or scope

1. **Output not decided by the spec: the indentation of an element that starts behind an end tag that moves.** FMT-DOC-019 takes the indentation of "the line on which the start tag begins", but does not say whether that is the line as written or the line as laid out. They differ when the element's start tag stands behind another element's end tag that moves in the same run and the content is indented deeper than the tags. No test covers an indented case; `ElementThatStartsBehindAMovedEndTagStaysOnItsLine` has no indentation.

   Input:
   ```csharp
   ///   <item>
   ///       First.
   ///       Second.</item><item>Third.
   ///       Fourth.</item>
   ```
   Now (line as written; stable on a second pass):
   ```csharp
   ///   <item>
   ///       First.
   ///       Second.
   ///   </item><item>
   ///       Third.
   ///       Fourth.
   ///       </item>
   ```
   With the line as laid out, `Third.` and the last `</item>` would stand at the indentation of `</item><item>`. That matches the `Why:` of FMT-DOC-019 (the end tag stands under its start tag) and would take a few lines in `BuildOutermostReplacements`: leave such an element to the next round. The code fixes that lay out one element alone read the line as written either way. Corpus: no hit in `src/` (the format check above); Scruffy not searched.

2. **Adjacent-fix candidate, data loss: a content line that starts with `///` right behind the start tag loses these characters.** Input `/// <remarks>/// First line.`, `/// Second line.`, `/// </remarks>`: the output's first content line is `/// First line.` instead of `/// /// First line.` (run on this branch). `StripDocumentationPrefix` treats the first raw line, which never has an exterior, like a continuation line; that code is unchanged from `main`, so by reading `main` does the same (not run there). It is against FMT-DOC-011. Size: one or two lines in `GetElementContentLines` (trim the first raw line instead) and a test. It drops comment text; no corpus hit in `src/`, Scruffy not searched. Not fixed here.

3. The two new public Core members have no direct unit tests; the formatter and RH8307 tests cover them through their callers. Whether to add some is the lead's decision.

## Architecture findings

_None._

## Follow-up candidates

_None_ beyond item 2, if the lead does not take it into the run.
