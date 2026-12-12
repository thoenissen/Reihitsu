Role: spec author
Commit: 960a8b7
Verdict: spec written

This amends the spec of commit 0d00d24 with the maintainer's answers Q3 = A, Q4 = A, and Q5 = A, and with decisions 5 and 7 recorded in `00-lead.md`. The prompt carried no intended fix or hoped-for verdict. The mechanism (decision 6: the fixes compute the column themselves) is recorded in the change doc as a decision. The spec states the output only.

Files:
- `sdd/changes/2026-12/moved-statement-column.md` is now `Status: Accepted`.
- `sdd/specs/shared/statement-blank-lines.md`
- `sdd/specs/shared/code-fixes.md`
- `sdd/specs/shared/blank-line-after-brace-fixes.md`
- `sdd/specs/analyzer/RH5103.md`
- `sdd/specs/analyzer/RH5011.md`

## Changed requirements

- **SHARED-STMT-007 — changed (since 0d00d24).**
  - The first sentence is scoped to the fixes it names: the statement blank-line fixes, RH3208 (the moved statement behind the local function), RH5103, and RH5011 (the statement moved off the `break` line). A sentence says that other fixes which put a statement on its own line, by laying a block out through the formatter, are not covered.
  - Q4 = A: the moved statement starts with the opening line's whitespace in front of its first non-whitespace character, as written and with tabs kept, followed by four spaces. This replaces the "tab unspecified" sentence.
  - Q3 = A: that first character counts whatever it belongs to. That includes code of another nesting level: a `case` label in front of a block's owner, a statement of another section, or the `switch` statement in front of its `{`.
  - Q5 = A: it also counts the rest of a comment or of a verbatim, raw, or interpolated string that started on an earlier line.
  - `Why:` is corrected. The column matches the formatter's only where the line starts with the `{`, the owner, or the first label. Otherwise it follows the line as written, as the maintainer decided.
  - Two examples are added. The first covers a label-led block, a comment-led block, and a verbatim-string-led lambda block, all for RH5002. The second covers a tab-indented opening line, for RH5002.
- **SHARED-FIX-007 — changed.** It names SHARED-STMT-007 as a departure: a column that formatting would change there is not a difference SHARED-FIX-007 counts. `Uses` gains SHARED-STMT-007.
- **RH5011-005 — changed (decision 5).** The indentation is now SHARED-STMT-007's, not the `break` line's. The rule gets a new `Why:` and a new example with a `break` behind a `case` label, where `a--;` goes from column 12 to 16. `Uses` gains SHARED-STMT-007.
- **RH5103-003 — clarified.** The text now says "the indentation SHARED-STMT-007 states". The `Why:` sentence "the line the list opens on does neither" was false under Q3 = A and is reworded.
- **SHARED-STMT-004, SHARED-AFTERBRACE-002 — clarified.** "takes the column" became "is indented as", because the indentation now includes the tab rule.
- The spec intro of `statement-blank-lines.md` names RH5011 among the users.

## Examples for the tests

- SHARED-STMT-007: all five examples. Three are from 0d00d24 and two are new:
  - label/comment/verbatim: `if` statements at 16, 6, and 6;
  - tab: `→    if`.
- RH5011-005: the new switch example. `a--;` goes to 16.
- Change-doc items 10–13 are seeds as well:
  - item 12's RH5103 tab chain is today's `TabIndentedBlockChainFixAllPreservesExactIndentation`. Its expected output changes from `→→int second` to `→    int second`.
  - item 13's `while (true) { break; a++; }` on one line moves `a++;` from 8 to 12.
- Inside an initializer, the RH5029 tab test (`RH5029…AnalyzerTests.cs:824`, `→→→→····var y`) keeps its output.
- The existing RH5011 tests for RH5011-005 that pin a column other than opening line + 4 must change. I did not search for them; the test implementer `rg`s `RH5011-005`.
- The 0d00d24 handover (`02-spec-author.md`) still lists the earlier seeds and the refusal tests to update. Also still open from `03-skeptic.md`: the candidate table (rows 1–14) and the RH5204 caution (FC-007).

## Examples checked

Fixtures are under `/tmp/sa04` (deleted after this handover).

- SHARED-STMT-007, label/comment/verbatim example:
  - `compile-fixture.sh`: input and output both compile.
  - `apply-fix.sh --diagnostics-only RH5002`: 3 diagnostics, matching the markup.
  - `apply-fix.sh RH5002` today, LF and CRLF alike: columns 20, 12, and 12. The spec gives 16, 6, and 6. Blank lines and all other lines match today's output.
- SHARED-STMT-007, tab example:
  - Input and output both compile.
  - Today's RH5002 output gives 8 spaces; the spec gives a tab followed by 4 spaces. Everything else matches.
- RH5011-005, switch example:
  - Input and output both compile.
  - 1 diagnostic, matching the markup.
  - Today's output puts `a--;` at 12; the spec puts it at 16. Everything else matches.
- Change-doc item 12, RH5103 tab chain: today's output is `→→int second`/`→→int third`, as listed under "Before".
- Change-doc item 13, `while (true) { break; a++; }`: today's output is `a++;` at 8 (`apply-fix.sh RH5011`); the after state is derived as 12.
- Change-doc items 10 and 11 reuse the measured fixtures above.
- None of the new "after" outputs is built yet.
- `scripts/test.sh --project architecture`: 294 pass, 1 fails. The failure is the expected `SHARED-STMT-007: no test covers it`, as at 0d00d24.

## Output questions

_None._ Q3–Q5 are answered. Decisions 5 and 7 are not about visible output beyond what the Q1-B answered pattern covers.

## Internal choices

- **Q4 is stated as one rule.** The indentation is the opening line's whitespace as written plus four spaces, for spaces and tabs alike, rather than "column + 4" with a separate tab clause. The output is the same as the answer, and it is one sentence shorter. Alternative: a column rule with a tab exception.
- **SHARED-STMT-007 names the four fixes in prose, not by requirement ID.** Naming RH5011-005 or SHARED-AFTERBRACE-002 by ID would add `Uses` rows that point back at specs which already use SHARED-STMT-007. The architecture test asks for that. Alternative: cross-listed `Uses` rows.
- **SHARED-FIX-007 departure** is one sentence in its opening paragraph, not a new bullet. Alternative: a bullet under "In particular".
- **Rule pages (lead decision, follow-up message).**
  - `documentation/rules/RH5103.md`: the hint now reads only "After applying the fix inside a `switch` that is written on a single line, check the indentation of the moved statement." The half about a "`case` label spans several lines" is dropped.
    - Under SHARED-STMT-007 a continued label gives the label line's column plus 4, which is the section's column.
    - The single-line half still holds. In `switch (a) { case 1: a++; break; }` the moved `break;` goes to one level below the `switch` line, not under the label.
    - RH5103-005 does not withhold the fix there, because a switch section is not a block whose `{` shares the preceding statement's line.
  - Checked the "How to fix it" text and the whole page of RH5001–RH5021, RH5029, RH3208 and RH5011 for a column, indentation, an initializer or anonymous-object refusal, or a "no code fix" statement. None states one, so nothing else changed.
  - The architecture tests, which include `RuleDocumentationConventionTests`, show only the expected SHARED-STMT-007 coverage failure.
- **The change doc's "nothing changes" claim** is narrowed to these conditions:
  - the opening line starts with the `{`, the owner, or the first label;
  - that start is in its depth column, behind spaces only;
  - the preceding statement starts its own line one level below.
  
  Items 1–13 cover every class outside that.

## Follow-up candidates

_None new._ The `00-lead.md` candidates stand: the tab-withholding general rule (Q6) and the RH5103/RH5002 disagreement on `{` on the preceding statement's line.
