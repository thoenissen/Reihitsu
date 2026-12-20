# RH5011 on a `break` with a trailing comment and a directive directly below it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5011 analyzer and code fix (its own fix code, not the statement blank-line base fix); the formatter's blank-line rule for a `case` behind a directive |

## Input

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break; // t
#if X
#endif
            case 2:
                break;
        }
    }
}
```

## Output today

RH5011 reports the `break`: its first trivia behind the `;` is the comment, so the exemption for a `break` followed by a directive does not apply. The fix (`fixed (1 action(s), 1 iteration(s))`, LF and CRLF) puts the blank line directly in front of `#if X`:

```csharp
                break; // t

#if X
#endif
            case 2:
                break;
```

Whole-document formatting leaves the input unchanged, so the diagnostic stays after formatting. The other statement blank-line fixes put the blank line behind the last directive of such a gap.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5011 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

## Question

**1 · RH5011 · break-Statement should be followed by a blank line - trailing comment on the `break` line, directive below**

Input: as above.

Before (`main`): reported; the fix gives the output under *Output today*.

After, A (recommended): not reported; a `break` whose first trivia on a later line is a directive is exempt, whatever trails it on its own line. No fix; the output is the input.

After, B: reported; the fix puts the blank line behind the last directive.

```csharp
                break; // t
#if X
#endif

            case 2:
                break;
```

Why A: the directive line already separates the `break` from what follows, which is the rule's own reason for its exemption, and a trailing comment does not change that.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-08 | issue #2170 | #2165 |
