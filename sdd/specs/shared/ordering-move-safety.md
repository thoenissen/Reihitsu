# Shared — Ordering move safety

| | |
|---|---|
| ID prefix | SHARED-ORDER |
| Status | Active |
| Code owners | `OrderingMoveSafety`, `OrderingDeclarationUtilities`, `AccessorOrderingUtilities`, `TypeMemberOrderingCodeFixProviderBase` |
| Uses | RH7102-006, RH7309-005, SHARED-DOC-004, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-009, SHARED-TYPEREGION-006, SHARED-COMMENT-001 |

This spec covers how the code fixes of the ordering rules move one declaration in front of an earlier sibling, and when such a move is refused. It applies to the member reordering fixes (RH7102 constants before fields, RH7103 static before instance, RH7109 readonly before non-readonly) and to the accessor reordering fixes (RH7107 property accessors, RH7108 event accessors). SHARED-ORDER-007 and SHARED-ORDER-011 also apply to the RH7309 fix, which reorders region blocks. It also states the region scope that every rule ordering the members of a type shares (SHARED-ORDER-004), RH7110 included, which offers no fix. Apart from that scope, which declaration a rule reports and where it should go is each rule's own spec; this spec owns the move and its guards.

## Non-goals

- Which members a rule reports, apart from the region scope of SHARED-ORDER-004, and which earlier sibling a fix chooses as the target — each rule's own spec.
- Layout of the moved code after the move — SHARED-FIX-007. This spec only fixes which trivia travels and which stays.
- Reordering of using directives (SHARED-USING) and of whole regions (RH7309).
- Rules that report an ordering problem without offering a fix, such as RH7110, apart from the region scope of SHARED-ORDER-004.

## Requirements

### SHARED-ORDER-001 — A move stays in one list and goes forward

A fix MUST move a declaration only within the list it belongs to — the members of one type declaration, or the accessors of one accessor list — and only in front of a sibling that precedes it. Members of another part of a `partial` type, of a nested type, or of another accessor list MUST NOT be involved.

Why: Each list is one scope, and the move changes nothing but the position inside it. Moving forward only keeps every move describable as "the moved node, then the crossed nodes", which is what the guards in SHARED-ORDER-004 to SHARED-ORDER-006 inspect.

Example:

```csharp
public class C
{
    private int _value;

    public int Value
    {
        set
        {
            _value = value;
        }

        get
        {
            return _value;
        }
    }
}
```

```csharp
public class C
{
    private int _value;

    public int Value
    {
        get
        {
            return _value;
        }

        set
        {
            _value = value;
        }
    }
}
```

### SHARED-ORDER-002 — Separators stay, attached trivia travels

A move MUST keep each blank-line separator at the position it occupied: the whitespace and line breaks in front of a declaration's first comment, documentation comment, or directive belong to the slot, not to the declaration. Comments, documentation comments, directives, and disabled text in the moved declaration's leading trivia MUST travel with it, together with the indentation in front of its first token. The column each of those lines takes at the new position is SHARED-FIX-007's (*Moved code*): a line that holds nothing but comments, the first of them in column 0, keeps column 0.

Why: A blank line separates two positions, and a comment or documentation comment describes the declaration below it. A plain remove-and-insert would carry the separator away with whichever declaration happens to own it in the trivia and leave the moved member glued to the type's opening brace.

Example:

```csharp
public class TestClass
{
    public void Run()
    {
    }

    /// <summary>
    /// Creates a new instance
    /// </summary>
    public static void Create()
    {
    }
}
```

```csharp
public class TestClass
{
    /// <summary>
    /// Creates a new instance
    /// </summary>
    public static void Create()
    {
    }

    public void Run()
    {
    }
}
```

### SHARED-ORDER-003 — A conditional directive is not torn from its partner

Status: Retired — a fix that moves a member is checked against the whole type, and one that moves an accessor against the whole member, so SHARED-FIX-009 withholds it for every conditional directive there. SHARED-ORDER-004 states which code the moved and the crossed span are.

### SHARED-ORDER-004 — A region boundary is not crossed

A rule that checks the order of the members of a type declaration MUST check each top-level region of the declaration (SHARED-TYPEREGION-006) on its own, and a rule that checks the order of the members of an extension block MUST check each top-level region of the block on its own: it MUST compare a member only with members that lie in the same top-level region, or, for a member that lies outside every top-level region, only with members that lie outside every top-level region too. A member that lies in a region nested in a top-level region belongs to that top-level region and MUST be compared with the other members of it. The *moved span* is the full span of the moved declaration, and the *crossed span* that of the declarations it crosses, from the target's first trivia to the moved declaration's first trivia, including directives after an attribute list or between modifiers. A fix MUST NOT offer a move when the moved span or the crossed span contains a `#region` or `#endregion` whose partner lies outside that span.

The top-level regions of an extension block MUST be the ones SHARED-TYPEREGION-006 states for a type declaration, with the block in place of the type, and a member MUST count as lying in one of them as SHARED-TYPEREGION-006 states for a type's member. A region whose directives lie between the members of an extension block belongs to the block, not to the type that contains it, and is not one of that type's top-level regions (SHARED-TYPEREGION-006).

Why: A type organized in regions has chosen its outline by region, and each region is read on its own. The members of an extension block are checked like the members of a type, so the outline the author chose inside a block is read the same way, and that outline is the block's own: a region inside the block does not divide the containing type's members, and a region of the containing type around the whole block does not divide the block's members. Comparing a member with one in another region would ask it to leave the region its author chose. A nested region is a sub-heading of the region around it, so its members are read in order with the rest of that region. Moving the directive with the declaration, or moving the declaration across it, puts declarations in a region the author did not choose. Regions are excluded from SHARED-ORDER-005, so this requirement is their only guard.

Example — the members are compared only within their own top-level region:

```csharp
public class C
{
    #region Instance

    private int _a;

    public void Run()
    {
    }

    #endregion

    #region Shared

    public int B;

    public static void Create()
    {
    }

    #endregion
}
```

is not reported: RH7103 does not compare `Create` with `Run`, and RH7110 does not compare `B` with `_a`, because each pair lies in two top-level regions.

Example — the two top-level regions of an extension block:

```csharp
public static class E
{
    extension(int value)
    {
        #region Instance

        private int Twice() => value * 2;

        #endregion

        #region Shared

        public static int Zero() => 0;

        public int Thrice() => value * 3;

        #endregion
    }
}
```

is not reported: RH7110 does not compare `Zero` or `Thrice` with `Twice`. Without the two regions, it would report both.

Example — a region of the containing type around the whole extension block does not split the block's members:

```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public int Twice() => value * 2;

        public static int {|RH7103:Zero|}() => 0;
    }

    #endregion
}
```

The RH7103 fix gives:

```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public static int Zero() => 0;

        public int Twice() => value * 2;
    }

    #endregion
}
```

The `#region Extensions` pair belongs to `E` and holds the block as one member of `E`; the block's own members lie outside every top-level region of the block, so `Zero` is compared with `Twice`.

Example — RH7102, where the field and the constant lie in two top-level regions:

```csharp
class C
{
    #region Fields

    private int _count;

    #endregion

    #region Constants

    private const int Max = 1;

    #endregion
}
```

is not reported.

Example — a region boundary in the crossed span:

```csharp
public class TestClass
{
    #region Fields
    private int _instance;
    private static int _static = 1;
    #endregion
}
```

is reported by RH7103, and no code fix is offered: the `#region` line belongs to the leading trivia of `_instance`, so it lies in the crossed span without its partner.

### SHARED-ORDER-005 — A position-sensitive directive blocks the move

A fix MUST NOT offer a move when the leading trivia of the moved declaration or of a crossed declaration contains a directive that is neither a conditional directive nor a region directive — `#pragma`, `#nullable`, `#line`, `#error`, `#warning`, or any other kind.

Why: These directives apply from their position onwards, so moving code across them, or moving them with code, changes which code they cover. Every kind counts, so a directive kind the guard does not know about refuses the move instead of slipping through.

Example:

```csharp
public class C
{
    public void Run()
    {
    }

#pragma warning disable CS0168
    public static void Create()
    {
    }
}
```

is reported by RH7103, and no code fix is offered.

### SHARED-ORDER-006 — Balanced region pairs travel intact

A move MUST stay available when every region directive in the moved span and in the crossed span (SHARED-ORDER-004) has its partner in the same span, every other directive in either span is one that SHARED-ORDER-011 keeps, and, for a member reordering fix, SHARED-ORDER-007 does not refuse it. Any other directive that is neither a conditional nor a region directive refuses the move wherever it stands in either span: in a declaration's leading trivia under SHARED-ORDER-005, and anywhere else in the spans under this requirement. A conditional directive withholds the fix as SHARED-FIX-009 states, in the spans and elsewhere in the type or, for an accessor, in the member.

Why: A complete region pair inside one half moves or stays as one unit, so it holds the same code before and after the move. Refusing it would give away safe ground.

Example — a balanced region pair in a crossed accessor's body, for RH7107:

```csharp
public class C
{
    private int _a;

    public int A
    {
        set
        {
            #region Set
            _a = value;
            #endregion
        }

        {|RH7107:get|}
        {
            return _a;
        }
    }
}
```

```csharp
public class C
{
    private int _a;

    public int A
    {
        get
        {
            return _a;
        }

        set
        {
            #region Set
            _a = value;
            #endregion
        }
    }
}
```

With `#if DEBUG` and `#endif` in place of the region directives, no code fix is offered (SHARED-FIX-009).

### SHARED-ORDER-011 — A warning or nullable pair that ends its own effect inside one declaration travels intact

A `#pragma warning` or `#nullable` directive in the moved span or in the crossed span MUST NOT refuse a move when all of these hold:

- **Inside one declaration.** The directive stands in the leading trivia of a token of one declaration of the list the move reorders — a member, or an accessor (SHARED-ORDER-001) — that lies wholly in the moved or the crossed span, and that token is not the declaration's first token. For RH7309, the declarations are the members of the type that lie wholly in one of its region blocks or in the code between two consecutive blocks — every span that RH7309-005 inspects, whether or not the reorder changes its place. A directive in the leading trivia of a declaration's first token is SHARED-ORDER-005's and still refuses the move. A member of a nested type is part of the nested type's declaration.
- **Pairs.** The directives of the declaration of the directive's kind — `#pragma warning` or `#nullable` — read in the order of the text, form consecutive pairs, each an opening directive followed directly, among the declaration's directives of that kind, by its closing directive:
  - for `#pragma warning`, a `#pragma warning disable` followed by a `#pragma warning restore` that names the same diagnostic IDs in the same order, each written as in the `disable`, or that names none where the `disable` names none;
  - for `#nullable`, a `#nullable enable` or `#nullable disable` followed by a `#nullable restore` with the same target — `warnings`, `annotations`, or none.
- **Nothing open in front.** The directives of the pair's kind that stand in the document in front of the moved and the crossed span — in front of the target's first trivia, for RH7309 in front of the type's first region block — form consecutive pairs as *Pairs* states. They need not stand inside one declaration: a closed pair in front, such as one inside an earlier member's body or around an earlier type, leaves the project's setting behind it. A directive of the kind in front that is not part of such a pair — a lone one, such as a file-level `#pragma warning disable CS1591`, whatever IDs it names — refuses the move. A directive in excluded code is not read (SHARED-FIX-009).

Every other `#pragma warning` or `#nullable` directive in either span still refuses the move (SHARED-ORDER-006): one in a declaration's leading trivia, a lone one, one whose closing directive names other IDs or another target, a `#nullable enable` or `#nullable disable` closed by the opposite setting instead of `#nullable restore`, two opening directives in a row, and a pair with a directive of its kind in front of the spans that is not part of a closed pair there. Every directive that is neither a conditional, a region, a `#pragma warning`, nor a `#nullable` directive, such as `#line`, `#error`, `#warning`, or `#pragma checksum`, refuses the move wherever it stands in either span.

Why: `#pragma warning restore` and `#nullable restore` do not return to the setting in effect in front of the pair; they return to the project's setting. A pair therefore ends its own effect only where nothing of its kind is in effect in front of it, and moving code across a pair that does not changes which code the earlier directive governs (SHARED-FIX-003, *Comments and directives in place*): a member moved from behind the pair to in front of it falls under an earlier `#pragma warning disable` that the pair's `restore` ended for it. With every directive of the kind in front of the spans closed by its pair, the project's setting is in effect where the spans begin, so every declaration of the spans starts and ends at that setting, so a pair that opens and closes inside one declaration governs only that declaration's code and moves or stays with it, as a balanced region pair does (SHARED-ORDER-006). Each condition is a check of where a directive stands and what it names, read from the syntax tree; comparing IDs as written refuses a pair spelled two ways, such as `168` and `CS0168`, which can only withhold the fix.

Example — a pair inside a crossed member's body, for RH7103:

```csharp
public class C
{
    public void Run()
    {
    }

    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }

    public static void {|RH7103:Create|}()
    {
    }
}
```

```csharp
public class C
{
    public static void Create()
    {
    }

    public void Run()
    {
    }

    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }
}
```

A `#nullable disable` closed by `#nullable restore` in the same place keeps the move as well; closed by `#nullable enable`, it refuses it.

Example — a lone directive inside a crossed member's body, for RH7103:

```csharp
public class C
{
    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
    }

    public static void {|RH7103:Create|}()
    {
    }
}
```

is reported, and no code fix is offered: the `disable` governs `Create` as long as `Create` stands behind it. The same holds when the closing directive is `#pragma warning restore CS0219`.

Example — a directive of the pair's kind in front of the spans, for RH7103:

```csharp
#pragma warning disable CS1591
public class C
{
    public void Run()
    {
    }

    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }

    public static void {|RH7103:Create|}()
    {
    }
}
```

is reported, and no code fix is offered: a `#pragma warning` directive in front of the spans that no `restore` closes refuses the move, whichever IDs it names. With `#pragma warning disable CS0168` in that place, the move would be wrong: `Create` stands behind the `restore` and is not governed by that `disable`, and moved in front of `Run`, it would be.

Example — a closed pair in front of the spans, for RH7103:

```csharp
public class C
{
    public static void Log()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }

    public void Run()
    {
    }

    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }

    public static void {|RH7103:Create|}()
    {
    }
}
```

```csharp
public class C
{
    public static void Log()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }

    public static void Create()
    {
    }

    public void Run()
    {
    }

    public void Reset()
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
    }
}
```

A pair whose directives stand in the leading trivia of two members, as in RH7102-006's example, is SHARED-ORDER-005's and refuses the move.

### SHARED-ORDER-007 — Initializer execution order is kept

A member reordering fix — RH7102, RH7103, or RH7109 — MUST NOT offer a move when the moved declaration has a runtime initializer and a member of the same context that the move crosses — both static or both instance — also has one. A `const` field has no runtime initializer.

A member reordering fix MUST NOT offer a move either when it would reorder the instance fields of a type whose field order sets its layout (SHARED-FIX-003, *Run time*). A move of a method, of a static member, or of a constant reorders no instance field.

The fix counts the members as the analyzed build compiles them. A conditional directive anywhere in the type withholds the fix (SHARED-FIX-009), so no member of excluded code is there to count.

An instance property counts as having a backing field, which counts as an instance field of the layout (SHARED-FIX-003, *Run time*), unless it is abstract or extern, or every accessor of its accessor list has a body or an expression body — or it has an expression body in place of an accessor list — and none of its tokens is the `field` keyword. One accessor without a body is enough: `get => 0; set;` counts just as `get; set;` does. The count reads the accessors of the declaration and nothing else, also for a partial property: the defining declaration of a partial property, whose accessors have no body, counts, and so does an implementing declaration with an accessor without a body or with `field`, although the compiler declares at most one backing field for both. An implementing declaration whose accessors all have a body or an expression body that does not use `field`, such as `get => 0; set { }`, does not count, and neither does an expression-bodied property that does not use `field`.

Every member reordering fix applies both guards. RH7102 moves only constants, which have no runtime initializer and take no place in the layout, so neither guard refuses its move. RH7309 counts initializers and instance fields the same way over the region blocks whose order its fix changes.

Why: Initializers run in declaration order within their context, the static ones in the static constructor and the instance ones in each instance constructor. Swapping two of them can change observable values silently. Static and instance initializers run at different times, so crossing a member of the other context is safe. Whether the compiler declares a backing field for a property depends on how its declarations, accessors, and the `field` keyword combine; one condition on the shape of the accessors that counts too many backing fields rather than too few can only refuse a move that reorders layout fields, and it keeps the guard to one condition.

Example:

```csharp
public class TestClass
{
    private int _instance;
    private static int _a = Compute();
    private static int _b = _a;

    private static int Compute() => 1;
}
```

Both `_a` and `_b` are reported by RH7103. For `_b` alone, no code fix is offered, because it would cross `_a`. For `_a`, the fix is offered; once it is applied, `_b` no longer crosses an initialized static member and is fixed too.

An accessor without a body gives the property a backing field also when another accessor of the list has a body, for RH7309:

```csharp
public struct S : System.IComparable
{
    #region IComparable

    public int Value
    {
        get => 0;
        set;
    }

    public int CompareTo(object obj)
    {
        return 0;
    }

    #endregion // IComparable

    {|RH7309:#region Fields|}

    private int _x;

    #endregion // Fields
}
```

is reported, and no code fix is offered: `set;` gives `Value` a backing field, and the reorder would put `_x` in front of it. When both accessors have a body or an expression body that does not use `field`, such as `get => 0;` and `set { }`, `Value` declares no backing field, and the fix moves the `Fields` block in front of the `IComparable` block.

A declaration of a partial property counts by its own accessors, for RH7309:

```csharp
public partial struct S
{
    public partial int Value { get => 0; set { } }
}

public partial struct S : System.IComparable
{
    #region IComparable

    public partial int Value { get; set; }

    public int CompareTo(object obj)
    {
        return 0;
    }

    #endregion // IComparable

    {|RH7309:#region Fields|}

    private int _x;

    #endregion // Fields
}
```

is reported, and no code fix is offered: the defining declaration's accessors have no body, so `Value` counts as having a backing field in front of `_x`, although its implementing declaration declares none. The same holds when the region block holds an implementing declaration with an accessor without a body, such as `public partial int Value { get => 0; set; }`, and the other part the defining declaration. When the region block holds the implementing declaration `public partial int Value { get => 0; set { } }` and the other part the defining declaration, the block's declaration does not count, and the fix moves the `Fields` block in front of the `IComparable` block.

Crossing an instance initializer is allowed:

```csharp
public class C
{
    private int _instance = 1;

    // The shared counter
    private static int _count = 0;
}
```

```csharp
public class C
{
    // The shared counter
    private static int _count = 0;

    private int _instance = 1;
}
```

### SHARED-ORDER-008 — A conditional directive in the moved or the crossed span refuses a member move

Status: Retired — a fix that moves a member is checked against the whole type, and one that moves an accessor against the whole member, so SHARED-FIX-009 withholds it for every conditional directive there. It reads no excluded code, counts no member of it, and asks nothing about the layout that another build gives the type.

### SHARED-ORDER-009 — A move moves whole lines

A fix MUST NOT offer a move unless it moves whole lines: no token outside the moved declaration stands on a line that holds a token of it, and no token stands in front of the target declaration on the line of its first token. A declaration that shares a line with another declaration, or with a brace of the type or the accessor list, is such a token. The leading trivia of the moved declaration and of the target MUST start their line as well: no token stands in front of the first comment, documentation comment, or directive of that leading trivia on its line. A `///` comment written behind code, which documents the declaration below it when the documentation mode is `Parse` or `Diagnose` (SHARED-DOC-004), is leading trivia that does not start its line; a move of the declaration it documents, or a move in front of that declaration, is not offered. Declarations that the move crosses may share lines with each other: the declarations on one line keep that line, as written, and take the position of the first of them as one block behind the moved declaration. For an accessor move, this holds for an accessor list whose opening and closing brace stand on different lines. When the whole accessor list stands on one line — its opening and its closing brace on the same line — this requirement does not refuse the move, and the fix MUST perform it as a swap within that line: the moved accessor takes the place of the target and the target the place behind it, and the whitespace between the braces and the accessors stays at its position (SHARED-ORDER-002); no line breaks, joins, or moves, so the column shift of SHARED-FIX-007 does not apply. The swap within the line MUST NOT be offered when a comment stands in the accessor list outside every accessor: in front of the first accessor, between two accessors, or behind the last accessor in front of the closing brace. A comment inside an accessor — in its body, its expression body, or its attribute list — does not withhold the swap; it travels with its accessor. Where the move is refused, the diagnostic is still reported. A `//` or `/* */` comment behind the moved declaration on its last line, and the comments and attribute lists in its leading trivia, are part of the moved declaration and travel with it (SHARED-ORDER-002). In the documentation modes `Parse` and `Diagnose`, a `///` or `/** */` comment behind the moved declaration on its last line is not: the parser gives it to the token behind it, a brace that closes the type or the accessor list included, whether it documents a declaration or nothing (SHARED-COMMENT-001), and the move is not offered. In the documentation mode `None`, such a comment is part of the moved declaration as a `//` or `/* */` comment there is, and travels with it (SHARED-DOC-004).

Why: A move of whole lines keeps every line as the author wrote it and needs no decision about where a line breaks; the moved declaration only changes its position (SHARED-FIX-007). A `///` comment behind code belongs to the declaration below it, so a move carries it with that declaration (SHARED-DOC-004); at its new position it would need a line of its own, a line break the author did not write, and leaving it behind would hand the documentation to another declaration (SHARED-FIX-003). Such a comment is reported by RH8303. Where documentation is parsed, a `///` or `/** */` comment behind the moved declaration would stay behind when the declaration moves, on a line of its own, and describe other code; it is rare, so the move is withheld rather than taught to carry it. The crossed declarations do not move relative to each other, so a line they share decides no line break. Taking a declaration out of a line it shares, or putting it into a line in front of another token, would decide a line break the author did not write, which is layout the diagnostic does not name (SHARED-FIX-006). Declarations that share a line are reported by the layout rules on their own. An accessor list on one line is the common shape of a short property, and swapping its accessors within the line decides no line break, so it keeps its fix. On one line, a comment between or behind the accessors belongs to no accessor in the syntax tree: it is trailing trivia of the token in front of it, so a swap of the accessors would leave it behind and hand it to the other accessor, and deciding which accessor it describes would need a rule the line does not state. Such a list is rare, and the check is cheap, so the swap is withheld for it.

Example — the moved field shares its line with the field in front of it, for RH7109:

```csharp
class C
{
    private int _a; private readonly int {|RH7109:_b|};
}
```

is reported, and no code fix is offered.

Example — the target shares its line with the type's opening brace, for RH7109:

```csharp
class C
{   private int _a;
    private readonly int {|RH7109:_b|};
}
```

is reported, and no code fix is offered.

Example — the comment behind the constant documents the target `_a`, for RH7109. With the documentation mode `Parse` or `Diagnose`,

```csharp
class C
{
    private const int K = 1; /// <summary>A</summary>
    private int _a;
    private readonly int {|RH7109:_b|};
}
```

is reported, and no code fix is offered. The same holds for RH7103 where the comment behind code documents the moved declaration (SHARED-DOC-004).

Example — the crossed fields `_a` and `_c` share a line; they keep it and move behind the moved field as one block, for RH7109:

```csharp
class C
{
    private int _a; private int _c;
    private readonly int {|RH7109:_b|};
}
```

```csharp
class C
{
    private readonly int _b;
    private int _a; private int _c;
}
```

Example — the moved accessor shares its line with another accessor in a list that spans lines, for RH7107:

```csharp
class C
{
    public int A
    {
        set; {|RH7107:get|};
    }
}
```

is reported, and no code fix is offered.

Example — the whole accessor list stands on one line, for RH7107; the accessors swap places within the line:

```csharp
class C
{
    private int _b;

    public int B { set => _b = value; {|RH7107:get|} => _b; }
}
```

```csharp
class C
{
    private int _b;

    public int B { get => _b; set => _b = value; }
}
```

Example — a comment stands between the accessors of a list on one line, for RH7107:

```csharp
class C
{
    public int A { set { } /* s */ {|RH7107:get|} => 1; }
}
```

is reported, and no code fix is offered. The same holds for a comment behind the last accessor, as in `{ set { } get => 1; /* g */ }`, and for one in front of the first accessor, as in `{ /* c */ set { } get => 1; }`.

Example — a comment inside an accessor travels with it, for RH7107:

```csharp
class C
{
    public int A
    {
        set
        {
            /* s */
        }
        {|RH7107:get|} => 1;
    }
}
```

```csharp
class C
{
    public int A
    {
        get => 1;
        set
        {
            /* s */
        }
    }
}
```

Example — a `///` comment behind the moved constant, for RH7102:

```csharp
class C
{
    private int _a;
    private const int {|RH7102:K|} = 1; /// limit
}
```

is reported, and no code fix is offered in the documentation modes `Parse` and `Diagnose`. In the documentation mode `None`, the fix is offered as for `// limit`, and the comment moves with the constant.

Example — whole lines move; the comment behind the moved field moves with it, for RH7109:

```csharp
class C
{
    private int _a;
    private readonly int {|RH7109:_b|}; // cached
}
```

```csharp
class C
{
    private readonly int _b; // cached
    private int _a;
}
```

### SHARED-ORDER-010 — A shifted declaration holds no line that cannot move

When a move changes the column of the moved declaration's first token (SHARED-FIX-007, *Moved code*), the fix MUST NOT be offered if the moved declaration, with its leading trivia, holds a string literal of any kind — regular, verbatim, interpolated, or raw — that spans lines, a comment that spans lines, or disabled text. An interpolated string counts in every `$` form, from its first character through its closing quote, its holes included: it spans lines when any part of it does, also where only a hole spans lines, and also where every later line starts at a hole's `{` or at the closing quote rather than inside the string's text. It MUST NOT be offered either when the move shifts the declaration to the left and one of its lines that moves (SHARED-FIX-007, *Moved code*) holds fewer whitespace characters in front of its first character than the shift removes, a tab counted as one. The diagnostic is still reported. A move that keeps the column of the first token moves no line, and is offered for such a declaration.

Why: Every other line of a shifted declaration moves with its first token, but the whitespace at the start of a line inside a verbatim or interpolated string is part of its value, the lines of a raw string literal are bound to its closing quotes, the later lines of a delimited comment are its text, and disabled text is code the compiler does not read: none of them can move as a plain line without changing content (SHARED-FIX-003) or without a rule of its own. An interpolated string is several tokens, so a later line of it can start at a hole or at the closing quote and still be part of the string's value; deciding on the string as a whole, not on where its lines start, keeps every such line out of the shift. A line written further left than the shift reaches cannot move by it without being cut off at column 0, which would change its column relative to the other lines. A declaration indented differently from the slot it moves into is reported by the indentation rule, so this class is rare, and a reported diagnostic without a fix is a supported end state.

Example — a field indented deeper than its slot holds a verbatim string over two lines, for RH7109:

```csharp
class C
{
    private int _a;
        private readonly string {|RH7109:_b|} = @"x
y";
}
```

is reported, and no code fix is offered. Indented as its slot, the same field moves:

```csharp
class C
{
    private int _a;
    private readonly string {|RH7109:_b|} = @"x
y";
}
```

```csharp
class C
{
    private readonly string _b = @"x
y";
    private int _a;
}
```

Example — a field indented deeper than its slot holds a comment line further left than the shift reaches, for RH7109:

```csharp
class C
{
    private int _a;
        private readonly int {|RH7109:_b|} =
  // two columns
            1;
}
```

is reported, and no code fix is offered: the shift of four columns to the left would cut the comment line off at column 0.

Example — a field indented less deeply than its slot holds an interpolated verbatim string whose second line starts at a hole, for RH7109:

```csharp
class C
{
    private int _a;
  private readonly string {|RH7109:_b|} = $@"a
{nameof(C)}";
}
```

is reported, and no code fix is offered: the shift of two columns to the right would write two spaces in front of `{nameof(C)}` into the value of `_b`. The same holds where the second line starts at the closing quote, and for an interpolated string whose hole spans lines.
