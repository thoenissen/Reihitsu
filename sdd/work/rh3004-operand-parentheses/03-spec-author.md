Role: spec author
Commit: 333d0bf
Verdict: spec written

Follow-up pass: it records the maintainer's answers 1 to 3 and decisions 3 and 4 of `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict, only the amendment the lead decided. The change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md` is set to `Status: Accepted`.

The change doc now has:

- Title and What widened to the null-forgiving `!`.
- Why paragraphs on `!` regrouping and on the user-defined-operator withholding.
- Visible output change entry 5 (`!`, before/after), and an `Unchanged` line for the user-defined operator.
- `Decisions` gains "The maintainer's answers" (answers 1–3) and "A user-defined operator withholds the fix".
- Two alternatives rejected.

## Changed requirements

- RH3004-012 — The lambda of a cast, binary, or null-forgiving operand is written in parentheses — changed:
  - the parent set gains the postfix null-forgiving expression (answer 3);
  - new clause: a binary expression whose bound operator is user-defined withholds the fix, and the diagnostic stays (Decision 3; read from the bound operator, not by modeling overload resolution);
  - `Why:` last sentence corrected (Decision 4). It now explains the `!` regrouping and the expression-tree rebinding, and it names the other compiling parents as keeping their grouping;
  - two examples added: the `!` positive pair, and the user-defined-operator negative block.
- RH3004-003 — The fix writes a lambda — changed: RH3004-012 joins the list of requirements that withhold the fix.
- Non-goal on the cast or operator around an operand now says "`!` included".
- No new ID, no `Uses` change: the `sdd/policy.md` citation is not a requirement ID. The rule page is unchanged: the user-defined withholding is a withheld fix, and the `!` change is a corner case.

## Examples for the tests

- RH3004-012: all its example pairs, now also the `!` pair (expression and block body) and the user-defined-operator negative case (`operator +(D, Delegate)` and `operator +(D, Expression<Func<int>>)`, `d + delegate () { return 1; }` → no fix).
- Decision 5 stands for the test implementer. Retag `ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed` and `ConditionalBranchIsFixed` RH3004-012 alongside RH3004-003.
- `!` today has no test (skeptic item 14). It needs a new test, which replaces today's `() => s!` result.

## Examples checked

Fixtures are in `/tmp/sa3`.

- RH3004-012 `!` input (`/tmp/sa3/bang/in`):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH3004` on 333d0bf: `fixed`, giving `() => s!` and `() => { … }!` under LF and CRLF. This is entry 5's "before".
- RH3004-012 `!` output (`/tmp/sa3/bang/out`):
  - `compile-fixture.sh`: compiles.
  - Matches line for line what `apply-fix.sh RH3004` gives today for the same anonymous methods written in parentheses (`/tmp/sa3/sim`), under LF and CRLF.
  - `format.sh` twice: no change except the usual dropped final newline, and stable.
  - `apply-fix.sh --diagnostics-only` RH3002 and RH3006: 0 diagnostics.
- RH3004-012 user-defined-operator negative (`/tmp/sa3/udo/in`):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH3004`: `no-fix-offered` today under LF and CRLF, through RH3004-005's old guard. After the change it must stay so through the new clause.
- Claims in the new `Why:` text come from the skeptic's runs in `02-skeptic.md`, not re-run here:
  - nullability warning CS8603 with `!` (`dotnet build`);
  - rebinding to the `Expression` operator (`dotnet run`);
  - CS9342 and CS1946 (`compile-fixture.sh`).
- The claim that the built-in delegate `+`/`-` is not a user-defined operator is from Roslyn's binding model and was not run here. The implementer's test for entries 2 and 3 (delegate `+` with the pair) confirms it.
- `scripts/test.sh --project architecture`: 280 passed, 2 failed. The failures are the same two expected ones as in 01, owned by the test implementer: `EveryRequirementOfAnEnforcedSpecIsCovered` (RH3004-012 untested) and `EveryRequirementReferenceNamesAnActiveRequirement` (RH3004-005 tags).

## Output questions

_None._ Answers 1–3 settle every listed output. The user-defined-operator withholding keeps today's output, so it is a rare-class withholding and nothing is in question.

## Internal choices

- The user-defined-operator refusal is a clause of RH3004-012, not its own requirement (Decision 3, the skeptic's recommendation). The alternative was a new ID.
- RH3004-012 was retitled to name the null-forgiving operand. The alternative was to keep the title and mention `!` only in the body. The ID is unchanged and no test quotes the title.

## Follow-up candidates

_None_ new. The argument-position expression-tree overload candidate is already in `00-lead.md`.
