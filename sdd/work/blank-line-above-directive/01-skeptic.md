Role: skeptic
Commit: c470d8527bbfa6c2fa05ceba8471d11d2a7a38f6
Verdict: output question

The defect is real, but its goal contradicts a visible output an accepted change doc lists and a tagged test pins, and the class is wider than the issue. One batch (below) decides both. The issue's sentence that the maintainer chose to fix this is a proposal (`sdd/policy.md`, *Issue intake*); the chat holds no such answer, and the contradiction was not shown with it. The coordinator's or lead's expectation of a plain bug fix was not used as evidence.

## Premise

**Real and reachable.** `reihitsu-format` and whole-document formatting reach it, and so does a code fix that has the formatter lay out the code holding the body: `scripts/apply-fix.sh RH5205` on a lambda with `while (a) a = false;`, a blank line, `#pragma warning disable CS0168`, `a = true;` writes the blank line behind the `#pragma`. `scripts/format.sh --force <dir>` on the issue's input gives the issue's output. The RH5405 fix on the same input keeps the blank line above `#if X` (SHARED-BRACE-002), and formatting that result keeps it there, so the two orders of applying the fix and the formatter give two layouts.

**The result is an accident of counting line breaks, not a placement.** With one blank line above the directive it is lost; with two, one stays above the directive (fixtures `*_two`, and the fourth gap of `all_u` below).

**It is recorded as intended for one gap.** Two places on `main` state today's output for the gap in front of a statement of a block:

- `sdd/changes/2026-12/brace-embedded-statements.md:1317` (Status: Accepted), *Visible output changes*, item 4: "A blank line the author wrote between such a body and the directive behind it is written behind the directive once the body gets braces, as for the body of an `if` today", with the issue's input shape as example. Its `Decisions` section has no entry for it.
- `EmbeddedStatementBraceTests.BlankLineBetweenALoopBodyAndADirectiveMovesBehindTheDirective` (`tests/Reihitsu.Formatter.Test/Regression/Structural/EmbeddedStatementBraceTests.cs:1461`), tagged FMT-STRUCT-003 and FMT-BLANK-005, for an `if` and a `while` in front of `#if X`.

The intake check in `00-lead.md` does not mention either.

**Do the existing requirements decide every failing member?** No.

| Gap behind the inserted `}` | Decided by an existing requirement? |
|---|---|
| in front of `else`, the `while` of a `do`, and the enclosing `}`, with a directive | Yes, FMT-BLANK-009: the formatter MUST keep the blank line before the directive. Today's output violates it |
| in front of a switch section or of a type behind top-level statements, with a restoring directive | Yes, FMT-BLANK-026: a blank line the author wrote elsewhere in the gap is kept as well. Violated |
| at the end of the file, with a directive | Yes, by the example and its introduction in FMT-CLEAN-007 ("the blank line in front of the directive stays"). Violated |
| in front of the next statement of a block or switch section, with a directive | By the spec text alone, yes: SHARED-BLANK-003 and FMT-BLANK-005 require no blank line where one is there, FMT-BLANK-016 places only inserted ones, and no requirement permits removing the author's. But the accepted change doc and the test above state the opposite output, so two recorded readings stand against each other: in question |
| in front of the terminal `break` of a section that stays without braces, with or without a directive | No. SHARED-BLANK-004 only says that none is asked for; nothing states that the author's stays |
| in front of the next top-level statement, with or without a directive | No. FMT-BLANK-021 hands the pair to the statement requirements, and SHARED-BLANK-003 covers only a block or a switch section |

Needed in the specs, if the answer is A: a **changed requirement** with a change doc, not only a clarification, because an accepted visible output is reversed (`sdd/README.md`, *When a change doc is required*), and FMT-STRUCT-026 has to change in any case: its sentence "No other line break follows a token the transform creates: none behind an inserted `}` that `else`, the `while` of a `do`, a statement without a leading comment, or the enclosing block's `}` follows" forbids what rows 7 to 11 and 14 need, and its separator bullets count a line break as present where the author's blank line supplies it. The lane widens from bug fix to behavior change (`squad/lead.md`, section 3, claims an issue that names an output question that way).

## Mechanism and candidates

**Mechanism.** The braced body keeps its own trailing line break in front of the inserted `}`, and when the gap behind the body holds a blank line directly below the body's line, the `}` gets no line break of its own, so the blank line's line break ends the `}`'s line and the gap has one blank line fewer.

Decided in `ControlFlowBraceTransform.WrapWithBraces` with `StartsWithCommentOrDirective`, which returns `false` when the first trivia behind the body is a line break. No later phase can tell that a blank line stood there. Where a later requirement asks for a blank line in that gap anyway, the loss is hidden (a plain statement of a block, FMT-BLANK-005; a comment, FMT-BLANK-011; a member, FMT-BLANK-021) or shows as a move behind the directive (FMT-BLANK-016); everywhere else the blank line is gone.

- **Owners** (the `Visit…` overrides of `ControlFlowBraceTransform`): `if`, `else`, `while`, `do`, `for`, `foreach`, `foreach` with deconstruction, `using`, `lock`, `fixed`. All ten fail; so do an `else if`, a loop behind a label, nested bodies (the outermost inserted `}`), and the inner body of an outer one that FMT-STRUCT-003 leaves unbraced.
- **Token behind the `}`** (`GetTokenBehindBody`, `GetTokenBehindOwner`): the rows of the table under `Output questions`.
- **Trivia behind the body**: `#if` (true and false), `#elif`, `#else`, `#endif`, `#pragma warning disable`/`restore`, `#nullable`, `#line`, `#warning`. All fail. `#region` is refused inside a member, top-level statements included (FMT-UNSUP-023).

## Breaking inputs

**Method.** 424 fixtures, each written once without and once with braces around the body and nothing else different, formatted with `scripts/format.sh --force`. The output of the braced twin is the oracle: it does not go through the transform. 230 pairs differ as described; the two pairs with a region directive are refused and do not count. CRLF gives the same outputs as LF for all fixtures, and a second pass changes none. The valid fixtures compile (`scripts/compile-fixture.sh`; the only errors are CS8805 and CS0227, from the fixture project's output kind and missing `/unsafe`).

Failure classes: FC-003 (one against two blank lines), FC-004, FC-005 and FC-019/FC-020 (the separator rule is tested for a comment or directive directly behind the body, not behind a blank line), FC-012 is not met, FC-016 (the `else`, `while`, `}`, `break`, and top-level siblings), FC-026 (nested, `else if`), FC-034 (reproduce the issue's shape itself).

*Trivia in a gap*, for the gap behind the body; every cell with one blank line above it unless stated:

| Trivia | Result against the braced twin |
|---|---|
| none, next statement of a block, `}`, `else`, `while`, switch section, type, end of file | holds |
| none, next top-level statement | **fails**, blank line lost |
| none, terminal `break` of a section without braces | **fails**, blank line lost |
| a comment glued to the next top-level statement (`/* c */ F();`) | **fails**, blank line lost |
| `//`, `/* */`, or `///` on its own line, alone or above a directive | holds |
| any directive, a whole group, disabled text | **fails** |
| a directive with a blank line below it as well; two directives with a blank line between them; a directive, then a comment | **fails**: only the blank line above is lost |
| a blank line of spaces and a tab above the directive | **fails** |
| a directive directly behind the body, blank line below it or none | holds |
| a comment, a blank line, a directive | holds |
| two blank lines above the directive | holds |

Trailing trivia of the body (none, whitespace, `// t`, `/* t */`, a `/* */` over two lines, `/// t`, `/** t */`) changes nothing: each fails with a blank line and a directive behind it. Body on the header's line or below it, an empty statement, and a body inside a lambda or a local function: fail alike.

Holders of a created `}` that hold: the block of an expression-bodied method or local function (the `}` takes the `;`'s trailing trivia), the braces of `SwitchCaseBraceRewriter`, the field split, `class E { }` to `class E;`, a removed `};`. The defect is in the one transform only.

Candidates for the test implementer, each against the answered option and each with its braced twin: every row of the question table; all ten owners in front of a directive (one data-driven test); nested bodies; LF and CRLF and a second pass. Existing tests: the one above pins row 2 today and has to be updated under A or B; `BlankLineBehindDirectiveBeforeTokenTests` and `BlankLineBeforeIfDirectiveAfterStatementTests` tag FMT-BLANK-009 for written braces only; for an inserted brace, none found.

Input of rows 1, 3, 4, 5, 7, 8, 9, 10, 12 in one file (`all_u`), formatted with the command above; compared with the same file with braces, one blank line above the directive is missing in front of `else`, `while (a);`, `break;`, `#pragma warning restore`, in the both-sides gap, and above the last `#pragma`. Row 1 itself is the fixture `own_if_pragma`, and the issue's input is row 2:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int k)
    {
        if (a) F();

        // c
#pragma warning disable CS0168
        F();

        if (a) F();
#pragma warning disable CS0168

        F();

        if (a) F();
#pragma warning disable CS0168
        F();

        if (a) F();


#pragma warning disable CS0168
        F();

        if (a) F();

#pragma warning disable CS0168

        F();

        if (a) F();

#pragma warning disable CS0168
        else F();

        do F();

#pragma warning disable CS0168
        while (a);

        switch (k)
        {
            case 1:
                if (a) F();

#pragma warning disable CS0168
                break;

            case 2:
                for (;;) F();

#pragma warning restore CS0168
            case 3:
                for (;;) F();

#if !X
            case 4:
                break;
#endif
        }

        if (a) F();

#pragma warning disable CS0168
    }
}
```

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, structural transforms (`ControlFlowBraceTransform`) | must change |
| Formatter, blank-line and line-break phases | must stay; they give the braced twin its output |
| `SwitchCaseBraceRewriter`, `BlockWrapTriviaUtilities`, `ExpressionBodyToBlockConverter` | must stay |
| Analyzer | not involved. RH5002, RH5023, RH5024, and RH5030 report nothing on the braced twins' output (31 fixtures, LF and CRLF), so option A gives no FC-013 |
| RH5405 to RH5407 fixes | must stay; they already keep the blank line |
| Other fixes that lay out code with the formatter (RH5205, for example) | no code change; their result changes with the formatter |
| Fix All, `Reihitsu.Core`, rule pages | not involved |
| Specs | must change: FMT-STRUCT-026, and a requirement for the kept blank line; a change doc |
| Tests | must change: the test above |

## Refuse option

- **Leave a body unbraced when a blank line and a directive stand behind it.** About as large as the requested change (one more condition against one wider separator condition, both a few lines, no new type), and worse: it takes braces away, contradicts the maintainer's complete list of the cases that stay unbraced (change doc above, *A body stays unbraced where a directive can break its braces*), and does not help rows 11 and 14. Not recommended.
- **Leave today's output.** Costs nothing; it is option C without the gaps the specs decide. It leaves output that violates FMT-BLANK-009, FMT-BLANK-026, and FMT-CLEAN-007.
- **Declare the shape unsupported:** no option. No special case would be deleted.
- **Rarity.** The corpus (`src/` and `thoenissen/Scruffy`, scanned by pattern) holds no unbraced body with a blank line and a directive behind it, and no top-level statement program. The directive shape is rare; a top-level `if (args.Length == 0)` / `return;` followed by a blank line is ordinary C#, only absent from this corpus. The fix is a cheap check, so `sdd/policy.md`, *Special cases do not grow the source*, does not stand against it.
- **Simpler than the full class:** option B. It saves no code against A.

## Output questions

**1 · Formatter · a blank line behind a body that gets braces** (`shape`)

Today one blank line the author wrote behind such a body is swallowed by the new `}`. An accepted change of December 2026 (braces for the bodies of loops) showed row 2's output as intended, "as for the body of an `if` today"; the recorded decisions of that change do not mention it.

Principle: does a blank line behind the body end up where it would if the author had already written the braces?

- **A (recommended):** yes, in every row.
- **B:** only above a directive; rows 11 and 14 stay as today.
- **C:** between two statements as today; only the gaps in front of `else`, `while`, `}`, a switch section, a type, and the end of the file keep the blank line.

| Row | What stands behind the body `if (a) F();` | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| 1 | blank line, `#pragma`, next statement | blank line moves below the `#pragma` | stays above, none below | as A | as before |
| 2 | blank line, `#if` … `#endif`, next statement | moves below the `#endif` | stays above, none below | as A | as before |
| 3 | blank line, `#pragma`, blank line, next statement | only the lower one stays | both stay | as A | as before |
| 4 | two blank lines, `#pragma`, next statement | one stays above | as before | as before | as before |
| 5 | `#pragma` without a blank line above it, next statement | one is written below it | as before | as before | as before |
| 6 | blank line, then the `#endif`, `#else`, or `#elif` of a group around the body | moves below the `#endif` | stays above | as A | as before |
| 7 | blank line, `#pragma`, `else` | lost | stays | as A | as A |
| 8 | the body of a `do`: blank line, `#pragma`, `while` | lost | stays | as A | as A |
| 9 | blank line, directive, the `}` of the enclosing block | lost | stays | as A | as A |
| 10 | blank line, `#pragma`, the last `break` of a switch section | lost | stays | as A | as before |
| 11 | blank line, the last `break` of a switch section that gets no braces | lost | stays | as before | as before |
| 12 | blank line, `#pragma warning restore`, next switch section | lost; the one below the `#pragma` stays | both there | as A | as A |
| 13 | blank line, `#pragma`, next top-level statement | lost | stays | as A | as before |
| 14 | blank line, next top-level statement, also with a `/* */` comment in front of it on its line | lost | stays | as before | as before |
| 15 | blank line, `#pragma warning restore`, a type behind top-level statements | lost; the one below the `#pragma` stays | both there | as A | as A |
| 16 | blank line, directive, end of the file | lost | stays | as A | as A |
| 17 | blank line, next statement of a block | stays | as before | as before | as before |
| 18 | blank line, a comment, a directive | stays above the comment | as before | as before | as before |

The rows are complete: behind a body stands one of these tokens, and a `#nullable`, `#line`, `#warning`, or any other directive reads as the `#pragma`. The body of an `else`, `while`, `for`, `foreach`, `using`, `lock`, and `fixed` reads as that of the `if`. Code whose braces are already written does not change under any option.

Row 1, input:
```csharp
if (a) F();

#pragma warning disable CS0168
F();
```
Row 1, before and after C:
```csharp
if (a)
{
    F();
}
#pragma warning disable CS0168

F();
```
Row 1, after A and B:
```csharp
if (a)
{
    F();
}

#pragma warning disable CS0168
F();
```

Row 2, input:
```csharp
if (a) F();

#if X
F();
#endif
F();
```
Row 2, before and after C:
```csharp
if (a)
{
    F();
}
#if X
F();
#endif

F();
```
Row 2, after A and B:
```csharp
if (a)
{
    F();
}

#if X
F();
#endif
F();
```

Row 3, input:
```csharp
if (a) F();

#pragma warning disable CS0168

F();
```
Row 3, before and after C:
```csharp
if (a)
{
    F();
}
#pragma warning disable CS0168

F();
```
Row 3, after A and B:
```csharp
if (a)
{
    F();
}

#pragma warning disable CS0168

F();
```

Row 4, input:
```csharp
if (a) F();


#pragma warning disable CS0168
F();
```
Row 4, before and after every option: row 1, after A.

Row 5, input:
```csharp
if (a) F();
#pragma warning disable CS0168
F();
```
Row 5, before and after every option: row 1, before.

Row 6, input:
```csharp
#if !X
if (a) F();

#endif
F();
```
Row 6, before and after C:
```csharp
#if !X
if (a)
{
    F();
}
#endif

F();
```
Row 6, after A and B:
```csharp
#if !X
if (a)
{
    F();
}

#endif
F();
```

Row 7, input:
```csharp
if (a) F();

#pragma warning disable CS0168
else F();
```
Row 7, before:
```csharp
if (a)
{
    F();
}
#pragma warning disable CS0168
else
{
    F();
}
```
Row 7, after A, B, and C (row 8 with `do` and `while (a);`, row 9 with the enclosing `}`, and row 16 with the end of the file read the same above the directive):
```csharp
if (a)
{
    F();
}

#pragma warning disable CS0168
else
{
    F();
}
```

Row 10, input (row 11 without the last `#pragma` line):
```csharp
case 1:
#pragma warning disable CS0168
    F();
    if (a) F();

#pragma warning restore CS0168
    break;
```
Row 10, before and after C:
```csharp
case 1:
#pragma warning disable CS0168
    F();

    if (a)
    {
        F();
    }
#pragma warning restore CS0168
    break;
```
Row 10, after A and B:
```csharp
case 1:
#pragma warning disable CS0168
    F();

    if (a)
    {
        F();
    }

#pragma warning restore CS0168
    break;
```
Row 11, before and after B and C:
```csharp
case 1:
#pragma warning disable CS0168
    F();

    if (a)
    {
        F();
    }
    break;
```
Row 11, after A:
```csharp
case 1:
#pragma warning disable CS0168
    F();

    if (a)
    {
        F();
    }

    break;
```

Row 12, input (row 15 with `class T { }` behind a top-level statement):
```csharp
case 2:
    for (;;) F();

#pragma warning restore CS0168
case 3:
```
Row 12, before:
```csharp
case 2:
    {
        for (;;)
        {
            F();
        }
    }
#pragma warning restore CS0168

case 3:
```
Row 12, after A, B, and C:
```csharp
case 2:
    {
        for (;;)
        {
            F();
        }
    }

#pragma warning restore CS0168

case 3:
```

Row 14, input, a file with top-level statements (row 13 with a `#pragma` line above `Run();`):
```csharp
if (args.Length == 0)
    return;

Run();
```
Row 14, before and after B and C:
```csharp
if (args.Length == 0)
{
    return;
}
Run();
```
Row 14, after A:
```csharp
if (args.Length == 0)
{
    return;
}

Run();
```

Why A: the same code gets the same blank lines whether the author or the formatter writes the braces, and no blank line the author wrote is lost.

## Question tables

Written here, since no spec author ran. Checked against `ControlFlowBraceTransform.GetTokenBehindBody` and `GetTokenBehindOwner` (`else`, `while` of a `do`, the token behind the owner), the lists a statement stands in (block, switch section, compilation unit), and FMT-BLANK-026's kinds of directive: complete.

Dropped rows: a region directive (refused, FMT-UNSUP-023); a section that gets braces in front of its `break` without a comment (FMT-SWITCH-016 drops that blank line for written braces alike); a switching directive, or an `#if` around the next section or type, in front of that section or type (FMT-BLANK-026 writes the blank line above it, so today's output is right).

Under C, rows 1, 2, 3, and 6 follow the accepted change doc; rows 10, 11, 13, and 14 have no requirement behind them.

## Internal choices

1. **How the specs state it.** Either widen FMT-STRUCT-026's separator list by "a blank line behind the body", or restate the separator behind an inserted `}` by its cause: a `}` the transform inserts never takes the line break of a blank line behind the body. Recommended: the cause, since the list of followers in that requirement is what left this case out (question 12). Question 14: `no`; both describe the same final output, and the separator is visible only in the phase's tree.
2. **Lane.** Behavior change, with the change doc naming the December example it replaces; that change doc itself is history and is not edited. Question 14: `no`.

Undoing the loss in the blank-line phase is not an alternative: the phase's input no longer holds the blank line.

## Issue goals

- "The blank line above the directive stays, whether or not the braces were already there": keep, but state it without the directive, since rows 11 and 14 share the mechanism. This changes visible output and is question 1.
- "The body of a loop, `using`, `lock`, `fixed`, or `do` behaves the same": true for the loss; for `do`, and for `else`, `}`, `break`, and top-level statements, the blank line is not written behind the directive but lost altogether. The issue understates it.
- Severity: whitespace only. No code, comment, or directive is damaged, and the output is stable.
- `Lane: bug-fix`: change, see above.

## Architecture findings

_None._ One component makes the decision.

## Follow-up candidates

_None._
