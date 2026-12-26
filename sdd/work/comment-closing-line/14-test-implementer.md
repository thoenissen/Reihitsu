Role: test implementer
Commit: 4e5544932da3cf9a3a3f83a74cc88b177a928f76
Verdict: tests written

Decision 12 carried out in `CodeBehindCommentClosingLineTests`. Only names, documentation comments, and requirement tags changed; no input, expected output, or data row did, and no test was added.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LineBreakInFrontOfADocumentationCommentIsWrittenOnlyWhenCodeSharesItsLine` (was `SpecExampleDocumentationCommentBehindARemovedAccessorBlock`) | FMT-UNSUP-005 | `AssertRuleResult` | passes |
| `NoLineBreakIsWrittenInFrontOfADocumentationCommentWithoutCodeOnItsLine`, 4 rows (was `DocumentationCommentBehindARemovedAccessorBlockStaysBehindTheComment`) | FMT-UNSUP-005 | `AssertRuleResult` | pass |
| `OrdinaryCommentBehindTheClosingBraceKeepsTheAccessorBlock`, 2 rows (comment only: no longer "the other side" of the two above) | FMT-STRUCT-012 | `AssertRuleResult` | pass |

The first two no longer carry FMT-STRUCT-012, and their comments say that whether the block should be converted is open.

The other tests of 4bb12b9, read one by one, do not make the claim:

- `DocumentationOfTheMemberBehindAConvertedPropertyStartsTheLineBelowTheComment`: the documentation comment documents the member behind it, so it is no second trailing comment of the accessor.
- The RH3209 test pins that no fix is offered (SHARED-FIX-017).
- The using-directive tests (formatter, entry point, RH7203) convert no accessor block.

## Not covered, and why

Whether the block is to be kept when the second comment is a documentation comment: open by decision 12, and a follow-up candidate in `00-lead.md`.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~CodeBehindCommentClosingLineTests"
scripts/test.sh --project architecture
```

Results: Reihitsu.Formatter.Test 33 passed; Reihitsu.ArchitectureTests 368 passed, none failed. Run in a separate worktree on e4e7eab plus this change, so before the spec author's change of FMT-STRUCT-012 (13).

## Follow-up candidates

_None._
