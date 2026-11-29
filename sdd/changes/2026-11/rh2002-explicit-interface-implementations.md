# RH2002 reports async void explicit interface implementations

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH2002-001, RH2002-006 |

## What

- RH2002-001 covered only methods that are not explicit interface implementations. It now points to the new requirement for them.
- The new requirement RH2002-006: an explicit interface implementation declared `async` whose return type is `void` is reported, on its name, for an instance member and for a `static abstract` or `static virtual` member alike.
- The non-goal *A code fix* names the implementation of a `void` interface member among the cases that cannot change the return type. RH2002 has no code fix, so nothing is withheld.
- The rule page lists explicit interface implementations among the methods it reports.

## Why

The interface dictates that the member returns `void`, not that it is `async`. The implementation chooses `async` and carries every async void hazard; the implicit implementation of the same member, `public async void N()`, is already reported. Decided as option A of thoenissen/Reihitsu#1252 Q1 (relayed in thoenissen/Reihitsu#1300).

## Visible output changes

### RH2002 · Async void methods should not be used — explicit interface implementation

Input:

```csharp
using System.Threading.Tasks;

interface I
{
    void M();

    static abstract void S();
}

class C : I
{
    async void I.M()
    {
        await Task.Delay(1);
    }

    static async void I.S()
    {
        await Task.Delay(1);
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System.Threading.Tasks;

interface I
{
    void M();

    static abstract void S();
}

class C : I
{
    async void I.{|RH2002:M|}()
    {
        await Task.Delay(1);
    }

    static async void I.{|RH2002:S|}()
    {
        await Task.Delay(1);
    }
}
```

An explicit implementation that returns a task, or that is not `async`, stays unreported (RH2002-004).

### Rule page of RH2002

Before: "Ordinary methods declared `async void`."

After: "Methods declared `async void`, explicit interface implementations included."

## Decisions

### Explicit implementations are reported

Option A of thoenissen/Reihitsu#1252 Q1, decided in question round 7b of thoenissen/Reihitsu#912, and confirmed by the maintainer in this run (answer 5A of the output-question batch): `async void` explicit interface implementations are reported, `static abstract` and `static virtual` members included, with the visible output changes listed above.

### No fix to withhold

thoenissen/Reihitsu#1300 also asks that the fix be withheld when the interface dictates `void`. RH2002 has no code fix (`Code fix: None`; no provider declares RH2002), so that goal is void and was dropped by the lead (nothing visible is offered before or after); the non-goal *A code fix* records the reason that such a fix could not change the return type.

### A requirement of its own

The reason — the interface dictates `void` but not `async` — is specific to explicit implementations, so it is RH2002-006 rather than a sentence of RH2002-001.

## Alternatives considered

- **Keep explicit implementations unreported** — rejected by the maintainer's decision; the same hazard is reported on the implicit implementation.
