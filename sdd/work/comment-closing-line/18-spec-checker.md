Role: spec checker
Commit: e51b516 (repair round 1, checked against b571d22)
Verdict: findings

My session carried background messages of the user to the coordinator; I took nothing from them. The prompt held no intended fix, suspected cause, or hoped-for verdict.

Findings 1 to 3 of 16 are resolved. The new normative sentence of RH3004-011 is true of the code. Two low findings remain, both wording; neither changes output or code.

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 (low) | 1 | `sdd/changes/2026-12/code-behind-comment-closing-line.md`, `Affected requirements` | RH3004-011 is listed as "clarified", but its MUST changed with this run: it asked for `=>` on the comment's last line, and now states that no fix is offered. That is new behavior (section 5), not behavior that existed on `main`, so it belongs to the "changed" group. The RH5110-006 paragraph is the same case: the formatter outcome it states ("moves the clauses", now "refuses that document") changed with this run. | spec author |
| 2 (low, wording older than this run) | 2 | `sdd/specs/analyzer/RH3208.md`, RH3208-003, `Why:`; `sdd/specs/analyzer/RH5403.md`, RH5403-003, `Why:` | "Whole-document formatting keeps a label or a statement behind a comment that starts and ends on its line where it stands - it gives the label a line of its own only behind a token". For a statement behind a token and a comment that is not so: `a++; /* c */ var x = 1;` gives `var x = 1;` its own line. The corrected SHARED-STMT-004 says the same. The sentence holds where the comment starts the line, and for a label as the clause states. | spec author |

## Verified

- Finding 1 of 16 (SHARED-STMT-004): `a++; /* c */` in front of `if`, a declaration, `foreach`, `try`, `break`, and `return`: the formatter moves each statement to a new line.
- Finding 2 (SHARED-AFTERBRACE-002): the claim of equal output is gone; the refusal stated is FMT-UNSUP-026.
- Finding 3 (RH5110-006): `apply-fix.sh RH5110` on a declaration behind a comment tail offers the fix and keeps the declaration on its line; the result holds the shape.
- RH3004-011: a parameter or `)` behind the `*/`, trailing or starting a line, is offered no fix, and the formatter refuses the input. A comma there is refused under FMT-UNSUP-009, as the requirement states. Comments on lines of their own with the code on later lines: fixed. A comment that starts behind `(`, `,`, or a parameter is offered no fix with the code on a later line too, on `main` (f1eb98c) as at HEAD (SHARED-FIX-017); this round does not concern it.
- SHARED-STMT-007, SHARED-FIX-007, SHARED-USING-010: by reading against FMT-UNSUP-026; each case named does hold code behind the `*/`.
- `Uses` of the eight specs holds FMT-UNSUP-026; `Affected requirements` names all nine.
- Search of 17: repeated over `sdd/specs/` outside `formatter/`, by script, for other phrasings of the comment with a mention of the formatter. No further member found. Same limit as 17 states: a sentence that uses none of the phrases is not found.
- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
- Finding 4 of 16: no change, as the lead decided.
