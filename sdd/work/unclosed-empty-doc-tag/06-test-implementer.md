Role: test implementer
Commit: b281e8d
Verdict: reproduced

Tests for the input class of Decision 8: a start tag without an end tag that is the last thing in a `/** */` comment, directly in front of `*/`. They are in the three rule classes under `tests/Reihitsu.Analyzer.Test/Documentation/`: `RH8204DoNotUsePlaceholderElementsAnalyzerTests` (8204), `RH8202ValueTagMustNotBeUsedAnalyzerTests` (8202), `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests` (8107). `T` stands for the rule's tag. All three rules show the defect.

## Tests

"Red" fails on the unchanged code, "green" passes. Every test runs LF and CRLF, and a "no fix" test also `Parse` and `Diagnose`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| 8204, 8202, 8107 `VerifyNoCodeFixForStartTagDirectlyInFrontOfCommentEnd` (5 rows each; the first is the reproduction: behind a `<summary>`, alone in the comment, inside an unclosed `<remarks>`, with an attribute over two lines, inside an unclosed `<T>`) | SHARED-DOC-017, RH8204-003 / RH8202-004 / RH8107-007; FC-027 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | red |
| 8204, 8202, 8107 `VerifyFixAllLeavesStartTagDirectlyInFrontOfCommentEnd` (2 rows each: a closed `<T>` in front of the start tag; `<T><T/>*/`, where the outer tag comes to stand in front of `*/` only after the inner one is fixed) | SHARED-DOC-017; FC-008, FC-027 | `VerifyFixesKeepMarkedElements` | red |
| 8204 (2 rows), 8202, 8107 `VerifyNoCodeFixForStartTagWithWhiteSpaceInFrontOfCommentEnd` (a space in front of `*/`; for 8204 also a line break) | SHARED-DOC-017, RH8204-003 / RH8202-004 / RH8107-007; FC-003 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | green |
| 8204, 8202, 8107 `VerifyCodeFixForEmptyElementDirectlyInFrontOfCommentEnd` (`<T/>*/` keeps its fix) | SHARED-DOC-017; FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| 8204 `VerifyNoCodeFixForTagWithoutClosingTokenDirectlyInFrontOfCommentEnd` (`<T*/`) | SHARED-DOC-029, RH8204-003; FC-003 | same as the first | green |

The three classes: 451 cases, 21 failed, 430 passed. Of the 29 new cases, 21 are red and 8 green; the 422 earlier cases pass.

- Every red "no fix" case fails on `No code fix may be offered for the diagnostic at [...]`, after its marked spans matched.
- Every red Fix All case fails on the source text after the single fixes: the start tag is gone. Its Fix All arm has not run yet.

One earlier test changed in form only: the body of `VerifyFixAllLeavesElementWithRepairedTagUnchanged` in each class moved unchanged into the private method `VerifyFixesKeepMarkedElements`, which the new Fix All test shares (S4144 fails the build on two identical bodies). Its rows, tags, and assertions are the same.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `/** <summary>S</summary><placeholder>*/` | LF, CRLF | RH8204 fix | reproduced | `/** <summary>S</summary>*/`; expected no fix |
| `/** <summary>S</summary><value>*/` | LF, CRLF | RH8202 fix | reproduced | same |
| `/** <summary>S</summary><returns>*/` | LF, CRLF | RH8107 fix | reproduced | same |

The tests stop at the first failing arm, which is LF; the CRLF result is from `scripts/apply-fix.sh`.

## Not covered, and why

- A closed element directly in front of `*/`: pinned by `VerifyCodeFixInFrontOfCommentEndNextLineOrOtherText` (8202, 8107) and `VerifySpecificationExampleCodeFixForSlashOrAsteriskOnOneSideOfTagAlone` (8204).
- `/**<placeholder>*/` without a space: RH8204-004 already withholds the fix, because `*` stands on both sides.
- A start tag as the last thing in a `///` comment: its line break belongs to the element, and the existing tests for a missing end tag pin it.
- An end tag of another name in front of `*/`: the end tag is written, so the element is longer than its start tag; the existing tests for another name pin the condition.
- The line-break row and the `<T*/` test for RH8202 and RH8107: `rg "CanRewriteElement|CanRemoveElement" src --glob "*.cs"` shows that all three providers decide through `DocumentationCommentCodeFixUtilities.CanRewriteElement`.
- RH8309 and the formatter: outside Decision 8.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8204|FullyQualifiedName~RH8202|FullyQualifiedName~RH8107"
scripts/test.sh --project architecture
```

`architecture`: 368 passed, 0 failed.

## Follow-up candidates

_None._
