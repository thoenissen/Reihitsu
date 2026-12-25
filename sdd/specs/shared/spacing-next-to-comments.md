# Shared — Spacing next to comments

| | |
|---|---|
| ID prefix | SHARED-SPACING |
| Status | Active |
| Code owners | `AdjacentTokenSpacingUtilities`, `SameLinePrecedingWhitespaceAnalysis` |
| Uses | RH5104-002, SHARED-FIX-017, SHARED-OPSPACE-001 |

This spec covers the spacing rules that check the whitespace directly next to a token — whitespace that must not be there, a missing space, or both — where a comment stands next to that token on its line: what such a rule does not report, and what it still reports and fixes on the token's other side. Each rule that uses this spec states which tokens and which sides it checks; it names the requirements of this spec it follows.

In the examples, `·` marks a space at the end of a line.

## Non-goals

- The operators of RH6023 and RH6024 — SHARED-OPSPACE-001 leaves a gap that holds a comment alone.
- A comment or a directive on another line of the gap, which does not touch the checked whitespace — SHARED-WS-002 and SHARED-GAP-001 decide when it withholds a fix.
- Whether a comment stands too close to the code next to it. That is a question about the comment, which RH6025 answers and no rule that uses this spec does.
- The indentation in front of a directive — RH6004. No comment can stand on the line in front of a directive.
- What the formatter writes next to a comment — FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-042, and FMT-SPACE-046.

## Requirements

### SHARED-SPACING-001 — A side whose whitespace touches a comment is not reported

An analyzer that uses this requirement MUST NOT report a side of its token when the run of whitespace that stands directly next to the token on that side, on the token's line, ends at a comment: neither the whitespace on either side of the comment, nor a space missing between the token, the comment, and the token behind the comment. When the run ends at a token or at a line break, no comment touches it, and the analyzer MUST decide the side as its spec states.

The run is empty when no whitespace stands directly next to the token. Every character the compiler reads as whitespace belongs to the run, such as a form feed, also where the rule reports spaces and tabs only.

The kind of the comment decides nothing: a `//`, `/* */`, `///`, and `/** */` comment count alike, whether or not the compiler parses documentation comments. A preprocessor directive and disabled text are no comments; a line break always separates them from the run.

Why: A spacing rule is about the whitespace between code, and a comment counts like whitespace there. How a comment is set off from the code next to it is a different question, which is not about the token the rule checks. Whitespace that touches no comment is a question about that token alone and stays reported, also when a comment stands on the next line or behind the next token. This holds for both directions, whitespace that must not be there and a space that is missing.

Example:

```csharp
class B
{
}

class C :/* c */ B
{
    int P/* c */{ get; set;/* c */}

    public static C operator/* c */-(C a, C b) => a;

    void M(int[] arr, string s, int a)
    {
        if/* c */(a > 0)
        {
        }

        M( /* c */ arr, s, a);
        M( // c
            arr, s, a);
        M(/* c */ arr /* c */, s, /* c */ a);
        M(arr /* c */ , s,/* c */a);
        M(arr, s, arr[0 /** c */ ]) /* c */ ;
        _ = s /* c */ . /* c */ Length;
        a /* c */ ++;
    }
}
```

is not reported by any rule that uses this spec. The other side of the boundary, where no comment touches the whitespace:

```csharp
class C
{
    void M(int a)
    {
        M({|RH6006: |}a);
        M({|RH6006:··|}
            // c
            a);
        M({|RH6006: |}a /* c */);
    }
}
```

### SHARED-SPACING-002 — The other side of the token is decided on its own

An analyzer that uses this requirement checks both sides of its token and MUST decide each side on its own: when SHARED-SPACING-001 leaves one side unreported, it MUST still report the token when the other side is wrong. The code fix MUST be offered for that token as if the comment were not there, MUST correct the side that is wrong, and MUST NOT change the side with the comment.

Why: The side without the comment asks the same question as in code without comments, and correcting it touches neither the comment nor the whitespace next to it. SHARED-OPSPACE-001 decides the two sides of an operator the same way.

Example — RH6002 and RH6016, in an interpolated string that spans lines, where RH5104 does not report a comment (RH5104-002):

```csharp
class C
{
    static int N(int a, int b) => a;

    string M(string s, int a, int b) => $"""
        {N(a {|RH6002:,|}/* c */b)}
        {N(a /* c */ {|RH6002:,|}b)}
        {s {|RH6016:.|} /* c */ Length}
        """;
}
```

```csharp
class C
{
    static int N(int a, int b) => a;

    string M(string s, int a, int b) => $"""
        {N(a,/* c */b)}
        {N(a /* c */ , b)}
        {s. /* c */ Length}
        """;
}
```

Outside such a string, the comments share the lines the fixes change:

```csharp
class B
{
}

class C{|RH6021::|}/* c */ B
{
    int M(string s, int a)
    {
        M(s {|RH6002:,|}/* c */a);
        M(s /* c */ {|RH6002:,|}a);
        return s {|RH6016:.|} /* c */ Length;
    }
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).
