Role: spec author
Commit: 62ef5d4
Verdict: spec written

Repair round 1. I worked on audit findings #1 (spec part) and #3, using answer 3B and decisions 8–9 in `00-lead.md`. The prompt carried the maintainer's recorded answer and the lead's decisions, which I used. It carried no intended fix, suspected cause, or hoped-for verdict to set aside.

Spec `sdd/specs/analyzer/RH2001.md`:
- `Uses` gains SHARED-DIAG-002 and SHARED-DIAG-005.
- RH2001-013, `set`/`init` bullet: `value` is the accessor's parameter, compared by value under SHARED-DIAG-002. So `@value` and `value` count as `value` (3B).
- RH2001-013, MUST NOT paragraph: the `@value` cell is gone. The forms are exact "apart from the spelling of `value`". The paragraph now states the departure from SHARED-DIAG-005 for parentheses and `!` (1A, decision 9). Its examples are now `get => (field);`, `get => field!;`, and `set => field = (value);`.
- RH2001-013, Why: explains the departure from SHARED-DIAG-005. The rule judges whether the syntax adds anything, not the value an expression produces, and the `throw`-branch clause would make a guard count as no logic. It also says the parameter's spelling is a name, not a form (SHARED-DIAG-002), and that the maintainer decided to report it.
- RH2001-013 examples: a new reported block "the setter's parameter written `@value` or `value`" (`Escaped`, `Unicode`). The not-reported block keeps only `Wrapped` and `Forgiven`.

Change doc `sdd/changes/2026-11/rh2001-auto-property-only.md`:
- *What*: the `@value` sentence is replaced.
- *Visible output changes*: entry 3 drops `Escaped`. Entry 5 (unchanged, reported before and after) gains `Escaped` and `Unicode`. Entry 6 (rule page) names the `init` and `=> field;` forms and `@value`.
- *Decisions*: "Only the exact forms" no longer lists `@value` and names the SHARED-DIAG-005 departure. A new section, "The setter's parameter is compared by its value", records answer 3B and says it replaces the `@value` cell of question 1.
- *Alternatives*: the rejected option "see through" is split into two rejected options, parentheses/`!` (Q1) and comparing by spelling (Q3).
- `Status` stays Accepted. The amendment adds no visible output change beyond the one answer 3B covers. `Escaped` and `Unicode` are reported on the base and stay reported.

Rule page `documentation/rules/RH2001.md`, Description: the `field` sentence now lists `get => field;`, `set => field = value;`, `init => field = value;`, their block forms `{ return field; }` / `{ field = value; }`, and the property written `=> field;`. It says `@value` counts as `value`, and it gives `get => (field);` as an example of "any other form" (finding #3). The BOM is preserved.

## Changed requirements

- RH2001-013 — A property whose accessors only read and write `field` is reported — changed. The setter's parameter is compared by value (3B). The departure from SHARED-DIAG-005 is stated (decision 9). The examples are split.

## Examples for the tests

- RH2001-013: the new reported block (`Escaped` with `@value`, `Unicode` with `value` in a block body). Today's test that expects `set => field = @value;` unreported has to flip to reported without a fix. The not-reported block now holds only `Wrapped` and `Forgiven`.

## Examples checked

All fixtures were run one property per file under C# 14: Escaped, Unicode, Wrapped, Forgiven, and Plain as the control.
- `scripts/compile-fixture.sh --lang-version 14`: all 5 compiled.
- `scripts/apply-fix.sh RH2001` on head 62ef5d4: Escaped and Unicode give `no-diagnostic` (LF/CRLF). This is the 3B change that is not built yet; the implementer's part of finding #1 fixes it. Wrapped and Forgiven give `no-diagnostic`, which matches. Plain gives `no-fix-offered`, which matches.
- `scripts/apply-fix.sh RH2001` on base e624ec4 (temporary worktree, since removed): all 5 give `no-fix-offered`. That matches the "before" of change-doc entries 3 and 5.
- `scripts/test.sh --project architecture`: 281 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The SHARED-DIAG-005 departure is stated in RH2001-013's MUST NOT paragraph, with the reason in its Why. The alternative is a separate paragraph or requirement. It belongs to the same exact-forms rule, so I kept it in that requirement.
- The rule page names `@value` in one short sentence, because the page's "any other form" clause would otherwise call it compliant. The alternative is to drop that clause and leave `@value` unmentioned.

## Follow-up candidates

_None._
