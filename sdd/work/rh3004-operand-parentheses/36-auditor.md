Role: auditor
Commit: 1e4a2024e63945891cb6d7a32299cf3a68aebb7c
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers the architecture-finding change for finding #8 (Decision 23 of `00-lead.md`): head 1e4a202 against the previously audited commit 67572f7. It is a delta audit, not a full one. I read `00-lead.md` (Decision 23) and handovers 32 to 35.

State checks:

- The checkout is 1e4a202, and no tracked file is modified.
- `git ls-remote origin refs/heads/main` gives 725726300134da0351f5ffe60769816387b2b7c8. It is an ancestor of HEAD; the merge 1e4a202 brings it in.
- The merge is clean: `git diff 7257263 1e4a202` outside the run's own files is empty. Its changes from main (the RH5114 code-fix line and the squad note `2026-12-10-rh5114-shared-doc-comment-test.md`) are outside this audit.
- `scripts/lane-check.sh behavior-change`: confirmed.

The delta without the merge (`git diff 67572f7 1e4a202^1 -- . ':!sdd/work'`) is three files, and it matches handovers 32 and 33:

- `sdd/specs/analyzer/RH3004.md`: the normative sentence of RH3004-013, its `Why:`, one lead-in, a new example block (the argument), and a second lead-in;
- `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`: entry 9 and the decision paragraph;
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`: one new test and three corrected comments.

No production line changed, and no guard or shared helper changed. Scope did not grow. I reuse every code-path result of `26-auditor.md` and `31-auditor.md`. I trust the cleaner's Release build and test run (34: 0 warnings, 285 RH3004 tests pass), so I re-ran no test.

Evidence, all on the head tree:

- `/tmp/aud36/fx`: 8 fixtures, each an anonymous method whose body calls an undeclared method, in an argument (generic inference, `Func<int>` return, two overload sets, object creation), a cast operand, an event `+=`, and a field initializer. I ran them with `scripts/apply-fix.sh RH3004`, under LF and CRLF.
- `/tmp/aud36/probe`: the `dotnet run` project of `31-auditor.md`, referencing the Release `Reihitsu.Core.dll`, with new cases. It prints, per input:
  - the compiler errors;
  - `SemanticModel.GetConversion(anonymousMethod).Exists`;
  - the converted type;
  - `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType`.

### Previous findings

| # | Status | Why |
|---|---|---|
| 8 | closed | Every location #8 named is changed. The error list is gone from RH3004-013. The CS8917 member is now stated by its cause (no natural type), and the natural-type `object` case is stated as fixed. "bound the lambda to no type" and the three "convert(s) to no type" comments now say the compiler reports no conversion. The change doc's decision paragraph and entry 9 name the position. The argument member has a test, `SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix`. All members #8 listed hold: the argument (`N(delegate () { Foo(); })`), the cast operand, `a + …`, and a local `a += …` are fixed, and the variable initializer, `return`, `!`, `( )`, and `?:` are withheld. The new text names them correctly, or does not name them. A member #8's enumeration did not name now fails; that is finding #9, which repeats #8. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 9 | medium | `sdd/specs/analyzer/RH3004.md`, RH3004-013, the sentence "The same error elsewhere can leave the conversion in place: in an argument, a cast operand, or the value of `+=`, an anonymous method whose body calls a method that is not declared still converts to the delegate type, the lambda keeps the same error, and the fix is offered, as for CS9342 above." Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`: entry 9's closing paragraph ("in an argument, a cast operand, or the value of `+=`, an anonymous method whose body calls a method that is not declared still converts to its delegate type, and the fix is offered with the same error"), and the decision paragraph ("an error in the body … leaves it in an argument, a cast operand, or the value of `+=`, where the fix is offered with the same error"). | FC-044, FC-016 | #8 | PR-introduced (by Decision 23's text; at 67572f7 the text made no claim about `+=`) | The new sentence states a whole position, "the value of `+=`", as one where the conversion stays and the fix is offered. Whether it stays depends on what the `+=` assigns to. For an event, the compiler reports no conversion for an anonymous method with a body error, so the shared check withholds the fix. `event Action E; … E += delegate () { Foo(); };` gets no fix (`/tmp/aud36/fx/g3.cs`, LF and CRLF: `no-fix-offered`). The probe gives `GetConversion(anon).Exists == False` and `BindsAsBefore… == False` for a field-like event, an event with custom accessors, `d.E += …` on another object, and `E -= …`. The code is right: this is the class's definition, no conversion in the anonymous method's position. The spec and the change doc state the opposite for this member. The members that hold are a local, a parameter, a field, or a property as the `+=` target, `-=` on a local, and every argument and cast shape I tried. See *Finding 9 in detail*. | Refuse by the cause in the text. Neither text should state, for a whole position, whether the conversion stays. Give the other side only as the concrete example the spec already shows and tests: "the same error can leave the conversion in place, as in this argument: …". Drop "a cast operand, or the value of `+=`" as a position-wide claim, or tie each to its exact code: `a += …` with `Action a` a variable, and `(Action)delegate () { Foo(); }`. Make the same change in entry 9's closing paragraph and in the decision paragraph. No production change, and no test is needed beyond the existing argument test. The owner re-derives the wording. |

### Finding 9 in detail

**`/tmp/aud36/probe`, at the head's Core.** All cases have `using System;`, and all have a CS0103 body error (`Foo` undeclared) unless noted.

| Case | `GetConversion(anon).Exists` | Converted type | `BindsAsBefore…` |
|---|---|---|---|
| `a += delegate () { Foo(); };`, `Action a` parameter | True | `System.Action` | True |
| `F += …`, field `Action F` | True | `System.Action` | True |
| `P += …`, property `Action P { get; set; }` | True | `System.Action` | True |
| `a -= …`, `Action a` parameter | True | `System.Action` | True |
| `E += …`, `event Action E` | **False** | `System.Action` | **False** |
| `E += …`, event with `add {} remove {}` | **False** | `System.Action` | **False** |
| `d.E += …`, public event of another class | **False** | `System.Action` | **False** |
| `E -= …`, `event Action E` | False | `System.Action` | False |
| `E += delegate () { return Foo(); };`, `event Func<int> E` | **False** | `System.Func<int>` | **False** |
| `E += delegate () { Foo(); };`, event, `Foo` declared (no error) | True | `System.Action` | True |
| `G(delegate () { return Foo(); })`, `void G<T>(Func<T> f)` | True | `System.Func<?>` | True |
| `N(…)` with `N(Func<int>)` and `N(Func<string>)` | True | `System.Func<int>` | True |
| `N(…)` with `params Action[]`, as a named argument, as a delegate-invocation argument, as an indexer argument | True | `System.Action` | True |
| `event Action E = delegate () { Foo(); };`, and `Action P { get; } = …` | False | `System.Action` | False |
| `a = delegate () { Foo(); };`, simple assignment | False | `System.Action` | False |

**`apply-fix.sh`, `/tmp/aud36/fx`.** 12 fixed, 4 no-fix-offered, no `invalid-result`, and LF and CRLF agree.

- **Fixed:**
  - `g1`: generic argument, to `G(() => Foo())`;
  - `g2`: `Func<int>` argument;
  - `g4`: `N(Action)` / `N(Action<int>)`;
  - `g5`: `(Func<int>)(() => Foo())`;
  - `g7`: `new C(…)`;
  - `g8`: `N(Action)` / `N(Func<int>)`.
- **No fix offered:**
  - `g3`: event `+=`;
  - `g6`: field initializer, which agrees with the spec's variable-initializer example.

**Why this repeats #8 (and #5).** The decision is the same in all three: which anonymous methods in code that does not compile keep the RH3004 fix. The components are the same too: RH3004-013's prose against the compiler's conversion result, which `RewriteBindingUtilities.BindsAsBefore` reads at `src/Reihitsu.Core/RewriteBindingUtilities.cs` line 68.

- In #5, the prose listed errors without positions.
- In #8, the errors were tied to positions.
- Now positions are named as whole categories, and the conversion depends on a further axis inside one category: an event or a variable as the target of `+=`.

Each time, the text restates by category what the compiler computes, and the next audit finds the next axis.

**Why medium, not high.** The code follows the class's defining clause, which the spec states correctly. The withheld event `+=` member is code that does not compile, and it falls under entry 9's class statement ("whatever error takes the conversion away"). So no visible output is undocumented or undecided. The defect is normative text that names an input as fixed when the code withholds the fix. Every location is spec or change-doc prose, so the repair cannot reach compiled behavior, diagnostics, or rule metadata. I still report `findings`, not `pass, text cleanup`, as `31-auditor.md` did for #8: the text is a requirement statement that tests and later runs derive from, and this is the third finding of the class.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Code that already has no conversion (the absolute check `GetConversion(replacement).Exists == false` in `RewriteBindingUtilities.BindsAsBefore`, line 68) | The replacement's conversion in its position | RH3004-013's "the same error elsewhere can leave the conversion in place" sentence, and the change doc's entry 9 and decision paragraph | The defining clause agrees. The position-wide claim for `+=` disagrees for an event target (finding #9). The argument and cast claims agree on every shape sampled. | finding #9 |
| Every other guard | — | — | Unchanged since 67572f7: no production code changed. The rows of `26-auditor.md` and `31-auditor.md` stand. | holds (reused) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether code binds as before when an expression is replaced | Unchanged: the one owner is `Reihitsu.Core/RewriteBindingUtilities`, used by RH3106 and RH3004. The delta touches no code. | one owner |
| Which code that does not compile keeps the fix | The code's owner is the shared check. The prose statements are RH3004-013 (normative sentence and `Why:`), change-doc entry 9, and the decision paragraph. | Finding #9: the prose again restates the computed result by category |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix` (new) | An anonymous method in an argument whose body has CS0103 gets the fix, with exact block-body text, iterative and Fix All, and the CS0103 stays in the result | No fix offered, other text, or the error gone or moved | `Verify`, with `FixedState` and `BatchFixedState` `MarkupMode.Allow`, so `{\|CS0103:Foo\|}` is an expected compiler diagnostic in the fixed source; the same pattern as the CS9342 test beside it | adequate. The input and expected text are RH3004-013's new block, verbatim. |
| Three corrected comments (lines 1060, 1193, 1216) | — | — | — | text only; each now says the compiler reports no conversion, which the probe confirms (`Exists == False`, converted type still the delegate type) |

**Check 10.** The new expected value is decided. It is RH3004-003's output as on main: `32-spec-author.md` ran it on 2e9d7af and got the same fix. Its block layout matches the existing argument outputs. The rule page is unchanged in this delta.

## Failure classes dismissed

- **FC-001 to FC-015, FC-018 to FC-030, FC-032 to FC-043, FC-045, FC-046:** the delta changes no production code. The results of `26-auditor.md` and `31-auditor.md` for these classes are reused unchanged.
- **FC-016:** the enumeration miss on the `+=` target axis is finding #9.
- **FC-017:** see *Assertion adequacy*.
- **FC-031:** the changed test comments and the new test's summary describe the tested code. No `TODO`, and no tracker number.
- **FC-033, FC-034:** the new spec block is used verbatim in the test, and the CS0103 marks are added only as compiler markup.
- **FC-035:** the expected value comes from the spec and was checked on 2e9d7af (32).
- **FC-044:** the code reads the compiler's result. The prose restates it by position category (finding #9).

## Architecture findings

Finding #9 repeats the class of #8 and #5.

- **Components.** On one side, RH3004-013's prose: the "the same error elsewhere" sentence, change-doc entry 9's closing paragraph, and the decision paragraph. On the other, the compiler's conversion result, which `RewriteBindingUtilities.BindsAsBefore` reads (`src/Reihitsu.Core/RewriteBindingUtilities.cs`, line 68).
- **The decision they share.** Which anonymous methods in code that does not compile keep the RH3004 fix.
- **The places that show the disagreement.** `event Action E; … E += delegate () { Foo(); };` is withheld, while the prose says the value of `+=` keeps the conversion and the fix.
- **Structural cause.** One rule is stated in more than one place. The prose describes, by category of position, a result only the compiler computes. Each audit of the run has found one more axis that splits a category: the error in #5, the position in #8, and the target of `+=` now.
- **What would end it.** Keep the class stated only by the compiler's result. Keep the examples as concrete code, each marked as an example, with no claim that covers a whole category. Naming more categories, or splitting `+=` into variable and event, would leave the next axis open.

## Hints

- At 1e4a202, the variable-initializer claim holds for a local and a field. The probe adds an event field initializer, a property initializer, and a simple assignment `a = delegate () { Foo(); };`: all have no conversion and are withheld. The spec makes no claim about them, so they are no finding. They show again that whether the conversion stays follows how the compiler binds the target, not the syntax category.

## Follow-up candidates

_None._
