Role: spec author
Commit: df38ea0c6 (statements derived from this tree; no production code differs from `main`)
Verdict: change doc written

The draft of commit 7281e57 was rewritten: the change doc and RH8203-003 are new text; its edit of RH8203-001 and the ledger line were checked and kept.

## Changed requirements

- RH8203-001 — `<inheritdoc>` on a declaration that inherits nothing is reported — changed: the constructor item refers to RH8203-003, and the coverage sentence that left out base types with a `private` constructor and modifier or nullable differences is gone.
- RH8203-003 — A base constructor matches by its signature and its accessibility — added, with its ledger line.

Change doc: `sdd/changes/2026-12/rh8203-constructor-matching.md`, `Status: Draft`.

## Examples for the tests

RH8203-003, all seven blocks: reference kinds, parameter types, accessibility with a static constructor, `internal` (two blocks, two assemblies), name/default value/`params`/`scoped`, `__arglist`.

The `internal` example needs two compilations. With a reference to the compiled assembly the diagnostic is already reported today; only a reference to the other compilation shows the change.

## Examples checked

Every `csharp` block of RH8203-003 and of the change doc, markup removed, one file each: `scripts/compile-fixture.sh` and `scripts/apply-fix.sh --diagnostics-only RH8203`, LF and CRLF with the same result. "Today" is the current analyzer; the marked result is not built yet.

- RH8203-003 reference kinds — compiles; today no diagnostic, after: 5.
- RH8203-003 parameter types — compiles; today 4 diagnostics (tuple names, `dynamic`, `(int X, long Y)`, `int?`), after: only the last two.
- RH8203-003 accessibility — compiles; today none, after: 3.
- RH8203-003 `internal`, first file — compiles; no diagnostic today or after.
- RH8203-003 `internal`, second file — alone: CS0246 for `B`, as intended. Compiled against the first file by a throwaway program on Roslyn 5.13 without errors; today not reported with a compilation reference, reported with a metadata reference.
- RH8203-003 name, default value, `params`, `scoped` — compiles; no diagnostic today or after.
- RH8203-003 `__arglist` — compiles; today none, after: 1.
- Change doc, 10 blocks — all compile; today's diagnostics equal each "Before".

Facts behind the statements:

- Accessibility, asked with `IsSymbolAccessibleWithin(baseConstructor, derivedType)`: `private` is accessible from the nested type and not from another derived type; `internal` is inaccessible from the other assembly and accessible with `InternalsVisibleTo`. The base type's **static** constructor is accessible from the nested type, which is why the requirement names instance constructors separately.
- Two constructors in one class: CS0111 for tuple names, `dynamic`/`object` and nullable annotations (all inside `List<…>`), `(int A, int B)`/`ValueTuple<int, int>`, `nint`/`IntPtr`, `params`, `scoped`, a default value, `delegate*<(int A, int B), void>`/`delegate*<(int C, int D), void>`, and `delegate*<ref int, void>`/`delegate*<in int, void>`. Accepted for `int`/`int?`, no parameter/`__arglist`, `delegate*<ref int, void>`/`delegate*<int, void>`, and managed/unmanaged function pointers.
- Override with another reference kind, all 20 ordered pairs of the five kinds: accepted only for `in`/`ref readonly`, in both directions; CS0115 for the other 18.
- `D(delegate*<in int, void>)` over `B(delegate*<ref int, void>)` is reported today; after the change it is not.
- Unchanged and not reported today: a constructor over `G<int>` that repeats `G<T>(T)`, and the parameterless constructor of a struct.

`scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because RH8203-003 has no test yet. After that run only wording in the change doc changed.

## Output questions

_None._ The visible changes and what decides each:

| Change | Decided by |
|---|---|
| New diagnostic: inaccessible base constructor (`private`, or `internal` of another assembly) | Answer to thoenissen/Reihitsu#1200, Q2 |
| New diagnostic: another reference kind | Same answer; `in`/`ref readonly` by 1A |
| Removed diagnostic: tuple element names, `dynamic` against `object` | 2A |
| New diagnostic: only a static base constructor has no parameters | Answered pattern of Q2: the compiler never resolves to it |
| New diagnostic: `D()` where only `B(__arglist)` has no other parameters, and the reverse | Answered pattern of Q2: two signatures to the compiler |
| Removed diagnostic: `delegate*<ref int, void>` against `delegate*<in int, void>` | The rule of 2A |

The last three were not named in the questions put to the maintainer; the lead records them as covered by the answers, or asks.

## Internal choices

- Matching is a requirement of its own, RH8203-003, not a longer RH8203-001: it has its own reason. Alternative: extend RH8203-001.
- `__arglist` is stated, because "the same number of parameters" alone would make `B()` and `B(__arglist)` match. Alternative: a coverage sentence that leaves it unspecified.
- The rule page is unchanged: a corner case of constructors, and its text stays true.
- RH8201 is not affected: it calls the same inheritance check but registers no constructor declarations.

## Follow-up candidates

_None._
