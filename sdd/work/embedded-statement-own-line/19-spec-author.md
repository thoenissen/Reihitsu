Role: spec author
Commit: 315ff9ab
Verdict: text written

Repair round 2: records the maintainer's answer to batch 6 (option A). The output was built already; no code changed. The prompt carried no intended fix, cause, or hoped-for verdict.

## Changed requirements
RH5120-009 — A statement keeps its code only where its later lines are written from it — clarified: the reason names the maintainer's decision, and a new example shows the case on both sides. The normative sentences are unchanged.

Change doc `sdd/changes/2026-12/embedded-statement-own-line.md`: item 3 of *Visible output changes*, *A body that cannot keep its lines is laid out like formatted code*, and *Alternatives considered*.

## Examples for the tests
RH5120-009, the example "a line that fits both readings", has no covering test. Only its second statement (`do N(c+1,`) is covered, by `GetFixAllScenario` in `RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLineColumnTests`.

Input:

```csharp
class C
{
    void M(bool a, int c)
    {
        do {|RH5120:Push(c+1,
                c);|} while (a);
        do {|RH5120:N(c+1,
             c);|} while (a);
        while (a) {|RH5120:Push(c+1,
                       c);|}
    }

    void N(int x, int y)
    {
    }

    void Push(int x, int y)
    {
    }
}
```

Output:

```csharp
class C
{
    void M(bool a, int c)
    {
        do
            Push(c + 1,
                 c);
        while (a);
        do
            N(c+1,
              c);
        while (a);
        while (a)
            Push(c+1,
                 c);
    }

    void N(int x, int y)
    {
    }

    void Push(int x, int y)
    {
    }
}
```

## Examples checked
RH5120-009, the new example, and the change doc's snippets, which are its statements: `scripts/apply-fix.sh RH5120` gives the output shown, with LF and CRLF, and reports nothing on it; `scripts/compile-fixture.sh` compiles input and output.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
