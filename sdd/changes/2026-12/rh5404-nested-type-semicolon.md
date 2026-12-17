# RH5404 states when the fix removes the semicolon behind a nested type

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5404-003, RH5404-004 |

## What

RH5404-003 says that each member of the reported declaration keeps its own code: "a member's body stays as written, a nested type declaration included, with a semicolon behind its closing brace". The fix does not always keep that semicolon. It removes it when the nested type cannot keep its lines. A nested type cannot keep its lines when it spans lines and one of its later lines would start left of the indentation of the line on which the reported declaration starts. The fix then lays out that member as formatting the document lays it out (FMT-PIPE-035, *A part that cannot keep its lines*), and formatting removes the semicolon (FMT-STRUCT-031). RH5404-003 points to FMT-PIPE-035 and shows that case for a method in an example, but its normative sentence did not name the case. Read alone, the sentence demands that the semicolon stay.

After this change:

- **RH5404-003** states the case. A member that spans lines and one of whose later lines would start left of the indentation of the reported declaration's line does not keep its code: the fix lays it out as formatting the document lays it out. A nested type laid out this way gets its own body laid out, and the semicolon behind its closing brace is removed. A nested type whose later lines start in that column or right of it keeps its code, its semicolon included. A new example shows both sides.
- **RH5404-004** says the same in its sentence about a nested type: such a type keeps its code with its semicolon unless it cannot keep its lines.

The code does not change. No requirement of another spec changes, and neither does the rule page.

## Why

Issue thoenissen/Reihitsu#2274 found that the fix of `H` below removes the semicolon behind the nested type `I`, and that RH5404-003's sentence says the semicolon stays. The spec could be read two ways. RH5404-003's sentence says the semicolon stays. SHARED-FIX-013, FMT-PIPE-035, and RH5404-003's own example of a method that cannot keep its lines say the fix lays out `I` as formatting lays it out, which removes the semicolon. The code follows the second reading. The spec now states it.

`apply-fix.sh RH5404` on `main` shows where the boundary lies. A nested type whose later lines move left of column 0 of `class H` loses its semicolon: `I` in the issue's input, the variant with `};`, and a nested type behind a field on `H`'s line. Its body is laid out too, also when its members stood on its opening brace's line. A nested type whose later lines stay in that column or right of it keeps its code and its semicolon: `K` below, a one-line nested type `class I { int _x; };`, and one whose container's opening brace stands on a line of its own. The test `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` pins the one-line case.

## Visible output changes

None. The fix's output on `main` does not change for any input. What changes is the sentence of RH5404-003 that, read alone, demanded another output for the input below. The lead decided which reading the spec states (*Decisions*).

Input:

```csharp
class H { class I
    {
        int _x;
    }
    ;
}
```

Output on `main`, which RH5404-003 now states (reading B):

```csharp
class H
{
    class I
    {
        int _x;
    }
}
```

Output that RH5404-003's earlier sentence demanded (reading A):

```csharp
class H
{
    class I
    {
        int _x;
    }
    ;
}
```

## Decisions

### The fix lays out a nested type that cannot keep its lines, and removes its semicolon

Lead decision, rare shape: the code stays, and RH5404-003 states the removal (reading B). The fix then gives the result that formatting the document gives (FMT-STRUCT-031). With reading A, a `;` line would remain that RH5404 no longer reports. The fix would also have to keep a semicolon behind a member it otherwise lays out, a special case beside FMT-PIPE-035's fallback (`sdd/policy.md`, *Special cases do not grow the source*). No file of the corpus holds a semicolon behind a nested type's closing brace, and neither reading damages user code: the semicolon declares nothing. The maintainer can overrule this decision in review.

### A nested type that keeps its lines keeps its semicolon

The decision covers only a nested type that cannot keep its lines. A nested type that keeps its lines keeps its code, its semicolon included, as RH5404-003 and SHARED-FIX-013 already state. Formatting the document removes that semicolon (FMT-STRUCT-031). This output is not in question: an unchanged requirement demands it, and the code produces it on `main`.

## Alternatives considered

- **Keep the semicolon behind a nested type that the fix lays out** (reading A) — rejected: see *Decisions*.
- **Remove the semicolon behind every nested type, also one that keeps its lines** — rejected: SHARED-FIX-013 keeps a part's code, a nested construct's included, because the diagnostic is about the declaration's braces and members, not about the code inside a member. Removing the semicolon of a part that keeps its code would be a special case in the fix.
