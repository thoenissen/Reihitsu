Role: spec author
Commit: 8b4499f
Verdict: spec written

Carries out decision 6 of `00-lead.md`. This handover replaces `02-spec-author.md`.

## Changed requirements

- RH2005-006 — The fix is withheld for a field that is or may be `required` — added by this run, rewritten to decision 6 (a clarification, no change doc: SHARED-FIX-003, unchanged, demands it where the result does not compile)
- RH2005-005 — clarified: its pointer to RH2005-006 now says "everywhere else in the file"
- RH2005-001 — clarified earlier in this run; its pointer to RH2005-006 still holds and is unchanged here

The ledger, `Uses`, the code owners, the index, and the rule page are unchanged; a withheld fix does not change the page.

## Examples for the tests

Every test below tags RH2005-006. `NEVER` is not defined. In every input the diagnostic is still reported.

**The examples of RH2005-006**

| # | Example | Expected |
|---|---|---|
| E1 | active `required`, behind and in front of `public`, also in a `private` nested type | no fix for both fields |
| E2 | Fix All over `A`, `required B`, `D` | `A` and `D` become `private`, `B` stays and is still reported |
| E3 | excluded `required` among the field's own modifiers | no fix |
| E4 | the word in an excluded comment of another type | no fix |
| E5 | active `required` of a member that the other build cuts short | no fix |
| E6 | the other side: a `required` property with a whole `#if` block in front of its first token, excluded `requiredCount`, a type and a field named `required` | both fields become `private` |

**More inputs, no fix offered.** Unless the row shows a type, the input is the body of `public class C`; `/` separates lines.

| # | Input | Distinct because |
|---|---|---|
| N1 | `#if NEVER` / `required` / `#endif` / `public int Y;` | in front of the first modifier (RH2005-005 alone would not withhold) |
| N2 | `public volatile` / `#if NEVER` / `required` / `#endif` / `int Y;` | behind a later modifier |
| N3 | `public` / `#if !NEVER` / `required` / `#endif` / `int Y;` | the active branch holds the field's own modifier |
| N4 | `public` / `#if NEVER` / `required` / `#else` / `volatile` / `#endif` / `int Y;` | excluded branch with an active `#else` |
| N5 | `public` / `#if !NEVER` / `int Y;` / `#else` / `required int Y;` / `#endif` | excluded word behind the field |
| N6 | `#if NEVER` / `required` / `#else` / `}` / (blank) / `public class D` / `{` / `#endif` / `public int Y;` | the `#if` block spans two types (open shape 2 of `02-spec-author.md`; now decided) |
| N7 | `#if NEVER` / `/*` / `#endif` / `#if NEVER` / `// */ required` / `#endif` / `public int Y;` | a comment opened in one excluded piece and closed in the next |
| N8 | `public class C { public int Y; }`, then `public class D` whose body is `#if NEVER` / `private string _text = "not required";` / `#endif` | the word in an excluded literal of another type |
| N9 | `public class C { public int Y; }`, then `#if NEVER` / a whole `public class D` with `public required int X { get; set; }` / `#endif` | excluded code outside every type |
| N10 | `public class C { public int Y; }`, then `public class D` with `public required int X` / `{` / `get;` / `#if NEVER` / `init;` / `#else` / `set;` / `#endif` / `}` | a conditional directive inside an active `required` member of another type; harmless, refused by decision 6 |
| N11 | `public record R` with `public required int Y;` | record class |

E5 is open shape 1 of `02-spec-author.md`; now decided.

**More inputs, fix offered** (`public` of `Y` becomes `private`, nothing else changes)

| # | Input | Distinct because |
|---|---|---|
| O1 | `public required int X` / `{` / `get;` / `#pragma warning disable CS0649` / `set;` / `}` / `public int Y;` | the directive inside the `required` member is not conditional |
| O2 | `public required int X { get; set; }` / `#if NEVER` / `private int _a;` / `#endif` / `public int Y;` | the directives stand behind the last token of the `required` member |
| O3 | `// required` / `public int Y;` / (blank) / `private string _text = "required";` | the word in an active comment and literal |
| O4 | two files: `public partial class C` with `public int Y;`, and another part with `#if NEVER` / `public required int X { get; set; }` / `#endif` | excluded code in another file |

## Examples checked

- `scripts/compile-fixture.sh`: all 8 blocks of RH2005-006, taken from the spec without the markup, compile with and without `#define NEVER`, 16 of 16.
- `scripts/apply-fix.sh --diagnostics-only RH2005`: the reported spans are the marked ones under LF and CRLF. The output block of E6 reports nothing.
- `scripts/apply-fix.sh RH2005`, today's code, LF and CRLF alike: E1 and E2 `invalid-result`; E3, E4, and E5 `fixed` (each must become withheld); E6 `fixed` with exactly the output block (must stay).
- Further inputs, run as fixtures in today's code: N1, N2, N4, N6 to N10, and O1 to O3 `fixed`; N3 and N11 `invalid-result`. Every one of them compiles with and without `NEVER`. With `NEVER` defined, the results of E5, N1, N2, N4, N6, and N7 report CS9032. O1 to O3 ran as one fixture plus one for O2, and their results compile in both builds.
- Not run here: N5, which `02-spec-author.md` reports as `fixed` today with CS9032 in the other build, and O4, because `apply-fix.sh` puts each file in a project of its own.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-006: no test covers it". The test implementer's tags resolve it.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix where the result does not compile; decision 6 covers the harmless fields refused with it.

## Shapes decision 6 does not cover

In each, the input compiles in both builds, the fix is `fixed` today, and the result reports CS9032 with `NEVER` defined. No condition was added. RH2005-006 says "by this requirement", so it does not declare these results right.

**1. An active `required` that is a name here and a modifier in the other build.** Decision 6 (b) counts only an active `required` *modifier*.

```csharp
public class C
{
    private int
#if NEVER
        _x;
#endif
        required
#if !NEVER
        ;
#endif
    public int Y;
}
```

The same happens where the name is used or declared elsewhere, each run:

- an initializer that reads a constant named `required`: `private int _a =` / `#if NEVER` / `0;` / `#endif` / `required` / `#if !NEVER` / `;` / `#endif` / `public int Y;`
- `return required;` in a method, cut the same way, where the other build ends the method in front of the word
- the last member of an enum, `required`, whose `}` only this build has: the directive then stands behind the last token of the enum member
- the parameter of a primary constructor of the field's own type, `(int required)`: the declaration that holds the word is then the type, not another member

**2. An active comment or literal that the other build reads as code**, because an excluded `/*` or `@"` hides its start:

```csharp
public class C
{
#if NEVER
/*
#endif
#if true
// */ required
    public int Y;
#endif
}
```

The same with `private string _s = "*/ required //";` in place of the comment line. SHARED-FIX-012 already names this family, a string or comment that only an excluded branch opens, as a decided gap.

**3. The word on an inactive directive line inside excluded text**, which the other build reads as a comment that ends on that line:

```csharp
public class C
{
#if NEVER
/*
#pragma warning disable // */ required
#endif
    public int Y;
}
```

Whether this line is "code that a conditional directive excludes" is not stated in RH2005-006; the opening is in an excluded branch here too, so it is the same family as 2.

**Checked and covered or harmless:**

- An active comment or literal that holds `#else` and `required` (`/*` or `@"` opened in the active branch) gets no fix today; it is a hiding carrier (SHARED-FIX-012).
- `r\u0065quired` is no modifier: the other build rejects the input.
- A field that hides a `required` member of a base type (CS9031) does not compile before the fix either; a `required` property in a nested derived type that hides the field compiles after it.

For an active `required` *modifier*, (b) misses nothing: text that both builds read as code gives the same tokens up to the next conditional directive, so a build can cut the member short only through a directive behind the modifier and in front of the member's end.

## Internal choices

1. Shape 1 above: leave it to SHARED-FIX-003 as a known gap, or widen (b). Recommended for the lead to decide before the tests. Dropping only the word "modifier" from (b) covers the field name, the initializer, and the `return`, but not the enum member or the primary constructor. The spec is written on decision 6 as it stands.
2. "Whole word" is read as: no identifier character directly in front or behind, so `requiredCount` does not count and `@required` in excluded code does.

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.
