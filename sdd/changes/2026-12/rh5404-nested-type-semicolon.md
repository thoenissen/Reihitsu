# RH5404 states when the fix removes the semicolon behind a nested type

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5404-003, RH5404-004 |

## What

RH5404-003 says that each member of the reported declaration keeps its own code: "a member's body stays as written, a nested type declaration included, with a semicolon behind its closing brace". The fix does not always keep that semicolon. A member that FMT-PIPE-035 does not let keep its code (*A part that cannot keep its lines*; *Joins inside a part*, case 3) is laid out as formatting the document lays it out, which for a nested type includes its body; its semicolon then goes or stays as FMT-STRUCT-031 decides. RH5404-003 points to FMT-PIPE-035 and shows that fallback for a method in an example, but its normative sentence did not name it. Read alone, the sentence demands that the semicolon stay.

After this change:

- **RH5404-003** refers to the fallback instead of contradicting it. A member keeps its code unless FMT-PIPE-035 does not let it; a member it does not let keep its code is laid out as formatting the document lays it out, and for a nested type declaration the semicolon behind its closing brace goes or stays as FMT-STRUCT-031 decides. A nested type that keeps its code keeps its semicolon. RH5404-003 does not restate FMT-PIPE-035's triggers or FMT-STRUCT-031's exceptions. A new example shows a nested type on each side.
- **RH5404-004** says the same in its sentence about a nested type: such a type keeps its code with its semicolon unless FMT-PIPE-035 does not let it keep its code.

The code does not change. No requirement of another spec changes, and neither does the rule page.

## Why

Issue thoenissen/Reihitsu#2274 found that the fix of `H` below removes the semicolon behind the nested type `I`, and that RH5404-003's sentence says the semicolon stays. The spec could be read two ways. RH5404-003's sentence says the semicolon stays. SHARED-FIX-013, FMT-PIPE-035, and RH5404-003's own example of a method that cannot keep its lines say the fix lays out `I` as formatting lays it out, and FMT-STRUCT-031 then removes the semicolon. The code follows the second reading. The spec now states it.

RH5404-003 refers to FMT-PIPE-035 and FMT-STRUCT-031 rather than restating them, because they own the two decisions: whether a member keeps its code, and whether a laid-out nested type's semicolon goes. A restatement drifts. The first draft of this change named only FMT-PIPE-035's column trigger and stated the semicolon as always removed; `apply-fix.sh RH5404` on `main` contradicts both. A nested type whose lines stay right of the reported declaration's column is still laid out, and loses its semicolon, when it holds a line break that FMT-PIPE-035 lays out by *Joins inside a part*, case 3, such as one behind `?.` in a chain. A nested type that is laid out keeps its semicolon where FMT-STRUCT-031 *Another build* keeps it, such as with a conditional directive inside it; the passing test `VerifyKeptSemicolonOfANestedClassStaysInTheFix` pins that case. In every probe in which the nested type is laid out, the fix's result equals the result of formatting the document; a nested type that keeps its code keeps its semicolon in the fix even where formatting the document removes it (FMT-STRUCT-031), as the `J`/`K` example of RH5404-003 shows.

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

### A nested type that FMT-PIPE-035 does not let keep its code is laid out, and FMT-STRUCT-031 decides its semicolon

Lead decision, rare shape: the code stays, and RH5404-003 states the result (reading B). A nested type that FMT-PIPE-035 does not let keep its code, by either trigger, is laid out as formatting the document lays it out, and its semicolon goes or stays as FMT-STRUCT-031 decides, *Another build* included. The fix then gives the result that formatting the document gives. With reading A, a `;` line would remain that RH5404 no longer reports. The fix would also have to keep a semicolon behind a member it otherwise lays out, a special case beside FMT-PIPE-035's fallback (`sdd/policy.md`, *Special cases do not grow the source*). No file of the corpus holds a semicolon behind a nested type's closing brace, and neither reading damages user code: the semicolon declares nothing. The maintainer can overrule this decision in review.

### A nested type that keeps its code keeps its semicolon

The decision covers only a nested type that FMT-PIPE-035 does not let keep its code. A nested type that keeps its code keeps its semicolon, as RH5404-003 and SHARED-FIX-013 already state. Formatting the document removes that semicolon (FMT-STRUCT-031). This output is not in question: an unchanged requirement demands it, and the code produces it on `main`.

### RH5404-003 refers to FMT-PIPE-035 and FMT-STRUCT-031 instead of restating them

They own when a member keeps its code and when a semicolon behind a closing brace goes; RH5404-003 names them, as RH3005 names FMT-PIPE-035 for its operands, so it cannot drift from them.

## Alternatives considered

- **Keep the semicolon behind a nested type that the fix lays out** (reading A) — rejected: see *Decisions*.
- **Remove the semicolon behind every nested type, also one that keeps its code** — rejected: SHARED-FIX-013 keeps a part's code, a nested construct's included, because the diagnostic is about the declaration's braces and members, not about the code inside a member. Removing the semicolon of a part that keeps its code would be a special case in the fix.
- **Restate FMT-PIPE-035's two triggers and FMT-STRUCT-031's *Another build* exception in RH5404-003** — rejected: a third statement of one rule, which drifts as the first draft's did.
