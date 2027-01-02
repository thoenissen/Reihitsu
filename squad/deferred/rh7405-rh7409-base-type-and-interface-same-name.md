# RH7405 reports an interface implementation in the region RH7409 requires

| | |
|---|---|
| Kind | rare shape |
| Component | RH7405 and RH7409; RH7406–RH7408 and RH7410–RH7412 share their base classes |

## Input

A base type and an interface with the same simple name:

```csharp
namespace A
{
    class Foo
    {
        public virtual void M()
        {
        }
    }
}

namespace B
{
    interface Foo
    {
        void N();
    }
}

class C : A.Foo, B.Foo
{
    #region Foo

    public override void M()
    {
    }

    public void N()
    {
    }

    #endregion // Foo
}
```

## Output today

RH7405 reports `N`: "Non-override methods should not be placed in the top-level override region named 'Foo'." RH7409 reports nothing, because it asks for exactly this region. Run with `scripts/apply-fix.sh --diagnostics-only RH7405` and `RH7409`, LF and CRLF.

## Question

**RH7405 · an interface implementation in the region of its interface, when a base type has the same simple name**

Before (`main`): RH7405 reports `N`.

After, A (recommended): not reported; `N` lies in the region of its interface.

After, B: as before.

Why A: no other region satisfies RH7409.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | region-name-casing | #2464 |
