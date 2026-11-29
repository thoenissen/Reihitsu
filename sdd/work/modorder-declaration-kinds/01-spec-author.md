Role: spec author
Commit: d27d6d6
Verdict: change doc written

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Change doc: `sdd/changes/2026-11/modorder-declaration-kinds.md` (`Status: Draft`). Its `Visible output changes` lists five inputs (RH7105 on an enum, a destructor, a local function, an accessor; RH7106 on an enum and two accessors) with before (not reported) and after (reported, fix result), plus the one-sentence addition to both rule pages.

Premise: `scripts/apply-fix.sh RH7105` and `RH7106` over the issue's four inputs reported nothing on d27d6d6 (`no-diagnostic` for all 10 arms each). Both analyzers register only the eighteen declaration kinds of the old SHARED-MODORDER-001.

## Changed requirements

- SHARED-MODORDER-001 — The checked declarations — changed: adds enum, destructor, local function, and accessor declarations; adds a paragraph that an accessor's modifier list is judged apart from its property's or indexer's, with an example on each side; two new non-goals in `shared/modifier-ordering.md` (parameters, anonymous functions).
- RH7105-004 — The fix writes the canonical order — changed (example only): fix example for an enum, a destructor, a local function, and an accessor.
- RH7106-004 — The fix swaps the two keywords in place — changed (example only): fix example for an enum and the accessors of a property and an indexer.
- No new requirement IDs; `requirement-ids.txt`, `Uses` rows, and code owners are unchanged.
- Rule pages `documentation/rules/RH7105.md` and `RH7106.md`: one sentence each in `Description` naming the checked declarations. Examples unchanged.

## Examples for the tests

SHARED-MODORDER-001 (the three new examples: RH7105 on enum/destructor/local function/accessor; RH7106 on enum/property accessor/indexer accessor; the judged-apart example), RH7105-004 (new last example), RH7106-004 (new last example).

## Examples checked

Every `csharp` block of the three changed specs and the change doc was extracted (markup stripped) into a fixture directory outside the repository and run through `scripts/compile-fixture.sh <dir> --lang-version preview` (41 fixtures).

- SHARED-MODORDER-001, RH7105 new-kinds example: parsed only — `CS0227: Unsafe code may only appear if compiling with /unsafe` for the `unsafe extern ~C();` destructor (the existing RH7105-002 example with `unsafe` has the same error); otherwise compiles.
- SHARED-MODORDER-001, RH7106 new-kinds example: compiles.
- SHARED-MODORDER-001, judged-apart example: compiles. `apply-fix.sh RH7105` fixes only `static public int Q` → `public static int Q`, and `apply-fix.sh RH7106` only `internal protected int B` → `protected internal int B`, on d27d6d6 — the property-level parts match today's output; the accessor parts are the change.
- RH7105-004 new example, input and output: parsed only — CS0227 for the destructor, as above; otherwise compiles.
- RH7106-004 new example, input and output: compile.
- Change doc: all ten blocks compile except the destructor input and output (CS0227).
- `apply-fix.sh RH7105` and `RH7106` over every new input: no `parse-error`; `no-diagnostic` everywhere except the property-level parts of the judged-apart example noted above.
- Sibling checks behind the non-goals (compile-fixture): `this ref int`, `ref this long`, `scoped ref int`, `ref readonly int` parameters and `async static () => …`, `static async delegate { … }` all compile; `ref scoped int` gives CS9349 and `readonly ref int` gives CS9190.

`scripts/test.sh --project architecture` was not run: no requirement-ID reference, `Uses` row, or code owner was added or removed.

## Output questions

_None._ The four instances are the issue's own decision (P11 own gap, thoenissen/Reihitsu#1338); each is listed in the change doc's `Visible output changes` for the lead to turn into output questions as usual.

## Internal choices

- Accessors are checked through one clause, "every accessor declaration", not "`get`, `set`, `init`"; `add`/`remove` accessors cannot legally carry modifiers (CS1609), so the wider wording changes nothing for compiling code. Alternative: name only property and indexer accessors.
- An accessor's modifiers are a list of their own, judged apart from the property's; stated as a qualifier of SHARED-MODORDER-001 with both sides shown, rather than as a new requirement. Alternative: a separate requirement SHARED-MODORDER-004.
- The fix examples for the new kinds sit under RH7105-004 and RH7106-004 (example only, normative text unchanged) rather than under SHARED-MODORDER-001, whose examples state only what is reported.
- Parameters and anonymous functions are written as non-goals of `shared/modifier-ordering.md`: the RH7105 order contradicts C#'s required order for several parameter modifiers (verified above), and an anonymous function is an expression, a different construct under P11. Alternative: leave them unstated.
- Rule pages: one sentence each naming the checked declarations, since what is reported changes in the normal case; the issue's "Done when" asks for it. The Correction examples are untouched, so `RuleDocumentationExampleTests` is unaffected.

## Follow-up candidates

- **RH7105 · Declaration keywords must follow order — modifiers of a lambda or anonymous method** (outside the run's issue; a different construct, so a new-rule candidate rather than a widening). The formatter does not reorder modifiers either, so this is not a P11 finding; filing it is optional.

  Input:
  ```csharp
  using System;
  using System.Threading.Tasks;

  public class C
  {
      public void M()
      {
          Func<Task> f = async static () => await Task.Yield();
      }
  }
  ```

  Before (`main`): not reported.

  After, A (recommended): not reported; no rule checks anonymous-function modifiers.

  After, B: a new rule reports `async` and its fix writes `static async () => await Task.Yield()`.

  Why A: `async static` on a lambda is rare, and no caller or finding has asked for it.
