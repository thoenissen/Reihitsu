# A rename that qualifies a reference rewrites the whitespace of the inactive directive lines in front of it

| | |
|---|---|
| Kind | rare shape |
| Component | `CasingCodeFixProviderBase<T>` and the RH2001 code fix, through the Roslyn Renamer |

## Input

No uncompiled code of the file holds `@"`, `@$"`, or `"""`; where it does, the fix is withheld (SHARED-FIX-018).

```csharp
class X
{
    class Order
    {
    }
#if NEVER
  #pragma warning disable X
#endif
    order _value;
}

class order
{
}
```

## Output today

The new name is hidden by the nested class, so the Renamer writes `global::Order`, and Roslyn then formats the directive line in front of it:

```csharp
class X
{
    class Order
    {
    }
#if NEVER
#pragma warning disable X
#endif
    global::Order _value;
}

class Order
{
}
```

Run with `scripts/apply-fix.sh RH4002`, under LF and CRLF. Under CRLF, one line break of the result is written as `\n` (`line-ending-drift`). Only whitespace and a line break change, no code.

Not run: by the same mechanism, the rename could rewrite a tab on such a line in another document of the project, which SHARED-FIX-015 says stays as written. In the document of the diagnostic, a reported tab withholds the fix.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | excluded-string-region-lines | #2528 |
