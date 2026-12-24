# RH8205 and RH8309 repeat the walk over the documenting comments of a syntax tree

| | |
|---|---|
| Kind | cleanup |
| Component | RH8205 and RH8309 analyzers |

## Input

- `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs`, `OnSyntaxTree`
- the RH8309 analyzer in the same folder, `OnSyntaxTree`

Both go through every token, ask `DocumentingCommentUtilities.GetDocumentingCommentsStart` where its documenting comments start, and judge each documentation comment from there on.

## Output today

The copies agree; they differ only in what they do with a comment. Checked by comparing the two methods. Which comment documents something has one owner, `DocumentingCommentUtilities`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | documentation-tag-casing | #2480 |
