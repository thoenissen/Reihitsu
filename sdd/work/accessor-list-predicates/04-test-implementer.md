Role: test implementer
Commit: 93f4381 (the head these tests ran on; the commit that adds this file holds the tests)
Verdict: tests written

This round covers lead decisions 8 and 9. The issue reports no wrong output, so nothing is reproduced (decision 1). My prompt carried no intended fix or suspected cause. No production code was changed. No existing assertion was edited.

## Decision 8 — the two `LineBreakDetectionTests` cases

The Core tests do **not** already pin these cases. `rg "IsAutoPropertyAccessorList\(" tests --glob '*.cs'` finds only `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakDetectionTests.cs`. `SyntaxNodeUtilitiesTests` reaches `IsAutoPropertyAccessorList` only through the composite `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective`. So I repointed the two tests instead of removing them:

- `LineBreakDetectionTests.IsAutoPropertyAccessorListReturnsTrueForAutoProperty`
- `LineBreakDetectionTests.IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody`

Both now call `SyntaxNodeUtilities.IsAutoPropertyAccessorList`, with `using Reihitsu.Core;` added. Their inputs and assertions are unchanged. No test calls `LineBreakDetection.IsAutoPropertyAccessorList` any more, so the implementer can delete the alias.

## Decision 9 — direct tests for `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`

The tests follow the branches of M4:
- the accessor-list null guard;
- `WouldJoinAcrossUnjoinableTrivia` on the trailing trivia of the token in front of `{` and on the leading trivia of `{`;
- the single-line span from `GetSignatureStartToken` to the token in front of `{`.

The expected values come from RH5408-001/002/003 and the member's own summary, not from the implementation (FC-035).

Mutation check. I edited `src/Reihitsu.Core/SyntaxNodeUtilities.cs` temporarily and restored it byte-identical afterwards (`git diff --quiet src` was clean).
- Replacing the `WouldJoinAcrossUnjoinableTrivia` conjunct with `true` failed exactly the 6 trivia tests.
- Replacing the `IsSingleLineSpan` conjunct with `true` failed exactly the 4 wrapped-signature tests.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Formatter `LineBreakDetectionTests.IsAutoPropertyAccessorListReturnsTrueForAutoProperty` (repointed) | — | direct unit | true; passes |
| Formatter `LineBreakDetectionTests.IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody` (repointed) | — | direct unit | false; passes |
| Core `SyntaxNodeUtilitiesTests.CanJoinSignatureOntoAccessorListReturnsTrueForSingleLineDeclaration` | RH5408-001 | direct unit | true; passes |
| Core `…ReturnsTrueForOpeningBraceOnNextLine` | RH5408-001 | direct unit | true; passes |
| Core `…ReturnsTrueForOpeningBraceOnNextLineWithCrLf` | RH5408-001; FC-033 (line endings) | direct unit | true; passes |
| Core `…IgnoresPropertyAttributeOnOwnLine` | RH5408-001 | direct unit | true; passes |
| Core `…IgnoresCommentInsideAccessorList` | FC-001 (the interior belongs to M2, not M4) | direct unit | true; passes |
| Core `…ReturnsTrueForEventDeclaration` | owner axis (event) | direct unit | true; passes |
| Core `…ReturnsFalseWithoutAccessorList` (expression-bodied property) | FC-003 (null guard) | direct unit | false; passes |
| Core `…ReturnsFalseForSignatureWrappedBehindModifier` | RH5408-002 | direct unit | false; passes |
| Core `…ReturnsFalseForSignatureWrappedBehindModifierWithCrLf` | RH5408-002 | direct unit | false; passes |
| Core `…ReturnsFalseForSignatureWrappedBehindTypeWithoutModifiers` | RH5408-002 | direct unit | false; passes |
| Core `…ReturnsFalseForIndexerWithWrappedParameterList` | RH5408-002 | direct unit | false; passes |
| Core `…ReturnsFalseForLineCommentBehindSignature` | RH5408-003; FC-021 | direct unit | false; passes |
| Core `…ReturnsFalseForBlockCommentInFrontOfOpeningBraceOnSameLine` | RH5408-003; FC-019 | direct unit | false; passes |
| Core `…ReturnsFalseForCommentOnOwnLineInFrontOfOpeningBrace` | RH5408-003; FC-019 | direct unit | false; passes |
| Core `…ReturnsFalseForDelimitedDocumentationCommentInFrontOfOpeningBrace` | RH5408-003 | direct unit | false; passes |
| Core `…ReturnsFalseForConditionalDirectiveInFrontOfOpeningBrace` (`#if false` with disabled text) | RH5408-003; FC-005, FC-020 | direct unit | false; passes |
| Core `…ReturnsFalseForPragmaDirectiveInFrontOfOpeningBrace` | RH5408-003; FC-005, FC-020 | direct unit | false; passes |

`…` stands for `SyntaxNodeUtilitiesTests.CanJoinSignatureOntoAccessorList`.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| no reported wrong output (structural issue, lead decision 1) | — | — | — | — |

## Not covered, and why

- **The `SyntaxKind.None` / `default` guards on the signature start token and on the token in front of `{`:** no test. A parsed `BasePropertyDeclarationSyntax` always has a non-null `Type` with a first token. The token in front of `{` is at least the identifier, `]`, or the type, so no parsed input reaches either guard. These guards keep the method safe; they do not change an answer a caller can see.
- **Comment behind `}` and initializer or semicolon gaps:** outside M4's span. The composite pins the comment behind `}` (`IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveIgnoresCommentBehindClosingBrace`). The gaps belong to M5 on the RH5408 analyzer, which the existing RH5408 tests pin (`02-test-implementer.md`).
- **Formatter and analyzer surfaces of M4:** the existing RH5408 and `AutoAccessorListLayoutTests` tests pin them, listed in `01-skeptic.md` and `02-test-implementer.md`. No new surface test.
- **`/** */` in M4's gap in non-parsed documentation mode:** not tested. `IsCommentTrivia` accepts `MultiLineCommentTrivia` too, so both modes get the same answer.
- **Failure classes that cannot reach this round:** only tests changed, so no token moves (FC-004, FC-006, FC-021 joins), and nothing is renamed or rewritten (FC-018, FC-022 to FC-030, FC-036). No shape is declared unsupported (FC-038 to FC-043).

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LineBreakDetectionTests"
```

On this head (Debug): core `Passed: 114, Failed: 0`; formatter `Passed: 7, Failed: 0`. `scripts/format.sh` over both test files: `Formatted 0 of 2 file(s).`

## Follow-up candidates

_None._
