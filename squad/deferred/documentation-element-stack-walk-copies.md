# RH8205 and the shared helper of the formatter and RH8310 repeat the walk over the nested elements of a documentation comment

| | |
|---|---|
| Kind | cleanup |
| Component | RH8205 analyzer and `DocumentationCommentUtilities` |

## Input

- `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs`, `GetNamesToReport` and `PushElements`
- `src/Reihitsu.Core/DocumentationCommentUtilities.cs`, `GetLaidOutElements` and `PushElements`, which the formatter and RH8310 use

Both visit the elements from the outside to the inside with a stack of their own and hand down whether an element lies in a default XML namespace.

## Output today

The copies agree; RH8205 also hands down the names of the unclosed elements. Checked by reading both. Whether an element is in a namespace has one owner, `DocumentationCommentUtilities`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | formatter-tag-casing | #2513 |
| 2026-12-27 | nested-doc-elements | #2523 |
