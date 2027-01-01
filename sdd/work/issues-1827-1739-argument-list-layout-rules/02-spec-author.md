Role: spec author
Commit: f7b8e63
Verdict: spec written

One output question is open (below). It blocks only the tests of the one shape it names; every other requirement can be tested now.

## Changed requirements

- RH5124-001 — An opening parenthesis below the code in front of it is reported — added
- RH5124-002 — A comment or a directive in front of the parenthesis does not prevent the report — added
- RH5124-003 — The diagnostic is on the opening parenthesis — added
- RH5124-004 — Outside a chain, the fix moves the parenthesis and lays out the argument list — added
- RH5124-005 — In a chain with links, the fix lays out the chain — added
- RH5124-006 — A comment or a directive in front of the parenthesis withholds the fix — added
- RH5124-007 — Outside a chain, a comment or a directive between the arguments withholds the fix — added
- RH5125-001 — A comma below its argument is reported — added
- RH5125-002 — A comment or a directive in front of the comma does not prevent the report — added
- RH5125-003 — The diagnostic is on the comma — added
- RH5125-004 — The fix lays out the argument list — added
- RH5125-005 — A comment or a directive between the arguments withholds the fix — added
- FMT-BREAK-107 — An attribute's argument list starts on the line of the attribute's name — added as a clarification, no output change
- SHARED-DIAG-010 — changed: names RH5124 on an attribute as an exception
- FMT-BREAK-039, FMT-BREAK-012 — only the sentences that name the reporting rules
- Non-goals of RH5101, RH5102, RH5105, RH5107, RH5115, RH5116, RH5118, and RH5307 — point to the new rules

Also written: `sdd/changes/2027-01/argument-list-tokens-start-line.md` (Draft), `documentation/rules/RH5124.md` and `RH5125.md`, the two rows in the package `README.MD`, the spec index, and the ledger. The RH5107 and RH5105 rule pages stay: what they report does not change.

## Numbers used

- Rule IDs: RH5124 (thoenissen/Reihitsu#1827), RH5125 (thoenissen/Reihitsu#1739)
- New FMT-*: FMT-BREAK-107
- New SHARED-*: none

Each is the next free one on `origin/main` at 80f77a3.

## Examples for the tests

All of RH5124-001 to RH5124-005 and RH5124-007, RH5125-001, RH5125-002, RH5125-004, RH5125-005, and FMT-BREAK-107. RH5124-006 takes its cases from RH5124-002, and RH5125-003 from RH5125-001.

## Examples checked

Every `csharp` block of the two specs and of the change doc was extracted without its marks and compiled with `scripts/compile-fixture.sh --lang-version 15`. All compile, except the three blocks that show a file with a syntax error on purpose (CS1525).

Neither rule exists, so no command ran its diagnostics or its fix. The fix results were checked as follows:

- RH5124-004: `scripts/format.sh` on input and output gives the same argument lists as the spec, apart from the code inside the arguments (`1+2`, `int  y`), which the fix keeps, and apart from `c.Foo(Get(3)).Foo(1)`, which formatting splits because it also lays out the chain. The two results for an argument that spans lines are those of the RH5118 fix on lambdas with the same shifts.
- RH5124-005 and the chain of RH5124-007: the calls are what `scripts/format.sh` writes. `scripts/apply-fix.sh RH5115` on a chain whose call has a comment on its own line between the arguments also lays out the chain with that comment.
- RH5125-004, RH5125-005, and the lambda in the change doc whose brace is not aligned: `scripts/apply-fix.sh RH5118` on the same lists, each with its `)` on a line of its own, gives exactly the results shown.
- RH5124-002, the comment that spans lines: `scripts/apply-fix.sh --diagnostics-only RH5115` reports `x /* a⏎b */ [0]` and `x⏎/* a */ [0]`; RH5124 is specified alike.
- FMT-BREAK-107: compiles; `scripts/format.sh` gives the output shown, and a second run changes nothing.

`scripts/test.sh --project architecture`: 372 passed, 3 failed, each only because rules and tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule` and `EveryCodeOwnerNamesAnExistingType` (RH5124, RH5125) and `EveryRequirementOfAnEnforcedSpecIsCovered` (the 13 new requirements). The analyzer tests that read the rule pages were not run.

## Output questions

**8 · RH5124 (new) · Opening parenthesis of an argument list must not start a line — an object creation in front of a wrapped chain**

Input:
```csharp
class B
{
    public B(int a)
    {
    }

    public B Add(int a)
    {
        return this;
    }

    public B Make(int a)
    {
        var x = new B
            {|RH5124:(|}1+2).Add(3+4)
                 .Add(5);
        var y = (Make
            {|RH5124:(|}1+2)).Add(3+4)
                 .Add(5);

        return x;
    }
}
```

Before (`main`): not reported, no fix.

After, A (recommended): the chain behind `new B(…)` is laid out and formatted, as for a call; the one behind the parentheses is not:
```csharp
class B
{
    public B(int a)
    {
    }

    public B Add(int a)
    {
        return this;
    }

    public B Make(int a)
    {
        var x = new B(1 + 2).Add(3 + 4)
                            .Add(5);
        var y = (Make(1+2)).Add(3+4)
                 .Add(5);

        return x;
    }
}
```

After, B: only the argument list is laid out in both, and RH5201 then reports `.Add(5)` in both:
```csharp
class B
{
    public B(int a)
    {
    }

    public B Add(int a)
    {
        return this;
    }

    public B Make(int a)
    {
        var x = new B(1+2).Add(3+4)
                 .Add(5);
        var y = (Make(1+2)).Add(3+4)
                 .Add(5);

        return x;
    }
}
```

Why A: one application gives the final layout, as for `Make⏎(4).Add(5)`; the parenthesized case behaves as the RH5115 fix does today.

Why it is open: answer 3A says "in a member-access chain it lays out the chain, as the RH5115 fix does". Its reason points to A, but the RH5115 fix has no counterpart to an object creation's list, and the RH5118 fix leaves the chain behind `new B(4⏎)` as written. Touches RH5124-004 and RH5124-005. Until the answer, the normative condition of RH5124-004 leaves out the list of an object creation that is a chain's root, and RH5124-005 does not name it. On A, RH5124-005 gains it; on B, the condition in RH5124-004 goes. The change doc gets the case and the decision with the answer.

## Internal choices

- A lambda whose brace is not aligned under its first token keeps that offset when it moves (`Run(1⏎, x =>⏎{` in comma-first code puts the brace two columns left of `x`). SHARED-FIX-013 and FMT-PIPE-035 require it, and the RH5118 fix does the same today, so it is not a new question. The change doc shows it, so the maintainer sees it. Alternative: format such an argument, which would change FMT-PIPE-035.
- The RH5125 fix leaves an opening parenthesis that starts a line in place, as the RH5118 and RH5107 fixes do; RH5124 moves it. Alternative: move it with the list.
- RH5124 withholds its fix for a comment between the arguments only outside a chain: question 6 of the first batch limited it so, and the RH5115 fix formats such a chain. Alternative: withhold in chains too.
- An argument that spans lines from the reported parenthesis's own line keeps the RH5124 fix, unlike RH5105-005: answer 3A shows a lambda there. The implementation has to move such an argument's later lines with the parenthesis, and has to judge *A part that cannot keep its lines* from the line on which the parenthesis stands after the move.
- FMT-BREAK-107 is a requirement of its own instead of a part of FMT-BREAK-039, because a comment in its gap has a different outcome (kept, not refused).
- "Starts a line" is specified as "starts on a later line than the token in front ends on", so a parenthesis or a comma behind a comment that spans lines is reported, as RH5115 does.

## Follow-up candidates

_None._
