Role: implementer
Commit: b19ee6f
Verdict: tests pass

Second pass: answers 9C to 14A and decisions 14, 16, 17, 20, 22, on top of ae57c08.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs` | `BuildOutermostReplacements` became `BuildChanges`: one walk in document order per round that rebuilds the outermost candidates, starts a new line between adjacent elements, and tracks the indentation of each line as it is laid out. `NormalizeOutermostElements` is gone; the changes are applied with `SourceText.WithChanges` | FMT-DOC-019, FMT-DOC-020, FMT-PIPE-032 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | New `IsLaidOutElement` (not inline, not inside `<code>`; the two checks moved out of `RequiresNormalization`). The indentation is passed to `BuildReplacement`. The first content line is trimmed only, so `///` behind a start tag is kept | FMT-DOC-011, FMT-DOC-017 to FMT-DOC-020 |
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | `IsInlineElement` takes any `XmlNodeSyntax`, so `<see/>` is judged too | FMT-DOC-017, FMT-DOC-020 |
| `RH8305...CodeFixProvider.cs`, `RH8307...CodeFixProvider.cs` | Fix All through `DocumentOrderFixAllProvider` instead of the batch fixer | SHARED-FIX-002 |

How the result follows the final layout (10A): an element that is still to be rebuilt does not count as spanning lines in that round. An element that spans lines and needs no rebuild keeps spanning them, so its neighbors are separated at once. The number of rounds depends on the nesting depth, not on the number of adjacent elements.

## Policy owners

`rg -n '"typeparamref"|IsInlineElement|IsInsideCodeElement|IsLaidOutElement' -g '*.cs' src`

- Inline names: `DocumentationCommentUtilities.IsInlineElement` only (`RH8205...Analyzer` lists known tags for their casing, another policy).
- `<code>` as the enclosing element, and which elements are laid out: `DocCommentElementNormalizer` only.
- Separation of adjacent elements: `DocumentationCommentFormattingPhase.BuildChanges` only. RH8304 judges every top-level pair on purpose (decision 21).

## Production diff size

- This pass: 5 files changed, 139 insertions(+), 121 deletions(-); net +18 lines.
- `git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 274 insertions(+), 259 deletions(-); net +15 lines. No new type.

## Deleted special cases

_N/A._

## Tests run

In Debug, with `--filter`. The failing state before the change was not run again; 11-test-implementer.md records it.

- Formatter, `DocumentationComment`, `DocCommentElementNormalizerTests`, `ReihitsuFormatterDocumentationElementTests`: 2040 passed, 0 failed. After a last edit to one comment, the five classes closest to the change again: 71 passed, 0 failed.
- Analyzer, RH8304, RH8305, RH8307, RH5205: 217 passed, 0 failed.
- Core, `DocumentationCommentUtilitiesTests`: 76 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed (before that comment edit).
- `scripts/format.sh --check src`: 0 of 1050 files need formatting. Debug build: 0 warnings.

Throwaway checks with `scripts/format.sh`, LF only, nothing committed:

- 1800 generated comments (nested, inline, `<code>`, prefixed, one-tag elements, `///` in content, start tags that span lines): the second pass changes no file, and the text without white space and line-start `///` is the same before and after. The check does not compare the layout with the spec.
- 3000 adjacent `<para>` that span lines, 3000 joined by ` and `, and 20000 short ones on one line: about 3 s each, start of the tool included, and stable. A one-line summary nested in 14 elements is stable as well.

## Disputed tests or scope

- `BuildReplacement` has the parameter `string indentation = ""`. The default exists only because four tests in `DocCommentElementNormalizerTests` call the method without it; the production caller always passes it. If the test implementer adds the argument to these calls, the default can go.
- The registered cleanup `squad/deferred/rh8307-misaligned-element-predicate-copy.md` is done since ae57c08; its entry is still there for the lead to delete.
- The row of the phase in `sdd/formatter-architecture.md` names `RequiresNormalization` as the shared decision and stays true; it does not mention the separation of adjacent elements. Whether to add it is the lead's decision.

## Architecture findings

_None._

## Follow-up candidates

_None._
