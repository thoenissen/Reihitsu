# Shared — Line-join rules

| | |
|---|---|
| ID prefix | SHARED-JOIN |
| Status | Active |
| Code owners | `SyntaxTreeErrorVerdictCache` |
| Uses | FMT-BREAK-001, FMT-BREAK-011, FMT-BREAK-041, FMT-BREAK-056, FMT-INDENT-012, FMT-PIPE-005, FMT-UNSUP-017, FMT-UNSUP-024, SHARED-FIX-010, SHARED-FIX-011 |

This spec covers the rules that report a token or an element that belongs on the line of the token in front of it, such as an opening parenthesis below a declaration's name, a first argument below its opening parenthesis, or a semicolon below its declaration: when the gap in front of it keeps such a rule from reporting, and when a whole file is not analyzed. It also states when the head of a property or an indexer counts as wrapped for the rules that ask for such a member on one line. Each rule that uses this spec states which tokens it reports and names the requirements of this spec it follows.

## Non-goals

- Which tokens a rule reports, where its diagnostic is, and what its fix produces — each rule's spec.
- The gap in front of the first link of a member-access chain — SHARED-CHAIN-004.

## Requirements

### SHARED-JOIN-001 — A gap the formatter does not join is not reported

A rule that uses this requirement MUST NOT report a token or an element when a comment, a preprocessor directive, or disabled text sits in the gap between it and the token in front of it, in the trailing trivia of the token in front of it or in its own leading trivia.

Why: The token cannot move onto the line of the token in front of it without moving the comment or the directive, and the formatter refuses that join as well (FMT-BREAK-001). A diagnostic that no layout can clear would stay for good; the author decides where the comment or the directive goes.

Example — RH5105 and RH5113:

```csharp
class C
{
    int _a // note
        ;

    void M /* why */
        (int a)
    {
    }

    void N
#if DEBUG
#endif
        (int a)
    {
    }
}
```

is not reported, while the same gaps holding only whitespace are reported:

```csharp
class C
{
    int _a
        {|RH5113:;|}

    void M
        {|RH5105:(|}int a)
    {
    }
}
```

### SHARED-JOIN-002 — A file with a syntax error is not analyzed

A rule that uses this requirement MUST NOT report anything in a file that contains a syntax error, wherever the error is.

Why: A syntax error can make the parser attach a token to the wrong construct or end a list at the wrong token, so a diagnostic there could point at code the author never wrote that way; the formatter leaves such a file untouched as well (FMT-PIPE-005), so the fix would not be offered (SHARED-FIX-011) — these rules go further and do not report, because their verdict itself depends on how the parser ended a list.

Example — RH5105:

```csharp
class C
{
    void M
        (int a)
    {
    }

    int _x = ;
}
```

is not reported.

### SHARED-JOIN-003 — A property's or an indexer's head is wrapped where the formatter joins it

A rule that uses this requirement MUST treat the head of a property or an indexer as wrapped when two neighbouring tokens of the head stand on different lines and the formatter joins the gap between them, and MUST NOT treat it as wrapped otherwise. The head runs from the declaration's first modifier, or the first token of its type when it has none, through the property's name or, for an indexer, through the `[` of its parameter list. The formatter joins a gap when it puts the token behind the gap onto the line of the token in front of it, whichever of its requirements does so. The conditions, each with both sides:

- **A gap the formatter joins.** As explanation: such a gap can stand behind a modifier (FMT-BREAK-041), inside the type or the name of an explicit interface specifier, between the type and the name or the `this` (FMT-BREAK-056), or between `this` and the `[` (FMT-BREAK-011). A line break the formatter keeps in the head, such as one between the calling conventions of a function-pointer type (FMT-INDENT-012), does not make the head wrapped, and neither does it keep another line break of the same head from doing so.
- **A comment, a directive, or disabled text in the gap.** Whether the formatter joins a gap is judged on the gap without what stands in it: a gap that holds a comment, a directive, or disabled text and whose two tokens stand on different lines makes the head wrapped where the formatter would join the gap holding only whitespace. The formatter refuses such a declaration as unsupported (FMT-UNSUP-017, FMT-UNSUP-024), so the diagnostic is reported and no code fix is offered (SHARED-FIX-010). A comment in a gap whose two tokens stand on one line does not make the head wrapped.
- **Behind the attribute lists.** The attribute lists of the declaration, and the line breaks behind them, are not part of the head.

Why: The head of a member is read as one line, and the formatter puts it on one, so a line break the formatter removes there is one the author can remove as well. A rule that stayed silent because the head is wrapped would keep silent about the line break it should report. A line break the formatter keeps would come back with every run, so a diagnostic about it alone would never go away. A comment or a directive in the gap does not make the line break wanted: the author moves it first, as for a comment on one line in the same place. The maintainer decided all three. The gaps are named by their cause, that the formatter joins them, so a gap the formatter learns to join is covered without a change here.

Example — RH5408, RH5401, and RH5419:

```csharp
using System.Collections.Generic;

class C
{
    {|RH5408:public
        int A { get; set; }|}

    {|RH5408:public int
        B { get; set; }|}

    {|RH5408:(int X,
     int Y) D { get; set; }|}

    {|RH5401:List<int
        > E => null;|}

    {|RH5419:int this
        [int i] => i;|}
}
```

Example — a comment in the gap; the diagnostics are reported, and no code fix is offered:

```csharp
class C
{
    {|RH5408:public int // c
        A { get; set; }|}

    {|RH5408:(int X, // c
     int Y) B { get; set; }|}

    {|RH5401:int // c
        D => 1;|}

    {|RH5419:int // c
        this[int i] => i;|}
}
```

Example — a line break the formatter keeps, and an attribute list on a line of its own:

```csharp
using System;

unsafe class C
{
    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> A { get; set; }

    [Obsolete]
    int B => 1;
}
```

is not reported.
