Role: test implementer
Commit: f573ba9 (parent of the commit that carries the tests and this handover)
Verdict: tests written

Four rows added, all green on the unchanged code. No production code and no existing expected value changed. The prompt expected green; the values come from the *The spaces* bullet of FMT-USING-006 and agree with the table in `13-spec-author.md`.

## Tests

All rows belong to `UsingDirectiveDocumentationCommentTests.SpacesInFrontOfACommentThatMovesAwayGoWithIt`, thoenissen/Reihitsu#962.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Row `Several spaces in front of each of two comments that move only`: `    /** a */   /** b */// c` leaves ` // c` | FMT-USING-006 | `AssertRuleResult` | green |
| Row `Several spaces in front only, ordinary comments on both sides`: `    /* x */   /** a */// c` leaves `    /* x */ // c` | FMT-USING-006 | `AssertRuleResult` | green |
| Row `Several spaces in front of the first of two ordinary comments only`: `    /* x *//** a */// c` leaves `    /* x */// c` | FMT-USING-006 | `AssertRuleResult` | green |
| Row `Several spaces in front only, ordinary comment between two that move`: `    /** a *//* b *//// c` leaves ` /* b */` | FMT-USING-006 | `AssertRuleResult` | green |

## Not covered, and why

- The four texts through the RH7207 fix: not asked for; the fix writes the output of the same phase (FMT-PIPE-030).
- The rows were not seen red: the code they test (86b40fc) was there before them.

## Commands

`scripts/test.sh --project formatter --filter "FullyQualifiedName~UsingDirectiveDocumentationCommentTests"`: 46 passed. The architecture tests were not run.

## Follow-up candidates

_None._
