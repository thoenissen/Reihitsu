Role: test implementer
Commit: e231db3
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named decision 12 in `00-lead.md`. Expected values come from the amended FMT-STRUCT-018 and FMT-PIPE-024 (d2d6a11), not from a run of the code.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeClosingBraceSemicolonTests.EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget` (now the `FormatNodeInDocumentAsync` leg only; the FMT-STRUCT-018 example) | FMT-STRUCT-018, FMT-PIPE-024 | `AssertFormatsTarget` (two passes, LF and CRLF) | pass |
| `…ReihitsuFormatterNodeClosingBraceSemicolonTests.FormatNodeConvertsAnEmptyClassWhereDisabledTextBehindItLiesOutsideTheNode` (new; the former `FormatNode` leg, split out; FMT-STRUCT-018's counter-example: `class C<T>⏎    where T : class;`) | FMT-STRUCT-018, FMT-PIPE-024 | `AssertFormatsNode` (LF and CRLF) | pass |

Why I split the test instead of only changing the expectation: the old name says the braces are kept, and that is false for the `FormatNode` leg. The two legs are now the two sides of the spec's qualifier (FC-002, FC-003). The name of the test the implementer worked against stays, and so does its `FormatNodeInDocumentAsync` assertion. Both tests also tag FMT-PIPE-024, whose new row *Followed by disabled text* is the fact that decides between them: `the target` for `FormatNodeInDocumentAsync` and `none` for `FormatNode`.

Other node-level tests from 05, checked against the amended spec:
- `NestedEmptyClassFollowedByDisabledTextInsideTheTargetKeepsItsBraces`: the disabled text lies inside the target `O`. The narrowed *Outside the formatted node* bullet does not apply, and the *Disabled text behind the brace* bullet holds at every entry point. So the `FormatNode` expectation (braces kept) stands. Unchanged.
- `SemicolonAnotherBuildReadsDifferentlyBehindANestedClassInsideTheTargetStays`: the kept semicolon lies inside the target, under FMT-STRUCT-031 and FMT-INDENT-040. FMT-STRUCT-018 is not involved. Unchanged.
- `NestedClassTargetLosesItsSemicolon`, `NestedClassTargetLosesTheSemicolonOnItsBraceLine`, and the two comment tests: these cover semicolon removal (FMT-STRUCT-031), which the amendment does not touch. Unchanged.
- The RH5110 and RH5404 tests format through `FormatNodeInDocumentAsync` (07-spec-author.md). Their expectations stand.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **The `the context` cell of the new FMT-PIPE-024 row (`FormatNodeInDocumentWithContextAsync`).** No visible test separates it. A target equal to its context goes to `FormatNodeInDocumentAsync` (`ReihitsuFormatter.cs`, the `targetNode == contextNode` branch), and that path is covered above. For the fact to matter, the context's last token has to be the closing brace of an empty type. That means the context is the empty type, so the target is a proper part of it (its constraint clause, for example). Only the target is written back, with its trailing trivia taken from the document (FMT-PIPE-010). The type's braces or semicolon lie outside the target, so they never reach the result.
- The rest is as listed in 05-test-implementer.md. The amendment changes only which entry points read behind the node.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonAnotherBuildTests|FullyQualifiedName~EmptyTypeDeclarationAnotherBuildTests|FullyQualifiedName~KeptDeclarationSemicolonColumnTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests"
scripts/test.sh --project architecture
```
Results with `--configuration Debug`: formatter filter Passed 146, Failed 0 (145 before, plus the split-out test). Architecture Passed 282, Failed 0. `scripts/format.sh` changed nothing in the test file.

## Follow-up candidates
_None._
