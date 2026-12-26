Role: spec author
Commit: e3d61f912c5addb027e0432eb05880ecdb230f57
Verdict: spec written

## Changed requirements

- RH5104-011 — The fix is withheld when a directive would end up behind code on its line — clarified: only its `Why:`, which now says that the compiler ignores a `/** */` comment in front of a directive only where documentation comments are parsed (decision 5). No normative sentence, example, or requirement-ID reference changed.

## Examples for the tests

- RH5104-011, unchanged from `01-spec-author.md`. Its inputs compile only where documentation comments are parsed.

## Examples checked

- No example changed. The corrected claim was checked with `dotnet build` on `a++; /** one */ #pragma warning disable CS0618`: CS1040 with `GenerateDocumentationFile=false`, build succeeded with `GenerateDocumentationFile=true`.
- The architecture tests were not run: no requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
