Role: test implementer
Commit: 9126eec
Verdict: tests written

Repair round 1, findings #1 and #2 of `09-auditor.md`. Five new tests, one per rule, all green on the unchanged production code; five reworded test summaries. No existing assertion changed. The prompt carried no intended fix; the suggested changes in `09-auditor.md` were read as suggestions.

## Tests

All classes are in `tests/Reihitsu.Analyzer.Test/Documentation/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8102 `VerifyParameterElementIsNotReportedInCommentsWithoutDocumentationEntry` | RH8102-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8103 `VerifyUnnamedParameterElementIsNotReportedInCommentsWithoutDocumentationEntry` | RH8103-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8109 `VerifyTypeParameterElementIsNotReportedInCommentsWithoutDocumentationEntry` | RH8109-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8110 `VerifyUnnamedTypeParameterElementIsNotReportedInCommentsWithoutDocumentationEntry` | RH8110-001, SHARED-DOC-020 | `Verify(source)` | green |
| RH8202 `VerifyValueElementIsNotReportedInCommentsWithoutDocumentationEntry` | RH8202-001, SHARED-DOC-020 | `Verify(source)` | green |

## Findings

- **#1 (FC-017): resolved.** Each new source holds the same element, one the tested rule judges, in front of a namespace, an accessor, a parameter, and a local function (not reported), and in front of the class between them (reported once, the control). All 20 cells of rule and place are covered. The five specification-example tests stay as they are.
- **#2 (FC-031): resolved.** The five RH8202 summaries the finding names now say what the test checks. The other RH8202 summaries that end in "and removed by the code fix" read correctly and are unchanged.

## Proof that the new tests can fail

In a temporary worktree at 9126eec, since removed, the five rules were made to check `NamespaceDeclaration`, `GetAccessorDeclaration`, `Parameter`, and `LocalFunctionStatement` too: the kinds added to `DocumentationEntryKinds`, and the `MemberDeclarationSyntax` conditions relaxed. Each new test then failed with one diagnostic expected and five reported, on the class and on each of the four places. Under the same mutation the five specification-example tests reported 2 (RH8102), 1 (RH8103), 1 (RH8109), 0 (RH8110, still green), and 2 (RH8202), as finding #1 states.

## Scenarios (bug fix)

_N/A._ (behavior change)

## Not covered, and why

- **CRLF** — the analyzers report whole XML elements and read no line breaks or columns, and no layout is involved.
- **The RH8202 fix** — it is offered on a diagnostic only, and the new test expects none in the four places; the fix on types is pinned by `VerifyDiagnosticForValueElementOnEveryKindOfType`.
- **Further forms of the four places** (file-scoped namespace, the other accessor kinds) — SHARED-DOC-020 names the four places, and one form of each is tested, as in its example.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH8102|FullyQualifiedName~.RH8103|FullyQualifiedName~.RH8109|FullyQualifiedName~.RH8110|FullyQualifiedName~.RH8202"
scripts/test.sh --project architecture
```

Results: analyzer 157 passed, 0 failed; architecture 367 passed, 0 failed.

## Follow-up candidates

_None._
