# The RH8204 fix can leave documentation XML that is not well-formed

| | |
|---|---|
| Kind | rare shape |
| Component | RH8204 code fix |

## Input

```csharp
class C
{
    /// <remarks><placeholder xmlns:x="u"><x:b/></placeholder></remarks>
    void Run()
    {
    }

    /// <remarks>a <placeholder>]]</placeholder>> b</remarks>
    void Stop()
    {
    }
}
```

## Output today

```csharp
class C
{
    /// <remarks><x:b/></remarks>
    void Run()
    {
    }

    /// <remarks>a ]]> b</remarks>
    void Stop()
    {
    }
}
```

Run with `scripts/apply-fix.sh RH8204`, under LF and CRLF. The text is kept and the code compiles, but the compiler then reports CS1570 and leaves the whole comment out of the documentation file (checked with `csc -doc`). No file of the corpus holds a `<placeholder>` element.

## Question

- A (recommended): RH8204 is reported on both, and no fix is offered, because a fix should not take documentation out of the generated file.
- B: unchanged.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | rh8204-keep-documentation | #2527 |
