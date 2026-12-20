Role: implementer
Commit: 6d9dfa49ab241900658a1248a6f7cc2c7c8b2e87
Verdict: #1559: test disputed; #1550: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Decision 6 of `00-lead.md` (one shared label-colon predicate) is a lead decision; I implemented it. All formatter tests and the RH6003 tests of the run pass. One code-fix test per issue still fails. Each asserts a fix output that an existing shared spec forbids, so I report them under *Disputed tests or scope* and did not change the fixes.

## thoenissen/Reihitsu#1559

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/LabelColonSpacingUtilities.cs` (new) | The shared predicate for decision 6. `IsGapBehindLabelColon(left, right)` is true when `left` is the colon of a labeled statement and `right` is the first token of its statement, or when `left` is the colon of a switch label and `right` is the first token of the section's first statement. That covers only the section's last label, because the colon of any earlier label is followed by the next label's keyword. `IsEmptyStatementBehindLabelColon(semicolon)` is true for the `;` of an `EmptyStatementSyntax` whose previous token passes that check | FMT-SPACE-042, RH6003-005 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/LabelColonSpacingRule.cs` (new) | Returns 1 for that gap | FMT-SPACE-042 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs` | Puts the new rule second, after the attribute close bracket rule and before the no-space rule, as FMT-SPACE-002's order states. The summary that lists the order is updated | FMT-SPACE-002, FMT-SPACE-042 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rewriter/HorizontalSpacingRewriter.cs` | The gap behind a label's colon, when it holds no line break, is rebuilt whole. The colon's trailing trivia becomes ` ` + comment for each comment it carries, ending in ` `. The leading trivia of the statement's first token becomes comment + ` ` for each comment it carries (a `/** */`). The colon side comes before the existing exemption for a comment the next token carries, and the token side comes inside `NormalizeGapBehindLeadingComment`. Its remarks were updated (FC-031) | FMT-SPACE-042 (comment bullet; the exception to FMT-SPACE-013/014) |
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.cs` | Skips a semicolon for which `LabelColonSpacingUtilities.IsEmptyStatementBehindLabelColon` is true | RH6003-005 |
| `sdd/specs/formatter/horizontal-spacing.md` header, `sdd/specs/README.md` row | `LabelColonSpacingRule` and `LabelColonSpacingUtilities` added to *Code owners*, following the precedent of `CommaSpacingUtilities`, a Core owner listed there and used by RH6002 | implementer step 5 |

### Policy owners

- `rg -n "LabeledStatementSyntax|SwitchLabelSyntax" src --type cs | grep -i colon`: the only other match is `src/Reihitsu.Formatter/Data/PrecedingTokenFacts.cs:132`, a fact used for line breaks and indentation (whether the previous token is a switch label's colon). It is a different decision, not a copy of the spacing policy.
- `rg -ln ColonToken src/Reihitsu.Analyzer/Rules/Spacing`: only RH6021, which handles base-list and constructor-initializer colons and does not touch labels.
- The predicate is now owned once in `LabelColonSpacingUtilities`. The formatter rule, the rewriter, and RH6003 all read it.

### Deleted special cases

_N/A._

### Disputed tests or scope

- **Disputed test:** `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.VerifyFixWritesTheSpaceBehindALabelsColonInTheBody` (LF and CRLF). It asserts that the fix of `void M(int x) { goto L; L:M(x); }` gives `L: M(x);`. The fix gives `L:M(x);`. RH5417-003 makes every statement directly in the body a *part* under SHARED-FIX-013, and SHARED-FIX-013 says each part "keeps its own code, apart from the line breaks a join removes inside it". The fix lays the body out in layout-only mode (`ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`). The gap behind `L:` lies inside the part `L:M(x);`, so the specs require it to stay as written. The change doc `sdd/changes/2026-12/label-colon-spacing.md`, *Code fixes*, says "RH5417 and RH5403 format the body they lay out". That contradicts RH5417-003 and SHARED-FIX-013, and the same holds for RH5403, whose statements are parts as well. The test follows the change doc, the code follows the shared spec, and either the change doc's example or SHARED-FIX-013 has to change. A fix that writes the space would have to format inside a part, which SHARED-FIX-013 forbids, so I did not build it.
- **Scope:** one new Core type (`LabelColonSpacingUtilities`, public, two methods) and one new rule type. This is the shared owner that decision 6 asks for, and both of its consumers are in this run.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1550

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/PrefixKeywordSpacingRule.cs` | `IsRefOfALambdaReturnType` is replaced by `IsKeywordOfARefType`. The `ref` and the `readonly` of every `RefTypeSyntax` now get one space, wherever the type stands. The class summary and the method summary are updated (FC-031). Behind a word (`ref int`, `ref readonly`) this gives the same single space FMT-SPACE-002 already gave. Trivia inside a ref type is refused by FMT-UNSUP-024 | FMT-SPACE-024 |

### Policy owners

- `rg -n "RefTypeSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing`: only `PrefixKeywordSpacingRule`, so there is one owner and no copy.

### Deleted special cases

_N/A._

### Disputed tests or scope

- **Disputed test:** `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixWritesTheSpaceBehindTheRefOfARefReturnTypeInFrontOfATupleType` (LF and CRLF). It asserts that the fix of `ref(int, int) M() => ref s_t;` gives `ref (int, int) M()`. The fix gives `ref(int, int) M()`. SHARED-BODY-003 says: "The rest of the member MUST stay as written (SHARED-FIX-006): everything in front of `=>`, such as … its signature … The fix does not format the member". The return type is part of the signature. The change doc `sdd/changes/2026-12/ref-type-tuple-spacing.md`, *Code fixes*, says "RH3202 formats the method whose expression body it converts". That contradicts SHARED-BODY-003, and the test follows the change doc. Its own first sentence ("A fix that keeps a part as written keeps the gap there as written") actually describes RH3202's signature. Either the example or SHARED-BODY-003 has to change. I did not change the fix.

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 171 insertions(+), 16 deletions(-). New types: `Reihitsu.Core.LabelColonSpacingUtilities` and `LabelColonSpacingRule`.

### Tests run

All runs are Debug and use the `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log` prefix.

- Before the change: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~PrefixKeywordSpacingTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~ModifierTupleTypeSpacingTests|FullyQualifiedName~DeclarationKeywordJoinTests|FullyQualifiedName~SwitchSectionLineStartTests"` gave `Failed: 25, Passed: 134`. The red tests match the handover.
- After the change, the same filter gave `Passed! - Failed: 0, Passed: 159`. I ran it again after `scripts/format.sh` with the same result.
- `scripts/test.sh --configuration Debug --project formatter --filter "<the classes that hold label, goto, or empty-statement fixtures: UnsupportedUnownedGapCommentTests, LineBreakPhaseSwitchSectionTests, LineBreakPhaseCommentTailStatementTests, LineBreakPhaseEmptyStatementTests, PhaseLineBreakOwnershipTests, SwitchCaseBraceRewriterTests, ScopeIndentationTests, StatementSemicolonJoinTests, EmptyStatementLineBreakTests, StatementBehindMultiLineCommentTests, SwitchSectionBehindClosingBraceBlankLineTests, BlankLineBeforeStatementTests, BlockStatementBlankLineTests, SwitchCaseBraceRequirementTests, IdempotencyTests, BracePlacementTests, EndOfLineWhitespaceOwnerTests, plus every name containing Spacing>"` gave `Passed! - Failed: 0, Passed: 1239`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH6003|FullyQualifiedName~RH3208|FullyQualifiedName~RH5009|FullyQualifiedName~RH7004|FullyQualifiedName~RH5417|FullyQualifiedName~RH7501|FullyQualifiedName~RH5403|FullyQualifiedName~RH5025|FullyQualifiedName~RH5110|FullyQualifiedName~RH3202"` gave `Failed: 4, Passed: 1475`. The four failures are the two disputed tests, each under LF and CRLF. Every RH6003 test, including the formatter parity tests, passes.
- `scripts/test.sh --configuration Debug --project architecture` gave `Passed! - Failed: 0, Passed: 331`.
- `scripts/format.sh` was run over the six changed source files.

### Architecture findings

_None._
