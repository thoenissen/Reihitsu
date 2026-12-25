Role: spec author
Commit: 0fc8a0f (production code as on `main`)
Verdict: spec written

The worklist of `00-lead.md` is done. No intended behavior changes, and the change doc is unchanged. `05-spec-author.md` stays valid; this handover adds to it.

## Changed requirements

- **SHARED-CASING-010 — Fix All skips names that would collide with each other** — clarified (decision 10): a reported name counts as a member of its group also when its own fix is withheld for the text of a document (SHARED-FIX-012, SHARED-FIX-015, SHARED-FIX-017). New example with a comment on the line of `Total`.
- **RH5104-008** — first example corrected: `O`, `_c`, and `N` each stand last in a type of their own, so the comments behind them document nothing and are reported. The input is now that of `NoFixIsOfferedWhereTheCommentWouldBecomeDocumentation`, with `O` and `P` in the other order.
- **RH5110-006** — second example corrected: `class C<T>` and `M<U>`, whose `where` is not reported, are gone from it. A new block shows what they stood for, `class C<T> /* c */ where` and `void M<U>() /* d */ where`: reported, no fix (SHARED-FIX-017).
- **SHARED-FIX-017** — marks corrected: RH5103 marks the whole `if` statement, in the input and in the result; RH8401 marks only the `///`.

`Uses` gains SHARED-FIX-012, SHARED-FIX-015, and SHARED-FIX-017 in `casing.md`, and SHARED-FIX-017 in `RH5110.md`.

## Examples for the tests

- SHARED-CASING-010, the new example. The tests being written in `RH4107ProtectedFieldCasingAnalyzerTests` already hold it (`FixAllSkipsAGroupWhoseMemberSharesItsLineWithAComment`).
- No other test has to change. `VerifyCommentBehindTheFirstTokenDoesNotStopTheReportAndWithholdsTheFix` already covers the new block of RH5110-006.

## Examples checked

- **Every C# block this branch adds or changes in the specs and the change doc** (335 before the corrections, 338 after): `apply-fix.sh --diagnostics-only` for each marked rule, and for the rule of an analyzer spec also where nothing is marked, LF spans compared with the marks. Of 78 rules, only the four reported examples differed. One further difference, for RH5603, came from an extra line break at the end of the fixture; without it, the marks match.
- **After the corrections**: RH4107, RH5002, RH5103, RH5104, RH5110, RH5603, and RH8401 run again, no difference. The rules the corrections do not touch were not run again.
- **SHARED-FIX-017, `M`**: RH5002 also reports the `if`, as the text says.
- **RH5110-006, second example, and SHARED-FIX-017, the RH8401 fix** (`apply-fix.sh`, LF and CRLF): the results equal the spec.
- **Not built yet**: `main` still offers a fix for the new block of RH5110-006 and for `Total` in the new example of SHARED-CASING-010. The Fix All result of that example was not run: `apply-fix.sh` applies single fixes.
- **`compile-fixture.sh`**: all changed blocks of RH5104 and RH5110, the new SHARED-CASING-010 example, and the RH8401 example compile.
- **`scripts/test.sh --project architecture`**: 368 of 368 pass, with the corrected specs and the tests of 0fc8a0f.

## Output questions

_None._

## Internal choices

- **SHARED-CASING-010 names only the three requirements that withhold for the text of a document.** A name whose own rename is unsafe (SHARED-CASING-009) is left out: decision 10 does not cover it, and the code today compares the renames in document order there. Alternative: "whatever withholds it", which would claim more than was decided.
- **The cross-reference goes one way**, from SHARED-CASING-010 to the withholding requirements. "As usual" in SHARED-FIX-015 and SHARED-FIX-017 already includes the skipped group. Alternative: a sentence in each of the three.

## Follow-up candidates

_None._
