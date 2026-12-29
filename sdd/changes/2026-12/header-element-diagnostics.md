# RH5114, RH5501, and RH5503 report a header element behind another one on its line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5114-001, RH5114-002, RH5114-003, RH5501-001, RH5501-003, RH5503-001, RH5503-003, SHARED-ATTR-005, SHARED-ATTR-008 (changed); SHARED-ATTR-031, SHARED-ATTR-032 (added); clarified: SHARED-ATTR-029, SHARED-USING-010, FMT-USING-003 |
| Depends on | [Every extern alias, using directive, and file attribute list starts its own line](header-element-line-starts.md) |

## What

Two constructs that share a line with the directive in front of them are now reported:

- **A using directive.** RH5114 reports it behind an extern alias directive and behind the head of a file-scoped namespace, as it already does behind another using directive. The fix moves it onto its own line.
- **An assembly or module attribute list of the file.** RH5501 and RH5503 report it behind a using directive and behind an extern alias directive. Until now they compared the list only with the code behind it. The fix starts the list on its own line and, where code follows the list on that line, starts that code on the next line in the same application.

A comment between the directive and the element does not hide the diagnostic. The fix is then withheld, as it is for every comment on a line a fix changes (SHARED-FIX-017); RH5104 reports the comment, and once its fix has moved the comment, the other fix is offered.

RH5501 and RH5503 still report nothing for a list because of a comment, a directive, or disabled text behind it (SHARED-ATTR-005), but such trivia no longer hides that the list shares its line with the directive in front of it.

The fix of every rule that requires an attribute list on its own line is no longer offered where text the parser skipped because of a syntax error stands between the list and the code behind it on its line (SHARED-ATTR-008). Until now the fix deleted that text. The diagnostic is still reported.

The formatter's output does not change.

## Why

The formatter starts each of these elements on its own line (FMT-BREAK-064), and both are the constructs the rules name: a using directive on a shared line for RH5114, an assembly or module attribute list that is not on its own line for RH5501 and RH5503. The rules skipped only a form of them, which makes the silence the rules' own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The issues are thoenissen/Reihitsu#2252 and thoenissen/Reihitsu#2251.

The fix that deletes skipped text is a defect found on the way: a fix must not delete what the user wrote (SHARED-FIX-003), and the fix for a list that shares its line on both sides replaces the same gap.

## Visible output changes

A diagnostic is shown as the reported span. Every output before was checked on `main`, except that of change 6, which was checked with the other changes of this document in place; they leave how that gap is replaced as it was.

### 1. RH5114 reports a using directive behind an extern alias directive or a file-scoped namespace's head

```csharp
// input
extern alias X; using System;

class C
{
}
```

Before: not reported.

```csharp
// after: reported
extern alias X; {|RH5114:using System;|}

class C
{
}
```

```csharp
// after: the code fix
extern alias X;
using System;

class C
{
}
```

Behind a file-scoped namespace's head:

```csharp
// input
namespace N; using System; using System.Linq;

class C
{
}
```

```csharp
// before: reported
namespace N; using System; {|RH5114:using System.Linq;|}

class C
{
}
```

```csharp
// after: reported
namespace N; {|RH5114:using System;|} {|RH5114:using System.Linq;|}

class C
{
}
```

```csharp
// after: the code fix, applied to both
namespace N;
using System;
using System.Linq;

class C
{
}
```

Unchanged: `extern alias X; extern alias Y;` and `namespace N; extern alias X;` are not reported, and neither is a using directive behind a namespace's opening brace.

### 2. RH5501 and RH5503 report a list behind a directive

RH5503 gives the same outputs for `module:`, and both rules give them behind an extern alias directive.

```csharp
// input
using System; [assembly: CLSCompliant(true)]
class C
{
}
```

Before: not reported.

```csharp
// after: reported
using System; {|RH5501:[assembly: CLSCompliant(true)]|}
class C
{
}
```

```csharp
// after: the code fix
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

A list that ends the file is reported and fixed in the same way:

```csharp
// input
using System; [assembly: CLSCompliant(true)]
```

```csharp
// after: the code fix
using System;
[assembly: CLSCompliant(true)]
```

A list that spans lines is reported in the same way; the fix moves its first line and leaves its later lines as written:

```csharp
// input
using System; [assembly: CLSCompliant(
    true)]
class C
{
}
```

```csharp
// after: the code fix
using System;
[assembly: CLSCompliant(
    true)]
class C
{
}
```

Unchanged: the list of a declaration behind a directive belongs to other rules, such as RH5505, and is not reported:

```csharp
using System; [Obsolete]
class C
{
}
```

### 3. The fix for a list that shares its line on both sides

```csharp
// input
using System; [assembly: CLSCompliant(true)] class C
{
}
```

Before and after, RH5501 reports the list once.

```csharp
// before: the code fix
using System; [assembly: CLSCompliant(true)]
class C
{
}
```

```csharp
// after: the code fix
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

Where a list behind a directive spans lines, has code behind its closing bracket, and shares the line of its opening bracket with a comment, in front of the list or inside it, the fix is no longer offered, because it would now split the comment's line (SHARED-FIX-017).

### 4. A comment on the line

```csharp
// input
using System; /* a */ [assembly: CLSCompliant(true)]
class C
{
}
```

```csharp
// input
using System; [assembly: CLSCompliant(true)] // b
class C
{
}
```

```csharp
// input
namespace N; /* c */ using System;

class C
{
}
```

Before: not reported.

After: the two lists are reported by RH5501 and the using directive by RH5114, and no code fix is offered.

Unchanged: a comment behind a list hides the code behind it, a second list included (SHARED-ATTR-005). Neither input is reported:

```csharp
[assembly: CLSCompliant(true)] /* c */ class C
{
}
```

```csharp
[assembly: CLSCompliant(true)] /* c */ [module: CLSCompliant(true)]
class C
{
}
```

### 5. The rule pages of RH5501 and RH5503

*How to fix it* asks for a line of the list's own and gains the directive in front of it. Before:

```text
Move the declaration that follows onto the line after the attribute list, leaving the attribute alone on its own line. A code fix is offered and performs that edit for you.
```

After:

```text
Put the attribute list on a line of its own: move the declaration that follows onto the line after it, and if a `using` or `extern alias` directive stands in front of the list on its line, move the list onto the line after the directive. A code fix is offered and performs these edits for you.
```

The page of RH5114 does not change: it already says that a using directive must not share a line.

### 6. No fix where skipped text stands behind the list

```csharp
// input, with a syntax error: the parser skips the `)`
[assembly: System.CLSCompliant(true)] ) class C;
```

Before and after, RH5501 reports the list.

```csharp
// before: the code fix, which deletes the `)`
[assembly: System.CLSCompliant(true)]
class C;
```

After: no code fix is offered.

The same holds for every rule that requires an attribute list on its own line, and for a list that also shares its line with the directive in front of it: `using System; [assembly: CLSCompliant(true)] ) class C;` is reported once, without a fix.

## Decisions

The maintainer answered the five output questions, each with its recommended option.

### RH5114 reports a using directive behind an extern alias directive or a file-scoped namespace's head (maintainer, question 1)

The outputs of visible output change 1. The second extern alias directive and a using directive behind a namespace's opening brace stay unreported by RH5114.

### RH5501 and RH5503 report a list behind a directive (maintainer, question 2)

The outputs of visible output changes 2 and 3, for `assembly:` and `module:` lists, behind using and extern alias directives, and for a list that ends the file. In `[assembly: A] [module: B]`, only the first list is reported, as before.

### A comment on the line is reported without a fix (maintainer, question 3)

The outputs of visible output change 4 for the two lists: the diagnostic is reported, and the fix is offered once the comment is moved. A comment between a list and the code or the list behind it still hides that gap.

The using directive behind `namespace N; /* c */` in visible output change 4 follows this answer: its reason is that RH5114 already reports a using directive behind a comment and that the user sees both problems at once, which gives only this output.

The fix lost under visible output change 3 was decided without asking the maintainer: every such list already violates RH5104, so the class is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

For the same reason, the fix is not offered where text the parser skipped because of a syntax error stands between the directive and the list: the fix replaces that gap and would delete the text (SHARED-ATTR-032).

### Skipped text behind a list withholds the fix

The output of visible output change 6 was decided without asking the maintainer: code with a syntax error at this place is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*). SHARED-ATTR-008 states it for every rule that requires an attribute list on its own line, because their fixes replace the same gap in the same way.

### The later lines of a list stay as written (maintainer, question 4)

The fix breaks the line in front of the list and moves no other line, so the later lines keep their columns:

```csharp
// input
using System.Reflection; [assembly: AssemblyMetadata("a",
                                                     "b")]
class C
{
}
```

```csharp
// after: the code fix
using System.Reflection;
[assembly: AssemblyMetadata("a",
                                                     "b")]
class C
{
}
```

### The rule pages name both sides of the list (maintainer, question 5)

The text of visible output change 5.

### An extern alias directive is not reported

RH5114 names using directives. An extern alias directive on a shared line is a different construct, so RH5114 is not widened to it ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)); a rule of its own would have to report it. The formatter starts it on its own line without a rule.

### The gap between two attribute lists stays with the list in front

`[assembly: A] [module: B]` is reported once, on the first list, as before. The comparison with the element in front applies only behind a directive, which no other diagnostic reports for that line.

## Alternatives considered

- **Keep the skipped text and still offer the fix** — rejected: the parser could not place the text, so the fix would have to guess which of the two lines it belongs to, for an input that has to be corrected by hand anyway.
- **Leave the three rules silent behind a directive and a file-scoped namespace's head** — rejected by the maintainer (questions 1 and 2): the elements share a line, which is what the rules are about, and the formatter already separates them.
- **Report nothing where a comment stands between the directive and the attribute list**, as SHARED-ATTR-005 does for a comment behind a list — rejected by the maintainer (question 3): the shared line would stay hidden, while RH5114 reports a using directive behind a comment. RH5104 reports the comment, so the user sees why no fix is offered.
- **Keep the comment on the directive's line and offer the fix**, as thoenissen/Reihitsu#2251 proposes and the formatter does — rejected: SHARED-FIX-017 withholds every fix that would split a line a comment shares with code.
- **Shift the later lines of a moved attribute list** — rejected by the maintainer (question 4): the fix changes only the gaps its diagnostic is about (SHARED-FIX-006), as the RH5114 fix does for a using directive that spans lines, and the formatter lays out the list.
- **Leave the rule pages of RH5501 and RH5503 as they are** — rejected by the maintainer (question 5): they would leave out half of the fix.
