# An extension block's braces, members, and constraint clauses start their own lines

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-002, FMT-BREAK-023, RH5110-001, RH5110-003, RH5110-006, RH5404-003; clarified: FMT-BREAK-007, RH5404-004 |

## What

A C# 14 extension block (`extension(int value) { … }`) gets the line breaks a class gets:

- **FMT-BREAK-002** — its opening and closing braces start their own lines, and the first token behind its opening brace starts a new line. An empty extension block spans two lines (`{⏎}`), as FMT-BREAK-002 already states for every empty body.
- **FMT-BREAK-023** — each of its `where` clauses starts its own line. The column of that line is FMT-INDENT-017's, which already applies to every `where` clause that starts a line, and the layout inside the clause is FMT-BREAK-037's and FMT-INDENT-032's, which already name extension blocks.
- **RH5110-001, RH5110-003** — RH5110 reports a constraint clause of an extension block that does not start its own line one level deeper than the `extension` keyword, and its fix formats the extension block through the formatter, as it formats a type.
- **RH5110-006** — RH5110 does not report a declaration whose first token stands on its line directly behind comment text, whichever token owns it, or directly behind its own label, for every declaration kind it reports; see *Decisions*, *RH5110 does not report a declaration behind comment text or its label on its line*.
- **RH5404-003** — the RH5404 fix, which is withheld for an extension block today, is offered for it and formats it through the formatter: braces and members on their own lines. The diagnostic, which RH5404-001 and RH5404-002 already state for an extension block, does not change.

Clarifications that change no output:

- **FMT-BREAK-007** names the body of an extension block among the member lists whose members start their own lines; the formatter does so today.
- **RH5404-004** names the extension block among the declarations that are not reported when their closing brace is followed by a semicolon (`extension(int value) { … };`), the exception to RH5404-001 for those kinds; the analyzer does so today.

Not changed: FMT-STRUCT-017 does not name the extension block, so an empty extension block keeps its braces and does not become `extension(int value);` (output change 3). The rule page of RH5110 names no declaration kinds and does not change; the rule page of RH5404 loses its sentence that extension blocks have to be expanded by hand.

## Why

Issues thoenissen/Reihitsu#1785 and thoenissen/Reihitsu#1636 report that an extension block keeps the layout it was written with: the braces stay on the header line and behind the last member, while the members between them are moved onto their own lines (FMT-BREAK-007), and a `where` clause stays on the header line. Every other declaration with a brace body and constraint clauses — class, struct, interface, record, record struct, union — gets braces and `where` clauses on their own lines. FMT-BREAK-002 and FMT-BREAK-023 name types, and whether an extension block is one was undecided, so the formatter's output for an extension block is unspecified today.

An extension block is written and read like a nested type: a header, an optional constraint clause, and a body of members. Its members already start their own lines and its regions are treated as a nested type's ([region-column-nested-rows.md](../2026-11/region-column-nested-rows.md), *An extension block is treated like a nested type*); the layout inside its constraint clauses is already a type's ([constraint-clause-wrap.md](../2026-11/constraint-clause-wrap.md), entry 12, which left the position of the `where` keyword to this change). Only the braces and the line of the `where` keyword still differ, which leaves glued output such as `value * 2; }` behind.

RH5110 names generic constraint clauses, and an extension block's clause is one in the same form as a type's, so not reporting it is the rule's own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)), not a new construct. RH5404 already reports an extension block written on one line; its fix was withheld only because the formatter did not place the block's braces (RH5404-003, *Why*), which this change makes it do.

## Visible output changes

All outputs are the CLI's (`scripts/format.sh`) or the code-fix runner's (`scripts/apply-fix.sh`), which parse as the newest C# version. "Before" is today's `main`.

### 1. The braces of an extension block start their own lines

```csharp
// input
static class E
{
    extension(string s) { public int Len => s.Length; }

    extension(int value) {
        public int Twice => value * 2;
        public int Thrice => value * 3; }
}
```

```csharp
// before
static class E
{
    extension(string s) {
        public int Len => s.Length; }

    extension(int value) {
        public int Twice => value * 2;
        public int Thrice => value * 3; }
}
```

```csharp
// after
static class E
{
    extension(string s)
    {
        public int Len => s.Length;
    }

    extension(int value)
    {
        public int Twice => value * 2;
        public int Thrice => value * 3;
    }
}
```

### 2. Each `where` clause of an extension block starts its own line

```csharp
// input
static class E
{
    extension<T>(T value)where T : class { public T Get => value; }

    extension<T, U>((T, U) pair) where T : class where U : struct
    {
        public T First => pair.Item1;
    }
}
```

```csharp
// before
static class E
{
    extension<T>(T value)where T : class {
        public T Get => value; }

    extension<T, U>((T, U) pair) where T : class where U : struct
    {
        public T First => pair.Item1;
    }
}
```

```csharp
// after
static class E
{
    extension<T>(T value)
        where T : class
    {
        public T Get => value;
    }

    extension<T, U>((T, U) pair)
        where T : class
        where U : struct
    {
        public T First => pair.Item1;
    }
}
```

### 3. An empty extension block spans two lines

```csharp
// input
static class E
{
    extension(long value) { }
}
```

```csharp
// before
static class E
{
    extension(long value) { }
}
```

```csharp
// after: the braces start their own lines (FMT-BREAK-002), as an empty enum's do
static class E
{
    extension(long value)
    {
    }
}
```

The block keeps its braces and does not become `extension(long value);` (see *Decisions*, *An empty extension block keeps its braces*).

### 4. RH5110 reports a constraint clause of an extension block and fixes it

```csharp
// input
static class E
{
    extension<T, U>((T, U) pair) where T : class where U : struct
    {
        public T First => pair.Item1;
    }
}
```

Before: not reported.

After: reported on the first `where` (`extension<T, U>((T, U) pair) {|RH5110:where|} T : class where U : struct`); the fix gives

```csharp
static class E
{
    extension<T, U>((T, U) pair)
        where T : class
        where U : struct
    {
        public T First => pair.Item1;
    }
}
```

A clause that starts its own line in another column than four spaces right of `extension` is reported too, and one in that column is not, as for a type (RH5110-001).

### 5. The RH5404 fix is offered for an extension block

```csharp
// input
static class X
{
    extension(int value) { public int Doubled => value * 2; public int Tripled => value * 3; }

    extension(long value) { }
}
```

Before: both blocks are reported at `extension`; no code fix is offered.

After: both blocks are reported, as before; the fix gives

```csharp
static class X
{
    extension(int value)
    {
        public int Doubled => value * 2;
        public int Tripled => value * 3;
    }

    extension(long value)
    {
    }
}
```

The empty block keeps its braces, on two lines, as in change 3.

### 6. The RH5404 fix of a type lays out the extension blocks inside it

The fix formats the reported type through the formatter, so an extension block inside it gets the layout of change 1. This is a consequence of change 1, not a decision of its own.

```csharp
// input
static class X { extension(int value) { public int Doubled => value * 2; public int Tripled => value * 3; } }
```

```csharp
// before (the fix on X)
static class X
{
    extension(int value) {
        public int Doubled => value * 2;
        public int Tripled => value * 3; }
}
```

```csharp
// after (the fix on X)
static class X
{
    extension(int value)
    {
        public int Doubled => value * 2;
        public int Tripled => value * 3;
    }
}
```

### 7. The RH5404 rule page

The sentence of *How to fix it* that says the code fix applies the change "except for extension blocks, which have to be expanded by hand" loses that exception, and the members of an extension block are named with those that the fix puts on a line of their own.

## Decisions

The maintainer answered visible output changes 1 to 6 with A each ("1A 2A 3A 4A 5A 6A"): the braces of an extension block start their own lines (1); each `where` clause of an extension block starts its own line, one level deeper (2); an empty extension block keeps its braces, on two lines (3); RH5110 reports and fixes an extension block's constraint clauses (4); the RH5404 fix is offered for an extension block, and the rule page loses its exception (5, 7); the RH5404 fix of a type lays out the extension blocks inside it (6).

### An empty extension block keeps its braces (maintainer, change 3, answer A)

The maintainer chose the two-line braced form over the semicolon form `extension(long value);`. No rule reports an empty extension block the way RH5412 to RH5416 and RH5418 report the braced form of an empty type, so the semicolon form would be a formatter-only rewrite into a form no rule asks for, while the braced form is what FMT-BREAK-002 gives every empty body that keeps its braces. FMT-STRUCT-017 therefore does not name the extension block.

### An extension block is named in each requirement it follows

FMT-BREAK-002, FMT-BREAK-007, FMT-BREAK-023, RH5110-001, RH5404-003, and RH5404-004 name the extension block explicitly, next to the union. Unlike the union ([union-declaration-layout.md](../2026-11/union-declaration-layout.md)), an extension block is not a type, so it is not read into every rule that names types: a requirement covers it only where it says so. FMT-STRUCT-017, which turns an empty type body into a semicolon, does not name it (change 3).

### RH5110 does not report a declaration behind comment text or its label on its line

RH5110 measures the column of a `where` line from the declaration's first token, and the formatter from the declaration's first line (FMT-INDENT-017). When a comment stands in front of the first token on that token's line, the two differ: the formatter's output is reported, and the fix, which formats the declaration, changes nothing on its second application. Adding the extension block to RH5110 (RH5110-001) extends this to it:

```csharp
static class E
{
    /* c */ extension<T>(T value) where T : class
    {
        public T Get => value;
    }
}
```

Formatting gives `    /* c */ extension<T>(T value)⏎        where T : class`, with the clause in column 8, and RH5110 would expect column 16 and report it again. The same holds today for every other kind RH5110 reports — a class, a method, a local function — behind such a comment. It is one member of a wider class: the two columns differ whenever the first token does not start its line and what stands in front of it there stays after formatting. Two more members show it, the last line of a multi-line comment that the token in front owns, and a label in front of a local function:

```csharp
static class E
{
    static int _a; /* x
       y */ extension<T>(T value) where T : class
    {
        public T Get => value;
    }
}

class C
{
    void M()
    {
        L: void F<T>() where T : class { }
        goto L;
    }
}
```

Formatting leaves `y */` in front of `extension` and `L:` in front of `void`, and places each clause one level deeper than the start of that line; RH5110 reports that output, its fix moves the clause and the body to the first token's column, and formatting the document moves them back.

A comment between the first token and a token that formatting breaks away — the end of another member or statement, an opening brace, or a `case` label — belongs to the same class. Formatting the document puts the declaration behind such a comment on a line of its own, but the fix, which formats the declaration alone, keeps it behind the comment and lays the clause and the body out from the first token's column, so formatting the document moves them again and the fix's result does not follow SHARED-FIX-007:

```csharp
static class E
{
    static int _b; /* c */ extension<T>(T value) where T : class
    {
        public T Get => value;
    }
}
```

The fix gives

```csharp
static class E
{
    static int _b; /* c */ extension<T>(T value)
                               where T : class
                           {
                               public T Get => value;
                           }
}
```

Whether formatting keeps a declaration behind a comment or breaks it away depends on which token owns the comment and what stands in front of it; the refusal does not need to tell them apart.

RH5110-006 refuses the whole class by its cause, for every declaration kind RH5110 reports, with a check on what the syntax tree holds: the declaration's first token does not start its line, and what stands directly in front of it on that line is comment text, whichever token owns it and whatever stands in front of that comment, or the colon of the labeled statement whose statement is the declaration. Such a declaration is not reported, so an input like `/* c */ class C<T> where T : class`, `private int _a; /* c */ void M<T>() where T : class`, or a labeled generic local function is no longer reported. A declaration directly behind another token on its line keeps the report: the end of another member or statement, an opening brace, or a `case` label, which formatting breaks away, also with a comment earlier on the line, in front of that token. Where the declaration is a member that shares its line with another member of its list, and that line begins with a member, the fix gives the declaration a line of its own as SHARED-FIX-007 states, under the line condition of RH3202-002 and RH5417-003, so that `private int _a; public void M<T>() where T : class` stays reported and fixed; in every other case, the fix keeps the declaration on its line and lays it out from its first token, and formatting the document then puts it on a line of its own. RH5110-006 cites that rule instead of listing the tokens on each side of it, because two audits found such a list contradicting the code that applies the rule. That in-place result is recorded in RH5110-006 as a decision: it converges and is not reported again, and the input is rare. A comment above the first token, behind it, or in front of a later token keeps the report too. The input is rare, and not reporting a rare input class puts no output in question, so this is not listed under *Visible output changes*. A refusal for the extension block alone was rejected, because it would state the rule's column a second time for one kind; a refusal listing the shapes found so far — a comment in the first token's leading trivia, then only comment text on the line in front of the first token — was rejected, because each audit and test round found the next members of the class outside such a list; making the fix put the declaration on a line of its own behind a comment was rejected, because it would make the fix lay out a gap outside the declaration it formats, as the formatter lays it out, for a rare input; reporting without a fix was rejected, because the formatter's own output would stay reported where it keeps the declaration behind a comment or a label; anchoring RH5110's column at the start of the declaration's line, as the formatter does, was rejected, because it would make RH5110 predict which line breaks the formatter writes in front of the declaration.

### The indentation and the layout inside a clause need no change

FMT-INDENT-017 places every `where` clause that starts a line one level deeper than its declaration's first line, whatever owns it, and FMT-INDENT-032 and FMT-BREAK-037 already name the extension block. The formatter applies them to an extension block today, as `extension<T>(T[] values)⏎    where T : struct` shows, whose clause moves to column 8.

## Alternatives considered

- **Leave the extension block as written (option B of both issues)** — rejected by the maintainer's answer to changes 1 and 5: the block keeps braces glued to its header and to its last member, a layout no other declaration with a body keeps, and RH5404 keeps reporting a one-line block that only a hand edit can fix.
- **Turn an empty extension block into `extension(long value);` (option B of change 3)** — rejected by the maintainer's answer: FMT-STRUCT-017 would gain the extension block for a form no rule asks for. The semicolon form compiles in every language version that has extension blocks (C# 14 and later), so it would have needed no version gate of its own.
- **Read the extension block as a type in every requirement that names types** — rejected: it would extend FMT-STRUCT-017 and the empty-type rules to a declaration the issues do not ask about, without an answer for each.
