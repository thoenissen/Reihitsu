Role: spec author
Commit: 70ba09ca4060d8e833d431867250eb146a16bf3f
Verdict: shape question

The full draft is not written yet. Item 2 of thoenissen/Reihitsu#1606 decides the shape of the RH3201 requirement the run adds: is it one case (`/**/x++;` directly at an indented line start) or a principle (the code behind an empty comment at the start of a line keeps that line's indentation), which also covers siblings with the same cause. The siblings already give different output today, so the question is asked as a principle, with each sibling shown. Items 1 (generic-name requirements of RH3001, RH3005, RH3101, RH3105) and 3 (RH3201-007, `return /**//**/a;`) do not depend on the answer. They are clarifications, and I write them in the full draft together with item 2 once the answer is in.

## Changed requirements

_None yet._ This handover holds only the shape question.

## Examples for the tests

_None yet._

## Examples checked

Every input below was run with `scripts/apply-fix.sh RH3201 /tmp/rh3201q` (LF and CRLF give the same result, all `fixed (1 action(s), 1 iteration(s))`, except the two-comment case, which takes 2 iterations), and `scripts/compile-fixture.sh /tmp/rh3201q` reported all 8 fixtures as `compiles`. The issue's own example `/**/+1;` is not used because it does not compile (CS0201); `x++;` shows the same shape.

| Fixture | Line (in an indented method body) | Today's result |
|---|---|---|
| a_direct | `        /**/x++;` | `x++;` in column 0 |
| b_space | `        /* */ x++;` | ` x++;` in column 1 |
| c_multiline | `        /*` / `        */x++;` | `x++;` in column 0 |
| h_multiline_space | `        /*` / `        */ x++;` | ` x++;` in column 1 |
| d_col0 | `/**/x++;` (comment in column 0) | `x++;` in column 0 |
| e_bothsides | `        return 1/**/+a;` | `        return 1+a;` |
| f_wsbefore | `        return 1 /**/+a;` | `        return 1 +a;` (RH3201-007) |
| g_twocomments | `        return /**//**/a;` | `        return a;` (item 3) |

## Output questions

**1 · RH3201 · Comments must contain text — empty comment at the start of a line, with code behind it**

Input:
```csharp
class C
{
    void M(int x)
    {
        /**/x++;
        /* */ x++;
        /*
        */x++;
    }
}
```

Before (`main`), with the fix applied to each comment:
```csharp
class C
{
    void M(int x)
    {
x++;
 x++;
x++;
    }
}
```

After, A (recommended): the code keeps the indentation of the line the comment started on. A space between the comment and the code goes with the comment.
```csharp
class C
{
    void M(int x)
    {
        x++;
        x++;
        x++;
    }
}
```

After, B: as today (above).

After, C: no fix offered for these three comments; the diagnostics stay.

Why A: the comment is removed and nothing else on the line moves, so the code keeps its indentation as it does when the comment stands behind code.

Neighbouring shapes, which every option leaves as they are today (shown for the boundary; none of them is in question):

```csharp
class C
{
    void M(int x)
    {
/**/x++;
    }

    int N(int a)
    {
        return 1/**/+a;
    }

    int O(int a)
    {
        return 1 /**/+a;
    }
}
```

becomes

```csharp
class C
{
    void M(int x)
    {
x++;
    }

    int N(int a)
    {
        return 1+a;
    }

    int O(int a)
    {
        return 1 +a;
    }
}
```

A comment in column 0 has no indentation in front of it, so its code stays in column 0. With code in front of the comment, only the comment is removed (`1+a`), and the space in front of a comment that touches the next token stays (`1 +a`, RH3201-007).

Requirement IDs this touches: RH3201-005 (its two bullets do not cover a comment with only indentation in front of it and code behind it), and the new RH3201 requirement the full draft adds. Under A, the code fix changes (its line-start case currently also drops the indentation), and the lane widens: to bug-fix if the lead reads A as already implied by RH3201-005's "MUST remove the reported comment", or to behavior-change with a change doc otherwise. Under B, the run writes down today's output as a clarification. Under C, the fix is withheld for the class, which is a code change too.

## Internal choices

- `return 1/**/+a;` → `return 1+a;` (item 2's second half, code directly on both sides where the tokens do not merge): I treat this as a clarification, not an output question. RH3201-005 says the fix removes the comment, neither bullet adds anything here, and no other reading gives a different output. I show it above only as a boundary neighbour. Alternative: ask it as its own output question.
- Items 1 and 3 are written in the full draft after the answer, not now (role file, *Before the full draft*). Alternative: draft them now. That would split the spec diff across two rounds.

## Follow-up candidates

_None._
