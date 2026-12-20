# Analyzer-side checks keep their own "starts its line" and "is a line terminator" copies instead of the shared facts

| | |
|---|---|
| Kind | cleanup |
| Component | `AttributeTargetUtilities` (RH5530, RH5531, their fixes, the formatter's attribute-target rewriter), RH5603, RH8402 code fix, copyright-header helpers (`CopyrightHeaderTemplateResolver`, `ConfigurationManager`) |

## Input

The shared facts are `SyntaxTokenPositionUtilities.IsFirstOnLine`/`StartsLine` and `LineEndingUtilities.IsLineTerminator` in `Reihitsu.Core`. Copies still on `main`:

- `src/Reihitsu.Core/AttributeTargetUtilities.cs`: private `StartsLine` - true without a previous token or when the previous token's trailing trivia holds an end-of-line trivia.
- `src/Reihitsu.Analyzer/Rules/Layout/RH5603FileMustNotEndWithANewlineAnalyzer.cs`: private `IsLineBreakCharacter`, `character is '\r' or '\n'`.
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs`: `sourceText[contentStart] == '\r' || sourceText[contentStart] == '\n'`.
- `src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs` (`NormalizeLineEndings`) and `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` (`IsSupportedCopyrightHeader`): each normalizes `\r\n` and `\r` to `\n`.

The RH5202 and RH5401 copies named in #1512 are gone. A later run added a related candidate to #1512: analyzers that ask `IsFirstOnLine` where their spec says `StartsLine` (SHARED-BLANK-008) measure the closing line of a multi-line comment as a token's line. Its one instance found so far is `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`; the RH5603 set's missing terminators are `rh5603-file-ending-in-unicode-line-separator.md`.

## Output today

The copies do not all agree with the shared facts:

- `AttributeTargetUtilities.StartsLine` reads only the previous token's trailing trivia. The issue reports that routing it to `IsFirstOnLine` fails 12 analyzer tests (for example `VerifyCodeFixJoinsParameterWhenBlankLineFollowsTheGroup`), because the two notions differ on rewritten owners. Not re-run.
- RH5603's set lacks U+0085, U+2028 and U+2029, which `IsLineTerminator` includes; the visible result is in `rh5603-file-ending-in-unicode-line-separator.md`.
- The RH8402 and copyright-header copies treat only `\r` and `\n` as line breaks; no output difference was checked.

Checked by reading the files on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-10-31 | issue #1512 | #1510 |
| 2026-11-13 | layout code fixes converge in one application | #1686 |
