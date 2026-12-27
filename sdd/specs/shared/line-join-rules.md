# Shared — Line-join rules

| | |
|---|---|
| ID prefix | SHARED-JOIN |
| Status | Active |
| Code owners | `SyntaxTreeErrorVerdictCache`, `ParameterListLayoutPolicy` |
| Uses | FMT-BREAK-001, FMT-BREAK-058, FMT-BREAK-100, FMT-BREAK-102, FMT-PIPE-005, FMT-UNSUP-017, FMT-UNSUP-024, RH5105-005, RH5419-001, SHARED-DIAG-010, SHARED-FIX-010, SHARED-FIX-011, SHARED-FIX-013 |

This spec covers the rules that report a token or an element that belongs on the line of the token in front of it, such as an opening parenthesis below a declaration's name, a first argument below its opening parenthesis, or a semicolon below its declaration: when the gap in front of it keeps such a rule from reporting, and when a whole file is not analyzed. It also states when the head of a property or an indexer counts as wrapped for the rules that ask for such a member on one line, and which indexers the rules about the line breaks of a parameter list check, and how their fixes lay out such a list. Each rule that uses this spec states which tokens it reports and names the requirements of this spec it follows.

## Non-goals

- Which tokens a rule reports, where its diagnostic is, and what its fix produces — each rule's spec, apart from what SHARED-JOIN-004 and SHARED-JOIN-005 state for an indexer's parameter list.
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

### SHARED-JOIN-003 — The head of a property or an indexer is wrapped when it spans several lines

A rule that uses this requirement MUST treat the head of a property or an indexer as wrapped when two neighbouring tokens of the head stand on different lines, and MUST NOT treat it as wrapped otherwise. The head runs from the declaration's first modifier, or the first token of its type when it has none, through the property's name or, for an indexer, through the `[` of its parameter list. The conditions, each with both sides:

- **Any gap of the head.** Which two tokens the line break stands between does not matter: behind a modifier, inside the type or the name of an explicit interface specifier, between the type and the name or the `this`, or between `this` and the `[`.
- **A comment, a directive, or disabled text in the gap.** What stands in the gap does not matter either: a gap whose two tokens stand on different lines makes the head wrapped with a comment in it as without one, also when only the comment spans the lines (`int /* a⏎b */ P`). The formatter refuses such a declaration as unsupported (FMT-UNSUP-017, FMT-UNSUP-024), so the diagnostic is reported and no code fix is offered (SHARED-FIX-010). A comment in a gap whose two tokens stand on one line does not make the head wrapped.
- **Behind the attribute lists.** The attribute lists of the declaration, and the line breaks behind them, are not part of the head.

Why: The head of a member is read as one line, and the formatter puts it on one: it joins every line break of a head that holds no comment, directive, or disabled text, also inside a tuple type (FMT-BREAK-100), a function-pointer type, and the brackets of an array type (FMT-BREAK-102). So no line break of a head is one the formatter keeps (SHARED-DIAG-010), and a rule need not ask which requirement joins it. A rule that stayed silent because the head is wrapped would keep silent about the line break it should report. A comment or a directive in the gap does not make the line break wanted: the author moves it first, as for a comment on one line in the same place. The maintainer decided that the line break is reported, the gap between `this` and the `[` included, and that a comment there does not silence the rule.

Example — RH5408, RH5401, and RH5419:

```csharp
using System.Collections.Generic;

unsafe class C
{
    {|RH5408:public
        int A { get; set; }|}

    {|RH5408:public int
        B { get; set; }|}

    {|RH5408:(int X,
     int Y) D { get; set; }|}

    {|RH5408:int[
        ] E { get; set; }|}

    {|RH5408:delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> F { get; set; }|}

    {|RH5401:List<int
        > G => null;|}

    {|RH5401:delegate*
        <int, void> H => null;|}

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

    {|RH5408:int[ // c
        ] D { get; set; }|}

    {|RH5408:int /* a
        b */ E { get; set; }|}

    {|RH5401:int // c
        F => 1;|}

    {|RH5419:int // c
        this[int i] => i;|}
}
```

Example — a head on one line below an attribute list:

```csharp
using System;

class C
{
    [Obsolete]
    int A => 1;

    [Obsolete]

    // c
    int B { get; set; }
}
```

is not reported.

### SHARED-JOIN-004 — An indexer's parameter list is checked where the indexer has no expression body

A rule that uses this requirement MUST check the bracketed parameter list of an indexer declaration that has no expression body, whatever its container, modifiers, and accessors are. Everything the rule's spec states about a parameter list in parentheses, the cases it does not report and the cases in which it withholds its fix included, holds for that list, with the `[` in the place of the opening parenthesis, the `]` in the place of the closing one, and `this` as the token in front of the list; SHARED-JOIN-005 states where the fix's layout differs. The rule MUST NOT report anything in the parameter list of an indexer that has an expression body (`this[…] => …`). An accessor with an expression body (`get => 1;`) is not an expression body of the indexer.

A list with one parameter per line, every comma at the end of its line, and both brackets on the lines of the parameters next to them is therefore not reported, as the same list of a method is not. The formatter joins it (FMT-BREAK-058) and may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). A list that the formatter keeps on several lines, because it holds a comment, a directive, or disabled text, or because a parameter spans lines, is reported like any other list: the formatter still moves its commas and brackets as it does for a method.

Why: The parameter list of an indexer is a parameter list like a method's, so the same mistake gets the same diagnostic. An indexer with an expression body is the exception because RH5419 already reports the whole indexer when its parameter list spans several lines or a line break stands in front of the `[` (RH5419-001); a second diagnostic would report one mistake twice.

Example — RH5105, RH5106, RH5107, RH5108, and RH5109:

```csharp
interface I
{
    int this[int a
             {|RH5107:,|} int b] { get; set; }

    int this[long a, long b
        {|RH5106:]|} { get; set; }

    int this
        {|RH5105:[|}short a, short b] { get; set; }

    int this[
        {|RH5108:byte|} a, byte b] { get; set; }

    int this{|RH5109:[|}uint a, uint b,
             uint c] { get; set; }
}
```

Example — an indexer whose accessor has an expression body has none itself:

```csharp
class C
{
    int this[int a
             {|RH5107:,|} int b]
    {
        get => a + b;
    }
}
```

Example — one parameter per line, and indexers with an expression body:

```csharp
interface I
{
    int this[int a,
             int b] { get; set; }
}

class C
{
    int this[int a
             , int b] => a;

    int this[long a, long b
        ] => 0;

    int this
        [short a, short b] => 0;

    int this[
        byte a, byte b] => 0;

    int this[uint a, uint b,
             uint c] => 0;
}
```

is not reported by any of the five rules; RH5419 reports every indexer of `C`.

### SHARED-JOIN-005 — The fix puts an indexer's parameter list on one line where the formatter does

Where a rule that uses SHARED-JOIN-004 offers its fix for the parameter list of an indexer, the fix MUST lay out the list as the rule's spec states for a parameter list in parentheses, around its parameters (SHARED-FIX-013), with one difference: when no parameter spans several lines once the fix has made every join inside the parameters, the fix MUST put the whole list on one line, as FMT-BREAK-058 joins it, also where two parameters start on different lines, and the blank lines between them go with the line breaks. When a parameter still spans several lines, the list gets one parameter per line, every comma at the end of its line and the `]` on the line on which the last parameter ends, as a list in parentheses does.

Why: The formatter owns the layout of the list and gives an indexer's parameter list one line (FMT-BREAK-058). A fix that wrote one parameter per line, as for a method, would write a layout that formatting the result changes.

Example — RH5107 on the first, the second, and the last indexer, RH5106 on the third:

```csharp
interface I
{
    int this[int a
             {|RH5107:,|} int b,

             int c] { get; set; }

    int this[long
                 a
             {|RH5107:,|} long b] { get; set; }

    int this[short a,
             short b
        {|RH5106:]|} { get; set; }

    int this[byte a
             {|RH5107:,|} int b = 1 +
                       2] { get; set; }
}
```

```csharp
interface I
{
    int this[int a, int b, int c] { get; set; }

    int this[long a, long b] { get; set; }

    int this[short a, short b] { get; set; }

    int this[byte a,
             int b = 1 +
                     2] { get; set; }
}
```

Example — a comment in the list, and a parameter that spans lines from the line of an opening bracket that starts a line (RH5105-005):

```csharp
interface I
{
    int this[int a
             {|RH5107:,|} int b, // second
             int c] { get; set; }

    int this[long a, // first
             long b
        {|RH5106:]|} { get; set; }

    int this
        {|RH5105:[|}short a, /* second */ short b] { get; set; }

    int this[
        {|RH5108:byte|} a, /* second */ byte b] { get; set; }

    int this{|RH5109:[|}uint a, uint b, // second
             uint c] { get; set; }

    int this
        {|RH5105:[|}int a = 1 +
                 2] { get; set; }
}
```

is reported, and no code fix is offered.
