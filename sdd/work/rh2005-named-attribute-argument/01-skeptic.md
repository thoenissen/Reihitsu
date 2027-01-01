Role: skeptic
Commit: b343522565445b251c8e2b06c9e0df69870ddb0c
Verdict: proceed (the defect is real; its class is one group of cells wider than the issue's table, see `Breaking inputs`)

## Premise

Real. The caller is the RH2005 code fix itself (`RH2005FieldsMustBePrivateCodeFixProvider.RegisterCodeFixesCoreAsync` -> `IsReferencedOutsideContainingTypeAsync`), reached by every host that offers fixes and by Fix All.

- `IsInsideBody` accepts every reference between the braces of a declaration of the containing type, whatever the reference is. The reason RH2005-004 gives ("the field stays accessible there once it is `private`") is about accessibility; the language asks more of a named attribute argument: the field must be `public`.
- `scripts/apply-fix.sh RH2005 <dir>` on the issue's input: `invalid-result` under LF and CRLF, CS0617. `apply-fix.sh` does not print the error ID; 29 already `private` variants of the group 1 shapes, compiled with `scripts/compile-fixture.sh`, report CS0617 and no other error ID.
- No regression claim to check. RH2005-004 was wrong about this case from the start; the result violates SHARED-FIX-003 unchanged.
- The code is at fault against SHARED-FIX-003, and the spec is at fault too: RH2005-004, second paragraph ("is inside it: ... and the fix is offered"), demands today's output. Its text has to change in the same run. This contradicts no good `Why:`; the `Why:` of RH2005-004 argues only references outside the type.
- The diagnostic is correct and stays.

My prompt carried no intended fix. The issue's "needs care" remark and its table were treated as claims and run.

## Mechanism and candidates

**Mechanism.** The fix is offered although the field is the name of a named attribute argument inside its type's body, in the analyzed build or another one; that position requires the field to be `public`, not merely accessible.

**Defining types.** `AttributeArgumentSyntax.NameEquals` (the position); every syntax type with an `AttributeLists` property, plus the types nested in the body (where the argument can stand); `INamedTypeSymbol.BaseType` up to `System.Attribute` (which attributes accept the field).

**Is it the only in-type position that needs `public`?** Yes, as far as constructed. In-type uses that compile as `private`, each run with `apply-fix.sh`, all `fixed`, LF and CRLF: a receiver of a derived type, of a type parameter constrained to the type, `base.Value` and `Value` in a nested type derived from a derived type, property patterns, object initializers and `with` on a derived type, `ref` return, expression tree, `nameof`, `cref`, `[MemberNotNull(nameof(Value))]`, a record's positional parameter backed by the field. `required` is the other language rule of this kind and is RH2005-006. So two positions exist, and both are then decided.

## Breaking inputs

Failure classes that reach the change: FC-001 and FC-002 (the qualifier "inside"), FC-005, FC-008 (Fix All), FC-016, FC-020, FC-023 (`@Value`, `V\u0061lue`), FC-024 (`partial`), FC-027, FC-031 (the `<remarks>` and `<summary>` of `IsReferencedOutsideContainingTypeAsync` and the method's name state the old rule), FC-044. FC-015 when the shared `ExcludedCodeUtilities` is changed or copied: RH2001 and `CasingRenameSafetyUtilities` use it and must keep their behavior.

Matrices of *Matrices for every change*: *Parents of the handled node* applies (the named argument) and is enumerated below. *Cost on the analyzer path* applies only if the change adds a walk over the type's bodies. The others do not apply: the rewrite is not touched.

No existing test uses an attribute class that is itself a fixture, so "none found" holds for every failing cell. Neighbours already pinned: `VerifyNoFixIsOfferedForAFieldNamedInAnAttributeOfItsType` (`nameof` on the type itself), `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode` (a read, excluded), `VerifyNoFixIsOfferedForAFieldReadOutsideItsTypeInExcludedCode`.

### Group 1 — the argument is active code (fails today, `invalid-result`, CS0617, LF and CRLF)

Base fixture, with the attribute moved along the axes:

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

| Axis | Members, all failing | Suggested tests |
|---|---|---|
| What the attribute list belongs to | method, constructor, finalizer, operator, conversion operator, property, accessor, indexer, another field, event field, event, parameter, `[return: ...]`, type parameter, local function, lambda, nested class, struct, interface, enum, enum member, delegate, `[property: ...]` on a nested record's parameter, member of a nested class, the reported field itself (`[My(Value = 1)] public int Value;`) | method, parameter or local function, member of a nested type, the field itself; the rest share one code path |
| Attribute class named | the class itself; derived, declared outside or nested; abstract base with a derived attribute; base attribute reached indirectly; generic `[My<int>(Value = 1, Typed = 2)]`; attribute class nested in another type | derived, generic |
| Part | same part; another `partial` part | another part, also in another document |
| Spelling | `Value`, `@Value`, `V\u0061lue`, behind another argument, comments or line breaks around the name, attribute alias, `global::` name | verbatim, second argument |
| Declarators | one; `public int A, B;` with only `B` named | two declarators |
| Fix All | `First`, `Value`, `Last` in one attribute class with only `Value` named, and another type with reported fields | one Fix All test: the others are corrected, `Value` keeps its diagnostic |

### Group 2 — the argument is in code an `#if` branch excludes

`apply-fix.sh` says `fixed`, since it compiles without `NEVER`. Each row was compiled with `scripts/compile-fixture.sh` with `#define NEVER` in front: the input compiles, the result reports CS0617.

| Cell | Input (inside `class MyAttribute : Attribute` with `public int Value;` unless stated) |
|---|---|
| whole list excluded | `#if NEVER` / `[My(Value = 1)]` / `#endif` |
| only the argument excluded | `[My(` / `#if NEVER` / `Value = 1` / `#endif` / `)]` |
| name excluded, `=` active | `[My(` / `#if NEVER` / `Value` / `#else` / `Other` / `#endif` / `= 1)]`, with a second member `public int Other { get; set; }` |
| nested directive between name and `=` | `#if NEVER` / `[My(Value` / `#if NEVER` / `= 1` / `#else` / `= 2` / `#endif` / `)]` / `#endif` |
| comment between name and `=`; `V\u0061lue`; derived attribute; another `partial` part | as named |
| **the class is an attribute only in the other build** | `public class MyAttribute` / `#if NEVER` / `: Attribute` / `#endif` / `{ ...` with the excluded list above; the same with the excluded base on the base class, on an excluded `partial` part, and with a class name without the suffix `Attribute` |
| field is `readonly` only in the analyzed build | `public` / `#if !NEVER` / `readonly` / `#endif` / `int Value;` with the excluded list above |

The last two rows are not in the issue. They rule out a check of the form "the containing type derives from `System.Attribute` in the analyzed build" as complete.

### Group 3 — the argument is active, but names the field only in another build

Found by the same method; `fixed` today, CS0617 with `NEVER` defined. Here the reference search finds no reference to the field.

```csharp
using System;
#if NEVER
using X = MyAttribute;
#else
using X = OtherAttribute;
#endif

public class MyAttribute : Attribute
{
    public int Value;

    [X(Value = 1)]
    public void M()
    {
    }
}

public class OtherAttribute : Attribute
{
    public int Value { get; set; }
}
```

The same with the attribute's name chosen by the conditional group: `#if NEVER` / `[My(` / `#else` / `[Other(` / `#endif` / `Value = 1)]`; this one also when `: Attribute` on `MyAttribute` is excluded.

### Cells where the fix must stay offered (all `fixed` today and compile with and without `NEVER`)

| Input in the type's body | Existing test |
|---|---|
| `[Obsolete(nameof(Value))]`, active; `[My(Text = nameof(Value))]` (the field in the value, not the name) | none found |
| `[My(Value: 1)]` — a constructor parameter named like the field (`NameColon`) | none found |
| `[Other(Value = 1)]` in a class `C { public int Value; }`, without a conditional directive — another attribute's property of the same name, such as `[DataMember(Name = "x")] public string Name;` | none found |
| `Value = 1;`, `new MyAttribute { Value = 1 }`, `=> Value`, in active code | read: `VerifyFixIsOfferedForAFieldReadFromAnotherPartAndANestedType`; assignment: none found |
| excluded `return Value;` | `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode` |
| excluded `[Obsolete(nameof(Value))]`, `Value == 1`, `Value += 1` | none found |

`[My(Value = 1)]` on the attribute class itself or on a type around it: `no-fix-offered` today, by RH2005-004.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH2005FieldsMustBePrivateAnalyzer` | must stay |
| `RH2005FieldsMustBePrivateCodeFixProvider` | must change, registration condition only; the rewrite stays |
| Fix All | behavior follows the registration; must leave the named field reported |
| `ExcludedCodeUtilities` | may change; RH2001 and the casing renames must keep their results |
| RH2005 spec | must change: RH2005-004, second paragraph and its third; SHARED-FIX-003 and SHARED-FIX-009 stay |
| `documentation/rules/RH2005.md` | not involved (`sdd/policy.md`, *Code-fix coverage*: `general-notes.md` covers a diagnostic without a fix) |
| `Reihitsu.Formatter`, CLI, `Reihitsu.Core`, resources | not involved |
| Counterpart or conflicting rule (FC-013, FC-014, P11) | none; no formatter phase judges accessibility |

## Refuse option

**Refuse every field of an attribute class** (containing type derives from `System.Attribute`).

- Cost: one walk over the base types, about 5 to 8 lines, no look at references. The requested change costs about 5 lines for group 1 and about 5 to 10 for group 2.
- Covers group 1, group 2 except the "attribute only in the other build" row, and group 3 except the variant with the excluded base.
- Gives up correct fixes: an attribute class whose field nobody names, or only reads, or uses in `nameof`. RH2005-004 says the fix is made "wherever the solution itself shows no use of the field outside its type", and the issue says `nameof` stays offered.
- Rarity: no reported field at all in the corpus. `src/` holds 1 attribute class and `thoenissen/Scruffy` (0a4f3f0) 4, and neither holds a writable public field in a class.
- Not recommended as the main rule: more than the cause needs, and still not complete.

Declaring a shape unsupported is not an option: no formatter phase or formatted node is involved.

No existing `Reihitsu.Core` helper decides either position (`rg` for `NameEquals`, `AttributeArgument`, `System.Attribute`).

## Output questions

_None._ SHARED-FIX-003, unchanged, demands the withheld fix for every cell of groups 1 to 3, and the harmless inputs refused next to them (below) are a rare class.

## Internal choices

1. **How excluded code is judged (group 2).**

| Option | Failing cells left | Correct fixes given up |
|---|---|---|
| A. Inside the body, an excluded name counts when the next token is `=`, or when it is the last token of its piece of excluded text | none of group 2 | an excluded plain assignment `Value = 1;` or initializer `{ Value = 1 }` in the field's own type, in any class |
| B. Inside the body, every excluded name counts when the type derives from `System.Attribute` in the analyzed build | the row "attribute only in the other build" (4 variants, CS0617) | every excluded mention in an attribute class, a read included |
| C. Every excluded name inside the body counts | none | every excluded mention in any class; contradicts `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode` |

   Recommendation: A. It follows the cause, since a named argument cannot be written without `=` behind the name. It looks at one token next to a name that `ExcludedCodeUtilities` already tokenizes, reads no structure, and can only withhold (SHARED-FIX-009). Its price is visible but rare: a reported field, assigned in excluded code of its own type; no corpus hit, and far narrower than what RH2005-006 already refuses. `Value = 1;` in excluded code is `fixed` today, so the spec should state it with an example. B needs a base-type check and leaves cells that reproduce.

2. **Group 3 in this run or not.** A cheap condition of the form RH2005-006 already uses exists: in a file that holds a conditional directive, an active named attribute argument inside the body counts by its name, whatever it binds to. It gives up `[Other(Value = 1)]` next to an own field `Value` in a file with a directive. Recommendation: include it. The cells report the same CS0617 from the same position, and SHARED-FIX-009 (second bullet) already asks for the refusal when excluded code decides what active code means. Without a directive in the file, the name must be judged by binding: `[DataMember(Name = "x")] public string Name;` would otherwise lose its fix. A conditional `global using` alias in another file stays undecided either way; it belongs to follow-up candidate 1.

3. **Where the requirement lives.** Either RH2005-004 is amended or a requirement RH2005-007 is added and RH2005-004 points to it. Recommendation: a requirement of its own, as RH2005-006 did in the same lane without a change doc; RH2005-004 is about references outside the type. State it by the cause ("a field named by a named attribute argument"), not as the issue's table of places, which is a list of positions that all follow from it.

## Issue goals

- "RH2005 reports the field and offers no fix where the result would report CS0617": keep. Read it as groups 1 to 3, not as the table alone.
- "covered by tests for the shapes above": keep, plus the unlisted group 2 rows and the cells where the fix stays. The `#if` row needs an assertion that no fix is offered; a check whose result is compiled without `NEVER` passes today.
- "RH2005-004 no longer says that every reference inside the containing type keeps the fix": keep.
- The title and the severity are right: narrow input, but the fix breaks the build. No corpus hit.

## Architecture findings

_None._

## Follow-up candidates

Both damage user code in the sense of the filter (the fix result does not compile in another build), both `no corpus hit`, both reached by the RH2005 fix. Neither is decided by the change above.

1. **RH2005: active code outside the type that names the field only in another build.** `#if NEVER` / `using X = C;` / `#else` / `using X = D;` / `#endif`, with `class C { public int Value; }`, `class D { public int Value { get; set; } }`, and `class User { public int Read(X x) => x.Value; }`. Fix offered on `C.Value`; with `NEVER` defined, the result reports CS0122. Required by SHARED-FIX-003: no fix. Related mechanism to group 3, in an ordinary reference.
2. **RH2005: excluded code that starts inside the type's body and closes it.** Fix offered; with `NEVER` defined, the result reports CS0122. `IsInsideBody` judges the whole excluded text by its start. Required by SHARED-FIX-003 and SHARED-FIX-009 ("a brace that the branch opens or closes for code outside it"): no fix.

```csharp
public class C
{
    public int Value;
#if NEVER
}

public class User
{
    public int Read(C c) => c.Value;
}
#else
}
#endif
```

The derived-record case of this fix is already in the deferred register (`rh2005-fix-gives-derived-record-a-property.md`).
