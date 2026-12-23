Role: spec author
Commit: 6fb5143b4f61def50073bef2b72fce87952d153f
Verdict: shape question

The answers to the two questions below decide the normative sentence of the new requirement: whether a base constructor matches by the compiler's signature identity (a principle) or by a list of what counts. They are visible output, so the full draft waits for them (`squad/roles/spec-author.md`, *Before the full draft*).

## Changed requirements

None final. Planned: RH8203-001 changed (its last coverage sentence about constructors goes, and it refers to RH8203-003), RH8203-003 added.

The change doc, the edit of `RH8203.md`, and the ledger line from commit 7281e57 are untouched and still unchecked. Do not derive tests from them. Known faults, to be repaired in the full draft:

- RH8203-003 names the cases of the two questions in a "does not cover" sentence. An undecided case must not be in a spec (`sdd/README.md`, *Open questions*).
- Neither file says that `int?` and `int` are different types; only nullable annotations of reference types are ignored.
- The change doc says that no diagnostic is removed, which is wrong when question 2 is answered with A.

## Examples for the tests

None yet.

## Examples checked

Fixtures outside the repository, one file per case. `scripts/compile-fixture.sh`: all 15 rule fixtures compile. `scripts/apply-fix.sh --diagnostics-only RH8203`: the results below, the same under LF and CRLF. "Same class" is the compiler's answer when one class declares both constructors; "override" is its answer when the pair is a virtual method and its override.

| Base constructor | Derived constructor | RH8203 today | Same class | Override |
|---|---|---|---|---|
| `B(int)` | `D(int?)` | reported | allowed | CS0115 |
| `B(string)` | `D(string?)` | not reported | CS0111 | accepted |
| `B(params int[])` | `D(int[])` | not reported | not run | not run |
| `B(IntPtr)` | `D(nint)` | not reported | not run | not run |
| `B(in int)` | `D(int)` | not reported | allowed | CS0115 |
| `B(ref int)` | `D(out int)` | not reported | CS0663 | CS0115 |
| `B(in int)` | `D(ref int)` | not reported | CS0663 | CS0115 |
| `B(ref readonly int)` | `D(ref int)` | not reported | CS0663 | CS0115 |
| `B(ref readonly int)` | `D(in int)` | not reported | CS0663 | accepted |
| `B(in int)` | `D(ref readonly int)` | not reported | CS0663 | accepted |
| `B((int X, int Y))` | `D((int X, int Y))` | not reported | not run | not run |
| `B((int X, int Y))` | `D((int A, int B))` | reported | CS0111 | CS8139, names changed |
| `B((int X, int Y))` | `D((int X, long Y))` | reported | not run | not run |
| `B(object)` | `D(dynamic)` | reported | CS0111 | accepted |
| `B(dynamic)` | `D(object)` | reported | not run | not run |

"Accepted" means without a compiler error; the command does not print warnings.

## Output questions

The maintainer's answer (reference kind and accessibility count, nullability is ignored) covers `private` base constructors and by value, `ref`, `out`, and `in` against each other. It does not settle these two:

- Question 1: "the reference kind counts" gives B, while "the way the compiler resolves them" gives A for an override.
- Question 2: the answer names only nullability as ignored, while the compiler ignores more than that.

**1 · RH8203 · Inheritdoc must be used with inheriting class — `in` against `ref readonly`**

Input:
```csharp
/// <summary>Base</summary>
public class B
{
    /// <summary>Creates</summary>
    protected B() { }

    /// <summary>Creates from a number</summary>
    /// <param name="value">Value</param>
    protected B(ref readonly int value) { }
}

/// <summary>Derived</summary>
public class D : B
{
    /// <inheritdoc/>
    public D(in int value) { }
}
```

Before (`main`): not reported.

After, A (recommended): not reported.

After, B:
```csharp
    /// {|RH8203:<inheritdoc/>|}
    public D(in int value) { }
```

The same holds the other way round, `D(ref readonly int)` over `B(in int)`. The neighbour `D(ref int)` over `B(ref readonly int)` or `B(in int)` is reported under both options. The list is complete: `in` and `ref readonly` are the only pair of reference kinds the options treat differently.

Why A: both pass a read-only reference, and the compiler accepts one as an override of the other, which it does for no other pair.

**2 · RH8203 · Inheritdoc must be used with inheriting class — tuple element names and `dynamic`**

Input:
```csharp
/// <summary>Base</summary>
public class B
{
    /// <summary>Creates</summary>
    protected B() { }

    /// <summary>Creates from a point</summary>
    /// <param name="point">Point</param>
    protected B((int X, int Y) point) { }

    /// <summary>Creates from a value</summary>
    /// <param name="value">Value</param>
    protected B(object value) { }
}

/// <summary>Derived</summary>
public class D : B
{
    /// <inheritdoc/>
    public D((int A, int B) point) { }

    /// <inheritdoc/>
    public D(dynamic value) { }
}
```

Before (`main`):
```csharp
    /// {|RH8203:<inheritdoc/>|}
    public D((int A, int B) point) { }

    /// {|RH8203:<inheritdoc/>|}
    public D(dynamic value) { }
```

After, A (recommended): neither is reported.

After, B: both stay reported.

Both options leave the neighbours as they are: `D((int X, int Y))` over `B((int X, int Y))` is not reported, `D((int X, long Y))` over it is, and so is `D(int?)` over `B(int)`. A is a rule, not a list: two parameter types are the same when the compiler refuses two constructors in one class that differ only in them. Tuple element names, `dynamic` against `object`, and nullable annotations are the cases checked.

Why A: the compiler treats both pairs as one signature, exactly as it does for the nullable annotations that are already ignored.

## Internal choices

- `params`, `scoped`, default values, and parameter names do not count. The maintainer's answer names only the reference kind and accessibility, and `D(int[])` over `B(params int[])` stays unreported as today. Alternative: count `params`, which would add a diagnostic nobody asked for.
- Accessibility is judged from the derived type, not from the modifier: a type nested in its base type can use a `private` base constructor. Alternative: leave out every `private` constructor, which contradicts "the way the compiler resolves them".
- The rule page stays as it is. It already says that only a declaration that inherits documentation may use the tag, and this is a corner case of constructors.
- RH8201 is not affected: it shares the inheritance check but does not analyze constructors.

## Follow-up candidates

_None._
