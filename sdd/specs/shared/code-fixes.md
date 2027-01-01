# Shared — Code fixes

| | |
|---|---|
| ID prefix | SHARED-FIX |
| Status | Active |
| Code owners | `ReihitsuCodeFixProviderBase`, `ReportedCommentLineUtilities`, `MisplacedCommentUtilities`, `ConstructPartsCodeFixUtilities`, `CodeFixLineLength` |
| Uses |  FMT-BLANK-007, FMT-BREAK-010, FMT-BREAK-077, FMT-BREAK-087, FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007, FMT-CLEAN-011, FMT-CLEAN-012, FMT-EOL-003, FMT-EOL-005, FMT-PIPE-005, FMT-PIPE-007, FMT-PIPE-010, FMT-PIPE-017, FMT-PIPE-018, FMT-PIPE-029, FMT-PIPE-030, FMT-PIPE-031, FMT-PIPE-032, FMT-PIPE-033, FMT-PIPE-035, FMT-PIPE-037, FMT-PIPE-039, FMT-PIPE-040, FMT-PIPE-043, FMT-PIPE-044, FMT-PIPE-045, FMT-SPACE-046, FMT-RAW-010, FMT-STRUCT-003, FMT-STRUCT-030, FMT-UNSUP-001, FMT-UNSUP-002, FMT-UNSUP-003, FMT-UNSUP-004, FMT-UNSUP-007, FMT-UNSUP-011, FMT-UNSUP-017, FMT-UNSUP-020, FMT-UNSUP-026, FMT-UNSUP-027, FMT-USING-009, FMT-USING-012, RH2001-009, RH2001-010, RH3004-006, RH3004-008, RH3004-009, RH5011-010, RH5104-001, RH5104-002, RH5104-003, RH5111-004, RH5120-004, RH5120-005, RH5121-004, RH5122-004, RH5123-004, RH5202-008, RH5303-005, RH5304-004, RH5308-004, RH6025-001, RH5601-001, RH5601-002, RH5601-005, RH5602-005, RH5604-007, RH7004-007, RH7101-004, RH7101-008, RH7309-006, RH7309-007, RH8402-006, SHARED-ATTR-026, SHARED-ATTR-032, SHARED-BLANK-002, SHARED-BLANK-008, SHARED-BLANK-010, SHARED-BLANK-011, SHARED-BRACE-002, SHARED-BRACE-003, SHARED-CASING-014, SHARED-COMMENT-001, SHARED-COMMENT-012, SHARED-DIAG-008, SHARED-DIAG-010, SHARED-DIAG-011, SHARED-DOC-004, SHARED-JOIN-001, SHARED-LIMIT-003, SHARED-ORDER-002, SHARED-ORDER-006, SHARED-ORDER-008, SHARED-ORDER-009, SHARED-ORDER-010, SHARED-STMT-007, SHARED-USING-012 |

This spec covers what holds for every code fix of an analyzer rule, so a rule spec states only what its own fix produces and when it is withheld. It applies to every rule whose header names a code fix, without being listed under `Uses`; SHARED-FIX-002 applies to the rules whose header says `Fix All`.

## Non-goals

- What a fix produces and when it is withheld — each rule's own spec, apart from the shared conditions of SHARED-FIX-003, SHARED-FIX-005, SHARED-FIX-011, SHARED-FIX-012, SHARED-FIX-015, SHARED-FIX-017, SHARED-FIX-018, SHARED-FIX-019, SHARED-FIX-020, and SHARED-FIX-021.
- Whether a fix leaves diagnostics of other rules in the code it changed. It is a known failure class (`squad/failure-classes.md`), not specified behavior; SHARED-FIX-004 only forbids a fix that undoes the fix of another rule.
- How the formatter's node-level entry points keep the code around their target — FMT-PIPE-010.
- The line ending a fix writes into a document that has no line break, or whose line breaks already mix line endings.

## Requirements

### SHARED-FIX-001 — One application corrects a diagnostic

Applying a rule's code fix to a reported diagnostic MUST correct it in one application: once the rule's own fixes have been applied one after another, at most once for each diagnostic the rule reported, the rule MUST NOT report the code they corrected. The requirement holds for each rule on its own:

- The corrected code is everything the rule reports at the place it checks, such as a whole run of blank lines, not only the span the diagnostic covers.
- A fix of another rule that would remove the rest does not count, even when that rule reports part of the same code.

Why: A fix that has to be applied twice, or that recreates its own diagnostic, never reaches a clean state for the user and makes Fix All results depend on how often it runs. A user who applies one rule's fix sees that rule's diagnostics only, and the other rule may be disabled, so each rule has to reach its clean state with its own fixes.

Example — the RH5002 fix, applied once:

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH5002:if|} (a > 1)
        {
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        if (a > 1)
        {
        }
    }
}
```

is not reported again. The diagnostic covers `if`; the place the rule checks, and the fix corrects, is the line in front of it.

Example — RH5028, which reports a run of blank lines with one diagnostic; its fix, applied once:

```csharp
{|RH5028:


|}class C
{
}
```

```csharp
class C
{
}
```

is not reported again: the one application removes the whole run.

Example — RH5023, which reports each blank line after the first of a run; its fix, applied once for each diagnostic:

```csharp
class C
{
    void M()
    {
        var a = 1;

{|RH5023:
|}{|RH5023:
|}        a++;
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = 1;

        a++;
    }
}
```

is not reported again.

Example — two rules that report parts of one run. In

```csharp
{|RH5028:
{|RH5023:
|}{|RH5023:
|}|}class C
{
}
```

RH5028 reports the whole run, and RH5023 reports its second and third line. The RH5023 fix, applied once for each of its diagnostics, leaves the first blank line. RH5023 does not report that line; RH5028 still does, and a diagnostic of another rule left behind is outside this spec (see Non-goals). The RH5028 fix, applied once, removes the whole run on its own, as in the RH5028 example above, and does not rely on the RH5023 fix to remove the second and third line.

### SHARED-FIX-002 — Fix All corrects everything in one application

A code fix that offers Fix All MUST correct, in one Fix All application to a document, a project, or a solution, every reported diagnostic whose fix is offered on the code the application starts from, and the result MUST equal the result of applying those single fixes one after another. A diagnostic whose fix a guard withholds on that code, and releases only after another fix has run, is not covered: it may still be reported after the application, and its fix is offered on the result once the guard releases it. Nor is a diagnostic whose fix is offered on that code but would be withheld by its guard once the fixes of the diagnostics in front of it in the document have run: the application decides each guard on the code those fixes produce, as applying the single fixes one after another in document order does, and leaves that diagnostic reported. A diagnostic inside the code that the fix of another diagnostic rewrites or moves, such as an anonymous method in the block of another one, is covered like any other: once that fix has run, the application corrects it where that fix left it, in the same application, as applying the single fixes one after another does. Only a guard that withholds its fix on the code the earlier fixes produce leaves it reported.

Why: The user applies Fix All expecting one step that leaves nothing behind. Requiring the same result as the single fixes applied one after another in document order makes Fix All give what the user reaches by fixing the diagnostics one at a time from the top; for members on shared lines and the closing braces behind them, SHARED-FIX-007 makes every order of the single fixes give that result where the chain of the changed member, and of the declaration that owns each such brace, starts on a line that begins with a member, and not where it starts on other code, such as the header of a type written on one line. A fix that its guard withholds is not offered on the starting code, so it is not among the fixes the user asked to apply; running fixes until every guard releases would apply a fix nobody was offered.

Example — the RH2005 fix, applied with Fix All:

```csharp
public class C
{
    public string {|RH2005:first|};

    public int {|RH2005:second|};
}
```

```csharp
public class C
{
    private string first;

    private int second;
}
```

Example — a fix that a guard releases only after another fix has run, for RH7103: the example "another run-time change" under SHARED-FIX-003. On its first block, only `_a` has a fix; the guard of SHARED-FIX-003 withholds the fix for `_b`, because moving `_b` in front of `_a` would change its initial value. One Fix All application gives its second block, which is the result of the one single fix offered. In that result, `_b` is still reported and is offered its fix.

Example — nested diagnostics, for RH3004: the fix of the outer anonymous method moves the inner one with its block, and the same Fix All application then rewrites the inner one where it now stands:

```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = {|RH3004:delegate|} (int x)
        {
            Action<int> b = {|RH3004:delegate|} (int y)
            {
                Console.WriteLine(y);
            };
            b(x);
        };
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = (int x) =>
                        {
                            Action<int> b = (int y) =>
                                            {
                                                Console.WriteLine(y);
                                            };
                            b(x);
                        };
    }
}
```

Example — a fix that a guard withholds only after another fix has run: the RH3105 Fix All example of a fix that would parse as a generic name. Each of the four qualifiers can be removed alone; once `this.A` and `this.B` are removed, removing the qualifier of `this.C2` would write the call of a generic method, so that diagnostic stays reported.

### SHARED-FIX-003 — A fix that could break the code is withheld

A code fix MUST NOT be offered when its result would:

- have a compile error that the code did not have;
- change what the program does at run time;
- change the text of a comment, a directive, disabled text, or a literal that the user wrote, or drop one of them;
- move a comment away from the code it stands with, change the order of two comments that stand with the same code, or change which code a directive governs;
- leave code that an `#if` branch excludes referring to a name the fix changed; or
- change which declarations a documentation comment documents.

The diagnostic is still reported: withholding a fix never removes a report, also for an input where the change the rule asks for can be written at that position and only the fix is withheld, for example `x is !true`, which RH3001 reports without a fix although `x is (true == false)` is valid there. Which inputs a rule reports at all is decided by its own requirements and by the requirements that name inputs a rule does not report, such as SHARED-DIAG-010, SHARED-DIAG-011, and SHARED-JOIN-001; this requirement adds none. The conditions are bounded as follows:

- **Compile errors.** The first condition compares the result with the code the fix is applied to. One rule states an exception: the RH2004 fix, which adds `public` to an operator or conversion operator, is offered although its result reports CS0056 or CS0057 (inconsistent accessibility) when the operator's signature names a less accessible type, because the input reports CS0558 or CS9308 instead and no accessibility compiles there.
- **Build configurations.** The first two conditions hold in every build configuration, not only in the one the code is analyzed in: a compile error or a run-time difference that only a build defining, or not defining, a conditional compilation symbol would show counts as well. Examples are a statement in an `#if` branch that the fix moves out of the scope of a local the statement uses, and a statement that the fix moves to the other side of an `#if` branch, so that the code of that branch runs where it did not run before. The fifth condition is one instance of this bullet. SHARED-FIX-012 states the check for a string or a comment whose text another build compiles as code, and the case that check leaves open.
- **Run time.** The new name or the new accessibility that the fix exists to produce does not count; any other difference in behavior does. The native function that a method binds to is not the new name, even where the binding takes the method's name: renaming an `extern` method or local function declared with `[DllImport]`, or a method declared with `[LibraryImport]`, counts when the attribute names no `EntryPoint`, or names one whose value the rename changes, such as `nameof` of the method itself, because the program then calls another native function. A rename that leaves the `EntryPoint` value unchanged, such as a string literal, keeps the native function and does not count. Likewise, the text that a parameter declared with `[CallerArgumentExpression]` receives is not the new name, even where the attribute names the renamed parameter: a rename that changes which parameter the attribute names, or whether it names one, counts. Reordering the instance fields of a type whose field order sets its layout counts; the instance fields include the backing fields the compiler declares for an auto-property, for a property that uses the `field` keyword, and for an instance field-like event. A type whose field order sets its layout is a struct, which has sequential layout unless it declares `LayoutKind.Auto` or `LayoutKind.Explicit`, and any other type declared with `[StructLayout(LayoutKind.Sequential)]`. Under `LayoutKind.Explicit`, each field's `[FieldOffset]` sets its offset, so the field order sets no layout. A reorder that changes neither a layout nor the order in which code runs does not count.
- **Comment, directive, disabled, and literal text.** Text that a diagnostic of the fix's own rule reports may change, unless it stands on a directive line that FMT-PIPE-044 keeps as written (SHARED-FIX-018). Two kinds of text change together with a name the fix changes, as part of the rename:
  - a name in a documentation comment that binds to a symbol the fix renames, such as a `cref` or a `<param name>`; a word of the comment's text that only reads like the name does not bind to it and stays unchanged;
  - the comment of an `#endregion` that repeats the name of the region the fix renames; an `#endregion` comment that does not repeat that name stays unchanged.

  Layout does not count: the whitespace around a comment or a directive and the indentation of its lines; the whitespace at the end of a directive's line, also where it is part of the directive's message, of a `//` comment on that line, or of the text of one of the directive's tokens, such as a string that is not closed (FMT-CLEAN-011); the whitespace at the end of every line of a comment (FMT-CLEAN-012), and which characters a line break inside a comment consists of (FMT-EOL-003, FMT-EOL-005); the indentation of the lines of disabled text; in a documentation comment, also the `///` exterior and the whitespace and line breaks next to an XML tag; and the indentation of a raw string literal's lines when the literal's value stays the same. On the line of a directive that FMT-PIPE-044 keeps as written, which can be text of a literal in another build, no whitespace is layout, neither in front of the `#` nor at the end of the line, and neither is the line break. The text of a comment or a directive is content, including the whitespace inside its lines and where its lines break, such as between two words of a `//` or `/* */` comment or of a directive's message. Disabled text — the code that an `#if`, `#elif`, or `#else` branch excludes — is content as well, its whitespace and line breaks included, also at the end of its lines. A change to that text counts, and so does a changed value of a literal. Removing a comment, a directive, or disabled text is a change to its text, with two more exceptions. A fix whose diagnostic reports a whole region on its `#region`, as RH7310 reports an empty region, removes the region's `#endregion` with it. A diagnostic that reports one region directive, as RH7303 does, is not such a report: removing the partner directive that no diagnostic of the rule reports drops a directive. The RH8402 fix, whose diagnostic marks no text, replaces the whole run of leading comments that RH8402-006 names, also the comments of the run that are no part of the old header.
- **Comments and directives in place.** A comment stands with the code it is written next to:
  - a comment behind code at the end of its line stands with that code;
  - a comment that starts its line stands with the line of code or the directive line that follows it, when no blank line lies between them.

  A fix moves a comment away from the code it stands with when it moves that code and leaves the comment behind, moves the comment and leaves the code, or puts other code between them. A blank line that the fix inserts or removes is not other code; blank lines are the subject of SHARED-FIX-006. Code that the fix rewrites in place counts as the code it is rewritten into. A comment that moves together with the code it stands with, such as a comment of a moved declaration (SHARED-ORDER-002), does not count, and neither does a comment that a diagnostic of the fix's own rule reports. Nor does the header of a using block that the fix reorders: the comments that FMT-USING-009 and FMT-USING-012 keep at the top of the block when its first directive moves away stand with the block, not with that directive, also when no blank line separates them from it. This condition decides the comments it names; a comment that a blank line separates from the code below it, and a comment between two tokens of one line, are not decided by it.

  A directive governs code: a conditional or region directive the code and the disabled text between it and its partner, and any other directive, such as `#pragma` or `#nullable`, the code from its line to the directive that ends its effect, or to the end of the file. A fix changes which code a directive governs when code that the fix keeps or moves is governed by the directive in the result and was not before, or the other way round, as when the fix moves code across a `#pragma` directive. It also changes it when it splits a pair of directives across a brace — a conditional pair, a region pair, or a directive and the directive that ends its effect, such as `#pragma warning disable` and its `#pragma warning restore`: it moves one directive of the pair to the other side of a brace while its partner stays, or it adds a pair of braces of which one brace lies between the two directives and the other outside them. A pair of braces that the fix adds wholly between the two directives, or wholly outside them, does not split the pair. A directive pair that moves together with all the code it governs, as a balanced pair travels under SHARED-ORDER-006, does not count, and neither does a directive that a diagnostic of the fix's own rule reports.
- **Documentation.** A documentation comment documents a declaration as SHARED-DOC-004 states, when the documentation mode of the syntax tree is `Parse` or `Diagnose`; a comment of a field or event declaration with several declarators documents each of them. A fix changes which declarations a comment documents when, in its result, a declaration that the comment documented in the code the fix is applied to is no longer documented by it, or a declaration it did not document is, for example because the fix moves the declaration and leaves the comment behind, or splits a declaration with several declarators and keeps the comment on one part only. A fix that removes the declaration together with its comment does not count, and neither does a change to a documentation comment that a diagnostic of the fix's own rule reports. In the documentation mode `None`, the compiler attaches no documentation comment to a declaration, so the condition does not apply; where a `///` comment behind code goes then is stated by SHARED-DOC-004.

Why: A user applies a fix trusting that it only corrects what the diagnostic names. A fix that breaks the build, changes behavior, or edits text the user wrote as content hands the user a defect in exchange for a warning. Code that an `#if` branch excludes is compiled and run by another build, so a defect that shows only there is still a defect of the fix. A comment describes the code it is written next to and a directive acts on the code it governs: a fix that separates them makes the comment describe other code and the directive act on other code, and where they should go instead is the author's decision. The new name or accessibility is the correction itself, not a change in behavior; a field order that sets a type's layout is behavior, because native code and code that reads the memory directly see the fields in that order. A rename has to reach every place that refers to the symbol or repeats the region's name, and layout is not content, so neither is such an edit. Code excluded by `#if` compiles in another configuration, so a rename that misses it breaks that build. Documentation belongs to the declarations it documents, and no fix may lose it: a fix that leaves it behind, or keeps it on one part of a split declaration, takes it from a declaration and can hand it to whatever code follows, which changes the documentation the compiler generates and what the editor shows. Where the documentation should go then is the author's decision, so the user rearranges such code by hand. A diagnostic without a fix is a supported end state; a broken fix is not.

Example — a compile error, for RH4106:

```csharp
public class C
{
    private int {|RH4106:Value|};
    private int _value;
}
```

is reported, and no code fix is offered, because the renamed field would collide with `_value`. Without the second field, the fix renames `Value` to `_value`.

Example — the new name is not a run-time change, for RH4106:

```csharp
public class C
{
    private int {|RH4106:Value|};

    public string Name => nameof(Value);
}
```

```csharp
public class C
{
    private int _value;

    public string Name => nameof(_value);
}
```

`Name` returns the new name, which is the name the fix exists to produce.

Example — a native entry point taken from the method's name, for RH4103:

```csharp
using System.Runtime.InteropServices;

public static class C
{
    [DllImport("libc")]
    public static extern int getpid();

    [DllImport("libc", EntryPoint = "getppid")]
    public static extern int getppid();
}
```

```csharp
using System.Runtime.InteropServices;

public static class C
{
    [DllImport("libc")]
    public static extern int getpid();

    [DllImport("libc", EntryPoint = "getppid")]
    public static extern int Getppid();
}
```

No code fix is offered for `getpid`: the runtime looks the native function up by the method's name, so `Getpid` would call a function that `libc` does not export. The same holds for `[DllImport("libc", EntryPoint = nameof(getpid))]`, whose entry point the rename changes to `"Getpid"`, and for a `partial` method declared with `[LibraryImport("libc")]`. For `getppid`, the literal entry point stays, and the renamed method still calls `getppid`. RH4103 does not report `getpid` itself, whose attribute names no entry point (SHARED-CASING-014); its fix reaches such a method through the rename cascade, for example when it renames a static abstract interface method that `getpid` implements.

Example — another run-time change, for RH7103:

```csharp
public class C
{
    private int _instance;
    private static int {|RH7103:_a|} = 1;
    private static int {|RH7103:_b|} = _a;
}
```

```csharp
public class C
{
    private static int _a = 1;
    private int _instance;
    private static int {|RH7103:_b|} = _a;
}
```

Both fields are reported. For `_b`, no code fix is offered: moving it in front of `_a` would run its initializer first, so `_b` would hold `0` instead of `1`. For `_a`, the fix is offered: it crosses only the instance field `_instance`, whose initialization runs at a different time, and moving a static field changes no layout. The second block is the result of the fix for `_a`, in which `_b` is still reported.

Example — a reorder that changes the layout, for RH7109:

```csharp
public struct S
{
    public int _a;
    public readonly int {|RH7109:_b|};
}
```

is reported, and no code fix is offered: the struct declares no `StructLayout` attribute, so it has sequential layout, and moving `_b` in front of `_a` would swap their offsets. The same holds for a class declared with `[StructLayout(LayoutKind.Sequential)]`. Static fields are no part of the layout:

```csharp
public struct S
{
    public static int _a;
    public static readonly int {|RH7109:_b|};
}
```

```csharp
public struct S
{
    public static readonly int _b;
    public static int _a;
}
```

Example — a reorder that changes no layout, for RH7109:

```csharp
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct S
{
    [FieldOffset(0)]
    public int _a;
    [FieldOffset(8)]
    public readonly long {|RH7109:_b|};
}
```

```csharp
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct S
{
    [FieldOffset(8)]
    public readonly long _b;
    [FieldOffset(0)]
    public int _a;
}
```

The fix is offered: under explicit layout, each field's `[FieldOffset]` sets its offset, and the moved field keeps its attribute, so the struct's layout stays the same. The same holds for a struct declared with `[StructLayout(LayoutKind.Auto)]` and for a class without a `StructLayout` attribute, whose fields the runtime lays out in an order of its own.

Example — a reference in a documentation comment, for RH4106:

```csharp
public class C
{
    /// <summary>Value is <see cref="Value"/>.</summary>
    private int {|RH4106:Value|};

    public int Get() => Value;
}
```

```csharp
public class C
{
    /// <summary>Value is <see cref="_value"/>.</summary>
    private int _value;

    public int Get() => _value;
}
```

The `cref` binds to the field and is renamed with it. The word `Value` at the start of the summary does not bind to anything and stays.

Example — the comment of an `#endregion`, for RH7302:

```csharp
class C
{
    {|RH7302:#region members|}
    #endregion // members

    {|RH7302:#region values|}
    #endregion // helpers
}
```

```csharp
class C
{
    #region Members
    #endregion // Members

    #region Values
    #endregion // helpers
}
```

The comment `// members` repeats the name of the region the fix renames and is renamed with it. The comment `// helpers` does not repeat the name `values` and stays.

Example — layout, for RH3202:

```csharp
public class C
{
    private int _value;


    public int GetValue() {|RH3202:=> _value|};

    public string N() {|RH3202:=>
        """
        a
        """|};
}
```

```csharp
public class C
{
    private int _value;


    public int GetValue()
    {
        return _value;
    }

    public string N()
    {
        return """
               a
               """;
    }
}
```

The fix changes the indentation of the raw string literal in `N`; the literal's value stays the same. The two blank lines above `GetValue` stay two blank lines: they are outside the node the fix replaces (SHARED-FIX-006).

Example — whitespace inside a comment's text, for RH5601, where `→` marks a tab character:

```csharp
class C
{
{|RH5601:→|}int x;{|RH5601:→|}// a→b
}
```

```csharp
class C
{
    int x;    // a→b
}
```

The fix replaces the two tabs its rule reports and keeps the tab inside the comment's text, which is content.

Example — text the rule reports, for RH8107:

```csharp
public class C
{
    /// <summary>Runs</summary> {|RH8107:<returns>Nothing</returns>|}
    public void Run()
    {
    }
}
```

```csharp
public class C
{
    /// <summary>Runs</summary>
    public void Run()
    {
    }
}
```

The fix changes the words of the documentation comment only in the element its diagnostic reports; the space it removes in front of that element is layout. Likewise, the RH5604 fix rewrites the line breaks its rule reports, also inside documentation comments, and keeps a line break in the text of a string literal, which is part of the literal's value and which its rule does not report.

Example — code excluded by `#if`, for RH4106:

```csharp
public class C
{
    private int {|RH4106:Value|};

    public int M()
    {
#if NEVER
        return 0;
#else
        return Value;
#endif
    }
}
```

```csharp
public class C
{
    private int _value;

    public int M()
    {
#if NEVER
        return 0;
#else
        return _value;
#endif
    }
}
```

The excluded branch does not name `Value`, so the fix is offered and leaves that branch as it is.

Example — documentation that stays with its declaration, for RH7103: a `///` comment on the lines above the declaration the fix moves travels with it (SHARED-ORDER-002) and documents the same declaration after the fix, so the fix is offered. A `///` comment written behind code in front of that declaration would need a line of its own at the new position; that move is not offered (SHARED-ORDER-009, SHARED-DOC-004).

Example — a directive pair split across a brace, for RH7501:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
#pragma warning disable CS0162
                    {|RH7501:break|};
#pragma warning restore CS0162
                }
        }
    }

    void A()
    {
    }
}
```

is reported, and no code fix is offered: moving the `break` behind the closing brace would take the `disable` directive in front of it along and leave the `restore` inside the block, so the warning would stay disabled to the end of the file.

Example — a brace added between the two directives of a pair, for RH7004, when `DEBUG` is defined:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
#if DEBUG
        s.Flush();
#endif
    }
}
```

is reported, and no code fix is offered: the block of the new `using` statement would end between `#if DEBUG` and `#endif`, so a build without `DEBUG` would lose that closing brace. When `DEBUG` is not defined, `s.Flush();` is disabled text, and the fix is not offered either: the block would end in front of `#if DEBUG`, so a build with `DEBUG` would call `s.Flush()` outside the scope of `s`. A pair that lies wholly in the statements the fix moves into the block moves with them:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
#if DEBUG
        s.Flush();
#endif
        s.Close();
    }
}
```

is reported. When `DEBUG` is defined, the fix is offered: the pair and the code between its directives move into the block of the `using` statement together with `s.Close();`. When `DEBUG` is not defined, `s.Flush();` is disabled text among the statements the fix moves, which cannot move without changing its content, so the fix is not offered (RH7004-007).

Example — a pair of braces added wholly between the two directives of a pair, for RH7004:

```csharp
using System.IO;

class C
{
    void M()
    {
#pragma warning disable CS0618
        {|RH7004:using|} var s = new MemoryStream();
        s.Flush();
#pragma warning restore CS0618
    }
}
```

is reported, and the fix is offered: both braces of the new block lie between `disable` and `restore`, which keep governing the same code.

Example — code of another build configuration, for RH7501:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    {|RH7501:break|};
#if DEBUG
                    A();
#endif
                }
        }
    }

    void A()
    {
    }
}
```

is reported, and no code fix is offered: in a build with `DEBUG`, the second call to `A()` follows the `break` and never runs; moving the `break` behind the closing brace would make it run.

Example — a comment that the fix would leave in front of a region block it moves is the example of RH7309-006.

Example — the header of a using block, for RH7203:

```csharp
// about Linq
using System.Linq;
using {|RH7203:System|};

class C
{
}
```

```csharp
// about Linq
using System;
using System.Linq;

class C
{
}
```

The comment stays at the top as the block's header (FMT-USING-009), although no blank line separates it from `using System.Linq;`, which the fix moves away; the fix is offered.

### SHARED-FIX-021 — No fix is offered next to text the parser skips

A code fix MUST NOT be offered when the position its diagnostic reports lies in the leading or the trailing trivia of a token and that same trivia holds text the parser skips, as FMT-UNSUP-027 defines it. The diagnostic is still reported. In particular:

- **The position.** The first character of the reported span decides. A position inside a comment or a directive lies in the trivia that holds that comment or directive. A position on a token of the code lies in no trivia, so this requirement does not withhold the fix, also where the skipped text stands next to that token.
- **The same trivia.** Skipped text in front of the position and skipped text behind it count alike. Skipped text in the trivia of another token, or in the other of the two trivia of the same token, does not withhold the fix. As explanation only: the parser usually gives skipped text, with everything in front of it, to the trailing trivia of the token in front, and what follows the text on later lines to the leading trivia of the token behind.
- **A region directive removed with the reported one.** When the fix also removes the directive that belongs to the reported `#region` or `#endregion`, as the RH7303 fix does, the position of that directive counts like the reported one. Each of the two diagnostics of such a region is then without a fix, whichever of the two directives stands next to the text.
- **The text decides, not an error.** Whether the compiler reports an error about the text, whether a comment next to it is malformed, in which documentation mode the document is parsed, and whether the result of this one fix would compile do not matter.
- **Every fix.** This holds for the code fix of every rule, whether it formats through the formatter or changes the text itself. It applies in addition to every requirement that states that a fix is offered.
- **Fix All.** A Fix All, at any scope, MUST leave every diagnostic uncorrected whose own fix this requirement withholds, whether it applies fixes it registers one by one or applies them to the document without registering them, and corrects the other diagnostics in its scope as usual.

The fix MUST decide this when it registers, before it offers an action. A fix that this requirement does not withhold is still subject to SHARED-FIX-003.

Why: The compiler reports no syntax error about a token it skips when a warning or an error about what stands in front of that token in the same trivia, such as a malformed documentation comment or an unknown `#pragma`, takes its place. A file with a stray `)` can therefore compile, and a fix that removes, moves, or repairs what the warning is about brings the error back (SHARED-FIX-003). Which fixes do so is no fixed list: a fix that turns a comment into an ordinary one does, and so does one that removes an element, a blank line, or a region directive between two halves of a comment. Two fixes that each leave another warning in front of the text do it together, which no look at a single result shows. So the place decides, once for every fix, with one look at the trivia around the position. The price is that a harmless fix directly next to the text, such as the spacing in front of a comment, is withheld too. The shape is rare, nobody writes it on purpose, the formatter refuses it as well (FMT-UNSUP-027), and the fixes are back once the author removes the stray token.

The inputs of the first four examples compile when the document is parsed in the documentation mode `Diagnose`, which a host uses for a project that generates a documentation file; in the mode `Parse`, the compiler reports an error about the `)`. The fixes are withheld in both modes.

Example — a malformed reference in front of the text, for RH8401 and RH5104:

```csharp
{|RH8401:///|} <see cref="A B"/>
)
using System;

class C;
```

```csharp
using System;
namespace N; {|RH5104:/** <see cref="A B"/> */|} )
class C;
```

Both are reported, and no code fix is offered: as a `//` comment, or above its line, the comment would no longer hide the error about the `)` (CS1022).

Example — a region directive between two halves of a documentation comment, for RH7303:

```csharp
class C
{
    void M(int a)
    {
        a++;
        /// <summary>
        {|RH7303:#region A|}
        /// </summary>
        )
        a++;
        {|RH7303:#endregion|}
    }
}
```

Both directives are reported, and no code fix is offered for either. The `#endregion` stands in the trivia of the closing brace, which holds no skipped text, but its fix would remove the `#region` with it, and the two halves would become one well-formed comment (CS1513).

Example — two comments in front of the text, for RH8401:

```csharp
{|RH8401:///|} <see cref="A B"/>

{|RH8401:///|} <see cref="A C"/>
)
using System;

class C;
```

Both are reported, no code fix is offered for either, and Fix All changes nothing. Each fix alone would leave the other comment to hide the error; both together would not.

Example — one Fix All over a comment next to the text and a comment in another place, for RH8401:

```csharp
{|RH8401:///|} <see cref="A B"/>
)
using System;

class C
{
    void M(int a)
    {
        {|RH8401:///|} <see cref="A C"/>
        a++;
    }
}
```

```csharp
/// <see cref="A B"/>
)
using System;

class C
{
    void M(int a)
    {
        // <see cref="A C"/>
        a++;
    }
}
```

The first comment is still reported, and no code fix is offered for it.

Example — a fix that would do no harm, for RH6025:

```csharp
class C
{
    void M(int a)
    {
        a++;{|RH6025:/* c */|}
#pragma foo
        )
        a++;
    }
}
```

is reported, and no code fix is offered: the comment stands in the same trivia as the `)`. The unknown `#pragma` hides the error, so this file compiles in every documentation mode.

Example — the other side, for RH8401: the first comment has only a `)` on the line of a directive and one in a comment next to it, which are no skipped text, and the second comment stands behind skipped text, in the trivia of the next token:

```csharp
{|RH8401:///|} <see cref="A B"/>
#pragma foo )
// )
using System;

class C
{
    void M(int a)
    {
        a++;
#pragma foo
        )
        {|RH8401:///|} <see cref="A C"/>
        a++;
    }
}
```

```csharp
// <see cref="A B"/>
#pragma foo )
// )
using System;

class C
{
    void M(int a)
    {
        a++;
#pragma foo
        )
        // <see cref="A C"/>
        a++;
    }
}
```

Example — a diagnostic on a token of the code, for RH4115:

```csharp
class C
{
    int M(int a)
    {
        var {|RH4115:Value|} = a;
#pragma foo
        )
        return Value;
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        var value = a;
#pragma foo
        )
        return value;
    }
}
```

### SHARED-FIX-004 — The fixes of two rules do not undo each other

The fixes of two rules MUST NOT undo each other: when the fix of one rule produces code that another rule reports, the fix of that other rule MUST NOT restore the code that the first fix started from.

Why: Two fixes that undo each other leave no text that satisfies both rules. The user, or a tool that applies every fix, alternates between them forever. Leaving another rule's diagnostic behind is outside this spec, but undoing another rule's correction never converges.

Example — the RH2005 fix makes a field private:

```csharp
public class C
{
    public string {|RH2005:first|};
}
```

```csharp
public class C
{
    private string {|RH4106:first|};
}
```

RH4106 reports the private field, and its fix renames it and keeps it `private`:

```csharp
public class C
{
    private string _first;
}
```

The RH4106 fix does not restore the code the RH2005 fix started from.

### SHARED-FIX-005 — An offered fix changes the document

A code fix MUST NOT be offered when its result would equal the code it is applied to.

Why: An action that changes nothing looks like a correction but leaves the diagnostic in place. The user applies it again and again without reaching a clean state, and Fix All reports success without having fixed anything.

Example — RH4106:

```csharp
public class C
{
    private int {|RH4106:_1st|};
}
```

is reported, and no code fix is offered, because the name the fix derives is `_1st` again.

### SHARED-FIX-011 — A fix that formats through the formatter is offered only where the formatter formats

A code fix whose result a formatter entry point lays out MUST NOT be offered where that entry point returns its input unchanged because the syntax tree holds an error (FMT-PIPE-005), and the diagnostic is still reported (SHARED-FIX-003). A Fix All of such a fix, at any scope, MUST leave a document with a syntax error unchanged, whether it applies fixes it registers one by one or applies them to the document without registering them, and fixes the other documents in its scope as usual. A fix whose formatting the formatter declines for any other reason MUST NOT be offered either, and its rule's spec MUST name the formatter requirement that declines, such as FMT-STRUCT-003 or FMT-STRUCT-030, and ask the formatter instead of copying its condition (FMT-PIPE-031). Where neither holds and the formatter still changes nothing, the formatter or the diagnostic is wrong (SHARED-DIAG-010): the case is a defect, not an input to withhold.

Why: A syntax error may make correct formatting impossible, so the formatter declines and the fix has no result it may offer: a fix that only formats would change nothing (SHARED-FIX-005), and one that edits first would leave its edit unformatted (SHARED-FIX-007). Any other no-op is a disagreement between a rule and the formatter that a guard in the fix would hide.

Example — RH5308, whose fix lays out the conditional expression through the formatter (RH5308-004), in a file with a syntax error elsewhere (the parameter list of `N` is not closed):

```csharp
class C
{
    int M(bool a)
    {
        var x = a {|RH5308:?|}
                1 :
                2;

        return x;
    }

    void N(
}
```

is reported, and no code fix is offered: the formatter returns the document unchanged (FMT-PIPE-005). Once the parameter list is closed, the fix is offered and lays out the conditional as RH5308-004 shows. The same holds for a fix that edits first and then formats its edit, such as the RH3004 fix, which rewrites `Action a = delegate () { M(); };` into a lambda: in a file with a syntax error it is not offered, because the lambda would stay unformatted. A fix that changes the text without a formatter entry point is not covered: in the same file, the RH6023 fix still writes `a = 1;` for `a=1;`.

### SHARED-FIX-006 — A fix changes only the code its diagnostic is about

A code fix MUST change only the code its diagnostic is about; the layout of the code around it MUST stay as it was. In particular:

- **Blank lines.** A fix MUST NOT insert a blank line before the node it changes, and MUST NOT change the blank lines between that node and its neighbours, unless those blank lines are the code its diagnostic is about. The blank line that a fix leaves by removing a directive line is handled as SHARED-FIX-007 states.
- **Shared line.** A member that shares its line with the member a fix changes, after the fix, and the closing brace of the member list that holds it, are handled as SHARED-FIX-007 states.
- **Formatting.** A fix MUST format only the node it replaces, with the whitespace of the lines it edits. It MUST NOT format the member, the statement, or the type that contains that node.
- **Leading trivia.** The leading trivia of the node a fix formats is not part of what the fix formats, and MUST stay as it stands in the document: the blank lines, comments, and directives above the node in their columns, a documentation comment above it or written behind the code in front of it, and the whitespace in front of its first token. This holds also where formatting the document would insert or remove a blank line there, move or re-indent a comment, or rewrite a documentation comment, such as a one-line `<summary>` spread over three lines. Where the diagnostic is about that trivia, as the RH5002 diagnostic is about a missing blank line, the fix changes it as its rule states. The one other exception is the line break that SHARED-FIX-007 (*Shared line*) writes in front of a member that shares its line with a member in front of it: the member then starts a line of its own as SHARED-FIX-007 states, and the rest of its leading trivia stays.

Why: The user applies a fix to correct one finding. A change to code the diagnostic does not name is a second edit nobody asked for: it hides the correction in an unrelated diff, can undo a layout the author chose, and makes a decision that belongs to the rule or the formatter that owns that layout. The blank lines between a node and its neighbours are such a layout, and formatting the member, statement, or type around the node reaches all of the code around it. The trivia above a node belongs to the space between the node and its neighbours, not to the node, so formatting the node does not reach it.

Example — the RH6024 fix:

```csharp
using System;

class C
{
    void N(int a)
    {
        _ = a{|RH6024:+|}M(a, () => { return 1; });
    }

    int M(int a, Func<int> f)
    {
        return a;
    }
}
```

```csharp
using System;

class C
{
    void N(int a)
    {
        _ = a + M(a, () => { return 1; });
    }

    int M(int a, Func<int> f)
    {
        return a;
    }
}
```

The fix changes only the two gaps next to `+`. The lambda stays on its line, although formatting the document would break it over several lines.

Example — blank lines, for RH3202:

```csharp
class C
{
    private int _value;

    public int GetValue() {|RH3202:=> _value|};
}
```

```csharp
class C
{
    private int _value;

    public int GetValue()
    {
        return _value;
    }
}
```

The blank line between `_value` and `GetValue` stays, and no blank line is inserted. A blank line is the code a diagnostic is about where its rule reports the missing or extra blank line: the RH5002 fix under SHARED-FIX-001 inserts the blank line in front of `if`.

Example — formatting only the replaced node, for RH3203:

```csharp
using System;

class C
{
    private int _value;

    ///<summary>x</summary>
    [Obsolete] public  C( int value ) {|RH3203:=> _value = value|};
}
```

```csharp
using System;

class C
{
    private int _value;

    ///<summary>x</summary>
    [Obsolete] public  C( int value )
    {
        _value = value;
    }
}
```

The fix replaces the expression body and its semicolon with a block, indented from the line it edits. The documentation comment, the attribute on the constructor's line, and the spacing of the signature stay as they were. The layout example under SHARED-FIX-003 shows the same for the blank lines above a converted method.

Example — leading trivia, for RH5403, whose fix formats the `if` statement:

```csharp
class C
{
    void M(int a)
    {
        a = 1;
        // c
        if (a > 0) {|RH5403:{|} a++; }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a = 1;
        // c
        if (a > 0)
        {
            a++;
        }
    }
}
```

No blank line is inserted above `// c`, although formatting the document would insert one. The same holds without the comment: no blank line is inserted above the `if`. For RH5408, whose fix formats the property, a documentation comment above it stays on one line:

```csharp
class C
{
    /// <summary>The value.</summary>
    {|RH5408:public int Value
    {
        get;
        set;
    } = 1;|}
}
```

```csharp
class C
{
    /// <summary>The value.</summary>
    public int Value { get; set; } = 1;
}
```

On the other side, where the diagnostic is about the trivia, the fix changes it: the RH5002 fix under SHARED-FIX-001 inserts the blank line in front of `if`.

### SHARED-FIX-007 — The changed code is laid out as the formatter lays it out

The code a fix changes MUST be laid out as the formatter lays it out, in one application, so that formatting the result changes nothing in that code. Code that the fix only moves is laid out as the moved-code bullet states, and the parts of a construct a fix lays out as SHARED-FIX-013 states. A statement of a block or of a switch section that one of the fixes SHARED-STMT-007 names moves to the start of a new line departs from this requirement: it takes the column SHARED-STMT-007 states, one level below the line on which its list opens as that line stands, also where formatting the result would put it in another column, and that move is not a difference this requirement counts. The later lines of a statement that the RH5123 fix moves stay as written, also where formatting the result would put them in another column (RH5123-004), and that is no such difference either. The fixes of RH5120 and RH5121, and the fixes that move a `case` or `default` label onto a new line without laying out its `switch` statement (RH5122-004), depart from it too, and the differences named here are none this requirement counts. The RH5120 fix adds no braces to its construct, neither around the embedded statement nor inside it, and leaves an expression-bodied local function there without a block body, also where formatting the result would add them (RH5120-004, RH5120-005, FMT-PIPE-045); and it lays out the embedded statement, and the `while` of a `do`, from the column its owner has in the document (RH5120-004), also where formatting the result would move the owner, and these lines with it, to another column. The `else` that the RH5121 fix moves takes the column RH5121-004 states — that of a closing brace, of another `else`, or of the `if` or its label —, also where formatting the result would put it in another column together with the code that gives the column. A `case` or `default` label that the RH5122 fix, the RH5011 fix (RH5011-010), or a fix of SHARED-BRACE-002 moves takes the column RH5122-004 states — that of another label of its `switch` statement, or one level right of the line on which the `{` of that statement stands —, also where formatting the result would put it in another column. Every other fix that puts such a label on a new line lays out the whole `switch` statement with the code it changes, and there this requirement holds for the label without a departure. In particular:

- **Whitespace in front of the changed code.** The whitespace in front of the changed code on its first line is not part of the changed code, and the fix does not replace it. The changed code is laid out from the column its first token has in the document (FMT-PIPE-017). Changed code that a fix formats within a larger node is laid out as the next bullet states.
- **Changed code formatted within a larger node.** When a fix formats its changed code together with a larger node around it, as the RH5111 fix formats an enum member in its enum, a parameter in its parameter list, or a variable declarator in its declaration, and the RH3208 fix a local function in the labeled statement whose line it shares, the changed code's first token keeps its line and its column in the document, and the changed code's other lines are laid out as the formatter lays them out from that column (FMT-PIPE-017): a line aligned to an anchor on the first line stays on that anchor. The changed code's leading trivia stays as it stands in the document (FMT-PIPE-018): the blank lines, comments, and directives above it in their columns, a documentation comment written behind the code in front of it, and the whitespace in front of its first token. This holds whether the changed code starts a later line of that node or shares its line with code in front of it, also where formatting the result would move its first token to another column or onto a line of its own. When formatting the result later moves that first token, the trivia above it, or the lines aligned to it, that move is not a difference this requirement counts, as for the whitespace in the bullet above.
- **A comment next to the changed code.** A comment in front of the changed code's first token or behind its last token is not part of the changed code. When it touches that token, the fix inserts no space there (FMT-PIPE-010), and the comment keeps its own diagnostic and its own fix (RH6025-001). When formatting the result later inserts the space (FMT-SPACE-046), that is not a difference this requirement counts. A comment inside the changed code gets its space like the rest of its layout.
- **Moved code.** Code that a fix moves to another position or into another block without changing it — a member moved in front of another, a region block moved with its members, the statements a fix wraps into a new block — MUST keep its own layout: its braces, the spacing between its tokens, its line breaks, and the blank lines inside it stay as written, also where formatting the result would change them. Only the indentation of its lines MUST follow its new nesting. For a member or an accessor that a fix moves within its list, and for the statements that the RH7004 fix wraps into a new block, every line of the moved code MUST move by the same number of columns, so that its lines keep their columns relative to each other, also a continuation line that formatting the result would put in another column. That number is the shift of the line of its first token: for a member or an accessor, from the column of its first token to the column of the slot it moves into (SHARED-ORDER-002), which is no shift where both are indented alike, and none for an accessor that swaps places within an accessor list on one line (SHARED-ORDER-009), whose line does not move; for the statements of the RH7004 fix, one indentation level, four columns. For the body that a brace fix wraps, SHARED-BRACE-002 states which lines move: a body on the line of its `if` or `else` is one line, which moves below the new opening brace, and a body below it keeps its lines. A blank line of the moved code — a line that holds only whitespace, outside a string literal, a comment, and disabled text — MUST be written empty and stays a blank line; it neither keeps its column nor moves, and whitespace on it is not a column the shift keeps. Three kinds of line keep their column: a comment line in column 0 — a line that holds no code, only comments and whitespace, and whose first comment starts in column 0, such as a line of code commented out by an editor's comment toggle; each line of a `///` documentation comment is decided on its own marker —, the line of a directive other than `#region` and `#endregion`, and a `#region` or `#endregion` line that FMT-PIPE-044 keeps as written, because it can be text of a string in another build, wherever in the document the opening of the string stands. Every other line moves: a line that holds code, also where a comment in front of the code starts in column 0, as in `/* x */ Foo();`; a comment line whose first comment starts in another column; and every other `#region` or `#endregion` line. RH3004-006 applies the same rule to the lines of the block it moves; a directive line does not arise there, because RH3004-009 withholds that fix for every directive. This holds for every line of the moved code, the lines of a moved member's own leading trivia included: a comment line in column 0 there travels with the member (SHARED-ORDER-002) and keeps column 0. The shift counts every whitespace character at the start of a moved line as one column: a shift to the right writes that many spaces in front of the line, and a shift to the left removes that many whitespace characters from its start. The whitespace at the start of a moved line holds a tab only where RH5601 does not report it (RH5601-002), such as in the text of a raw string literal, because every other tab withholds the fix (SHARED-FIX-015); such a tab is moved as every other whitespace character. A line that holds fewer whitespace characters in front of its first character than a shift to the left removes cannot move by it; such a move is withheld, as SHARED-ORDER-010 states. For the statements that the RH7004 fix wraps into a new block and the block that the RH3004 fix keeps as the lambda's block body (RH3004-006), a line that starts inside a string literal or a comment that spans lines is classified by the string literals and comments it starts inside that start inside the moved code — the statements that follow the using declaration, and the block the RH3004 fix keeps — and not by a string around the moved code: where the moved code lies inside an interpolation of an interpolated string and a line of it starts inside that interpolation, those fixes are withheld (RH7004-007, RH3004-008); a raw string literal decides for every line inside it, as in FMT-PIPE-035 (*The later lines of a part*), apart from the column such a line moves by. A line that starts inside a raw string literal, also an interpolated or a UTF-8 one — a content line, the line of its closing quotes, and a line that starts in one of its interpolation holes alike, also where the line starts in a hole of another interpolated string that stands in such a hole — MUST move exactly as the line on which the literal's opening quotes stand moves: by the shift where that line moves, and not at all where that line keeps its column, so that every line of the literal moves by the same number of columns as its opening quotes and the literal stays as written relative to them. The line of the opening quotes is classified as every other line, by what it starts inside: it moves where it holds code and starts inside no string literal and no comment that spans lines, as the line `var t = $@"a{"""` does, whose raw string literal therefore moves although it stands in a hole of a verbatim interpolated string; it keeps its column where it starts inside a verbatim string, an interpolated string that is not raw, or a comment that spans lines, as a line `two */ var t = """` does behind the end of a comment opened on an earlier line, whose raw string literal then keeps every line as written; and it moves as the line of the outer literal's opening quotes moves where it starts inside another raw string literal. Inside a raw string literal, a line does not follow the literal only where it starts in the text of a string literal nested in one of the holes that is not itself a raw string literal, such as a verbatim string, or inside a comment that spans lines, each of which keeps its column; a comment line in column 0 that starts in one of the holes follows the literal as every other line of it does, and does not keep its column as a comment line in column 0 outside a raw string literal does; a line that starts inside a raw string literal nested in a hole follows the innermost raw string literal it starts inside. A line in a hole that starts with `#` is no directive line, since the compiler reads no directive inside an interpolation and reports the `#` as an unexpected character (CS1056): it follows the literal as every other line of it does, and does not keep its column as a directive line does. This differs from FMT-PIPE-035, which moves every line of a raw string literal by the part's shift, only where the literal's opening quotes stand on a line that keeps its column; the layout-only mode and the fixes that use it (SHARED-FIX-013) are not decided here. Where the literal moves, a content line of it that holds only whitespace — any content line, also the first one of an interpolated raw string literal, whose text starts at the start of that line — moves too and loses at most the whitespace it has on a shift to the left, an empty content line, which holds no character, stays empty, and a line that starts in one of its interpolation holes, outside every string literal and comment nested in the hole, and holds only whitespace is a blank line of the code inside the hole: it is written empty, as a blank line of the moved code is. A line that starts inside any other string literal that spans lines — a verbatim string, or an interpolated string that is not raw, in every `$` form, also where the line starts at a hole's `{`, inside a hole, or at the closing quote — or inside a comment that spans lines, and inside no raw string literal nested in it, MUST keep its column and the whitespace in front of it as written, whatever stands behind the string or the comment on that line, also code. A string or a comment moves only with its first line, which is classified as every other line. A line of disabled text is not decided here: RH7004-007 and RH3004-009 withhold those fixes for it. For a member or an accessor that a fix moves, a line inside a string literal or a comment that spans lines, and a line of disabled text, cannot move without changing its content (SHARED-FIX-003), also where it starts at a hole or at the closing quote of an interpolated string; where such a string or comment would have to move with the lines that shift, the fix is withheld, as SHARED-ORDER-010 states. Line breaks the fix creates around the moved code, and those it moves, follow SHARED-FIX-008, which withholds such a move where the moved code holds a line break other than the detected line ending. The separators in front of and behind it, at its old and at its new position, follow SHARED-ORDER-002. Code the fix creates around the moved code, such as the header and the braces of a new block, is laid out as the formatter lays it out. The bullet covers members, accessors, and region blocks that a fix moves, and statements that a fix wraps into a new block, such as the following statements of a `using` declaration (RH7004) or the embedded statement of an `if`, `else`, or loop that a brace fix encloses. It does not cover an expression that a fix turns into a new statement, such as the `return` statement of an expression body converted to a block, which is the node the fix replaces, nor a using block that a fix rewrites, whose group separators are the subject of the using-directive rules. Nor does it cover the parts of a construct that a fix lays out through the formatter and writes back with their own code; SHARED-FIX-013 and FMT-PIPE-035 state how their lines move.
- **Shared line.** When the member a fix changes shares its line with another member of the same member list after the fix, the changed member MUST get its own line and the other member MUST start on the next line; the lines the fix edits are laid out as the formatter lays them out. When the other member comes first on the line, the changed member starts on the next line. Around a member that has its line to itself after the fix, the line breaks and blank lines stay as SHARED-FIX-006 states. The closing brace of the member list, where it stands behind the changed member, is separated as *The closing brace of the list* below states. The conditions below decide this for the fixes the first of them names, and not the member list around it; the spec of a rule may state its own handling for its fix, as SHARED-ATTR-026 and SHARED-ATTR-032 do for the attribute-placement fixes and RH7101-004 for the fix that splits a field declaration. They are stated here once, and the specs of the fixes refer to them:
  - *The fixes it applies to.* The bullet applies to the fixes of RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3209, RH3210, RH5110, RH5113, RH5401, RH5404, RH5408, and RH5412 to RH5419, and to the fix of RH5111 where the code it changes is a property declaration; these are the fixes that lay out the member. It applies to no other fix: under every other fix, the members on the changed member's lines and the closing brace behind it MUST stay where they are, also where they share a line with it, unless the rule's spec states its own handling, as SHARED-ATTR-026, SHARED-ATTR-032, and RH7101-004 do. As explanation only, the fixes that keep the shared line include the spacing fixes, such as those of RH6023 and RH6024, which change the whitespace in a gap; a rename, such as the RH4106 fix, which changes the text of a token; the RH5111 fix on a variable declarator of a field or on an enum member, which it lays out within a larger node (*Changed code formatted within a larger node*); the fixes of RH5105, RH5106, RH5107, and RH5109, which change the line breaks of a parameter list; and the RH7105 fix, which reorders modifiers. The RH3208 fix lays out a local function, which is no member.
  - *Sharing a line.* Two members share a line across the gap between them — the trivia between the last token of the one and the first token of the other — when both tokens stand on one line of the text: no line break lies in the gap, also none inside the text of a comment. The gap may be empty or hold whitespace and comments; whatever it holds, a gap on one line is separated. Only a token of another member of the same list counts on the other side of the gap: a separator of the list, such as the comma between two enum members, belongs to no member. This bullet decides the gaps on one line of the text; across a gap whose only line break lies inside the text of a multi-line comment, SHARED-FIX-020 withholds the fix.
  - *The line begins with a member.* The fix MUST separate the changed member from another member on its lines only when the line where the changed member's chain starts begins with a member of that list. The line where the chain starts is found from the line on which the changed member starts: where a line does not begin with a member and its first token lies inside another member of the same list that starts on an earlier line, the line on which that member starts takes its place, and so on, until a line begins with a member or its first token lies inside no member of the list that starts on an earlier line; that line is where the chain starts. A line's first token is the token that reaches into the line from an earlier line, such as a multi-line string literal, or, where none does, the first token that starts on the line. A token lies inside a member when it is one of the member's tokens, at any depth: a token of its initializer or expression body, of its body, or of a member nested in it. A line begins with a member when its first token starts the line — no part of an earlier token reaches into the line, and only whitespace and comments whose text starts on that line stand in front of the token — and that token is the first token of the changed member itself or of a member in front of it in the same member list; for a member with attributes, the first token is the `[` of its first attribute list. The tail of a comment that started on an earlier line does not count as a comment in front of the token: a line that begins with such a tail does not begin with a member. A comment is no token, so whether such a line is followed further is decided by the token behind the tail. When the line where the chain starts does not begin with a member, the fix MUST NOT separate the changed member from the members on its lines: they stay where they are, and the changed code is laid out from the column of its first token, as the first bullet states. As explanation only: a line that begins with the continuation of a sibling's wrapped initializer or expression body, a statement or the closing brace of a sibling's body, a member nested in a sibling, or the closing line of a sibling's multi-line string literal is followed to the line on which that sibling starts; a chain starts on a line that does not begin with a member where that line begins with the header and opening brace of a type or namespace written on one line, or with the tail of a multi-line comment in front of the member that starts on it.
  - *Where the separated code starts.* The code behind each line break the fix writes between the members MUST start with the whitespace that stands at the start of the line where the changed member's chain starts, as written, and is laid out from there as the first bullet states.
  - *A comment in the gap.* The line break MUST be written where the trivia that the token in front of the gap owns ends and the trivia that the token behind the gap owns begins. Every comment that the token in front owns stays behind that token on its line, with the whitespace in front of it as written, and whitespace behind the last of them goes, so the line does not end in whitespace; every comment that the token behind owns starts the next line in front of that token, behind the whitespace of the previous condition. As explanation only: a comment that starts behind a token on that token's line, such as `/* c */`, is that token's trailing trivia and stays behind it; a documentation comment, such as `/** c */` where the document is parsed with documentation comments, is the leading trivia of the token behind it, the first token of the member it documents, and goes to the next line with that member, as formatting the document puts it. Where the document is parsed without documentation comments, `/** c */` is an ordinary comment and stays behind the token in front.
  - *The closing brace of the list.* The closing brace of the type, the extension block, or the namespace whose member list holds the changed member is separated from the changed member as a member behind it would be, under every condition above: where it shares its line with the changed member's last token after the fix — the token directly in front of it, across a gap on one line of the text as *Sharing a line* states — and the line where the changed member's chain starts begins with a member, the fix MUST give the brace a line of its own, with the line break placed in the gap as *A comment in the gap* states. This holds whether or not the fix edits the line the brace stands on, as it holds for a member behind the changed member: the RH5110 fix, which moves only a type's constraint clause, also moves the closing brace of the namespace that stands behind the type's closing brace. Across a gap whose only line break lies inside the text of a multi-line comment, the brace does not share the changed member's line, and it MUST stay where it is. Where the token behind a brace so moved, on its line, is the closing brace of the type, the extension block, or the namespace around that one, that brace MUST start a line of its own in the same way, and so on outward. The declaration that owns a brace — the type, the extension block, or the namespace — is a member of the member list around it, and its chain starts on the line that *The line begins with a member* finds with that declaration in the place of the changed member: from the line on which the declaration starts, the line of its first token, the `[` of its first attribute list where it has attributes, through the members of the list that holds the declaration. A brace MUST be moved only where the line where the chain of the declaration that owns it starts begins with a member of the list that holds that declaration. Each brace so moved MUST start with the whitespace that stands at the start of that line, as written, and not with the whitespace of *Where the separated code starts* or of the line on which the opening brace of its list stands. Where that line does not begin with a member, the brace MUST stay where it is, and every brace behind it on its line stays with it; the braces in front of it that this bullet moved keep their own lines. As explanation only: a type that starts on a line that begins with the continuation of a sibling's wrapped initializer or expression body, a statement or the closing brace of a sibling's body, a token of a member nested in a sibling, or the later line of a sibling's multi-line string literal has its chain start on the line on which that sibling's chain starts, so its brace moves, in the column of that line, as the brace of a type on the line `int _x; class D` moves in the column of `_x`; a type that starts behind the header and opening brace of the type or namespace around it written on one line, or behind the tail of a multi-line comment, and a namespace that starts behind a `using` directive or an assembly attribute on its line, have their chain start on a line that does not begin with a member, so their brace stays. Whatever stands behind the last brace so moved on its line — a member of the list around, a semicolon, a comment — stays behind it. A closing brace that stands behind another member than the changed one, such as the one behind a member that the fix separates from the changed member, stays where it is, and where the chain starts on a line that does not begin with a member, the brace stays behind the changed member as the members do.
- **Removed directive line.** A fix that removes a region or conditional directive line MUST also remove the blank line that the removal leaves at the start of a body, at the end of a body, at the start of the file, or doubled between two lines, and the line breaks it leaves at the end of the file, and MUST NOT insert a blank line. A single blank line that the removal leaves between two lines stays. Where, between two lines, the removal joins blank lines in front of a removed line with blank lines behind it, the blank lines in front of the first removed line stay as written, and those behind it are removed. The start of a body is the line directly below an opening brace, also with a comment behind the brace (SHARED-BLANK-010), except where SHARED-BLANK-011 keeps the blank line there, which is then a blank line between two lines, and its end the line in front of the closing brace, whatever construct the braces belong to: a type, a block, an accessor list, a switch statement, or an initializer. A blank line behind a `case` label is not at a brace; where it is not doubled, it stays. The start of the file is the lines in front of the first line that holds more than whitespace, which the formatter removes (FMT-BLANK-007). The end of the file is the line breaks and blank lines behind the last line that holds more than whitespace, whether that line ends in code, a comment, or a directive of any kind, and the file then ends with that line, without its line break (FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007). The line break in front of that line stays. Where the removed line stands in front of that line instead, the removal leaves nothing at the end of the file, and a line break there stays as written.
- **Blank lines.** The blank lines between the node a fix changes and its neighbours follow SHARED-FIX-006 and the removed-directive bullet above, also where formatting the result would insert or remove one.

Why: A fix that leaves the code it changed in a shape the formatter changes again hands the user a second diff for the same correction, on lines the user has just reviewed, and leaves layout that the layout rules report. A member that shares its line with another member after the fix, and a blank line that a removal leaves at the edge of a body or of the file or next to another blank line, are such shapes, whoever wrote the lines around them. A member separated from its neighbours starts in the column of the member that begins the line where its chain starts, whose whitespace the fix repeats. A member that starts on the last line of the member in front of it, behind that member's end, stands where that member stands: the line on which the member in front starts gives the column that formatting the document gives both. Read on the changed member's own line instead, the condition depended on the fixes already applied — the fix of the member in front gives the next member a line that begins with a member, and a member fixed before it stayed behind it — so the single fixes of chained members gave a result that depended on the order in which the user applied them, and one that differed from the result of Fix All (SHARED-FIX-002); for a chain that starts on a line that begins with a member, taking the line where the chain starts gives that result in any order. The maintainer decided this. When the chain starts on a line that begins with other code — the header of a type or namespace, or the tail of a comment in front of the member — its indentation is not the column of a member, and finding the member's column would repeat the formatter's indentation in the fix. A type written on one line is rare, and RH5404 reports it. A comment between two members on one line does not keep them there: the line break goes where the trivia of the token in front ends and that of the token behind begins, so each comment stays with the token it belongs to, as formatting the document keeps it, and no fix is given up for the comment. Only a fix that lays out the member decides the member's lines. A fix that changes the spaces in a gap, the text of a token, or a node inside the member lays out none of them, so a member on its line is not code its diagnostic names (SHARED-FIX-006), and separating it would be a second edit nobody asked for; the maintainer decided this for a rename, and a fix that changes only a gap or a node inside the member has the same reason. The fixes are named rather than described by that cause: a description by the parts of the declaration a fix changes does not tell a fix that moves a constraint clause, which lays out the member, from one that wraps a parameter list or reorders modifiers, which keeps the line, since all of them change direct children of the declaration; a list is checked fix by fix against the tests of each fix. The closing brace of the list behind the changed member stands where a member behind it would stand: left behind the member's new last line, it is a shape formatting the result changes again. The maintainer decided for the RH5417 fix that such a brace goes to a line of its own, as the member behind does. As for a member behind the changed member, it is the shared line, not the fix's edit, that decides, so the brace moves also where the fix edits another line of the member. A brace ends the declaration that owns it, so it starts in that declaration's column, where formatting the document and the RH5404 fix put it, whatever the column of the changed member's line or of a wrapped head line that holds the opening brace; the column of that head line is a continuation's, and a brace there is reported by RH5204. The declaration is a member of the list around it, so its column is found as the changed member's is, from the line where its chain starts, and only where that line begins with a member. Where the chain starts on a line that begins with other code — the header of the declaration around it written on one line, or the tail of a comment — the whitespace of that line is the column of that other code, and finding the declaration's column would repeat the formatter's indentation in the fix, as it would for the changed member; the brace then stays where it stood before the fix, which is a shape that compiles and that formatting the document completes behind such a header; behind the tail of a comment, the formatter refuses the document (FMT-UNSUP-026), and the brace stays until the author moves the comment. Read on the declaration's own line as it stands instead, whether the brace moves depended on the fixes already applied, as it did for the changed member: the fix of a sibling in front of the declaration gives the declaration a line that begins with it, so a brace fixed after that sibling moved and one fixed before it stayed behind for good, with no diagnostic left to show it, and the single fixes of chained members gave a result that depended on their order (SHARED-FIX-002). Following the declaration's chain gives the brace one result in every order, and it is the column rule the member rule already has, so the brace needs no second one (`sdd/policy.md`, *Special cases do not grow the source*). A brace behind a multi-line comment already starts on another line than the changed member's end, so it is not left behind the member's new last line. A brace directly behind a moved brace ends the declaration around that one, for the same reason, and a member behind a moved brace belongs to another list than the changed member and stays where it is, as code outside the changed member's list does. The blank lines between the changed node and its neighbours stay a layout the author chose: a blank line inserted or removed only because the formatter would want it is a decision the diagnostic did not name. Code that a fix moves is code the author wrote and laid out, and its layout is not what the diagnostic names: reformatting it on the way hides the move in a diff of layout changes nobody asked for, as formatting the code around a changed node would (SHARED-FIX-006), while the formatter and the layout rules still correct it on their own. Its indentation has to follow, because the same lines at the old depth would be misindented at the new one, and the separators belong to the positions, not to the code that moves between them. Whitespace on a blank line is no indentation of any code: it is trailing whitespace the layout rules report, so a moved blank line is written empty rather than shifted or kept. The whitespace at the start of a later line of a verbatim or interpolated string is part of its value, a line in a hole of an interpolated string is decided with the string as a whole, as the formatter decides it, and the later lines of a delimited comment are its text, so they keep their columns, as the formatter keeps them in a part it does not lay out (FMT-PIPE-035); the lines of a raw string literal are bound to its closing quotes, so moving all of them by the same number of columns keeps its value, and they move as the line of its opening quotes moves, so the literal stays one piece with its first line: where that line keeps its column, moving the other lines would leave the literal misaligned under its opening quotes, a result RH5202 reports although the code the fix wrapped was laid out correctly. Classifying a line by the string or comment it starts in, not by what follows on the line, gives each line one outcome with a cheap check of the trivia and tokens it starts in. The maintainer decided this for the RH7004 fix and the block body of the RH3004 fix; a member or an accessor move keeps withholding (SHARED-ORDER-010).

Example — the RH5101 fix:

```csharp
class C
{
    void N()
    {
        M(
            {|RH5101:"""
            a
            """|},
            2);
    }

    void M(string s, int i)
    {
    }
}
```

```csharp
class C
{
    void N()
    {
        M("""
          a
          """,
          2);
    }

    void M(string s, int i)
    {
    }
}
```

The raw string literal moves onto the line of the opening parenthesis, and its content and its closing quotes are at the column that formatting the document gives them, under the opening quotes. Formatting the result changes nothing in the argument list.

Example — a shared line, for RH5417:

```csharp
class C
{
    void M() {|RH5417:{|} } int _x;

    int _y; void P() {|RH5417:{|} }

    int N() {|RH5417:{|} return 1; }
}
```

```csharp
class C
{
    void M()
    {
    }
    int _x;

    int _y;
    void P()
    {
    }

    int N()
    {
        return 1;
    }
}
```

After the fix, the closing brace of `M` would share its line with `_x`, so `_x` starts on the next line. `P` would share its line with `_y`, which comes first, so `P` starts on the next line. `N` has its line to itself, and the blank line above it stays.

Example — a shared line across a comment, for RH3202:

```csharp
class C
{
    int _a; int M() {|RH3202:=> 1|}; /* c */ int _b;

    int _c; /* d */ int N() {|RH3202:=> 2|};
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — a documentation comment in the gap, for RH3202, where the document is parsed with documentation comments:

```csharp
class C
{
    int _a; int M() {|RH3202:=> 1|}; /** c */ int _b;

    int _c; /** d */ int N() {|RH3202:=> 2|};
}
```

```csharp
class C
{
    int _a;
    int M()
    {
        return 1;
    }
    /** c */ int _b;

    int _c;
    /** d */ int N()
    {
        return 2;
    }
}
```

Each documentation comment belongs to the member behind it and starts the next line with that member. No blank line is inserted in front of it, although formatting the result would insert one.

Example — an ordinary comment and a documentation comment in one gap, for RH3202, where the document is parsed with documentation comments:

```csharp
class C
{
    int M() {|RH3202:=> 1|}; /* c */ /** d */ int _b;
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — a member behind the end of the members in front of it, for RH3202:

```csharp
class C
{
    int P
        => 1; int Q
        => 2; int R() {|RH3202:=> 3|}; int S => 4;
}
```

```csharp
class C
{
    int P
        => 1; int Q
        => 2;
    int R()
    {
        return 3;
    }
    int S => 4;
}
```

The line on which `R` starts begins with the expression body of `Q`, which starts on an earlier line; that line begins with the expression body of `P`, which starts on the line above it, and that line begins with the member `P`. The chain starts there, so `R` gets lines of its own in the column of `P`'s line, and `S` starts the next line. `Q` stays behind `P`: the fix separates only the changed member.

Example — the order of the single fixes, for RH3202:

```csharp
class C
{
    int P()
        {|RH3202:=> 1|}; int Q()
        {|RH3202:=> 2|}; int R() {|RH3202:=> 3|};
}
```

The fix on `Q`, applied first, gives:

```csharp
class C
{
    int P()
        => 1;
    int Q()
    {
        return 2;
    }
    int R() => 3;
}
```

and the fixes on `P` and `R` then give:

```csharp
class C
{
    int P()
    {
        return 1;
    }
    int Q()
    {
        return 2;
    }
    int R()
    {
        return 3;
    }
}
```

which is what applying the three fixes one after another in document order gives, and what Fix All gives.

Example — the closing brace of a sibling's body, the closing line of a sibling's raw string literal, and a token of a member nested in a sibling begin the line, for RH3202:

```csharp
class C
{
    void P()
    {
    } int Q() {|RH3202:=> 2|};

    string _s = """
        a
        """; int R() {|RH3202:=> 3|};

    class D
    {
        int _x; } int S() {|RH3202:=> 4|};
}
```

```csharp
class C
{
    void P()
    {
    }
    int Q()
    {
        return 2;
    }

    string _s = """
        a
        """;
    int R()
    {
        return 3;
    }

    class D
    {
        int _x; }
    int S()
    {
        return 4;
    }
}
```

`_x` is a member of `D`'s list, not of the list of `S`, so the line of `S` does not begin with a member; `_x` lies inside `D`, which starts on an earlier line, and the line of `D` begins with a member.

On the other side, a chain that starts on the header of a type written on one line, for RH3202:

```csharp
class C { int P
    => 1; int Q() {|RH3202:=> 2|}; int R => 3; }
```

```csharp
class C { int P
    => 1; int Q()
          {
              return 2;
          } int R => 3; }
```

The line of `Q` begins with the expression body of `P`, which starts on the line above; that line begins with the header of `C`, which is no member of the list, so the members stay where they are. On the same side, a line that begins with the tail of a comment that started on the line above, in front of the changed member, for RH3202:

```csharp
class C
{
    int _a; /* a
       b */ int Get() {|RH3202:=> _a|}; int _y;
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Across the boundary, the token behind the tail of a comment belongs to the member in front, for RH3202:

```csharp
class C
{
    int _a; int P /* a
       b */ => 1; int Q() {|RH3202:=> 2|};
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — a fix that changes only a gap lays out no member, for RH6024:

```csharp
class C
{
    int _a = 1{|RH6024:+|}2; int _b;

    int _c = 3{|RH6024:+|}4; }
```

```csharp
class C
{
    int _a = 1 + 2; int _b;

    int _c = 3 + 4; }
```

The fix changes only the two gaps next to each `+`, so `_b` stays behind `_a`, and the closing brace behind `_c`, although formatting the document would put each on a line of its own.

Example — a fix that lays out a variable declarator lays out no member, and one that lays out a property does, for RH5111:

```csharp
class C
{
    private int {|RH5111:_b =
        1|}; private int _a;

    {|RH5111:public int P { get; } =
        1;|} private int _c;
}
```

```csharp
class C
{
    private int _b = 1; private int _a;

    public int P { get; } = 1;
    private int _c;
}
```

The initializer of `_b` belongs to its variable declarator, which the fix lays out within the field declaration, so `_a` stays on its line. The initializer of `P` belongs to the property declaration, which the fix lays out, so `_c` starts the next line.

Example — the closing brace of the list, for RH5417:

```csharp
class C
{
    int _a; void M() {|RH5417:{|} } }
```

```csharp
class C
{
    int _a;
    void M()
    {
    }
}
```

The closing brace of `C` shares its line with the end of `M` after the fix, so it starts the next line, in the column of the line on which `C` starts.

Example — several closing braces behind the changed member, and the brace of a type whose opening brace stands on its head line, for RH5417:

```csharp
namespace N
{
    class C
    {
        void M() {|RH5417:{|} } } }
```

```csharp
namespace N
{
    class C
    {
        void M()
        {
        }
    }
}
```

```csharp
class C {
    void M() {|RH5417:{|} } }
```

```csharp
class C {
    void M()
    {
    }
}
```

```csharp
class C : System.Exception,
    System.IDisposable {
    public void Dispose() {|RH5417:{|} } }
```

```csharp
class C : System.Exception,
    System.IDisposable {
    public void Dispose()
    {
    }
}
```

Each brace starts the line behind the one in front of it, in the column of the line where the chain of the declaration that owns it starts, here the line on which that declaration starts: the brace of `C` in column 4 and the brace of `N` in column 0. In the second and the third document the brace of `C` starts in column 0, where the line `class C` starts; in the third, the line that holds the opening brace starts in column 4, a column the brace does not take.

Example — a comment in the gap and code of the list around behind the moved brace, for RH5417, and a brace on a line the fix does not edit, for RH5110:

```csharp
class C
{
    void M() {|RH5417:{|} } /* c */ }
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

```csharp
class C
{
    class D
    {
        void N() {|RH5417:{|} } } int _x; }
```

```csharp
class C
{
    class D
    {
        void N()
        {
        }
    } int _x; }
```

```csharp
namespace N
{
    class D<T> {|RH5110:where|} T : class
    {
        T _x;
    } }
```

```csharp
namespace N
{
    class D<T>
        where T : class
    {
        T _x;
    }
}
```

The closing brace of `D` starts a line of its own; `int _x;` is a member of the list of `C`, not of the list of `D` that holds `N`, so it stays behind that brace with the closing brace of `C`, although formatting the document would put each on a line of its own. The RH5110 fix edits only the line of `D`'s header, and the closing brace of `N` shares its line with the closing brace of `D`, the last token of `D`, so it starts a line of its own.

On the other side, a closing brace behind another member than the changed one, a chain that starts on the header of a type written on one line, and a brace behind a multi-line comment, for RH5417:

```csharp
class C
{
    void M() {|RH5417:{|} } int _x; }
```

```csharp
class C
{
    void M()
    {
    }
    int _x; }
```

```csharp
class C { void M() {|RH5417:{|} } }
```

```csharp
class C { void M()
          {
          } }
```

```csharp
class C
{
    void M() {|RH5417:{|} } /* a
    b */ }
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

In the first document the closing brace stands behind `_x`, which the fix separates from `M`, so it stays behind `_x`. In the second the line of `M` begins with the header of `C`, so neither the members nor the brace are separated.

Example — the line on which the owner of a moved brace starts, for RH5417:

```csharp
class C
{
    int _x; class D
    {
        void N() {|RH5417:{|} } }
```

```csharp
class C
{
    int _x; class D
    {
        void N()
        {
        }
    }
}
```

```csharp
class C
{
    int _a = 1 +
        2; class D
    {
        void N() {|RH5417:{|} } }
```

```csharp
class C
{
    int _a = 1 +
        2; class D
    {
        void N()
        {
        }
    }
}
```

```csharp
class C { class D
    {
        void N() {|RH5417:{|} } }
```

```csharp
class C { class D
    {
        void N()
        {
        } } }
```

```csharp
namespace N { class C
{
    class D
    {
        void M() {|RH5417:{|} } } } }
```

```csharp
namespace N { class C
{
    class D
    {
        void M()
        {
        }
    } } }
```

In the first document the line on which `D` starts begins with `_x`, a member in front of `D` in the list of `C`, so the chain of `D` starts there, the brace of `D` starts a line of its own in the column of that line, and the brace of `C`, whose line begins with `C`, follows. In the second that line begins with `2`, a token of the initializer of `_a`, which starts on an earlier line, so the chain of `D` starts on the line of `_a`, which begins with `_a`: the brace of `D` moves in the column of that line, and the brace of `C` follows. In the third the line of `D` begins with the header of `C`, which lies in no member of the list of `C`, so the chain of `D` starts on a line that does not begin with a member: the brace of `D` stays behind the end of `N`, and the brace of `C` stays behind it. In the fourth the line of `D` begins with `D`, so its brace moves; the line of `C` begins with the header of `N`, so the brace of `C` stays behind the moved brace with the brace of `N`.

Example — the order of the single fixes on a chain, for RH5417:

```csharp
class C
{
    void K(
        int a) {|RH5417:{|} } class D
    {
        void N() {|RH5417:{|} } } }
```

```csharp
class C
{
    void K(int a)
    {
    }
    class D
    {
        void N()
        {
        }
    }
}
```

Fixing `K` first separates `D` onto a line of its own, and the fix of `N` then moves the brace of `D` in the column of that line. Fixing `N` first finds the chain of `D` on the line of `K`, whose whitespace is the same, so the brace of `D` moves to the same column, and the fix of `K` then separates `D` behind it. Both orders give the result above, as Fix All does (SHARED-FIX-002).

Example — a removed region at the start and at the end of a body, for RH7310:

```csharp
class C
{

    {|RH7310:#region Fields|}
    #endregion // Fields
    int _a;

    {|RH7310:#region Methods|}

    #endregion // Methods
}
```

```csharp
class C
{
    int _a;
}
```

Removing the `Fields` region leaves a blank line at the start of the body, and removing the `Methods` region leaves one at its end; both go.

Example — a removed region below a brace with a comment behind it that spans lines, for RH7303:

```csharp
class C
{
    void M(int a)
    { /* a
         b */

        {|RH7303:#region R|}

        a++;

        {|RH7303:#endregion // R|}
    }
}
```

```csharp
class C
{
    void M(int a)
    { /* a
         b */
        a++;
    }
}
```

The line below the comment's last line is the line directly below the brace, so the blank line the removal leaves there goes.

Example — the blank line in front of the removed region stays where SHARED-BLANK-011 keeps it, and the one behind the region goes, for RH7303:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c

        {|RH7303:#region R|}

        {|RH7303:#endregion // R|}

#pragma warning disable CS0168
        a++;
    }
}
```

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c

#pragma warning disable CS0168
        a++;
    }
}
```

Example — a removed region on the last lines of a file, for RH7310. The input ends behind `#endregion`:

```csharp
class C
{
}

{|RH7310:#region Types|}

#endregion
```

```csharp
class C
{
}
```

The result ends with the `}`, without a line break. A line break behind the `#endregion` of the input gives the same result.

Example — a directive in front of the removed region, for RH7310:

```csharp
class C
{
}

#pragma warning restore CS1591 // end

{|RH7310:#region Types|}

#endregion
```

```csharp
class C
{
}

#pragma warning restore CS1591 // end
```

The result ends with `// end`, without a line break, as it ends with the `}` in the example above. With `#if A` and `#endif` in place of the `#pragma` line, the result ends with the `#endif`.

Example — a directive behind the removed region, for RH7310:

```csharp
class C
{
}

{|RH7310:#region Types|}
#endregion

#pragma warning restore CS1591
```

```csharp
class C
{
}

#pragma warning restore CS1591
```

The removal leaves nothing at the end of the file, so a line break behind the `#pragma` line stays when the input has one.

Example — a removed region on the first lines of a file, for RH7310:

```csharp
{|RH7310:#region Types|}

#endregion

class C
{
}
```

```csharp
class C
{
}
```

Example — a removed region between two members, for RH7310:

```csharp
class C
{
    const int A = 1;

    {|RH7310:#region Fields|}
    #endregion // Fields
    static int s_b;

    {|RH7310:#region Methods|}

    #endregion // Methods

    int _c;
}
```

```csharp
class C
{
    const int A = 1;

    static int s_b;

    int _c;
}
```

Removing the `Fields` region leaves one blank line between `A` and `s_b`, which stays. Removing the `Methods` region leaves two blank lines between `s_b` and `_c`, of which one goes.

Example — a removed region between two statements, for RH7303:

```csharp
class C
{
    void M()
    {
        var x = 1;
        {|RH7303:#region Work|}
        x++;
        {|RH7303:#endregion // Work|}
        x--;
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = 1;
        x++;
        x--;
    }
}
```

No blank line is left by the removal, and none is inserted, although formatting the result would insert one after `var x = 1;`.

Example — a comment that touches the changed code stays as written, and one inside it gets its space, for RH3202. RH5104 reports neither comment: the first documents the method, and the second stands in an interpolated string that spans lines:

```csharp
class C
{
    /** b */int N(int a) {|RH3202:=> Offset(a)|};

    string M(int a) {|RH3202:=> $"""
        {Offset(a/* c */)}
        """|};

    static int Offset(int value)
    {
        return value;
    }
}
```

```csharp
class C
{
    /** b */int N(int a)
    {
        return Offset(a);
    }

    string M(int a)
    {
        return $"""
                {Offset(a /* c */)}
                """;
    }

    static int Offset(int value)
    {
        return value;
    }
}
```

In

```csharp
class C
{
    /* b */int N(int a) {|RH3202:=> Offset(a/* c */)|};// d

    static int Offset(int value)
    {
        return value;
    }
}
```

RH5104 reports all three comments, and no code fix is offered (SHARED-FIX-017).

Example — moved code keeps its layout, for RH7309:

```csharp
using System;

public class C : IDisposable
{
    #region IDisposable

    public void Dispose() { }

    #endregion // IDisposable

    {|RH7309:#region Fields|}

    private int _a;


    private int _b;

    #endregion // Fields
}
```

```csharp
using System;

public class C : IDisposable
{
    #region Fields

    private int _a;


    private int _b;

    #endregion // Fields

    #region IDisposable

    public void Dispose() { }

    #endregion // IDisposable
}
```

The two region blocks change places as they were written: the two blank lines between `_a` and `_b` and the braces of `Dispose` on its line stay, although formatting the result would change both.

Example — changed code formatted within a larger node, for RH5111: the examples under RH5111-004, where an enum member keeps the column of its line, a documentation comment behind the member in front of it stays on that line, and the wrapped argument of a declarator's value stays under the argument it is aligned to.

Example — moved code is only re-indented, for RH7004:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        s.Flush( );
        var n = 1;
        return;
    }
}
```

```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
            s.Flush( );
            var n = 1;
            return;
        }
    }
}
```

The statements that move into the new block are indented one level deeper and otherwise stay as written: the spaces inside `Flush( )` stay, and no blank line is inserted between them. The `using` statement the fix creates, with its braces, is laid out as the formatter lays it out.

Example — the continuation line of a moved statement moves with it, for RH7004:

```csharp
using System.IO;

class C
{
    int M(int a, int b)
    {
        {|RH7004:using|} var s = new MemoryStream();
        var total = a
            + b;
        return total;
    }
}
```

```csharp
using System.IO;

class C
{
    int M(int a, int b)
    {
        using (var s = new MemoryStream())
        {
            var total = a
                + b;
            return total;
        }
    }
}
```

Every moved line moves four columns to the right, `+ b` included, although formatting the result would align it under `a`.

Example — a comment in column 0 and directive lines among the moved statements, for RH7004:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
#pragma warning disable CS0219
        var unused = 1;
#pragma warning restore CS0219
        #region Work
        s.Flush();
        #endregion
//        s.Close();
        s.Flush();
    }
}
```

```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
#pragma warning disable CS0219
            var unused = 1;
#pragma warning restore CS0219
            #region Work
            s.Flush();
            #endregion
//        s.Close();
            s.Flush();
        }
    }
}
```

The `#pragma` lines and the comment in column 0 keep their column; the `#region` and `#endregion` lines move with the statements.

On the other side, a line that holds code moves, also where a comment in front of the code starts in column 0. For RH7004:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
/* x */ s.Flush();
        s.Flush();
    }
}
```

```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
    /* x */ s.Flush();
            s.Flush();
        }
    }
}
```

The line `/* x */ s.Flush();` holds code, so it is not a comment line: it moves four columns to the right with the other statements.

Example — a region line that can be text of a string in another build, for RH7004: `_s` holds an `@"`, so FMT-PIPE-044 keeps the region lines, and they keep their column:

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
#if NEVER
        #region   Later
        #endregion
#endif
        s.Flush();
    }
}
```

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
        #region   Later
        #endregion
#endif
            s.Flush();
        }
    }
}
```

On the other side, with `"C"` in place of `@"C:\temp"`, the disabled text holds no opening, and the region lines move with the statements:

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = "C";
#endif

    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
#if NEVER
        #region   Later
        #endregion
#endif
        s.Flush();
    }
}
```

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = "C";
#endif

    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
            #region   Later
            #endregion
#endif
            s.Flush();
        }
    }
}
```

Example — the same for an accessor that moves to the left, for RH7107; the region lines keep column 16, while the lines of the `get` accessor move four columns:

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    int _a;

    public int A
    {
        set
        {
            _a = value;
        }
            {|RH7107:get|}
            {
#if NEVER
                #region   Later
                #endregion
#endif
                return _a;
            }
    }
}
```

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    int _a;

    public int A
    {
        get
        {
#if NEVER
                #region   Later
                #endregion
#endif
            return _a;
        }
        set
        {
            _a = value;
        }
    }
}
```

The RH7108 fix does the same with an `add` accessor that it moves in front of `remove`.

Example — the continuation line of a moved member keeps its column, for RH7109:

```csharp
class C
{
    private int _a;
    private readonly int {|RH7109:_b|} = 1
            + 2;
}
```

```csharp
class C
{
    private readonly int _b = 1
            + 2;
    private int _a;
}
```

The field moves into a slot indented as it is, so none of its lines changes its column, although formatting the result would align `+ 2` under `1`. A member indented differently from its slot moves all its lines by the shift of its first token:

```csharp
class C
{
    private int _a;
        private readonly int {|RH7109:_b|} = 1
            + 2;
}
```

```csharp
class C
{
    private readonly int _b = 1
        + 2;
    private int _a;
}
```

### SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code

Where a rule's spec names the construct its fix lays out and that construct's parts under this requirement, the fix MUST lay out the construct as `FormatNodeInDocumentAsync` lays it out in its layout-only mode, with the construct as the target and those parts as its parts (FMT-PIPE-035). Each part then keeps its own code, apart from the line breaks a join removes inside it, and moves as one piece with its first token, apart from a later line laid out from a token that a join moves, which keeps its offset to that token (FMT-PIPE-035), and the construct's own tokens and the gaps around the parts are laid out as the formatter lays out the construct around the parts as they are kept. The lines above each part — the comment, documentation-comment, and directive lines on their own lines between the line in front of the part and the part's first line — stay with the part: they keep their text, apart from the whitespace at the end of a comment's line, and move with it (FMT-PIPE-037), unless the rule's spec states that the formatter lays them out, as RH5303-005 and RH5304-004 do. In particular:

- **A tab in a string or a comment.** A tab that RH5601 does not report (RH5601-002, RH5601-005) MUST NOT withhold the fix, wherever it stands, also in front of a later line of a part, in front of a line above a part, or in front of a part's first token on that token's line (SHARED-FIX-015). It counts as one column, as every whitespace character does, so the fix MUST lay out the construct as it does with a space in place of the tab. The tab itself stays where the layout-only mode keeps the text it stands in as written — inside a comment, apart from the end of its lines (FMT-CLEAN-012), or a literal, and in front of a line that keeps its column, such as a later line of a verbatim string, a later line of a comment that spans lines other than a `///` comment, a line of disabled text, and a directive line that FMT-PIPE-044 keeps (FMT-PIPE-035, FMT-PIPE-037). It is written as a space where the formatter writes the whitespace it stands in: in the indentation that the compiler strips from a raw string literal (FMT-RAW-010), wherever in the construct the literal stands and also where it does not move.
- **Line endings.** A line break a part keeps gets the document's line ending, as SHARED-FIX-008 states for a line break a fix keeps in the code it changes.
- **Nested constructs.** A construct inside a part that the same rule reports keeps its code with the part, apart from the line breaks a join removes inside it (FMT-PIPE-035). Where it is still reported after one application of the fix to the outer construct, it stays as written until its own fix runs; a Fix All corrects both in one application (SHARED-FIX-002).

Each rule spec that uses this requirement names its construct and its parts; this requirement specifies the outcome only for those.

Why: The diagnostic of these rules is about the layout of a construct — where its parts start and where its delimiters go — and not about the code inside a part; formatting the parts as well would change code the diagnostic is not about (SHARED-FIX-006). The decisions that depend on the parts belong to the formatter's phases, so the fix leaves them to the formatter's layout-only mode instead of predicting them (FMT-PIPE-035). A tab in a string or a comment is the author's text, or indentation that the compiler strips, so it gives no reason to withhold the fix, and counting it as one column, as every rule counts a character, needs no rule of its own for tabs. The indentation the compiler strips from a raw string literal is written as spaces also in a part that does not move, because one treatment for every literal needs no special case in the formatter, and the value stays; the maintainer decided this. The comment and directive lines above a part go with that part, not with the construct around it, so they keep their text, apart from the whitespace at the end of a comment's line, and move with it, as the part's own lines do (FMT-PIPE-037); a rule whose diagnostic judges the column of a comment above an element, as RH5303 and RH5304 do, has that comment's line laid out instead, because its fix has to correct what it reports (SHARED-FIX-001).

Example — the RH5101 fix keeps the spacing inside an argument:

```csharp
class C
{
    void N()
    {
        M(
            {|RH5101:1+2|},
            3);
    }

    void M(int x, int y)
    {
    }
}
```

```csharp
class C
{
    void N()
    {
        M(1+2,
          3);
    }

    void M(int x, int y)
    {
    }
}
```

Formatting the document would also write `1 + 2`.

Example — an argument that spans lines moves as one piece, for RH5101:

```csharp
using System;

class C
{
    void N(int a, int b, int c)
    {
        M(
            {|RH5101:a+b
                + c|},
            3);
        Q(
            {|RH5101:x =>
            {
                int  y = x;
                return y;
            }|},
            3);
    }

    void M(int x, int y)
    {
    }

    void Q(Func<int, int> f, int i)
    {
    }
}
```

```csharp
using System;

class C
{
    void N(int a, int b, int c)
    {
        M(a+b
              + c,
          3);
        Q(x =>
          {
              int  y = x;
              return y;
          },
          3);
    }

    void M(int x, int y)
    {
    }

    void Q(Func<int, int> f, int i)
    {
    }
}
```

Each argument's first token moves two columns to the left, onto the line of the opening parenthesis, and so does every later line of the argument: `+ c` stays four columns to the right of `a`, and the lambda's body keeps its lines, `int  y = x;` included, with no blank line inserted in front of `return y;`. Formatting the document would align `+ c` under `a` and write `a + b` and `int y = x;`.

Example — a line inside a verbatim string keeps its column, for RH5101:

```csharp
class C
{
    void N()
    {
        M(
            {|RH5101:@"a
b"|},
            2);
    }

    void M(string s, int i)
    {
    }
}
```

```csharp
class C
{
    void N()
    {
        M(@"a
b",
          2);
    }

    void M(string s, int i)
    {
    }
}
```

On the other side, the lines of a raw string literal move with its first line, as the RH5101 example under SHARED-FIX-007 shows.

Example — the statements of a block keep their own code, for RH5403:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0) {|RH5403:{|} int  y = a; a++; }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            int  y = a;
            a++;
        }
    }
}
```

Formatting the document would also write `int y = a;` and insert a blank line in front of `a++;`.

Example — a nested construct of the same rule, for RH5403:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0) {|RH5403:{|} if (a > 1) {|RH5403:{|} a++; } }
    }
}
```

One application of the fix to the outer block gives

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            if (a > 1) {|RH5403:{|} a++; }
        }
    }
}
```

in which the inner block is still reported; the fix of that diagnostic, or a Fix All over both, gives

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            if (a > 1)
            {
                a++;
            }
        }
    }
}
```

Example — the comment above an element of a collection expression moves with the element, for RH5305. The element `2` moves thirteen columns to the right, and `// c` with it; the blank line in front of `// c`, between the comma and the element, is the formatter's:

```csharp
class C
{
    int[] M() => {|RH5305:[1,
            // c
        2]|};
}
```

```csharp
class C
{
    int[] M() => [
                     1,

                         // c
                     2
                 ];
}
```

Formatting the document would put `// c` in the column of `2`.

Example — a comment line above the construct's first token stays as written, for RH5308, whose construct is the conditional and whose first token is the first token of the condition:

```csharp
class C
{
    int M(bool a)
    {
        return
         // c
            a {|RH5308:?|}
                1 : 2;
    }
}
```

```csharp
class C
{
    int M(bool a)
    {
        return
         // c
            a
                ? 1
                : 2;
    }
}
```

Example — `→` marks a tab. A tab in front of the later lines of a verbatim string, for RH5102. The line stays as written:

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N{|RH5102:(1, @"x
→y",
                     3)|};
    }
}
```

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N(1,
          @"x
→y",
          3);
    }
}
```

Example — `→` marks a tab. A raw string literal indented with tabs, for RH5102. The literal moves with its argument, its indentation is written as spaces, and its value stays `x`:

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N{|RH5102:(1, """
→→x
→→""",
                     3)|};
    }
}
```

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N(1,
          """
          x
          """,
          3);
    }
}
```

Example — `→` marks a tab. A tab in front of a later line of a `/* */` comment above a member, for RH5404. The line is the comment's text and stays as written:

```csharp
class {|RH5404:K|} { int _a;
 /* a
→b */
 int _b; }
```

```csharp
class K
{
    int _a;
    /* a
→b */
    int _b;
}
```

### SHARED-FIX-008 — A fix keeps the document's line ending

A code fix MUST write the line ending FMT-PIPE-007 detects for the document: every line break the fix creates or keeps in the code it changes MUST be that line ending. The code it changes is the span the fix replaces, rewrites, or moves, its trailing trivia included; a line break the fix keeps in that span, such as one inside code it moves (SHARED-FIX-007), keeps its position and gets that line ending. A line break outside that span, such as the one that ends the line of a change that ends within the line, is not in the scope of the fix and is not covered by this requirement. In a document whose line breaks are CRLF, as in one whose line breaks are LF, the detected line ending is the one the document already uses. A lone `\r` counts as `\n` in that detection, so in a document whose line breaks are all a lone `\r`, every line break the fix creates or keeps in the code it changes MUST be `\n`. A line break inside a literal or inside disabled text — the code that an `#if`, `#elif`, or `#else` branch excludes — is content under SHARED-FIX-003 and stays as it is, also in the code the fix changes, and so does the line break that ends a directive line FMT-PIPE-044 keeps. A line break inside a `/* */` comment in code that the fix formats through the formatter gets the detected line ending like one of the code (FMT-EOL-005); in code that a fix changes without the formatter, it stays as it is. Which line breaks count when deciding which line ending the document uses, FMT-PIPE-007 states: those inside a comment do, also where the fix does not change them, those inside a literal do not, and those inside disabled text do unless FMT-PIPE-043 keeps the text because it can hold a string that spans lines. The line break that ends a line of disabled text is inside it, that of its last line included. The line break that ends a directive's line is not, also between two pieces of disabled text: it is a line break of the code, so it counts in that detection wherever it stands in the document, and it gets the detected line ending where it lies in the code the fix changes, unless FMT-PIPE-044 keeps the directive's line as written: it then neither counts nor changes.

A fix that moves code as SHARED-FIX-007 (*Moved code*) states without laying it out through the formatter — a member or an accessor move of the ordering rules (SHARED-ORDER-009), the RH7004 fix, the block-body path of the RH3004 fix, the brace fixes of SHARED-BRACE-002, and the RH7309 fix, which moves region blocks (RH7309-007) — MUST write every line break it creates, such as the line breaks around the braces of a new block, as the detected line ending, never as the line break of a nearby line. It MUST NOT be offered when the code it moves or rewrites holds any line break other than the detected line ending, also one inside a literal, inside the text of a comment, or inside disabled text. The diagnostic is still reported. In a document whose line breaks are all a lone `\r`, the detected line ending is `\n`, so such a fix is withheld wherever the code it moves or rewrites holds a line break; a swap of accessors within one line (SHARED-ORDER-009) moves no line break and is still offered. A document whose line breaks are all LF, or all CRLF, keeps these fixes.

The fixes of RH7201 to RH7207 MUST NOT be offered either when the using block they rewrite holds a line break other than the detected line ending; SHARED-USING-012 names the span that is checked and shows both sides. They run only the formatter's using-directive phase, which writes the line breaks it creates in the detected line ending and keeps those of the directives and comments it moves (FMT-PIPE-030).

Why: A fix that introduces the other line ending leaves the file with mixed line endings, which the formatter then rewrites. Detecting the line ending as the formatter does makes a fix and the formatter write the same line ending into the same document, `\n` in a document whose line breaks are all a lone `\r`. A line break the fix keeps in the code it changes is part of the lines it rewrites, so it gets the same line ending as the ones it creates; one rule for both leaves no line of the changed code with a line ending the fix would not write. A fix that moves lines without the formatter keeps them as written, so rewriting a foreign line break inside them would be the one change of layout such a move makes; a document with mixed line endings, or with lone `\r` line breaks, is rare, and the formatter normalizes it (FMT-PIPE-007), so such a move is withheld for it with a cheap check of the line breaks in the span it moves or rewrites, its trailing trivia included. Disabled text is code of another build, and a fix does not work out what another build compiles (SHARED-FIX-009): a line break in it can lie inside a string literal there, so rewriting it could change what that build does, and the formatter rewrites it only in a whole document that holds no such literal there (FMT-PIPE-043). The check counts every line break of the span, also one inside a literal, a comment, or disabled text: telling those apart from the line breaks of the code would need more than a cheap check of the span's text, and such a line break in a mixed document is rarer still.

Example — the RH5405 fix in a document whose line breaks are all CRLF:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a) {|RH5405:M(a, b);|}
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            M(a, b);
        }
    }
}
```

Every line break of the result is CRLF, including the three the fix creates. In a document whose line breaks are all LF, the same fix creates LF line breaks. In a document whose line breaks are all a lone `\r`, the fix is not offered, because the code it moves holds the lone `\r` behind the body (SHARED-BRACE-003).

Example — disabled text inside the code the fix changes, for RH5403, in a build that does not define `NEVER` (`␍` marks a `\r`: every line without it ends in LF). The document's line breaks are CRLF, except those behind `M(a, a);`, `M(b, b);`, `#endif`, and `M(a, b);`:

```csharp
class C␍
{␍
    void M(bool a, bool b)␍
    {␍
        if (a) {|RH5403:{|} M(b, a); }␍
        else␍
        {␍
#if NEVER␍
            M(a, a);
            M(b, b);
#endif
            M(a, b);
        }␍
    }␍
}␍
```

```csharp
class C␍
{␍
    void M(bool a, bool b)␍
    {␍
        if (a)␍
        {␍
            M(b, a);␍
        }␍
        else␍
        {␍
#if NEVER␍
            M(a, a);
            M(b, b);
#endif␍
            M(a, b);␍
        }␍
    }␍
}␍
```

The fix changes the whole `if` statement. The two line breaks inside the disabled text stay LF; the one behind `#endif` and the one behind `M(a, b);` are line breaks of the code and become CRLF. The same holds with the two line endings exchanged. The RH4106 fix leaves an LF line break behind `return 0;` in the `#if NEVER` example of SHARED-FIX-003 as it is too, in a document whose other line breaks are CRLF.

Example — disabled text inside code a fix moves without laying it out, for RH7107, in a build that does not define `NEVER`. The move of the `get` accessor crosses the `set` accessor, whose body holds a balanced conditional pair (SHARED-ORDER-006). In a document whose line breaks are CRLF, except the one behind `_a = 1;`, which is LF,

```csharp
class C
{
    private int _a;

    int P
    {
        set
        {
#if NEVER
            _a = 1;
#endif
            _a = value;
        }
        {|RH7107:get|}
        {
            return _a;
        }
    }
}
```

is reported, and no code fix is offered. With every line break CRLF, the fix is offered:

```csharp
class C
{
    private int _a;

    int P
    {
        get
        {
            return _a;
        }
        set
        {
#if NEVER
            _a = 1;
#endif
            _a = value;
        }
    }
}
```

Example — a moved field holds a line break other than the detected one, for RH7109. In a document whose line breaks are CRLF, except the line break behind `=`, which is LF,

```csharp
class C
{
    private int _a;
    private readonly int {|RH7109:_b|} =
        1;
}
```

is reported, and no code fix is offered. With every line break CRLF, the field moves in front of `_a`, and every line break of the result is CRLF. The same holds for the RH7004 fix where a moved statement holds an LF line break in a CRLF document, and for every such move in a document whose line breaks are all a lone `\r`.

Example — directive lines that can be text of a string in another build, for RH5103: the eight `\r\n` that end the directive lines and the one behind the `@"` do not count (FMT-PIPE-007), so the document's line ending is `\n`, and the fix writes it:

```csharp
class C
{
#if NEVER
    string _s = @"␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#region B␍
#endregion // B␍
";
#endif
    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }
}
```

```csharp
class C
{
#if NEVER
    string _s = @"␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#region B␍
#endregion // B␍
";
#endif
    void M(int a, int b)
    {
        a++;
        b++;
    }
}
```

### SHARED-FIX-009 — A fix does not work out another build configuration

A code fix MUST NOT work out what another build configuration compiles in order to show that it is safe there (SHARED-FIX-003, *Build configurations*). It MUST NOT evaluate the condition of an `#if` or `#elif`, combine the branches of several conditional groups into one configuration, or assemble a declaration, a statement, or an expression from parts that an excluded branch and the active code, or several branches, write. Where a fix could show that it keeps every build configuration intact only by such a reading, it MUST be withheld; the diagnostic is still reported (SHARED-FIX-003).

A fix that reads the text of an excluded branch MUST read it so that the reading can only withhold: what an excluded branch holds never makes the fix offer a change that it would not offer without that branch.

- It reads only what the branch holds whole — whole member declarations, whole statements, whole attribute lists or accessors, or the names in the branch — and counts each of them as present at its position, in every build, whether or not some build compiles it together with the code around it, such as a name that SHARED-FIX-003's RH4106 example looks for.
- When its safety would depend on what an excluded branch makes of code outside it — a modifier, a type, an initializer, an accessor, or a body that the branch shares with code outside it, a brace that the branch opens or closes for code outside it, or a conditional group that a branch of another group holds — the fix is withheld.

A fix decides which conditional directives withhold it from where the directives stand in the syntax tree — the token whose leading trivia holds each directive, and the construct that token begins or ends — never from their conditions. A directive whose place that test does not classify withholds the fix.

A fix that reads no excluded code, and that leaves every conditional directive and its line in place, is governed by SHARED-FIX-003 and SHARED-DIAG-008 alone; this requirement adds nothing to it, such as RH2001's fix where it is withheld for every conditional directive between a property's modifiers or in front of the type of a property without a modifier (RH2001-009), and for every one in front of a property's first modifier or behind a property without an initializer (RH2001-010).

Each rule's spec states which conditional directives withhold its fix; for the member reordering fixes, this is SHARED-ORDER-008.

Why: A conditional directive is a special case that needs no code fix. Working out the configurations of a document means evaluating conditions and combining branches the way a compiler does for every assignment of the symbols, and every reading short of that misses a build that the fix breaks: a member whose `static`, initializer, or braces come from different branches is a different member in each build. A reported diagnostic without a fix is a supported end state, and the user knows which builds the code serves. A reading that counts whole units as present can only withhold a fix, so a mistake in it stays on the safe side, and a test of where directives stand needs no knowledge of which builds exist.

Example — a member that a branch completes, for RH7109. Without `DEBUG` defined,

```csharp
public class C
{
    private int _a;
    private int _b
#if DEBUG
        = 1
#endif
        ;
    private readonly int {|RH7109:_c|};
}
```

is reported, and no code fix is offered: whether `_b` has an initializer depends on the build, and the fix does not work it out, although no build would change here. Without the `#if` group, the fix moves `_c` in front of `_a`.

Example — a conditional group next to a property, for RH2001: the examples of RH2001-010, where the fix reads no excluded branch and is withheld for every conditional directive in front of the property's first modifier or behind a property without an initializer, also for a group of whole members. The member reordering fixes read no excluded branch either: every conditional directive in the moved or the crossed span withholds them (SHARED-ORDER-008).

### SHARED-FIX-012 — No fix is offered in a document whose text another build compiles as code

A code fix MUST NOT be offered when the document of its diagnostic holds a hiding carrier as FMT-PIPE-033 defines it — a string literal or a delimited comment that spans lines, starts inside a conditional group, and holds a line that another build reads as an `#elif`, `#else`, or `#endif` directive. A fix that changes other documents too, such as a rename, MUST NOT be offered when one of the documents it changes holds a hiding carrier. The diagnostic is still reported (SHARED-FIX-003).

This holds for every code fix, whether it formats through the formatter or changes the text itself, and wherever its edit lies in the document, also in front of the carrier. The fix MUST decide it when it registers, before it offers an action, and by the definition of FMT-PIPE-033, not by a definition of its own. A Fix All, at any scope, MUST leave a document that holds a hiding carrier unchanged, whether it applies fixes it registers one by one or applies them to the document without registering them, and fixes the other documents in its scope as usual.

A string or a comment that only an excluded branch opens is not decided by this requirement, and the fixes stay offered, although a build that compiles that branch reads the code behind the opening as the content of its string or comment. This is a decided gap, not an oversight: in the analyzed build there is no carrier, only disabled text, and finding where the excluded branch's string or comment ends means reading that branch as a compiler would, which SHARED-FIX-009 forbids. The one cheap refusal, any disabled text that holds an opening `@"`, `"""`, or `/*`, would withhold every fix in every document whose `#if DEBUG` branch holds an ordinary verbatim string, which is common code.

Why: A build that excludes the carrier's branch reads the carrier's text from its directive line onward as code, and that code can open a string or a comment whose content is the code behind the carrier, up to a point that only that build's text decides. A fix that edits there changes a string's value or a comment's text in that build (SHARED-FIX-003, *Build configurations*). Finding the point is working out another build configuration (SHARED-FIX-009), and neither the diagnostic's position nor the fix's own edit bounds where a fix writes: a rename reaches every reference, and a move writes where the member lands. So the whole document withholds its fixes. The shape is rare — nobody writes it on purpose — and a reported diagnostic without a fix is a supported end state. A check of the diagnostic's document made once, before any fix registers, keeps the one condition in one place instead of in each fix; a fix that changes other documents checks those when it computes them, by the same definition; and one definition shared with the formatter keeps the fixes and whole-document formatting leaving the same documents alone (FMT-PIPE-033).

Example — RH3004 and RH6024, analyzed in a build with `A` defined:

```csharp
using System;

class C
{
    int M(int a, int b)
    {
#if A
        /*
#else
        var s = @"
        */
        Action c = {|RH3004:delegate|} ()
            {
                Console.WriteLine(1);
            }; //";
#endif
        return a{|RH6024:+|}b;
    }
}
```

Both are reported, and no code fix is offered for either. The comment from `/*` through `*/` starts inside the `#if A` group and holds the line `#else`; in a build without `A`, the lines from `*/` through `//";` are the content of `s`, which the RH3004 fix would change. The RH6024 fix is withheld as well, although the other build's string ends in front of `return`: where it ends is what no fix works out.

Example — the other side: the comment holds directive lines, but no conditional group encloses it, so it is a comment in every build, and the fix is offered:

```csharp
class C
{
    int M(int a, int b)
    {
        /*
#if DEBUG
        Log();
#else
        Trace();
#endif
        */
        return a{|RH6024:+|}b;
    }
}
```

```csharp
class C
{
    int M(int a, int b)
    {
        /*
#if DEBUG
        Log();
#else
        Trace();
#endif
        */
        return a + b;
    }
}
```

Example — the decided gap, analyzed in a build without `B`:

```csharp
class C
{
    int M(int a, int b)
    {
#if B
        var s = @"
#endif
        var x = a{|RH6024:+|}b;
#if B
";
#endif
        return 0;
    }
}
```

is reported, and the fix is offered and writes `var x = a + b;`, although in a build with `B` that line is the content of `s`.

### SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports

A code fix MUST NOT be offered when the document of its diagnostic holds a tab that RH5601 reports (RH5601-001). The diagnostic is still reported. In particular:

- **Where the tab stands.** It does not matter where in the document the tab stands: on a line the fix changes, on another line, or in another member.
- **Every fix but one.** This holds for the code fix of every rule, whatever the fix writes, a rename and the removal of whitespace included. The one exception is the code fix of RH5601 itself. No other fix is excepted.
- **RH5601 turned off.** A tab counts wherever RH5601 would report it if the rule were on. That the rule is turned off for the project, that a `#pragma warning disable RH5601` covers the tab, or that a `[SuppressMessage]` suppresses the diagnostic does not matter.
- **A tab RH5601 does not report.** A tab that RH5601 does not report (RH5601-002, RH5601-005) MUST NOT withhold a fix, wherever it stands. The one exception is the RH5202 fix, for which RH5202-008 states a condition of its own. As explanation only: RH5601 does not report a tab in the text of a literal, in the text of a comment, or in disabled text, but it does report one in front of the `///` of a documentation comment's line, a later line included, one between the words of a preprocessor directive or in front of its comment, and one in the text of a `#region` or `#endregion`, so such a tab withholds the fixes; it does not report one in the text of any other directive, such as the comment behind a `#pragma`, the message of a `#warning`, or the text behind `#:`, and none on a directive line that can be text of a string in another build (RH5601-005).
- **Other documents the fix changes.** Only the document of the diagnostic decides. A tab in another document that the fix changes, such as one in which a rename changes a use of the name, MUST NOT withhold the fix, and the fix leaves that tab as written.
- **Fix All.** A Fix All, at any scope, MUST leave every diagnostic uncorrected whose document holds such a tab, whether it applies fixes it registers one by one or applies them to the document without registering them, and corrects the other diagnostics in its scope as usual. The fix of a diagnostic in another document still changes a document that holds such a tab, as the previous bullet states.

The fix MUST decide this when it registers, before it offers an action, and by RH5601's definition of a reported tab, not by a definition of its own.

Why: The width of a tab depends on the reader's editor, so each fix that writes a line break or an indentation next to one had to decide how many columns it counts, whether it is copied, or whether it withholds the fix, and each fix decided it on its own. One rule for every fix, without a list of the fixes it applies to, makes that question go away: RH5601 reports the tab, its fix replaces every tab it reports, and the other fixes are then offered. The tabs are found by their place in the code and not by the severity of RH5601, because a fix that has to work where RH5601 is off would still need to handle tabs. A tab that RH5601 does not report, such as one in a literal or a comment, is the author's text, or indentation that the compiler strips, so it gives no reason to withhold a fix. The same holds for the text of a directive other than `#region` and `#endregion`: no rule reports the tab and no fix replaces it, so a withheld fix would leave the user a tab to find by hand. A region's name is no exception to be made here: RH5601 reports the tab and its fix replaces it, and a second definition would let the two drift apart. A rename replaces a name in another document and lays out nothing there but a reference it has to qualify, so a tab there does not matter, and the user would not see which document withholds the fix. The maintainer decided this.

In the examples, `→` marks a tab.

Example — RH5103; the tabs stand on a line the fix would not change:

```csharp
class C
{
    void M(int a, int b)
    {
        a++; {|RH5103:a += 2;|}
→→b++;
    }
}
```

is reported, and no code fix is offered. After the RH5601 fix has replaced the two tabs, the RH5103 fix is offered and gives

```csharp
class C
{
    void M(int a, int b)
    {
        a++;
        a += 2;
        b++;
    }
}
```

Example — a rename and the removal of whitespace, for RH4115 and RH6003:

```csharp
class C
{
    int M(int a)
    {
→→int {|RH4115:Local|} = a;

        return Local;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++{|RH6003:→|};
    }
}
```

Both are reported, and no code fix is offered for either.

Example — RH5601 turned off, for RH5103:

```csharp
#pragma warning disable RH5601
class C
{
→int _x;
#pragma warning restore RH5601

    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }
}
```

is reported, and no code fix is offered. RH5601 reports nothing here.

Example — the other side: tabs in literals and comments only, for RH5103. The fix is offered:

```csharp
class C
{
    string _x = "a→b"; // c→d

    string _y = @"
→e";

    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }
}
```

```csharp
class C
{
    string _x = "a→b"; // c→d

    string _y = @"
→e";

    void M(int a, int b)
    {
        a++;
        b++;
    }
}
```

Example — a tab in front of a later line of a documentation comment, for RH8304:

```csharp
class C
{
    /// <summary>
→/// Stops</summary>{|RH8304:<remarks>Remarks</remarks>|}
    void N()
    {
    }
}
```

is reported, and no code fix is offered, because RH5601 reports the tab. After the RH5601 fix has replaced it, the RH8304 fix is offered and gives

```csharp
class C
{
    /// <summary>
    /// Stops</summary>
    /// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

Example — the text behind an `#endregion`, for RH5103:

```csharp
class C
{
    #region A

    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }

    #endregion // A→B
}
```

is reported, and no code fix is offered, because RH5601 reports the tab. The other side: with the tabs in a comment behind the code, in a comment behind a directive, and in the message of a `#warning`, the fix is offered, and the tabs stay:

```csharp
#pragma warning disable CS1591 // c→d
#warning e→f
class C
{
    #region A // B

    void M(int a, int b) // a→b
    {
        a++; {|RH5103:b++;|}
    }

    #endregion // A
}
```

```csharp
#pragma warning disable CS1591 // c→d
#warning e→f
class C
{
    #region A // B

    void M(int a, int b) // a→b
    {
        a++;
        b++;
    }

    #endregion // A
}
```

Example — a tab in a region name that can be text of a string in another build, for RH5103. RH5601 does not report it (RH5601-005), so the fix is offered, and the tab stays:

```csharp
class C
{
#if NEVER
    string _s = @"
#region A→B
#endregion // A→B
";
#endif

    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }
}
```

```csharp
class C
{
#if NEVER
    string _s = @"
#region A→B
#endregion // A→B
";
#endif

    void M(int a, int b)
    {
        a++;
        b++;
    }
}
```

Example — a tab between the words of a directive, for RH5103:

```csharp
#pragma warning→disable CS1591
class C
{
    void M(int a, int b)
    {
        a++; {|RH5103:b++;|}
    }
}
```

is reported, and no code fix is offered, because RH5601 reports the tab.

Example — a tab in another document that the fix changes, for RH4109. The first document holds the diagnostic, the second only a use of the field:

```csharp
class A
{
    public int {|RH4109:count|};
}
```

```csharp
class B
{
→int M(A a)
→{
→→return a.count;
→}
}
```

The fix is offered; it renames the field to `Count` in both documents and keeps the tabs of the second:

```csharp
class A
{
    public int Count;
}
```

```csharp
class B
{
→int M(A a)
→{
→→return a.Count;
→}
}
```

With a tab in front of `public` in the first document, no code fix is offered.

### SHARED-FIX-016 — A tab a fix copies into the code becomes a space

When a code fix starts a line it writes with a copy of the whitespace at the start of another line, it MUST write one space in the copy for each tab that RH5601 would report there (RH5601-001), and MUST copy every other whitespace character as written. The line the whitespace is copied from stays as written, its tabs included. This holds for every code fix, and wherever a requirement says that a fix repeats or copies the whitespace of a line.

The whitespace a fix copies holds a tab only where the line begins inside a comment or a string literal that starts on an earlier line, because every other tab withholds the fix (SHARED-FIX-015). A tab that a fix leaves where it stands, or moves with the line it stands on (SHARED-FIX-007, *Moved code*), is no copy, and this requirement does not cover it.

A tab in front of the `///` of a documentation comment's line is one RH5601 reports, on the first line and on a later one alike (RH5601-001). So it becomes a space in the copy that the RH8303 fix writes in front of the first line of a comment, and in the copy that the RH8304 fix writes in front of a new line of one.

Why: On the line it is copied from, such a tab is part of a comment or a string, which RH5601 does not report; in the copy it would be code, which RH5601 reports. The fix would write what another rule reports, and no other fix would be offered in the file until RH5601's fix has run, not even the same fix for the next diagnostic (SHARED-FIX-015). One space counts the tab as one column, as every whitespace character counts, so the copy has the width the fix gives it for a line that starts with spaces. The maintainer decided this.

Example — `→` marks a tab. The block opens on a line that begins inside a verbatim string, for RH5103, applied to both diagnostics:

```csharp
using System;

class C
{
    string _s = @"a
→b" + F(() => {
        int i = 0; {|RH5103:i++;|} {|RH5103:i--;|}
    });

    static string F(Action a) => null;
}
```

```csharp
using System;

class C
{
    string _s = @"a
→b" + F(() => {
        int i = 0;
     i++;
     i--;
    });

    static string F(Action a) => null;
}
```

Both statements start behind five spaces: one for the tab, and the four of one indentation level (SHARED-STMT-007). With a space in place of the tab in the string, the fix gives the same.

Example — `→` marks a tab. The documentation comment starts on a line that begins inside a delimited comment, for RH8304. The new `///` line starts with one space for the tab:

```csharp
class C
{
    /* a
→*/ /// <summary>S</summary>{|RH8304:<remarks>R</remarks>|}
    void N()
    {
    }
}
```

```csharp
class C
{
    /* a
→*/ /// <summary>S</summary>
 /// <remarks>R</remarks>
    void N()
    {
    }
}
```

### SHARED-FIX-017 — A comment that shares a line with code withholds the fixes that change that line

A code fix MUST NOT be offered when it would change a line of the document of its diagnostic on which a comment stands that RH5104 reports (RH5104-001). The diagnostic is still reported. In particular:

- **A line the fix changes.** A line is changed unless the fix's result holds that line, with its whole text apart from the whitespace at its start and the whitespace at its end that is part of a comment, on a line of its own. What happens to that line itself decides, never another line with the same text, with one exception: a fix that leaves the comment's line unchanged MAY be withheld when it changes another line with the same text, apart from the whitespace at its start, so that the result holds that text less often than the document. That another such line remains MUST NOT let a fix be offered that changes the comment's line. The line break behind a line does not belong to its text: a fix that replaces it with another kind of line break, or removes it at the end of the file, MUST NOT count as changing the line. A line that holds nothing but text of the comment, an empty line inside the comment included, is unchanged as long as the comment is. A fix that moves a line as a whole, that gives it another indentation, or that inserts or removes a blank line above or below it MUST NOT count as changing it. A fix that removes only the whitespace at the end of a comment's line that is part of the comment, as FMT-CLEAN-012 removes it from the code a fix formats, MUST NOT count as changing the line either, wherever on the line the comment starts. Every other edit of the line changes it: one that splits it, joins it with another line, moves only a part of it, removes it, or changes its text, the whitespace inside it, or the whitespace at its end that is no part of a comment.
- **Which comments count.** Exactly the comments RH5104 reports count, by RH5104's definition and not by a definition of the fix's own, also a comment that RH5104 reports without offering a fix for it. Each `///` line is a comment of its own (RH5104-003). A comment that spans lines stands on each of them. A comment that RH5104 does not report (RH5104-002) MUST NOT withhold a fix under this requirement. As explanation only: that is a comment on lines without code, a documentation comment that documents a declaration, a comment on the line of a preprocessor directive, and a comment inside an interpolated string that spans lines.
- **Every fix but five.** This holds for the code fix of every rule, whatever the fix writes: a rename, the removal of whitespace, and any other edit within the line included. The exceptions are the code fixes of RH3201, RH5104, RH5601, RH6025, and RH8401. No other fix is excepted.
- **RH5104 turned off.** A comment counts wherever RH5104 would report it if the rule were on. That the rule is turned off for the project, that a `#pragma warning disable RH5104` covers the comment, or that a `[SuppressMessage]` suppresses the diagnostic does not matter.
- **Other documents the fix changes.** Only comments in the document of the diagnostic count, on every line the fix changes there, not only on the line of the diagnostic. A comment in another document that the fix changes, such as one in which a rename changes a use of the name, MUST NOT withhold the fix.
- **Fix All.** A Fix All, at any scope, MUST leave every diagnostic uncorrected whose own fix this requirement withholds, whether it applies fixes it registers one by one or applies them to the document without registering them, and corrects the other diagnostics in its scope as usual.
- **Other requirements about comments.** Where another requirement states that a comment does not withhold a fix, or where a fix puts or keeps a comment, it states only its own conditions. This requirement applies in addition, so such a statement takes effect for a comment that does not count here or whose line the fix does not change.

The fix MUST decide this when it registers, before it offers an action.

Why: A comment on a line of code describes the code in front of it, the code behind it, or the whole line, and nothing in the text says which. A fix that splits, joins, or rewrites that line has to decide it, and each fix decided it on its own. RH5104 reports such a comment, and once it stands on a line of its own above the code, its place says what it describes and the fixes are offered. The rule holds for every fix without a boundary between kinds of fixes, so that a user meets one behavior and no fix handles such a comment itself. A line that only moves or is indented differently keeps the comment next to the same code, so a remark in a method's body does not keep the method from being moved. A fix that only writes another line break behind the comment touches neither the code nor the comment; if it counted, one remark would keep the RH5604 fix from the whole file. Whitespace that ends the comment is as invisible as that line break; if its removal counted, a space nobody sees would withhold the fix of the construct around the comment. The user sees the RH5104 diagnostic that explains why the fix is missing, which is why only the comments it reports count, and why one that RH5104 cannot move counts as well: it is moved by hand. A fix that has to work where RH5104 is off would still need its own handling of comments. The fixes of RH3201, RH6025, and RH8401 correct the comment itself, RH5104's fix moves it, and RH5601's fix has to run first in a file with tabs (SHARED-FIX-015), so the comment is no obstacle to them. A comment in another document is not visible to the user who asks for the fix. The maintainer decided this. Which of two lines with the same text a fix has changed cannot be told from its result, and such a pair in which only one line holds a comment that counts is rare, so the fix may be withheld there instead of following each line through the fix.

Example — RH5103, a line the fix splits, and a line it leaves as it is:

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */ {|RH5103:if (a > 0) { }|}
    }

    void N(int a)
    {
        a++; {|RH5103:a += 2;|} // sum
    }

    void O(int a)
    {
        // difference
        a++; {|RH5103:a--;|}
        a += 3; // rest
    }
}
```

All three are reported. No code fix is offered in `M` and `N`, and the RH5002 fix is not offered for the `if` either. In `O`, one comment stands on a line of its own and the other on a line the fix does not change, so the fix is offered; a Fix All corrects `O` only. It gives

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */ {|RH5103:if (a > 0) { }|}
    }

    void N(int a)
    {
        a++; {|RH5103:a += 2;|} // sum
    }

    void O(int a)
    {
        // difference
        a++;
        a--;
        a += 3; // rest
    }
}
```

After the RH5104 fix has moved `// sum` above its line, the RH5103 fix is offered in `N` as well.

Example — edits within a line, for RH2005, RH4115, and RH6023:

```csharp
class C
{
    public int {|RH2005:_count|}; // number of items

    int M()
    {
        int {|RH4115:Local|}{|RH6023:=|}1; // one

        return Local;
    }
}
```

All are reported, and no code fix is offered for any of them.

Example — a line that a fix only moves, for RH7103:

```csharp
class C
{
    int _a;
    static int {|RH7103:_b|}; // shared
}
```

```csharp
class C
{
    static int _b; // shared
    int _a;
}
```

Example — a line that a fix only indents, for RH3004:

```csharp
using System;

class C
{
    void M(int b)
    {
        Action a = {|RH3004:delegate|} ()
        {
            b++; // one
        };
    }
}
```

```csharp
using System;

class C
{
    void M(int b)
    {
        Action a = () =>
                   {
                       b++; // one
                   };
    }
}
```

Example — whitespace at the end of a comment, for RH5404; `···` stands for three spaces at the end of a line. The fix is offered, although it removes them:

```csharp
class {|RH5404:C|} { int _a;
    int _b; // one···
}
```

```csharp
class C
{
    int _a;
    int _b; // one
}
```

Example — a blank line inserted below the comment's line, for RH5002:

```csharp
class C
{
    void M(int b)
    {
        b++; // two
        {|RH5002:if|} (b > 0)
        {
        }
    }
}
```

```csharp
class C
{
    void M(int b)
    {
        b++; // two

        if (b > 0)
        {
        }
    }
}
```

Example — another line of the reported member, and the line the fix rewrites, for RH3202:

```csharp
class C
{
    int N(int a, // first
          int b) {|RH3202:=> a|};

    int O(int a) {|RH3202:=> a|}; // whole
}
```

```csharp
class C
{
    int N(int a, // first
          int b)
    {
        return a;
    }

    int O(int a) {|RH3202:=> a|}; // whole
}
```

`O` is reported, and no code fix is offered for it.

Example — two lines with the same text, for RH3202:

```csharp
class C
{
    int M(int a) {|RH3202:=> a|}; // same

    class D
    {
        int M(int a) {|RH3202:=> a|}; // same
    }
}
```

Both are reported, and no code fix is offered for either: each fix changes the line of its own method, although the result still holds the other one.

Example — two lines with the same text, only one of them with a comment that counts, for RH4109:

```csharp
using System;

class A
{
    public int {|RH4109:count|};

    static string F(Func<int> f) => f().ToString();

    string M() => $"""
        {F(() =>
        {
            return count; // read
        })}
        """;

    class B
    {
        int count;

        int N()
        {
            return count; // read
        }
    }

    int O()
    {
        return count;
    }
}
```

is reported, and the fix may be withheld: the rename changes `return count; // read` in `M`, where RH5104 does not report the comment, and leaves the line with the same text in `N` as it is. With `// own` instead of `// read` in `N`, the texts differ, and the fix is offered.

Example — a comment that holds an empty line, for RH5023, whose fix removes a blank line elsewhere:

```csharp
class C
{
    int _a; /* x

    y */ int _b;

{|RH5023:
|}    int _c; // c
}
```

```csharp
class C
{
    int _a; /* x

    y */ int _b;

    int _c; // c
}
```

Example — the line break behind a comment, for RH5603; the line that holds `// end` is unchanged:

```csharp
class C
{
} // end{|RH5603:
|}
```

```csharp
class C
{
} // end
```

The RH5604 fix is offered in the same way when a line that holds such a comment ends with another kind of line break than most lines of the file.

Example — comments that RH5104 reports without a fix, for RH5103 and RH3202:

```csharp
class C
{
    void M(int a)
    {
        /* c */ /* d
           e */ a++; {|RH5103:a--;|}
    }

    int B() {|RH3202:=> 2|}; /// last
}
```

Both are reported, and no code fix is offered.

Example — comments that RH5104 does not report. A documentation comment that documents the next member, for RH3202:

```csharp
class C
{
    int A() {|RH3202:=> 1|}; /// <summary>B</summary>
    int _b;
}
```

```csharp
class C
{
    int A()
    {
        return 1;
    } /// <summary>B</summary>
    int _b;
}
```

A comment inside an interpolated string that spans lines, for RH5002:

```csharp
using System;

class C
{
    static int F(Action f) => 1;

    string N(int x) => $"""
        {F(() => { x++; /* f */ {|RH5002:if|} (x > 0) { } })}
        """;
}
```

```csharp
using System;

class C
{
    static int F(Action f) => 1;

    string N(int x) => $"""
        {F(() => { x++; /* f */

            if (x > 0) { } })}
        """;
}
```

Example — RH5104 turned off, for RH5103:

```csharp
#pragma warning disable RH5104
class C
{
    void M(int a)
    {
        a++; {|RH5103:a--;|} // both
    }
}
```

is reported, and no code fix is offered. RH5104 reports nothing here.

Example — the excepted fixes, for RH3201, RH6025, and RH8401; each fix is offered:

```csharp
class C
{
    void M(int a)
    {
        a++; {|RH3201://|}
        a++;{|RH6025:// touches|}
        a++; {|RH8401:///|} slashes
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;
        a++; // touches
        a++; // slashes
    }
}
```

Example — a rename that reaches another document, for RH4109. The first document holds the diagnostic, the second only a use of the field:

```csharp
class A
{
    public int {|RH4109:count|};

    int Get()
    {
        return count;
    }
}
```

```csharp
class B
{
    int M(A a)
    {
        return a.count; // read
    }
}
```

The fix is offered; it renames the field to `Count` in both documents:

```csharp
class A
{
    public int Count;

    int Get()
    {
        return Count;
    }
}
```

```csharp
class B
{
    int M(A a)
    {
        return a.Count; // read
    }
}
```

With `return count; // current` in the first document, no code fix is offered, although the comment does not stand on the line of the diagnostic.

### SHARED-FIX-019 — A misplaced comment in front of a construct withholds its fix

Where a rule's spec names this requirement for its fix, the fix MUST NOT be offered when an ordinary comment (SHARED-COMMENT-001) between the first token of the construct the fix lays out and the token in front of it stands at a place where another rule forbids a comment. The diagnostic is still reported. In particular:

- **Which rules forbid a comment at a place.** A rule forbids it when it reports the comment because of the code on both sides of it, whichever line the comment stands on. RH5104 is not such a rule: it reports a comment because it shares its line with code, and SHARED-FIX-017 states when such a comment withholds a fix. The verdict is the other rule's own, not a definition of the fix's.
- **The other rule turned off.** As in SHARED-FIX-017, a comment counts wherever the other rule would report it if it were on, so the fix is withheld whether that rule is on or off.
- **Every other comment.** A comment in front of the construct that no such rule reports MUST NOT withhold the fix under this requirement, whether no rule reports it or only RH5104 does; it stays as it stands (SHARED-FIX-006). A comment behind the construct is not covered, also when another rule forbids it there: SHARED-FIX-017 alone decides whether it withholds the fix.
- **Fix All.** A Fix All MUST leave every diagnostic uncorrected whose own fix this requirement withholds, and corrects the others in its scope.

Why: A comment that another rule wants out of its place has to be moved first, by hand; a fix that lays out the code behind it would settle the layout around a comment that is not meant to stay. A comment at a valid place, such as one above a switch arm or above an element, describes the construct and stays above it. A comment behind code on the line above is no obstacle either where no rule forbids its place: RH5104 asks for a line of its own, not for another place in the code, and the fix does not change the comment's line. A comment behind the construct does not stand between the code in front and the construct, so it matters only when the fix changes its line. Turning the other rule off hides its report but does not make the place a valid one, so the fix does not depend on it. The maintainer decided this for the fixes whose specs name this requirement, for a rule that is turned off as well.

Example — RH5306, a comment between `is` and the opening bracket, which RH5049 reports:

```csharp
class C
{
    bool M(int[] v)
    {
        var a = v is
                // own line
                {|RH5306:[1,
                 2]|};
        var b = v is // same line
                {|RH5306:[1,
                 2]|};

        return a;
    }
}
```

Both are reported. No code fix is offered.

Example — RH5305, a comment behind `=`, which RH5042 reports, and one in front of an argument, which RH5038 reports:

```csharp
class C
{
    void M()
    {
        int[] f =
            // in front
            {|RH5305:[1,
             2]|};

        N(
            // in front
            {|RH5305:[1,
             2]|});
    }

    void N(int[] v)
    {
    }
}
```

Both are reported. No code fix is offered.

Example — RH5305, a comment behind `=` where RH5042, which forbids it, is turned off:

```csharp
class C
{
    void M()
    {
#pragma warning disable RH5042
        int[] a =
            // in front
            {|RH5305:[1,
             2]|};
#pragma warning restore RH5042
    }
}
```

is reported. No code fix is offered.

Example — RH5306, a comment above a switch arm, which no rule reports:

```csharp
class C
{
    bool M(int[] v)
    {
        return v switch
               {
                   // two items
                   {|RH5306:[1,
                    2]|} => true,
                   _ => false
               };
    }
}
```

```csharp
class C
{
    bool M(int[] v)
    {
        return v switch
               {
                   // two items
                   [
                       1,
                       2
                   ] => true,
                   _ => false
               };
    }
}
```

Example — RH5306, a comment behind the previous switch arm, which only RH5104 reports and whose line the fix does not change:

```csharp
class C
{
    bool M(int[] v)
    {
        return v switch
               {
                   [] => false, // none
                   {|RH5306:[1,
                    2]|} => true,
                   _ => false
               };
    }
}
```

```csharp
class C
{
    bool M(int[] v)
    {
        return v switch
               {
                   [] => false, // none
                   [
                       1,
                       2
                   ] => true,
                   _ => false
               };
    }
}
```

Example — RH5305 behind `return` and RH5306 behind `not`, a comment on the line of the token in front, which only RH5104 reports:

```csharp
class C
{
    int[] M()
    {
        return // two items
            {|RH5305:[1,
             2]|};
    }

    bool N(int[] v)
    {
        return v is not // two items
                        {|RH5306:[1,
                         2]|};
    }
}
```

```csharp
class C
{
    int[] M()
    {
        return // two items
            [
                1,
                2
            ];
    }

    bool N(int[] v)
    {
        return v is not // two items
                        [
                            1,
                            2
                        ];
    }
}
```

Example — RH5305, a comment above an element of a collection expression:

```csharp
class C
{
    void M()
    {
        int[][] a = [
                        // first row
                        {|RH5305:[1,
                         2]|}
                    ];
    }
}
```

```csharp
class C
{
    void M()
    {
        int[][] a = [
                        // first row
                        [
                            1,
                            2
                        ]
                    ];
    }
}
```

### SHARED-FIX-018 — No fix changes a directive line that can be text of a string in another build

A code fix MUST NOT be offered when it would change or remove a directive line that the formatter keeps as written under FMT-PIPE-044: the line of an inactive directive in a document whose disabled text holds the opening of a string that can span lines. The diagnostic is still reported. In particular:

- **Which lines.** Exactly the lines FMT-PIPE-044 keeps count, by its definition and not by a definition of the fix's own, with the opening looked for in the whole document that holds the line. The line of an active directive, such as the `#if` and `#endif` of the uncompiled branch itself, and the line of an inactive directive in a document without an opening MUST NOT withhold a fix under this requirement.
- **The result decides.** A fix changes such a line unless its result holds the line with every character as written, from the first character through the line break that ends it, on a line of its own. What happens to that line itself decides, never another line with the same text, and neither where the diagnostic stands nor what in the fix makes the change matters.
- **A diagnostic on such a line.** The fix of a diagnostic that stands on such a line corrects it by changing or removing that line, so it is withheld, whatever it writes there: another name, a removed comment, or a removed region. As explanation only: the rules with a code fix found to report such a line are RH3201, RH7301, RH7302, RH7303, RH7306, and RH7310; RH5601, RH5602, and RH5604 do not report it (RH5601-005, RH5602-005, RH5604-007).
- **A diagnostic elsewhere.** A fix that formats or moves the code around such a line leaves the line as written, its column included (FMT-PIPE-044, SHARED-FIX-007), so the line does not withhold it. Neither does a tab on the line (SHARED-FIX-015). A fix whose result changes the line all the same is withheld. As explanation only: a rename does so where the renamer has to qualify a reference, because the new name alone would refer to another symbol there. It lays out the reference it qualifies, and with it the directive lines between the reference and the token in front of it. A rename whose result leaves every such line as written is offered.
- **Other documents the fix changes.** Such a line counts in every document the fix changes, not only in the document of the diagnostic, unlike a tab (SHARED-FIX-015) and a comment (SHARED-FIX-017). Whether a line is such a line is decided by the document it stands in, so an opening in one document says nothing about the lines of another.
- **Other requirements about renames.** Where another requirement states that a reference the renamer qualifies does not withhold a fix, it states only its own conditions. This requirement applies in addition.
- **Fix All.** A Fix All, at any scope, MUST leave every diagnostic uncorrected whose own fix this requirement withholds, and corrects the other diagnostics in its scope as usual.

The fix MUST decide this when it registers, before it offers an action.

Why: In the build that compiles the branch, the line can be text of a string, and changing or removing it would change the string's value (SHARED-FIX-003, *Build configurations*). Whether it is can only be found by reading the text as a compiler would, so the fix refuses on the same condition as the formatter. The condition is stated once for every fix, because it depends on the line and not on what a rule writes there, and a rule that reports directives later follows it without a requirement of its own. The result decides, because the place of the diagnostic does not show what a fix changes: whether the renamer qualifies a reference, and what it lays out then, is the renamer's own determination. A changed string is a defect in whichever document it stands, and the user who asks for a rename does not see the other documents it changes, so a line there counts as well. The price is that ordinary directives in the uncompiled code of such a document are corrected by hand. The diagnostic stays, because what it says, such as that a region's name should start with a capital letter, is still worth telling the author.

Example — five rules report ordinary directives in the uncompiled code of a file with an opening:

```csharp
class C
{
#if NEVER
    {|RH7302:#region fields|}
    string _s = @"C:\temp";
    #endregion // fields

    {|RH7306:#region Members implementation|}
    int _b;
    {|RH7306:#endregion // Members implementation|}

    {|RH7310:#region Empty|}
    #endregion // Empty

#pragma warning disable X {|RH3201://|}
#endif

    int _a;
}
```

```csharp
class C
{
    void M()
    {
#if NEVER
        {|RH7303:#region Names|}
        var s = @"C:\temp";
        {|RH7303:#endregion // Names|}
#endif
        M();
    }
}
```

are reported, and no code fix is offered for any of them. The same holds where the lines stand inside the string.

Example — an opening keeps the region in the uncompiled branch, and the fix corrects the one in compiled code, also with Fix All, for RH7302:

```csharp
class C
{
#if NEVER
    {|RH7302:#region fields|}
    string _s = @"C:\temp";
    #endregion // fields
#endif

    {|RH7302:#region more|}
    int _a;
    #endregion // more
}
```

```csharp
class C
{
#if NEVER
    {|RH7302:#region fields|}
    string _s = @"C:\temp";
    #endregion // fields
#endif

    #region More
    int _a;
    #endregion // More
}
```

Example — the other side: `"C"` is no opening, so both are corrected:

```csharp
class C
{
#if NEVER
    {|RH7302:#region fields|}
    string _s = "C";
    #endregion // fields
#endif

    {|RH7302:#region more|}
    int _a;
    #endregion // more
}
```

```csharp
class C
{
#if NEVER
    #region Fields
    string _s = "C";
    #endregion // Fields
#endif

    #region More
    int _a;
    #endregion // More
}
```

Example — a diagnostic elsewhere, for RH4002. In `C`, the name `Order` alone would refer to the nested class, so the renamer writes `global::Order` and lays out the lines in front of it:

```csharp
class C
{
    class Order
    {
    }
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    order _value;
}

class {|RH4002:order|}
{
}
```

is reported, and no code fix is offered: the result would hold the `#pragma` line without the two spaces in front of it.

Example — the other side: without the nested class, the renamer only replaces the name, and the fix is offered:

```csharp
class C
{
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    order _value;
}

class {|RH4002:order|}
{
}
```

```csharp
class C
{
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    Order _value;
}

class Order
{
}
```

Example — the line stands in another document, for RH4002. The first document holds the diagnostic, the second only a use of the class:

```csharp
class {|RH4002:order|}
{
}
```

```csharp
class C
{
    class Order
    {
    }
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    order _value;
}
```

is reported, and no code fix is offered, although the first document holds no directive. Without the nested class `Order` in the second document, the fix is offered; it renames the class to `Order` in both documents and leaves the `#pragma` line as written:

```csharp
class Order
{
}
```

```csharp
class C
{
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    Order _value;
}
```

### SHARED-FIX-020 — Where only a comment that spans several lines separates two members, the member fixes are withheld

A code fix that gives the member it changes lines of its own MUST NOT be offered when a gap in which it separates the changed member from another member of the same member list reaches over two lines of the text and holds no line break that separates the two. The diagnostic is still reported. As explanation only: in such a gap, a `/* */` or `/** */` comment that spans several lines starts on the line of the token in front, and the token behind stands on the comment's closing line, behind its `*/`. The conditions, each with both sides:

- **The fixes.** The requirement applies to every fix that separates the changed member from another member on its line: the fixes SHARED-FIX-007 names under *The fixes it applies to*, and the fix of every rule that requires an attribute list on its own line, for a list of a member (SHARED-ATTR-026, SHARED-ATTR-032). It does not apply to a fix that keeps the members on their lines, such as a spacing fix, a rename, or the RH5111 fix on a variable declarator of a field or on an enum member. Nor does it apply where the declaration the fix changes is no member of a type, an extension block, an enum, a namespace, or a file, such as a local function, also one that is a top-level statement, or an accessor whose attribute list RH5530 reports. The RH7101 fix, which separates the member as well, formats the comment and the members around it together with the field, so SHARED-FIX-010 withholds it.
- **The gap, on either side of the changed member.** The gap is the trivia between the changed member's first token and the token in front of it, or between its last token and the token behind it. For a member with attributes, the first token is the `[` of its first attribute list, whichever list the fix is about. A gap counts when SHARED-FIX-007 (*Shared line*), SHARED-ATTR-026, or SHARED-ATTR-032 has the fix write a line break in it that separates the changed member from another member of the list, if the gap stands on one line of the text and the line where the changed member's chain starts begins with a member. The token at the other end of the gap decides this:
  - *A token of another member of the list.* The gap counts, on either side. A top-level statement is a member of the file's list.
  - *The comma between two enum members.* In front of the changed member, the gap counts for the fix of the member's first attribute list, which breaks the line behind the comma (SHARED-ATTR-032), wherever the enum member in front of the comma ends. It does not count for the fix of a later list, which leaves the gap in front of the first list as written (SHARED-ATTR-032). Behind the changed member, neither the gap in front of the comma nor the one behind it counts, because the fix leaves the next enum member behind the comma (SHARED-ATTR-026).
  - *A token that belongs to no other member of the list.* The gap does not count, also where the fix breaks a line in it: no other member stands there. As explanation only, such a token in front is the opening brace of the list, the end of a `using` or an extern alias directive, the `;` of a file-scoped namespace's head, or the `]` of a file attribute list; behind, it is the closing brace of the list, for which SHARED-FIX-007 (*The closing brace of the list*) states what happens to the brace.

  A gap between two other members does not count either, also where the changed member shares a line with one of them: SHARED-FIX-007 (*Shared line*) states what happens to that member.
- **No line break separates the two.** The gap holds no line break as SHARED-BLANK-008 defines one: no end-of-line trivia, and no line break that ends a single-line comment (`//` or `///`), a directive, or disabled text. A line break inside the text of a comment that spans several lines does not separate the two (SHARED-BLANK-002). Whitespace and further comments in the gap do not matter. A line break behind the `*/` does not withhold the fix: the member behind then starts a line of its own. A line break in front of the comment does not withhold it either: the comment then starts a line of its own, which no other member shares.
- **Two lines of the text.** The two tokens at the ends of the gap stand on different lines. A gap on one line of the text, whose comments start and end on that line, does not withhold the fix under this requirement; SHARED-FIX-007 (*Shared line*) decides it.

Neither the kind of the comment matters, nor whether the document is parsed with documentation comments. The requirement holds whichever line the fix edits, also where it leaves every line of the comment as written, and whether or not the line where the changed member's chain starts begins with a member (SHARED-FIX-007). It applies in addition to every requirement that states that a fix is offered or that a comment does not withhold it, and to those that withhold the fix for a reason of their own, such as SHARED-FIX-010 and SHARED-FIX-017. The fix MUST decide this when it registers, before it offers an action. A Fix All leaves the diagnostic uncorrected and corrects the others in its scope (SHARED-FIX-002).

Why: The fix gives the changed member lines of its own, and another member on its line goes to the next line (SHARED-FIX-007). Across such a comment, that would not happen: the comment belongs to the line it starts on (SHARED-COMMENT-012), behind the member in front, and the member behind stands on its last line. The result would leave that member behind the `*/`, a shape the formatter refuses with the whole file (FMT-UNSUP-026), so formatting the document would not finish what the fix began. Separating the two would have to decide where the lines of the comment go. The two members share the same gap, whichever of them the fix changes, and whichever kind of comment stands in it, so every fix that separates members treats it alike. An enum member behind a comma is separated from the member in front as a field is, so it is treated as a field; the next enum member is not separated from it, with or without a comment, so a comment there prevents nothing. The shape is rare, a cheap check of the gap's trivia finds it (`sdd/policy.md`, *Code-fix coverage*), and one line break behind the `*/`, or in front of the comment, brings the fix back. The maintainer decided this. SHARED-FIX-010 and SHARED-FIX-017 do not reach every such gap: a comment outside the code the fix formats is not seen by the formatter's refusal, and a comment that documents a member, or whose lines the fix leaves as written, does not count for SHARED-FIX-017.

Example — a method, an auto-property, an empty type, and an attribute list, each in front of a documentation comment, for RH3202, RH2001, RH5412, and RH5513:

```csharp
class C
{
    int M() {|RH3202:=> 1|}; /** c
        d */ int _a;

    private int {|RH2001:P|} { get; set; } /** e
        f */ int _b;

    class {|RH5412:D|} { } /** g
        h */ int _c;

    {|RH5513:[A]|} void N() { } /** i
        j */ /* k */ int _d;
}

class AAttribute : System.Attribute;
```

All four are reported, and no code fix is offered for any of them.

Example — the changed member behind the comment, for RH5113, RH5513, and RH3202; the last comment is an ordinary one, and the fix would leave both of its lines as written:

```csharp
class C
{
    int _a; /** c
        d */ int _p
        {|RH5113:;|}

    int _b; /** e
        f */ {|RH5513:[A]|} void N() { }

    int _c; /* g
        h */ int M()
        {|RH3202:=> 1|};
}

class AAttribute : System.Attribute;
```

All three are reported, and no code fix is offered for any of them.

Example — an ordinary comment behind the changed member, on a line the fix would leave as written, for RH5110 and RH5513:

```csharp
class C
{
    void M<T>() {|RH5110:where|} T : class
    {
    } /* c
        d */ int _a;

    {|RH5513:[A]|} void N()
    {
    } /* e
        f */ int _b;
}

class AAttribute : System.Attribute;
```

Both are reported, and no code fix is offered.

Example — enum members behind a comma, for RH5517: a documentation comment; an ordinary comment in front of a list that spans two lines, where the fix would leave both lines of the comment as written; and a comma on a line below the member in front of it:

```csharp
using System;

enum E
{
    V, /** c
        d */ {|RH5517:[Obsolete]|} W
}

enum F
{
    V, /* e
        f */ {|RH5517:[Obsolete(
            "g")]|} W
}

enum G
{
    V
    , /** h
        i */ {|RH5517:[Obsolete]|} W
}
```

All three are reported, and no code fix is offered for any of them.

Example — the other side, for RH5517: an enum member in front of the comma and the comment, an enum member on the line below the `*/`, and a later list, whose fix leaves the gap in front of the first list as written:

```csharp
using System;

enum E
{
    {|RH5517:[Obsolete]|} V, /** c
        d */ W
}

enum F
{
    V, /** e
        f */
    {|RH5517:[Obsolete]|} W
}

enum G
{
    V, /* g
        h */ [CLSCompliant(false)]
    {|RH5517:[Obsolete]|} W
}
```

```csharp
using System;

enum E
{
    [Obsolete]
    V, /** c
        d */ W
}

enum F
{
    V, /** e
        f */
    [Obsolete]
    W
}

enum G
{
    V, /* g
        h */ [CLSCompliant(false)]
    [Obsolete]
    W
}
```

Example — a top-level statement in front of the changed member, for RH5505:

```csharp
int x = 1; /** c
    d */ {|RH5505:[System.Obsolete]|} class C;
```

is reported, and no code fix is offered. A `using` directive there belongs to no member:

```csharp
using System; /** c
    d */ {|RH5505:[Obsolete]|} class C;
```

```csharp
using System; /** c
    d */ [Obsolete]
class C;
```

Example — a local function is no member, for RH5513:

```csharp
using System;

class C
{
    void M()
    {
        int x = 1; /* c
            d */ [CLSCompliant(false)]
        {|RH5513:[Obsolete]|} void F() { }

        {|RH5513:[Obsolete]|} void G()
        {
        } /* e
            f */ int y = 2;
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        int x = 1; /* c
            d */ [CLSCompliant(false)]
        [Obsolete]
        void F() { }

        [Obsolete]
        void G()
        {
        } /* e
            f */ int y = 2;
    }
}
```

Example — the other side, with the changed member in front: a member on the line below the `*/`, a comment that starts and ends on one line, and a comment on the line below the changed member, for RH3202:

```csharp
class C
{
    int M() {|RH3202:=> 1|}; /** c
        d */
    int _a;

    int N() {|RH3202:=> 2|}; /** e */ int _b;

    int O() {|RH3202:=> 3|};
    /** f
        g */ int _c;
}
```

```csharp
class C
{
    int M()
    {
        return 1;
    } /** c
        d */
    int _a;

    int N()
    {
        return 2;
    }
    /** e */ int _b;

    int O()
    {
        return 3;
    }
    /** f
        g */ int _c;
}
```

Example — the other side, with the changed member behind: the opening brace in front of the comment, a comment that starts a line of its own, and a member on the line below the `*/`, for RH5113:

```csharp
class C
{ /** a
        b */ int _p
        {|RH5113:;|}

    int _a;
    /** c
        d */ int _q
        {|RH5113:;|}

    int _b; /** e
        f */
    int _r
        {|RH5113:;|}
}
```

```csharp
class C
{ /** a
        b */ int _p;

    int _a;
    /** c
        d */ int _q;

    int _b; /** e
        f */
    int _r;
}
```

Example — a comment between two other members on the lines of the changed one, for RH5417; `_b` stands behind the comment and in front of `M`, and `M` stays on its line, which begins with the tail of the comment (SHARED-FIX-007, *The line begins with a member*):

```csharp
class C
{
    int _a; /** c
        d */ int _b; void M()
    {|RH5417:{|} }
}
```

```csharp
class C
{
    int _a; /** c
        d */ int _b; void M()
                     {
                     }
}
```

Example — a type written on one line, for RH5417:

```csharp
class D { void N() {|RH5417:{|} } /** e
    f */ int _b; }
```

is reported, and no code fix is offered.

Example — the closing brace of the list, and a member of the list around, do not withhold the fix, for RH5110 and RH5417:

```csharp
class C
{
    class D
    {
        void M() {|RH5417:{|} } } /** a
            b */ int _a;

    void N<T>() {|RH5110:where|} T : class
    {
    } /** c
        d */ }
```

```csharp
class C
{
    class D
    {
        void M()
        {
        }
    } /** a
            b */ int _a;

    void N<T>()
        where T : class
    {
    } /** c
        d */ }
```

Example — a fix that lays out no member, for RH6024:

```csharp
class C
{
    int _a = 1{|RH6024:+|}2; /** c
        d */ int _b;
}
```

```csharp
class C
{
    int _a = 1 + 2; /** c
        d */ int _b;
}
```

Example — a Fix All, for RH5417:

```csharp
class C
{
    void K() {|RH5417:{|} } /** c
        d */ int _a;

    void M() {|RH5417:{|} }
}
```

```csharp
class C
{
    void K() {|RH5417:{|} } /** c
        d */ int _a;

    void M()
    {
    }
}
```

### SHARED-FIX-010 — A fix whose formatting the formatter refuses is withheld

A code fix that formats its result through the formatter MUST NOT be offered when the formatter refuses that formatting as unsupported (FMT-UNSUP-001). The diagnostic is still reported.

The fix MUST learn this when it registers, before it offers an action, by asking `ReihitsuFormatter.FindUnsupportedSyntax` (FMT-UNSUP-007) about exactly the node the formatter would receive from it:

- a fix that formats a node of the document with `FormatNodeInDocumentAsync` or `FormatNode` — that node;
- a fix that formats its target in a context with `FormatNodeInDocumentWithContextAsync` — the context (FMT-UNSUP-002), or, where the field split splits the target (FMT-PIPE-029), the target and the context instead, which the fix passes to the query together (FMT-UNSUP-007), because for such a target that entry point gives the phases the context without the members FMT-PIPE-039 leaves out;
- a fix that builds a node and then formats it — the node it builds, as it would be formatted, not the code it replaces.

A fix that formats only through `OrganizeUsingDirectivesInDocumentAsync` (FMT-PIPE-030) or `FormatDocumentationElementInDocumentAsync` (FMT-PIPE-032) asks nothing: those entry points refuse no input (FMT-UNSUP-002).

The fix MUST NOT decide the question by a check of its own, and MUST NOT offer an action that, once invoked, finds the refusal and changes nothing or leaves its edit unformatted.

Why: The formatter returns a refused input unchanged, so the fix would either change nothing (SHARED-FIX-005) or leave its edit unformatted (SHARED-FIX-007), and a fix that built a refused node would hand the user a file the formatter then refuses as a whole. A reported diagnostic without a fix is a supported end state, and the shapes the formatter refuses are rare. Asking about exactly what the formatter receives gives the fix the formatter's own answer: a narrower node would miss a refused shape elsewhere in a context, and a wider one would withhold a fix the formatter carries out. One predicate, shared by the precheck and the query, keeps the fixes and the formatter from drifting apart.

Example — RH7101, whose fix formats the field declaration in its type: in

```csharp
class C
{
    private int _p = 1 + /* c */ 2; private int _a, {|RH7101:_b|};
}
```

the declaration `_a, _b` holds no comment, but the field `_p` on its line reaches the phases with it (FMT-PIPE-039) and holds a comment that the formatter refuses (FMT-UNSUP-011), and no code fix is offered. In

```csharp
class C
{
    private int _a, {|RH7101:_b|};

    void M()
    {
        int /* c */ x = 1;
    }
}
```

the formatter refuses the declaration in `M` (FMT-UNSUP-004), but `M` stands on lines of its own and does not reach the phases, so the formatter does not refuse the input the fix formats, and the fix is offered: asking about the whole class would withhold a fix the formatter carries out (RH7101-008).

Example — RH2001, whose fix builds a field from the property and formats the field: in

```csharp
class C
{
    private int /* note */ {|RH2001:Value|} { get; set; }

    private int {|RH2001:Count|} { get; set; } = /* five */ 5;
}
```

the fields the fix would build, `private int /* note */ _value;` and `private int _count = /* five */ 5;`, hold a comment that the formatter refuses, and no code fix is offered for either property. The properties themselves hold no variable declaration, but both comments are refused in the properties as well: `/* note */` stands between the type and the name of `Value` (FMT-UNSUP-017), and `/* five */` behind the `=` of the initializer of `Count` (FMT-UNSUP-020).

Example — RH5303, whose fix formats the object creation of a collection initializer: for the input of RH5303-005 whose object creation stands behind the last line of a multi-line comment, `var d = /* a` …, the object creation holds neither the variable declaration nor its `=` (FMT-UNSUP-003), and the fix is offered, although the formatter refuses the document as a whole.

### SHARED-FIX-014 — A fix adds no line break because a line is long

A code fix MUST NOT add a line break because a line is longer than the maximum line length, whichever entry point of the formatter it calls and whatever the configuration file of its project holds: the fix does not read `formatting.maximumLineLength` (SHARED-LIMIT-003), neither when the setting has a valid value nor when it has none, and does not use its default of 150.

- **The entry points that take a length.** A fix that formats through `FormatNode`, `FormatNodeInDocumentAsync`, or `FormatNodeInDocumentWithContextAsync` MUST pass the formatter (FMT-PIPE-040) the largest maximum line length the entry points accept, 2147483647.
- **The entry points that take none.** `OrganizeUsingDirectivesInDocumentAsync` (FMT-PIPE-030) and `FormatDocumentationElementInDocumentAsync` (FMT-PIPE-032) MUST return a document in which no line is broken because of its length.

Where a requirement gives a fix the layout the formatter, or formatting the document, gives, it means the layout without a maximum line length. A line break that formatting the result later writes because a line is too long (FMT-BREAK-077) is not a difference SHARED-FIX-007 counts. A line break the formatter writes for another reason, such as the one in front of a constructor initializer (FMT-BREAK-010) or of the base list behind a primary constructor's multi-line parameter list (FMT-BREAK-087), belongs to that layout, and the fix writes it.

Why: The maintainer decided that a code fix never adds a line break because a line is long: a fix changes one construct, and wrapping the lines around it is the formatter's job when the whole document is formatted, not a side effect of an unrelated fix. Passing the largest length, rather than the configured one or the default, keeps every fix from wrapping, whatever the project configures.

Example — in a project whose additional files hold a `reihitsu.json` with `{ "formatting": { "maximumLineLength": 120 } }`, in a project without a `reihitsu.json`, and in one with `{ "formatting": { "maximumLineLength": 0 } }`, every such fix passes 2147483647. The RH3202 fix of

```csharp
class C
{
    int Get() {|RH3202:=> 1|};
}
```

gives

```csharp
class C
{
    int Get()
    {
        return 1;
    }
}
```

with each of these files.

Example — in a project with `{ "formatting": { "maximumLineLength": 80 } }`, the RH3202 fix of

```csharp
class C
{
    int M(dynamic registry, dynamic module) {|RH3202:=> registry.Register(module.Name, module.Owner, module.Kind, module.Orders)|};
}
```

gives

```csharp
class C
{
    int M(dynamic registry, dynamic module)
    {
        return registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
    }
}
```

and leaves the line of the `return` on one line, although it is longer than 80 characters. Formatting the document wraps it.
