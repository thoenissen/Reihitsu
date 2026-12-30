# RH5119 reports an extern alias directive that shares its line with the header element in front of it

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | the new spec RH5119 (RH5119-001 to RH5119-005); SHARED-USING-010; RH5114 (non-goal and one example's sentence only) |
| Depends on | [RH5114, RH5501, and RH5503 report a header element behind another one on its line](header-element-diagnostics.md) |

## What

A new layout rule, a warning that is enabled by default, with a code fix that supports Fix All:

- **RH5119 — Extern alias directives must be placed on separate lines** reports an extern alias directive that starts on the line on which another extern alias directive or the head of a file-scoped namespace ends. The fix moves it onto a line of its own, with the indentation of the line on which the block's first extern alias directive starts (SHARED-USING-010) and without a blank line.

A directive behind a namespace's opening brace is not reported. A comment between the two on one line does not hide the diagnostic and withholds the fix (SHARED-FIX-017).

What every other rule reports and what the formatter writes do not change.

## Why

The formatter starts every extern alias directive on its own line (FMT-BREAK-064), but no rule reported one that shares its line, so code that is not run through the formatter could keep it. RH5114 names using directives; an extern alias directive is a different construct, so it gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The issue is thoenissen/Reihitsu#2541.

## Visible output changes

A diagnostic is shown as the reported span. Before, no rule reports the line start of an extern alias directive.

### 1. Which directives are reported, and what the fix writes

```csharp
// input
extern alias X; extern alias Y;

class C
{
}
```

Before: not reported.

```csharp
// after: reported
extern alias X; {|RH5119:extern alias Y;|}

class C
{
}
```

```csharp
// after: the code fix
extern alias X;
extern alias Y;

class C
{
}
```

Behind the head of a file-scoped namespace:

```csharp
// input
namespace N; extern alias X;

class C
{
}
```

Before: not reported.

```csharp
// after: reported
namespace N; {|RH5119:extern alias X;|}

class C
{
}
```

```csharp
// after: the code fix, without a blank line
namespace N;
extern alias X;

class C
{
}
```

Behind a namespace's opening brace, only the second directive is reported:

```csharp
// input
namespace N { extern alias X; extern alias Y;

    class C
    {
    }
}
```

Before: not reported.

```csharp
// after: reported
namespace N { extern alias X; {|RH5119:extern alias Y;|}

    class C
    {
    }
}
```

```csharp
// after: the code fix; RH5204 then reports the moved line
namespace N { extern alias X;
extern alias Y;

    class C
    {
    }
}
```

The moved directive gets the indentation of the line on which the block's first extern alias directive starts, also where the line that is split is another line and is indented differently:

```csharp
// input
extern alias X;
  extern alias Y; extern alias Z;

class C
{
}
```

Before: not reported.

```csharp
// after: Z is reported; the code fix
extern alias X;
  extern alias Y;
extern alias Z;

class C
{
}
```

```csharp
// input
extern alias
    X; extern alias Y;

class C
{
}
```

Before: not reported.

```csharp
// after: Y is reported; the code fix
extern alias
    X;
extern alias Y;

class C
{
}
```

```csharp
// input
namespace N { extern alias X;
    extern alias Y; extern alias Z;

    class C
    {
    }
}
```

Before: not reported.

```csharp
// after: Z is reported; the code fix; RH5204 then reports the moved line
namespace N { extern alias X;
    extern alias Y;
extern alias Z;

    class C
    {
    }
}
```

### 2. A comment on the line

```csharp
// input
extern alias X; /* a */ extern alias Y;

class C
{
}
```

Before: RH5104 reports the comment; the directive is not reported.

```csharp
// after: reported by RH5119 as well, and RH5119 offers no code fix
extern alias X; /* a */ {|RH5119:extern alias Y;|}

class C
{
}
```

Unchanged: with a line break inside the comment, the directives stand on different lines, and none is reported:

```csharp
extern alias X; /* a
 */ extern alias Y;

class C
{
}
```

### 3. Code behind the directive

Unchanged: the directive is not reported.

```csharp
extern alias X; class C
{
}
```

### 4. No fix where the parser skipped text between the two

```csharp
// input, with a syntax error: the parser skips the `)`
extern alias X; ) extern alias Y;

class C
{
}
```

Before: not reported.

After: `extern alias Y;` is reported, and no code fix is offered.

### 5. Texts and severity

| Text | Before | After |
|---|---|---|
| RH5119 title and message | none | `Extern alias directives must be placed on separate lines` |
| RH5119 code fix | none | `Move extern alias directive to a new line` |

The rule is a warning and is enabled by default. It gets a page, `documentation/rules/RH5119.md`, and a row in the package's rule table.

### 6. Incomplete directives inside a namespace

None of these inputs compiles. Unchanged: a directive behind a directive without its semicolon is not reported.

```csharp
namespace N;
extern alias X extern alias Y;

class C
{
}
```

Unchanged: an `extern` without the `alias` keyword is not reported.

```csharp
namespace N; extern class C
{
}
```

Unchanged: neither is a directive behind such an `extern`.

```csharp
namespace N; extern X; extern alias Y;

class C
{
}
```

With the `alias` keyword, the directive is reported although its name is missing:

```csharp
// input
namespace N; extern alias ;

class C
{
}
```

Before: not reported.

```csharp
// after: reported
namespace N; {|RH5119:extern alias ;|}

class C
{
}
```

```csharp
// after: the code fix
namespace N;
extern alias ;

class C
{
}
```

An `extern` without the `alias` keyword does not decide the indentation that the fix writes:

```csharp
// input
namespace N;
extern X;
  extern alias Y; extern alias Z;

class C
{
}
```

Before: not reported.

```csharp
// after: Z is reported; the code fix
namespace N;
extern X;
  extern alias Y;
  extern alias Z;

class C
{
}
```

## Decisions

### Behind another directive or a namespace's head, not behind an opening brace

The maintainer decided the outputs of visible output change 1: the rule draws the same boundary as RH5114 does for a using directive in the same place, and the fix writes the line break and no blank line. The indentation is decided separately, below.

### The moved directive gets the indentation of the block's first directive

The option the maintainer first chose described the indentation in two ways: as that of the line the fix splits, and as the one the RH5114 fix writes for using directives. The two agreed on every input shown with it and differ where the line that is split is not the line on which the block's first directive starts and is indented differently. The maintainer was therefore asked again, with the last three inputs of visible output change 1, and chose the second: the indentation of the line on which the block's first extern alias directive starts, so extern alias and using directives of the same shape get the same result.

Decided without asking the maintainer: SHARED-USING-010, which states this for the RH5114 fix, is extended to the RH5119 fix, and RH5119-003 references it, so the indentation is stated once. What SHARED-USING-010 asks of the RH5114 fix and of the formatter is unchanged.

### A comment on the line is reported without a fix

The maintainer decided visible output change 2: RH5114 treats a comment between two using directives this way, and the user sees both problems at once.

### Code behind the directive does not make it reported

The maintainer decided visible output change 3: the rule compares a directive only with the code in front of it. A using directive behind an extern alias directive stays with RH5114, and an `assembly:` or `module:` list with RH5501 and RH5503.

### Texts and severity

The maintainer decided visible output change 5: the texts are those of RH5114 with the other directive's name, and the rule is, like RH5114, a warning that is enabled by default.

### Incomplete directives

The maintainer decided the first two inputs of visible output change 6. A directive behind a directive without its semicolon is not reported. An `extern` without the `alias` keyword is not reported either, because the code holds no extern alias directive there; `namespace N; extern alias X;` stays reported.

The other inputs of that change follow from the reason of the second answer. For RH5119 and its fix, an `extern` without the `alias` keyword is not an extern alias directive, so a directive behind it does not stand behind one, and it is not the first directive of the block, whose line gives the indentation. Inside a namespace, where the parser also makes a directive of an incomplete one, a directive that has the keyword is one, also without a name.

### Skipped text withholds the fix

Decided without asking the maintainer: code with a syntax error at this place is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*). The fixes of RH5501 and RH5503 are withheld for the same cause (SHARED-ATTR-032). The requirement names the skipped text and not any syntax error next to the gap: the skipped text is what the fix would drop. The two differ where a name in front of the gap is missing and nothing is skipped, as in `namespace ; extern alias X;`: the fix is offered there and changes only the whitespace of the gap.

## Alternatives considered

- **Widen RH5114 to extern alias directives** — rejected: it is a different construct from the one the rule names (P11), and a project could not turn one of them off alone.
- **Report a directive behind a namespace's opening brace** — rejected by the maintainer: the line is about the brace's placement, and RH5114 is silent there. The attribute rules report a list in that place; the using directive is the closer neighbor.
- **Report it there, and have RH5114 report a using directive there as well** — rejected by the maintainer with the option above.
- **Give the moved directive the indentation of the line that is split** — rejected by the maintainer: extern alias and using directives of the same shape would get different results.
- **Report nothing where a comment stands between the directives** — rejected by the maintainer: the shared line would stay hidden.
- **Report a directive that has other code behind it** — rejected by the maintainer: the element that has to move is that code, which is another construct than the one the rule names.
- **Report a directive behind a directive without its semicolon** — rejected by the maintainer: the compiler reports the missing semicolon, and the directive is reported once the semicolon is written.
- **Report an `extern` without the `alias` keyword, as the parser's node suggests** — rejected by the maintainer: the code holds no extern alias directive there.
- **Write a blank line behind the head of a file-scoped namespace, as the formatter does** — rejected: the diagnostic is about the line break only (SHARED-FIX-006), and the RH5114 fix writes none either.
