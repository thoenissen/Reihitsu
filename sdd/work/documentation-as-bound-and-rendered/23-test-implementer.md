Role: test implementer
Commit: f239aaf
Verdict: tests written

Repair round 1, rows 17 and 18 of *Decisions taken*: members, nested types, and extension declarations inside a part marked `[GeneratedCode]`, and the example of entry 7 of the change doc. No production code changed. The prompt carried no intended fix or hoped-for verdict.

## Tests
All are new, in `PartialTypeDocumentationTests`, on `VerifyRule` with LF and CRLF. 33 rows, all green on this head.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyElementWithoutTextInsidePartWithGeneratedCodeAttributeIsNotReported`, 9 rows: the 7 of `ElementsWithoutText`, and RH8106 written and with an `<include>` in it. The same members and nested types stand in the marked part of one type and in the hand-written part of another, where each is reported | SHARED-DIAG-001, RH8030-001, RH8030-003, RH8104-001, RH8106-001, RH8111-001 | `VerifyRule` | green |
| `VerifyElementWithoutTextOnPartOfNestedTypeIsReportedOnlyInHandWrittenPart`, 7 rows: a nested partial type with a part inside a marked outer part, and one with a marked part inside a hand-written outer part; the hand-written nested part next to each is reported | SHARED-DIAG-001, SHARED-DOC-026, RH8030-001, RH8030-003, RH8104-001, RH8111-001 | the same | green |
| `VerifyElementWithoutTextOnExtensionInsidePartWithGeneratedCodeAttributeIsNotReported`, 12 rows: the 9 on the method of an extension declaration, and RH8031 on the declaration itself, written, with an `<include>` in the summary, and with a top-level `<include>`. The declaration stands in the marked part, in the hand-written part, and in both parts for the same receiver | SHARED-DIAG-001, RH8030-001, RH8030-003, RH8031-002, RH8104-001, RH8106-001, RH8111-001 | the same | green |
| `VerifyDeclarationsWithoutTextInPartsWithGeneratedCodeAttributeAreNotReported`, 5 rules: the example of entry 7, unchanged | SHARED-DIAG-001, SHARED-DOC-026 | the same | green |

## Red before the change
Run in temporary clones, now deleted, each with its own timing log. The new test file was copied over the code of the state. `VerifyRule` stops at its first failure, which was under LF.

| State | Result | Number of reports |
|---|---|---|
| Branch before f61d00e (78f6469) | 33 red | In the first test exactly twice the expected number: 34 for 17, 16 for 8, 8 for 4, 10 for 5. In the second 7 for 3, in the third 4 for 2, in the example the table below |
| `main` (efa8bef) | 33 red | Written elements, and RH8031 with a top-level `<include>`: as above. The other rows with an `<include>`: 0, because `main` reports no included text on hand-written code either |

## The example of entry 7
It compiles without errors. No output differs from what the entry says, *Before* or *After*.

| Diagnostic | `main` (efa8bef), observed | This head |
|---|---|---|
| RH8030 | the 3 summaries of `Buffer`, `Count`, and `Entry` | none |
| RH8111 | `<typeparam>` of `Buffer` and `Count` | none |
| RH8104 | `<param>` of `Buffer` and `Count` | none |
| RH8106 | `<returns>` of `Count` | none |
| RH8031, block of `string` | on `<summary>` | none |
| RH8031, block of `int` | on the `extension` keyword, as the spec author inferred | none |

The branch before f61d00e reported the last one on the `<include>` element.

## Not covered, and why
- The part itself: pinned by the tests of `21-test-implementer.md`.
- A marked type of one part, and a marked member: the compiler hides these reports. Checked for a partial method with `[GeneratedCode]` on its defining or implementing part, written and included, RH8030 and RH8106, with a scratch test (removed): no report on `main` or on this head.
- RH8031 on the keyword of an extension declaration without any summary in a marked part: not about text. It belongs to the candidate already listed in `00-lead.md`.
- Code-fix, formatter, and cost classes: the rules have no code fix, no formatter phase is touched, and the implementer ran the cost tests on this code (`22-implementer.md`).

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests|FullyQualifiedName~DocumentationTextTests"
scripts/test.sh --configuration Debug --project architecture
```

332 passed, 0 failed; architecture tests 368 passed, 0 failed.

## Follow-up candidates
_None._
