Role: test implementer
Commit: 4c0c4b1
Verdict: reproduced

## Tests

All in the new class `RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests` (`tests/Reihitsu.Analyzer.Test/Formatting/`). The type names are left out of the helpers below. `Verifier` is `SkippedTextCodeFixVerifier`, which runs LF and CRLF, each in the modes `Diagnose` and `Parse`. "Both" means RH7004-009 and SHARED-FIX-003.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SkippedTextBehindTheDeclarationWithholdsTheFix` (`)`, `]`) — the reproduction, the issue's input | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `FixAllLeavesADeclarationWithSkippedTextBehindItAsWritten` (`)`, `]`) — the issue's input | Both | `Verifier.VerifyFixAllAsync` | red |
| `SkippedTextBehindTheLastStatementDeclarationWithholdsTheFix` | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextOnTheLineOfTheClosingBraceWithholdsTheFix` (the empty-block path) | RH7004-009 | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextInFrontOfTheSemicolonWithholdsTheFix` | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextOnTheLineOfTheSemicolonWithholdsTheFix` | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextInFrontOfACommaOfTheDeclarationWithholdsTheFix` (`)`, `]`) | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextBehindAnAwaitUsingDeclarationWithholdsTheFix` | Both | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextWithACompilerErrorWithholdsTheFix` (no `#pragma` line) | Both | `Verifier.VerifyOfferedFixesAsync`, `compiles: false` | red |
| `SkippedTextOnTheLineOfTheDeclarationWithholdsTheFix` (`; )`) | Both | `Verifier.VerifyOfferedFixesAsync`, `compiles: false` | red |
| `SkippedTextInsideALambdaOfTheInitializerWithholdsTheFix` | RH7004-009 | `Verifier.VerifyOfferedFixesAsync` | red |
| `SkippedTextBehindAMovedStatementOfANestedDeclarationWithholdsOnlyTheFixOfTheOuterOne` | RH7004-009, FC-027 | `Verifier.VerifyOfferedFixesAsync` | red |
| `FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText` (LF, CRLF) | Both, FC-008 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | red |
| `FixAllCorrectsOnlyTheDeclarationInFrontOfTheOneWithTheSkippedText` (LF, CRLF) | Both, FC-008 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | red |
| `SkippedTextInFrontOfTheDeclarationKeepsTheFix` (LF, CRLF) | RH7004-009, FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| `SkippedTextInFrontOfTheFirstStatementDeclarationKeepsTheFix` (LF, CRLF) | RH7004-009, FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| `SkippedTextBetweenTwoMovedStatementsMovesWithItsLine` (LF, CRLF) | RH7004-009, FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| `SkippedTextInsideAMovedStatementMovesWithItsLine` (LF, CRLF) | RH7004-009, FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| `SkippedTextBehindTheLastMovedStatementMovesWithItsLine` (LF, CRLF) | RH7004-009, FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| `DirectiveWordsAndAMalformedReferenceInFrontOfTheDeclarationKeepTheFix` | RH7004-009, FC-003 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `DirectiveWordsAndAMalformedReferenceInsideTheInitializerKeepTheFix` | RH7004-009, FC-003 | `VerifyCodeFixInEveryDocumentationMode` | green |
| `GetFixAllScenario`: text in front of two declarations, both corrected | the base class's tags | `BatchCodeFixTestsBase` | green |

Run over the four RH7004 test classes: 19 failed, 214 passed. The 19 are exactly the red rows; `--filter "FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests"` runs the new class alone.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The issue's input, `)` and `]` | LF; the verifier stops at its first failing variant | single fix | reproduced | A fix is offered, and its result has CS1525, CS1002, CS0103; expected: no fix |
| The issue's input, `)` and `]` | LF, as above | Fix All, document scope | reproduced | The text is changed; expected: unchanged |
| Two declarations, text behind the first or the second | LF and CRLF | single fixes in turn; the Fix All run comes after the failing step | reproduced | The declaration with the text is rewritten; expected: kept |

Every red test fails because a fix is offered, or the text changed, where none may be. For the `) }` line, `]` in front of a comma, and the two lambda tests, the result compiles today: they are red for RH7004-009 alone.

The two spec examples whose fix had not been run, with `scripts/apply-fix.sh RH7004`, LF and CRLF alike:

- **In front of a `,` (method `N`), in a file of its own:** `invalid-result` today, so the refusal is needed there, as in `M`.
- **Fix All, the second declaration alone** (RH7004 disabled by `#pragma warning` around the first declaration): `fixed`, and the change is the example's: `using (var t = …)` with its block, everything above it unchanged.

The inner declaration of the nested test is not reached on today's code, because the outer one fails first. With the outer one marked `offered` in a temporary edit, the test passed, so the inner fix is offered and its result compiles.

## Not covered, and why

- **Comment, documentation comment, and directive next to the `;` without skipped text:** pinned by `NoFixIsOfferedForACommentInFrontOfTheSemicolon`, `NoFixIsOfferedForADirectiveInFrontOfTheSemicolon`, `DocumentationCommentInFrontOfTheSemicolonWithholdsTheFixInEveryDocumentationMode`, `ACommentBehindTheDeclarationWithholdsTheFix`, and `DocumentationCommentBehindTheUsingDeclarationWithholdsTheFixInEveryDocumentationMode`.
- **Skipped text in the leading trivia of a later token of the declaration:** no input forms it; the parser gives the text to the trailing trivia of the token in front (`02-spec-author.md`, printed).
- **Skipped text between `await`, `using`, the type, the name, `=`, and the value:** `parse-error` in every cell of the skeptic's sweep. RH7004-009 covers it by its statement about every token; the comma, semicolon, and lambda tests hold other tokens than the `;`.
- **Further containers, further tokens (`:`, `=>`, `.`, `in`), `#warning` instead of `#pragma`:** RH7004-009 does not depend on them, and the provider has one registration path for every block: `TryCreateChanges`, called from `RegisterCodeFixesCoreAsync` and `ApplyCodeFixAsync`.
- **A skipped text with a statement on its line:** no fix today (RH7004-007); `NoCodeFixForAStatementOnTheLineOfTheUsingDeclaration` pins the refusal.
- **Project and solution scope of the single Fix All cases:** covered by the helpers named above, no separate test.
- **Cost (FC-046):** no new test. `RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests` covers the long block; a walk of the declaration's trivia adds no more than `SplitsDirectivePair`, which already walks the trivia of the whole root per registered diagnostic. An implementation that does more needs this looked at again.
- **Formatter, CLI, `ReihitsuCodeFixProviderBase`:** not changed by the run.
- **FC-031:** the summary of `TryCreateChanges` lists every refusal; no test can check it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsed"
scripts/test.sh --project architecture
```

`scripts/test.sh --project architecture`: 375 passed; `RH7004-009: no test covers it` is gone.

## Follow-up candidates

- A using declaration in a block lambda whose text holds `#pragma foo` and a skipped `,` between its moved statements loses its fix when a `#pragma warning restore RH7004` stands in front of the lambda's `{`: `no-fix-offered` under LF and CRLF, while the same input without the `restore` line, or without the `#pragma foo` and the `,`, is `fixed`. The cause was not examined. It damages no user code (a fix is withheld), `no corpus hit`. No test of this run holds the combination.
