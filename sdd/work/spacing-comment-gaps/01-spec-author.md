Role: spec author
Commit: ac1b42d
Verdict: shape question

No spec, change doc, or rule page is written yet; the answer to the question below decides which specs change and how the shared requirement reads.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- The question's input: `scripts/compile-fixture.sh` reports that it compiles; `scripts/apply-fix.sh --diagnostics-only`, run for RH6001, RH6002, RH6005, RH6006, RH6008 to RH6012, RH6015, RH6016, RH6021, RH6023, and RH6024, gives exactly the marks shown under *Before*.
- Formatter results below: `scripts/format.sh --force` on scratch copies, one construct per file.

## Output questions

### 1 · Spacing rules (RH6###) · whitespace, or missing whitespace, next to a comment — which rules stop reporting it?

This is the shape question. The recorded decisions (thoenissen/Reihitsu#1078, and round 5c on thoenissen/Reihitsu#1108) say that a gap that touches a comment is not a spacing rule's concern, in either direction. Two points keep that from giving one output:

- **Six rules of the same kind are named nowhere:** RH6001, RH6002, RH6005, RH6008, RH6009, RH6010. Each reports a gap next to a comment today, and their specs show it as intended (RH6001-001, RH6002-004, RH6005-001, RH6008-001, RH6009-001, RH6010-001).
- **The reason the issue gives holds only in part.** It says the formatter keeps the whitespace. The formatter keeps it between a token and a comment behind that token (`( /* c */`), and on a continuation line. Between a comment and the token behind it, the formatter writes the spacing itself: `x[0 /* c */ ]` becomes `x[0 /* c */]`, and `s /* c */ . Length` becomes `s /* c */.Length`. The same holds for `]` of an attribute, `>`, `<` of a type parameter list, `,`, `{`, `}`, and the `(` behind `if`.

Input:

```csharp
class B
{
}

class C :/* c */ B
{
    int P/* c */{ get; set;/* c */}

    void M(int a, int b)
    {
        if/* c */(a > b)
        {
        }

        M( /* c */ a, b);
        M(a /* c */ , b);
        M(a,/* c */b);
    }

    int N(int[] arr, string s)
    {
        return arr[0 /* c */ ] + s /* c */ .Length;
    }

    public static C operator/* c */-(C a, C b) => a;
}

class D:/* c */ B
{
    void M(int a)
    {
        M(  
            // c
            a);
        M( a);
    }
}
```

Before (`main`):

```csharp
class B
{
}

class C {|RH6021::|}/* c */ B
{
    int P/* c */{|RH6009:{|} get; set;/* c */{|RH6010:}|}

    void M(int a, int b)
    {
        {|RH6001:if|}/* c */(a > b)
        {
        }

        M({|RH6006: |}/* c */ a, b);
        M(a /* c */ {|RH6002:,|} b);
        M(a{|RH6002:,|}/* c */b);
    }

    int N(int[] arr, string s)
    {
        return arr[0 /* c */{|RH6008: |}] + s /* c */ {|RH6016:.|}Length;
    }

    public static C {|RH6005:operator|}/* c */-(C a, C b) => a;
}

class D{|RH6021::|}/* c */ B
{
    void M(int a)
    {
        M({|RH6006:  |}
            // c
            a);
        M({|RH6006: |}a);
    }
}
```

`class D` is the other side of the boundary and is the same under every option: its colon has no space in front of it, where no comment stands; the whitespace behind the first `M(` ends its line, so a line break separates it from the comment; and the last `M( a)` has no comment. All three stay reported. One fix is new: today no fix is offered on the colon of `class D`; it then gives `class D :/* c */ B`.

After, A (recommended) — every spacing rule stops; the list is complete (RH6001 to RH6024; RH6023 and RH6024 behave so today, and RH6004 has no such case). In `class C`, nothing is reported:

```csharp
class C :/* c */ B
{
    int P/* c */{ get; set;/* c */}

    void M(int a, int b)
    {
        if/* c */(a > b)
        {
        }

        M( /* c */ a, b);
        M(a /* c */ , b);
        M(a,/* c */b);
    }

    int N(int[] arr, string s)
    {
        return arr[0 /* c */ ] + s /* c */ .Length;
    }

    public static C operator/* c */-(C a, C b) => a;
}
```

After, B — only the rules the issue and its comments name stop; the list is complete (RH6003, RH6006, RH6007, RH6011 to RH6022):

```csharp
class C :/* c */ B
{
    int P/* c */{|RH6009:{|} get; set;/* c */{|RH6010:}|}

    void M(int a, int b)
    {
        {|RH6001:if|}/* c */(a > b)
        {
        }

        M( /* c */ a, b);
        M(a /* c */ {|RH6002:,|} b);
        M(a{|RH6002:,|}/* c */b);
    }

    int N(int[] arr, string s)
    {
        return arr[0 /* c */{|RH6008: |}] + s /* c */ .Length;
    }

    public static C {|RH6005:operator|}/* c */-(C a, C b) => a;
}
```

After, C — every spacing rule stops, but only where the formatter leaves the gap as written, or refuses the file; each construct is taken on its own:

```csharp
class C :/* c */ B
{
    int P/* c */{ get; set;/* c */{|RH6010:}|}

    void M(int a, int b)
    {
        {|RH6001:if|}/* c */(a > b)
        {
        }

        M( /* c */ a, b);
        M(a /* c */ {|RH6002:,|} b);
        M(a{|RH6002:,|}/* c */b);
    }

    int N(int[] arr, string s)
    {
        return arr[0 /* c */{|RH6008: |}] + s /* c */ {|RH6016:.|}Length;
    }

    public static C operator/* c */-(C a, C b) => a;
}
```

Why A: it is the one rule the earlier decisions state, "a gap that touches a comment is no spacing rule's concern", applied to every rule alike, and the planned rule that a comment does not touch code (thoenissen/Reihitsu#1160) then reports a missing space next to a comment once.

What A costs: RH6001, RH6002, RH6005, RH6009, and RH6010 offer a working fix next to a comment today, and that fix goes with the diagnostic. Until thoenissen/Reihitsu#1160 is built, no rule reports a missing space there. The formatter still writes the spacing wherever it does today.

Requirement IDs (for the lead, not for the question). Under every option: RH6003-001/-004, RH6006-001/-003, RH6007-001/-003, RH6011-001/-004, RH6012-001/-004, RH6013-001/-003, RH6014-001, RH6015-001, RH6016-001/-002/-005, RH6017-001, RH6018-001/-004, RH6019-001/-004, RH6020-001/-004, RH6021-001/-005, RH6022-001/-003, SHARED-WS-002, SHARED-GAP-001. A and C also: RH6001-001/-004, RH6002-002/-004/-006, RH6005-001/-004, RH6008-001/-003, RH6009-001/-004, RH6010-001/-004. No formatter requirement changes under any option.

## Internal choices

- **Cause of "touches a comment":** the gap on the checked side has a comment directly at the run of spaces and tabs, or directly at the token when there is none, with no line break and no directive in between. The alternative, any comment anywhere in the token gap, would also silence trailing whitespace behind `(` with a comment on the next line, which the formatter deletes; the issue asks that whitespace without an adjacent comment stays reported.
- **Comment kinds:** `/* */`, `//`, and a `/** */` or `///` written inside code count alike. The alternative, leaving documentation comments reported, has no reason in the decision.
- **Two-sided rules decide each side on its own** (RH6002, RH6016, RH6021), as SHARED-OPSPACE-001 already does for RH6023 and RH6024. This makes the fix available for `class D` above and for `s . /* c */ Length`, where none is offered today; the change doc will list both.
- **One shared requirement**, referenced by each rule, instead of the same sentence in every spec. SHARED-WS-002 and SHARED-GAP-001 stay for a comment on another line of the gap and for directives.

## Follow-up candidates

_None._

For the full draft: RH6002 reports `N(a,  /* c */ b)` today and its fix collapses the two spaces in front of the comment, although RH6002-004 says only the whitespace between the comment and the next token is checked. The formatter makes the same change (run). A stops reporting it; under B and C it stays reported, and the difference between code and spec has to be settled in the run.

Agent-written issue comments were read as proposals, as `sdd/policy.md` states; the maintainer decisions were read from thoenissen/Reihitsu#1042, #1045, #1046, #1049, #1050, #1108, and #1160, whose decision comments are also agent-recorded.
