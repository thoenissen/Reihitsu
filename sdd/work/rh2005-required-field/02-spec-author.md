Role: spec author
Commit: a3e0931
Verdict: spec written

Carries out decision 5 of `00-lead.md`, which replaces decision 2 and the first draft (`6f409c9`).

## Changed requirements

- RH2005-006 — The fix is withheld for a field that is or may be `required` — added (a clarification: SHARED-FIX-003, unchanged, already demands it for the fields whose result does not compile; no change doc). It withholds the fix for a `required` field, and for every field whose containing type declaration holds the word `required` in excluded code between its first and last token, outside comments and literals.
- RH2005-001 — clarified: names RH2005-006 next to RH2005-005 as a requirement that withholds the fix
- RH2005-005 — clarified: a comment or directive line in front of the first modifier does not withhold the fix *by itself*; RH2005-006 decides excluded code that holds `required`, there and elsewhere in the type

The ledger holds RH2005-006. `Uses`, the code owners, the index, and the rule page are unchanged; the page is left alone because a withheld fix does not change it.

## Examples for the tests

RH2005-006, every example. In order: active `required`; Fix All; excluded `required` of the field itself; excluded `required` of another member and of a nested type; the other side of the boundary (another part, a type around the field's type); names, another excluded modifier, the word in an excluded comment and literal.

More inputs for the condition, each `fixed` today although the result reports CS9032 with `NEVER` defined. Each is the body of `public class C`:

| # | Body |
|---|---|
| 1 | `#if NEVER` / `[System.Obsolete] required` / `#else` / `[System.CLSCompliant(false)]` / `#endif` / `public int Y;` |
| 2 | `public` / `#if !NEVER` / `int` / `#else` / `required int` / `#endif` / `Y;` |
| 3 | `public` / `#if !NEVER` / `int Y;` / `#else` / `required int Y;` / `#endif` |
| 4 | `public` / `#if !NEVER` / `int Y;` / `#endif` / `#if NEVER` / `required int Y;` / `#endif` |
| 5 | `#if NEVER` / `required` / `#else` / `private int _o;` / `#endif` / `public int Y;` |
| 6 | `#if NEVER` / `/*` / `#endif` / `#if NEVER` / `// */ required` / `#endif` / `public int Y;` |

In input 6, the word is code in the other build: its comment runs from `/*` to `*/`. RH2005-006 therefore counts it, but each piece of disabled text read on its own shows the word behind `//`.

## Examples checked

All blocks of RH2005-006 were written as files without the markup, each also with `#define NEVER` in front.

- `scripts/compile-fixture.sh`: 18 of 18 compile, so every input and output compiles in both builds.
- `scripts/apply-fix.sh --diagnostics-only RH2005`: the reported spans are the marked ones; the last two output blocks report nothing.
- `scripts/apply-fix.sh RH2005`, today's code:
  - active `required` and Fix All: `invalid-result` (the defect);
  - excluded `required` of the field itself: `fixed` (the defect);
  - excluded `required` of another member or a nested type: `fixed`; the fix becomes withheld, as decision 5 accepts;
  - the last two inputs: `fixed`, and the changed lines give the output blocks. This must stay.
- The six inputs above and the shapes below: input and fixed form compiled with and without `NEVER`. Every input compiles in both builds.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-006: no test covers it". The test implementer's tags resolve it.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix where the result does not compile; decision 5 covers the harmless fields refused with it.

## Shapes decision 5 does not cover

Two shapes are `fixed` today, and the result reports CS9032 with `NEVER` defined. No condition was added for them, as instructed; RH2005-006 says that they do not withhold the fix *by this requirement*, so SHARED-FIX-003 still forbids the fix.

1. The `required` is active and belongs to another member in the analyzed build, and to the field in the other one:

   ```csharp
   public class C
   {
       required
   #if !NEVER
       public int X { get; set; }
   #endif
       public int Y;
   }
   ```

2. The `#if` block spans the boundary between two types, so the excluded word stands in front of the first token of `D`:

   ```csharp
   public class C
   {
   #if NEVER
       required
   #else
   }

   public class D
   {
   #endif
       public int Y;
   }
   ```

The mirrored shape of 2, whose excluded branch ends the type behind the field (`public` / `#if !NEVER` / `int Y;` / `}` / `#else` / `required int Y;` / `}` / `#endif`), gets no fix today: the excluded code outside the type's body names the field.

## Internal choices

_None._

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.
