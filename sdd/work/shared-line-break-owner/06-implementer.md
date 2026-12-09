Role: implementer
Commit: b595d91
Verdict: #1775: test disputed (2 RH5417 tests assert the old output; 1 CRLF arm has no line break to detect); #1961: test disputed (3 CRLF arms have no line break to detect); #1957: tests pass

The prompt carried no intended fix, cause, or hoped-for verdict. I worked from `00-lead.md` (decision 10: one fix-side owner of the shared-line break), `03-skeptic.md`, `05-test-implementer.md`, the change doc, and the spec diff against `origin/main`.

## thoenissen/Reihitsu#1775

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | The break now has one writer, the private `BreakGaps`. A gap counts as one line when `TokenGapUtilities.HasLineBreakBetween` is false. That replaces the old "whitespace only" condition, so an empty gap and a comment gap now count. The line break goes between the trailing trivia of the token in front and the leading trivia of the token behind. In front, whitespace behind the last comment is trimmed and the line ending is added (`CreateLineEndTrailingTrivia`). Behind, the given indentation replaces the token's leading whitespace and the token's own comments stay (`CreateLineStartLeadingTrivia`). `FormatMemberOnLinesOfItsOwnAsync` keeps its "line begins with a member" condition and line-whitespace column. New `SeparateMemberAsync(document, member, indentation, ct)` is the attribute path: any line, the given indentation, no formatting. `SharesLineWithSiblingMember` is now private. `SharesLineWithSiblingMemberAcrossComment` became `SharesLineWithSiblingMemberAcrossMultiLineComment`: no end-of-line separation, but a line break inside the gap | SHARED-FIX-007, SHARED-ATTR-026, SHARED-GETONLY-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | Removed the private in-front break from `PlaceAttributeListAsync`. `ApplyCodeFixAsync` now calls `SeparateMemberAsync` for both sides, with the declaration's indentation. That indentation is extracted from `CreateCloseBracketTrailingTrivia` into `GetDeclarationIndentation`, and its comment is moved there unchanged | SHARED-ATTR-026, SHARED-ATTR-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/GetOnlyMemberExpressionBodyCodeFixProviderBase.cs` | `CanConvert` withholds the fix only for a multi-line-comment gap. Its summary is updated | SHARED-GETONLY-008 |

### Policy owners
- `rg -n 'SharesLineWithSiblingMember|FormatMemberOnLinesOfItsOwnAsync|IsCommentGap' src`. The shared-line break used to have two fix-side writers: the helper, and the attribute base's in-front branch (`PlaceAttributeListAsync`). Now it has one, `BlankLineCodeFixUtilities.BreakGaps`.
- `rg -n 'public static bool \w*(LineBreak|OneLine|SameLine|SpansLines)\w*\(' src/Reihitsu.Core src/Reihitsu.Formatter src/Reihitsu.Analyzer.CodeFixes`. The rule for whether a gap holds a line break, a comment's included, already has an owner: `TokenGapUtilities.HasLineBreakBetween` (formatter, internal, visible to CodeFixes). I reused it. `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` (Core) stays the owner of "a line break separates the gap".
- Still outside the run (decision 10, follow-up): the formatter's `MemberLineStartRewriter`/`TokenGapNormalizer` and RH7101's `FormatSplitFieldInContext` state the same comment carry-over rule.

### Production diff size
See *Whole run*.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. Every test named in `05-test-implementer.md` for #1775 passes, except these:
- `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment("\r\n")`: disputed below.
- Two RH5417 tests that were not rewritten: disputed below.

### Disputed tests or scope
1. **RH5417 `FixKeepsACommentBetweenTheFixedMemberAndTheMemberBehindItAndDoesNotSeparateThem` and `FixKeepsACommentBetweenTheMemberInFrontAndTheFixedMemberAndDoesNotSeparateThem`** (`tests/Reihitsu.Analyzer.Test/Formatting/RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.cs`, lines 1415 and 1441). They assert the output of `main`: `} /* c */ int _x;` on one line, and `int _y; /* c */ void P()` with the body under column 20. RH5417-003 (clarified) and SHARED-FIX-007 *A comment in the gap* give the change doc's RH5417 *After*: `} /* c */` / `    int _x;`, and `int _y; /* c */` / `    void P()` / `    {` / `    }`. The code now writes exactly that. The test implementer rewrote the matching RH3202 and RH5513 tests but not these two, and the `05` handover does not list them.
2. **CRLF arm of `RH5412…VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment`.** The input, `class A { } /* c */ class B { int X; }`, holds no line break. The test expects `\r\n` in the CRLF arm, but with no line break FMT-PIPE-007 (which SHARED-FIX-008 uses) falls back to `Environment.NewLine`. That is `\n` on Linux, which the code writes. So the arm asserts something the spec does not decide from the input. On Windows the LF arm would fail instead. The LF arm passes.
3. **Scope growth (#1961 change, reported here because it touches the shared bases).** To switch Fix All, each provider has to supply its analyzer. I added the protected abstract `DiagnosticAnalyzer Analyzer { get; }` to `TargetAttributePlacementCodeFixProviderBase` and `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`. I added an `analyzer` constructor parameter to `ExpressionBodyToBlockCodeFixProviderBase<TNode>`. That touches 27 rule providers with one or two lines each. The handovers named 3 bases. Both new members are protected members of public abstract bases. Five attribute providers whose lists belong to no member (RH5501, RH5503, RH5523, RH5527, RH5530), and RH3206–RH3208, move to the sequential provider too, because the provider is chosen per base. Their tests pass.

### Architecture findings
_None new._ The skeptic's finding (the fix side states the formatter's comment carry-over rule; decision 10) still holds. The helper now states that rule once, in `BreakGaps`.

### Follow-up candidates
_None beyond `00-lead.md`._

## thoenissen/Reihitsu#1961

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs` | `GetFixAllProvider` returns `DocumentOrderFixAllProvider.Create(_analyzer)` instead of `BatchFixer`. New constructor parameter `analyzer` | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3205…RH3208*CodeFixProvider.cs` | Pass `new RH32xx…Analyzer()` to the base | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider.cs` | `DocumentOrderFixAllProvider.Create(new RH3203…Analyzer())` | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` and RH5412–RH5416, RH5418 providers | Abstract `Analyzer` property; `DocumentOrderFixAllProvider.Create(Analyzer)` | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` and the 15 placement providers (RH5501–RH5530, odd IDs) | Abstract `Analyzer` property; `DocumentOrderFixAllProvider.Create(Analyzer)` | SHARED-FIX-002 |

The skeptic recommended this provider over trying to make both fixes write identical gap edits under `BatchFixer` (`03-skeptic.md`, #1961 *Internal choices*). It is already used by RH3202, RH3209/RH3210, RH5110, RH5404, RH5417, and RH2001. RH5111, RH5113, RH5401, RH5408, and RH5419 keep `BatchFixer`: per `05-test-implementer.md`, two of their fixes never edit one gap.

### Policy owners
`rg -n 'DocumentOrderFixAllProvider\.' src`. The one owner of sequential Fix All is `DocumentOrderFixAllProvider`, and I reused it. I added no new provider.

### Production diff size
See *Whole run*.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. All `FixAllOf…InOneIteration` tests pass, except the CRLF arms of three top-level tests, disputed below.

### Disputed tests or scope
1. **CRLF arms of `RH5412…FixAllOfTwoTopLevelClassesOnOneLineEqualsTheSingleFixesInOneIteration`, `RH5412…FixAllOfTwoTopLevelClassesWithSemicolonsOnOneLineEqualsTheSingleFixesInOneIteration`, and `RH5413…FixAllOfTwoTopLevelStructsOnOneLineEqualsTheSingleFixesInOneIteration`.** It is the same case as #1775 item 2. The inputs (`class A { } class B { }` and similar) hold no line break, so FMT-PIPE-007 falls back to `Environment.NewLine`. Each test fails in the single-fix check ("Iterative code fix application", `class A;<CR><LF>` expected, `<LF>` written), before Fix All runs. Their LF arms pass, and the one-iteration Fix All now holds.
2. The scope growth is reported under #1775, item 3.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1957

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider.cs` | New `RemoveElasticTrivia`, applied to the field `TryCreateFieldDeclaration` builds. It removes every trivia that carries `SyntaxAnnotation.ElasticAnnotation`. The `TryCreateFieldDeclaration` remarks now say so | SHARED-FIX-006, SHARED-FIX-008 |

Cause, established by experiment: the field is built with `SyntaxFactory.FieldDeclaration`, `VariableDeclarator(string)`, and `Token(ReadOnlyKeyword)`. Those calls put elastic trivia around the name, the `;`, and `readonly`. A code action's cleanup formats the code around elastic trivia with the workspace formatter. That outdented the directive, re-indented comment and member lines, emptied whitespace-only lines, and wrote `\n` into CRLF documents. With the elastic trivia removed, all RH2001 tests pass (426, including every row of #1957).

### Policy owners
`rg -n 'Elastic|Formatter\.Annotation|Simplifier' src --type cs` found no other handling of elastic trivia. There is no owner to reuse, so the method stays private to RH2001.

### Production diff size
See *Whole run*.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. All #1957 tests pass, both rows of each.

### Disputed tests or scope
_None._

### Architecture findings
_None in the run's scope._

### Follow-up candidates
- Other code fixes may leave elastic trivia in the changed document and so hand layout to the workspace formatter during code-action cleanup. That bypasses FC-030 (layout through `ReihitsuFormatter`). Candidates: the CodeFixes files that call `SyntaxFactory.Token`/`Identifier`/`IdentifierName` (`rg -l 'SyntaxFactory\.(Token|Identifier|IdentifierName)\(' src/Reihitsu.Analyzer.CodeFixes`: `ExpressionBodyCodeFixUtilities`, RH7104, `CasingAnonymousMemberUtilities`, RH3005, and others). The structural cause is that a fix's syntax-factory tokens carry elastic markers that a second formatter acts on. Unverified per fix.

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src` before my commit: empty (the run had not changed `src`). My working-tree change: `32 files changed, 317 insertions(+), 126 deletions(-)`. Of the 32 files, 27 are one- or two-line provider edits that supply the analyzer for #1961. No new type.

### Tests run
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings, 0 errors.
- `scripts/format.sh --force <the 32 changed src files>`: `Formatted 0 of 32 file(s).`
- Focused: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|…RH3203…|…RH3205…|…RH3209…|…RH3210…|…RH5110…|…RH5113…|…RH5412…|…RH5413…|…RH5417…|FullyQualifiedName~RH55|FullyQualifiedName~RH2001"`: `Failed: 6, Passed: 1993, Total: 1999`. The 6 failures are the disputed tests above.
- `scripts/test.sh --configuration Debug --project analyzer`: `Failed: 6, Passed: 14493, Total: 14499`. The same 6.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed: 282, Failed: 0`.
