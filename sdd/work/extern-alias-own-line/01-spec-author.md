Role: spec author
Commit: 69c2b157f4d37bfebf10655f518e466c38e017fe
Verdict: shape question

No spec diff and no change doc is written yet. The three questions below decide what the rule's first requirement covers.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Inputs of questions 1 to 3 and the fix results shown: `scripts/compile-fixture.sh` gives only CS0430 ("The extern alias 'X' was not specified in a /reference option"), because no reference defines the alias. They parse; no other error is reported.
- The new rule does not exist, so its fix results were checked on the sibling: the same shapes with using directives through `scripts/apply-fix.sh RH5114` (LF and CRLF). Behind `namespace N;`, the fix writes the line break and no blank line. In `namespace N { using System; using System.IO;`, only the second directive is reported, and the fix puts it at column 0, the indentation of the line that starts with `namespace` (SHARED-USING-010). With `/* a */` between the directives, the diagnostic is reported without a fix. With a line break inside that comment, nothing is reported. A class behind a directive on its line is not reported.
- Today's rules on the extern alias shapes, `scripts/apply-fix.sh --diagnostics-only`: RH5023, RH5103, RH5114, RH5204, RH5404, and RH5502 report none of them; RH5104 reports the comment in question 2.
- `scripts/apply-fix.sh RH5204` on option A's result for the third input of question 1: the line at column 0 is reported and indented to four spaces, for extern alias and using directives alike.
- The results of options B and C in question 1 and of option B in question 3 are proposals; no existing rule writes them, so only their parsing was checked.
- `scripts/format.sh`: splits every line of questions 1 to 3, also behind the opening brace and in front of the class. It refuses the comment that spans lines (question 2, second input) as unsupported syntax.

## Output questions

The rule ID RH5119 (the next free one) and the title are proposals; the title is confirmed with the full draft. All three questions are shape questions, for one batch. The labels A and B of questions 1 and 2 are the issue's.

**1 · RH5119 (new rule) · Extern alias directives must be placed on separate lines — what is reported, and behind an opening brace**

Input:
```csharp
extern alias X; extern alias Y;

class C
{
}
```
```csharp
namespace N; extern alias X;

class C
{
}
```
```csharp
namespace N { extern alias X; extern alias Y;

    class C
    {
    }
}
```

Before (`main`): nothing is reported.

After, A, B, and C alike, for the first two inputs: `extern alias Y;` in the first and `extern alias X;` in the second are reported. The fix gives, without a blank line behind `namespace N;`:
```csharp
extern alias X;
extern alias Y;

class C
{
}
```
```csharp
namespace N;
extern alias X;

class C
{
}
```

After, A (recommended), for the third input: only the second directive is reported; the one behind the brace is not.
```csharp
namespace N { extern alias X; {|RH5119:extern alias Y;|}

    class C
    {
    }
}
```
The fix gives, with the indentation of the line it splits, as the RH5114 fix does for using directives; RH5204 (indentation) then reports the moved line, and its fix indents it by four spaces:
```csharp
namespace N { extern alias X;
extern alias Y;

    class C
    {
    }
}
```

After, B, for the third input: both directives are reported.
```csharp
namespace N { {|RH5119:extern alias X;|} {|RH5119:extern alias Y;|}

    class C
    {
    }
}
```
Fixing both gives:
```csharp
namespace N {
    extern alias X;
    extern alias Y;

    class C
    {
    }
}
```

After, C: as B, and RH5114 (Using directives must be placed on separate lines) also reports a using directive behind the brace, which it does not report today:
```csharp
namespace N { {|RH5114:using System;|}

    class C
    {
    }
}
```

Why A: the rule draws the same boundary as RH5114 does for a using directive in the same place. The other precedent points to B: the attribute rules, such as RH5505, report a list behind a namespace's opening brace since the last change to them.

**2 · RH5119 (new rule) · Extern alias directives must be placed on separate lines — a comment on the line**

Input:
```csharp
extern alias X; /* a */ extern alias Y;

class C
{
}
```
```csharp
extern alias X; /* a
 */ extern alias Y;

class C
{
}
```

Before (`main`): not reported by a line rule; RH5104 (Comments must be on their own line) reports both comments.

After, A (recommended): the first is reported, and no fix is offered until the comment is moved. The second is not reported, because its directives stand on different lines.
```csharp
extern alias X; /* a */ {|RH5119:extern alias Y;|}
```

After, B: neither is reported.

Why A: RH5114 treats both comments between two using directives this way, and the user sees both problems at once.

**3 · RH5119 (new rule) · Extern alias directives must be placed on separate lines — code behind the directive**

Input:
```csharp
extern alias X; class C
{
}
```

Before (`main`): not reported.

After, A (recommended): not reported. The rule compares a directive only with the code in front of it.

After, B: the directive is reported.
```csharp
{|RH5119:extern alias X;|} class C
{
}
```
The fix gives:
```csharp
extern alias X;
class C
{
}
```

Under both options, a using directive behind an extern alias directive stays with RH5114, and an `assembly:` or `module:` list with RH5501 and RH5503, so no line is reported twice.

Why A: `using System; class C` is not reported either; the element that has to move is the class, which is another construct than the one the rule names.

### Facts for the lead

- Question 1, requirements touched: RH5114-001 and SHARED-USING-010 (A), FMT-BREAK-064 and FMT-BREAK-002 (what the formatter does). Two recorded maintainer answers point in different directions: RH5114 stays silent behind the brace (`sdd/changes/2026-12/header-element-diagnostics.md`, question 1), and the attribute rules report a list there (`sdd/changes/2026-12/attribute-list-in-front.md`, *A list behind a namespace's brace and a top-level statement is reported*). Neither answer names an extern alias directive, so neither resolves the question. C changes RH5114, which the issue does not ask for.
- Question 2, requirements touched: SHARED-FIX-017 withholds the fix in A. `sdd/changes/2026-12/header-element-diagnostics.md`, question 3, answers the same case for using directives and attribute lists; the issue names it as an output question for this rule, so it is asked.
- Question 3 is not in the issue. It is the other side of the rule's boundary: the title can be read as covering both sides of the directive.
- No option moves a comment, a directive, or a literal, so no question about withholding an unsafe fix is needed.

## Internal choices

- The rule gets its own ID and is not a widening of RH5114, as P11 (`sdd/README.md`) states. Alternative: widen RH5114, which its recorded decision *An extern alias directive is not reported* rejects.

## Follow-up candidates

_None._
