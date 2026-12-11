Role: spec author
Commit: 120ea90
Verdict: change doc written

Written on the maintainer's answer 1B (`00-lead.md`, *Maintainer answers*). The prompt carried no intended fix or verdict beyond that answer. Change doc: `sdd/changes/2026-12/chained-members-fix-order.md` (`Status: Draft`). Rule pages under `documentation/rules/` are left alone: none describes the shared-line condition, and what is reported and how to fix it in the normal case does not change.

## Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed: *The line begins with a member* is read on the line where the changed member's chain starts (stated by cause: a line that does not begin with a member and whose first token — the token reaching into it, or else the first token starting on it — lies inside another member of the same list that starts on an earlier line is replaced by that member's line, repeatedly); *Where the separated code starts* takes the whitespace of that line; the `Why:` is rewritten; five examples added (chain through two expression bodies; order of single fixes; closing brace / raw-string closing line / nested member; one-line type header; comment tail).
- SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration — changed: the column of what the removal puts at the start of a line comes from the line where the chain starts.
- SHARED-EMPTY-011 — retitled "No fix where the declaration's chain starts on a line that does not begin with a member" — changed: condition on the chain's line; two examples added (offered behind a sibling's brace; withheld when the chain starts on a namespace header).
- RH3202-002 — The fix keeps the separators around the method — changed: wording points at the chain's line; the wrapped-initializer example now separates.
- RH5417-003 — The fix makes the braces of a member or accessor body start their own lines — changed: same as RH3202-002.
- SHARED-GETONLY-008, RH5110-006, FMT-STRUCT-018 — clarified wording only, pointing at the chain's line; no normative change of their own.

No requirement ID was added or retired; `requirement-ids.txt`, `Uses` rows, and code owners are unchanged.

## Examples for the tests

SHARED-FIX-007 (the five new examples), SHARED-EMPTY-011 (the two new examples), RH3202-002 and RH5417-003 (the changed wrapped-initializer examples). The order example of SHARED-FIX-007 needs a single fix applied to a chosen diagnostic (the one on `Q`), then the remaining fixes; the issue's *Done when* asks for such a test for each caller — the complete list of callers is in the change doc's *What*.

## Examples checked

All under `/tmp/sa2/`; `scripts/apply-fix.sh` ran LF and CRLF, which agreed in every case. "Simulated" means: the B line breaks written into the input by hand, then the fix applied with `apply-fix.sh`; the result equals the example's output, which shows that the unchanged parts agree with today's code.

- SHARED-FIX-007, chain P/Q/R/S: today `apply-fix.sh RH3202 f7` (a_chain) = the old layout; simulated (`sim/a.cs`) = example output. compiles.
- SHARED-FIX-007, order: `apply-fix.sh RH3202 order` — `in.cs` gives the final block (3 iterations), `afterq.cs` (the fix on `Q` alone under B) gives the same final block. compiles.
- SHARED-FIX-007, brace / raw string / nested: today `apply-fix.sh RH3202 comb`; simulated `combsim` = example output. Input and output compile.
- SHARED-FIX-007, one-line header: `apply-fix.sh RH3202 f7` (d_header) = example output (unchanged under B). compiles.
- SHARED-FIX-007, comment tail: `apply-fix.sh RH3202 tail` = example output (unchanged under B). compiles.
- RH3202-002, wrapped initializer: today `f7/f_init.cs`; simulated `sim/f.cs` = new example output. compiles.
- RH5417-003, wrapped initializer: today `apply-fix.sh RH5417 rh5417`; simulated `rh5417sim` = new example output. compiles.
- SHARED-EMPTY-011, offered behind a sibling's brace: today `apply-fix.sh RH5412 ecomb` = `no-fix-offered` (on `A`; `G` alone gives `} class G;`, `empty/g1_brace.cs`); simulated `ecombsim` = example output. compiles.
- SHARED-EMPTY-011, namespace-header chain: `apply-fix.sh RH5412 empty` (g3_header) = `no-fix-offered`, unchanged under B. compiles.
- Change doc item 4, RH5110: today `apply-fix.sh RH5110 rh5110`; simulated `rh5110sim` = the after block. compiles.
- Question 2, option B: simulated (`tailsim`, `_y` moved by hand) = the B block. compiles.
- Every B output as its own file: `scripts/compile-fixture.sh /tmp/sa2/outs` — 7 of 7 compile.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

Questions 1 and 2 are open. Block 3 lists the other visible changes; each follows the reason of answer 1B and is shown so the lead can record it as an answered pattern or put it in the batch.

**1 · RH5412 to RH5416 and RH5418 · Empty classes / structs / interfaces / records / record structs / unions should use semicolon declarations — an empty type behind the closing brace of the type in front of it**

The list of rules is complete: RH5412 (classes), RH5413 (structs), RH5414 (interfaces), RH5415 (records), RH5416 (record structs), RH5418 (unions). RH5417 is not one of them; it is covered by block 3.

Input:
```csharp
namespace N
{
    class B
    {
        int _x;
    } class A
    {
    } // note
    ; class E;

    class F
    {
        int _y;
    } class G
    {
    }
}
```

Before (`main`): no fix offered for `A`; the fix for `G`:
```csharp
namespace N
{
    class B
    {
        int _x;
    } class A
    {
    } // note
    ; class E;

    class F
    {
        int _y;
    } class G;
}
```

After, A (recommended): both fixes offered:
```csharp
namespace N
{
    class B
    {
        int _x;
    }
    class A; // note
    class E;

    class F
    {
        int _y;
    }
    class G;
}
```

After, B: no fix offered for `A`, as before; the fix for `G` separates it, as every member fix now does:
```csharp
namespace N
{
    class B
    {
        int _x;
    } class A
    {
    } // note
    ; class E;

    class F
    {
        int _y;
    }
    class G;
}
```

The other side of the boundary, under both options: when the type in front starts on a namespace header written on one line, no fix is offered for `A`, as before:
```csharp
namespace N { class B
    {
        int _x;
    } class A
    {
    } // note
    ; class E;
}
```

Why A: the type in front gives the column, as it does for every other fix under answer 1B, so the empty-type fixes stop being withheld where the others now separate.

**2 · RH3202 · Expression style methods should not be used — a member behind the tail of a comment that started on the line of the member in front of it**

The same holds for every fix listed in the change doc's *What*.

Input:
```csharp
class C
{
    int _a; /* a
       b */ int Get() => _a; int _y;
}
```

Before (`main`):
```csharp
class C
{
    int _a; /* a
       b */ int Get()
            {
                return _a;
            } int _y;
}
```

After, A (recommended): as before.

After, B: `_y` starts the next line in the column of `_a`'s line; `Get` stays behind the comment, since a line break lies inside the comment between `_a` and `Get`:
```csharp
class C
{
    int _a; /* a
       b */ int Get()
            {
                return _a;
            }
    int _y;
}
```

Why A: `Get` does not start on the last line of `_a` but behind a comment that spans lines, so there is no chain, and no order of the fixes gives a different result; B would put `_y` in a column that `Get` does not stand in.

**3 · Shown for the record — the other visible changes; each follows answer 1B (a member that starts on the last line of the member in front of it gets its own lines in the column of the line where the chain starts)**

3a · RH3202 · Expression style methods should not be used (RH5417 · Function and accessor body braces must not share a line alike) — behind the continuation of a wrapped initializer:
```csharp
class C
{
    int _a = Compute(1,
                     2); int Get() => _a;

    static int Compute(int a, int b)
    {
        return a;
    }
}
```
Before (`main`):
```csharp
class C
{
    int _a = Compute(1,
                     2); int Get()
                         {
                             return _a;
                         }

    static int Compute(int a, int b)
    {
        return a;
    }
}
```
After:
```csharp
class C
{
    int _a = Compute(1,
                     2);
    int Get()
    {
        return _a;
    }

    static int Compute(int a, int b)
    {
        return a;
    }
}
```

3b · RH3202 — behind the closing brace of a body, the closing line of a raw string literal, and a member nested in the type in front:
```csharp
class C
{
    void P()
    {
    } int Q() => 2;

    string _s = """
        a
        """; int R() => 3;

    class D
    {
        int _x; } int S() => 4;
}
```
Before (`main`):
```csharp
class C
{
    void P()
    {
    } int Q()
      {
          return 2;
      }

    string _s = """
        a
        """; int R()
             {
                 return 3;
             }

    class D
    {
        int _x; } int S()
                  {
                      return 4;
                  }
}
```
After:
```csharp
class C
{
    void P()
    {
    }
    int Q()
    {
        return 2;
    }

    string _s = """
        a
        """;
    int R()
    {
        return 3;
    }

    class D
    {
        int _x; }
    int S()
    {
        return 4;
    }
}
```

3c · RH5110 · Generic type constraints should be on their own line with proper indentation — behind the continuation of an initializer:
```csharp
class C
{
    int _a = 1
        + 2; void P<U>() where U : struct
    {
    }
}
```
Before (`main`):
```csharp
class C
{
    int _a = 1
        + 2; void P<U>()
                 where U : struct
             {
             }
}
```
After:
```csharp
class C
{
    int _a = 1
        + 2;
    void P<U>()
        where U : struct
    {
    }
}
```

3d · RH3202 — a chain of two expression-bodied properties in front; only the fixed member moves:
```csharp
class C
{
    int P
        => 1; int Q
        => 2; int R() => 3; int S => 4;
}
```
Before (`main`):
```csharp
class C
{
    int P
        => 1; int Q
        => 2; int R()
              {
                  return 3;
              } int S => 4;
}
```
After:
```csharp
class C
{
    int P
        => 1; int Q
        => 2;
    int R()
    {
        return 3;
    }
    int S => 4;
}
```

The issue's own case, with every order of the fixes, is the input of question 1 of `01-spec-author.md`, now in the change doc as item 1.

## Internal choices

- The condition is rewritten in place in SHARED-FIX-007, not added as a new requirement; alternative: a new SHARED-FIX requirement beside it, which would state the decision twice.
- "The first token" of a line covers a token that reaches into it (a multi-line literal), and "inside a member" means at any depth, so a nested member of a sibling (3b) is followed back; alternative: only tokens directly owned by the sibling, which would leave 3b's `S` behind as before for no reason the answer gives.
- A comment is not a token: the token behind a comment tail decides whether the line is followed further (question 2's A). This is written into the spec on the recommendation.
- SHARED-EMPTY-006/-011 are written on question 1's A.
- SHARED-FIX-002's `Why:` ("makes the outcome independent of the order") is left as it stands; it still overstates for a chain that starts on a one-line type header. Alternative: narrow it to document order.
- SHARED-EMPTY-011 is retitled to name the chain; the ID stays.

## Follow-up candidates

_None._
