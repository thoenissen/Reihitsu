Role: auditor
Commit: 67572f774a575df4a509b5134af8a547fc5d3670
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers repair round 2 only: head 67572f7 against the previously audited commit c87ef21 (`26-auditor.md`, findings #5 to #7). I read `00-lead.md` Decisions 20 to 22 and handovers 27 to 30.

State checks:

- The checkout is 67572f7, and no tracked file is modified.
- `origin/main` is 1cff47b916ac26b2b22b072d46e87634cba61e63 (`git ls-remote`). It is an ancestor of HEAD.
- `scripts/lane-check.sh behavior-change`: confirmed.
- The run's diff against main is still the same seven files plus `sdd/work/`.

The repair diff (`git diff c87ef21 67572f7 -- . ':!sdd/work'`) matches handovers 27 to 29:

- RH3004-013: the sentence on code that already has an error, the list of its members, the `Why:`, and a new example block;
- change-doc entry 9 and the decision paragraph;
- removal of `using Reihitsu.Analyzer.Core;` from the RH3004 provider;
- two new tests and the updated class summary in `RH3004UseLambdaSyntaxOperandTests`.

No production line changed apart from the `using`, and no guard or shared helper changed. Scope did not grow. I reuse every code-path result of `26-auditor.md`. I trust the cleaner's Release build (29: 0 warnings, 284 RH3004 tests pass), so I re-ran no test.

Evidence, all on the head tree:

- `/tmp/aud31/pos`: 15 fixtures, each an anonymous method with an error, in a different position.
- `/tmp/aud31/obj`: fixtures for an `object` target.
- I ran both with `scripts/apply-fix.sh RH3004`, under LF and CRLF.
- `/tmp/aud31/probe`: a `dotnet run` project that references the Release `Reihitsu.Core.dll`. Core is unchanged since c87ef21. It prints, per position:
  - the compiler errors;
  - `SemanticModel.GetConversion(anonymousMethod).Exists`;
  - the converted type;
  - `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType`.

### Previous findings

| # | Status | Why |
|---|---|---|
| 5 | closed | Every member #5 listed is a variable initializer: the CS0103 body error on the expression-body and the block-body path, CS1662, CS1593, CS1661, CS8917, CS0246, and CS1660. RH3004-013 now states that each of them is withheld, and the code withholds each one. The body-error member has a test: `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix`, which failed on 2e9d7af. Its other side is `AnonymousMethodWhoseBodyCallsDeclaredMethodsKeepsTheFix`. Change-doc entry 9 lists the members. The `Why:` no longer says "once the type binds". A member that #5's enumeration did not name now fails; that is finding #8, which repeats #5. |
| 6 | closed | The `using` is gone. No type of `Reihitsu.Analyzer.Core` is referenced in the file (`26-auditor.md`), and the Release build has 0 warnings (29). |
| 7 | closed | The class summary now names the pair and its trivia, and every case where the fix is withheld that the class holds: operand, argument, indexer argument, collection-initializer element, no conversion, and Fix All. Each test in the class falls under one of these, or is the other side of one. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 8 | medium | `sdd/specs/analyzer/RH3004.md`, RH3004-013: the sentence "Its members include an error in the body … (CS0103), a returned value that does not convert … (CS1662), a parameter list that does not match … (CS1593, CS1661), a target type that gives no delegate type, as `object` (CS8917) …", and the `Why:` sentence "it has bound the lambda to no type in its position". Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`, decision paragraph: "Where the compiler reports no conversion for the anonymous method — for an error in its body, a returned value or a parameter list that does not match the delegate type, a target type that gives no delegate type …". Test comment in `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix`: "so the anonymous methods convert to no type". | FC-044, FC-016, FC-031 | #5 | PR-introduced (by repair round 2's text; at c87ef21 the spec offered the fix for these inputs, as the code does) | The defining condition, "the compiler reports no conversion for the lambda in the anonymous method's position", matches the code. The repair then lists errors as members of the class without naming a position, and whether an error removes the conversion depends on the position. In a variable initializer, a `return`, behind `!` or `( )`, and in a `?:` branch, the compiler reports no conversion for these errors, and the fix is withheld. In an argument, a cast operand, an operand of `+`, `-`, or `??`, and the value of `+=`, the compiler keeps the conversion for the same errors. The fix is then offered under the CS9342 sentence, with the same error, as on `main` for the argument and `+=`. So the spec names these inputs as withheld members, and the code fixes them. The `object` (CS8917) member reads as if an `object` target withheld the fix, but `object e = delegate (int value) { return value; };` is fixed: the anonymous method has a natural type. CS8917 comes from the anonymous method having no natural type, not from the target. The `Why:` and the test comment say the lambda is bound to "no type". In fact `GetTypeInfo(…).ConvertedType` is the delegate type, for example `System.Action`; only the conversion does not exist. See *Finding 8 in detail*. | Refuse by the cause in the text, as Decision 20 intended. State the class only by the compiler's result. Either drop the list of errors, or tie each example to the position it holds in: "in a variable's initializer, for example, an error in the body (CS0103) …". Add one sentence saying that the same error elsewhere can leave the conversion in place, as in an argument or a cast operand, where the preceding sentence offers the fix with the same error. Give the CS8917 example by its cause, an anonymous method without a natural type such as one that returns `null` with `object` as the target. Replace "bound the lambda to no type" and "convert to no type" with "reports no conversion". Make the same change to the change doc's decision paragraph. If the spec gains the sentence on arguments or casts, add a test of one such member, for example `N(delegate () { Foo(); })` fixed with CS0103 kept. No production change. The owner re-derives the wording. |

### Finding 8 in detail

**Mechanism.** From `/tmp/aud31/probe`, at the head's Core:

| Position | Input (`using System;`) | Errors | `GetConversion(anon).Exists` | Converted type | `BindsAsBefore…` |
|---|---|---|---|---|---|
| variable initializer | `Action b = delegate () { Foo(); };` | CS0103 | False | `System.Action` | False |
| `return` | `return delegate () { Foo(); };` | CS0103 | False | `System.Action` | False |
| argument | `N(delegate () { Foo(); });`, `void N(Action a)` | CS0103 | True | `System.Action` | True |
| cast operand | `(Action)delegate () { Foo(); }` | CS0103 | True | `System.Action` | True |
| operand of `+` | `a + delegate () { Foo(); }`, `Action a` | CS0019 | True | `System.Action` | True |
| operand of `??` | `a ?? delegate () { Foo(); }` | CS0019 | True | `System.Action` | True |
| value of `+=` | `a += delegate () { Foo(); };` | CS0103 | True | `System.Action` | True |
| argument, return type | `N(delegate () { return 1; })`, `void N(Func<string> a)` | CS0029, CS1662 | True | `Func<string>` | True |
| argument, parameter count | `N(delegate (int x) { return 1; })`, `void N(Func<int> a)` | CS1593 | True | `Func<int>` | True |
| cast operand, return type | `(Func<string>)delegate () { return 1; }` | CS0029, CS1662 | True | `Func<string>` | True |

**`apply-fix.sh`, `/tmp/aud31/pos`.** Each result is the same under LF and CRLF, and no run reports `invalid-result`.

- **Fix offered:**
  - argument: `N(() => { Foo(); })`;
  - cast operand;
  - `a + (() => { Foo(); })` and `(() => { Foo(); }) + a`;
  - `-`;
  - `??`;
  - `+=`;
  - cast operand with a body error in an expression body.
- **No fix offered:**
  - variable initializer;
  - `return`;
  - `!`;
  - `( )`;
  - `?:` branch.
- **`/tmp/aud31/obj`:**
  - `object e = delegate (int value) { return value; };` is fixed to `object e = (int value) => value;`.
  - `object e = delegate (int value) { return null; };` gets no fix (CS8917).

**Why this repeats #5.** The decision is the same: which code that does not compile keeps the RH3004 fix. The components are the same too: RH3004-013's text against the compiler's conversion result, which `RewriteBindingUtilities.BindsAsBefore` reads. In #5 the text was narrower than the result; now it is wider. In both, the text restates as a list of errors what the compiler computes. #5's enumeration varied the error and kept the position fixed: only declaration initializers, plus one unresolved-method argument without a body error. The position axis is the member it missed.

**Why medium, not high.** The code is right by Decisions 18 and 20, and nothing about the members in question changes compared with main:

- For the argument and the `+=` value, main fixed them, and the head fixes them.
- For the cast and binary operands, the fix is the pair that entries 1 to 3 of the change doc show, applied to code that already has the error.

So no visible output is undocumented or undecided. The defect is the normative text, which names inputs as withheld that the code fixes. Every location of the finding is spec, change doc, or a test comment, so the repair cannot reach compiled behavior, diagnostics, or rule metadata.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Code that already has no conversion (the absolute check `GetConversion(replacement).Exists == false` in `RewriteBindingUtilities.BindsAsBefore`, line 68) | The replacement's conversion in its position | RH3004-013's sentence on code that already has an error, and its list of members | The defining clause agrees. The list of members disagrees on the position axis (finding #8). | finding #8 |
| Every other guard | — | — | Unchanged since c87ef21. The repair changed no guard, and the rows of `26-auditor.md` stand. | holds (reused) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether code binds as before when an expression is replaced | Unchanged since `26-auditor.md`: the one owner is `Reihitsu.Core/RewriteBindingUtilities`, used by RH3106 and RH3004. The repair touched no code that owns a policy. | one owner |
| Which code that does not compile keeps the fix | The code's owner is the shared check. The prose statements are RH3004-013, its `Why:`, and the change doc's decision paragraph. | Finding #8: the prose lists cases of the computed result again |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix` | No action for either body-error anonymous method in a variable initializer, on the expression-body and the block-body path | An action for either diagnostic | `VerifyNoCodeFixIsOffered` (checks every reported diagnostic), with the CS0103 errors marked as expected compiler diagnostics | adequate. It failed on 2e9d7af with "No code fix may be offered" (28). |
| `AnonymousMethodWhoseBodyCallsDeclaredMethodsKeepsTheFix` | With the methods declared, both get the fix, with exact text | No fix, or other text | `Verify` (iterative and Fix All) | adequate. The expected text is RH3004-003 as on main, decided: it passes on 2e9d7af (28), and the block alignment matches change-doc entry 9's "Before". |
| Members of finding #8 (argument, cast, operator operand with an error that keeps the conversion) | — | — | none | needed only if the spec states them (finding #8) |

**Check 10.** Both new expected values are decided:

- The no-fix result for the body-error member is decided by Decision 20, a rare class of code that does not compile.
- The fixed text in `AnonymousMethodWhoseBodyCallsDeclaredMethodsKeepsTheFix` is RH3004-003 as on main.

The rule page is unchanged in this round.

## Failure classes dismissed

- **FC-001 to FC-015, FC-018 to FC-030, FC-032 to FC-043, FC-045, FC-046:** the repair changed no production code apart from removing a `using`. The results of `26-auditor.md` for these classes are reused unchanged.
- **FC-016:** the class of #5 is now stated by its cause. The enumeration miss on the position axis is finding #8.
- **FC-017:** see *Assertion adequacy*.
- **FC-031:** the changed class summary is correct (#7 closed). The test comment's "convert to no type" is part of finding #8.
- **FC-033, FC-034:** the new RH3004-013 block is used verbatim in the test, and the CS0103 marks are added only as compiler markup.
- **FC-035:** the expected values come from the spec, checked on 2e9d7af (27, 28).
- **FC-044:** the code reads the compiler's result. The prose restates it as a list (finding #8).

## Architecture findings

Finding #8 repeats the class of #5.

- **Components.** On one side, RH3004-013's text: the normative member list, the `Why:`, and the change doc's decision paragraph. On the other, the compiler's conversion result, which `RewriteBindingUtilities.BindsAsBefore` reads at `src/Reihitsu.Core/RewriteBindingUtilities.cs` line 68.
- **The decision they share.** Which anonymous methods in code that does not compile keep the RH3004 fix.
- **The places that show the disagreement.** The rule is stated once as the compiler's result, which agrees with the code. It is stated a second time as a list of errors, which disagrees on the position axis: `N(delegate () { Foo(); });`, `(Action)delegate () { Foo(); }`, `a + delegate () { Foo(); }`, and `a += delegate () { Foo(); };` are fixed, while the list names their errors as withheld members.
- **Structural cause.** One rule is stated in more than one place: the prose lists what the compiler computes.
- **What would end it.** Keep only the statement by the result, plus examples tied to their position. More list entries would not.

## Hints

_None._ Decision 22's `IQueryable.Where` hint is already recorded.

## Follow-up candidates

_None._
