Role: Lead
Commit: e302bda6a00868b204f61b491864bd99534e30a8
Verdict: in progress

- Slug: directive-below-empty-comment; branch claude/eloquent-tesla-gziukw
- Issue: thoenissen/Reihitsu#2492 — labels bug, analyzer, agent-filed (goals are proposals). The only comment is agent triage text, not a clarification.
- Intake check: goal does not hold yet. `scripts/apply-fix.sh RH3201` on the issue's input with `//` and with `/* */` gives `invalid-result` under LF and CRLF (4 of 4) at 0aabc44.
- Lane: bug-fix — a reported code-fix result does not compile, against the unchanged SHARED-FIX-003.
- Roles run: spec author (clarification only: the RH3201 spec records the withheld fix), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none so far.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Is a change doc required? | No | The code returns to an unchanged requirement | SHARED-FIX-003 demands the withheld fix | – |
| 2 | Spec author | Withhold by the compiler's result, or by the wider condition of SHARED-BLANK-011 the issue points to? | By the compiler's result (RH3201-010) | The issue wants the fix kept where the result compiles; the wider condition would take away fixes that work today | Outputs change only where SHARED-FIX-003 demands it | cbbae43 |
| 3 | Spec author | Several empty comments in a row: withhold all, or each only when its own removal breaks the directive? | Each only when its own removal breaks it; Fix All leaves the last one | SHARED-FIX-002 states this result for a guard a preceding fix triggers | SHARED-FIX-002 and SHARED-FIX-003 decide it | cbbae43 |
| 4 | Skeptic | The same error (CS1040) also arises where an empty `/** */` comment separates code from a directive on one line; take it into the run? | Yes, RH3201-010 covers every removal that makes a directive a compile error | Same requirement, same fix; the issue names one cause only | SHARED-FIX-003 demands it | 9783b0b |
| 5 | Skeptic | RH3201-010 lists shapes, two statements about them are wrong, and RH3201-005/-007 do not name it | Amend: the first paragraph decides; correct or drop the statements; add the references | 02-skeptic.md, runs and compiles | Outputs follow from SHARED-FIX-003 and SHARED-FIX-002 | 9783b0b |
| 6 | Skeptic | Issue's pointer to `IsBlankLineRequiredForDirective` | Dropped as a goal | It misses the second cause and withholds fixes whose result compiles | Internal | – |
| 7 | Skeptic | Declare a shape unsupported (escalation 10)? | Not asked | `/* b */ /// c`: the maintainer already answered in the RH8302 run; `/** */` in front of a directive: deletes no special case, so policy.md rules it out | Nothing changes | – |
| 8 | Audit 1, #1 | RH3201-010 promises a fix for one of several empty comments in front of a directive with disabled code, where the code offers none | Keep the refusal; state it in the spec; add a test row | Rare input class; no production change needed | The output equals main's; withholding for a rare class is not an output question | 0e569f2 |
| 9 | Spec check 2 | RH3201-010, second paragraph, also covers a comment on a directive's own line, whose fix is offered | Narrow the wording to what the code does; no new example, no new test | The offered fix is safe; 12-spec-checker.md | Output equals main's | 45792bd |
| 10 | Audit 2, #3 and #4 | The second paragraph of RH3201-010 misses the code's exact boundary for the third time (audit 1 #1, spec check 2, audit 2 #3) | Architecture finding: the class is refused by its cause. The paragraph becomes a permission: where a conditional directive stands between the two tokens around the comment, the fix MAY be withheld although removing this comment alone keeps every directive valid. It names no exact boundary, so the end-of-file and same-line sentences go. The first paragraph stays the only prohibition; the third paragraph's promise excepts the class. Code and tests stay; no further test row, since the nested case falls into the class | A spec that replays the parser comparison of `ParsesAsWritten` drifts from it cell by cell; SHARED-FIX (code-fixes.md:296) uses the same MAY form | Output equals main's for this rare class; every offered result still compiles by the first paragraph | 096ea3c |
| 11 | Audit 3, #5 | The kind of directive in decision 10 is itself a cell: `#endregion` fails alike | Architecture finding: the permission covers every directive between the two tokens, of any kind. The general promise in the third paragraph goes; which fixes are offered is shown by the examples and pinned by the tests. The summary of `KeepsTheTokensApart` says the same. Code and tests stay | Without a directive between the two tokens the requirement has nothing to withhold for, so no boundary is left to miss | Output equals main's; every offered result still compiles by the first paragraph | bee1c02 |

## Worklist, second architecture finding (audited 75abc61, 19-auditor.md; no repair round used)

- #5: spec author, then the summary of `KeepsTheTokensApart`: cleaner. Then spec checker, auditor (repair since 75abc61), validator

## Worklist, architecture finding (audited c64b1ce, 15-auditor.md; no repair round used)

- #3, #4: spec author under decision 10. Hint on the summary of `KeepsTheTokensApart`: cleaner. Then spec checker, auditor (repair since c64b1ce), validator

## Worklist, repair round 2 (12-spec-checker.md)

- Finding 1, spec wording: spec author. No cleaner pass, since only Markdown changes. Then spec checker and auditor (repair since 9699d26), validator

## Worklist, repair round 1 (audited 9699d26, 08-auditor.md)

- #1 spec text: spec author, then the test row: test implementer
- #2 reason in the summary of `KeepsDirectiveValid`: cleaner
- then spec checker, auditor (repair only), validator

Audited, pass: 092bcff (23-auditor.md). Next: validator, issue manager, publish.

## Follow-up candidates

- issue (damages user code: the fix result does not compile; no corpus hit) — RH5104: `a++; /** x */ #pragma warning disable CS0618` becomes a result with CS1040; 02-skeptic.md.
- register (no damage to user code, no corpus hit) — `RewriteParseUtilities.ParsesAsWritten` parses incrementally, whose time grows quadratically with the number of `#pragma` directives in a document; 05-implementer.md.
