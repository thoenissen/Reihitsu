Role: spec author
Commit: c25591e
Verdict: spec written

Architecture route for auditor finding #4 (`17-auditor.md`). This pass carries out Decision 15 of `00-lead.md`. The prompt named the decision and the cause to state; it carried no suspected cause or hoped-for verdict beyond that.

## Changed requirements

- **RH3004-013 — The fix is withheld where the lambda changes what the code binds to — added.**
  - It states the withholding by its cause, written like RH3106-002. With the lambda in place of the anonymous method, the code around it would bind differently or would gain a compile error. That covers another converted type, and another, ambiguous, or missing method, constructor, indexer, user-defined operator, `Add` method, or inferred type argument. The lambda is checked inside the RH3004-012 pair where it gets one.
  - It applies wherever the anonymous method stands. It is not a list of positions or of wrappers.
  - The places it names are examples only: operands behind `( )`, `!`, `checked`/`unchecked`, collection and tuple elements, switch arms, and conditional branches; compound assignments; and arguments of invocations and object creations.
  - Fix All decides it on the code the earlier fixes produce (SHARED-FIX-002).
  - Code that already does not compile keeps the fix where the lambda leaves the same error. See *Output questions*.
  - Examples on both sides:
    - **Withheld, operators:** every member of finding #4, the members of finding #1, and `d += …`.
    - **Withheld, arguments:** `N` with `Func`/`Expression` overloads gives CS0121. `O` with `Delegate`/`Expression` overloads and `new P(…)` silently rebind. These are the follow-up candidate's members.
    - **Fix offered:** a user-defined operator without an expression-tree candidate (`e + (() => 1)`); the cast stop (`d + (Func<int>)(() => 1)`); a single-overload argument `Q(() => 1)`; and the ambiguous CS9342 operator.
    - **Fix All:** `T(delegate…, delegate…)` with `(Func, Func)`/`(Expression, Expression)` overloads gives `T(() => 1, delegate () { return 2; })`, and the second anonymous method stays reported.
- **RH3004-012 — changed.** The user-defined-operator paragraph and its SHARED-DIAG-005 walk are removed. So are the matching `Why:` sentences and the two user-defined examples, which moved into RH3004-013 in revised form. The third paragraph now ends: "Where RH3004-013 withholds the fix, no lambda is written, in any position." The pair rule itself is unchanged.
- **RH3004-003 — changed.** Its list of the requirements that withhold the fix names RH3004-013 instead of RH3004-012.
- **Header `Uses`:** SHARED-DIAG-005 is removed and SHARED-FIX-002 is added. SHARED-DIAG-011 and SHARED-FIX-003 were already there and are now cited by RH3004-013.
- **`sdd/specs/requirement-ids.txt`:** RH3004-013 is added.
- **Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`.** Status stays `Accepted`.
  - *Affected requirements*, *What*, and *Why* (third paragraph) are rewritten for the withholding by its cause.
  - *Visible output changes*:
    - **Entry 6** is rewritten. It shows every withheld member, with its "before" on `main` 2e9d7af.
    - **Entry 7** is new: a user-defined operator that binds the lambda as before, and the ambiguous case. Both had no fix before and get one after.
    - **Entry 8** is new: Fix All with two anonymous methods.
    - The intro now says entries 6 to 8 are on 2e9d7af.
    - *Unchanged* is adjusted.
  - The decision "A user-defined operator withholds the fix" is replaced by "The fix is withheld where the lambda changes what the code binds to".
  - Under *Alternatives*, the old "expression-tree candidate" bullet is replaced by two rejected alternatives: the wrapper walk, and the fix modelling overload resolution itself.
- **Rule page `documentation/rules/RH3004.md`: unchanged.** The changes are a withheld fix in a rare class, plus fixes offered in rare cases. Nothing changes in the normal case.

## Examples for the tests

- RH3004-013, example 1: one operator member per test or block, `a` to `l`, plus `d += …`. Each is reported and no fix is offered.
- RH3004-013, example 2: `N`, `O`, and `new P`. Each is reported and no fix is offered.
- RH3004-013, example 3: `e + …`, the cast, and `Q(…)`, each with its fixed text.
- RH3004-013, example 4: the ambiguous CS9342 case. It is fixed to `d + (() => 1)`, and the test must mark CS9342 in the input and in the output.
- RH3004-013, example 5: Fix All. The first anonymous method is fixed and the second stays reported with no fix offered.

Existing tests the test implementer must revisit:

- `SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix`: retag to RH3004-013. Its members now follow example 1.
- `OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix`: retag to RH3004-013.
- `SpecExampleCastBetweenTheOperandAndAUserDefinedOperatorKeepsTheFix`: retag to RH3004-013. It is now part of example 3.
- `OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix`: **flips**. The fix is now offered and gives `d + (() => 1)` with CS9342 kept. Rename the test and retag it to RH3004-013.
- Any other test tagged RH3004-012 for the user-defined clause.

`scripts/test.sh --project architecture` fails exactly one test, as it should until the tests are tagged: `EveryRequirementOfAnEnforcedSpecIsCovered`, with "RH3004-013: no test covers it". The other 281 pass.

## Examples checked

Fixtures are under `/tmp/sa18`.

- **RH3004-013, all spec blocks** (`/tmp/sa18/ex2`, markup stripped), with `scripts/compile-fixture.sh`:
  - Examples 1, 2, 3 (input and output), and 5 (input and output) compile.
  - Example 4, input and output, is parsed only, by design. Each gives exactly one error: CS9342, ambiguous between `operator +(D, F1)` and `operator +(D, F2)`.
- **Per member** (`/tmp/sa18/w`: m1 to m16 cover every member of examples 1 and 2 and the cast). All 16 compile. `scripts/apply-fix.sh RH3004` was run on c25591e and on `main` 2e9d7af, LF and CRLF:
  - **HEAD:**
    - m1 to m5 (direct, `( )`, `!`, `( ! )`, left `!`): no-fix-offered.
    - `checked`, `unchecked`, collection element, tuple element, `+=`, `O(…)`, `new P(…)`: fixed. These are wrong rebinds, so the code is not built yet.
    - Switch arm, conditional branch, `N(…)`: invalid-result.
    - Cast: fixed to `d + (Func<int>)(() => 1)`.
  - **`main`:**
    - Direct and cast: no-fix-offered.
    - `( )`, `( ! )`, `checked`, `unchecked`, collection, tuple, `+=`, `O`, `new P`: fixed. These are the "before" lines of entry 6.
    - `!`, left `!`, switch arm, conditional, `N`: invalid-result.
- **Run-time binding** (`/tmp/sa18/run`, `dotnet run`, net11.0):
  - `d += delegate…` binds the `Delegate` operator, and `d += () => 1` binds the `Expression` one.
  - `O` and `new P` bind `Delegate` before and `Expression` after.
  - `e + delegate…` and `e + (() => 1)` both bind `E+Delegate`.
  - `T(lambda, anon)` binds `T(Func, Func)`, the same as `T(anon, anon)`.
  - `T(lambda, lambda)` gives CS0121.
  - The finding #4 operator members are from `17-auditor.md`'s `dotnet run`.
- **Example 3, split per member** (`/tmp/sa18/ex/split`):
  - On HEAD: `e + …` no-fix-offered (not built yet); cast fixed, matches; `Q(…)` fixed to `Q(() => 1)`, matches.
  - On `main`: `e + …` and cast no-fix-offered; `Q` fixed.
- **Example 5 (Fix All)** on HEAD and on `main`: invalid-result, `T(() => 1, () => 2)`. That is entry 8's "before"; the change is not built yet.
- **`Why:` claims** (`/tmp/sa18/chk`):
  - `Expression<Func<int>> e = delegate () { return 1; };` gives CS1946.
  - The switch-arm and conditional members with a lambda give CS9342 plus CS8506 and CS0173.
- **Change-doc entries 6 to 8:** their inputs compile (`/tmp/sa18/cd`).

## Output questions

One block, flagged for the lead. Decision 15 fixes the check, and this is the output that check gives. I recommend no question: it follows answer 1A's pattern, and the classes are rare.

- **Input:**
  ```csharp
  class E { public static E operator +(E e, Delegate f) => e; }
  var a = e + delegate () { return 1; };
  ```
  The same holds for the CS9342 case: `d + delegate () { return 1; }` where `D` has `operator +(D, F1)` and `operator +(D, F2)`.
- **Real output** on `main` and on the run's earlier spec: no fix offered.
- **Output under Decision 15** (RH3004-013): `var a = e + (() => 1);`. In the ambiguous case it is `var a = d + (() => 1);` with the same CS9342.
- **Requirement IDs:** RH3004-013 and RH3004-012.
- **Competing reading:** keep withholding for every user-defined operator. That needs a second check beside the cause, the walk this decision removes. For the ambiguous case only, keep withholding where the original fails to bind; that is a special case beside the cause.
- **Recommendation:** offer the fix, as written. The binary-operand pair is answer 1A. The lambda binds as before, and the ambiguous code gains no error (SHARED-FIX-003).

## Internal choices

- **The withholding is a new requirement, RH3004-013, not a clause of RH3004-012.** It applies wherever the anonymous method stands, not only to pair positions. RH3004-012 was added in this run and has not shipped, so editing it is free. The alternative was to keep it as RH3004-012's second paragraph.
- **"Would convert to another type" is part of the condition, as in RH3106-002.** The implementer should then use `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType`. The alternative is `BindsAsBefore` alone, as Decision 15 words it. I know of no input where the two differ for an anonymous method versus its lambda: both have the same natural type, and an anonymous method converts to no expression tree. If the implementer finds the converted-type check withholds a common case, that is escalation 9 under Decision 15.
- **The replacement checked is the lambda inside the RH3004-012 pair where it gets one.** That is the node the fix writes.

## Follow-up candidates

- **Absorbed, not new.** The `00-lead.md` candidate "argument with `Expression` overloads, `+=`, conditional branch" is now covered by RH3004-013 (examples 1 and 2, change-doc entry 6). The lead can strike it from the follow-up list.
- **Still open.** The RH3004-003 comment-behind-`}` candidate from `05-spec-author.md` is unchanged.
