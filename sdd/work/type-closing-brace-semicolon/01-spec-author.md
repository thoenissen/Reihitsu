Role: spec author
Commit: 1c3a894
Verdict: shape question

The full draft is not written. The new rule is visible output that only the maintainer decides (escalation 5), and questions 1 to 4 decide the shape of its requirements. The spec, the change doc, and the rule page follow on the answers.

## Changed requirements

_None yet._ Planned on the answers: a new spec `analyzer/RH3108.md` (or `analyzer/RH5420.md`), and the sentences that say no rule reports the semicolon (the reason of FMT-STRUCT-031, and the second non-goal of RH3102, which needs a pointer). `RH3108` and `RH5420` are both the next free numbers of their range on `main`, and no file in the tree names either.

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository, run on `1c3a894`:

- Inputs of questions 1 to 5: `scripts/compile-fixture.sh` — all compile with the newest C# version. The fixture with the empty types also compiles with C# 11.
- "Before": `scripts/apply-fix.sh --diagnostics-only` with RH3102, RH5104, RH5110, RH5113, RH5404, and RH5412, LF and CRLF. None reports a semicolon. RH5404 reports `class C { int _x; };` and `class G { };`, RH5412 reports the empty classes `D` and `G` (neither with C# 11), and RH5104 reports `// c` behind `B`'s brace and `// note` behind a semicolon.
- Whole-document output: `scripts/format.sh` removes every semicolon of questions 1, 2, 4, and 5 and `P`'s in question 3, and keeps the semicolons of `E` and `A` in question 3. It writes `class D;` and `class G;` for the empty classes, and keeps the braces of the empty enum.
- "After" results: derived by hand, since the rule does not exist. Those of questions 2 A and C, 4 B, and 5 A and B compile; formatting 5 A gives `class B` a line of its own.

## Output questions

**1 · New rule · Declarations must not have a semicolon behind their closing brace**

Input:
```csharp
class C
{
    int _x;
};

enum E
{
    A
}
;
```

Before (`main`): no rule reports either semicolon. Formatting the document removes both.

After, A (recommended): a new rule `RH3108` in the range Clarity, severity warning, on by default, reports the semicolon:
```csharp
class C
{
    int _x;
}{|RH3108:;|}

enum E
{
    A
}
{|RH3108:;|}
```
and its code fix removes it, with the line break in front of it:
```csharp
class C
{
    int _x;
}

enum E
{
    A
}
```

After, B: the same rule in the range Layout, as `RH5420`.

After, C: no new rule; nothing is reported.

In A and B, the list of declarations is complete: class, struct, interface, record, record struct, union, enum, extension block, and namespace with braces. The neighbour on the other side is a semicolon that stands in place of the braces, such as `class F;` or `namespace N;`, which is not reported. The texts are:
```text
Title and message: Declarations must not have a semicolon behind their closing brace
Code fix:          Remove semicolon
```

Why A: the semicolon is unnecessary code, like an empty statement (RH3102) or an empty pair of attribute parentheses (RH3107), which are Clarity rules; where it stands does not matter.

Touches: FMT-STRUCT-031, RH3102 (non-goal).

**2 · New rule · An empty type, which RH5412 to RH5416 and RH5418 (Empty … should use semicolon declarations) report as well**

Input, C# 12 or later:
```csharp
class D
{
};

enum H
{
};
```

Before (`main`): RH5412 reports `D`, and its fix gives `class D;`. Nothing is reported for `H`.

After, A (recommended): both semicolons are reported, beside the RH5412 diagnostic on `D`:
```csharp
class {|RH5412:D|}
{
}{|RH3108:;|}

enum H
{
}{|RH3108:;|}
```
The new fix removes only the semicolon. RH5412 still reports `D`, and its fix then gives `class D;`, as it does today when it runs first:
```csharp
class {|RH5412:D|}
{
}

enum H
{
}
```

After, B: the semicolon of `D` is not reported, because RH5412 reports `D` and its fix removes that semicolon. `H` is reported as in A. With C# 11 or earlier, where RH5412 is silent, `D` is reported too.

After, C: reported as in A, but the new fix writes what formatting the document writes:
```csharp
class D;

enum H
{
}
```

Why A: the semicolon is as unnecessary behind an empty body, the report does not depend on the C# version or on another rule, and each fix changes only what its own rule reports. RH5404 and RH5412 already both report `class G { };`.

Touches: SHARED-EMPTY-001, SHARED-EMPTY-005, RH5404-006.

**3 · New rule · A semicolon the formatter keeps because another build may need it**

Input, in a build that defines neither `DEBUG` nor `X`:
```csharp
class E
{
#if DEBUG
    int _x;
#endif
    int _y;
};

class A
{
    int _x;
}
#if X
class D
#endif
;

class P
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
};
```

Before (`main`): not reported. Formatting the document keeps the semicolons of `E` and `A` and removes `P`'s.

After, A (recommended): only `P`'s semicolon is reported, and fixed. `E`'s and `A`'s are not reported.

After, B: all three are reported. `P`'s is fixed; `E`'s and `A`'s get no code fix.

The boundary in both options is the formatter's: it keeps the semicolon when an `#if`, `#elif`, `#else`, or `#endif` stands inside the declaration, or when one between the brace and the semicolon lets another build compile other code there.

Why A: in the build that defines `X`, the semicolon behind `A` ends `class D`, so a report would ask for a change that breaks that build; A reports exactly what formatting removes. Its price is that `E`'s semicolon, which is unnecessary in every build, stays unreported.

Touches: FMT-STRUCT-031 (*Another build*), SHARED-DIAG-008, SHARED-DIAG-010, SHARED-DIAG-011.

**4 · New rule · A comment or a directive between the closing brace and the semicolon**

Input, in a build that does not define `X`:
```csharp
class A
{
    int _x;
}
// c
;

class B
{
    int _x;
} // c
;

class C
{
    int _x;
}
#if !X
;
#endif
```

Before (`main`): no rule reports the semicolons. Formatting the document removes all three and keeps the comments and directives.

After, A (recommended): all three semicolons are reported, and no code fix is offered.

After, B: all three are reported. The fix is offered for `A` and `B` and keeps the comment as written; for `C`, whose semicolon stands inside the `#if`, no fix is offered:
```csharp
class A
{
    int _x;
}
// c

class B
{
    int _x;
} // c
```
B also offers no fix for a documentation comment or a `#region` there.

With only whitespace and line breaks between the brace and the semicolon, the fix is offered in both options.

Why A: the shape is rare, and one plain condition is enough. The existing fixes differ here: RH5404 offers none, and the fixes for empty types (RH5412 to RH5416, RH5418) offer one with the exceptions named under B.

Touches: FMT-STRUCT-031, RH5404-004, SHARED-EMPTY-006 to SHARED-EMPTY-012.

**5 · New rule, code fix · Another declaration behind the semicolon on its line**

Input:
```csharp
class A
{
    int _x;
}; class B
{
    int _x;
}
```

Before (`main`): not reported. Formatting the document removes the semicolon and puts `class B` on a line of its own, behind a blank line.

After, A (recommended):
```csharp
class A
{
    int _x;
} class B
{
    int _x;
}
```

After, B:
```csharp
class A
{
    int _x;
}
class B
{
    int _x;
}
```

Why A: the diagnostic is about the semicolon only, and `class B` shared the line before. This departs from the issue, which asks for a fix result equal to whole-document formatting.

Touches: SHARED-FIX-006, SHARED-FIX-007 (*Shared line*, whose list of fixes B would extend).

## Internal choices

- The diagnostic is one per declaration, on the semicolon token, as the issue asks and as RH3102 and RH5113 do. It is shown in question 1.
- What the fix removes follows FMT-STRUCT-031 (*What goes with it*): the semicolon and the whitespace and line breaks in front of it. Alternative: only the token, which would leave an empty line.
- `}; // note`: reported, no fix offered. The fix would change a line that a comment RH5104 reports shares with code, so the unchanged SHARED-FIX-017 decides it. No requirement of the rule restates it.
- RH5110 and RH5404 stay as they are. RH5404 judges the lines of the braces and RH5110 the constraint clause; neither reports the semicolon, so a declaration can carry their diagnostic and the new one. Alternative: silence the new rule where one of them reports. Rejected: their fixes are withheld or keep the semicolon in some of these shapes.
- "Is it kept" and "does the gap hold a comment or directive" are to be stated by reference to FMT-STRUCT-031, not by a second definition.

## Follow-up candidates

_None._ The open question on the RH5404 fix for a comment in front of the semicolon is already in `squad/deferred/rh5404-rh5110-trivia-between-type-brace-and-semicolon.md`.
