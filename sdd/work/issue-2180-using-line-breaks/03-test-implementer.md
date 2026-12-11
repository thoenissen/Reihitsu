Role: test implementer
Commit: a2515a6cc196bb5b768046e8c688655cd4ba7e04
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. As the prompt and decision 1 state, shape B of the issue (stacked `using` statements) has no tests.

## Tests

All formatter tests in `HeaderElementLineStartTests` use `AssertRuleResult`. That helper checks LF and CRLF, a second pass, and that no phase run alone changes the output, so idempotency and CRLF are part of every row. `HEL` stands for `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/HeaderElementLineStartTests.cs` (new). `RFU` stands for `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterUsingDirectivesTests.cs`. `RH7203` stands for `tests/Reihitsu.Analyzer.Test/Ordering/RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| HEL `HeaderOnOneLineStartsEachElementOnItsOwnLine` (spec example 1, also skeptic's g01/g02/g06 together) | FMT-BREAK-064 | `AssertRuleResult` | fails (header stays on one line) |
| HEL `HeaderWithEachElementOnItsOwnLineIsUnchanged` (example 2) | FMT-BREAK-064; FC-003 already-starts-a-line side | `AssertRuleResult` | passes |
| HEL `CommentBehindDirectiveStaysOnTheDirectivesLine` (example 3) | FMT-BREAK-064; FC-019/FC-021 | `AssertRuleResult` | fails |
| HEL `UsingBehindFileScopedNamespaceHeadStartsItsOwnLine` (example 4, g17) | FMT-BREAK-064 | `AssertRuleResult` | fails |
| HEL `UsingBehindExternAliasInNamespaceStartsItsOwnLine` (example 5, g16) | FMT-BREAK-064 | `AssertRuleResult` | fails |
| HEL `AttributeListBehindTheDirectiveTheReorderMakesLastStartsItsOwnLine` (example 6, g26 with two elements) | FMT-BREAK-064; FC-012 (using phase reorders first) | `AssertRuleResult` | fails |
| HEL `AttributeListBehindThreeReorderedDirectivesStartsItsOwnLine` (three directives; the input's first becomes last) | FMT-BREAK-064; matrix *Picking the last element* | `AssertRuleResult` | fails |
| HEL `AttributeListBehindTwoIdenticalDirectivesStartsItsOwnLine` | FMT-BREAK-064; FC-026 (same element twice) | `AssertRuleResult` | fails |
| HEL `ElementBehindTheDirectiveOnItsLineStartsItsOwnLine`, 9 rows: extern alias behind extern alias (g01), using behind extern alias (g02), `assembly:` behind extern alias (g03), `assembly:` behind using (g06, the reported cell), `module:` behind using (n3), `assembly:` behind using with a space in the gap, behind `global using` (g20), behind a using alias (g21), behind `using static` (g22) | FMT-BREAK-064; FC-016 | `AssertRuleResult` | fails, all 9 rows |
| HEL `AttributeListBehindAnAttributeListStartsItsOwnLine` (the `]` cause, g08/e7 in the full pipeline) | FMT-BREAK-064 | `AssertRuleResult` | passes |
| HEL `MultiLineAttributeListBehindUsingDirectiveStartsItsOwnLine` (n1) | FMT-BREAK-064; FC-027 multi-line form | `AssertRuleResult` | fails |
| HEL `AttributeListBehindUsingDirectiveStartsItsOwnLineAboveTopLevelStatements` (n4) | FMT-BREAK-064; FC-027 | `AssertRuleResult` | fails |
| HEL `ExternAliasesAndUsingBehindFileScopedNamespaceHeadStartTheirOwnLines` (n2, plus extern alias behind extern alias in a file-scoped namespace) | FMT-BREAK-064; FC-027 scope | `AssertRuleResult` | fails |
| HEL `ExternAliasesAndUsingInNamespaceStartTheirOwnLines` (block namespace, extern behind extern and using behind extern) | FMT-BREAK-064; FC-027 scope | `AssertRuleResult` | fails |
| HEL `UsingBehindExternAliasInNestedNamespaceStartsItsOwnLine` | FMT-BREAK-064; matrix *Parents*, nesting | `AssertRuleResult` | fails |
| HEL `CommentDirectlyBehindDirectiveStaysOnTheDirectivesLine` (n5, `;/* c */[` with no space) | FMT-BREAK-064; FC-021 | `AssertRuleResult` | fails |
| HEL `CommentBehindExternAliasStaysOnItsLine` (t05) | FMT-BREAK-064; FC-021 | `AssertRuleResult` | fails |
| HEL `AttributeListBehindEndOfLineCommentIsUnchanged` (t08) | FMT-BREAK-064; FC-021 end-of-line `//` | `AssertRuleResult` | passes |
| HEL `AttributeListBehindCommentLineIsUnchanged` (a `/* */` on a line of its own; the fixture carries the blank line above the comment that the blank-line phase writes today) | FMT-BREAK-064; FC-019 | `AssertRuleResult` | passes |
| HEL `AttributeListBehindPragmaDirectiveIsUnchanged` (t04) | FMT-BREAK-064; FC-005/FC-020 | `AssertRuleResult` | passes |
| HEL `AttributeListInsideConditionalGroupIsUnchanged`, rows `DEBUG` (active) and `false` (disabled text) | FMT-BREAK-064; FC-020 | `AssertRuleResult` | passes, both rows |
| HEL `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` (t03) | FMT-BREAK-064; FC-040 | custom: `FormatWithPipeline` under LF and CRLF; asserts that the using's line is exactly `using System;` and that the list follows on a later line; then `AssertSecondPassIsStable` | passes |
| RFU `AttributeListSharingTheLastDirectivesLineStaysBehindTheBlock` (FMT-USING-003 code-fix example, through `OrganizeUsingDirectivesInDocumentAsync`) | FMT-USING-003; FC-030 | `AssertOrganizes`, LF and CRLF | passes |
| RFU `UsingDirectiveSharingTheExternAliasesLineStaysThere` (block's leading edge: `extern alias X;using System.Text;` / `using System;` organizes to `extern alias X;using System;` / `using System.Text;`) | FMT-USING-003; FC-030 | `AssertOrganizes`, LF and CRLF | passes |
| RH7203 `CodeFixKeepsAttributeListBehindTheBlocksEnding` (FMT-USING-003 example on the code-fix surface) | FMT-USING-003; FC-007, FC-030 | `Verify` (one pass, re-analysis) | passes |

Every failing test was checked to fail on the expected-versus-actual difference of FMT-BREAK-064 and nothing else. In each case, the actual output equals the expected output except that the element stays on the line of the token in front of it (`/tmp/t2.log`). I also wrote each expected output of a failing test to `/tmp/exp2180` and ran `scripts/format.sh` on it. Today's formatter leaves every one of them unchanged (only the final newline is stripped). So every expected value differs from today's fixed point only in the split.

## Not covered, and why

- **Stacked `using` statements (shape B).** Dropped from the run (decision 1). No tests.
- **Existing tests that assert a changed output.** I ran `rg` over every test project, fixtures included, for a header element (extern alias, using, or `[assembly:`/`[module:` list) on the line of a preceding `;`. The only hits are using-behind-using cells, which FMT-USING-003 still decides and which are unchanged. One more hit is `RH5114…AnalyzerTests.NoDiagnosticForExternAliasDirectives`, which is analyzer-only and does not change. No existing test needs changing.
- **Already pinned, no new test (coverage-first).**
  - g04 (member behind extern alias): `OneLineClassBodyMembersFullPipelineTests.SeparatesTypeFollowingExternAlias`.
  - g07 (member behind using): `OneLineClassBodyMembersFullPipelineTests.SeparatesTypeFollowingUsingDirective`.
  - g05 (using behind using): `UsingDirectiveRequirementTests.SameGroupDirectivesSharingOneLineAreSplit` and the FMT-USING-003 rows of `UsingDirectiveOrderingRewriterTests`.
  - FMT-USING-007 block ending with a member behind: `UsingDirectiveRequirementTests.BlockEndingWithoutBlankLineIsKept`.
  - g15 (`{` then using, FMT-BREAK-002): left to that requirement's existing tests.
- **Directive on the same line as the gap.** Not possible: a directive must start its line, so the directive cells of *Trivia in a gap* exist only as "on a line of its own" (pragma, `#if` active and disabled).
- **Node-level entry points (FC-028).** `FormatNode` and `FormatNodeInDocumentAsync` on a namespace or a compilation unit are not covered. The change doc and the skeptic name whole-document formatting as the only caller that reaches the gap. No code fix formats a node that holds a header element: the RH72xx fixes go through `OrganizeUsingDirectivesInDocumentAsync`, which is covered above. Per `sdd/policy.md`, *Supported inputs*, an input no caller reaches needs no test.
- **FC-013 parity (RH5114, RH5501, RH5503).** None of these rules reports the shape before or after the change (skeptic, *Surfaces*), so the formatter's output is analyzer-clean either way. A `VerifyFormatter(source)` "analyzer-clean stays untouched" test would contradict FMT-BREAK-064, which changes analyzer-clean code on purpose (P11).
- **Fix All and one-pass convergence across several diagnostics.** The RH72xx fixes do not change. `RH7203`'s existing `GetFixAllScenario` covers Fix All. The new code-fix test checks one pass and re-analysis.
- **Unsupported shapes (FC-038 to FC-043).** No shape is declared unsupported. FC-038 still holds for the comment cells: they are formatted again by the second pass of `AssertRuleResult` and are not refused.
- **FC-006, FC-022 to FC-025, FC-029, FC-036, FC-045, FC-046.** Not reached: the change only places a line break in a header gap. It rewrites no expression, literal, name, member, or type, and it adds no analyzer-path walk.
- **FC-011 (hang) and FC-012 (blank-line or using phase undoing the break).** Covered by the second pass and the phase-alone check inside `AssertRuleResult`, and by the reorder tests (the using phase runs first).
- **The blank lines around the header.** These are out of scope (issue, FMT-BLANK). The tests assert today's blank lines unchanged: none is added by the split.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.HeaderElementLineStartTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterUsingDirectivesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests"
scripts/test.sh --project architecture
```

Results on this head:
- `HeaderElementLineStartTests` plus `ReihitsuFormatterUsingDirectivesTests`: 23 failed, 48 passed. The 23 failures are exactly the "fails" rows above.
- `RH7203`: 159 passed.
- Architecture: 282 passed. `RequirementCoverageTests` now finds FMT-BREAK-064 covered.

## Follow-up candidates

_None_ beyond the three in `00-lead.md`.
