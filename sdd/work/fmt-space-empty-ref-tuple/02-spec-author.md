Role: spec author
Commit: 788a162ae19f1241dad32a7d117819f77786ab95
Verdict: #1559: spec written; #1550: done in 01-spec-author.md, not touched

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The full draft follows the answers under `Maintainer answers` in `00-lead.md` (1B with the confirmed label-colon rule, 2A).

## thoenissen/Reihitsu#1559

### Changed requirements

- FMT-SPACE-042 — One space behind a label's colon in front of the statement on its line — added. It is stated by the two tokens of the gap: the colon that ends a switch label (`case`, pattern `case` with or without `when`, `default`) or a labeled statement's label, and the first token of a statement behind it on the same line. It covers the labeled statement's statement of any kind, and the first statement of a switch section behind the section's last label. It has explicit both-sides conditions: the label colon versus other colons; a statement versus the next switch label; one line versus a line break (`H:⏎M(x);` kept, no join); and a comment in the gap, where the space goes behind the comment (FMT-SPACE-013/014).
- FMT-SPACE-004 — changed: the `;` of an empty statement behind a label's colon is excepted. It gets the space from FMT-SPACE-042, which decides that pair first.
- FMT-SPACE-002 — changed: the order of rules names "a label's colon (FMT-SPACE-042)" right after the attribute close bracket and before no-space.
- `formatter/horizontal-spacing.md` non-goal — changed: "Token pairs no rule covers" now gives a cast's closing parenthesis as the example instead of the `case` colon. FMT-SPACE-002's example shows that the cast gap is uncovered.
- `formatter/horizontal-spacing.md` header `Uses` — added FMT-BLANK-004, FMT-BREAK-034, FMT-BREAK-035, and FMT-STRUCT-001.
- RH6003-005 — The space between a label's colon and an empty statement is not reported — added. It is stated by the `;` of an empty statement whose token in front is a label's colon, whatever the whitespace is, and also with a comment in the gap. Both sides: `L: M(x) ;` is reported (the token in front is `)`), and `M(x); ;` and `while (x > 0) ;` are reported (not behind a label).
- RH6003-001 — changed: it names the exception (RH6003-005).
- RH6003 header `Uses` — added FMT-SPACE-042.
- Ledger: FMT-SPACE-042 and RH6003-005 inserted.
- Change doc: `sdd/changes/2026-12/label-colon-spacing.md` (Status: Draft). This is a change doc of its own, not part of `ref-type-tuple-spacing.md`. The two issues decide different token pairs for different reasons.
- Rule pages: none changed. The RH6003 page states the normal case ("a semicolon must not be preceded by whitespace"), and the label case is an exception (role file, Job 4). `documentation/rules/RH6003.md` is left alone.
- Code owners: unchanged. The type that implements FMT-SPACE-042 does not exist yet. The implementer adds its name to the header of `horizontal-spacing.md` and to the row in `sdd/specs/README.md`, if it adds a new rule type.

### Examples for the tests

- FMT-SPACE-042: its one before/after example. It covers a switch `case`, a pattern label with `when` and two spaces, `default` with a comment in the gap, a goto label with an empty statement, `K:  M(x)`, `J:M(x)`, `I:if …` (braced by FMT-STRUCT-001), `H:⏎M(x)` kept, `G:/* c */M(x)`, and a stacked `F:E:;`. Each bullet's inline pair is a test seed too.
- RH6003-005: the negative block (not reported: `case 1: ;`, `case int n when n > 9:  ;`, `default: /* c */ ;`, `L: ;`, `K: J: ;`) and the positive block (`L: M(x) ;`, `M(x); ;`, `while (x > 0) ;` reported).
- A code fix that formats a body: the RH5417 example of the change doc (`void M(int x) { goto L; L:M(x); }` gives `L: M(x);` after the change). RH5403 lays out a body in the same way (`while (x > 0) { goto L; L:M(x); }` gives `L:M(x);` inside the block today).
- Tests that pin today's output and that the change makes stale: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionLineStartTests.cs` line 1176 (`case 3:; break;`, the expected output of `EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine`) becomes `case 3: ; break;`. No other expected value in `tests/` holds `case …:;`, `default:;`, or a tight goto-label colon (`rg`). The LineBreakPhase unit tests with `case 1: ;` inputs run only that phase, and `EmptyStatementLineBreakTests` braces the section, so neither changes. `RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests` holds no label case.

### Examples checked

- FMT-SPACE-042: the input is `/tmp/fx2/s042/in/A.cs`, and `scripts/compile-fixture.sh` shows it compiles. `scripts/format.sh` on a copy gives today's output, which the change doc shows as "Before". The expected output is `/tmp/fx2/s042/out/A.cs`, and it compiles. `scripts/format.sh` on a copy of the expected output differs from it only in the five label/`;` gaps (`case 1:;`, `n > 9:;`, `default:/* c */;`, `L:;`, `F: E:;`), so every other line matches today's output. `J: M(x)`, `G:/* c */ M(x)`, and `I: if` are already stable today, because the gap is kept. On the expected output, RH6001, RH6002, and RH6004 through RH6024 report nothing (`apply-fix.sh --diagnostics-only`). RH6003 reports exactly the five `;` gaps, which RH6003-005 removes. RH5104 reports the same two comments on input and output.
- Wider sweep (`/tmp/fx2/after/A.cs`, the expected output for labels in front of `++i`, `--i`, `*p`, `(…)`, `await`, `var`, `@o`, `;`, stacked labels, `[Obsolete]` local function, `if`, and a declaration). RH6001–RH6024, RH5103, RH5402, RH5403, RH5020, and RH5009 report nothing except RH6003 (the `;` gaps). RH5104 reports only comments behind code. This fixture has one compile error, CS9401, because `unsafe` needs `/unsafe` (parsed and run only). Today's output keeps every spaced form (`L1: ++i;` … `L18: int z = y;`) and every tight form (`L1:++i;` …). So no rule other than FMT-SPACE-004 (for `;`) decides a gap behind a label's colon, and the order position of FMT-SPACE-042 conflicts with no other rule.
- RH6003-005: `/tmp/fx2/r6003/neg` and `/tmp/fx2/r6003/pos` both compile. Today, neg gives 5 diagnostics, which the change removes, and pos gives 3, which stay.
- Change doc, RH6003 "Before": `/tmp/fx2/cd6003` compiles. `apply-fix.sh RH6003` removes the space of `case 1: ;`, and no fix is offered for `default: /* c */ ;`. `/tmp/fx2/cdL` shows the fix gives `L:;`.
- Change doc, RH5417: `/tmp/fx2/cf3/A.cs` compiles. `apply-fix.sh RH5417` gives the "Before" shown.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names FMT-SPACE-042 and RH6003-005 as uncovered, which is expected until the test implementer tags their tests. Every other spec-structure and consistency test passes, including `Uses`, the ledger, and the index.

### Output questions

_None open._ Two cases are decided by an answer's reason together with an unchanged requirement, and the lead should record them next to the answers:

- A comment in the gap (`G:/* c */M(x);` → `G:/* c */ M(x);`, `default:/* c */;` → `default:/* c */ ;`). Answer 1 (with its confirmation) gives the label pair one space, and FMT-SPACE-013/014 place a rule's space behind a comment in the gap. This gives one output.
- RH6003 on that gap with a comment (`default: /* c */ ;`) or with more than one space or a tab (`case 1:  ;`). This is reported and without a fix today (comment), or reported with a fix (spaces). After the change, none of them is reported. Answer 2A's reason ("the formatter writes this space; a warning asking to remove it would never go away") gives one output. The formatter writes exactly this space behind the comment, and it collapses a longer run into that space.

### Internal choices

- The two maintainer rules are written as one requirement (FMT-SPACE-042), stated by the token pair (label colon, first token of a statement). They are not written as two requirements (switch label with empty statement, goto label with any statement). With FMT-BREAK-035, the one cause gives exactly both answers: behind a switch label only an empty statement stays on the line. Alternative: two requirements, or a list of label kinds and statement kinds.
- Precedence is written as an order position in FMT-SPACE-002 plus an exception sentence in FMT-SPACE-004. The alternative was an exception in FMT-SPACE-004 alone.
- #1559 gets its own change doc, because #1550's cause (the `ref` type keyword) is a different token pair. Alternative: extend `ref-type-tuple-spacing.md`.
- The RH6003 rule page is not changed (an exception, not the normal case).

### Follow-up candidates

_None new._ Every other analyzer rule was checked on the new outputs. RH6001–RH6024, RH5103, RH5402, RH5403, RH5020, and RH5009 report nothing, and RH5104 reports only comments behind code, as on the input. RH3102 (empty statements) reports every empty statement behind a label before and after, so the empty-statement shapes already violate RH3102 and are rare by definition. The empty statement behind other tokens (`while (b) ;`) stays the register candidate in `00-lead.md`.

## thoenissen/Reihitsu#1550

Nothing to do. The draft is in `01-spec-author.md`, and the #1559 work did not touch it.

## Whole run

- Files written in this pass: `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/analyzer/RH6003.md`, `sdd/specs/requirement-ids.txt`, `sdd/changes/2026-12/label-colon-spacing.md`, and this handover.
- Fixtures are under `/tmp/fx2/` (outside the repository).
