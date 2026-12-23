Role: spec author
Commit: e76a113
Verdict: spec written

Amendment of the draft in 02-spec-author.md. Change doc: `sdd/changes/2026-12/spacing-next-to-comments.md`, now `Accepted`: every visible change it lists has a maintainer answer (1 to 5). No intended fix, cause, or hoped-for verdict was in the prompt.

## Changed requirements

Only what this amendment changed; the list in 02-spec-author.md holds for the rest.

- SHARED-SPACING-001 — reason is the maintainer's rule (a spacing rule is about the whitespace between code, a comment counts like whitespace there); every whitespace character belongs to the run, a form feed included; example extended with the clean forms of answer 3 — changed
- SHARED-SPACING-002 — example also shows the comment in front of the comma — clarified
- RH6002-004 — reason follows answer 3, examples follow answers 3 to 5 — clarified
- RH6002-006 — examples for `/** */` and for a space between a comment and the comma — clarified; the requirement is no longer open
- RH6003-001, RH6011-001, RH6012-001 — the run "follows code on the same line" and the token before ends on that line (decision 1) — changed back to `main`'s text without its comment clause
- RH6008-001 — "when the bracket is on the line on which the token before it ends" (decision 1) — changed back to `main`'s text without its comment clause

`shared/spacing-next-to-comments.md` has a new non-goal: whether a comment stands too close to the code next to it. The change doc's RH6002 blocks hold the `/** */` commas (decision 2), and its decisions hold answers 3, 4, and 5.

## Examples for the tests

The list in 02-spec-author.md is still complete. SHARED-SPACING-001, SHARED-SPACING-002, RH6002-004, and RH6002-006 have new example lines. For decision 1, `M(a, b)\f ;`, `v[0\f ]`, `List\f <int>`, and `List<int\f >` (`\f` is a form feed) are reported today and must stay reported; `M( \f/* c */ a)` must not be.

## Existing tests that change

This list replaces the paragraph "Existing tests that pin the old reports are tagged …" in 02-spec-author.md, which was wrong, and it completes the list in 03-skeptic.md. It comes from a scan of the RH6001 to RH6024 tests, the formatter tests of these rules, and the shared helper tests in `Reihitsu.Analyzer.Test` and `Reihitsu.Core.Test`, for a marked diagnostic next to a comment. The tests were read, not run against an implementation. `+CRLF` means that the `…CarriageReturnLineFeed` twin changes too.

Go red, 39 tests. **No tag** marks the 19 that no requirement tag points to:

| Class | Tests |
|---|---|
| RH6001 | `VerifyCommentAloneDoesNotSeparateKeywordAndFixInsertsSpaceBeforeComment` |
| RH6002 | `VerifyBlockCommentAfterCommaIsNormalized` |
| RH6003 | `VerifyFixIsNotOfferedForSameLineSemicolonWithPrecedingComment` +CRLF; **no tag:** `VerifyFixIsNotOfferedForContinuationLineSemicolonWithPrecedingComment` +CRLF |
| RH6005 | `VerifyCommentAloneAfterOperatorKeywordIsDetectedAndFixed` |
| RH6008 | `VerifyFixIsNotOfferedForSameLineClosingBracketWithPrecedingComment` +CRLF |
| RH6009 | `VerifyOpeningBraceAfterBlockCommentIsDetectedAndFixed`, `VerifyEveryBraceOfTheRequirementExampleIsReported`, `VerifyTheRequirementFixExampleIsFixed` |
| RH6010 | `VerifyClosingBraceAfterBlockCommentIsDetectedAndFixed`, `VerifyEveryBraceOfTheRequirementExampleIsReported`, `VerifyTheRequirementFixExampleIsFixed` |
| RH6011 | `VerifyCommentBeforeOpeningGenericBracketDoesNotBroadenDiagnosticSpan`, `VerifyFixIsNotOfferedForSameLineOpeningGenericBracketWithPrecedingComment` +CRLF; **no tag:** `VerifyFixIsNotOfferedForContinuationLineOpeningGenericBracketWithPrecedingComment` +CRLF, `…WithPrecedingCommentOnTypeParameterList` +CRLF |
| RH6012 | `VerifyFixIsNotOfferedForSameLineClosingGenericBracketWithPrecedingComment` +CRLF; **no tag:** `VerifyFixIsNotOfferedForContinuationLineClosingGenericBracketWithPrecedingComment` +CRLF |
| RH6014 | **no tag:** `VerifyFixIsNotOfferedForSameLineClosingAttributeBracketWithPrecedingComment` +CRLF, `VerifyFixIsNotOfferedForContinuationLineClosingAttributeBracketWithPrecedingComment` +CRLF |
| RH6014, formatter tests | **no tag:** `VerifyDocumentationCommentBeforeClosingBracketStaysAnalyzerClean` — in neither earlier list. Its input marks `/** why */{\|#0: \|}]`; only the expected diagnostic goes, the formatter output stays |
| RH6015 | **no tag:** `VerifyFixIsNotOfferedForSameLineNullableTypeSymbolWithPrecedingComment` +CRLF, `VerifyFixIsNotOfferedForContinuationLineNullableTypeSymbolWithPrecedingComment` +CRLF |
| RH6017 | **no tag:** `VerifyFixIsNotOfferedForSameLineIncrementWithPrecedingComment` +CRLF |
| RH6021 | `VerifyUnspacedBaseListAndConstructorInitializerColonsAreReported` (only its `class E`), `VerifyFixIsNotOfferedWhenCommentIsInRewrittenGap` |

Stay green and prove nothing afterwards, because they hand the fix a location the analyzer no longer reports; each should assert that nothing is reported:

- RH6006 `VerifyFixIsNotOfferedWhenSpaceSeparatesAComment`
- RH6016 and RH6021 `VerifyNoActionIsOfferedWhenCommentIsInFlaggedGap`

The comment cases of `RemoveWhitespaceRunCodeFixProviderBaseTests` keep their value as tests of the base class.

Must stay as they are: the comment on a later line of the gap (RH6006, RH6007, RH6013, RH6018 to RH6020, RH6022), RH6016 `VerifyCommentOnUnreportedSideKeepsFix` and `VerifyFixRemovesWhitespaceOnEachReportedSideOnly`, and RH6021 `VerifyOnlyLeadingSideIsFixedWhenStrayDocumentationCommentEndsTrailingSide`.

Tags: RH6003, RH6008, RH6011, and RH6012 no longer use SHARED-WS-002, so their tests drop that tag, RH6003 `VerifyFixIsOfferedWhenACommentFollowsTheSemicolon` included. RH6006 covers both halves of it.

## Examples checked

Every `csharp` block of the change doc, the shared spec, RH6002, RH6003, RH6008, RH6011, and RH6012 (41 files, marks removed):

- `scripts/compile-fixture.sh`: 38 compile. The first block of the change doc has CS9401 only (needs `/unsafe`). The two directive blocks of RH6002-006 are parsed only: CS1001, CS1026, CS1031, because `FEATURE` is not defined, as the text says.
- `scripts/apply-fix.sh --diagnostics-only`, RH6001 to RH6024, LF and CRLF alike: the marks match today's reports, except that each unmarked token next to a comment is reported today, which is this change; that the comma of the directive block is not reported without `FEATURE`; and that three spaces in RH6002 and RH6008 examples belong to other rules (RH6007, RH6008, RH6014).
- `scripts/apply-fix.sh RH6002`: gives both RH6002 "before" results of the change doc, `/** */` lines included.
- The form-feed inputs above are reported by RH6003, RH6008, RH6011, and RH6012 today.
- `scripts/format.sh`: `M(a /* c */ , b)` gives `M(a /* c */, b)`, as the change doc says.
- **Not runnable yet:** the "after" fix results of RH6002-006 and SHARED-SPACING-002 compile, but no code produces them today.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because SHARED-SPACING-001 and SHARED-SPACING-002 have no test yet.

## Output questions

_None._ Question 1 of 02-spec-author.md is answered by answers 4 and 5.

## Internal choices

- The form feed is decided in SHARED-SPACING-001 (it belongs to the run) instead of in each rule's spec; the alternative was a sentence in every spec whose rule reports spaces and tabs only.
- `Code owners` of the shared spec stays `—` until the shared type of decision 3 exists; whoever adds the type adds it there and in `sdd/specs/README.md`.

## Follow-up candidates

_None._ For the lead: on this branch the formatter writes `M(/* c */ a, b)`, a clean form of answer 3, as `M(/* c */a, b)`. No spacing rule reports either form after this change, and the change doc does not touch the formatter. `00-lead.md` says that thoenissen/Reihitsu#2445 changes this place; that branch was not run here.
