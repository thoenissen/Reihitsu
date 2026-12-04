# RH5404 reports a brace that shares its line with the body's code, and a type with a semicolon behind its braces

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5404-005 (new), RH5404-006 (new), RH5404-001, RH5404-003 (example added), RH5404-004 |

## What

RH5404 (element must not be on a single line) reports two more shapes. Each is reported and fixed the same way as a body written on one line.

- **RH5404-005**: a class, struct, interface, record, record struct, union, enum, or extension block whose braces are on different lines is reported when the first token behind its opening brace starts on the opening brace's line, or the last token in front of its closing brace ends on the closing brace's line: `class J { int _y; int _z;⏎}`, `class K⏎{⏎    int _y; }`. Not reported:
  - members that share a line with each other between braces on lines of their own (`class M⏎{⏎    int _a; int _b;⏎}`);
  - an opening brace on the header's line with nothing behind it (`class N {⏎    int _a;⏎}`);
  - a comment behind the opening brace (`class P { // c⏎    int _a;⏎}`);
  - an empty body whose braces are on different lines.

  These exclusions are recorded as non-goals.
- **RH5404-006**: a semicolon behind the closing brace no longer exempts a declaration. `class C { int _x; };`, `class D { };`, and `extension(int value) { ... };` are reported as they are without the semicolon, for every kind the rule covers. A declaration whose semicolon stands in place of a body (`class C;`) has no braces and is still not reported.
- **RH5404-001** points to both requirements, and its sentence "a declaration whose braces are on different lines MUST NOT be reported" is replaced by the pointer to RH5404-005.
- **RH5404-004**: what the requirement decides is unchanged: no fix is offered where a comment, a directive, or disabled text stands between the closing brace and the declaration's own semicolon. The requirement covered only enums before, because the other kinds were not reported with a semicolon. It now covers every kind. Its examples that showed a class and an extension block with `};` as not reported are replaced.
- **RH5404-003**: the fix is unchanged, and an example shows it on the new shapes. It formats the reported declaration through the formatter. The formatter already lays out every new shape and removes the semicolon behind the closing brace (FMT-STRUCT-031). An empty class with `};` becomes `class D;` (FMT-STRUCT-017).

The formatter's output does not change, and neither does any other rule. RH5412 to RH5416 and RH5418 already report `class D { };`. The braces of extension blocks were already placed by FMT-BREAK-002 and FMT-BREAK-007 on `main`, so issue thoenissen/Reihitsu#1446's formatter goal needs no change.

## Why

Issue thoenissen/Reihitsu#1446 found that a type body whose members share the opening brace's line is not reported when the closing brace is on its own line. The formatter lays out that body, and the gap lies inside the rule's own construct (`sdd/README.md`, P11). Issue thoenissen/Reihitsu#1959 found that a semicolon behind the closing brace hides a one-line body from the rule. Roslyn makes that semicolon the declaration's own semicolon token, and the rule took it as "no body". The empty-type rules RH5412 to RH5416 and RH5418 already judge the brace body instead of that token.

The maintainer decided the shape of both widenings (questions 1 and 2, see *Decisions*).

## Visible output changes

"Before" is today's output on `main` (`scripts/apply-fix.sh RH5404`): none of the inputs below is reported. "After" for the fixes is what the formatter writes for the same declaration today (`scripts/format.sh`). The fix delegates to it.

### 1. The first member on the opening brace's line, the closing brace on its own line

```csharp
class J { int _y; int _z;
}
```

Before: not reported.

After: `J` is reported, and the fix gives:

```csharp
class J
{
    int _y;
    int _z;
}
```

### 2. The last member on the closing brace's line

```csharp
class K
{
    int _y; }
```

Before: not reported.

After: `K` is reported, and the fix gives:

```csharp
class K
{
    int _y;
}
```

### 3. The same for an enum and an extension block

```csharp
enum F
{
    A, B }

static class X
{
    extension(int value) { public int A => value;
    }
}
```

Before: not reported.

After: `F` is reported on its name and the block on `extension`, and the fix gives:

```csharp
enum F
{
    A, B
}

static class X
{
    extension(int value)
    {
        public int A => value;
    }
}
```

### 4. A type with members and a semicolon behind its braces

```csharp
class C { int _x; };
```

Before: not reported.

After: `C` is reported, and the fix gives:

```csharp
class C
{
    int _x;
}
```

### 5. An empty type, and an extension block, with a semicolon behind the braces

```csharp
class D { };

static class X
{
    extension(int value) { public int Doubled => value * 2; };
}
```

Before: RH5404 reports neither. RH5412 reports `D` and fixes it to `class D;`.

After: RH5404 reports `D` and the block too, and its fix gives:

```csharp
class D;

static class X
{
    extension(int value)
    {
        public int Doubled => value * 2;
    }
}
```

### 6. A comment between the closing brace and the semicolon

```csharp
class C { int _x; } /* c */;

class H { class I { int _x; } /* c */; }
```

Before: `C` and `I` are not reported. `H` is already reported, and its fix gives the output below.

After: `C` and `I` are reported too. No fix is offered for `C` or `I`. The fix of `H` is unchanged:

```csharp
class H
{
    class I
    {
        int _x;
    } /* c */
}
```

### 7. The fix of a multi-line type formats the whole type

```csharp
class K
{
    int  _a;


    [System.Obsolete, System.CLSCompliant(false)]
    void M() { var x = 1; }

    int P => _a;
    int _y; }
```

Before: not reported.

After: `K` is reported, and the fix formats the whole declaration, members that already stood on lines of their own included:

```csharp
class K
{
    int _a;

    [System.Obsolete]
    [System.CLSCompliant(false)]
    void M()
    {
        var x = 1;
    }

    int P => _a;
    int _y;
}
```

### 8. Rule page

The description of `documentation/rules/RH5404.md` states that a declaration is reported when its body is written on one line or when a member shares a line with the opening or the closing brace. Before, it said that the body must not be written on one line, that the opening brace and the closing brace must each appear on their own line, and that each member of a class, struct, interface, record, record struct, union, or extension block must appear on its own line, while the members of an enum may share one line. The rule never reported a brace on its type's header line, or two members on one line between braces on lines of their own, and it still does not (decision *The brace on either side is reported, and only a brace that shares its line with a member*), so the description drops those two claims. Its *How to fix it* section, which describes the fix's result, and its example do not change.

## Decisions

### The brace on either side is reported, and only a brace that shares its line with a member

Maintainer, question 1, answer A: a body whose braces are on different lines is reported when a member shares its line with the opening or the closing brace. The same applies to enums and extension blocks. Members that share a line with each other between braces on their own lines are not reported, and neither is an opening brace on the header's line with nothing behind it.

### A semicolon behind the braces changes nothing

Maintainer, question 2, answer A: a declaration with a semicolon behind its closing brace is reported like the same declaration without it, for every kind and also when the body is empty. The fix writes the formatter's output, which has no semicolon. No fix is offered where a comment, a directive, or disabled text stands between the closing brace and the semicolon.

### The fix formats the whole reported type

Maintainer, question 3, answer A: a multi-line type whose last member shares the closing brace's line is reported, and the fix formats the whole declaration, as it already does for a body on one line (RH5404-003), members that already stand on lines of their own included. The alternative, to report it and withhold the fix, was rejected.

### A comment between the closing brace and the semicolon is not declared unsupported

Maintainer, question 4, answer A: a comment, a directive, or disabled text between a type's closing brace and the semicolon behind it is not declared unsupported. RH5404 reports such a declaration and offers no fix (RH5404-004), and the formatter keeps laying it out (FMT-STRUCT-031). Declaring it would make the CLI refuse whole files it formats correctly today, to delete one cheap check per code fix.

### The formatter goal of thoenissen/Reihitsu#1446 is dropped

Lead decision: FMT-BREAK-002 and FMT-BREAK-007 already cover extension blocks on `main`. The issue's sample output puts a blank line between two one-line properties, which the formatter does not write for a type either. Nothing visible changes.

## Alternatives considered

- **Only the opening side** (the wording of thoenissen/Reihitsu#1446) — rejected: a member on the closing brace's line hides where the body ends just as one on the opening line hides where it starts.
- **Every shape the rule page's description named**, which also reports members that share a line with each other and an opening brace on the header's line — rejected: neither is a body on one line. They are other constructs that the formatter also lays out, and so candidates for rules of their own (P11).
- **Report a type with a semicolon behind its braces only when the body has members** — rejected: an empty body with `};` is the same one-line body as `class D { }`, which the rule reports.
- **Withhold the fix for a multi-line type** (question 3, B) — rejected: the fix already formats the whole declaration for a body on one line, and formatting the document would give the same output.
- **Declare a comment between the closing brace and the semicolon unsupported** (question 4, B) — rejected: see *Decisions*.
- **Keep the semicolon exemption** — rejected: the semicolon declares nothing, and the formatter already lays out the declaration as if it were absent.
