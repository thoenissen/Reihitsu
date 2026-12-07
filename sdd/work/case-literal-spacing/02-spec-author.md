Role: spec author
Commit: 1dd92d1
Verdict: change doc written

This draft builds on the maintainer's answer to question 1 (option A, "as recommended"), which is recorded in `00-lead.md` and in the change doc's `Decisions` section. The premise check is in `01-spec-author.md`.

Files:
- `sdd/changes/2026-12/case-keyword-spacing.md`: new, `Status: Draft`.
- `sdd/specs/formatter/horizontal-spacing.md`: FMT-SPACE-033 added, and FMT-SPACE-002's rule order extended.
- `sdd/specs/requirement-ids.txt`: FMT-SPACE-033 inserted.

## Changed requirements

- FMT-SPACE-033 — One space behind the `case` keyword — added
- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed (the rule order gains FMT-SPACE-033 at its end)

## Examples for the tests

- FMT-SPACE-033 has two examples:
  - The main example: every token kind behind a label's `case` and behind `goto case`.
  - The comment and line-break example: `case/*a*/"x":` becomes `case/*a*/ "x":`, `case /*b*/"y":` becomes `case /*b*/ "y":`, `goto case/*d*/"x";` becomes `goto case/*d*/ "x";`, and `case⏎"z":` is kept.
- Conditions with their two sides, worth a test each:
  - Earlier rules decide and also give one space: `case { }` (FMT-SPACE-009) and `case @N.K.V` (FMT-SPACE-031). FMT-SPACE-031's own example already covers `case @N.K.V`.
  - A word behind `case` (`case null:`, `case int n:`) gets one space: a double space collapses.
  - A `default` label and `goto default` are not this rule's.
  - `case>9:` gets its space in front of `>` from this rule and the one behind from FMT-SPACE-023.
- Code fix: RH5205 on the statement-lambda input in the change doc. Today it leaves `case"x":` tight inside the lambda it formats; after the change it writes `case "x":`.

## Examples checked

- **FMT-SPACE-033 main example**, input `/tmp/cls/g/G.cs`: `scripts/compile-fixture.sh` gave 1 compiled, 0 errors. `scripts/format.sh` today changes only `case>9:` to `case> 9:` and is stable on a second run. Output `/tmp/cls/out/G.cs` compiles. Today's formatter leaves it unchanged (only the fixture's missing final newline is added), so the output agrees with every unchanged requirement.
- **FMT-SPACE-033 comment and line-break example**, input `/tmp/cls/din/D.cs`: compiles. Today it is unchanged (apart from the fixture's final newline). Output `/tmp/cls/out/D.cs` compiles and is a fixed point of today's formatter.
- **Precedence**: I wrote `case  X` with a double space for every token kind of the main example. Today's formatter collapses each to `case X` (`case  >9` becomes `case > 9`), so no earlier rule decides any of these pairs as "no space".
- **Change-doc code-fix example, RH5205**: compiles. `scripts/apply-fix.sh RH5205` gives the shown "Before" under LF and CRLF.
- **RH5014, RH7501, RH5110**: I ran `apply-fix.sh` on fixtures with `case"x":`. Each fix leaves the label as written, so they are named as unchanged.
- **RH5103, RH5403, RH5404, RH5417**: their fixtures reported no diagnostic, so these fixes are not named.
- **`scripts/test.sh --project architecture`**: 281 passed, 1 failed. The failure is the expected `EveryRequirementOfAnEnforcedSpecIsCovered: FMT-SPACE-033: no test covers it`; the test implementer's tagged test resolves it.

## Output questions

_None._ Question 1 was answered (option A). The change doc lists three visible output changes:
- the main example;
- the comment-in-gap outputs (`case/*a*/ "x":`, `case /*b*/ "y":`, `goto case/*d*/ "x";`), which follow from FMT-SPACE-013 and FMT-SPACE-014;
- RH5205's result.

They follow from the answer and from unchanged requirements. Whether the comment-in-gap and RH5205 rows count as covered by the answer is the lead's decision.

## Internal choices

- **Code owners are not changed:** the rule type does not exist yet, and the architecture tests reject a code owner that is not declared. When the implementer adds the spacing rule type, it must be added to the header's `Code owners` and to `sdd/specs/README.md`. Alternative: name a planned type now, which would fail `SpecConsistencyTests`.
- **The rule is stated by the left token** (the `case` keyword of a label or `goto case`), not by a list of following tokens. Alternative: extend FMT-SPACE-012's list, rejected as described in the change doc.
- **The rule goes last in FMT-SPACE-002's order.** Earlier rules that decide pairs behind `case` give one space too.
- **No rule page changes:** no analyzer reports the gap, and the formatter is not described on rule pages.
- **Non-goal unchanged:** the spec's non-goal that names "the `case` colon" stays, because the rule decides the gap behind `case`, not the gap in front of the label's colon.

## Follow-up candidates

_None._ The `case> 9:` candidate from `01-spec-author.md` is resolved by option A.
