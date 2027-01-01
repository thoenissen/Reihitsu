# Shared — Statement braces

| | |
|---|---|
| ID prefix | SHARED-BRACE |
| Status | Active |
| Code owners | `StatementBracesCodeFixProviderBase` |
| Uses | FMT-STRUCT-001, FMT-STRUCT-003, RH5122-004, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-009, SHARED-COMMENT-013 |

This spec covers what the rules that report an `if` or `else` body without braces share: which bodies they check, and what their code fix produces. Each rule that uses this spec states which of those bodies it reports.

## Non-goals

- Which unbraced bodies a rule reports — each rule's spec, such as RH5405, RH5406, and RH5407.
- The layout of a body that already has braces — SHARED-BLOCK-001.
- The line of an unbraced body of a loop, `using`, `lock`, or `fixed` — RH5120 — and of an `else` behind a closing brace — RH5121.

## Requirements

### SHARED-BRACE-001 — The bodies of `if` and `else` are checked

A rule that uses this requirement MUST check the body of an `if` statement and the body of its `else` clause, except an `else` whose body is itself an `if` statement: an `else if` is checked as the `if` statement it is, so each body of an `else if` chain is checked on its own. It MUST NOT check the body of a `while`, `do`, `for`, `foreach`, `using`, `lock`, or `fixed` statement.

Why: An `if` or `else` body without braces invites the classic error of adding a second statement that only looks guarded. The `else if` exception keeps a chain flat, as the formatter does (FMT-STRUCT-001). The formatter braces the bodies of the other statements as well; the maintainer decided that no rule reports their missing braces, so projects that use the analyzers get no diagnostics that ask for them ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — RH5405, which reports a body without braces on one line:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5405:M(a, b);|}
        else if (b)
            {|RH5405:M(a, b);|}
        else
            {|RH5405:M(a, b);|}
        while (a)
            M(a, b);
    }
}
```

### SHARED-BRACE-002 — The fix wraps the body in braces

Where neither SHARED-BRACE-003 nor SHARED-BRACE-004 withholds it, a code fix that uses this requirement MUST wrap the reported body in a block and MUST change nothing else (SHARED-FIX-006): the `if` or `else` that owns the body, with its condition and the comments behind it, the other body of the same `if` statement, whether it has braces or not, and the blank lines around the statement stay as written, and the fix MUST NOT insert a blank line in front of the statement. An `else` that stands behind a closing brace on its line stays there.

The braces the fix creates are laid out as the formatter lays them out (SHARED-FIX-007, FMT-STRUCT-001): each starts its own line, in the column of the first token of the line on which the `if` or `else` that owns the body starts. That is the column of the `if` for an `if` statement that starts its line, the column of the `else` for the body of an `else` that starts its line and for the body of an `else if` whose `else` starts its line, and the column of the closing brace for an `else` behind it. The whitespace in front of each brace is a copy of the whitespace in front of that first token.

The body is code the fix wraps into a new block (SHARED-FIX-007, *Moved code*): the spacing between its tokens, its line breaks, and the blank lines inside it stay as written, also where formatting the result would change them. Which of its lines move depends on where it starts relative to the header's last line, the line of the token that ends the header of the `if` or `else` that owns the body — the closing parenthesis of the condition, or the `else`. That is the line of the `if` or `else` keyword when the header stands on one line, and the line of the closing parenthesis when the condition spans several lines. The body starts below the header's last line when a line break outside a comment stands between that token and the body's first token, and on the header's last line otherwise: a line break inside a delimited comment between them does not count, so in `if (a) /* x` ⏎ `y */ M(a, b);` the body starts on the header's last line, and the comment stays behind the closing parenthesis. A `///` or `/** */` comment behind the header or behind the body belongs to that line as a `//` or `/* */` comment does, and the line break behind a `///` comment stands outside it (SHARED-COMMENT-013), so in `if (a) /// x` ⏎ `    M(a, b);` the body starts below the header's last line. The braces take their column from the line on which the `if` or `else` starts, as stated above, wherever the header ends.

- **On the header's last line.** The body is one line (SHARED-BRACE-003 withholds the fix for a body there that spans several lines). It moves onto the line below the opening brace, its first token one indentation level, four columns, right of the braces, written as spaces behind the braces' whitespace.
- **Below the header's last line.** The body keeps every line as written, in its column, whatever its indentation: also a body whose first token does not stand one indentation level, four columns, right of the braces' column keeps that column, and a body that spans several lines keeps its continuation lines in their columns. Blank lines directly below the header's last line are removed, so the opening brace takes the line below it. From the first line that holds a comment or the body on, every line stays as written: a comment line above the body stays inside the block, above the body, and a blank line between that comment and the body stays.

The end of the body's last line is decided as follows. A comment behind the body on its last line stays there, inside the block, and is written once: the fix MUST NOT repeat it behind the closing brace (SHARED-FIX-003). Whitespace at the end of the body's last line stays there, and the fix MUST NOT write whitespace behind the closing brace. When other code follows the body, and the comments behind it, on that line:

- **The `else` of the same `if` statement** stays on that line behind the closing brace, separated from it by one space, with what follows it.
- **A `case` or `default` label** starts its own line below the closing brace, with the indentation RH5122-004 states for a moved label. The whitespace in front of it on the body's line is not kept.
- **Any other code**, such as the next statement, starts its own line below the closing brace, in the column of the closing brace. The whitespace in front of it on the body's line is not kept.

When nothing follows the body's last line, because the body, with the comments behind it, ends the document without a line break behind it, the fix is offered as for any other body: it creates the line break in front of the closing brace, and it writes none behind it, so the document still ends without a line break. This is the case for a top-level statement at the end of a file without a final line break.

Every line break the fix creates MUST be the line ending SHARED-FIX-008 specifies. The line breaks the fix keeps are moved code; SHARED-BRACE-003 withholds the fix where one of them is another line ending.

Why: The diagnostic names the body, so wrapping it is the whole correction; the header, the other branch, and the blank lines around the statement are a layout the author chose (SHARED-FIX-006). The braces are new code, so they get the layout the formatter gives them, in one application, and code that would stand behind a brace the fix created goes onto the line the formatter gives it, except the `else`, which the fix must not move. A `case` or `default` label behind the body starts the next section and does not belong in the column of the statements in front of it; the maintainer decided that it goes where the RH5122 fix puts it, because RH5122 reports the same label and its place would otherwise depend on which fix runs first. The body is code the author wrote and laid out; reformatting it on the way would hide the braces in a diff of layout changes nobody asked for, while the formatter and the layout rules still correct it on their own. A blank line directly below the header would stand behind the new opening brace, where the formatter lays out none. Formatting the document keeps a comment behind the body with the statement it describes; a second copy behind the closing brace would change the text the author wrote. Whitespace at the end of the body's line belongs to that line, which the fix moves as written; the closing brace is new code and gets none.

Example — RH5405, a body on the line of its `if`:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a) {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        }
    }
}
```

Example — RH5405, the header, the body, and the blank lines stay as written:

```csharp
class C
{
    void M(bool a, int b)
    {
        b++;
        if ( a )
            {|RH5405:M(a,b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        b++;
        if ( a )
        {
            M(a,b);
        }
    }
}
```

No blank line is inserted between `b++;` and the `if`, the spaces inside `( a )` stay, and the body keeps `M(a,b)`, although formatting the result would change all three.

Example — RH5405, a header that spans several lines:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a &&
            b) {|RH5405:M(a, b);|}

        if (a &&
            b)
            {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a &&
            b)
        {
            M(a, b);
        }

        if (a &&
            b)
        {
            M(a, b);
        }
    }
}
```

In the first statement, the body starts on the header's last line, the line of `b)`, so it moves below the opening brace, although it starts on a later line than the `if` keyword. In the second, the body starts below `b)` and keeps its line. In both, the braces start the line below `b)`, in the column of the `if`, and the condition keeps its lines.

Example — RH5406, a body below its `if` that spans several lines keeps its lines:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5406:M(a,
                b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a,
                b);
        }
    }
}
```

The continuation line keeps column 16, although formatting the result would align `b` under `a`.

Example — RH5405, a body below its `if` that is not indented one level deeper keeps its column:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
          {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
          M(a, b);
        }
    }
}
```

The body stays in column 10, although formatting the result would move it to column 12; the layout rules still report it. A body that spans several lines keeps every line likewise: `M(a,` in column 10 with `b);` in column 14 below it keeps both columns.

Example — RH5405, the other body stays as written:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5405:M(a,b);|}
        else
            M(a,
              b);
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a,b);
        }
        else
            M(a,
              b);
    }
}
```

The `else` body, which RH5406 reports, keeps its shape and gets no braces from this fix.

Example — RH5405, the body of an `else if`:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        }
        else if (b)
            {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        }
        else if (b)
        {
            M(a, b);
        }
    }
}
```

The braces are in the column of the `else`, not in the column of the inner `if`.

Example — RH5407, an `else` behind a closing brace:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        } else {|RH5407:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        } else
        {
            M(a, b);
        }
    }
}
```

The `else` stays behind the closing brace, and the new braces are in the column of that brace.

Example — RH5405, an `else` behind the body on its line:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a) {|RH5405:M(a, b);|} else {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        } else M(a, b);
    }
}
```

The fix is applied to the `if` body. The `else` stays on its line, behind the new closing brace, and its body, which RH5405 reports on its own, is not changed. With the body below the `if`, `if (a)` ⏎ `    M(a, b); else M(a, b);`, the result is the same.

Example — RH5405, a comment behind the body:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5405:M(a, b);|} // trail
        b++;
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a, b); // trail
        }
        b++;
    }
}
```

Example — RH5405, `///` comments behind the header and behind the body, with an `else` below:

```csharp
class C
{
    int M(bool a)
    {
        if (a) /// head
            {|RH5405:return 1;|} /// one
        else
            {|RH5405:return 2;|} /** two */
    }
}
```

```csharp
class C
{
    int M(bool a)
    {
        if (a) /// head
        {
            return 1; /// one
        }
        else
        {
            return 2; /** two */
        }
    }
}
```

No blank line is inserted, each comment stays on its line, and the `else` keeps its own line, as with `//` comments.

Example — RH5405, a statement behind the body on its line:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a) {|RH5405:M(a, b);|} b++;
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a, b);
        }
        b++;
    }
}
```

`b++;` starts its own line in the column of the closing brace. With the body below the `if`, `if (a)` ⏎ `    M(a, b); b++;`, `b++;` likewise starts the line below the closing brace.

Example — RH5405, a label behind the body on its line, below a label that starts its line and in a `switch` statement without one:

```csharp
class C
{
    int M(int x, bool b)
    {
        switch (x)
        {
            case 1:
                if (b) {|RH5405:return 1;|}
                else {|RH5405:return 2;|} case 2:
                return 3;
        }

        switch (x) { case 1:
                if (b) {|RH5405:return 1;|}
                else {|RH5405:return 2;|} case 2:
                return 3;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x, bool b)
    {
        switch (x)
        {
            case 1:
                if (b)
                {
                    return 1;
                }
                else
                {
                    return 2;
                }
            case 2:
                return 3;
        }

        switch (x) { case 1:
                if (b)
                {
                    return 1;
                }
                else
                {
                    return 2;
                }
            case 2:
                return 3;
        }

        return 0;
    }
}
```

The RH5406 and RH5407 fixes put the label in the same column.

Example — RH5405, blank lines and a comment between the `if` and its body:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)

            // c

            {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            // c

            M(a, b);
        }
    }
}
```

The blank line below `if (a)` is removed; the comment and the blank line below it stay. Without the comment, both blank lines stand directly below `if (a)` and are removed.

Example — RH5405, whitespace at the end of the body's line: in the input below, `·` stands for a space.

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5405:M(a, b);|} /* x */···
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a, b); /* x */···
        }
    }
}
```

The three spaces stay at the end of the body's line, and nothing stands behind the closing brace. The same holds without the comment, for `M(a, b);···`, and for a body on the line of its `if`, `if (a) M(a, b);···`; RH5406 and RH5407 behave alike.

Example — RH5405, a body that ends the document, in a file of top-level statements without a final line break:

```csharp
if (args.Length > 0) {|RH5405:System.Console.WriteLine();|}
```

```csharp
if (args.Length > 0)
{
    System.Console.WriteLine();
}
```

No line break stands behind the closing brace, as none stood behind the body. Likewise, `if (args.Length > 0)` ⏎ `    System.Console.WriteLine(); // c` at the end of such a file becomes the same statement with `// c` behind the body, inside the block, and the closing brace on the last line, with nothing behind it.

Example — line endings: in a document whose line breaks are all CRLF, every line break of the result of the first example is CRLF, the three the fix creates included; in a document whose line breaks are all LF, every one is LF. In a document whose line breaks are all a lone `\r`, or whose line breaks mix line endings, SHARED-BRACE-003 decides whether the fix is offered.

### SHARED-BRACE-003 — The fix is withheld where it cannot wrap the body as written

A code fix that uses this requirement MUST NOT be offered for a reported body in each of the following cases. The diagnostic is still reported.

- **A body on the header's last line that spans several lines.** The body starts on the last line of the header of the `if` or `else` that owns it, as SHARED-BRACE-002 decides it, and it ends on a later line, counting a comment behind its last token on that line: a delimited comment behind the body that continues onto a later line makes it span several lines. A body below the header's last line keeps the fix, whatever number of lines it spans, also when the header itself spans several lines, and so does a body on that line that ends on it, with a single-line comment or a delimited comment closed on that line behind it.
- **Other code in front of the `if` or `else` on its line.** Something other than whitespace stands in front of the `if` or `else` that owns the body on the line on which it starts, and it is not an `else` whose clause holds that `if` (an `else if`), nor a closing brace that ends the other body of the same `if` statement and stands directly in front of that `else`, with only whitespace between them. Such code is a statement, a `case` label, an opening brace, the header of an `if` or loop whose body the `if` is, the body in front of an `else`, or a comment.
- **A directive or disabled text between the header and the body.** A preprocessor directive or disabled text stands between the token that ends the header of the `if` or `else` that owns the body — the closing parenthesis of the condition, or the `else` — and the body's first token. A directive behind the body, in front of the next statement, is not this case; it and a directive inside the body are decided by the next case and by SHARED-BRACE-004.
- **A directive inside the body whose partner stands outside it.** The new braces — the opening brace in front of the body's first token and the closing brace behind its last token — would split a pair of directives across a brace, as SHARED-FIX-003 (*Comments and directives in place*) defines the split and the partners: one directive of the pair stands inside the body — between two of its tokens, in the leading trivia of a token of the body other than its first — and its partner stands outside it, in front of the body's first token or behind its last token. In this case, a pair that lies wholly inside the body, a pair that lies wholly outside it, and a directive inside the body that has no partner, such as a `#pragma warning disable` that no later directive ends, do not withhold the fix; a conditional directive inside the body withholds it wherever its partner stands (SHARED-BRACE-004). Whether a directive outside the body is the partner of one inside it is decided by SHARED-FIX-003 alone: a `#pragma warning restore CS0618` behind the body ends the effect of a `#pragma warning disable CS0618` inside it and withholds the fix, while a `#pragma warning restore CS0219` there ends no effect of it and keeps the fix.
- **Another line ending in the code the fix moves.** The code from the end of the token that ends the header through the line break that ends the body's last line, that line break included, holds a line break other than the line ending SHARED-FIX-008 detects for the document, also one inside a literal or inside the text of a comment (SHARED-FIX-008, second paragraph). In a document whose line breaks are all a lone `\r`, the detected line ending is `\n`, so the fix is withheld for every body that a line break ends. A line break in another line ending outside that code, such as behind the other body, does not withhold the fix, and a document whose line breaks are all LF, or all CRLF, keeps it.
- **A label behind the body whose column another fix can change.** A `case` or `default` label follows the body, and the comments behind it, on the body's last line, so the fix would move the label to a line of its own (SHARED-BRACE-002); no label in front of it in the same `switch` statement starts its line, so RH5122-004 takes its indentation from the line on which the `{` of that statement stands; and the first character on that line that is not whitespace starts neither the `switch` keyword nor the `{` of that statement. Something else starts the line then, for example an earlier statement, a label of an outer `switch` statement, the `{` of a block, a comment, or a later line of the header, such as the end of a lambda in the governing expression. A label behind the body keeps the fix when a label in front of it in the same `switch` statement starts its line, or when the line of the `{` starts with the `switch` keyword or with the `{` itself.

Why: Each case is a rare input that the fix could only correct with more than a cheap check (`sdd/policy.md`, *Special cases do not grow the source*). The continuation lines of a body that moves off the line of its `if` have no column that keeps both common continuation styles as written, and the formatter's columns would need a formatting mode that lays out only columns. Code in front of the `if` or `else` is something the formatter moves onto another line, so the braces cannot be laid out as the formatter lays them out without moving the header, which SHARED-FIX-006 forbids. A directive between the header and the body governs code that the braces would enclose or leave out, and the formatter does not brace such a body either. A directive inside the body whose partner stands outside it would have one new brace between the two, which SHARED-FIX-003 forbids. Which directives are partners is SHARED-FIX-003's definition, the one every fix that adds braces uses, so this requirement states no rule of its own for it; a directive without a partner forms no pair, so braces around it split nothing. The fix for another body can put a line break into the line of a `{`, in front of it, so the column of a label that is taken from that line would depend on which fix runs first. It cannot do so where the line starts with the `switch` keyword or the `{`: an `if` or `else` inside the header does not start its line there, so its body gets no fix. The check reads the start of that one line only, so it also withholds the fix where the line starts with a part of the header that no fix moves. The class is rare, because RH5122 reports the label, and once a label in front of it starts its line, as the RH5122 fix leaves it, this fix is offered. The body moves as written, without the formatter, as SHARED-FIX-008 states for such moves.

Example — RH5406, a body on the line of its `if` that spans several lines:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a) {|RH5406:M(a,
                 b);|}
    }
}
```

The diagnostic is reported, and no code fix is offered. Below its `if`, the same body keeps the fix (SHARED-BRACE-002). With RH5405, `if (a) {|RH5405:M(a, b);|} /* one` ⏎ `two */` is reported and no code fix is offered, while `if (a) {|RH5405:M(a, b);|} /* one */` gets the fix.

Example — RH5405, code in front of the `if` on its line:

```csharp
class C
{
    void M(bool a, bool b, int i)
    {
        b = a; if (a) {|RH5405:M(a, b, i);|}
        if (b) {|RH5405:if (a) {|RH5405:M(a, b, i);|}|}
        switch (i)
        {
            case 1: if (a) {|RH5405:M(a, b, i);|}
                break;
        }
    }
}
```

The diagnostic on each body of an inner `if` is reported, and no code fix is offered for it. The body of `if (b)`, `if (a) M(a, b, i);`, is reported on its own and gets the fix, because `if (b)` starts its line:

```csharp
        if (b)
        {
            if (a) M(a, b, i);
        }
```

after which the inner `if` starts its line, and its body gets the fix too. Likewise, in `if (a) M(a, b, i); else {|RH5405:M(a, b, i);|}` the `else` body gets no fix until the `if` body is wrapped and the `else` stands behind its closing brace.

Example — RH5405, a directive between the `if` and its body:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
#pragma warning disable CS0618
            {|RH5405:M(a, b);|}
#pragma warning restore CS0618
    }
}
```

The diagnostic is reported, and no code fix is offered. The `#pragma warning restore` behind the body alone does not withhold the fix; `#region` and `#endregion` around the body withhold it as `#pragma` does.

Example — RH5406, a `#pragma warning` pair split by the closing brace:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5406:M(a,
#pragma warning disable CS0618
              b);|}
#pragma warning restore CS0618
    }
}
```

The diagnostic is reported, and no code fix is offered: the closing brace would stand between `disable` and `restore`. The same holds with `#pragma warning disable CS0618` above `if (a)` and `#pragma warning restore CS0618` between `M(a,` and `b);`, where the opening brace would stand between them, and for `#nullable disable` inside the body with `#nullable restore` behind it. Without the `#pragma warning restore` line, the `disable` has no partner, and the fix is offered:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a,
#pragma warning disable CS0618
              b);
        }
    }
}
```

With `#pragma warning restore CS0219` in place of `#pragma warning restore CS0618`, the `restore` names another warning and ends no effect of the `disable`, so no pair is split, and the fix is offered; the `restore` stays behind the closing brace:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a,
#pragma warning disable CS0618
              b);
        }
#pragma warning restore CS0219
    }
}
```

Example — RH5406, a `#pragma warning` pair wholly inside the body keeps the fix, and the braces enclose it:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5406:M(a,
#pragma warning disable CS0618
              b
#pragma warning restore CS0618
              );|}
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a,
#pragma warning disable CS0618
              b
#pragma warning restore CS0618
              );
        }
    }
}
```

A `#region` inside the body whose `#endregion` stands behind it withholds the fix, as a split `#pragma warning` pair does; RH7303 reports such a region as well.

Example — RH5405, a label behind the body whose `switch` statement stands behind a label of an outer one:

```csharp
class C
{
    int M(int x, int y, bool b)
    {
        switch (x)
        {
            case 1:
                if (b) {|RH5405:return 1;|}
                else {|RH5405:return 2;|} case 2: switch (y) { case 5:
                if (b) {|RH5405:return 5;|}
                else {|RH5405:return 6;|} case 6:
                return 7; }
                return 0;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x, int y, bool b)
    {
        switch (x)
        {
            case 1:
                if (b)
                {
                    return 1;
                }
                else
                {
                    return 2;
                }
            case 2: switch (y) { case 5:
                if (b)
                {
                    return 5;
                }
                else return 6; case 6:
                return 7; }
                return 0;
        }

        return 0;
    }
}
```

The four bodies are reported, and no code fix is offered for `return 6;`: no label in front of `case 6:` starts its line, and the line of the inner `{` starts with `else`. The fix for `return 2;` moves `case 2:` to the start of that line. The column of `case 6:` would be 20 in front of that fix and 16 behind it. The fix for `return 5;`, behind which no label stands, is offered. The RH5406 and RH5407 fixes are withheld for such a body likewise.

Example — RH5405, a line of the `{` that starts inside the governing expression:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    int M(bool b)
    {
        switch (F(() => {
            if (b)
                    {|RH5405:return 1;|} return 2; })) { case 1:
                if (b) {|RH5405:return 3;|}
                else {|RH5405:return 4;|} case 2:
                return 5;
        }

        return 0;
    }
}
```

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    int M(bool b)
    {
        switch (F(() => {
            if (b)
            {
                    return 1;
            }
            return 2; })) { case 1:
                if (b)
                {
                    return 3;
                }
                else return 4; case 2:
                return 5;
        }

        return 0;
    }
}
```

No code fix is offered for `return 4;`: the line of the `{` starts with `return 1;`, which the fix for that body moves away from the `{`.

Example — RH5405, the other side: a label above that starts its line, although the line of the `{` starts with other code, and a line that starts with the `{`:

```csharp
class C
{
    int M(int x, bool b)
    {
        b = !b; switch (x) { case 1:
                return 1;
            case 2:
                if (b) {|RH5405:return 2;|}
                else {|RH5405:return 3;|} case 3:
                return 4;
        }

        switch (x)
        { case 1:
                if (b) {|RH5405:return 2;|}
                else {|RH5405:return 3;|} case 3:
                return 4;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x, bool b)
    {
        b = !b; switch (x) { case 1:
                return 1;
            case 2:
                if (b)
                {
                    return 2;
                }
                else
                {
                    return 3;
                }
            case 3:
                return 4;
        }

        switch (x)
        { case 1:
                if (b)
                {
                    return 2;
                }
                else
                {
                    return 3;
                }
            case 3:
                return 4;
        }

        return 0;
    }
}
```

The line that starts with the `switch` keyword is in the example of SHARED-BRACE-002.

Example — line endings: in a document whose line breaks are CRLF, except the line break behind `if (a)`, which is LF, the RH5405 fix for

```csharp
        if (a)
            {|RH5405:M(a, b);|}
```

is not offered, because that LF lies in the code the fix moves. With that LF behind `b++;` on a line above the `if` instead, the fix is offered, and every line break it creates is CRLF. In a document whose line breaks are all a lone `\r`, the fix is not offered for that input, nor for the first example of SHARED-BRACE-002.

### SHARED-BRACE-004 — The fix is withheld where the braces could change another build

A code fix that uses this requirement MUST NOT be offered for a reported body that FMT-STRUCT-003 leaves without braces because of a conditional directive. The diagnostic is still reported. For the body of an `if` or `else`, FMT-STRUCT-003 states three such conditions, in the terms given there, besides the one for a directive between the header and the body, for which SHARED-BRACE-003 already withholds the fix:

- **In the header.** An `#if`, `#elif`, `#else`, or `#endif` stands in the header of the `if` or `else` that owns the body. The header of an `else` is the `else` alone, so a conditional directive in the condition of its `if` does not withhold the fix for the body of the `else`.
- **Inside the body.** An `#if`, `#elif`, `#else`, or `#endif` stands between two tokens of the body, at any depth, wherever its group starts and ends.
- **Directly behind the body.** The body ends in an `if` without `else`, or in a `try`, and an `#if` stands between the body's last token and the next token. A body that ends in neither keeps the fix, also with an `#if` behind it, and so does every body whose next directive is the `#elif`, `#else`, or `#endif` of a group that starts in front of it, unless a further `#if` stands behind that group's `#endif`, still in front of the next token.

What a conditional group contains, and which of its branches the build compiles, does not matter. A directive that is not conditional, such as a `#pragma`, does not withhold the fix under this requirement; SHARED-BRACE-003 decides it. Each body is decided on its own: a body inside or around one whose fix is withheld keeps its fix where no case of SHARED-BRACE-003 or of this requirement holds for it.

Why: A conditional directive marks a place where another build has other code, and SHARED-FIX-003 forbids a compile error or a run-time difference in every build. In the header, that code can end the header earlier, so the tokens of the body are the rest of an expression there. Inside the body, it can move the body's end, so a brace stands in one branch only, or encloses a statement that stands behind the body there. Behind a body that ends in an `if` without `else` or in a `try`, it can be an `else`, a `catch`, or a `finally`, which the closing brace cuts off its statement: the `else` then belongs to the outer `if`, or the build fails. Whether the other build's code does any of this is not worked out (SHARED-FIX-009), so the fix is also withheld where the braces would do no harm. Adding braces is a service, not a duty: what cannot be braced safely stays unbraced. The formatter leaves the same bodies unbraced for the same reason, so FMT-STRUCT-003 is the one statement of the conditions, and the fix never adds braces next to a conditional directive where formatting would refuse them.

Example — RH5406, an `#if` directly behind a body that ends in an `if` without `else`, or in a `try`:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5406:if (b)
            {
                M(a, b);
            }|}
#if X
            else
            {
                M(b, a);
            }
#endif

        if (b)
            {|RH5406:while (a)
                try
                {
                    M(a, b);
                }
                catch (System.IO.IOException)
                {
                }|}
#if X
                finally
                {
                    M(b, a);
                }
#endif

        if (b)
            {|RH5406:if (a)
            {
                M(b, b);
            }|}
#if X
        M(a, a);
#endif
    }
}
```

The three diagnostics are reported, and no code fix is offered, neither alone nor with Fix All. In a build that defines `X`, a closing brace in front of the first `#if` would give the `else` to `if (a)`, and one in front of the second would leave the `finally` without its `try`. The third group would do no harm; the fix does not read it.

Example — RH5405, a body on one line that ends in an `if`:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5405:if (b) {|RH5405:M(a, b);|}|}
#if X
            else M(b, a);
#endif
    }
}
```

No code fix is offered for the body of `if (a)`. The body of `if (b)`, which ends in neither an `if` nor a `try`, is not affected by the `#if`: it gets the fix, because `if (b)` starts its line, and the result is

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            if (b)
            {
                M(a, b);
            }
#if X
            else M(b, a);
#endif
    }
}
```

RH5406 then reports the body of `if (a)`, which spans several lines now, and no code fix is offered for it either.

Example — RH5407, a `try` in front of the `else` of the same `if` statement:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5407:try
            {
                M(a, b);
            }
            catch (System.IO.IOException)
            {
            }|}
#if X
            finally
            {
                M(b, b);
            }
#endif
        else
        {
            M(b, a);
        }
    }
}
```

The diagnostic is reported, and no code fix is offered. The same holds for the body of an `else` that ends in an `if` without `else`, such as `while (a)` ⏎ `if (b) { … }`, with an `#if` directly behind it.

Example — RH5406, an `#if` behind a body that ends in an `if` with an `else`, and an `#else` behind a body that ends in an `if` without one, whose group starts in front of the body:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5406:if (b)
                M(a, b);
            else
                M(b, a);|}
#if X
        M(b, b);
#endif

#if !X
        if (b)
            {|RH5406:while (a)
                if (b)
                    M(a, a);|}
#else
        M(b, b);
#endif
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            if (b)
                M(a, b);
            else
                M(b, a);
        }
#if X
        M(b, b);
#endif

#if !X
        if (b)
        {
            while (a)
                if (b)
                    M(a, a);
        }
#else
        M(b, b);
#endif
    }
}
```

With `#if Y` ⏎ `else M(a, b);` ⏎ `#endif` directly behind the last `#endif`, in place of the `#else` branch, a further group starts behind the body, and no code fix is offered for the body of `if (b)`.

Example — RH5406, a conditional directive inside the body: in front of an `else`, and in an argument list:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            {|RH5406:if (b)
                M(a, b);
#if !X
            else
#endif
                M(b, a);|}

        if (b)
            {|RH5406:M(a,
#if !X
              b
#else
              a
#endif
              );|}
    }
}
```

The diagnostics are reported, and no code fix is offered. In a build that defines `X`, `M(b, a);` stands behind `if (a)` and always runs; braces around the first body would make it depend on `a`. The second group would do no harm; the fix does not read it. A group that starts inside the body and ends behind it withholds the fix as well, since the closing brace would be missing in a build that compiles its other branch:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5406:M(a,
#if !X
              b);|}
#else
              0);
#endif
    }
}
```

Example — RH5405, a conditional directive in the header:

```csharp
class C
{
    bool Log(bool a)
    {
        return a;
    }

    void M(bool a, bool b)
    {
        if (a
#if X
            ) Log(b
#endif
            ){|RH5405:;|}
    }
}
```

The diagnostic is reported, and no code fix is offered: in a build that defines `X`, the `;` ends the call of `Log`, and braces around it would leave the call without one. In the next input, no code fix is offered for the body of the first `if`, whose header holds the group; the body of its `else` gets the fix, and so does the body of the last `if`, whose header holds only a `#pragma` pair:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a
#if X
            && b
#endif
            )
            {|RH5405:M(a, b);|}
        else
            {|RH5405:M(b, a);|}

        if (a
#pragma warning disable CS0618
            && b
#pragma warning restore CS0618
            )
            {|RH5405:M(a, a);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a
#if X
            && b
#endif
            )
            M(a, b);
        else
        {
            M(b, a);
        }

        if (a
#pragma warning disable CS0618
            && b
#pragma warning restore CS0618
            )
        {
            M(a, a);
        }
    }
}
```
