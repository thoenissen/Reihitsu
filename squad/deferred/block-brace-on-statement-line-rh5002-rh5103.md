# RH5002 and RH5103 on a block whose `{` stands on the line of the statement around it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5002 code fix, RH5103 code fix (SHARED-STMT-007) |

## Input

```csharp
Action<int> f = value => { value++; if (value > 0) { } };
Action<int> g = value => { value++; value--; };
```

## Output today

RH5002 fixes `f` and moves the `if` below a blank line, indented by 12 spaces; the `{` and the closing `};` stay where they were:

```csharp
    void M()
    {
        Action<int> f = value => { value++;

            if (value > 0) { } };
    }
```

RH5103 reports both lines and offers no fix (`no-fix-offered`); RH5002 does not report `g`.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5002 <fixture-dir>` and `scripts/apply-fix.sh RH5103 <fixture-dir>` (each declaration alone in a method; LF and CRLF agree).

## Question

**1 · RH5002 · if-Statement should be preceded by a blank line, and RH5103 · Code must not contain multiple statements on one line — statements in a block whose `{` stands on the line of the statement around it**

Input:
```csharp
    void M()
    {
        Action<int> f = value => { value++; if (value > 0) { } };
        Action<int> g = value => { value++; value--; };
    }
```

Before (`main`): the RH5002 fix gives
```csharp
        Action<int> f = value => { value++;

            if (value > 0) { } };
```
and RH5103 offers no fix on either line; the diagnostics stay.

After, A: RH5002 offers no fix on `f` either; `f` and `g` stay as written and the diagnostics stay.

After, B: RH5002 as *Before*, and the RH5103 fix moves the second statement to the column RH5002 uses:
```csharp
        Action<int> g = value => { value++;
            value--; };
```

After, C (recommended): unchanged from *Before*; the two rules keep disagreeing.

Why C: the shape is rare and nothing a user sees is wrong in either rule's result.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2292 | #2279 |
