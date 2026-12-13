# RH5404 fix on a `/** */` comment behind a member: a blank line for an enum member, none for a class member

| | |
|---|---|
| Kind | rare shape |
| Component | RH5404 code fix (RH5404-003) |

## Input

```csharp
enum E { A, /** d */ B }

class C { int A; /** d */ int B; }
```

## Output today

```csharp
enum E
{
    A,

    /** d */ B
}

class C
{
    int A;
    /** d */ int B;
}
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5404 <fixture-dir>` (each declaration in its own fixture; `fixed`, 1 iteration, LF and CRLF). Whole-document formatting (`scripts/format.sh --dry-run`) gives the enum the same output and the class a blank line in front of `/** d */ int B;`.

## Question

**1 · RH5404 · Element must not be on a single line — a delimited documentation comment behind a member**

Input:
```csharp
enum E { A, /** d */ B }

class C { int A; /** d */ int B; }
```

Before (`main`): as under *Output today*.

After, A (recommended): both get the blank line.
```csharp
enum E
{
    A,

    /** d */ B
}

class C
{
    int A;

    /** d */ int B;
}
```

After, B: neither gets the blank line.
```csharp
enum E
{
    A,
    /** d */ B
}

class C
{
    int A;
    /** d */ int B;
}
```

Why A: whole-document formatting gives the blank line in both cases, and the fix formats as the formatter does.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2285 | #2281 |
