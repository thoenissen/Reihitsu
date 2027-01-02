Role: skeptic
Commit: 63c6eadd35261cf55758c4c178ac3c26f2d65c3a
Verdict: table checked

Table check of `01-spec-author.md`, question 1. The question, its opening principle, and the recommendation A stand. Before it is asked, the wording of A and B needs the change below (two rows contradict it), three rows are missing, and one completeness sentence is wrong.

## Output questions

No further question. Question 1 stays the run's only one, with the corrections below.

## Question tables

Checked against: `StatementShouldBeFollowedByABlankLineAnalyzerBase<TStatement>.OnStatement` (next token, `ContinuesEnclosingStatement`, blank-line count, then `SyntaxTriviaUtilities.IsFollowedByDirective` on the trailing trivia of `;` and the leading trivia of the next token), `CommentLineUtilities.CountLeadingTriviaOnPreviousLine`, and `DocumentingCommentUtilities.GetDocumentingCommentsStart` / `GetDeclarationStartingWith`.

Commands, on 27 fixtures under LF and CRLF: `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only RH5011` (also RH5020 and RH5104), `scripts/apply-fix.sh RH5011`, `scripts/format.sh --force` twice. Every *Before* cell, every fix position, and every formatter statement in the handover is confirmed. The *After* cells are derived, since nothing is built.

Axes of the class: the comment kind (`//`, `/* */`, `///`, `/** */`), where the comment starts (behind the `break`, behind the end of a comment that started there, on a line of its own), where it ends (same line, later line), whether it documents a declaration, whether a directive follows, and the next token.

### The options' wording contradicts rows 5 and 9

- Row 5 under A: the `// c` starts behind the `*/` on the second line, not "behind the `break` on its line", so A as worded gives *reported*, while the cell says *not reported*.
- Row 9 under A and under B: `/// <summary>Text</summary>` starts behind the `break` on its line, and ends on that line, so A and B as worded give *not reported*, while both cells say *reported*.

The cells are consistent with the recommendation's reason; the wording is what has to change. Use:

- **A (recommended)** — every comment that belongs to the line of the `break`: whatever stands between the `break` and the first line break outside a comment, whatever its kind, also when a comment there runs over several lines, and the further lines of a `///` comment that starts there. A comment on a line of its own still counts as content, and the `break` is reported.
- **B** — as A, but only when that line ends where it starts: no comment runs over, or continues on, a later line.
- **C** — every comment, also one on a line of its own.
- Under A and B, a comment that documents a type below the directive belongs to that type, not to the line of the `break` (row 9).

### Missing rows

| Row | Between `break` and the directive | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| 7a | `break; // done`, and a further `//` comment on the next line | reported | reported | reported | not reported |
| 9a | as row 9, but the comment behind `break;` documents nothing: a further `///` comment stands between the directive and the type, or a namespace or a local function follows instead of a type | reported | not reported | not reported | not reported |
| 12 | `break; // done`, a directive, and then a `}`, the `else` of the `if` around the `break`, or the `while` of the `do` around it | not reported | as before | as before | as before |

- 7a is the other side of row 6: two `///` lines are one comment, two `//` lines are two. Row 7 includes it only as "with or without a further comment behind `break;`", and its example shows the case without one. It is the commonest way to continue a trailing remark, so the maintainer must see it. The same result holds for `break; /// done` with `// more` below, `break; // done` with `/// more` below, and row 4 with a `//` comment on a line of its own below. Row 7 then reads "a comment on a line of its own, nothing behind `break;`".
- 9a is the other side of row 9. All three variants are reported today.
- 12 is the next-token axis, which the table leaves out.

Row 7a, input:
```csharp
while (a > 0)
{
    break; // done
    // more
#pragma warning disable CS0168
    a++;
}
```

Row 7a, reported under A and B; the fix writes, as today and as the formatter does:
```csharp
while (a > 0)
{
    break; // done

    // more
#pragma warning disable CS0168
    a++;
}
```

Row 9a, input:
```csharp
while (true)
    break; /// stray
#pragma warning disable CS0168
/// <summary>Text</summary>
class C
{
}
```

Row 12, input:
```csharp
if (a > 1)
    break; // done
#pragma warning disable CS0168
else
    a++;
```

### The completeness sentence

"The kind of directive and the code behind it change nothing" is wrong for rows 9 and 12. Replace it with: "The kind of directive changes nothing. The code behind it matters only in rows 9 and 12." The rest of the paragraph holds. A comment in front of the semicolon (`break /* c */;`, or `break // c` with the `;` on the next line) is not between the `break` statement and the directive: not reported today, and unchanged under every option. It needs no row.

### Rows to drop

None. Rows 9 and 9a are reached by the analyzer in a program with top-level statements.

### For the lead, not part of the question

- B, like today's behavior, conflicts with SHARED-DIAG-010: in rows 4 to 6 the formatter leaves the shape unchanged (FMT-BLANK-006), so RH5011 would keep asking for a blank line in formatted code. B would need an exception there. This supports A. It does not resolve the question, because RH5011-002 as written says the opposite.
- C does not silence row 7 for the user: RH5020 already reports the comment on its own line (`r07.cs(8,13)-(8,20)`, also in 7a), and the formatter writes the blank line there. C would only make RH5011 disagree with both.
- Every comment in rows 1 to 6, 7a, 8, and 11 is itself reported by RH5104 (enabled by default), whose fix moves it above the `break`; checked for rows 1, 4, and 6. The reported case therefore stays only for a user who has RH5104 turned off or has not applied it. This concerns the weight of the issue, not the table; the full skeptic pass can judge it.

## Internal choices

Of the spec author's:

1. Change RH5011-002 instead of adding RH5011-011 — `no`: requirement structure only; the same `break` statements are reported either way.
2. Name the comments by reference to SHARED-COMMENT-013 — `no`, on one condition: RH5011-002 states the end of the `break` line itself. SHARED-COMMENT-013 covers comments that start behind code on its line, and the further lines of a `///` comment. It does not say that the `// c` behind the `*/` of row 5 belongs to the line, so the bare reference leaves row 5 open between *reported* and *not reported*. RH5011-007 already words that line end ("the first line, from the `break` line on, that no comment continues beyond"); use it, together with SHARED-COMMENT-013 for the `///` lines and for row 9. Listing comment kinds instead is the worse alternative (a list, not the cause).
3. One change doc — `no`: text of the run only. The rule page staying unchanged — `no`: nothing on a visible surface changes, the page's statements stay true under every option, it is silent about directives today, and `spec-author.md`, *Job*, step 4, keeps a narrowed report in a corner case off the page.

Own: _None._
