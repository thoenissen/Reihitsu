Role: spec author
Commit: e52029f9fdb2 (branch head before this handover; `src/` is unchanged from `main`)
Verdict: spec written

Clarification for the bug fix, without a change doc (decision 4). **One new number is needed: one under `SHARED-FIX`.** `SHARED-FIX-021` is provisional, the next free number on `main`; no rule prefix needs one.

Files that hold the number (replace it in all of them, and in `[Requirement]` tags and code comments later in the run):

- `sdd/specs/requirement-ids.txt`
- `sdd/specs/shared/code-fixes.md` (heading, first non-goal)
- `sdd/specs/analyzer/RH3201.md`, `RH5104.md`, `RH6025.md`, `RH8107.md`, `RH8202.md`, `RH8204.md`, `RH8401.md` (each: `Uses` and one sentence)
- this handover

## Changed requirements

- SHARED-FIX-021 — No fix is offered next to text the parser skips — added (stands behind SHARED-FIX-003)
- RH3201-005, RH5104-004, RH8107-006, RH8202-003, RH8204-003, RH8401-004 — clarified: their lists of what withholds the fix name SHARED-FIX-021
- RH6025-004 — clarified: its `Why:` said that only a tab withholds the fix

## Examples for the tests

SHARED-FIX-021, all seven examples. Until a test carries the tag, `EveryRequirementOfAnEnforcedSpecIsCovered` fails.

The inputs of the first four need the documentation mode `Diagnose`. Conditions the examples do not show, for which the inputs are in `01-skeptic.md`: the further fixes of the class, and the Fix All of RH8205, RH7303, and RH7310, which registers nothing. Example 2 is the input for the Fix All of RH7303.

## Examples checked

Run with a console harness outside the repository (analyzers and fixes built from this commit, LF and CRLF, modes `Diagnose` and `Parse`), because `scripts/apply-fix.sh` and `scripts/compile-fixture.sh` parse in `Parse`, where the first four inputs have an error. All seven inputs compile in `Diagnose`, and the reported spans are the examples'. "Today" is the behavior before the fix.

- 1, RH8401 and RH5104: today offered, result CS1022.
- 2, RH7303: today offered for both directives, result CS1513; only the `#region` stands in trivia with skipped text. Fix All gives CS1513 too.
- 3, RH8401, two comments: today each single fix compiles; Fix All gives CS1022. This confirms by a run what `01-skeptic.md` had only read.
- 4, RH8401, Fix All over two places: today the first fix gives CS1022, the second compiles; the second fix alone gives the example's output.
- 5, RH6025: today offered, and the result compiles; the input compiles in both modes.
- 6, RH8401, the other side: offered for both; Fix All gives the example's output. Compiles in both modes.
- 7, RH4115, a token: offered, the result is the example's. Compiles in both modes.

`scripts/test.sh --project architecture`: 374 passed, 1 failed, the missing test for SHARED-FIX-021 named above.

## Output questions

_None._

## Internal choices

- **Region partner.** Stated as "the fix also removes the directive that belongs to the reported one", with RH7303 as the instance, not as a rule list. A fix that only renames the partner (RH7302) removes nothing and does not count. Alternative: name RH7303 alone. An RH7310 region with the text between its directives is not reported, so its two directives gave no second case.
- **No exception for RH5601.** Its fix is withheld next to the text as well, and SHARED-FIX-015 then keeps the other fixes of that file withheld until the author removes the stray token. Alternative: except it, as SHARED-FIX-015 does; that is a second condition for a rare shape.
- **RH8204-003** got the reference although its fix never failed: the requirement withholds it too, so its list would be incomplete.
- **Not changed:** "It is offered for every reported line" and similar (RH5023 to RH5028, RH6004), and the specs that name SHARED-BLANK-011 as one condition (RH5022-004, RH8302-004). They list nothing; SHARED-FIX-012 and SHARED-FIX-015 already hold beside them, and SHARED-FIX-021 states that it applies in addition.
- **Rule pages:** not changed; `general-notes.md` covers a diagnostic without a fix.

## Follow-up candidates

_None_ beyond those of `01-skeptic.md`.
