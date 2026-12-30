Role: test implementer
Commit: 39375a3b
Verdict: tests written

Repair round 1, the three findings of `09-spec-checker.md`. Only `[Requirement]` attributes were removed: no row, assertion, name, or body changed.

## Findings

| # | Re-derived | Done |
|---|---|---|
| 1 | Holds. Every `;` in the six rows is one of a `for` header, whose joins FMT-BREAK-051 leaves to FMT-BREAK-041 and FMT-BREAK-099; the method keeps both tags. | Removed `FMT-BREAK-051` from `AuthoredLineBreaksBetweenThePartsOfAHeaderThatFitsAreJoined`. `StatementSemicolonJoinTests` covers the requirement, and its `SemicolonOfAForHeaderIsNotAStatementsSemicolon` covers the `for` header side of the condition. |
| 2 | Holds. No directive line in the rows of the three parts ends in whitespace. | Removed `FMT-CLEAN-011` from the active parts without and with a text of their own, and from the inactive part without one. |
| 3 | Holds. The one row marks every tab as reported, and the helper for active directives adds no other tab. `FMT-TAB-003` stays: the row checks its sentence that text behind an `#endregion` is no comment, also when it starts with `//`. | Removed `RH5601-002` from the active region part. |

The other five parts keep `FMT-CLEAN-011`. The end-of-line, inactive text, and file-based program parts verify its sentence that the preparation phase turns a tab behind the last token into four spaces and keeps one at the end of a text. For the two region parts the case is weaker: they show only the exception, that a region's text is none of these texts. The finding accepts them, so they are unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ForHeaderLayoutTests.AuthoredLineBreaksBetweenThePartsOfAHeaderThatFitsAreJoined` | FMT-BREAK-099, FMT-BREAK-017, FMT-BREAK-041, FMT-BREAK-056, FMT-BLANK-019 | `AssertRuleResult` | green |
| `RH5601UseTabsCorrectlyFormatterTests`, active without and with a text of their own, inactive without one | RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003 | `VerifyReportedTabsOfActiveDirectives`, `VerifyReportedTabsOfInactiveDirectives` | green |
| The same class, active region | RH5601-001, FMT-TAB-002, FMT-TAB-003, FMT-CLEAN-011 | `VerifyReportedTabsOfActiveDirectives` | green |

## Not covered, and why

No new test: each removed tag still stands on other tests, among them `StatementSemicolonJoinTests` (FMT-BREAK-051), `DirectiveLineEndWhitespaceTests` (FMT-CLEAN-011), and `RH5601UseTabsCorrectlyDirectiveTests` (RH5601-002). `RequirementCoverageTests` passes in the architecture run.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5601UseTabsCorrectlyFormatterTests"`: Failed: 0, Passed: 47, Skipped: 0, Total: 47
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ForHeaderLayoutTests"`: Failed: 0, Passed: 65, Skipped: 0, Total: 65
- `scripts/test.sh --project architecture`: Failed: 0, Passed: 368, Skipped: 0, Total: 368

## Follow-up candidates

_None._
