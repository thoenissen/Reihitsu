Role: test implementer
Commit: 2c7d4be
Verdict: tests written

No intended fix, cause, or hoped-for verdict was in the prompt. This run adds the one test that 04-test-implementer.md left open and 06-implementer.md describes.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MisplacedCommentUtilitiesTests.CommentPositionRulesHoldEveryCommentPlacementRuleOnce` (`tests/Reihitsu.Analyzer.Test/Core/`, new class) | SHARED-FIX-019 | reflection over the `Reihitsu.Analyzer` assembly | green |

The test compares the types in `MisplacedCommentUtilities.CommentPositionRules` with every non-abstract class derived from `CommentPositionAnalyzerBase`, at any depth. It fails, naming the types, when a rule is missing, when a listed type is not one of these classes, or when a rule is listed twice.

Shown red with temporary edits of the list, each reverted:

| Edit | Result |
|---|---|
| RH5043 removed from the list | fails: "Comment-placement rules missing from the list.", actual `RH5043CommentsMustNotBePlacedInsideBaseListAnalyzer` |
| RH5043 listed twice | fails: "Comment-placement rules listed more than once.", same type named |

The second edit ran before a redundant fourth assertion (the assembly holds at least one such rule) was removed; the first was run again on the committed test.

## Not covered, and why

- **RH5048:** it does not derive from `CommentPositionAnalyzerBase`, so the test does not see it, and would not see another comment-placement rule written without that base class.
- **A listed type that is not such a rule:** its assertion was not shown red; no such type exists that the list's element type admits.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~MisplacedCommentUtilitiesTests"
scripts/test.sh --project architecture
```

Results in Debug: 1 passed; architecture: 368 passed (before the redundant assertion was removed).

## Follow-up candidates

_None._
