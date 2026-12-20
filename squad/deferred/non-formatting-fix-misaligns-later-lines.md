# A fix that narrows the text in front of a wrapped call leaves the call's later lines in their old column

| | |
|---|---|
| Kind | rare shape |
| Component | RH3105, RH3001, RH3002 code fixes (SHARED-FIX-007); possibly RH3101, RH3104, RH3106, RH3204, RH3006 (not run) |

## Input

Each line pair in its own method of a class with `int _a;` and `int Get(int x, int y)`:

```csharp
var v = this.Get(x,
                 _a);
var w = !(Get(x,
              _a) == 1);
return (Get(x,
            _a));
```

## Output today

```csharp
var v = Get(x,
                 _a);
var w = (Get(x,
              _a) == 1) == false;
return Get(x,
            _a);
```

`_a` keeps its column while `x` moves left: 5 columns off `x` after RH3105, 1 after RH3001, 1 after RH3002. Only whitespace on the later line is affected; the results compile.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH3105 <fixture-dir>`, `scripts/apply-fix.sh RH3001 <fixture-dir>`, and `scripts/apply-fix.sh RH3002 <fixture-dir>` (`fixed`, 1 iteration, LF and CRLF agree).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2295 | #2282 |
