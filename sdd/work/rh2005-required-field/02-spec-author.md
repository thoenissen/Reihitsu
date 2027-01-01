Role: spec author
Commit: f42a4e7
Verdict: spec written

## Changed requirements

- RH2005-006 — The fix is withheld for a field that is `required` in any build — added (a clarification: SHARED-FIX-003, unchanged, already demands it; no change doc)
- RH2005-001 — clarified: names RH2005-006 next to RH2005-005 as a requirement that withholds the fix
- RH2005-005 — clarified: a comment or directive line in front of the first modifier does not withhold the fix *by itself*; RH2005-006 decides an `#if` block there

The ledger holds RH2005-006. `Uses`, the code owners, the index, and the rule page are unchanged; the page is left alone because a withheld fix does not change it.

## Examples for the tests

RH2005-006, every example. They also hold the sides of each condition: active and excluded, in front of and behind `public`, a block that reaches the declaration and one that does not, the word as modifier and as a name.

## Examples checked

All blocks of RH2005-006 were written as files without the markup, each also with `#define NEVER` in front.

- `scripts/compile-fixture.sh`: 14 of 14 compile, so every input and output compiles in both builds.
- `scripts/apply-fix.sh --diagnostics-only RH2005`: the reported spans are the marked ones, under LF and CRLF; the last output block reports nothing.
- `scripts/apply-fix.sh RH2005`, today's code:
  - `required` fields and the Fix All example: `invalid-result` (the defect);
  - both examples of excluded `required`: `fixed` (the defect; the results report CS9032 with `NEVER` defined, each compiled on its own, see below);
  - the last example (names, `volatile`, a block behind the field): `fixed`, and the result equals the output block. This must stay.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-006: no test covers it". The test implementer's tags resolve it.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix.

## Internal choices

1. **The excluded code that counts is wider than decision 2 words it.** Decision 2 looks at the gaps of the modifiers. These four shapes lie outside those gaps, compile in both builds, are `fixed` today, and their results report CS9032 with `NEVER` defined (each run):

   | Shape | Where the excluded `required` stands |
   |---|---|
   | `#if NEVER` / `[System.Obsolete] required` / `#else` / `[System.CLSCompliant(false)]` / `#endif` / `public int Y;` | in front of the attribute list |
   | `public` / `#if !NEVER` / `int` / `#else` / `required int` / `#endif` / `Y;` | behind the type |
   | `public` / `#if !NEVER` / `int Y;` / `#else` / `required int Y;` / `#endif`, also as two `#if` blocks | behind the `;`, outside the declaration |
   | `#if NEVER` / `required` / `#else` / `private int _other;` / `#endif` / `public int Y;` | in front of another member |

   RH2005-006 therefore looks at the `#if` blocks that have a directive in the declaration or directly in front of it, and at a block that starts in the declaration and ends behind it. The safe shapes decision 2 accepts as refused stay refused.
   Alternative: the gaps alone, which leaves these four shapes damaged.
2. **One shape is left that RH2005-006 does not decide and SHARED-FIX-003 forbids.** Two separate blocks in front of the field, with a whole member in the second:

   ```csharp
   public class C
   {
   #if NEVER
       required
   #endif
   #if !NEVER
       int X;
   #endif
       public int Y;
   }
   ```

   The input compiles; the fixed form with `NEVER` defined reports CS9032 (run). The requirement says that it does not decide this shape, rather than calling the fix allowed.
   Alternative: count the word `required` in all excluded code of the containing type's body. That covers this shape too, but it withholds the fix for every public field of a type that has a conditionally `required` property elsewhere, such as `#if NET7_0_OR_GREATER` / `required` / `#endif` / `public string Name { get; set; }`. Recommended: keep the requirement as written. The lead decides.
3. **Words in comments and literals of excluded code do not count.** They can never be the modifier. Alternative: every occurrence of the text.

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.
