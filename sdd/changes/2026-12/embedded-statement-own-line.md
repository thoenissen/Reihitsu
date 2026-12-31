# New rules report an embedded statement and an `else` that share a line with the code in front, and RH5403 reports an empty block on one line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5120-001 to RH5120-007 (new spec `analyzer/RH5120.md`), RH5121-001 to RH5121-006 (new spec `analyzer/RH5121.md`), RH5403-001 (changed: an empty block is reported), RH5403-003 (examples added; an `else if` line written on one line and an `if` on a loop's line name the new diagnostics), FMT-BREAK-073 and FMT-BREAK-074 (clarified: a body that is a part in the layout-only mode; which rule reports the embedded statement), FMT-STRUCT-001 and SHARED-BRACE-001 (clarified: no rule reports the missing braces of a body of a loop, `using`, `lock`, or `fixed`), non-goals of RH5103, RH5402, and `shared/statement-braces.md` (pointers) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md), [The formatter braces the bodies of loops, `using`, `lock`, and `fixed`](brace-embedded-statements.md) |

## What

- **RH5120, a new rule** (*Embedded statements must start on their own line*; Layout, warning, on by default), reports the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement on the line on which its header ends. Its fix moves the body onto a line of its own, one level deeper than the statement it belongs to, and gives the `while` of a `do` its own line. It adds no braces.
- **RH5121, a new rule** (*An else must start on its own line*; Layout, warning, on by default), reports an `else` on the line of the closing brace in front of it. Its fix moves only the `else`.
- **RH5403** also reports an empty block on one line, for the statements it covers already.

The formatter's output does not change.

## Why

For `while (b) if (x) { } else if (y) { M(b, y, x); }`, the only diagnostic was RH5403 on the last block, so no Fix All reached a readable layout (thoenissen/Reihitsu#2233). Three things share a line there: a loop's body with its header, an empty block with its `if`, and an `else` with the block in front of it. The formatter gives each its own line (FMT-BREAK-002, FMT-BREAK-004, FMT-BREAK-073), but a project that uses only the analyzers got no report.

The empty block is a form of the construct RH5403 names, so that rule is widened. The other two are constructs no rule names, so each gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

This changes one statement of the two docs this one depends on: that no rule reports an embedded statement on its owner's line. Their decision that no rule asks for the missing braces of these bodies stands.

## Visible output changes

The snippets stand in a method body. A mark shows the reported span.

1. RH5120 — the bodies of the seven statements are reported; those of `if` and `else` stay with RH5405 alone, and a body that is only `;` stays with RH3102 alone:

   ```csharp
   // input; before: only RH5405 on the two bodies of the if statement, and RH3102 on the last ;
   while (a) c--;
   for (;;) c--;
   foreach (var x in xs) c += x;
   lock (this) c--;
   using (var s = new MemoryStream()) using (var t = new MemoryStream()) c--;
   fixed (int* p = xs) c--;
   do c--; while (a);
   if (a) c++; else c--;
   while (c++ < 5) ;
   ```

   ```csharp
   // after
   while (a) {|RH5120:c--;|}
   for (;;) {|RH5120:c--;|}
   foreach (var x in xs) {|RH5120:c += x;|}
   lock (this) {|RH5120:c--;|}
   using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream()) {|RH5120:c--;|}|}
   fixed (int* p = xs) {|RH5120:c--;|}
   do {|RH5120:c--;|} while (a);
   if (a) {|RH5405:c++;|} else {|RH5405:c--;|}
   while (c++ < 5) {|RH3102:;|}
   ```

2. RH5120 code fix — the body moves one level deeper and keeps its own code:

   ```csharp
   // input; before: no fix moves either body
   while (a) if (c > 0) { c--; }
   do c--; while (a);
   ```

   ```csharp
   // after
   while (a)
       if (c > 0) { c--; }
   do
       c--;
   while (a);
   ```

   Formatting the document afterwards adds the braces, as it does for every such body.

3. RH5120 code fix — a body whose later lines are written from the start of the owner's line cannot move as one piece, and no fix is offered:

   ```csharp
   // input; before: only RH5204, on the lines of the block
   foreach (var x in xs) if (x > 0)
   {
       c--;
   }
   ```

   ```csharp
   // after: reported, no fix
   foreach (var x in xs) {|RH5120:if (x > 0)
   {
       c--;
   }|}
   ```

4. RH5403 — an empty block on one line, whichever line it stands on, is reported and laid out. A block that holds only a comment is reported without a fix, as a block with a comment and a statement is today. The blocks of `try` and `finally` stay unreported:

   ```csharp
   // input; before: not reported
   while (a) { }
   if (a) { } else { }
   if (a)
   { }
   while (a) { /* wait */ }
   try { } finally { }
   ```

   ```csharp
   // after: reported
   while (a) {|RH5403:{|} }
   if (a) {|RH5403:{|} } else {|RH5403:{|} }
   if (a)
   {|RH5403:{|} }
   while (a) {|RH5403:{|} /* wait */ }
   try { } finally { }
   ```

   ```csharp
   // after: fixed
   while (a)
   {
   }
   if (a)
   {
   }
   else
   {
   }
   if (a)
   {
   }
   while (a) { /* wait */ }
   try { } finally { }
   ```

5. RH5121 — an `else` on the line of the closing brace in front of it is reported, and the fix moves only the `else`; the `{` behind it keeps its RH5402 diagnostic. `catch`, `finally`, the `while` of a `do`, and an `else` behind a body without braces stay unreported:

   ```csharp
   // input; before: only RH5402 on the last {
   if (a)
   {
       c++;
   } else if (b)
   {
       c--;
   } else {
       c = 0;
   }
   ```

   ```csharp
   // after: reported
   if (a)
   {
       c++;
   } {|RH5121:else|} if (b)
   {
       c--;
   } {|RH5121:else|} {
       c = 0;
   }
   ```

   ```csharp
   // after: fixed
   if (a)
   {
       c++;
   }
   else if (b)
   {
       c--;
   }
   else {
       c = 0;
   }
   ```

   The fixes of RH5402, RH5405, RH5406, and RH5407 leave an `else` behind a closing brace where it stands, as before. RH5121 now reports it there.

6. RH5121 code fix — the later lines of a wrapped condition stay as written:

   ```csharp
   // input; before: not reported
   if (a)
   {
       c++;
   } else if (b
              && c > 0)
   {
       c--;
   }
   ```

   ```csharp
   // after
   if (a)
   {
       c++;
   }
   else if (b
              && c > 0)
   {
       c--;
   }
   ```

7. The three rules together — each Fix All, applied in any order until nothing is reported, gives the layout the issue asks for:

   ```csharp
   // input; before: only RH5403 on the last block
   while (b) if (x) { } else if (y) { M(b, y, x); }
   ```

   ```csharp
   // after
   while (b)
       if (x)
       {
       }
       else if (y)
       {
           M(b, y, x);
       }
   ```

8. Rule pages — `documentation/rules/RH5120.md` and `documentation/rules/RH5121.md` are new, and `documentation/rules/RH5403.md` says that an empty block is reported.

## Decisions

### RH5120 names seven statements

The maintainer decided that an embedded statement on its owner's header line gets a new rule, and that the rule covers the bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, a complete list. The bodies of `if` and `else` stay with RH5405, whose fix already gives them a line of their own.

### The RH5120 fix adds no braces

The maintainer decided that the fix moves the statement one level deeper, adds no braces, and gives the `while` of a `do` its own line. It changes only what the diagnostic is about; formatting the document adds the braces afterwards.

### A body that is only `;` is not reported by RH5120

The maintainer decided this: RH3102 reports the `;`, which is to be replaced.

### RH5403 reports the empty block

The maintainer decided that RH5403 reports an empty block on one line for the statements it covers, whichever line the block stands on, that `try` and `finally` stay unreported, and that a block holding a comment gets no fix.

### RH5121 names the `else` only

The maintainer decided that a new rule reports an `else`, with or without an `if` behind it, on the line of the closing brace in front of it, and that its fix moves only the `else`. `catch`, `finally`, the `while` of a `do`, and an `else` behind a body without braces stay unreported.

### The RH5403 fix keeps an `if` on its loop's line

The maintainer decided that the result of the RH5403 fix for `while (a) if (c > 0) { c--; }`, with the `if` on the `while` line and the braces under the `if`, stays. The RH5120 fix moves the `if` and its braces as one piece from there.

### The RH5120 fix goes through the formatter's layout-only mode

The maintainer decided that a fix that goes through the formatter gets no special handling for the shape. The owner is the construct and the embedded statement one of its parts (SHARED-FIX-013), so the line break, the column, and the shift of the later lines are the ones the formatter's phases already decide (FMT-BREAK-073, FMT-BREAK-074, FMT-PIPE-035, FMT-PIPE-041).

### The `else` stands under the start of its chain

Behind a brace that starts its line, the `else` takes the brace's column. Behind a block on one line, it takes the column of the first `if`, `else`, or closing brace of the chain on the line, not the column at which the line starts. Taken from the line's start, the `else` of the issue's input would stand under the `while`, and the RH5120 fix could no longer move the `if` with its `else` as one piece.

## Alternatives considered

- **RH5120 also reports the bodies of `if` and `else`** — rejected: RH5405 reports them already.
- **The RH5120 fix writes what formatting the document writes, braces included** — rejected: it changes more than the diagnostic names.
- **RH5120 also reports a body that is only `;`** — rejected: RH3102 reports it.
- **RH5403 reports an empty block only on the line of its header** — rejected: it reports a block with statements on every line.
- **A new rule for the empty block** — rejected: the block is the construct RH5403 names.
- **Rules for `catch`, `finally`, and the `while` of a `do` in this change** — rejected: the issue asks for the `else`.
- **No rule for the `else`** — rejected: only the RH5403 fix would move an `else`, and only behind a block on one line.
