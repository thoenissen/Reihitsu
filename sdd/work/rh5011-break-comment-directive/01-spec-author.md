Role: spec author
Commit: c6d9d9f95cd1be1e31337bf40e04dc7c907693df
Verdict: shape question

No spec, change doc, or rule page is written yet: the wording of RH5011-002 depends on the answer below. The issue's text that the maintainer decided the change counts as a proposal (`sdd/policy.md`, *Issue intake*), and no spec or accepted change doc decides it: RH5011-002 as written exempts a directive only when it is the first trivia behind the semicolon.

## Changed requirements

None yet. Planned once answered: RH5011-002 (changed); FMT-BLANK-006 (its `Why:` restates RH5011-002 as "a `break` whose next trivia is a directive" and goes stale; its behavior is unchanged).

## Examples for the tests

None yet.

## Examples checked

None of a spec. Every row of the table below was run as a fixture, LF and CRLF, through `scripts/apply-fix.sh --diagnostics-only RH5011`, `scripts/apply-fix.sh RH5011`, `scripts/format.sh`, and `scripts/compile-fixture.sh`:

- *Before* is the observed result; both line endings agree in every row, and each "reported" is fixed in one iteration.
- Every fixture compiles, except the two with top-level statements (row 9 and its neighbour with `// done`), which show only CS8805, because the script compiles a library.
- Rows 1 to 6 and 8 to 9 get the fix's blank line directly in front of the directive; row 7 gets it above the comment on its own line, in front of the directive only through that comment.
- In front of a statement or a switch section, the formatter inserts no blank line in rows 1 to 6, so RH5011 still reports them in formatted code. In row 7 it puts one above the own-line comment (FMT-BLANK-011), and RH5011 is silent afterwards. In row 8 it puts one behind the directive, in front of the comment there (FMT-BLANK-016), and RH5011 is silent afterwards. In row 9 it moves the documentation off the `break` line and separates it, and RH5011 is silent afterwards.
- The directive kind does not matter: `#pragma`, `#if`, `#else`, and `#region` gave the same result. The formatter refuses a file with a `#region` inside a member, so that fixture has no formatter result.
- What follows the directive does not matter either: a statement, a `case` label, and a type behind top-level statements are all reported today, and so is a `break outer;` that is the embedded body of an `if`.

## Output questions

**1 · RH5011 · break-Statement should be followed by a blank line — a comment between the `break` and a directive**

A directive directly below a `break` already counts as the separator, so the `break` is not reported. Today any comment between the two ends that exemption.

Principle: which comments between a `break` and the directive below it leave the `break` unreported?

- **A (recommended)** — every comment that belongs to the line of the `break`: it starts behind the `break` on its line, whatever its kind, also when it runs over several lines. A comment on a line of its own still counts as content, and the `break` is reported.
- **B** — only comments that start and end on the line of the `break`.
- **C** — every comment, also one on a line of its own.

| Row | Between `break` and the directive | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| 1 | `break; // done` | reported | not reported | not reported | not reported |
| 2 | `break; /* done */`, also two comments: `break; /* x */ // done` | reported | not reported | not reported | not reported |
| 3 | `break; /// done` or `break; /** done */` | reported | not reported | not reported | not reported |
| 4 | a `/* */` or `/** */` comment behind `break;` that ends on a later line | reported | not reported | reported | not reported |
| 5 | as row 4, with a further comment behind its `*/` | reported | not reported | reported | not reported |
| 6 | a `///` comment behind `break;` that continues on the next line | reported | not reported | reported | not reported |
| 7 | a comment on a line of its own, with or without a further comment behind `break;` | reported | reported | reported | not reported |
| 8 | `break; // done`, and a comment between the directive and the next code | reported | not reported | not reported | not reported |
| 9 | a comment behind `break;` that is the documentation of a type below the directive (top-level statements only) | reported | reported | reported | not reported |
| 10 | nothing (no comment) | not reported | as before | as before | as before |
| 11 | `break; // done`, and no directive below it | reported | as before | as before | as before |

The rows are complete: a comment is a `//`, `/* */`, `///`, or `/** */` comment, it starts behind the `break` or on a line of its own, and it ends on the line it starts on or on a later one. The kind of directive and the code behind it change nothing. "Reported" always marks the `break` keyword, and the fix is offered. A blank line anywhere between the `break` and the next code, outside a comment, leaves it unreported, as today.

Row 1, input (the other rows differ only in the comment):
```csharp
switch (a)
{
    case 1:
        break; // done
#if X
    case 2:
        break;
#endif
    default:
        break;
}
```

Row 1, before: the first `break` is reported. After, A, B, and C: not reported.

Row 4, input:
```csharp
while (a > 0)
{
    break; /* a
    b */
#pragma warning disable CS0168
    a++;
}
```

Row 5, input:
```csharp
while (a > 0)
{
    break; /* a
    b */ // c
#pragma warning disable CS0168
    a++;
}
```

Row 6, input:
```csharp
while (a > 0)
{
    break; /// done
    /// more
#pragma warning disable CS0168
    a++;
}
```

Row 7, input:
```csharp
while (a > 0)
{
    break;
    // note
#pragma warning disable CS0168
    a++;
}
```

Row 7, reported under A and B; the fix writes, as today and as the formatter does:
```csharp
while (a > 0)
{
    break;

    // note
#pragma warning disable CS0168
    a++;
}
```

Row 8, input:
```csharp
while (a > 0)
{
    break; // done
#pragma warning disable CS0168
    // why
    a++;
}
```

Row 9, input:
```csharp
while (true)
    break; /// <summary>Text</summary>
#pragma warning disable CS0168
class C
{
}
```

Row 11, input:
```csharp
while (a > 0)
{
    break; // done
    a++;
}
```

Why A: a comment behind the `break` is part of its line, so the directive is still the next thing below it. Formatted code is then no longer reported in rows 1 to 6, the rows the formatter leaves as written, while a comment on its own line keeps the blank line the formatter gives it.

For the lead, not part of the question:

- Requirements touched: RH5011-002, RH5011-007, SHARED-COMMENT-013, FMT-BLANK-006, FMT-BLANK-011.
- The line between rows 1 to 6 and row 7 under A is the one SHARED-COMMENT-013 draws, and row 9 follows from it: a comment that documents a declaration belongs to the declaration.
- The table comes from `StatementShouldBeFollowedByABlankLineAnalyzerBase<TStatement>.OnStatement`, `SyntaxTriviaUtilities.IsFollowedByDirective`, and `CommentLineUtilities.CountLeadingTriviaOnPreviousLine`.
- Under A and C, an existing test changes its asserted output: `VerifyFixInsertsBlankLineBelowCommentSpanningBreakLineBeforeDirective` (RH5011-007) pins row 4 as reported and fixed. RH5011-007 itself does not mention a directive. Under B it stays.
- Keeping today's behavior is the *Before* column; it would drop the issue's goal.

## Internal choices

- Change RH5011-002 rather than add a requirement: the exemption stays one decision with one reason. Alternative: a new RH5011-011 for the comment case.
- Under A, RH5011-002 names the comments by reference to SHARED-COMMENT-013 (added to `Uses`) instead of restating them. Alternative: list comment kinds.
- One change doc, `sdd/changes/2027-01/rh5011-directive-below-trailing-comment.md`. The rule page `documentation/rules/RH5011.md` stays unchanged, because it does not mention directives and this is a corner case.

## Follow-up candidates

_None._
