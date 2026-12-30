# Shared — Attribute target rules

| | |
|---|---|
| ID prefix | SHARED-ATTR |
| Status | Active |
| Code owners | `AttributeTargetRuleAnalyzerBase`, `TargetAttributePlacementAnalyzerBase`, `TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeAnalyzerBase`, `TargetAttributeListShapeCodeFixProviderBase`, `AttributeTargetUtilities`, `AttributeListMergeSeparators` |
| Uses | FMT-BREAK-001, FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-024, FMT-BREAK-027, FMT-BREAK-032, FMT-BREAK-064, FMT-BREAK-069, FMT-INDENT-028, FMT-PIPE-005, FMT-STRUCT-028, FMT-STRUCT-029, FMT-UNSUP-004, SHARED-DIAG-008, SHARED-DIAG-010, SHARED-DIAG-011, SHARED-FIX-001, SHARED-FIX-002, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-011, SHARED-FIX-013, SHARED-FIX-016, SHARED-FIX-017, SHARED-FIX-020 |

This spec covers the rules that check attribute lists by the target the attributes apply to: how the target of an attribute list is resolved, how a placement rule decides whether a list is placed on its own line or on the line of what follows it, how a list-shape rule decides whether a list holds one attribute or the lists of one target are merged, where the diagnostic is, and what the placement and list-shape fixes produce. Each rule that uses this spec names its target, the declarations that carry it, its placement or its list shape, and any exception of its own. The formatter's counterparts are FMT-BREAK-027 for the placement, and FMT-STRUCT-028, FMT-STRUCT-029, and FMT-BREAK-032 for the list shape.

## Non-goals

- Which target a rule checks, whether it requires the list on its own line or on the line of what follows, whether it requires one attribute per list or one list per target, and its own exceptions — each rule's spec.
- The placement of attribute lists that resolve to the type-parameter target — no placement rule checks them.
- Comments between an attribute list and its declaration — RH5033; comments inside an attribute list — RH5044.
- The layout of the rest of the declaration the fix touches, such as the accessor list around a reported accessor — the other layout rules and the formatter.

## Requirements

### SHARED-ATTR-001 — Without a specifier, the declaration decides the target

An attribute list without a target specifier, or with the `type:` specifier, MUST resolve to the target of the declaration it is attached to:

- `class`, `record`, and `record class` — the class target;
- `struct`, `record struct`, and `union` — the struct target;
- `interface` — the interface target; `enum` — the enum target; `delegate` — the delegate target;
- method, operator, conversion operator, destructor, local function, lambda, and accessor — the method target;
- constructor — the constructor target;
- property and indexer — the property target;
- field and enum member — the field target;
- event and event field — the event target;
- parameter — the parameter target; type parameter — the type-parameter target.

A `param:` or `typevar:` list on such a declaration resolves to the declaration's target as well (SHARED-ATTR-028). A rule MUST check only the lists that resolve to its target, apart from further lists its own spec names, and none of a lambda's own lists (SHARED-ATTR-027).

Why: These are the targets the compiler applies such an attribute to, so the rule that checks a list is the one named after what the attribute decorates. A `record` is a class and a `record struct` a struct, so they follow the rules of those declarations. The compiler emits a `union` as a struct and accepts on it exactly the attributes that are valid on a struct, so a union follows the struct rules too. `type:` names the default target of a type declaration; on any other declaration the compiler ignores it, and the list is laid out like every other list of that declaration.

Example — RH5505, which checks the class target:

```csharp
{|RH5505:[A]|} record R;

{|RH5505:[type: A]|} class D
{
}

[A] record struct S;

[A] union U(int, string);
```

`S` and `U` are checked by RH5507, not by RH5505.

Example — RH5513, which checks the method target:

```csharp
class C
{
    {|RH5513:[type: A]|} void M()
    {
    }
}
```

### SHARED-ATTR-002 — A specifier names the target

An attribute list with the specifier `assembly:`, `module:`, `field:`, `event:`, `method:`, `property:`, or `return:` MUST resolve to the target the specifier names, whatever declaration it is attached to, except a parameter or a type parameter (SHARED-ATTR-003). An attribute list with a specifier that is not a C# attribute target MUST resolve to no target and MUST NOT be checked by any rule.

Why: The specifier states what the attribute applies to, so a `[return: …]` list on a method is an annotation of the result, not of the method, and is checked by the rule of the return value. A list with an unknown specifier does not compile as intended; no rule can tell what it decorates.

Example — RH5527, which checks the return-value target:

```csharp
class C
{
    {|RH5527:[return: A]|} int M() => 0;

    [A] int N() => 0;
}
```

The list `[A]` on `N` is checked by RH5513, not by RH5527.

Example — RH5517, which checks the field target:

```csharp
class C
{
    {|RH5517:[field: A]|} int P { get; set; }
}
```

Example:

```csharp
class C
{
    [foo: A] void M()
    {
    }
}
```

is not reported by RH5513.

### SHARED-ATTR-003 — Lists of parameters and type parameters follow their owner

An attribute list attached to a parameter MUST resolve to the parameter target, and one attached to a type parameter to the type-parameter target, whether it has no specifier, a specifier of SHARED-ATTR-002, or the specifier `param:` or `typevar:` that names that same target.

Why: A list inside a parameter list or a type-parameter list sits where only the inline layout of a parameter is valid. A `[property: …]` list on a positional record parameter applies to the generated property, but laying it out like a property attribute would split the parameter list.

Example — RH5523, which checks the parameter target:

```csharp
record R({|RH5523:[property: A]|}
         int Id);
```

Example:

```csharp
record R([property: A] int Id);
```

is not reported by RH5515.

### SHARED-ATTR-027 — A lambda's own attribute lists are not checked

A rule that uses this spec MUST NOT report an attribute list of a lambda itself, in front of its parameter list — an `AttributeListSyntax` whose parent is the lambda expression —, whatever its specifier: none, `type:`, `method:`, `return:`, `param:`, `typevar:`, `field:`, `property:`, `event:`, `assembly:`, `module:`, or one the compiler does not know. This holds whether the list shares its line with the token behind it or starts a line of its own, however many attributes it holds, and whether another of the lambda's lists names the same target. The lists still resolve to their target (SHARED-ATTR-001, SHARED-ATTR-002); no rule checks them. An attribute list whose parent is another node is not exempted: the lists of the lambda's parameters are a parameter's lists (SHARED-ATTR-003), and the lists of a local function, also one in a lambda's block, are a declaration's.

Why: A lambda is an expression, not a declaration, and its own lists are part of it: the formatter keeps every one of them on the lambda's line and merges its lists of one target into one, whatever the target (FMT-BREAK-027, FMT-STRUCT-029). A rule that reported such a list because it shares its line, starts a line of its own, holds several attributes, or repeats a target would ask for a layout the formatter takes back (SHARED-DIAG-010). The exemption is decided by the list's parent, not by its target, so a target that names no part of a lambda, such as `field:`, is left alone like the others. Only a parenthesized lambda compiles with an attribute list (CS8916).

Example:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A, B] (int x) => x;
        Func<int, int> m = [method: A] static (int x) => x;
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> f = [field: A, B] (int x) => x;
        Func<int, int> p = [property: A] (int x) => x;
        Func<int, int> e = [event: A] (int x) => x;
        Func<int, int> s = [assembly: A] (int x) => x;
        Func<int, int> o = [module: A] (int x) => x;
        Func<int, int> q = [param: A] [param: B] (int x) => x;
        Func<int, int> t = [typevar: A] [typevar: B] (int x) => x;
        Func<int, int> v = [param: A]
            (int x) => x;
    }
}
```

is not reported by any rule that uses this spec. A local function's list is a declaration's, and a lambda parameter's lists are a parameter's:

```csharp
using System;

class C
{
    void M()
    {
        {|RH5513:[A]|} int L() => 1;
        Func<int, int> f = ([A] {|RH5524:[B]|} int x) => x;
    }
}
```

### SHARED-ATTR-028 — A `param:` or `typevar:` list on another owner is checked by the owner's rules

An attribute list whose specifier is `param:` or `typevar:` and that is attached to a node that is neither a parameter, a type parameter, nor a lambda MUST resolve to the target that node gives a list without a specifier (SHARED-ATTR-001): on a class, for example, to the class target, on a method, a local function, or an accessor to the method target, and on an enum member to the field target. The rules of that target MUST check it as they check a list without a specifier, with the same placement, the same list shape, the same exceptions, and the same code fix, and the fix keeps the specifier. A rule of the parameter or the type-parameter target MUST NOT report such a list. The target the list resolves to decides which rule checks it; which other lists it is merged with is decided by the target its specifier names (SHARED-ATTR-015).

A list attached to a parameter or a type parameter is SHARED-ATTR-003's, whatever its specifier, and a lambda's own lists are SHARED-ATTR-027's. A list with another specifier of SHARED-ATTR-002, such as `return:` or `field:`, keeps the target its specifier names.

Why: The maintainer decided that on such an owner the target a list names does not matter for its layout: the formatter places a `param:` or `typevar:` list on its own line and gives it one attribute, like every other list of the owner (FMT-BREAK-027, FMT-STRUCT-028, FMT-BREAK-032). No rule is named after such a list on a declaration, so the rule of the declaration checks it, and the same layout gets the same verdict; a `return:` or `field:` list has a rule of its own that asks for the same layout. A rule of the parameter or the type-parameter target would ask for the list on the line of what follows and for one list per target, a layout the formatter takes back (SHARED-DIAG-010). What decides is the node the list is attached to, not where the list stands.

Example — the placement rules of the declarations:

```csharp
{|RH5505:[typevar: A]|} class C1<T>
{
}

{|RH5507:[param: A]|} struct S1
{
}

{|RH5509:[param: A]|} enum E1
{
    {|RH5517:[param: A]|} X
}

{|RH5521:[param: A]|} interface I1
{
}

{|RH5525:[typevar: A]|} delegate void D1<T>();

class C
{
    {|RH5517:[param: A]|} int _f;

    {|RH5511:[param: A]|} C()
    {
    }

    {|RH5513:[param: A]|} ~C()
    {
    }

    {|RH5513:[typevar: A]|} void N<T>()
    {
        {|RH5513:[param: A]|} void L()
        {
        }
    }

    {|RH5513:[param: A]|} public static C operator +(C a, C b) => a;

    {|RH5515:[param: A]|} int P { get; set; }

    {|RH5515:[param: A]|} int this[int i] => i;

    {|RH5519:[param: A]|} event System.Action E;

    int Q
    {
        get => _f;
        {|RH5530:[param: A]|} set => _f = value;
    }

    int R { get; [param: A] set; }
}
```

The setter's list of `R` is not reported (SHARED-ATTR-006).

Example — RH5513, applied to every diagnostic; the fix is the one for a list without a specifier:

```csharp
class C
{
    {|RH5513:[typevar: A]|} void N<T>()
    {
    }

    {|RH5513:[param: A]|} {|RH5513:[B]|} void M()
    {
    }
}
```

```csharp
class C
{
    [typevar: A]
    void N<T>()
    {
    }

    [param: A]
    [B]
    void M()
    {
    }
}
```

Example — the list-shape rules of the declarations:

```csharp
{|RH5506:[typevar: A, B]|}
class C1<T>
{
}

{|RH5508:[param: A, B]|}
struct S1
{
}

{|RH5510:[param: A, B]|}
enum E1
{
    {|RH5518:[param: A, B]|}
    X
}

{|RH5522:[param: A, B]|}
interface I1
{
}

{|RH5526:[typevar: A, B]|}
delegate void D1<T>();

class C
{
    {|RH5518:[param: A, B]|}
    int _f;

    {|RH5512:[param: A, B]|}
    C()
    {
    }

    {|RH5514:[param: A, B]|}
    void M()
    {
    }

    {|RH5516:[param: A, B]|}
    int P { get; set; }

    {|RH5520:[param: A, B]|}
    event System.Action E;

    int Q
    {
        get => _f;
        {|RH5531:[param: A, B]|}
        set => _f = value;
    }

    int R { get; [param: A, B] set; }
}
```

The setter's list of `R` is not reported (SHARED-ATTR-014).

Example — RH5514, the fix keeps the specifier on each list:

```csharp
class C
{
    {|RH5514:[param: A, B]|}
    void M()
    {
    }
}
```

```csharp
class C
{
    [param: A]
    [param: B]
    void M()
    {
    }
}
```

Example — RH5523, RH5524, and RH5529 report the lists of a parameter and a type parameter, and none of a method's or a setter's; the lists of `M`, `N`, and the setter stand on lines of their own with one attribute each, so no other rule reports them either:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [param: A]
    [param: B]
    void M<[typevar: A] {|RH5529:[typevar: B]|} T>({|RH5523:[param: A]|}
        int a, [param: A] {|RH5524:[param: B]|} int b)
    {
    }

    [typevar: A]
    [typevar: B]
    void N<T>()
    {
    }

    int P
    {
        get;
        [param: A]
        [param: B]
        set;
    }
}
```

### SHARED-ATTR-004 — The token after the list is compared with its closing bracket

A rule MUST compare the line of an attribute list's closing bracket with the line of the first token after it. A rule that requires the list on its own line MUST report the list when both are on the same line. A rule that requires the list on the line of what follows MUST report the list when that token starts on a later line. The first token after the list is the opening bracket of the next attribute list when one follows; for a list that spans several lines, the line of its closing bracket counts.

Why: A declaration attribute ends its line so that the declaration it decorates starts on its own line (FMT-BREAK-027), while a parameter attribute stays in front of the parameter it belongs to. Comparing with the next token, even when that is another list, checks every list of a declaration on its own.

Example — RH5513, which requires the list on its own line:

```csharp
class C
{
    {|RH5513:[A]|} {|RH5513:[B]|} void M()
    {
    }

    {|RH5513:[A(
        1)]|} void N()
    {
    }

    [A]
    [B]
    void O()
    {
    }

    [A(
        1)]
    void P()
    {
    }
}
```

Example — RH5523, which requires the list on the line of what follows:

```csharp
class C
{
    void M({|RH5523:[A]|}
           int a, [B] int b)
    {
    }
}
```

### SHARED-ATTR-005 — A comment or directive after the list blocks the report

A rule MUST NOT report an attribute list for the token after it (SHARED-ATTR-004) when a comment, a preprocessor directive, or disabled text lies between its closing bracket and that token, and the code fix MUST NOT change that gap. A list that SHARED-ATTR-031 reports for the token in front of it is reported all the same.

Why: The fix of either placement replaces that whole gap (SHARED-ATTR-008, SHARED-ATTR-010), so it would drop the comment, directive, or disabled text in it. For a list that belongs on the line of what follows, the formatter does not join across them either (FMT-BREAK-001), so neither the fix nor the formatter could clear a diagnostic there. For a list that belongs on its own line, only a comment can share the line with both the closing bracket and the token after it. There the formatter does more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)): it keeps the comment behind the bracket and starts a new line behind it, so `[A] /* c */ class C` becomes `[A] /* c */⏎class C` (FMT-BREAK-001, FMT-BREAK-027), except on a field or an event field, where it refuses the input (FMT-UNSUP-004).

Example:

```csharp
[A] /* c */ class C
{
}
```

is not reported by RH5505.

Example:

```csharp
class C
{
    void M([A] // c
           int a,
           [B]
#if DEBUG
#endif
           int b)
    {
    }
}
```

is not reported by RH5523.

### SHARED-ATTR-031 — The first list is also compared with the token in front of it

A rule that requires the list on its own line MUST also report a list it checks that is the first attribute list of a declaration — a type, a member, an accessor, an enum member, or a local function — when the list's opening bracket is on the line of the token in front of it, whatever that token is. As explanation only: the token is the last one of the element, the statement, or the directive in front — an empty statement included —, the comma behind an enum member, the opening brace the declaration stands behind, or the colon of a switch section's last label. A list without a token in front of it, at the start of a file, is not reported for this gap.

Two tokens in front of a list are excepted:

- **The closing bracket of another list.** This requirement reports nothing for it, so it never reports a later list of a declaration: SHARED-ATTR-004 and SHARED-ATTR-005 decide that gap for the list in front.
- **The colon of a labeled statement.** The list of a local function that is the label's statement MUST NOT be reported for the label in front of it. The colon of a `case` or `default` label is not excepted.

A list that SHARED-ATTR-006, SHARED-ATTR-024, or SHARED-ATTR-027 exempts is not reported for the token in front of it either.

RH5501 and RH5503 compare no list of a declaration with the token in front of it: they MUST report, for that token, only a list of the file — an `AttributeListSyntax` whose parent is the compilation unit — and only when the token is the semicolon that ends a using directive or an extern alias directive.

Whatever stands in the gap between the token and the list, a comment in it does not keep the list from being reported, unless the comment holds a line break: the two are then on different lines, and the list MUST NOT be reported for that token. What stands behind the list decides nothing here, so a list that ends its line or the file is reported too, and a list that SHARED-ATTR-004 reports as well gets one diagnostic (SHARED-ATTR-007).

Why: A list that must stand on its own line shares that line as much with the code in front of it as with the code behind it, and the formatter starts it on a line of its own (FMT-BREAK-027, FMT-BREAK-064). The maintainer decided that the element in front, the opening brace, and the statement or `case` label in front count alike, so the rules give one answer for every declaration, also where RH5103 reports the line of a local function. The maintainer decided the same for a namespace's braces, a top-level statement, and an empty statement in front of the list, behind which the formatter starts a new line too (FMT-BREAK-006, FMT-BREAK-007). A gap between two lists belongs to the list in front: where SHARED-ATTR-004 reports that list, reporting the second one too would name one shared line twice, and where a comment in the gap keeps it from being reported (SHARED-ATTR-005), neither list is reported for the gap until the comment is gone, which RH5104 reports and its fix moves away. The formatter keeps the statement of a label on the label's line, so a rule that asked for a line break there would ask for a layout the formatter takes back (SHARED-DIAG-010). A comment in the gap does not hide the diagnostic, because RH5104 reports the comment and its fix moves it away, after which the list's fix is offered (SHARED-FIX-017).

Example — RH5505, RH5517, and RH5530, behind the element in front:

```csharp
using System; {|RH5505:[A]|}
class B
{
} {|RH5505:[A]|}
class D
{
    int _a; {|RH5517:[A]|}
    int _b;

    int P
    {
        get => 1; {|RH5530:[A]|}
        set
        {
        }
    }
}

enum E
{
    V, {|RH5517:[A]|}
    W
}
```

Example — RH5505, behind the head of a file-scoped namespace:

```csharp
namespace N; {|RH5505:[A]|}
class C
{
}
```

Example — RH5513, RH5517, and RH5530, behind the opening brace of a block, a type, an enum, an extension block, and an accessor list; the lists of the auto-property on one line are exempt (SHARED-ATTR-006):

```csharp
class D { {|RH5517:[A]|}
    int _a;

    int Q { {|RH5530:[A]|}
        get => 1;
    }

    int R { [A] get; [A] set; }

    void M()
    { {|RH5513:[A]|}
        void L()
        {
        }
    }
}

enum E { {|RH5517:[A]|}
    V
}

static class S
{
    extension(int i) { {|RH5513:[A]|}
        public int N() => i;
    }
}
```

Example — RH5513, behind a statement, a `case` label, and a `goto` label; the list behind the `goto` label is not reported:

```csharp
class C
{
    void M(int i)
    {
        i++; {|RH5513:[A]|}
        void K()
        {
        }

        switch (i)
        {
            case 1: {|RH5513:[A]|}
                void L()
                {
                }

                break;
        }

        goto x;
        x: [A]
        void N()
        {
        }
    }
}
```

Example — RH5505, behind the braces of a namespace:

```csharp
namespace N { {|RH5505:[A]|}
    class C
    {
    }
}

namespace M
{
} {|RH5505:[A]|}
class D
{
}
```

Example — RH5505, behind a top-level statement:

```csharp
int i = 0;
i++; {|RH5505:[A]|}
class C
{
}
```

Example — RH5513, behind a directive in front of a top-level local function:

```csharp
using System; {|RH5513:[A]|}
void L()
{
}

L();
```

Example — RH5513, behind an empty statement in a block and in a switch section, and behind a loop whose body is an empty statement:

```csharp
class C
{
    void M(int i)
    {
        ; {|RH5513:[A]|}
        void K()
        {
        }

        i++; ; {|RH5513:[A]|}
        void L()
        {
        }

        while (i > 9) ; {|RH5513:[A]|}
        void N()
        {
        }

        switch (i)
        {
            case 1: ; {|RH5513:[A]|}
                void O()
                {
                }

                break;
        }
    }
}
```

Example — RH5505, behind an empty top-level statement:

```csharp
int i = 0;
i++;
; {|RH5505:[A]|}
class C
{
}
```

Example — RH5513 and RH5517, the second of two lists, and a comment in the gap:

```csharp
class C
{
    int _a; {|RH5517:[A]|} [B]
    int _b; /* c */ {|RH5513:[A]|}
    void M()
    {
    }
}
```

Example — RH5501 and RH5503:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} {|RH5503:[module: CLSCompliant(true)]|} class C
{
}
```

Example — RH5501, behind an extern alias directive:

```csharp
extern alias X; {|RH5501:[assembly: System.CLSCompliant(true)]|}
class C
{
}
```

Example — RH5501, a list that ends the file:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|}
```

Example — RH5501, a comment in the gap, and a comment behind the list:

```csharp
using System; /* c */ {|RH5501:[assembly: CLSCompliant(true)]|}
class C
{
}
```

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} // c
class C
{
}
```

Example — the second list behind another list, and a list behind a comment that holds a line break:

```csharp
using System;
{|RH5501:[assembly: CLSCompliant(true)]|} [module: CLSCompliant(true)]
class C
{
}
```

```csharp
using System; /* a
b */ [assembly: CLSCompliant(true)]
class C
{
}
```

RH5503 does not report the `module:` list of the first block, and RH5501 does not report the list of the second.

Example — a comment between two lists:

```csharp
[assembly: System.CLSCompliant(true)] /* c */ [module: System.CLSCompliant(true)]
class C
{
}
```

is reported by neither RH5501 nor RH5503.

### SHARED-ATTR-006 — Accessor lists of an inline auto-property stay on its line

A rule that requires the list on its own line MUST NOT report an attribute list of an accessor when the property, indexer, or event that owns the accessor is on one line, apart from its own attribute lists and from what follows its accessor list, no accessor of it has a body or an expression body, and its accessor list contains no comment or directive. A property attribute list on a line of its own and a comment after the accessor list do not change this, and neither does a property's initializer — from its `=` through its value and the `;` — however many lines it spans: `int U { [return: A] get; set; } = Compute(1,⏎2);` is not reported, nor is `int V { [return: A] get; set; }⏎= 1;`. The rule judges the code as written: a property written over several lines in front of its accessor list (`int⏎W { [return: A] get; set; }`) is reported, also where the formatter joins it.

Why: Such a property is a one-line declaration whose accessor attributes stay as written (FMT-BREAK-024); breaking the line after an accessor attribute would turn it into a multi-line property for a single marker. The initializer follows the accessor list and says nothing about its accessors, so the formatter keeps the list on the property's line however many lines the initializer spans (FMT-BREAK-024), as the maintainer decided; reporting the list there would ask for a layout the formatter does not give. An event whose accessors have no body, such as `event Action E { [return: A] add; remove; }`, does not compile, but the rules also see code that is still being typed; the formatter keeps its lists on the event's line (FMT-BREAK-032), so it is exempt like a property. Once an accessor has a body, or a comment sits between the accessors, the accessor list is laid out over several lines anyway.

Example — RH5527:

```csharp
class C
{
    int P { [return: A] get; set; }

    [B]
    int Q { [return: A] get; set; } = 1; // c

    int U { [return: A] get; set; } = Compute(1,
                                              2);

    int V { [return: A] get; set; }
        = 1;

    int
        W { {|RH5527:[return: A]|} get; set; }

    int R { {|RH5527:[return: A]|} get => 1; }

    int S { {|RH5527:[return: A]|} get; /* c */ set; }

    int T
    {
        {|RH5527:[return: A]|} get;
        set;
    }
}
```

### SHARED-ATTR-007 — The diagnostic is on the attribute list

A rule MUST report one diagnostic per misplaced attribute list, located on the whole list from its opening to its closing bracket.

Why: The list is the unit whose placement is wrong, and each list of a declaration is placed and fixed on its own.

Example: see SHARED-ATTR-004.

### SHARED-ATTR-008 — The separate-line fix breaks the line after the list

For a list that SHARED-ATTR-004 reports, the code fix of a rule that requires the list on its own line MUST replace the gap between the list's closing bracket and the first token after it with a line break and indent that token with spaces: four for each scope level that encloses the list. A scope level is each namespace, type, enum, block, switch statement, or accessor list whose braces enclose the list, and one more inside the statements of a switch section. The indentation MUST NOT depend on the column of the list or on the indentation of other lines. The inserted line break MUST use the line ending SHARED-FIX-008 specifies. For a list that only SHARED-ATTR-031 reports, that gap stays as written (SHARED-ATTR-032).

The indentation by scope levels applies to a list outside every initializer and anonymous object that no scope level encloses, or whose innermost enclosing opening brace stands on a line indented four spaces for each scope level, as counted above, that encloses that brace. For any other list outside them, SHARED-ATTR-021 withholds the fix; for a list inside one, SHARED-ATTR-009 gives the indentation, and SHARED-ATTR-033 withholds the fix where the declaration stands behind code on its line.

For every list that SHARED-ATTR-004 reports, one inside an initializer or anonymous object included, the code fix of a rule that requires the list on its own line MUST NOT be offered when the gap behind the list, which the fix would replace, holds text the parser skipped because of a syntax error. It is then withheld as a whole, also where it would break the line in front of the list too (SHARED-ATTR-032). The diagnostic is still reported. Skipped text in a gap the fix leaves as written does not withhold it.

Why: The fix makes only the change the diagnostic asks for. The indentation is the one the declaration has at its nesting depth, so a stray space in front of the list is not copied onto the declaration. The fix replaces the whole gap behind the list, so it would delete whatever else than whitespace stands there (SHARED-FIX-003); a comment, a directive, or disabled text there already keeps the list from being reported for that gap (SHARED-ATTR-005), which leaves skipped text.

Example — RH5511:

```csharp
class C
{
        {|RH5511:[A]|} C()
    {
    }
}
```

```csharp
class C
{
        [A]
    C()
    {
    }
}
```

Example — RH5513, applied to both diagnostics:

```csharp
namespace N
{
    class C
    {
        {|RH5513:[A]|} {|RH5513:[B]|} void M()
        {
        }
    }
}
```

```csharp
namespace N
{
    class C
    {
        [A]
        [B]
        void M()
        {
        }
    }
}
```

Example — RH5501, a `)` the parser skipped in the gap behind the list:

```csharp
{|RH5501:[assembly: System.CLSCompliant(true)]|} ) class C
{
}
```

is reported, and no code fix is offered: the fix would delete the `)`.

Example — RH5501, the same behind a directive:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} ) class C
{
}
```

is reported once, and no code fix is offered, not even one that breaks only the line in front of the list.

Example — RH5501, the `)` on the line below the list, in a gap the fix leaves as written:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|}
) class C
{
}
```

```csharp
using System;
[assembly: CLSCompliant(true)]
) class C
{
}
```

### SHARED-ATTR-032 — The separate-line fix breaks the line in front of the list

For a list that SHARED-ATTR-031 reports, the code fix of a rule that requires the list on its own line MUST break the line between the token in front of the list and the list's opening bracket, whatever that token is, without a blank line, and indent the new line with spaces as SHARED-ATTR-008 states: four for each scope level that encloses the list, and none for a list of the file. The line in front MUST NOT end in whitespace the gap held. Where SHARED-ATTR-004 reports the list as well, the same application MUST also break the line behind the list, as SHARED-ATTR-008 states; where it does not, whatever stands behind the list MUST stay as written, apart from the member SHARED-ATTR-026 separates, and behind a list that ends the file the fix MUST NOT write anything. The later lines of a list that spans several lines MUST stay as written. The inserted line break MUST use the line ending SHARED-FIX-008 specifies.

This requirement alone states the line break in front of a declaration's first list; SHARED-ATTR-026 states the one behind a member. The fix of a later list of a member MUST break the line in front of the member's first list in the same way when the last token of another member of the same member list stands in front of that first list on its line. For any other token in front, and for a declaration that is no member of a type, an extension block, a namespace, or a file, the fix of a later list MUST leave the gap in front of the first list as written.

The fix MUST NOT be offered when a gap in which it breaks the line in front of a list — the gap in front of the reported list, or, for a later list, the gap in front of the member's first list — holds text the parser skipped because of a syntax error. The diagnostic is still reported. Skipped text in front of a first list whose gap the fix of a later list leaves as written does not withhold that fix. For skipped text in the gap behind the list, SHARED-ATTR-008 states when the fix is withheld.

A comment that SHARED-FIX-017 counts withholds the fix when it stands on a line the fix changes: on the line of the list's opening bracket, in the gap in front of the list or elsewhere; where the fix also breaks the line behind the list, on the line of its closing bracket; where the fix of a later list breaks the line in front of the member's first list, on the line of that list's opening bracket, which can be another line; and where the fix separates the member from a member behind it (SHARED-ATTR-026), on the line of the member's last token, which can be another line too. A comment that SHARED-FIX-017 does not count, such as a documentation comment that documents the declaration, does not withhold it. SHARED-FIX-007 (*A comment in the gap*) decides on which side of the line break such a comment in the gap in front of the list stands; one that starts the new line stands behind the indentation.

Why: One application corrects the diagnostic (SHARED-FIX-001), so a list that shares its line on both sides gets both line breaks. The gap in front of a list that stands behind a member is the gap between two members as well; stating it here for every token in front gives it one owner and one result. The list gets the indentation its declaration gets under SHARED-ATTR-008, so the two line up; a list of the file stands at nesting depth zero and starts in the first column. The fix changes only the gaps the diagnostic is about (SHARED-FIX-006); the blank line in front of the list is the formatter's, and so is the place of an opening brace in front of it. It would have to delete skipped text or guess the line it belongs to (SHARED-FIX-003).

Example — RH5505, RH5517, and RH5530, applied to every diagnostic:

```csharp
using System; {|RH5505:[A]|} class B
{
} {|RH5505:[A]|}
class D
{
    int _a; {|RH5517:[A]|}
    int _b;

    int P
    {
        get => 1; {|RH5530:[A]|}
        set
        {
        }
    }
}

enum E
{
    V, {|RH5517:[A]|} W
}
```

```csharp
using System;
[A]
class B
{
}
[A]
class D
{
    int _a;
    [A]
    int _b;

    int P
    {
        get => 1;
        [A]
        set
        {
        }
    }
}

enum E
{
    V,
    [A]
    W
}
```

Example — RH5517 and RH5530, an opening brace in front of the list; the brace stays where it is:

```csharp
class D { {|RH5517:[A]|}
    int _a;

    int Q { {|RH5530:[A]|}
        get => 1;
    }
}

class F { {|RH5517:[A]|} int _b; }
```

```csharp
class D {
    [A]
    int _a;

    int Q {
        [A]
        get => 1;
    }
}

class F {
    [A]
    int _b; }
```

Example — RH5513, a statement and a `case` label in front of the list, applied to both diagnostics:

```csharp
class C
{
    void M(int i)
    {
        i++; {|RH5513:[A]|}
        void K()
        {
        }

        switch (i)
        {
            case 1: {|RH5513:[A]|}
                void L()
                {
                }

                break;
        }
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        i++;
        [A]
        void K()
        {
        }

        switch (i)
        {
            case 1:
                [A]
                void L()
                {
                }

                break;
        }
    }
}
```

Example — RH5513, an empty statement in front of the list; the fix starts no other line of the statements around it:

```csharp
class C
{
    void M(int i)
    {
        ; {|RH5513:[A]|}
        void K()
        {
        }

        i++; ; {|RH5513:[A]|} void L()
        {
        }
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        ;
        [A]
        void K()
        {
        }

        i++; ;
        [A]
        void L()
        {
        }
    }
}
```

Example — RH5505, the braces of a namespace in front of the list:

```csharp
namespace N { {|RH5505:[A]|} class C
    {
    }
}

namespace M
{
} {|RH5505:[A]|}
class D
{
}
```

```csharp
namespace N {
    [A]
    class C
    {
    }
}

namespace M
{
}
[A]
class D
{
}
```

Example — RH5513, a later list of a member behind another member, and of a member behind an opening brace; RH5527 reports the `return:` lists for the gap in front of them:

```csharp
class C
{
    int _a; [return: A] {|RH5513:[B]|} int M() => 0;
}

class D { [return: A] {|RH5513:[B]|} int M() => 0; }
```

```csharp
class C
{
    int _a;
    [return: A] [B]
    int M() => 0;
}

class D { [return: A] [B]
    int M() => 0; }
```

Example — RH5513, a later list on a line below the member's first list, with a comment on the line of the first list; its fix would split that line:

```csharp
class C
{
    int _a; /* c */ [return: A]
    {|RH5513:[B]|} int M() => 0;

    int _b; [return: A] // d
    {|RH5513:[B]|} int N() => 0;
}
```

Both are reported, and no code fix is offered (SHARED-FIX-017).

Example — RH5517, a documentation comment in the gap that documents the member, so SHARED-FIX-017 does not count it:

```csharp
enum E
{
    V, /** <summary>W</summary> */ {|RH5517:[A]|}
    W
}
```

```csharp
enum E
{
    V,
    /** <summary>W</summary> */ [A]
    W
}
```

Example — RH5517, comments on the line the fix would split:

```csharp
class C
{
    int _a; /* c */ {|RH5517:[A]|}
    int _b;

    int _c; {|RH5517:[A]|} // c
    int _d;
}
```

Both are reported, and no code fix is offered (SHARED-FIX-017).

Example — RH5501, applied to the one diagnostic:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} class C
{
}
```

```csharp
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

Example — RH5501, a list that ends the file:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|}
```

```csharp
using System;
[assembly: CLSCompliant(true)]
```

Example — RH5501, a list that spans two lines:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(
    true)]|}
class C
{
}
```

```csharp
using System;
[assembly: CLSCompliant(
    true)]
class C
{
}
```

Example — RH5501, a comment in the gap behind the list, on a line the fix leaves as it is; the fix changes only the gap in front of the list:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|}
// c
class C
{
}
```

```csharp
using System;
[assembly: CLSCompliant(true)]
// c
class C
{
}
```

Example — RH5501, comments on the line the fix would split:

```csharp
using System; /* c */ {|RH5501:[assembly: CLSCompliant(true)]|}
class C
{
}
```

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} // c
class C
{
}
```

Both are reported, and no code fix is offered (SHARED-FIX-017).

Example — RH5501, a documentation comment behind the list that documents the class, so SHARED-FIX-017 does not count it:

```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} /** <summary>C</summary> */ class C
{
}
```

```csharp
using System;
[assembly: CLSCompliant(true)] /** <summary>C</summary> */ class C
{
}
```

Example — RH5501, a `)` the parser skipped in the gap in front of the list:

```csharp
using System; ) {|RH5501:[assembly: CLSCompliant(true)]|}
class C
{
}
```

is reported, and no code fix is offered: the fix would delete the `)`.

Example — RH5513, a `)` the parser skipped in the gap in front of the member's first list, on the line of a later list and on the line above it:

```csharp
class C
{
    int _a; ) [return: A] {|RH5513:[B]|} int M() => 0;

    int _b; ) [return: A]
    {|RH5513:[B]|} int N() => 0;
}
```

Both are reported, and no code fix is offered: where the `)` belongs is not known.

### SHARED-ATTR-026 — The separate-line fix separates the member from the member behind it

When the code fix of a rule that requires the list on its own line fixes a list of a member, and another member of the same member list stands behind that member on the line of its last token after the fix, as SHARED-FIX-007 (*Shared line*) defines it, the fix MUST separate the two: a line break behind the member's last token. Where the other member stands behind the closing line of a documentation comment that spans several lines, SHARED-FIX-020 withholds the fix. The gap in front of the member is not this requirement's: SHARED-ATTR-032 states the line break there. SHARED-FIX-007 (*A comment in the gap*) decides on which side of the line break a comment in the gap stands. The line behind the line break MUST start with the indentation SHARED-ATTR-008 writes in front of the declaration — four spaces for each scope level that encloses the list — in front of what starts it. This holds whatever whitespace stands at the start of the line on which the member starts, such as spaces off the member's depth, and whatever that line begins with, also the header of a type written on one line: the fix neither copies that line's whitespace nor requires the line to begin with a member, as SHARED-FIX-007 (*Shared line*) does for a fix whose spec states nothing of its own. The line break MUST use the line ending SHARED-FIX-008 specifies. A line the fix does not start keeps its whitespace, such as the line of a member in front of the separated one, or the line of the list where no line break is written in front of it.

Why: The fix gives the declaration below the list the indentation of its nesting depth and never copies a stray space from the list's line (SHARED-ATTR-008). A member it separates from a sibling is code the fix moves onto a new line in the same way, so it gets the same indentation: the list, its declaration, and the member the fix separates line up, on whichever line the list stood. The nesting depth is known wherever the fix is offered (SHARED-ATTR-021), so the fix needs no member at the start of the line to take a column from, and a type written on one line, which RH5404 reports, is no exception.

Example — RH5511, a member in front of the list, whose line break is that of SHARED-ATTR-032, and a member behind the declaration, on lines indented off the depth:

```csharp
class C
{
        int _x; {|RH5511:[A]|} C() { }
}

class D
{
        {|RH5511:[A]|} D() { } int _y;
}

class AAttribute : System.Attribute
{
}
```

```csharp
class C
{
        int _x;
    [A]
    C() { }
}

class D
{
        [A]
    D() { }
    int _y;
}

class AAttribute : System.Attribute
{
}
```

`_x` and the list of `D` start lines the fix does not start, so they keep their eight spaces; the list of `C`, both declarations, and `_y` start lines the fix writes, at the depth of the class body.

Example — RH5511, a type written on one line; its line begins with the type's header, and the members are separated all the same; the line breaks in front of both lists are those of SHARED-ATTR-032:

```csharp
namespace N
{
    class C { int _x; {|RH5511:[A]|} C() { } }

    class D { {|RH5511:[A]|} D() { } int _y; }

    class AAttribute : System.Attribute
    {
    }
}
```

```csharp
namespace N
{
    class C { int _x;
        [A]
        C() { } }

    class D {
        [A]
        D() { }
        int _y; }

    class AAttribute : System.Attribute
    {
    }
}
```

Example — RH5511, a documentation comment in the gap on each side:

```csharp
class C
{
    int _x; /** c */ {|RH5511:[A]|} C() { } /** d */ int _y;
}

class AAttribute : System.Attribute
{
}
```

```csharp
class C
{
    int _x;
    /** c */ [A]
    C() { }
    /** d */ int _y;
}

class AAttribute : System.Attribute
{
}
```

Example — RH5511, a documentation comment in the gap on each side, where the document is parsed with documentation comments: each comment belongs to the token behind it — the list's `[` and `int` — and starts the next line with it, at the depth of the class body:

```csharp
class C
{
    int _x; /** c */ {|RH5511:[A]|} C() { } /** d */ int _y;
}

class AAttribute : System.Attribute
{
}
```

```csharp
class C
{
    int _x;
    /** c */ [A]
    C() { }
    /** d */ int _y;
}

class AAttribute : System.Attribute
{
}
```

Where the document is parsed without documentation comments, both comments stay behind the token in front of them, as `/* c */` and `/* d */` do in the example above.

Example — RH5513, a list that shares its line only with the member in front of it; the member behind the declaration is separated as well:

```csharp
class C
{
    int _x; {|RH5513:[A]|}
    int M() { return 1; } int _y;
}
```

```csharp
class C
{
    int _x;
    [A]
    int M() { return 1; }
    int _y;
}
```

Example — RH5517, enum members: the comma between two members belongs to no member, so `B` and `C` do not share a line as SHARED-FIX-007 (*Shared line*) defines it. Only the list is placed on its own line, with the line break of SHARED-ATTR-032 in front of it:

```csharp
enum E
{
    A, {|RH5517:[X]|} B, C
}

class XAttribute : System.Attribute
{
}
```

```csharp
enum E
{
    A,
    [X]
    B, C
}

class XAttribute : System.Attribute
{
}
```

### SHARED-ATTR-009 — Inside an initializer, the fix aligns with the declaration

When an initializer — object, collection, array, `with`, or complex-element initializer — or an anonymous object encloses the attribute list, the code fix of SHARED-ATTR-008 MUST instead indent the first token after the list with spaces to the column of the first token of the declaration the list belongs to.

Why: An initializer is aligned to its anchor rather than indented by nesting depth, so no depth gives the right column there. The declaration's own first token is already where the declaration starts, and aligning to it keeps every list of the declaration and the declaration in one column.

Example — RH5513:

```csharp
class C
{
    D _d = new D
    {
        H = () =>
        {
            {|RH5513:[A]|} void L()
            {
            }
        }
    };
}
```

```csharp
class C
{
    D _d = new D
    {
        H = () =>
        {
            [A]
            void L()
            {
            }
        }
    };
}
```

Example — RH5513, in an array initializer:

```csharp
class C
{
    System.Action[] _a =
    {
        () =>
        {
                {|RH5513:[A]|} void L()
                {
                }
        }
    };
}
```

```csharp
class C
{
    System.Action[] _a =
    {
        () =>
        {
                [A]
                void L()
                {
                }
        }
    };
}
```

### SHARED-ATTR-033 — Inside an initializer, the fix is withheld for a declaration behind code on its line

The code fix of a rule that requires the list on its own line MUST NOT be offered for any list of a declaration whose first token stands on the line of the token in front of it when an initializer or anonymous object, as SHARED-ATTR-009 names them, encloses the declaration. This holds for the first list as for a later one, also a later list that starts a line of its own, and whatever the token in front is: an opening brace, the end of a statement, or the colon of a label, a `goto` label included. The diagnostic is still reported, once for each list.

Why: Inside an initializer, the fix takes the column of the declaration from its own first token (SHARED-ATTR-009), and here that token stands behind other code on its line. Its column says where that code ends, not where the declaration belongs, and the nesting depth gives no column either, so the fix would have to repeat the formatter's alignment. A declaration with attributes behind other code inside an initializer is rare.

Example — RH5513, a list behind an opening brace, without and with its declaration on the line, and a list behind a statement:

```csharp
class C
{
    System.Action[] _a =
    {
        () =>
        { {|RH5513:[A]|}
            void L()
            {
            }
        },
        () =>
        { {|RH5513:[A]|} void L()
            {
            }
        },
        () =>
        {
            int i = 0; {|RH5513:[A]|}
            void L()
            {
            }
        }
    };
}
```

is reported, and no code fix is offered.

Example — RH5513, two lists of one declaration, a second list on a line of its own, and a list behind a `goto` label:

```csharp
class C
{
    System.Action[] _a =
    {
        () =>
        { {|RH5513:[A]|} {|RH5513:[B]|} void L()
            {
            }
        },
        () =>
        { {|RH5513:[A]|}
          {|RH5513:[B]|} void L()
            {
            }
        },
        () =>
        {
            goto x;
            x: {|RH5513:[A]|} void L()
            {
            }
        }
    };
}
```

is reported, and no code fix is offered. The lists of a declaration that starts its line are fixed as the examples of SHARED-ATTR-009 show.

### SHARED-ATTR-010 — The same-line fix joins the list and what follows

The code fix of a rule that requires the list on the line of what follows MUST replace the gap between the list's closing bracket and the first token after it, line breaks and blank lines included, with a single space.

Why: The fix makes only the change the diagnostic asks for and leaves the rest of the parameter list as written.

Example — RH5523:

```csharp
class C
{
    void M({|RH5523:[A]|}

           {|RH5523:[B]|}
           int a)
    {
    }
}
```

```csharp
class C
{
    void M([A] [B] int a)
    {
    }
}
```

### SHARED-ATTR-011 — The fix is withheld for a list with a comment or directive inside

Status: Retired — the formatter places a list with a comment, a directive, or disabled text between its brackets like every other list (FMT-BREAK-069), so the placement fix writes the layout the formatter gives, and the comment stays between the same two tokens; the fix is offered for such a list, as SHARED-ATTR-029 states.

### SHARED-ATTR-029 — A comment or directive inside the list does not withhold the placement fix

The code fix of a placement rule MUST be offered for an attribute list that holds a comment, a directive, or disabled text between its brackets, as for any other list, and MUST leave that trivia as written: it rewrites only the gap between the list's `]` and the first token after it (SHARED-ATTR-008, SHARED-ATTR-010) and, for a list that SHARED-ATTR-031 reports, the gap in front of the `[` (SHARED-ATTR-032). Between its brackets means in the trivia between two tokens of the list, from its `[` through its `]`, around the target's `:` and inside the argument list of one of its attributes as well. For a list that such trivia keeps over several lines, the line of its `]` counts (SHARED-ATTR-004). A comment, directive, or disabled text behind the `]` is not between the brackets; SHARED-ATTR-005 decides it. Trivia in front of the `[`, such as a documentation comment, is not between the brackets either and does not withhold the fix, unless it stands on a line the fix changes (SHARED-FIX-017). The fix is offered for the list of a field or an event field with a comment between its brackets too, although the formatter refuses such a declaration (FMT-UNSUP-004).

Why: The formatter places such a list like every other list (FMT-BREAK-069), so the fix writes what the formatter writes, and the gap it rewrites holds none of the trivia between the brackets: the comment stays between the same two tokens (SHARED-FIX-003). The maintainer decided that the fix is offered. The list-shape fixes rewrite the inside of the list and stay withheld for such a list (SHARED-ATTR-019, SHARED-ATTR-020).

Example — RH5513:

```csharp
class C
{
    {|RH5513:[A // c
    ]|} void N()
    {
    }

    {|RH5513:[A
#if DEBUG
    , B
#endif
    ]|} void O()
    {
    }
}
```

```csharp
class C
{
    [A // c
    ]
    void N()
    {
    }

    [A
#if DEBUG
    , B
#endif
    ]
    void O()
    {
    }
}
```

A comment on the line of the declaration that the fix moves:

```csharp
class C
{
    {|RH5513:[A /* c */]|} void M()
    {
    }
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5523:

```csharp
class C
{
    void M({|RH5523:[B // c
           ]|}
           int b)
    {
    }
}
```

```csharp
class C
{
    void M([B // c
           ] int b)
    {
    }
}
```

A comment on the line of the list and nothing behind the list on that line:

```csharp
class C
{
    void M({|RH5523:[A /* c */]|}
           int a)
    {
    }
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5513, a documentation comment in front of the list:

```csharp
class C
{
    /// <summary>M</summary>
    {|RH5513:[A]|} void M()
    {
    }
}
```

```csharp
class C
{
    /// <summary>M</summary>
    [A]
    void M()
    {
    }
}
```

### SHARED-ATTR-012 — The separate-line fix is withheld when an enclosing brace is missing

The code fix of a rule that requires the list on its own line MUST NOT be offered when a block, type, namespace, enum, switch statement, accessor list, initializer of any kind SHARED-ATTR-009 names, or anonymous object whose braces enclose the attribute list is missing its opening or closing brace. The diagnostic is still reported.

Why: The indentation of SHARED-ATTR-008 counts the enclosing braces; a brace the parser could not find drops a level silently, which is common in code that is being typed, and the fix would indent the declaration wrongly.

Example — RH5511:

```csharp
class C
{
    {|RH5511:[A]|} C()
    {
    }
```

is reported, and no code fix is offered.

### SHARED-ATTR-013 — A list with several attributes is reported

A rule that requires one attribute per list MUST report every attribute list of its target that holds more than one attribute and is not attached to an accessor, whether the list is on its own line or shares its line with other code, and whatever comments surround it. A list attached to an accessor is reported as SHARED-ATTR-014 specifies, and a lambda's own list is not reported (SHARED-ATTR-027). It MUST NOT report a list that holds one attribute.

Why: On a declaration every attribute gets a line of its own (FMT-STRUCT-028), so a change to one attribute changes exactly one line. A list with several attributes ties unrelated attributes to one line; where the list is placed is the placement rule's decision, not this one's.

Example — RH5514:

```csharp
class C
{
    {|RH5514:[A, B]|}
    void M()
    {
    }

    {|RH5514:[A, B]|} void N()
    {
    }

    [A]
    [B]
    void O()
    {
    }
}
```

### SHARED-ATTR-014 — Accessor lists of an inline auto-property are not split

A rule that requires one attribute per list MUST NOT report an attribute list of an accessor whose lists SHARED-ATTR-006 exempts from the separate-line placement. It MUST report every other list of its target that is attached to an accessor and holds more than one attribute, as SHARED-ATTR-013 specifies for other lists.

Why: Such an accessor list stays on the property's line (FMT-BREAK-024), so a second list would sit on the same line and only repeat the brackets; one list there says the same in less space. In an accessor list over several lines, each attribute has a line of its own to take, as on any other declaration; an accessor list with a body or a comment in it is laid out that way also where it was written on one line (SHARED-ATTR-006).

Example — RH5528:

```csharp
class C
{
    int P { [return: A, B] get; set; }

    int Q { [return: A, B] get; set; } = Compute(1,
                                                 2);

    int R
    {
        {|RH5528:[return: A, B]|}
        get;
        set;
    }

    int S { {|RH5528:[return: A, B]|} get => 1; }

    int T { {|RH5528:[return: A, B]|} get; /* c */ set; }

    event System.Action E { {|RH5528:[return: A, B]|} add { } remove { } }
}
```

### SHARED-ATTR-015 — The lists of one target are merged into the first

A rule that requires one list per target MUST report every attribute list it checks that follows another list of the same declaration naming the same target, and MUST NOT report the first such list or a list that is the only one of its target on the declaration. A lambda's own lists are not reported (SHARED-ATTR-027). A rule of the parameter or the type-parameter target does not check a `param:` or `typevar:` list attached to a node that is neither a parameter nor a type parameter (SHARED-ATTR-028). A list names the target its specifier names (SHARED-ATTR-002), with `param:` naming the parameter target and `typevar:` the type-parameter target; a list without a specifier names the target of the declaration it is attached to (SHARED-ATTR-001). A list with the `type:` specifier on a declaration other than a type or a delegate MUST NOT be reported and MUST NOT count as a list of any target. Lists of other targets between them do not separate the lists of one target.

Why: The compiler applies every list of one target alike, so separate lists only repeat the brackets. Lists that name different targets apply to different things, and merging them would move an attribute from one target to the other. The compiler ignores a `type:` list on such a declaration, so merging it would start applying its attributes.

Example — RH5524:

```csharp
record R([property: A] [B] {|RH5524:[property: D]|} int Id);

class C
{
    void M([A] {|RH5524:[B]|} {|RH5524:[param: D]|} int a, [A] int b, [A, B] int c, [A] [type: B] int d)
    {
    }
}
```

### SHARED-ATTR-016 — The list-shape diagnostic is on the attribute list

A list-shape rule MUST report one diagnostic per list it reports (SHARED-ATTR-013, SHARED-ATTR-015), located on the whole list from its opening to its closing bracket.

Why: The list is the unit that has the wrong shape. For lists that must be merged, the first list of a target is the one the others merge into, so it carries no diagnostic.

Example: see SHARED-ATTR-013 and SHARED-ATTR-015.

### SHARED-ATTR-017 — The split fix starts each further list on a new line

The code fix of a rule that requires one attribute per list MUST replace the reported list with one list per attribute, in the order the attributes were written, each list with the reported list's specifier, and MUST change nothing else (SHARED-FIX-006). Between its brackets, each list MUST hold nothing but the reported list's specifier, when it has one, and the list's attribute: the specifier as written, from the target name through the whitespace behind its colon, and the attribute as written, from its first token through its last. Whitespace and line breaks that stand in the reported list behind its `[`, in front of or behind a comma, or in front of its `]` belong to no list the fix writes. The first list stays where the reported list starts. Each list after the first MUST start a new line, behind the whitespace that stands at the start of the line on which the reported list starts, copied as SHARED-FIX-016 states. What stands in front of the reported list on its line — a comment or another attribute list — stays in front of the first list, and what follows the reported list on its line — a comment, whitespace, another attribute list, or the declaration the list belongs to — stays behind the last list. The line breaks between the new lists are the only line breaks the fix writes, and they MUST use the line ending SHARED-FIX-008 specifies.

This holds wherever the list stands: every other line, its indentation, the comments and directives on it, and whitespace at the end of a line stay as written, also where the braces around the list are indented differently from the list, a comment or a directive above or below the list stands in another column, a line ends in whitespace, or the list shares its line with other code, except where SHARED-ATTR-022 withholds the fix for a list behind a `{` on its line that is still open there, where SHARED-ATTR-023 withholds it for a line break the fix would copy or keep in another line ending, where SHARED-ATTR-025 withholds it for a list that holds a syntax error, and where SHARED-ATTR-030 withholds it for a list on a line that begins inside an attribute list with several attributes.

Why: The fix makes only the change the diagnostic asks for: the attributes keep their order and their target, and each further attribute gets a line of its own at the indentation the reported list's line already has. The code around the list is a layout the author chose, and placing the declaration or a neighbouring list on a line of its own is the job of the placement rules, which report it on their own. The whitespace between the attributes of the reported list only separated them inside one list; a created list holds a single attribute, so it has nothing left to separate, while the specifier and each attribute are the author's code and stay as written.

Example — RH5514, applied to both diagnostics:

```csharp
namespace N
{
    class C
    {
        /// <summary>M</summary>
        {|RH5514:[A, B]|}
        void M()
        {
        }

        {|RH5514:[method: A, B]|}
        // c
        void O()
        {
        }
    }
}
```

```csharp
namespace N
{
    class C
    {
        /// <summary>M</summary>
        [A]
        [B]
        void M()
        {
        }

        [method: A]
        [method: B]
        // c
        void O()
        {
        }
    }
}
```

Example — RH5514, inside a switch section:

```csharp
class C
{
    void M(int i)
    {
        switch (i)
        {
            case 1:
                {|RH5514:[A, B]|}
                void L()
                {
                }
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        switch (i)
        {
            case 1:
                [A]
                [B]
                void L()
                {
                }
                break;
        }
    }
}
```

Example — RH5514, the code around the list stays as written:

```csharp
namespace N
{
class C
{
#pragma warning disable CS0001
// c
    {|RH5514:[A, B]|}
        // d
    void M()
    {
    }
}
}
```

```csharp
namespace N
{
class C
{
#pragma warning disable CS0001
// c
    [A]
    [B]
        // d
    void M()
    {
    }
}
}
```

The class keeps its braces in column 0, the directive and the comments above and below the list keep their columns, and the new list starts in the column of the reported one. Likewise, `    int _f;   ` above the list, whitespace behind `[A, B]`, and a line that holds only whitespace next to the list keep their whitespace: whitespace behind the reported list stays behind `[B]`.

Example — RH5514, what each list holds between its brackets:

```csharp
class C
{
    {|RH5514:[ A(1) ,B( 2 ) ]|}
    void M()
    {
    }

    {|RH5514:[method :  A,
        B
    ]|}
    void O()
    {
    }
}
```

```csharp
class C
{
    [A(1)]
    [B( 2 )]
    void M()
    {
    }

    [method :  A]
    [method :  B]
    void O()
    {
    }
}
```

The space behind `[`, the spaces around the comma, the space in front of `]`, and the line breaks and indentation in front of `B` and in front of `]` belong to no new list. The space inside `B( 2 )`, the space between `method` and its colon, and the two spaces behind the colon are part of the attribute and the specifier, so every list keeps them.

Example — RH5514, a list that shares its line:

```csharp
class C
{
    [A] {|RH5514:[B, D2]|} void M()
    {
    }

    {|RH5514:[A, B]|} [D2] void N()
    {
    }

    /** c */ {|RH5514:[A, B]|}
    void O()
    {
    }

    [return: A] {|RH5514:[A, B]|} int R() => 0;
}
```

```csharp
class C
{
    [A] [B]
    [D2] void M()
    {
    }

    [A]
    [B] [D2] void N()
    {
    }

    /** c */ [A]
    [B]
    void O()
    {
    }

    [return: A] [A]
    [B] int R() => 0;
}
```

The list in front of the reported one, the list behind it, the comment, and the declaration stay where they are; the placement rules report the lists and declarations that now share a line, such as RH5513 for `[D2] void M()`. For RH5506, `[A, B] class C` becomes `[A]` and `[B] class C` in the same way, which RH5505 then reports.

Example — line endings: in a document whose line breaks are all CRLF, the line break the fix inserts between `[A]` and `[B]` is CRLF, and every other line break stays as it was. In a document whose line breaks are all a lone `\r`, the inserted line break is `\n`.

Example — `→` marks a tab. RH5506, the line of the reported list begins inside a documentation comment, behind a tab, which the fix copies as one space (SHARED-FIX-016):

```csharp
/** a
→*/ {|RH5506:[A, B]|}
class C
{
}

class AAttribute : System.Attribute
{
}

class BAttribute : System.Attribute
{
}
```

```csharp
/** a
→*/ [A]
 [B]
class C
{
}

class AAttribute : System.Attribute
{
}

class BAttribute : System.Attribute
{
}
```

### SHARED-ATTR-018 — The merge fix moves the attributes into the first list

The code fix of a rule that requires one list per target MUST merge every list of the reported list's target on that declaration (SHARED-ATTR-015) into the first of them, so that one application clears every diagnostic of that target on the declaration. The first list keeps its place and its specifier, holds the attributes of all merged lists in the order they were written, and is followed by one space. The other merged lists are removed together with the whitespace and line breaks around them. A token that followed a merged list — a list of another target or the declaration itself — MUST move onto the line of the code before it, with one space in between, unless that code still ends its line; then the token keeps its line breaks and indentation.

Why: The fix makes only the change the diagnostic asks for, for all lists of the target at once: a merge that left one list behind would still be reported. Removing the merged lists must not leave a lone line break behind in front of the parameter, and a token whose line still starts after a line break is left as written.

Example — RH5524:

```csharp
class C
{
    void M([A] {|RH5524:[B]|} int a,
           [A]
           {|RH5524:[B]|}

           int b,
           [A]{|RH5524:[D]|}{|RH5524:[B]|} int c)
    {
    }
}
```

```csharp
class C
{
    void M([A, B] int a,
           [A, B] int b,
           [A, D, B] int c)
    {
    }
}
```

Example — RH5524, with a list of another target in the group:

```csharp
record R([property: A]
         [D]
         {|RH5524:[property: B]|}
         int Id);
```

```csharp
record R([property: A, B] [D]
         int Id);
```

### SHARED-ATTR-019 — A comment or directive inside the list withholds the split fix

The span a rule that requires one attribute per list judges is the list's shape: the gaps between its opening bracket, its target specifier, its attributes, the commas between them, and its closing bracket. The rule judges the attributes that the analyzed build compiles (SHARED-DIAG-008): an `#if`, `#elif`, `#else`, or `#endif` directive, or code such a directive excludes, in one of those gaps MUST NOT keep the list from being reported, and neither MUST one inside an attribute, such as in its argument list, which lies outside that span.

The code fix of such a rule MUST NOT be offered when a comment, a preprocessor directive of any kind, or code that a conditional directive excludes lies inside the reported list, between its opening and its closing bracket — in one of the gaps above (SHARED-DIAG-008) or inside an attribute. A comment in front of the list or after it does not withhold it (SHARED-ATTR-017). The diagnostic is still reported.

Why: The rule judges the list the analyzed build compiles; another build is judged when it is analyzed. The split rewrites the separators between the attributes, so a comment inside the list would have to be moved to one of the new lists, and a directive inside it would end up off its own line; only the author can tell where it belongs.

Example — RH5506:

```csharp
{|RH5506:[A, /* c */ B]|}
class C
{
}

{|RH5506:[A,
#pragma warning disable CS0618
 B]|}
class E
{
}

{|RH5506:[A(1
#if DEBUG
 + 1
#endif
 ), B]|}
class F
{
}
```

is reported, and no code fix is offered. A conditional directive between the attributes withholds the fix as well:

```csharp
{|RH5506:[A,
#if DEBUG
 B,
#endif
 C]|}
class C
{
}
```

is reported, and no code fix is offered.

### SHARED-ATTR-020 — A comment or directive around the group withholds the merge fix

The span a rule that requires one list per target judges for a reported list is the stretch from the opening bracket of the first list of its target to the closing bracket of the reported list, with the lists between them. The rule judges the lists that the analyzed build compiles (SHARED-DIAG-008): an `#if`, `#elif`, `#else`, or `#endif` directive, or code such a directive excludes, in that stretch MUST NOT keep the reported list from being reported, and neither MUST one in front of the first list, or between the reported list and the token after it, which lie outside that span.

The code fix of such a rule MUST NOT be offered when a comment, a preprocessor directive, or disabled text lies between the opening bracket of the first list it would merge and the first token after the last of them, or when a directive lies directly in front of the first of them. A comment in front of the first list or after the token that follows the last list does not withhold it. The diagnostic is still reported.

Why: The rule judges the lists the analyzed build compiles; another build is judged when it is analyzed. The merge rewrites the whole stretch from the first to the last list and joins the token after it, so a comment there would be dropped or moved and a directive would end up off its own line, which does not compile. A directive in front of the first list belongs to the line the merge rewrites as well.

Example — RH5524:

```csharp
class C
{
    void M([A] /* c */ {|RH5524:[B]|} int a)
    {
    }

    void N([A] {|RH5524:[B]|} // c
           int a)
    {
    }

    void O([A]
           {|RH5524:[B]|}
           /* c */ int a)
    {
    }

    void P(
#if true
           [A] {|RH5524:[B]|} int a)
#endif
    {
    }
}

record R([property: A] [B /* c */] {|RH5524:[property: D]|} int Id);
```

is reported, and no code fix is offered. A conditional directive between the lists of one target withholds the fix as well:

```csharp
class C
{
    void M([A]
#if DEBUG
           [B]
#endif
           {|RH5524:[D]|} int a)
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH5524:

```csharp
class C
{
    void M(
           // c
           [A] {|RH5524:[B]|} int a,
           [A] {|RH5524:[B]|} int b
           /* c */)
    {
    }
}
```

```csharp
class C
{
    void M(
           // c
           [A, B] int a,
           [A, B] int b
           /* c */)
    {
    }
}
```

### SHARED-ATTR-021 — The separate-line fix is withheld when the enclosing brace is off its depth column

The code fix of a rule that requires the list on its own line MUST NOT be offered for a list outside every initializer and anonymous object (SHARED-ATTR-009) when the innermost opening brace that encloses the list, of the kinds SHARED-ATTR-008 counts, stands on a line that is not indented four spaces for each scope level, as SHARED-ATTR-008 counts them, that encloses that brace: one for each enclosing brace of those kinds, and one more inside the statements of a switch section, so the brace of a block among a section's statements is at the column of those statements. The indentation is counted in characters: every whitespace character in front of the line's first character that is not whitespace counts as one column, a tab in a comment or a string that starts on an earlier line included. The diagnostic is still reported. A list whose innermost enclosing brace stands on a line indented that way is fixed as SHARED-ATTR-008 states, as in its examples.

Why: SHARED-ATTR-008 indents the declaration by its nesting depth, which matches the formatter only where the enclosing brace sits at its own depth. A brace the formatter aligns to something else, such as a lambda's block aligned to the lambda in a wrapped argument (FMT-INDENT-028), puts the declaration in a column the nesting depth cannot give, and computing that column would repeat the formatter's indentation in the fix. Such a brace around an attribute list is rare. A tab counts as one column as in every other fix (SHARED-FIX-013), so this check needs no tab width of its own; the maintainer decided this.

Example — RH5513:

```csharp
using System;

class C
{
    void M()
    {
        Run(1, () =>
               {
                   {|RH5513:[A]|} void L()
                   {
                   }
               });
    }

    void Run(int a, Action f)
    {
    }
}
```

is reported, and no code fix is offered.

Example — `→` marks a tab. RH5513, the line of the enclosing brace begins inside a comment, behind three spaces and a tab, four characters, which is the column of its depth. The fix is offered:

```csharp
using System;

class C
{
    void M()
    /* a
   →*/ {
        {|RH5513:[A]|} void L()
        {
        }
    }
}

class AAttribute : Attribute
{
}
```

```csharp
using System;

class C
{
    void M()
    /* a
   →*/ {
        [A]
        void L()
        {
        }
    }
}

class AAttribute : Attribute
{
}
```

The other side: behind a single tab, the brace's line is indented by one character:

```csharp
using System;

class C
{
    void M()
    /* a
→*/ {
        {|RH5513:[A]|} void L()
        {
        }
    }
}

class AAttribute : Attribute
{
}
```

is reported, and no code fix is offered.

### SHARED-ATTR-022 — The split fix is withheld behind a `{` on the list's line that is still open there

The code fix of a rule that requires one attribute per list MUST NOT be offered when a `{` stands in front of the reported list on the line on which the list starts and the `}` that closes that `{` does not stand in front of the list on that line.

- **Which `{`.** Every `{` token counts, whatever it opens: a type, a namespace, an accessor list, a block, a switch statement, an initializer, or any other body. A `{` inside a literal, a comment, or disabled text is not a token and does not count.
- **In front of the list on its line.** Only a `{` whose token starts on the line of the reported list's `[`, in front of the `[`, counts. A `{` on a line above, and a `{` behind the list on its line, such as the body of the method the list belongs to, do not withhold the fix.
- **Not closed in front of the list.** A `{` whose `}` stands in front of the list on that line, such as the body of a method in front of the list, does not withhold the fix. One `{` that is still open there is enough, also behind a `{` that is closed.

What stands between that `{` and the list on their line does not matter. The diagnostic is still reported. Where the fix is not withheld, it is offered as SHARED-ATTR-017 states.

Why: On a line on which a `{` is still open when the list starts, the whitespace at the start of the line is the indentation of the code that owns that `{` or of code further out — the property of an accessor list, the type of a member, the namespace of a type, the member or statement that owns a block, the switch statement of a section — not of the declaration the list belongs to. A further list started behind it, as SHARED-ATTR-017 states, would stand in front of the rest of that body and its `}`, at the column of the code that owns the braces, which is a layout nobody writes. Laying the body out over several lines instead would change code beyond the reported list (SHARED-FIX-006). An attribute list behind an open `{` on its line is rare, and scanning the tokens in front of the list on its line for a `{` without its `}` is a cheap check. It replaces a list of the bodies that hold a declaration directly, which missed the lists whose `{` belongs to code further out, such as a lambda in a statement.

Example — a `{` in front of the reported list on its line that is still open there:

```csharp
namespace N { {|RH5506:[A, B]|} class E { } }

class C { {|RH5514:[A, B]|} void M() { } }

class C2 { Func<int> f = () => { {|RH5514:[A, B]|} int L() => 1; return L(); }; }

class C3 { void M() { } {|RH5514:[A, B]|} void N() { } }

class D
{
    void N() { {|RH5514:[A, B]|} void L() { } }

    void O() { Func<int> f = () => { {|RH5514:[A, B]|} int L() => 1; return L(); }; }

    void P(int x)
    {
        switch (x) { case 1: {|RH5514:[A, B]|} void L() { } break; }
    }

    public int Value { {|RH5518:[field: First, Second]|} get => 1; }

    public int Other { {|RH5531:[A, B]|} get => 1;
        set { } }
}
```

is reported, and no code fix is offered. In `C3`, the body of `M` is closed in front of the list, but the body of `C3` is still open.

Example — RH5518 and RH5514, the `{` on a line above the reported list:

```csharp
class C
{
    public int Value
    {
        {|RH5518:[field: First, Second]|} get => 1;
    }

    public int Other {
        {|RH5518:[field: First, Second]|} get => 1; }

    void M()
    {
        {|RH5514:[A, B]|} int L() => 1;
    }
}
```

```csharp
class C
{
    public int Value
    {
        [field: First]
        [field: Second] get => 1;
    }

    public int Other {
        [field: First]
        [field: Second] get => 1; }

    void M()
    {
        [A]
        [B] int L() => 1;
    }
}
```

Example — RH5514, a `{` in front of the reported list on its line that is closed there:

```csharp
class C
{
    void M() { } {|RH5514:[A, B]|} void N() { }
}
```

```csharp
class C
{
    void M() { } [A]
    [B] void N() { }
}
```

Example — RH5514, a `{` inside a literal in front of the reported list on its line:

```csharp
class C
{
    string s = "{"; {|RH5514:[A, B]|} void N() { }
}
```

```csharp
class C
{
    string s = "{"; [A]
    [B] void N() { }
}
```

The `{` of the literal is not a token, and the `{` of the body of `N` stands behind the list, so the fix is offered as SHARED-ATTR-017 states.

### SHARED-ATTR-030 — The split fix is withheld on a line that begins inside an attribute list with several attributes

The code fix of a rule that requires one attribute per list MUST NOT be offered when the line on which the reported list starts begins inside an attribute list that holds more than one attribute.

- **Begins inside.** The line break in front of that line stands between the `[` and the `]` of that other list: in one of its gaps or inside one of its attributes, the last one included. A line that begins with the `[` of a list, or behind its `]`, does not begin inside it, so another list in front of the reported one that starts on the same line does not withhold the fix.
- **More than one attribute.** A line that begins inside a list with one attribute, such as inside its argument list, does not withhold the fix.
- **Which list.** The other list counts whatever it is attached to, whichever rule checks it, and whether or not its own fix is offered.

The diagnostic is still reported. Where the fix is not withheld, it is offered as SHARED-ATTR-017 states. Once each attribute of the other list stands in a list of its own, the line no longer begins inside a list with more than one attribute, so this requirement no longer withholds the fix.

Why: A further list takes the whitespace at the start of the line on which the reported list starts (SHARED-ATTR-017), and here that line exists because of the shape of the other list: the split of that list removes its line breaks outside the attributes and moves its last attribute, with the reported list behind it, to a line of its own. The whitespace is then that of a continuation inside the other list, not the indentation of the declaration, and Fix All, which has to give the result of the single fixes (SHARED-FIX-002), would have to work out the line the other split leaves the reported list on. A list that breaks over lines and is followed by another list on its last line is rare, so the fix waits until the other list has its shape, which one Fix All application or one single fix gives it where its own fix is offered. Whether the line begins inside a list with several attributes is a cheap check of the lists around the start of the line. Some lines would survive the split, such as one that begins inside the last attribute; telling them apart would add conditions for a shape people seldom write.

Example — RH5514, the line of the second list begins inside the first list:

```csharp
class C
{
    {|RH5514:[A,
        B]|} {|RH5514:[D, E]|}
    void M()
    {
    }
}
```

is reported, and the code fix is offered for `[A, B]` but not for `[D, E]`. Fix All, applied once, gives the result of that one fix:

```csharp
class C
{
    [A]
    [B] {|RH5514:[D, E]|}
    void M()
    {
    }
}
```

The line of `[D, E]` now begins with the `[` of `[B]`, so its fix is offered:

```csharp
class C
{
    [A]
    [B] [D]
    [E]
    void M()
    {
    }
}
```

Example — RH5514, the line begins inside the last attribute, inside a list whose own fix is withheld (SHARED-ATTR-019), inside a list another rule checks, and inside a list of another declaration:

```csharp
class C
{
    [return: A, B(
        1)] {|RH5514:[D, E]|}
    int M() => 0;

    {|RH5514:[A, // c
        B]|} {|RH5514:[D, E]|}
    void N()
    {
    }

    void O([A,
        B] int x) { } {|RH5514:[D, E]|} void P() { }
}
```

is reported, and no code fix is offered.

Example — RH5514, the line begins inside a list with one attribute, and with the `[` of a list with several attributes:

```csharp
class C
{
    [B(
        1)] {|RH5514:[D, E]|}
    void M()
    {
    }

    {|RH5514:[A, B]|} {|RH5514:[D, E]|}
    void N()
    {
    }
}
```

```csharp
class C
{
    [B(
        1)] [D]
        [E]
    void M()
    {
    }

    [A]
    [B] [D]
    [E]
    void N()
    {
    }
}
```

### SHARED-ATTR-023 — The split fix is withheld for a line break it would copy or keep in another line ending

The code fix of a rule that requires one attribute per list MUST NOT be offered in each of the following cases. The diagnostic is still reported.

- **A line break in the target specifier.** The reported list has a target specifier, such as `field:`, and its first attribute starts on a later line than its `[`: a line break stands between the `[` and the target name, between the target name and its colon, or between the colon and the first attribute. A line break between two attributes, after the last attribute, or in a list without a target specifier does not withhold the fix.
- **Another line ending in the list.** The reported list, from its `[` through its `]`, holds a line break other than the line ending SHARED-FIX-008 detects for the document, also one inside a literal of an attribute argument, and also one between two attributes, which the fix does not keep. In a document whose line breaks are all a lone `\r`, the detected line ending is `\n`, so the fix is withheld for every list that holds a line break. A line break outside the list, such as the one that ends the list's line, does not withhold the fix, and a list whose line breaks are all the detected line ending keeps it, with each line break inside an attribute kept as written.

Why: The fix writes each new list as the specifier followed by one attribute, as written, so a line break in the specifier would be repeated in front of every attribute, which would lose the indentation of the first one, and a line break inside an attribute is kept. SHARED-FIX-008 requires a kept line break in the code a fix changes to take the detected line ending; the fix keeps the attributes as written, as the moves of SHARED-FIX-008's second paragraph keep their code, so it is withheld instead of rewriting it. A target specifier split from its attributes and a list with mixed line endings are rare, and both are found with a cheap check of the list's tokens and text.

Example — RH5518, a line break in the target specifier:

```csharp
class C
{
    {|RH5518:[field:
        A, B]|}
    int _f;
}
```

is reported, and no code fix is offered. With the line break between the attributes instead, the fix is offered:

```csharp
class C
{
    {|RH5518:[field: A,
        B]|}
    int _f;
}
```

```csharp
class C
{
    [field: A]
    [field: B]
    int _f;
}
```

Example — RH5514, another line ending in the list: in a document whose line breaks are CRLF, except the line break inside the argument list of `A`, which is LF,

```csharp
class C
{
    {|RH5514:[A(1,
      2), B]|}
    void M()
    {
    }
}
```

is reported, and no code fix is offered. In a document whose line breaks are all CRLF, the same list gets the fix, and the line break inside `A` stays as written:

```csharp
class C
{
    [A(1,
      2)]
    [B]
    void M()
    {
    }
}
```

In a document whose line breaks are all a lone `\r`, no fix is offered for this list, while `[A, B]` on one line gets it, with `\n` inserted between `[A]` and `[B]` (SHARED-ATTR-017).

### SHARED-ATTR-024 — A list inside a non-verbatim interpolation is not required on its own line before C# 11

A rule that uses this requirement and requires the list on its own line MUST NOT report an attribute list that stands, at any depth, inside an interpolation of an interpolated string that is not verbatim — one that starts with `$"`, not with `$@"` or `@$"` — when the code is compiled with C# 10 or earlier, such as the list of a local function in a lambda's block inside the interpolation; a lambda's own list is not reported anywhere (SHARED-ATTR-027). This holds also when a verbatim interpolated string lies between the list and that interpolation. A list inside an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains, the list of a declaration that only contains an interpolated string, and every list when the code is compiled with C# 11 or later MUST be judged as SHARED-ATTR-004 and SHARED-ATTR-031 state.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break (CS8967), so neither the list nor the token after it can start a new line inside it, and the change the rule asks for cannot be written there (SHARED-DIAG-011). An interpolation of a verbatim interpolated string accepts line breaks in every language version, and an interpolated string inside the declaration lies behind the gap the rule checks.

Example — RH5513 and RH5527:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $"a {F(() => { [A] int L() => 1; return L(); })} b {F(() => { [return: A] int L() => 2; return L(); })}";

    string N() => $@"x {$"a {F(() => { [A] int L() => 1; return L(); })} b"} y";

    void O()
    {
        {|RH5513:[A]|} int L() => $"{1}".Length;
    }
}
```

is reported only at `O` when the code is compiled with C# 10 or earlier. When it is compiled with C# 11 or later, the lists in `M` and `N` are reported as well:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b {F(() => { {|RH5527:[return: A]|} int L() => 2; return L(); })}";

    string N() => $@"x {$"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b"} y";
}
```

In an interpolation of a verbatim interpolated string, the list is reported in every language version:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $@"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b";
}
```

### SHARED-ATTR-025 — A syntax error inside the list withholds the split fix

The code fix of a rule that requires one attribute per list MUST NOT be offered when the reported list holds a syntax error between its `[` and its `]`, both included: a token of the list that the parser inserted as missing, such as the `]` itself or the name of an attribute, a token the parser skipped there, or any other syntax error the parser reports on a token, a node, or trivia of the list, also inside an attribute's argument list. A syntax error outside the list, such as in the parameter list or the body of the declaration the list belongs to, or anywhere else in the file, does not withhold the fix, which is then offered as SHARED-ATTR-017 states. The diagnostic is still reported.

Why: The split fix writes its lists without a formatter entry point, so SHARED-FIX-011 keeps it on offer in a file with a syntax error. Inside the list, the error breaks what SHARED-ATTR-017 assumes of a list: a missing `]` has no text, so the last list would end without one and its attribute would run into the code behind it, joining `B` and `void` into one identifier or joining the next line onto the list's line; a missing attribute name would become an empty list, and a skipped token would be dropped. Each of these changes the code's meaning or adds a compile error (SHARED-FIX-003). A list with a syntax error is rare, and the error is found with a cheap check of the list's tokens; the formatter never splits such a list, because it leaves a file with a syntax error unchanged (FMT-PIPE-005).

Example — RH5514, a missing `]`, behind which the method's declaration follows on the list's line and on the next line:

```csharp
class C
{
    {|RH5514:[A, B |}void M()
    {
    }

    {|RH5514:[A, B
|}    void N()
    {
    }
}
```

is reported, and no code fix is offered. The diagnostic ends where the parser placed the missing `]`, behind the whitespace and the line break that follow `B`.

Example — RH5514, a missing attribute name, an error inside an argument list, and a skipped token:

```csharp
class C
{
    {|RH5514:[A,, B]|}
    void M()
    {
    }

    {|RH5514:[A(1 +), B]|}
    void N()
    {
    }

    {|RH5514:[A, B ) ]|}
    void O()
    {
    }
}
```

is reported, and no code fix is offered. With the syntax error in the parameter list of the method instead of inside the list, the fix is offered:

```csharp
class C
{
    {|RH5514:[A, B]|}
    void M(int)
    {
    }
}
```

```csharp
class C
{
    [A]
    [B]
    void M(int)
    {
    }
}
```
