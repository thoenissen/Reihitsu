# A conditional directive in the checked code withholds a code fix, and never a report

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | SHARED-FIX-009 (the one statement of the rule), SHARED-DIAG-008, SHARED-FIX-003, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-012, SHARED-FIX-013, SHARED-FIX-015, SHARED-FIX-016, SHARED-DIAG-010, SHARED-ATTR-029, SHARED-BLANK-011 (example), SHARED-BODY-001, SHARED-BODY-005, SHARED-BRACE-002, SHARED-BRACE-003, SHARED-CASING-007, SHARED-CASING-010, SHARED-EMPTY-004, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-GETONLY-007, SHARED-HEADER-004, SHARED-ORDER-004, SHARED-ORDER-006, SHARED-ORDER-007, SHARED-ORDER-011, SHARED-REGGROUP-007, SHARED-STMT-006, SHARED-TRAIL-002, SHARED-USING-009, RH2001-004, RH2001-009, RH2005-001, RH2005-004 to RH2005-007, RH3001-006, RH3201-010 (example), RH3004-007 to RH3004-009, RH3108-001, RH5110-003, RH5129-005, RH5207-004, RH5601-001, RH5602-001, RH5604-001, RH5604-005, RH5604-006, RH5604-007, RH6004-004, RH7101-005, RH7102-006, RH7103-007, RH7107-005, RH7108-005, RH7109-001, RH7109-006, RH7207-001, RH7302-006, RH7306-005, RH7307-003, RH7309-004, RH7309-005, RH7311-004, RH8107-006, RH8107-008 (new), RH8201-003, RH8401-008. Retired: SHARED-FIX-018, SHARED-BRACE-004, SHARED-EMPTY-007, SHARED-ORDER-003, SHARED-ORDER-008, SHARED-REGGROUP-008, SHARED-TRAIL-004, RH2001-010, RH2005-008, RH3108-003, RH5601-005, RH5602-005, RH7301-006, RH8401-009. Examples only: RH5050-002, RH5052-002, RH5053-002, RH5104-007, RH5111-005, RH5117-004, RH5118-004, RH5125-005, RH5126-005, RH5127-005, RH5201-006, RH5604-006, RH6002-006, RH6016-004, RH8201-005 |

## What

Conditional directives are `#if`, `#elif`, `#else`, and `#endif`. Two rules replace the special cases that the code fixes and the analyzers had for them:

- **Code fixes.** A fix is withheld when a conditional directive stands in the code it is checked against: the smallest of a gap between two declarations, a member, a type, a using block, and the file that holds everything the fix changes, each with the gaps next to it. A fix that changes a name, an accessibility, or the kind of a declaration is also withheld when a conditional directive stands anywhere that declaration can be used; for a `partial` type, that is its whole project, and for a parameter, everywhere its member can be called. A few fixes that depend on more code than they change are checked against that code too. What excluded code says is never read (SHARED-FIX-009).
- **Diagnostics.** A conditional directive is never a reason not to report (SHARED-DIAG-008).

Not changed: every output of the formatter, the command-line tool, and the Playground; what every other directive, such as `#pragma` and `#region`, does to a fix; and that no fix is offered in a file whose text another build compiles as code (SHARED-FIX-012).

## Why

Each code fix decided on its own which conditional directives withheld it. Some compared names in excluded code, some counted only the directives next to what they moved, and some rebuilt parts of another build. Every new shape raised a new question. One rule that looks only at where the directives stand answers all of them, and it can only withhold a fix. Code next to a conditional directive is rare, and its author corrects it by hand.

## Visible output changes

### Fixes that are no longer offered

**A directive in the same member or next to it.** Input, for RH6024:

```csharp
class C
{
    int M(int a, int b)
    {
#if DEBUG
        M(b, a);
#endif
        return a+b;
    }

    int O(int a, int b)
    {
        return a+b;
    }

#if DEBUG
    void N()
    {
    }
#endif
}
```

Before: fixed, both methods return `a + b`. After: no fix offered for either. The same holds for every fix that changes something inside a member, such as the layout fixes of RH5101, RH5117, or RH5201, the RH3004 fix, the fixes of RH3202, RH3203, and RH3205 to RH3210, the RH2004 fix, and the RH7105 and RH7106 fixes.

**A directive in an accessor, accessor order.** Input, for RH7107:

```csharp
class C
{
    private int _a;

    int P
    {
        set
        {
#if DEBUG
            _a = 1;
#endif
            _a = value;
        }
        get
        {
            return _a;
        }
    }
}
```

Before: fixed, `get` moves in front of `set`. After: no fix offered.

**A directive in the type, for a fix that changes the order of its members, its head, or its braces.** Input, for RH7103:

```csharp
class C
{
    void M()
    {
    }

    static void N()
    {
    }

    void O()
    {
#if DEBUG
        M();
#endif
    }
}
```

Before: fixed, `N` moves in front of `M`. After: no fix offered. The same holds for the fixes of RH5404, RH5409, RH5412 to RH5416, RH5418, RH7102, RH7104, RH7109, and RH7309, for the attribute fixes of types, for RH2004 and RH7105 on a type, and for the last comma of an enum with only an `#endif` behind it, which was removed before.

**A directive in another declaration of a `partial` type** counts as one in the type. Input, for RH7103:

```csharp
partial class C
{
    void M()
    {
    }

    static void N()
    {
    }
}

partial class C
{
    void O()
    {
#if DEBUG
        M();
#endif
    }
}
```

Before: fixed. After: no fix offered. The fixes of the type's head, such as RH5412, and RH7109 behave alike.

**A `partial` type, a fix that changes a name or an accessibility.** Any file of the project can hold another declaration of the type, so a conditional directive in any file of the project withholds these fixes. Input, for RH7104 and RH4106:

```csharp
namespace N;

partial class C
{
    private int Value;

    int Read() => Value;
}

class D
{
}

#if X
public partial class C
{
    int Other() => Value;
}
#endif
```

Before: RH7104 was fixed, `internal partial class C`, and the build with `X` no longer compiled (CS0262); RH4106 was not fixed here, but it was where the excluded declaration stood in another file, or where the directive had nothing to do with `C`. After: no fix offered for either. The same holds for the name of a type parameter of the type (RH4121).

**A directive where a name can be used.** Input, for RH4106:

```csharp
class C
{
    private int Value;

    int Read()
    {
#if DEBUG
        System.Console.WriteLine();
#endif
        return Value;
    }
}
```

Before: fixed, renamed to `_value`. After: no fix offered, because the type holds a directive. For a name that is not private, one conditional directive in any file that can refer to it withholds the fix, also where the excluded code does not name it. The same holds for every renaming fix of the RH4### rules, for RH2001 (the type), and for RH2005 (every file that can refer to the field). It holds as well where the directive stands directly above a type without a namespace, such as an `#if` group around the last using directive.

**A parameter's name.** A call can write it as a named argument, so a parameter of a method, a constructor, a primary constructor, an indexer, or a delegate is checked wherever its member can be called. Input, for RH4105:

```csharp
class C
{
    public void M(int Value)
    {
    }
}

class D
{
    void N(C c)
    {
#if DEBUG
        System.Console.WriteLine();
#endif
        c.M(1);
    }
}
```

Before: fixed, `Value` becomes `value`; with `c.M(Value: 1);` in the excluded code, no fix was offered. After: no fix offered in both cases. A local variable, a type parameter of a method, and a parameter of a lambda or a local function are checked in the member that declares them.

**The `<returns>` element of a `void` member.** Input, for RH8107:

```csharp
class C
{
    /// <summary>Runs</summary>
    /// <returns>The count</returns>
    public
#if X
        int
#else
        void
#endif
        M()
    {
#if X
        return 1;
#endif
    }
}
```

Before: fixed, the element removed, which the build with `X` needs. After: no fix offered, for a directive anywhere in the documented member or next to it.

**A conditional directive behind the last using directive.** Input, for RH7203:

```csharp
using System.Linq;
using System;
#if DEBUG
class D
{
}
#endif

class C
{
}
```

Before: fixed, sorted. After: no fix offered; `reihitsu-format` still sorts the block.

**A conditional directive directly behind the element that needs a blank line behind it.** Input, for RH5051, and for RH5050, RH5052, and RH5053 likewise:

```csharp
using System;
#if NEVER
using System.Text;
#endif
class C;
```

Before: fixed, a blank line behind `#endif`. After: no fix offered.

**A region with both directives renamed, in a type that holds a conditional directive.** Input, for RH7302:

```csharp
class C
{
    #region fields

    int _a;

    #endregion // fields

    void M()
    {
#if DEBUG
        M();
#endif
    }
}
```

Before: fixed, both lines read `Fields`. After: no fix offered, because only the type holds both lines. A region directive in excluded code, which was corrected before unless its line could be text of a string, gets no fix either, from no rule.

**An indented conditional directive.** Input, for RH6004:

```csharp
class C
{
    void M(int x)
    {
        #if FEATURE
        x++;
        #endif
    }
}
```

Before: fixed, both directives in column 0. After: no fix offered. An indented `#pragma` is still fixed. The same holds for a tab (RH5601) or trailing whitespace (RH5602) on the line of a conditional directive. `reihitsu-format` still corrects all three.

**Line endings and the file's header.** The RH5604 fix rewrites every wrong line break of the file, so it is checked against the smallest piece that holds them all: one member, one gap, or, when they stand in several pieces, the type or the file. The RH8402 fix writes the file's header and is checked against the whole file. Before: a conditional directive withheld neither.

**Top-level statements, file attributes, and the head of a namespace.** They belong to no type, so a conditional directive anywhere in the file withholds a fix that changes one of them. Before: one elsewhere in the file did not.

### Fixes that are newly offered

**A documentation-style comment with XML.** Input, for RH8401:

```csharp
class C
{
    void M()
    {
        /// <summary>note</summary>
        M();
    }

    int _a;

    void N()
    {
#if DEBUG
        N();
#endif
    }
}
```

Before: no fix offered, because the file holds a conditional directive. After:

```csharp
class C
{
    void M()
    {
        // <summary>note</summary>
        M();
    }

    int _a;

    void N()
    {
#if DEBUG
        N();
#endif
    }
}
```

**An implicit interface implementation, with the directive outside the type and its interfaces.** For RH8201, an `#if` anywhere in the file of the type or of the interface withheld the fix. After, only one in or next to the type or one of its interfaces does.

**A string line that starts with `#` in an anonymous method.** Input, for RH3004:

```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = delegate () { return @"
# Title
"; };
    }
}
```

Before: no fix offered, because another build could read such a line as a directive. After:

```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = () => @"
# Title
";
    }
}
```

**A tab in a member that holds a conditional directive.** Input, for RH6024, where `→` marks a tab:

```csharp
class C
{
    void M()
    {
#if DEBUG
        M();
#endif
→→N();
    }

    void N()
    {
    }

    int P(int a)
    {
        return a+1;
    }
}
```

Before: no fix offered until the RH5601 fix had replaced the tabs; that fix was offered. After: no RH5601 fix in `M`, because of the directive, and such a tab blocks no other fix: `P` returns `a + 1`. A tab whose RH5601 fix no conditional directive withholds still blocks every other fix of its file.

**A field next to the word `required` or to an assignment in excluded code.** The RH2005 fix no longer searches a file for them. This offers no new fix, because every file that can refer to the field must be free of conditional directives.

### Diagnostics that are newly reported, each without a fix

**RH3108**, the semicolon that the formatter keeps for another build:

```csharp
class C
{
#if DEBUG
    int _x;
#endif
    int _y;
}{|RH3108:;|}
```

**RH5601, RH5602, and RH5604**, on a directive line in excluded code that can be text of a string; here for RH5601, where `→` marks a tab:

```csharp
class C
{
#if NEVER
    string _s = @"
#region A{|RH5601:→|}B
#endregion // A{|RH5601:→|}B
";
#endif
}
```

`reihitsu-format` keeps these lines. Such a tab withholds no other fix of the file, as before.

**RH3202, RH3203, and RH3205 to RH3208**, an `#if` group that lies only partly in the expression body; here for RH3202, in a build without `X`:

```csharp
class C
{
    int F() {|RH3202:=> 1
#if X
        + 1;
#else
        + 2|};
#endif
}
```

`reihitsu-format` keeps the expression body.

**RH7207**, a missing blank line between two groups in a block with a conditional directive:

```csharp
using {|RH7207:System|};
#if DEBUG
using System.Diagnostics;
#endif
using Microsoft.Win32;

class C
{
}
```

**RH7302, RH7306, RH7307, and RH7311**, a region named after a base type or an interface whose member only excluded code holds:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
    {|RH7302:#region myBase|}

#if FEATURE
    public override void M()
    {
    }
#endif

    #endregion
}
```

Before: none of these is reported.

### The page on all rules

`documentation/rules/general-notes.md`, *Code excluded by `#if`*, before:

```text
A code fix is not offered where it would have to change code that another build configuration compiles differently; correct such code by hand so that every configuration stays correct.
```

After:

```text
A code fix is not offered when an `#if`, `#elif`, `#else`, or `#endif` stands in the member, the type, or the block of `using` directives the fix would change, or directly next to it. A fix that changes a name is not offered when one stands anywhere the name can be used. Correct such code by hand so that every configuration stays correct.
```

## Decisions

### The rule for code fixes

The maintainer confirmed the two parts of the rule with their outputs: which piece is checked, that a directive directly in front of or behind it counts, that a name is checked wherever it can be used, that RH8201 is checked against the type and its interfaces, and that SHARED-FIX-012 stays. The maintainer accepted that harmless fixes are withheld too, and that one `#if` in a project withholds the fixes of its public names.

### The rule for diagnostics

The maintainer confirmed that a conditional directive is never a reason not to report, and that the author rearranges such code to get rid of the warning. RH7310 still leaves a region alone that holds excluded code, because it is not empty.

### What the two rules mean at their edges

The maintainer decided each of these:

- **Between two declarations.** A change there, such as a blank line, a documentation comment, or one `#region` line, is checked against the gap alone. RH8107 is the exception: whether its fix is right depends on the return type, so it is checked against the member it documents.
- **Directly above a type.** A directive there counts for the type's private names as for every other fix of the type. With a `namespace` line or a using directive in between, it does not.
- **`partial` types.** The type is all its compiled declarations in every file. A change of a name or an accessibility is checked against every file of the project, because an excluded declaration can stand in any of them. That the RH7109 fix still reorders the fields of a type for which only an excluded declaration states `[StructLayout]` is a known and accepted gap.
- **Parameters.** A parameter is checked wherever its member can be called, not only in the member. The fix would otherwise be newly offered where it breaks a named argument of another build.
- **Tabs.** A tab that the RH5601 fix may not replace because of a conditional directive blocks no other fix. Otherwise one tab would block every fix of the file until somebody replaces it by hand.
- **The page for users.** `documentation/rules/general-notes.md` states the rule in the words shown above.

### What follows from the rules

These follow from the confirmed rules, and the maintainer was shown the first three together with the answers above and did not object:

- **A gap that the formatter does not join because of a directive of any kind** stays unreported, as today. The reason is the directive line, which is the same in every build, and not that a directive is conditional.
- **RH3202, RH3203, and RH3205 to RH3208** report a member whose expression body holds only a part of an `#if` group. A `#pragma` pair in the same places is reported, so the condition alone was the reason for the silence.
- **The space on the line of a conditional directive** (RH6004, RH5601, RH5602) gets no exception: telling harmless fixes apart needs a list.
- **RH5604** follows the smallest piece that holds the line breaks its fix rewrites, like every other fix.
- **A string line that starts with `#`** no longer withholds the RH3004 fix, for the reason that frees RH8401 from directives elsewhere in the file.
- **RH2001** changes the kind of a property and most often its name, and the confirmed rule names it next to the renaming fixes, so in a `partial` type it is checked like them, also where the name stays.
- **RH7109-001** no longer leaves a field undecided that holds a conditional directive. The rule reports such a field already, so no output changes.

### One statement

SHARED-FIX-009 takes the rule and keeps its ID, since it already stated that no fix works out another build. Every requirement that only repeated it for one fix is retired or shortened. RH8107-008 and RH8201-003 name the code that these two fixes depend on beyond what they change. A requirement that withholds a fix for a comment or for a directive of any kind stays.

### The line ending of a kept directive line

RH5604-007 follows the rule for diagnostics, although the maintainer did not name it: its only reason was what another build makes of the line. The line is reported, and it still does not count for the predominant line ending, so the rule and the formatter name the same one.

## Alternatives considered

- **Offer a fix although another build may break** — rejected by the maintainer: risky fixes are not a goal.
- **Check the whole file for every fix** — rejected by the maintainer: one `#if` at the using directives would withhold every fix of the file.
- **Search excluded code for the name a fix changes** — rejected by the maintainer: excluded code is never interpreted.
- **Let the formatter follow the rule** — rejected: whole-document formatting is another topic.
- **Check a change between two declarations against the declaration behind it** — rejected by the maintainer: the fix touches neither declaration.
- **Check a parameter in its member only** — rejected by the maintainer: the fix would be offered where a named argument in excluded code breaks.
- **Check every fix of a `partial` type against the whole project** — rejected by the maintainer: it takes the ordering fixes from every such type for one very rare shape.
- **Exempt the RH5601 fix from the rule** — rejected by the maintainer: one rule without exceptions.
