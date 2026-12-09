Role: spec author
Commit: f01d701
Verdict: shape question

No spec diff and no change doc are written yet. Whether a spec changes at all, and for which comments, depends on the output question below. If the run changes nothing, no spec is touched.

## Facts established

- **The issue's premise is partly wrong.** Its "today's output" does not match `main`. `scripts/format.sh` on the issue's input at 09320fb/f01d701 also expands the `///` comment to multi-line form and puts one parameter per line. The lead's intake check shows the output. The blank line behind `[A]` is real.
- **A spec already decides the blank line.** The issue says no spec requirement decides it. FMT-BLANK-011 does: "A comment behind a comma, an operator, or any other token that opens nothing gets the blank line, also inside a parenthesized or bracketed list". That covers ordinary and documentation comments alike. The `]` of `[A]` opens nothing. FMT-BLANK-012 gives the same blank line to a documentation comment that FMT-DOC-001 moved off code, which is the issue's input. So the issue asks for a behavior change of FMT-BLANK-011/012, not a gap fill.
- **An earlier accepted decision touches the case but does not name it.** Change doc `sdd/changes/2026-11/first-comment-behind-opening-token.md` is Accepted, with the maintainer's answer from 2026-11-16. Its *What* says: "A comment behind a comma, an operator, or any other token that opens nothing keeps its blank line, inside a list as anywhere else." The maintainer's recorded answer and its *Unchanged* list name only "a comma or an operator". The answer's reason, that the opening token already provides the boundary, does not reach a `]` inside one parameter. So I judge that the answered pattern does not settle this case. The lead decides that (`maintainer.md`, answered pattern).
- **The analyzers mirror the formatter.** On the issue's proposed output (comment directly under `[A]`, no blank line), `scripts/apply-fix.sh --diagnostics-only` reports:
  - RH8303 at the `///` line of the documentation-comment variant;
  - RH5020 at the `// x` line of the ordinary-comment variant.

  Any change therefore also changes RH8303, and for ordinary comments RH5020 too, because of SHARED-DIAG-010 and the "mirrors RH5020 and RH8303" in FMT-BLANK-011.
- **The input class is rare** under `sdd/policy.md` (*Special cases do not grow the source*). RH5035 reports every comment inside a parameter list (verified on every variant below). RH5046 reports one inside a type parameter list. The compiler warns CS1587 for a `///` comment there.
- **Existing tests pin today's output** for the sibling gap between an attribute list and the parameter's type. In `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParameterAttributeJoinInsideListTests.cs`, three tests tagged FMT-BREAK-062 expect `void M([A]⏎⏎       /* c */` or `/** c */` (the blank line):
  - `BlockCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine`
  - `DelimitedDocumentationCommentInTheGapKeepsOneParameterPerLine`
  - `DelimitedDocumentationCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine`
- **Sibling constructs behave the same today** (`scripts/format.sh` on `main`). There is one blank line in front of a comment on its own line in each of these places:
  - behind a parameter's `]`, ordinary `//` or `///` or `/** */`, before another attribute list or before the type;
  - behind a type parameter's `]`;
  - behind a lambda parameter's `]`;
  - between a parameter's type and its name;
  - behind a comma;
  - between a member's attribute lists.

  A comment behind a modifier (`ref⏎// x⏎int p`) is refused as unsupported (FMT-UNSUP-017). A trailing comment on `[A]`'s line (`[A] // x`) keeps its line and gets no blank line.

## Changed requirements

_None yet._ This waits on the answer to the shape question.

## Examples for the tests

_None yet._

## Examples checked

All of these were run through `scripts/format.sh` on `main` (f01d701) in fixture directories under `/tmp/sa1`.

- Question inputs 1–3. Today's output is what *Before* shows: the issue's input, the ordinary comment, and the type-parameter comment.
- Neighbours 4 (behind a comma) and 5 (member attribute lists). Their outputs are as shown.
- The *After* blocks of options B and C. `scripts/format.sh` turns each one back into today's output, adding back exactly the one blank line. So each *After* differs from today only by that blank line.
- `scripts/compile-fixture.sh /tmp/sa1/q`: input 4 compiles. Every other input and *After* block parses only. The errors left are CS0246 for the undeclared attributes `A`/`B` (`AAttribute`, `BAttribute`).
- `scripts/apply-fix.sh --diagnostics-only` for RH5020, RH8303, RH5035, and RH5046 on these files gives the diagnostics quoted under *Facts established*.
- Idempotency: formatting the issue's output a second time changes nothing.

## Output questions

**1 · Formatter — a comment on its own line between a parameter's attribute lists**

Input 1 (the issue's case, a documentation comment):
```csharp
class C
{
    void M([A] /// <summary>x</summary>
        [B] int p, int q) { }
}
```

Input 2 (an ordinary comment, same position):
```csharp
class C
{
    void M([A]
        // x
        [B] int p, int q) { }
}
```

Input 3 (a type parameter):
```csharp
class C
{
    void M<[A]
        // x
        [B] T>() { }
}
```

Before (`main`), input 1:
```csharp
class C
{
    void M([A]

           /// <summary>
           /// x
           /// </summary>
           [B] int p,
           int q)
    {
    }
}
```

Before (`main`), input 2:
```csharp
class C
{
    void M([A]

           // x
           [B] int p,
           int q)
    {
    }
}
```

Before (`main`), input 3:
```csharp
class C
{
    void M<[A]

           // x
           [B] T>()
    {
    }
}
```

After, A (recommended): no change. All three outputs stay as *Before*. RH5020 and RH8303 keep reporting such a comment when it has no blank line above it.

After, B (only a documentation comment behind the `]` of an attribute list on a parameter or type parameter, whether another attribute list or the type follows): input 1 loses the blank line. Inputs 2 and 3 stay as *Before*. RH8303 stops reporting the documentation comment without a blank line there.
```csharp
class C
{
    void M([A]
           /// <summary>
           /// x
           /// </summary>
           [B] int p,
           int q)
    {
    }
}
```

After, C (every comment behind the `]` of an attribute list on a parameter or type parameter, whether another attribute list or the type follows): all three lose the blank line. RH5020 and RH8303 stop reporting such a comment without a blank line.
```csharp
class C
{
    void M([A]
           /// <summary>
           /// x
           /// </summary>
           [B] int p,
           int q)
    {
    }
}
```
```csharp
class C
{
    void M([A]
           // x
           [B] int p,
           int q)
    {
    }
}
```
```csharp
class C
{
    void M<[A]
           // x
           [B] T>()
    {
    }
}
```

Both sides of the boundary. Under A, B, and C alike, these keep their blank line:

A comment behind a comma:
```csharp
class C
{
    void M(int p, /// <summary>x</summary>
        int q) { }
}
```
```csharp
class C
{
    void M(int p,

           /// <summary>
           /// x
           /// </summary>
           int q)
    {
    }
}
```

A comment between a member's attribute lists:
```csharp
class C
{
    [A]
    // x
    [B]
    void M() { }
}
```
```csharp
class C
{
    [A]

    // x
    [B]
    void M()
    {
    }
}
```

The comment between a parameter's type and its name (`int⏎// x⏎p`) also keeps its blank line under every option. The lists in B and C are complete: they name every case that changes. A lambda's parameter counts as a parameter.

Why A: a comment there is already reported by RH5035 or RH5046, and a documentation comment there also by the compiler. Today's blank line follows the one rule the maintainer confirmed on 2026-11-16 for every token that opens nothing. Exempting the gap behind `]` would make the formatter, RH5020, and RH8303 treat one closing token differently, only for code the user is asked to remove.

Context for the lead, not for the question:
- FMT-BLANK-011 is unchanged and demands option A. Since thoenissen/Reihitsu#1554 is `agent-filed`, the lead may drop its goal without asking, because no visible output is then in question (`squad/README.md`, *Issues are hypotheses*). The goal also contradicts the *What* of the accepted change doc `first-comment-behind-opening-token.md`, which is escalation 4's "ask whether to close".
- If B or C is chosen, the change doc changes FMT-BLANK-011 and FMT-BLANK-012 (B only for documentation comments), RH8303-002 (B and C), and RH5020-002 (C only). It also lists the three FMT-BREAK-062 tests above as changed expectations for `/* c */` (C) and `/** c */` (B and C).

## Internal choices

- Declaring the shape unsupported is not offered as an option. No special case in any phase exists for a comment behind a parameter's attribute list, so declaring it would delete nothing. Under `sdd/policy.md`, a shape that deletes nothing is not declared.
- The question's boundary in C is "behind the `]` of an attribute list on a parameter or type parameter", the issue's own gap generalised by its syntax. The alternative was "between any two parts of one parameter", which adds the gap between type and name. I recommend the narrower boundary because the wider one needs a second rule for a gap the issue does not name. If C is chosen and the maintainer wants the wider one, it is a new rule and needs confirming.

## Follow-up candidates

_None._

My prompt carried no intended fix or verdict, so nothing was ignored.
