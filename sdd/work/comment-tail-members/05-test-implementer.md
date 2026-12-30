Role: test implementer
Commit: 87f020a
Verdict: tests written

141 new test cases: 107 fail and 34 pass on the unchanged code. The prompt held no intended fix. All tests are in `tests/Reihitsu.Analyzer.Test`, at the end of the `Tests` region of each rule's `RH####…AnalyzerTests` class.

## Tests

"Withheld" uses `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (LF and CRLF, modes `Parse` and `Diagnose`); "offered" uses `VerifyCodeFixWithEndOfLine` or `VerifyEachCodeFixWithEndOfLine` (exact text, LF and CRLF).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne`, one method in each of 31 classes (RH2001, RH3202, RH3203, RH3205 to RH3207, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, and the eleven attribute-placement rules); one data row per side and comment kind | SHARED-FIX-020; also RH2001-007, RH5110-006, RH5111-005, RH5113-005 in those classes and SHARED-ATTR-026 in the eleven; FC-016 | withheld | 95 rows fail; 3 pass (below) |
| RH5412 `NoFixIsOfferedWhereACommentOnSeveralLinesSeparatesTypesOfAFileAndOfANamespace`, `NoFixIsOfferedBehindATopLevelStatementAndACommentOnSeveralLines` (also in RH5505), `NoFixIsOfferedBehindANamespaceAndACommentOnSeveralLines` | SHARED-FIX-020 | withheld; the top-level ones `VerifyNoCodeFixIsOffered` with a console application, LF and CRLF | fail |
| RH5417 `NoFixIsOfferedInFrontOfTheCommentInATypeWrittenOnOneLine`, `NoFixIsOfferedBehindTheCommentInATypeWrittenOnOneLine`, `NoFixIsOfferedForAMemberOfAnExtensionBlock` | SHARED-FIX-020 | withheld | fail |
| RH5517 `NoFixIsOfferedForAnEnumMemberBehindACommaAndACommentOnSeveralLines` | SHARED-FIX-020, SHARED-ATTR-032 | withheld | fails |
| RH5417 `FixAllLeavesAMemberInFrontOfACommentOnSeveralLinesAndCorrectsTheOthers`, `FixAllSeparatesAMemberFromTheOneWhoseFixIsWithheld` | SHARED-FIX-020, SHARED-FIX-002; FC-008 | `Verify` with markup in the fixed state, LF and CRLF | fail (4 cases) |
| RH5517 `FixIsOfferedForAnEnumMemberTheCommentDoesNotSeparate` | SHARED-FIX-020, SHARED-ATTR-032 | offered | pass |
| RH5517 `FixIsOfferedForAnEnumMemberBehindACommentThatSharesNoLineWithTheMemberInFront` | SHARED-FIX-020 | offered | pass |
| RH3202 `FixIsOfferedWhereALineBreakOrAOneLineCommentSeparatesTheMemberFromTheOneBehindIt`; RH5113 `FixIsOfferedWhereTheMemberInFrontDoesNotShareTheLineOfTheComment`, `FixIsOfferedWhereALineCommentOrADirectiveEndsTheLineOfTheComment`; RH5513 `FixIsOfferedWhereALineBreakSeparatesTheCommentFromOneOfTheMembers` | SHARED-FIX-020; FC-003, FC-005, FC-019 | offered | pass |
| RH5417 `FixIsOfferedWhereTheCommentSeparatesTwoOtherMembers`, `FixIsOfferedWhereTheCommentSeparatesMembersOfTheListAround`; RH5110 `FixIsOfferedInFrontOfACommentOnSeveralLinesAndTheClosingBrace` | SHARED-FIX-020; FC-001 | offered | pass |
| RH5412 `FixIsOfferedBehindATokenOfNoOtherMemberAndACommentOnSeveralLines` (`;` of a file-scoped namespace, `using`, `]` of an assembly list); RH5505 `FixIsOfferedBehindAUsingDirectiveAndACommentOnSeveralLines` | SHARED-FIX-020 | offered | pass |
| RH5513 `FixIsOfferedForALocalFunctionNextToACommentOnSeveralLines`; RH5530 `FixIsOfferedForAnAccessorBehindACommentOnSeveralLines`; RH5111 `FixIsOfferedForAFieldInFrontOfACommentOnSeveralLinesAndAnotherField`; RH6024 `FixIsOfferedInAFieldInFrontOfACommentOnSeveralLinesAndAnotherField` | SHARED-FIX-020 | offered | pass |

- Every failing case was read: it fails because a fix is offered (or, for the two Fix All tests, applied) for a member SHARED-FIX-020 withholds.
- The helper stops at the first offered fix. The RH5412 type test (2 diagnostics), the RH5517 enum test (3), and the RH5417 accessor row (2) hold several; that each is offered today rests on handovers 03 and 04, not on these tests.
- The 3 withheld rows that already pass guard cells another requirement withholds: RH2001 behind either comment kind, RH3202 behind `/** */`.
- The Fix All tests set one Fix All iteration and 1 or 2 single-fix iterations, by the number of members that keep their fix. These counts have not been seen green, as no implementation exists.
- Four RH3209 and two RH3210 tests (`MultiLine…WithholdsFix`) now also carry `SHARED-FIX-020`; nothing else in them changed, and they pass.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **Existing tests that assert a changed output: none found.** I searched the classes of the 31 rules for a comment on several lines between code and code. The hits verify a withheld fix, verify no diagnostic (RH5110), or hold the comment in a gap of another list (two `FixKeepsTheClosingBraceOfATypeThatStartsBehindTheTail…` tests of RH5417) or between two other members.
- RH3209, RH3210, RH7101, both sides — pinned by the `WithholdsFix` tests of RH3209 and RH3210 and by the RH7101 comment tests (handover 03).
- Changed member in front of `/* */` where the fix edits the comment's first line — SHARED-FIX-017 withholds it today; pinned by its tests.
- RH5110 behind the comment — not reported (RH5110-006), pinned by its tests.
- RH5111 on an enum member in front of `, /** c⏎d */` or `, /* c⏎d */` — no fix is offered today, LF and CRLF (`scripts/apply-fix.sh`), while the same member without the comment is fixed. SHARED-FIX-020 says it does not apply there and no example shows an output, so no test asserts either result.
- An `extern alias` directive in front — needs a reference with an alias; the same class as the three tokens tested.
- RH5404 on empty structs, interfaces, records, and unions — same analyzer and fix as the tested empty class.
- Documentation mode `None` — no caller passes it to a code fix (`sdd/policy.md`, *Supported inputs*).
- U+0085 — one test with U+2028 (RH3202) covers a line break that is neither LF nor CRLF.
- Formatter stability and parity (FC-010 to FC-014, FC-028) — the formatter does not change and refuses the shape (FMT-UNSUP-026). Renames, semantics, and literals (FC-006, FC-018, FC-022 to FC-025, FC-036, FC-045) — a withheld fix writes nothing. FC-038 to FC-043 — no shape is declared. FC-046 — no walk was named by the change doc; the auditor can judge it on the diff.

Expected value corrected while writing: handover 03 abridges the RH5412 result behind `; /* c⏎d */ [System.Obsolete]` as `class E1;`. The full line starts in the column of the `[` (FMT-PIPE-017), as section 5 of the change doc shows for `class E;`; the test asserts that.

## Commands

```shell
scripts/test.sh --project analyzer --filter "Name~FixAllLeavesAMemberInFrontOfACommentOnSeveralLinesAndCorrectsTheOthers|Name~FixAllSeparatesAMemberFromTheOneWhoseFixIsWithheld|Name~FixIsOfferedBehindATokenOfNoOtherMemberAndACommentOnSeveralLines|Name~FixIsOfferedBehindAUsingDirectiveAndACommentOnSeveralLines|Name~FixIsOfferedForAFieldInFrontOfACommentOnSeveralLinesAndAnotherField|Name~FixIsOfferedForALocalFunctionNextToACommentOnSeveralLines|Name~FixIsOfferedForAnAccessorBehindACommentOnSeveralLines|Name~FixIsOfferedForAnEnumMemberBehindACommentThatSharesNoLineWithTheMemberInFront|Name~FixIsOfferedForAnEnumMemberTheCommentDoesNotSeparate|Name~FixIsOfferedInAFieldInFrontOfACommentOnSeveralLinesAndAnotherField|Name~FixIsOfferedInFrontOfACommentOnSeveralLinesAndTheClosingBrace|Name~FixIsOfferedWhereALineBreakOrAOneLineCommentSeparatesTheMemberFromTheOneBehindIt|Name~FixIsOfferedWhereALineBreakSeparatesTheCommentFromOneOfTheMembers|Name~FixIsOfferedWhereALineCommentOrADirectiveEndsTheLineOfTheComment|Name~FixIsOfferedWhereTheCommentSeparatesMembersOfTheListAround|Name~FixIsOfferedWhereTheCommentSeparatesTwoOtherMembers|Name~FixIsOfferedWhereTheMemberInFrontDoesNotShareTheLineOfTheComment|Name~NoFixIsOfferedBehindANamespaceAndACommentOnSeveralLines|Name~NoFixIsOfferedBehindATopLevelStatementAndACommentOnSeveralLines|Name~NoFixIsOfferedBehindTheCommentInATypeWrittenOnOneLine|Name~NoFixIsOfferedForAMemberOfAnExtensionBlock|Name~NoFixIsOfferedForAnEnumMemberBehindACommaAndACommentOnSeveralLines|Name~NoFixIsOfferedInFrontOfTheCommentInATypeWrittenOnOneLine|Name~NoFixIsOfferedWhereACommentOnSeveralLinesSeparatesTypesOfAFileAndOfANamespace|Name~NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne"
scripts/test.sh --project analyzer --filter "Name~WithholdsFix"
scripts/test.sh --project architecture
```

The architecture project passes (368 of 368), `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

_None._
