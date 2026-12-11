Role: spec author
Commit: b1ab45ab3efde34ffb4ee6785f10490b06e544af
Verdict: shape question

No spec, change doc, or ledger line is written yet: the question below decides how far the changed requirement reaches (one case or a principle), and each answer gives different visible output for code-fix results that a caller reaches today. The full draft follows on the answer.

## Changed requirements

_None yet._ Candidates once the question is answered: FMT-PIPE-017 (how the lines placed by the depth are laid out for a `FormatNodeInDocumentAsync` target that does not start its line), FMT-PIPE-010 / FMT-PIPE-018 (only under option B, which writes a line break in front of the target), the FMT-PIPE-023 example of the `else if` target (column 13 today), and RH5403-003 examples if the answer changes the RH5403 result.

## Examples for the tests

_None yet._

## Examples checked

- Today's output, all four cases of the question: `scripts/apply-fix.sh RH5403 /tmp/sa1521/q/in` — 8 fixed (LF and CRLF), diffs as shown under *Before* below.
- Document-level formatting of the same inputs: `scripts/format.sh` on a copy (`/tmp/sa1521/q/doc`) — `else if` braces in column 8; `a++; if` → `if` on its own line behind a blank line, braces in column 8; `while (b) if (a)` stays on one line, braces in column 12; `L: if (a)` stays on one line, braces in column 8.
- Options A and B outputs: `scripts/compile-fixture.sh /tmp/sa1521/q/outA` (4 compiled), `/tmp/sa1521/q/outB` (1 compiled); inputs `/tmp/sa1521/q/in` (4 compiled). Options A and B are not built, so only compilation is checked; their brace columns are the ones document-level formatting gives (above).
- The issue's two examples, through a scratch harness that calls `FormatNodeInDocumentAsync` directly (`/tmp/sa1521/harness`, outside the repository): the body of `void M() { Foo(1, 2); }` gives `void M() {` with the body in column 17 and `}` in column 13; the `if` of the unbraced `else if (y) // note` gives braces in column 13 and keeps `// note`. Both reproduce as the issue states.

## Output questions

**1 · Code fix of RH5403 · Statement must not be on a single line — a statement that does not start its line**

The fix lays out the `if` (or other statement) that owns the reported block. When that statement shares its line with code in front of it, today the braces are put under the statement's first keyword; formatting the document puts them where the line's own statement level puts them, so a second format moves them.

Input (four cases, one per method):
```csharp
class C
{
    void M1(bool x, bool y)
    {
        if (x)
        {
            M1(x, y);
        }
        else if (y) { M1(y, x); }
    }

    void M2(int a)
    {
        a++; if (a > 0) { a--; }
    }

    void M3(bool a, bool b)
    {
        while (b) if (a) { M3(a, b); }
    }

    void M4(bool a)
    {
        L: if (a) { M4(a); }
        goto L;
    }
}
```

Before (`main`):
```csharp
class C
{
    void M1(bool x, bool y)
    {
        if (x)
        {
            M1(x, y);
        }
        else if (y)
             {
                 M1(y, x);
             }
    }

    void M2(int a)
    {
        a++; if (a > 0)
             {
                 a--;
             }
    }

    void M3(bool a, bool b)
    {
        while (b) if (a)
                  {
                      M3(a, b);
                  }
    }

    void M4(bool a)
    {
        L: if (a)
           {
               M4(a);
           }
        goto L;
    }
}
```

After, A (recommended) — the statement stays where it is; its braces and body get the columns formatting the document gives them:
```csharp
class C
{
    void M1(bool x, bool y)
    {
        if (x)
        {
            M1(x, y);
        }
        else if (y)
        {
            M1(y, x);
        }
    }

    void M2(int a)
    {
        a++; if (a > 0)
        {
            a--;
        }
    }

    void M3(bool a, bool b)
    {
        while (b) if (a)
            {
                M3(a, b);
            }
    }

    void M4(bool a)
    {
        L: if (a)
        {
            M4(a);
        }
        goto L;
    }
}
```

After, B — as A, and in addition a statement that formatting the document puts on a line of its own (only `M2` among these) is moved there, without the blank line formatting the document would add above it; `M1`, `M3`, `M4` as in A:
```csharp
    void M2(int a)
    {
        a++;
        if (a > 0)
        {
            a--;
        }
    }
```

After, C — unchanged: the output stays as *Before*, and the spec states it as intended.

Why A: the braces land where formatting the document puts them, so a later format of the file leaves them alone, while the fix still changes nothing in front of the statement it was asked about.

Both sides of the boundary (for the lead to show with the question): a statement that starts its own line, such as `        if (a) { M4(a); }` on a line of its own, gets braces under `if` in every option, as today; and lines that align to a token on the statement's first line rather than to its level — the braces of a lambda body under `(`, of an object or collection initializer under `new`, of a switch expression under its governing expression — keep that alignment in every option.

Inputs of this question are in `/tmp/sa1521/q/in` (one file per method), A in `/tmp/sa1521/q/outA`, B in `/tmp/sa1521/q/outB`.

## Internal choices

- Facts for the lead and the skeptic, found while preparing the question (no decision taken):
  - **The issue's first example has no caller I could find.** No code fix passes `FormatNodeInDocumentAsync` a block whose `{` does not start its line: the direct callers pass a member (RH5417, RH5404, the expression-body and get-only fixes, which first give a member a line of its own under SHARED-FIX-007 *Shared line*), a declaration (RH5110), a lambda (RH5205, RH3004), an object creation (RH5301), a switch expression (RH5206), a chain (`FluentChainCodeFixHelper`), an argument, parameter, or initializer construct (the `ConstructPartsCodeFixUtilities` fixes), or a statement (RH5403). RH5403 passes a block only when the reported block's parent is a block, and `scripts/apply-fix.sh RH5403` reports nothing for a bare nested `{ M(a); }` (fixtures `/tmp/sa1521/rh5403c`). So the "write back the line break in front of `{` and remove the trailing whitespace of the token before it" part of the issue is, as far as I found, reached by no caller (`sdd/policy.md`, *Supported inputs*); option B is the only reachable form of "a line break in front of the target", through RH5403 on a statement behind another statement. The skeptic owns the reachability check.
  - **The `else if` case is reached** through the RH5403 fix (above); the issue's own `else if` input is unbraced and no fix passes its `if` as written, but RH5403 does once the body is a one-line block.
  - **No dedicated `else if` input fact exists.** FMT-PIPE-024's table has no such fact and `RootConstruct` has no such flag; `// note` behind an `else if` condition is kept today by both node-in-document entry points (tests `ElseIfTargetKeepsTheLineCommentBehindItsCondition`, `ElseIfTargetWithContextKeepsTheLineCommentBehindItsCondition` in `ReihitsuFormatterDetachedRootTests`, under FMT-PIPE-023 and FMT-BREAK-036). The issue's goal "decide whether that fact can be retired" has nothing to act on.
  - **The context entry point already places lines by the context's depth**: the RH3208 example under FMT-PIPE-017 starts the block in column 8 behind `L:    int F(…)`, and `FormatNodeInDocumentWithContextAsync` with the `else` clause as context gives the `else if` braces in column 8 today. Under option A, I expect no FMT-PIPE-018 change for the context entry point; under option B, I recommend not extending the line break to the context entry point, whose RH5111 examples under FMT-PIPE-017 decide that a parameter or enum member behind a sibling keeps its line.
  - **Two specs disagree on the `else if` case.** RH5403-003 says the fix formats the statement "as the formatter formats it in place", which gives column 8; FMT-PIPE-017 (first-token offset) and the FMT-PIPE-023 example give column 13, which is what ships. Option A resolves it in favour of RH5403-003; option C would need RH5403-003 clarified.

## Follow-up candidates

_None._
