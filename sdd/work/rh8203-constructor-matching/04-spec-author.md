Role: spec author
Commit: 127704b (statements derived from this tree; no production code differs from `main`)
Verdict: change doc written

Holds only what changed against `02-spec-author.md`; the rest of that file stands. Carries out rows 6 to 9 of `Decisions taken`.

## Changed requirements

- RH8203-003 — A base constructor matches by its signature and its accessibility — text amended (added in this run); no ID added, ledger unchanged:
  - the differences between types that do not count are marked as examples and now name `nint`/`IntPtr`, `nuint`/`UIntPtr`, and the reference kinds inside a function pointer type;
  - the list of reference kinds is limited to the constructor's own parameter;
  - `private protected` stands next to `internal` for a base type in another assembly;
  - any other difference between two parameters does not count; name, default value, attributes, `params`, and `scoped` are examples.

Change doc: `Status: Accepted`. "Not accessible" is stated by its cause, with both "Before" cases in a table; "Removed diagnostic" names `nint`/`IntPtr` and the function pointers; `Unchanged` and `Decisions` follow.

## Examples for the tests

RH8203-003, now nine blocks:

- **Added — function pointer types.** The test needs `AllowUnsafe`.
- **Added — `nint` and `IntPtr`.** The test needs .NET Standard 2.0 references; on .NET 11 nothing is reported before or after, so it would not show the change.
- **Changed — `internal`** (two blocks, two assemblies): both files gain a `long` constructor, `private protected` in the base type. The one for `long` is not reported today with either kind of reference; the one for `int` only shows the change with a reference to the other compilation.
- **Changed — name, default value, `params`, `scoped`:** the last constructor of `D` has an `[Optional]` attribute.

## Examples checked

All 19 `csharp` blocks of RH8203-003 and the change doc, markup removed: `scripts/compile-fixture.sh` and `scripts/apply-fix.sh --diagnostics-only RH8203`, LF and CRLF with the same result. The unchanged blocks give the results in `02-spec-author.md`. The added and changed ones, with a throwaway program on Roslyn 5.13 (Debug analyzer) where the scripts do not reach:

- Function pointer types — `compile-fixture.sh`: CS9401 twice, only because it compiles without `/unsafe`; compiles in the throwaway program with unsafe code allowed. Today 4 diagnostics, after: the 2 marked ones.
- `nint` and `IntPtr` — compiles on both reference sets; today 1 diagnostic on .NET Standard 2.0 and none on .NET 11, after: none.
- `internal`, first file — compiles; none today or after.
- `internal`, second file — alone CS0246 for `B`, as intended; compiles against the first. Today none with a compilation reference, only `int` with the compiled assembly; after: both, in both cases.
- Name, default value, attribute, `params`, `scoped` — compiles; none today or after.

Facts behind the new statements:

- Two constructors in one class are CS0111 for `IntPtr`/`nint` and `UIntPtr`/`nuint`, also inside `List<…>`, on both reference sets; for all six pairs of `ref`, `in`, `out`, `ref readonly` on a function pointer's parameter; for `ref`/`ref readonly` on its return; and for `double`/`[Optional] double`. Accepted for by value against each of the four on the parameter, and against `ref` and `ref readonly` on the return.
- Today every function pointer pair above is reported.
- Base type in another assembly: `private`, `internal`, and `private protected` constructors are inaccessible within the derived type, `protected internal` is accessible. With `InternalsVisibleTo`, `internal` and `private protected` are accessible and unreported. Repeating a `private` one is not reported today with a compilation reference and is reported with the compiled assembly, like `internal`.

`scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because RH8203-003 has no test yet.

## Output questions

_None._

## Internal choices

- The `nint` and `private protected` cases are prose in the change doc and code in RH8203-003, since each needs its own references. Alternative: before/after blocks in both.

## Follow-up candidates

_None._
