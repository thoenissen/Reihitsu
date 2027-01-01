Role: spec author
Commit: 374fd4706a50fec2119f7a02b7f8c87993f8cc47
Verdict: spec written

## Changed requirements

- RH2005-007 — The fix is withheld for a field that a named attribute argument sets inside its type — added (clarification; SHARED-FIX-003, unchanged, demands it). `Uses` of the spec gains SHARED-FIX-009; the ledger gains the ID.
- RH2005-004 — The fix is withheld for a field used outside its type — clarified: a reference inside the type no longer "gets the fix", it only is not withheld by this requirement; RH2005-007 is named as the exception, also for excluded code inside the type. Its `Why:` no longer says the fix is made wherever the solution shows no use outside the type. What it decides is unchanged.
- `documentation/rules/RH2005.md`: unchanged, since only a withheld fix changes. No change doc (lead's decision 1).

## Examples for the tests

RH2005-007, all examples. The examples in files with `NEVER` need an assertion that no fix is offered; a compile without `NEVER` passes today.

Stated in the text without a block of their own: a class whose excluded code holds a second declaration of the field with an initializer (`Value = 1;` counts), and a part of a `partial` type in another document.

## Examples checked

Each block was written as its own file outside the repository. Commands: `scripts/apply-fix.sh RH2005 <dir>` and `scripts/compile-fixture.sh <dir>` on the inputs and outputs; `scripts/compile-fixture.sh <dir>` again on each with `#define NEVER` in front, both as written and with the field made `private`. LF and CRLF agree everywhere. Every block compiles as written, with and without `NEVER`.

| RH2005-007 example | `apply-fix.sh` today | With the field `private` and `NEVER` defined |
|---|---|---|
| member of the attribute class | `invalid-result` | CS0617 |
| other part, nested type, derived attribute, `@Value` | `invalid-result` | CS0617 |
| two declarators | `invalid-result` | CS0617 |
| Fix All (run fix by fix by the script, not as Fix All) | `invalid-result` | CS0617 |
| `nameof` in a value, constructor parameter `Value:` | `fixed`, diff is the example's | compiles |
| property of another attribute class | `fixed`, diff is the example's | compiles |
| alias chosen by `#if` | `fixed` (must become withheld) | CS0617 |
| active name, excluded `=` | `fixed` (must become withheld) | CS0617 |
| attribute class only with `NEVER` | `fixed` (must become withheld) | CS0617 |
| excluded name, active `=` | `fixed` (must become withheld) | CS0617 |
| excluded assignment | `fixed` (must become withheld) | compiles (the harmless class the lead's decision 3 refuses) |
| excluded `==` and `return`, active `nameof` and assignment | `fixed`, diff is the example's | compiles |

RH2005-004: no example changed.

`scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-007: no test covers it". It fails until the test implementer tags a test. One sentence of RH2005-007 was reworded after the run ("a token other than `=`"); no ID, `Uses` row, or code owner changed.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix for every failing cell; the harmless inputs refused next to them are a rare class (`sdd/policy.md`, *Code-fix coverage*).

## Internal choices

1. **Active names in a file with a conditional directive: also when a directive hides the next token.** The lead's decision 4 covers an active named argument. The cell "active `Value`, `= 1` only in the excluded branch" is not a named argument in the analyzed build, so that wording misses it, and it reports CS0617 with `NEVER` defined (see above). The spec therefore counts an active name in an attribute's argument list when `=` follows it, or when a conditional directive stands between it and the next token; this is the same test as decision 3 for excluded code. It gives up an argument such as `[My(Value` / `#if` ..., and no `nameof(Value)` or `Value:` without a directive behind the name. Alternative: the narrower wording, with this cell as a follow-up candidate. Recommendation: as written.
2. **Which file decides "holds a conditional directive".** The file that holds the name, not the field's file. Alternative: the field's file, as in RH2005-006; it would miss another part of a `partial` type. Recommendation: as written.

## Follow-up candidates

1. **RH2005: active code that is a named attribute argument only in another build, because an excluded branch writes the attribute's brackets.** RH2005-007 does not cover it: the analyzed build holds no attribute there, and counting every active `Value = ...` in a file with a directive would withhold the fix for an ordinary assignment. Damages user code: the fix is offered (`fixed`), and with `NEVER` defined the result reports CS0617, while the input compiles in both builds. `no corpus hit` (the skeptic found no reported field in the corpus). Required by SHARED-FIX-003 and SHARED-FIX-009: no fix. It shares its cause with the skeptic's candidate 1, active code that names the field only in another build, so one issue can hold both.

```csharp
using System;

public class MyAttribute : Attribute
{
    public int Value;

    private class Nested
    {
#if NEVER
        [My(
#else
        private int
#endif
        Value = 1
#if NEVER
        )]
#else
        ;
#endif
        public void M()
        {
        }
    }
}
```
