Role: test implementer
Commit: 91deb5d (guards 1 and 2), b667207 (generated parts)
Verdict: tests written

Repair round 1, the three guards of `20-implementer.md`, *Disputed tests or scope*. Guards 1 and 2 are pinned for all five rules. The output of guard 3 contradicts the specs; row 17 of *Decisions taken* in `00-lead.md` decides that the specified output holds, and the tests of the second commit ask for it. They are red until the implementer has run. No production code changed. The prompt carried no intended fix or hoped-for verdict.

## Tests
All are new. The first two are in `DocumentationTextTests`, the others in `PartialTypeDocumentationTests`. No existing test asserts a report of RH8030, RH8104, or RH8111 on a part with the attribute, so none was changed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyIncludeInOtherLetterCaseDoesNotCountNextToInclude`, 5 rules; each with 4 contents without text and 2 with text | SHARED-DOC-010, SHARED-DOC-014, SHARED-DOC-024 | `VerifyRule`, LF and CRLF | green |
| `VerifyLineStartOfBlockCommentIsNoTextNextToInclude`, 5 rules and 3 line starts (`*` on every line, `*` on some lines, `**` on every line); each with 3 contents without text, among them a line start in an attribute value, and 2 with text, one of them a `*` that is brought in | SHARED-DOC-010, SHARED-DOC-014 | the same | green |
| `VerifyElementWithoutTextOnPartWithGeneratedCodeAttributeIsNotReported`, 7 rows: RH8030 with a written summary, one with an `<include>` in it, and a top-level `<include>`; RH8104 and RH8111 with a written element and one with an `<include>` in it. The marked part stands behind and in front of the hand-written one, and in a third type the hand-written part has the same element and is reported | SHARED-DIAG-001, SHARED-DOC-026 | the same | red, all 7: 4 reports instead of 1 |
| `VerifySummaryWithoutTextOnPartWithGeneratedCodeAttributeOfEveryKindIsNotReported`, RH8030 on a struct, interface, record, record struct, and union | SHARED-DIAG-001, SHARED-DOC-026 | the same | red: 10 reports instead of 5 |
| `VerifyElementWithoutTextOnHandWrittenPartIsReported`, the same 7 rows: the hand-written part next to a marked one with text, the second part without the attribute, and both parts without it | RH8030-001, RH8030-003, RH8104-001, RH8111-001 | the same | green, all 7 |

The red tests fail under LF first, so they have not run under CRLF. All their surplus reports stand on marked parts.

## Each guard taken out
Run in a temporary clone, now deleted, with its own timing log. `VerifyRule` stops at its first failure, which was under LF.

| Guard | How it was taken out | Result with it | Result without it |
|---|---|---|---|
| 1, `<Include>` next to `<include>` | the call of `HasIncludeInOtherLetterCase` | 5 green | 5 red, one per rule: 4 reports expected, 0 found |
| 2, `*` at a line start | the `Replace` in `HasOnlyElementsWithText` | 15 green | 10 red, two per rule: 3 reports expected, 0 found. The 5 rows with `*` on every line stay green, because the compiler drops that `*` |
| 3, generated part | `GetKeptDocumentation` returns `GetExpandedDocumentation`, for a partial type that of the hand-written parts | the probe below | the probe below |

Each guard was taken out alone, and the tests of the other one stayed green.

## Decided: reports on a `[GeneratedCode]` part of a partial type

The implementer's third input is a part marked `[GeneratedCode]`, and the code reports it. SHARED-DIAG-001 says that nothing is reported in code marked with the attribute, SHARED-DOC-026 names such a part as generated code, and the maintainer's decision in `sdd/changes/2026-12/documentation-as-compiled.md` (*Documentation in a generated part does not count*) says that it "is not reported". So the specified output is no report, and a test of today's output would fix a deviation in place.

Observed with a scratch test (removed), LF, for the marked part next to a hand-written part `C<T>(int a)` with a summary. The specified number of reports is 0 in every row:

| Comment of the marked part | Rule | `main` (merge base) | Branch | Branch without guard 3 |
|---|---|---|---|---|
| `<summary></summary>`, `<param name="a"></param>`, `<typeparam name="T"></typeparam>` | RH8030, RH8104, RH8111 | 1 each | 1 each | 1 each |
| top-level `<include>` that brings in `<summary></summary>` | RH8030 | 0 | 1 | 0 |
| `<include>` that brings in `<para/>` inside `<summary>`, `<param>`, or `<typeparam>` | RH8030, RH8104, RH8111 | 0 | 1 each | 0 |

- The written row is the known deviation in `squad/deferred/generated-code-attribute-partial-type-local-function.md`, seen there for RH2009.
- The reports in the last two rows do not occur on `main`; this run adds them.
- Guard 3 changes a verdict only on the marked part itself. The documentation of the hand-written parts always holds that of a hand-written part, so when all its elements have text, that part's do too. RH8031 and RH8106 are not reached: they check no types.

Taking out guard 3 alone does not satisfy the new tests: the written elements are still reported, and so is an included one next to a hand-written part with an element without text.

## Not covered, and why
- Guard 3 as it is: no test asks for a report on a marked part.
- A member or a nested type inside a marked part: the decision names the part's own elements. Not examined.
- A part in a generated file: the compiler already leaves it out (SHARED-DIAG-001).
- An `<Include>` alone in an element, and an `<include>` alone: pinned by `VerifyIncludeInsideAnElementCountsByWhatItBringsIn`.
- A `*` inside an `<include>` element that the compiler leaves in place: SHARED-DOC-010 does not cover it.
- Code-fix and formatter classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~DocumentationTextTests|FullyQualifiedName~PartialTypeDocumentationTests"
scripts/test.sh --configuration Debug --project architecture
```

Both classes: 291 passed, 8 failed, the red ones above. Architecture tests: 368 passed, 0 failed. The second commit also rewrites the test data of guard 2 without query syntax, because the first one brought in a warning RH3007; the rows are the same.

## Follow-up candidates
_None._ Row 17 brings the reports that `main` has for these three rules into this run.
