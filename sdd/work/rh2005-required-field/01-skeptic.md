Role: skeptic
Commit: 92d3cdd
Verdict: proceed

## Premise

Real. `scripts/apply-fix.sh RH2005` on the issue's input reports `invalid-result` under LF and CRLF; the path is the RH2005 code fix itself (`RegisterCodeFixesCoreAsync` -> `ApplyCodeFixAsync` -> `DeclarationModifierUtilities.AddAccessibilityModifier`), which has no check of the `required` modifier. SHARED-FIX-003 (first condition, compile errors), unchanged, forbids it.

**The open case of the issue is settled: the accessibility of the containing type does not matter.** `private required` fails with CS9032 in a type of every accessibility. Each input below compiles with `public required int Y;`, and its fixed form (`private required int Y;`) was compiled on its own with `scripts/compile-fixture.sh` and reports CS9032:

| Containing type | Fixed form |
|---|---|
| top level: `public`, `internal`, implicit, `file` class | CS9032 in all 4 |
| nested in a public class: `private`, `private protected`, `protected`, `internal`, `protected internal`, `public`, implicit | CS9032 in all 7 |
| `private` class in a `private` class in an `internal` class | CS9032 |
| `private` class nested in a struct; in an interface | CS9032 in both |
| `record`, `record class`, `private` nested `record` | CS9032 in all 3 |
| `partial` (accessibility stated on the other part), generic `abstract`, `sealed` | CS9032 in all 3 |

Example, the case the issue names:

```csharp
public class Outer
{
    private class C
    {
        private required int Y;
    }
}
```

`error CS9032: Required member 'Outer.C.Y' cannot be less visible or have a setter less visible than the containing type 'Outer.C'.`

So "a `required` field it cannot make private" is every `required` field. `[SetsRequiredMembers]` on a constructor, a use inside the type, `volatile`, and `new` change nothing: `invalid-result` each time. No fixture was found where a `private required` field compiles.

Without the feature (`--lang-version 10`) the input already reports CS8936, and the fix result is `invalid-result` too.

## Mechanism and candidates

Mechanism: the fix gives the field an accessibility that is narrower than its containing type's, while the declaration carries the `required` modifier in some build configuration, and the language rejects every such combination.

Dispatch: the modifiers of `FieldDeclarationSyntax` that stand next to `public` in compiling code of a class or record class are `new`, `static`, `readonly`, `volatile`, `unsafe`, `required`. Of these, `required` is the one found to tie the field's accessibility to its type's. `new`, `static`, `volatile`, `readonly` results compile (fixtures here and existing tests).

Which builds: SHARED-FIX-003, *Build configurations*, holds the compile-error condition in every build configuration, so a `required` that an `#if` excludes counts as well. Two `#if` shapes damage the other build **today** and are not caught by a check of the active modifiers, nor by RH2005-005, which looks only at an accessibility modifier that is not the first.

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-005, FC-006, FC-008, FC-016, FC-020. Matrix *Trivia in a gap* applies to the gaps among the declaration's modifiers (the guard inspects them); the other matrices do not apply, because no token is newly removed or moved.

No existing test uses a `required` field for RH2005 (`rg required` in `RH2005FieldsMustBePrivateAnalyzerTests.cs`: none found).

Today's result, and the result SHARED-FIX-003 demands. LF and CRLF gave the same status for every fixture.

| # | Input (inside `public class C` unless stated) | Today | Demanded | Existing test |
|---|---|---|---|---|
| 1 | `required public int Y;` | invalid-result | no fix | none found |
| 2 | `public required int Y;` | invalid-result | no fix | none found |
| 3 | `public required int Y;` in a `private` nested class | invalid-result | no fix | none found |
| 4 | the same in a `record` | invalid-result | no fix | none found |
| 5 | Fix All over `public int A; public required int B; public int D;` | invalid-result | `A` and `D` become `private`, `B` stays | none found |
| 6 | `required` in the active branch of an `#if` among the modifiers (below, with `#if !NEVER`) | invalid-result | no fix | none found |
| 7 | excluded `required` behind a first `public` (below) | fixed; CS9032 with `NEVER` defined | no fix | none found |
| 8 | excluded `required` between a later modifier (`public volatile`) and the type | fixed; CS9032 with `NEVER` defined | no fix | none found |
| 9 | excluded `required` in front of a first `public` (below) | fixed; CS9032 with `NEVER` defined | no fix | none found |
| 10 | excluded `required` in front of a later `public` | no-fix-offered | no fix | holds: RH2005-005, `VerifyNoFixIsOfferedForAnExcludedModifierInFrontOfAPublicBehindAnotherModifier` |

Inputs 7 and 9 (8 is 7 with `public volatile`). Each input compiles with and without `NEVER`:

```csharp
public class C
{
    public
#if NEVER
        required
#endif
        int Y;
}
```

```csharp
public class C
{
#if NEVER
    required
#endif
    public int Y;
}
```

Command: `scripts/apply-fix.sh RH2005 <dir>` reports `fixed`, the diff changes only `public` to `private`; that result with `#define NEVER` in front, through `scripts/compile-fixture.sh`, reports CS9032.

Boundary inputs on the other side, for which the fix is offered and safe today (the results compile in both builds where an `#if` is involved):

- `public @required Y;` with a class named `@required`, and `public int required;` — `required` as a type and as a field name;
- an `#if` among the modifiers that excludes another modifier, `public` / `#if NEVER` / `volatile` / `#endif` / `int Y;`;
- a `#pragma warning disable` line behind a first `public`;
- a whole excluded member in front of the field: `#if NEVER` / `public required int Z { get; set; }` / `#endif` / blank line / `public int Y;`;
- two heads: `#if NEVER` / `public required` / `#else` / `public` / `#endif` / `int Y;`, and the same with the whole field in both branches. The excluded branch keeps its own `public`, so the other build compiles.

The first bullet is code a fix should keep being offered for and is the one worth a test. The others are rare; withholding the fix for them is allowed (see *Internal choices*).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH2005FieldsMustBePrivateAnalyzer` | must stay: the field is still reported |
| Code fix `RH2005FieldsMustBePrivateCodeFixProvider` | must change: withheld |
| Fix All | must stay a batch fixer; it skips the withheld field (input 5) |
| `DeclarationModifierUtilities.AddAccessibilityModifier` | must stay; its other user, the RH2004 fix, materializes an accessibility the code already has (`required int Y;` without a modifier already reports CS9032 before the fix, also in a `private` nested class) |
| Formatter, CLI | not involved |
| Spec `sdd/specs/analyzer/RH2005.md` | clarification: `sdd/policy.md`, *Code-fix coverage*, wants the class that is left to manual correction recorded there, and RH2005 does not mention `required`. See *Internal choices* 2 |
| Rule page `documentation/rules/RH2005.md` | must stay; general notes cover a diagnostic without a fix |
| Tests | must change: new cases above |

## Refuse option

The issue asks for the refuse option itself: the fix is withheld. For an active `required` the cost is one condition on the modifiers, with no new type or mechanism. The class is rare: no `required` field and no reported public class field was found in `src/` or in a fresh clone of `thoenissen/Scruffy`, whose `required` members are properties.

Withholding only for some containing types would need more code and would be wrong, as the table under *Premise* shows. A rewrite that also drops `required` would change what callers have to initialize, so it is not an option.

Declaring a shape unsupported is not an option here: the formatter formats the shape, and nothing would be deleted.

## Output questions

_None._ SHARED-FIX-003, unchanged, demands the withheld fix for inputs 1 to 10, in every build configuration.

## Internal choices

1. **How the excluded `required` (inputs 7 to 9) is recognized.** All readings withhold the fix for inputs 7 to 9; they differ only in which rare, safe shapes lose the fix as well.
   - A: disabled text in the declaration's modifier gaps that holds the word `required`. `ExcludedCodeUtilities` already holds the code that looks a name up in disabled text, with a filter for which text counts. The excluded whole member and the two-heads shape in front of the field lose the fix.
   - B: any disabled text in those gaps, whatever it says. Simpler, but it also withholds the fix for a field that merely stands below any excluded member (`#if NEVER` ... `#endif` / `public int Y;`), which is less rare, so B is acceptable only for the gaps behind the first modifier and misses input 9.
   - Recommended: A. It states the cause — `required` among the modifiers in any build — and covers all positions with one statement.
2. **Where the boundary is stated.** RH2005-005 says that a directive line in front of the first modifier "does not withhold the fix", and input 9 has such a line. Read as "RH2005-005 does not withhold it", it agrees with SHARED-FIX-003; read on its own, it contradicts it. Recommended: a clarification in `RH2005.md` that names the cause (the declaration is `required` in some build configuration) and that the containing type's accessibility plays no part, next to the sentence in RH2005-005. This fits the bug-fix lane, because no demanded output changes.

## Issue goals

- "The fix is not offered where making a `required` field `private` does not compile": keep; it means every `required` field. Changes no output beyond SHARED-FIX-003.
- "Whether the result compiles for a `required` field in a type that is itself `private` was not run": settled above, it does not compile.
- The issue looks at the active build only. Inputs 7 to 9 belong to the same class under SHARED-FIX-003 and are added.
- The severity is right: the result does not compile, in rarely written code.

## Architecture findings

_None._

## Follow-up candidates

1. **RH2005: the fix is offered for a field that its own attribute class names as an attribute argument (CS0617).** Another mechanism than the issue's, in the same provider: a named attribute argument needs a `public` field also inside the type that declares it. RH2005-004 offers the fix for references inside the containing type because "the field stays accessible there"; that reason does not hold for this kind of reference.

   ```csharp
   using System;

   public class MyAttribute : Attribute
   {
       public int Value;

       [My(Value = 1)]
       public void M()
       {
       }
   }
   ```

   `scripts/apply-fix.sh RH2005`: `invalid-result` under LF and CRLF; the result reports `CS0617: 'Value' is not a valid named attribute argument`. Class members, each run:

   | Member | Today |
   |---|---|
   | on a member of the attribute class (above) | fails, CS0617 |
   | on a type nested in the attribute class | fails, CS0617 |
   | in another part of the `partial` attribute class | fails, CS0617 |
   | through a derived attribute, `[Derived(Value = 1)]` inside the base attribute class | fails, CS0617 |
   | the attribute of the first row inside `#if NEVER` | fixed; CS0617 with `NEVER` defined |
   | on the attribute class itself, or on a type around it | holds: no fix offered (RH2005-004) |
   | `[Obsolete(nameof(Value))]` inside the class | holds: the result compiles |

   Filter facts: damages user code — the fix result does not compile; no corpus hit. SHARED-FIX-003 demands "no fix offered", so no visible output is in question, and RH2005-004's sentence would need a clarification. It meets the conditions of an adjacent fix (`squad/findings.md`, *Scope*) if the lead wants it in this run; the excluded-code row is the one that needs care, because `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode` pins the fix as offered for an ordinary excluded use inside the type.

2. **RH2005: making a base record's field `private` changes a derived record's positional parameter.** `public record B { public int X; }` with `public record D(int X) : B;`: while `X` is `public`, `D` declares no property and the parameter is unused; once it is `private`, the compiler declares a property `X` in `D`. Run as a program: `new D(5)` prints `D { X = 0 }` before and `D { X = 5 }` after, and `new D(5) == new D(6)` is `True` before and `False` after. The fix is offered today, since there is no reference to find. SHARED-FIX-003 (second condition) counts a run-time difference other than the new accessibility. Filter facts: drops or alters no user code, and the result compiles; no corpus hit.

Checked and holding, result compiles: a receiver of a type-parameter type (`where T : C<T>`, and a generic method), a nested type derived from the containing type, a field hidden by `new`, a property pattern, a `with` expression and an object initializer inside the type, and a record whose own positional parameter has the field's name.
