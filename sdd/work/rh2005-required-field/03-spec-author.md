Role: spec author
Commit: bfed851
Verdict: spec written

Carries out decisions 6 (a), 7, and 8 of `00-lead.md`. This handover replaces `02-spec-author.md` and its own first version (`10d0a55`).

## Changed requirements

- RH2005-006 — The fix is withheld for a field that is or may be `required` — added by this run (a clarification, no change doc: SHARED-FIX-003, unchanged, demands it where the result does not compile). The fix is withheld when
  - the field carries `required`;
  - the file holds the whole word `required` in excluded code, comments and literals included; or
  - the file holds an active token written `required`, modifier or name, and a conditional directive anywhere.
- RH2005-005 — clarified: its pointer names a file that holds both a conditional directive and the word
- RH2005-001 — clarified earlier in this run; unchanged here

`Uses` gains SHARED-FIX-012, for the sentence on the gap of decision 8. The ledger holds RH2005-006. The code owners, the index, and the rule page are unchanged; a withheld fix does not change the page.

## Examples for the tests

Every test below tags RH2005-006. `NEVER` is not defined. In every input the diagnostic is still reported.

**The examples of RH2005-006**

| # | Example | Expected |
|---|---|---|
| E1 | active `required`, behind and in front of `public`, also in a `private` nested type | no fix for both fields |
| E2 | Fix All over `A`, `required B`, `D`, no directive in the file | `A` and `D` become `private`, `B` stays and is still reported |
| E3 | excluded `required` among the field's own modifiers | no fix |
| E4 | the word in an excluded comment of another type | no fix |
| E5 | active `required` modifier of another member, which the other build gives to the field | no fix |
| E6 | active field name `required`, which is the field's modifier in the other build | no fix |
| E7 | a `required` property and a field named `required`, no conditional directive in the file | the field becomes `private` |
| E8 | a conditional directive, with the word only as active `@required`, in an active comment, and in excluded `requiredCount` | the field becomes `private` |

**More inputs, no fix offered.** Unless the row shows a type, the input is the body of `public class C`; `/` separates lines.

| # | Input | Distinct because |
|---|---|---|
| N1 | `#if NEVER` / `required` / `#endif` / `public int Y;` | in front of the first modifier (RH2005-005 alone would not withhold) |
| N2 | `public volatile` / `#if NEVER` / `required` / `#endif` / `int Y;` | behind a later modifier |
| N3 | `public` / `#if !NEVER` / `required` / `#endif` / `int Y;` | the active branch holds the field's own modifier |
| N4 | `public` / `#if NEVER` / `required` / `#else` / `volatile` / `#endif` / `int Y;` | excluded branch with an active `#else` |
| N5 | `public` / `#if !NEVER` / `int Y;` / `#else` / `required int Y;` / `#endif` | excluded word behind the field |
| N6 | `#if NEVER` / `required` / `#else` / `}` / (blank) / `public class D` / `{` / `#endif` / `public int Y;` | the `#if` block spans two types |
| N7 | `#if NEVER` / `/*` / `#endif` / `#if NEVER` / `// */ required` / `#endif` / `public int Y;` | a comment opened in one excluded piece and closed in the next |
| N8 | `public class C { public int Y; }`, then `public class D` whose body is `#if NEVER` / `private string _text = "not required";` / `#endif` | the word in an excluded literal of another type |
| N9 | `public class C { public int Y; }`, then `#if NEVER` / a whole `public class D` with `public required int X { get; set; }` / `#endif` | excluded code outside every type |
| N10 | `public required int X { get; set; }` / `#if NEVER` / `private int _a;` / `#endif` / `public int Y;` | the directive has nothing to do with the active `required`; harmless, refused by decision 7 |
| N11 | `public record R` with `public required int Y;` | record class |
| N12 | `private const int required = 1;` / `private int _a =` / `#if NEVER` / `0;` / `#endif` / `required` / `#if !NEVER` / `;` / `#endif` / `public int Y;` | the name is read in an initializer |
| N13 | `private int M(int required)` / `{` / `#if NEVER` / `return 0;` / `}` / `#else` / `return` / `#endif` / `required` / `#if !NEVER` / `;` / `}` / `#endif` / `public int Y;` | the name is read in a method body |
| N14 | `private enum E` / `{` / `A` / `#if NEVER` / `}` / `#else` / `,` / `#endif` / `required` / `#if !NEVER` / `}` / `#endif` / `public int Y;` | an enum member |
| N15 | `public class C` / `#if NEVER` / `{` / `private int _a;` / `#else` / `(int` / `#endif` / `required` / `#if !NEVER` / `)` / `{` / `#endif` / `public int Y;` / `}` | a primary constructor parameter of the field's own type (whole file) |

**More inputs, fix offered** (`public` of `Y` becomes `private`, nothing else changes)

| # | Input | Distinct because |
|---|---|---|
| O1 | `public required int X` / `{` / `get;` / `#pragma warning disable CS0649` / `set;` / `}` / `public int Y;` | the file's directive is not conditional |
| O2 | `private string _text = "required";` / `#if NEVER` / `#endif` / `public int Y;` | the word in an active literal |
| O3 | `#define required` in front of `public class C`, whose body is `#if required` / `#endif` / `public int Y;` | the word on directive lines |
| O4 | two files: `public partial class C` with `public int Y;`, and another part with `#if NEVER` / `public required int X { get; set; }` / `#endif` | excluded code in another file |

## Examples checked

- `scripts/compile-fixture.sh`: all 11 blocks of RH2005-006, taken from the spec without the markup, compile with and without `#define NEVER`, 22 of 22.
- `scripts/apply-fix.sh --diagnostics-only RH2005`, LF and CRLF: the reported spans are the marked ones; the output blocks of E7 and E8 report nothing.
- `scripts/apply-fix.sh RH2005`, today's code, LF and CRLF alike:
  - E1 and E2 `invalid-result`, E3 to E6 `fixed`: each must become withheld (for E2, `B` alone);
  - E7 and E8 `fixed` with exactly the output block: must stay;
  - N1, N2, N4 to N10, and N12 to N15 `fixed`, N3 and N11 `invalid-result`: each must become withheld;
  - O1 to O3 `fixed`: must stay.
- Every N and O input above except O4 compiles with and without `NEVER`. With `NEVER` defined, the results of E5, E6, N1, N2, N4 to N7, and N12 to N15 report CS9032; the results of O1 to O3 compile in both builds.
- N1 to N4, N6 to N9, and N11 were run for the first version of this handover, and nothing they depend on has changed since. O4 was not run: `apply-fix.sh` puts each file in a project of its own.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-006: no test covers it". The test implementer's tags resolve it. One phrase of RH2005-006 was reworded after this run, with no ID, heading, or example changed.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix where the result does not compile; decisions 6 and 7 cover the harmless fields refused with it.

## Still uncovered

Only the gap of decision 8, which RH2005-006 names with a reference to SHARED-FIX-012. No test is needed for it. Two forms, both `fixed` today with CS9032 in the other build:

- `#if NEVER` / `/*` / `#endif` / `#if true` / `// */ required` / `public int Y;` / `#endif` — the word in an active comment; the same with `private string _s = "*/ required //";`
- `#if NEVER` / `/*` / `#pragma warning disable // */ required` / `#endif` / `public int Y;` — the word on a directive line

No other shape was found. Checked besides the tables: a string or comment opened in the active branch that holds `#else` and `required`, also an interpolated string and the hole of one, gets no fix today (SHARED-FIX-012); `r\u0065quired` is not a modifier.

## Internal choices

1. "Whole word" in excluded code is read as: no identifier character directly in front or behind. `requiredCount` does not count; an excluded `@required` does, while an active `@required` does not (decision 7).

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.
