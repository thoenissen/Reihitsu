Role: spec author
Commit: 1511a3823af6962f6d3dd10941bd58b6d1463c5a
Verdict: change doc written

Reworked to the maintainer's answers (1A, 2C, 3B) and to decisions 2, 3, and 4. Change doc: `sdd/changes/2026-12/rh5022-comment-behind-brace.md`, `Accepted`, answers under `Decisions`. It replaces the draft that `01-spec-author.md` describes.

## Changed requirements

- SHARED-BLANK-010 — A comment behind an opening brace belongs to the brace's line — added. The one statement of when a brace ends its line and which line lies directly below it (decisions 2 and 3).
- SHARED-BLANK-005 — A blank line precedes each region directive — changed: a brace with a comment behind it exempts the directive too; a comment on a line of its own does not.
- RH5022-001 — A blank line below an opening brace is reported — changed: refers to SHARED-BLANK-010; a region directive behind the run is no exception.
- RH5022-003 — clarified; RH5022-004 — clarified, with two examples more than on `main`.
- RH5022-005 — removed with its ledger line (decision 4); it never reached `main`.
- RH5031-001 — changed through SHARED-BLANK-005, examples replaced. RH5031-003 — statement unchanged; its example used `{ // trailing` directly above the `#region`, which is no longer reported.
- SHARED-FIX-007, *Removed directive line* — clarified: the start of a body is the line SHARED-BLANK-010 names; new RH7303 example.
- FMT-BLANK-007 — clarified for a comment behind the brace; in front of a region directive its output changes. New example.
- FMT-BLANK-010 — changed: below `{ /** Doc */`, a directly following region directive no longer keeps a blank line. New example.
- RH8302-002 — clarified: output unchanged; its reason no longer covered a run directly below a brace.

`Uses` rows: RH5022, RH5031, RH8302, SHARED-BLANK, SHARED-FIX, FMT-BLANK. `sdd/specs/README.md` needs no change (no code owner changed).

## Examples for the tests

SHARED-BLANK-010 (both), SHARED-BLANK-005 (last pair), RH5022-001 (the three new blocks), RH5022-004 (the last two pairs), RH5031-001, RH5031-003, SHARED-FIX-007 (the RH7303 pair; RH7310 leaves the same line today), FMT-BLANK-007 (last pair), FMT-BLANK-010 (last pair), and the change doc's RH5404 case.

Existing tests whose expected values the answers change:

- `RegionDirectlyAfterOpeningBraceTests.EmptyRegionBelowBraceWithTrailingCommentGetsBlankLine`
- `BlankLineRegionTests`, the test with `{ // comment` above `#region R` (line 581)
- `RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzerTests`, the two tests with `{ // trailing` above `#region R` (lines 274 and 302)

The list comes from a text search for a comment behind `{` near a region directive, not from a test run. `ReihitsuFormatterNodeBlankLineTests.KeepsRegionDirectlyBelowCommentedOpeningBraceOfRewrittenFirstMember` keeps its value (FMT-PIPE-018).

Rows 14 to 16 and 21 of the matrix in `02-skeptic.md` are superseded: RH5022 reports the line in 14 to 16, and RH5031 does not report 21.

Facts for the cells:

- With the mode `Parse`, `{ /// a⏎/// b` is one trivia. A region directive below it keeps its blank line, because `/// b` is a line of its own.
- The formatter leaves a `///` comment behind the brace when the next token opens no declaration, as in a body that holds only an empty region. There, `{ /// a⏎⏎#region R` reaches the blank-line phase with the comment on the brace's line, so the blank line goes. In front of a member, the comment moves to its own line first and the blank line stays.

## Examples checked

All 58 `csharp` blocks of the change doc, RH5022, RH5031, SHARED-BLANK-005, SHARED-BLANK-010, FMT-BLANK-007, FMT-BLANK-010, and the RH7303 example, with the markup removed:

- `scripts/compile-fixture.sh`: 58 compile, 0 errors.
- `scripts/apply-fix.sh --diagnostics-only` for RH5022, RH5031, and RH8302, LF and CRLF: no parse error. Cases without a comment behind the brace are reported as shown. RH5022 reports none of the new comment cases and RH5031 still reports the directives that become exempt, as expected for a change not built yet. RH8302 reports what SHARED-BLANK-010 says it does.
- `scripts/format.sh` twice, stable. For the before/after pairs of SHARED-BLANK-005, FMT-BLANK-007, FMT-BLANK-010, the change doc, and RH5022-004 in front of a region, today's output differs from the example only in the blank line between the brace's line and the region directive. The change doc's unchanged block stays as written. The two files with a region inside a method are refused (FMT-UNSUP-023).
- `scripts/apply-fix.sh`: RH7303 and RH7310 leave the blank line below `{ /* a⏎b */` today, and keep the one below an own-line comment. RH5404 keeps the blank line below `{ // note` in front of a region, inserts a missing one, and removes the one below `{`; it changes no blank line of a nested type.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because SHARED-BLANK-010 has no test yet. The test implementer's tests resolve it.

## Output questions

_None._ The one case no answer names, `{ /** Doc */` above a region directive (FMT-BLANK-010), follows from answer 1A and its reason, and from answer 1's "every comment kind". The change doc records it.

## Internal choices

- "Directly below an opening brace" is a requirement of its own in SHARED-BLANK, because RH5022, SHARED-BLANK-005, SHARED-FIX-007, and the formatter read it. Alternative: state it in RH5022-001 and refer to that.
- RH8302-002 keeps its statement, so RH8302 stays silent on a run in front of a region directive below a brace, where RH5022 reports it. Alternative: report it too, which would change RH8302's output without an answer.
- The rule pages of RH5022, RH5031, RH5032, and RH8302 stay unchanged. RH5031's page already says that a directive directly below an opening brace needs no blank line.
- The RH5404 fix is the one type-level fix found whose result changes with the formatter's; a region directive inside a member is refused, so member-level fixes do not reach the case. Found by reading which fixes format a node, and run for RH5404.

## Follow-up candidates

None beyond F1 in `00-lead.md` (the rule for the comment itself, answer 3B).
