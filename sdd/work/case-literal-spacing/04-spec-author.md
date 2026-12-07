Role: spec author
Commit: aa4aa22
Verdict: change doc written

This is a follow-up after the skeptic. It applies lead decisions 3, 4, and 6 of `00-lead.md`. My prompt carried a requested amendment, which matches lead decisions 3, 4, and 6. It carried no intended fix or hoped-for verdict.

Files:
- `sdd/changes/2026-12/case-keyword-spacing.md`: amended, `Status: Accepted` (decision 6).
- `sdd/specs/formatter/horizontal-spacing.md`: FMT-SPACE-002 and FMT-SPACE-033 now name no place for FMT-SPACE-033 in the rule order (decision 4).

## Changed requirements

- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed. FMT-SPACE-033 is no longer listed last in the order. A sentence now says it may decide at any place in the order, because every other rule that decides a pair with `case` on the left also puts one space there (FMT-SPACE-009, FMT-SPACE-031). So the requirement does not require a new rule type placed last. Adding `case` to `KeywordSpacingRule` would satisfy it too.
- FMT-SPACE-033 — One space behind the `case` keyword — clarified. Its "Whatever follows" bullet says "another rule of FMT-SPACE-002's order" instead of "a rule earlier in FMT-SPACE-002's order", for the same reason.

Change doc amendments (decision 3):
- *What* has two new paragraphs:
  - The token behind `case` moves one column right, and so does every line aligned to it: wrapped pattern combinators (FMT-INDENT-019), the content of a multi-line parenthesized pattern, and the content and closing quotes of a multi-line raw string (FMT-RAW).
  - The change reverses the statement in `sdd/changes/2026-11/continuation-join.md` that the gap behind `case` "keeps what it has, as on `main`". `case(1)or(2):` now gives `case (1) or (2):`.
- *Visible output changes* has a new section, "lines aligned to the token behind `case`", with input, before, and after in C#.
- *Decisions* has a new section, "Aligned lines follow the token behind `case`", which says this follows from unchanged requirements and is not asked separately.
- The order sentence under "Rule scope stated by the keyword token" is position-neutral, and it leaves the code that carries the requirement to the implementation (decision 4).
- `continuation-join.md` is not edited. `sdd/README.md` treats change docs as history.

Other specs that say the gap behind `case` keeps what it has: none. `rg` over `sdd/specs` for "keeps what it has" and for tight `case`/`goto case` examples (`case(`, `case"`, `case-`, `case>`, `case[`, `case$`, `case@"`, `goto case` followed by a non-space) finds only:
- FMT-SPACE-033's own example;
- FMT-SPACE-031's `case@N.K.V`, which still gets its space;
- RH3001-009's withheld-fix inputs `case!true:` and `case!(true):`, which are analyzer inputs whose fix is withheld and are unaffected.

The only statement of that kind is the one in `continuation-join.md`, a change doc.

## Examples for the tests

- FMT-SPACE-033: unchanged from `02-spec-author.md`.
- The change doc's new column-shift example covers 03-skeptic row 15. The expected values must come from the requirements, with one pass and a second pass (FC-017, FC-035).

## Examples checked

- **Column-shift example.** Input `/tmp/cls4/in/R.cs`. The spaced variant `/tmp/cls4/sp/R.cs` is the same input with one space written behind every `case`. `scripts/compile-fixture.sh` on each: 1 compiled, 0 errors.
- **Formatting runs.** I ran `scripts/format.sh` on copies of both. A second run reported `Formatted 0 of 2 file(s)` and its diff against the first run was empty, so both are stable.
  - Today's output of the tight input is the doc's "Before".
  - Today's output of the spaced input is the doc's "After". The change is not built yet, so "After" is the fixed point of the spaced input under today's formatter, not output of the change.
- **Architecture tests.** `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is the expected `FMT-SPACE-033: no test covers it`, the same as in 02.

## Output questions

_None._

## Internal choices

- **FMT-SPACE-033's place in FMT-SPACE-002's order** is stated as "any place" rather than "last", so the spec does not presuppose a new rule type (decision 4). The alternative was to keep "last", which would push the implementer toward a separate rule type at the end of `_rules`.
- **`continuation-join.md` is not edited.** The new change doc records the reversal. The alternative was to edit the merged change doc, which `sdd/README.md` forbids.
- **Code owners are unchanged.** Per decision 4, the implementer adds the owning type, if it is a new one, to the spec header and `sdd/specs/README.md`.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
