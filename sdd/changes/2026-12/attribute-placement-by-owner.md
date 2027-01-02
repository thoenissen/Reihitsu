# The rules of a declaration check its `param:` and `typevar:` lists, and the same accessor layout gets the same verdict for every target

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-ATTR-028 (changed: a `param:` or `typevar:` list on a declaration or accessor is checked by the owner's rules instead of by none), RH5505-001, RH5506-001, RH5507-001, RH5508-001, RH5509-001, RH5510-001, RH5511-001, RH5512-001, RH5513-001, RH5514-001, RH5515-001, RH5516-001, RH5517-001, RH5518-001, RH5519-001, RH5520-001, RH5521-001, RH5522-001, RH5525-001, RH5526-001 (changed: they check such lists), RH5530-001 (changed: such lists, and a declaration on one line that SHARED-ATTR-006 does not exempt), RH5531-001 (changed: the same), RH5531-002 (changed: the lists of every target), SHARED-ATTR-006 (clarified: it exempts an event on one line without accessor bodies too), SHARED-ATTR-014 (clarified: every accessor list SHARED-ATTR-006 does not exempt is checked), SHARED-ATTR-030 (added: the split fix is withheld on a line that begins inside an attribute list with several attributes), SHARED-ATTR-001, SHARED-ATTR-015, SHARED-ATTR-017, RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004 (pointers only), RH5530-004, RH5531-005 (examples only), RH5531-006 (examples and a pointer), RH5513-002, FMT-BREAK-027 (`Why:` only) |
| Depends on | [A `param:` or `typevar:` list on a declaration is laid out like every other list](param-typevar-lists-on-declarations.md) |

## What

**`param:` and `typevar:` lists on declarations** (SHARED-ATTR-028 and the first requirement of each rule above). On a declaration, and on an accessor, a list whose specifier is `param:` or `typevar:` is checked by the rules that check the declaration's lists without a specifier: RH5513 and RH5514 on a method, RH5505 and RH5506 on a class, RH5530 and RH5531 on an accessor, and so on. Before, no rule checked such a list. The lists of a parameter, a type parameter, and a lambda, and lists with another specifier, such as `return:` or `field:`, keep their rules.

**Accessors on one line** (RH5530-001, RH5531-001). RH5530 and RH5531 leave an accessor's lists on the declaration's line for exactly the declarations SHARED-ATTR-006 names: a property, indexer, or event on one line whose accessors have no body and whose accessor list holds no comment or directive. Every other accessor list is judged as one over several lines, as RH5527 and RH5528 already judge its `return:` lists. Before, RH5530 and RH5531 took every property, indexer, and event on one line for such a declaration.

**Several lists of one target on an inline auto-property** (RH5531-002). RH5531 reports the second and every further list of one target on an accessor whose lists stay on the declaration's line, whatever that target is. Before, it did so only for lists of the method target.

**The split fix on a line that begins inside another list** (SHARED-ATTR-030). The fix that writes one list per attribute is withheld when the line on which the reported list starts begins inside an attribute list with more than one attribute. The list is still reported, and SHARED-ATTR-030 no longer withholds its fix once each attribute of the other list stands in a list of its own. Before, the fix was offered.

The formatter's output does not change.

## Why

The formatter lays out a declaration's attribute lists by the node they are attached to, not by the target they name (FMT-BREAK-027, FMT-STRUCT-028, FMT-BREAK-032). The rules still decided by the target in three places, so the same layout was reported for one target and not for another, and RH5531 asked for a merge on `int S { [A] [B] get => 1; }` that the formatter splits again. The rules now give the same layout the same verdict.

The split fix gives a further list the whitespace at the start of the reported list's line. Where that line begins inside another list with several attributes, that is the whitespace in front of a continuation of that other list, not the indentation of the declaration. Where the split of the other list also removes the line, Fix All and the single fixes applied one after another gave different results, which SHARED-FIX-002 forbids.

## Visible output changes

The inputs compile once the attribute classes they use are declared; a `param:` or `typevar:` list on a declaration draws compiler warning CS0657. No output of the formatter changes, and no result of a code fix other than those shown below.

### 1 · RH5530 · Accessor attributes must follow placement rules, RH5531 · Accessor attribute lists must follow shape rules — a declaration on one line whose accessor has a body

```csharp
// input
class C
{
    int Q { [A] get => 1; }

    int R { [A, B] get => 1; }

    int S { [A] [B] get => 1; }

    int T { get => 1; [param: A] set { } }

    int U { [A] [B] get; /* c */ set; }

    int this[int i] { [A] get => i; }

    event System.Action E { [A] add { } remove { } }

    int P { [A] get; set; }
}
```

Before: RH5530 reports nothing. RH5531 reports `[B]` on `S` and on `U`, and its fix merges them to `[A, B]`; it does not report `[A, B]` on `R`.

After: RH5530 reports every list apart from that of `P`. RH5531 reports `[A, B]` on `R`, without a code fix, and no longer reports `S` and `U`. RH5530's fix, applied to every diagnostic:

```csharp
// after
class C
{
    int Q { [A]
        get => 1; }

    int R { [A, B]
        get => 1; }

    int S { [A]
        [B]
        get => 1; }

    int T { get => 1; [param: A]
        set { } }

    int U { [A]
        [B]
        get; /* c */ set; }

    int this[int i] { [A]
        get => i; }

    event System.Action E { [A]
        add { } remove { } }

    int P { [A] get; set; }
}
```

### 2 · RH5531 · Accessor attribute lists must follow shape rules — several lists of one target on an auto-property on one line

```csharp
// input
class C
{
    int T { [return: A] [return: B] get; set; }

    int U { get; [param: A] [param: B] set; }

    int V { [field: A] [field: B] get; set; }

    int W { [return: A] [B] [return: B] get; set; }

    int X { [A] [return: B] get; set; }

    int Y { get; [param: A, B] set; }
}
```

Before: no rule reports any of these lists.

After: RH5531 reports `[return: B]` on `T` and on `W`, `[param: B]` on `U`, and `[field: B]` on `V`. The lists of `X` name different targets, and `Y` holds one list; neither is reported. The fix:

```csharp
// after
class C
{
    int T { [return: A, B] get; set; }

    int U { get; [param: A, B] set; }

    int V { [field: A, B] get; set; }

    int W { [return: A, B] [B] get; set; }

    int X { [A] [return: B] get; set; }

    int Y { get; [param: A, B] set; }
}
```

### 3 · The placement rules — a `param:` or `typevar:` list that shares a declaration's line

RH5505 · Class attributes must be on their own line, RH5507 · Struct attributes must be on their own line, RH5509 · Enum attributes must be on their own line, RH5511 · Constructor attributes must be on their own line, RH5513 · Method attributes must be on their own line, RH5515 · Property attributes must be on their own line, RH5517 · Field attributes must be on their own line, RH5519 · Event attributes must be on their own line, RH5521 · Interface attributes must be on their own line, RH5525 · Delegate attributes must be on their own line, and RH5530 · Accessor attributes must follow placement rules. The list is complete.

```csharp
// input
[typevar: A] class D<T>
{
}

class C
{
    string _v = "";

    [typevar: A] void N<T>()
    {
    }

    [param: A] [B] void M()
    {
    }

    string P
    {
        get => _v;
        [param: A] set => _v = value;
    }

    int Q { get; [param: A] set; }
}
```

Before: RH5513 reports `[B]` on `M`; no other list is reported.

After: RH5505 reports the list of `D`, RH5513 the list of `N` and both lists of `M`, and RH5530 the setter's list of `P`. The setter's list of `Q` stays unreported. The fixes:

```csharp
// after
[typevar: A]
class D<T>
{
}

class C
{
    string _v = "";

    [typevar: A]
    void N<T>()
    {
    }

    [param: A]
    [B]
    void M()
    {
    }

    string P
    {
        get => _v;
        [param: A]
        set => _v = value;
    }

    int Q { get; [param: A] set; }
}
```

### 4 · The list-shape rules — a `param:` or `typevar:` list with several attributes on a declaration

RH5506 · Class attribute lists must use one attribute per list, its counterparts RH5508 (struct), RH5510 (enum), RH5512 (constructor), RH5514 (method), RH5516 (property), RH5518 (field), RH5520 (event), RH5522 (interface), and RH5526 (delegate), and RH5531 · Accessor attribute lists must follow shape rules. The list is complete.

```csharp
// input
class C
{
    int _v;

    [param: A, B]
    void M()
    {
    }

    int P
    {
        get => _v;
        [param: A, B]
        set => _v = value;
    }

    int Q { get; [param: A, B] set; }
}
```

Before: no rule reports any of these lists.

After: RH5514 reports the list of `M`, and RH5531 the setter's list of `P`. The setter's list of `Q` stays unreported. The fixes:

```csharp
// after
class C
{
    int _v;

    [param: A]
    [param: B]
    void M()
    {
    }

    int P
    {
        get => _v;
        [param: A]
        [param: B]
        set => _v = value;
    }

    int Q { get; [param: A, B] set; }
}
```

### 5 · Rule pages

The pages of RH5530 and RH5531 said that a property, indexer, or event on one line keeps its accessor attributes there. They now say so of an auto-property on one line. The pages of the other rules do not change: each still describes the attributes of its declaration, and a `param:` or `typevar:` list on a declaration is a corner case.

### 6 · RH5524 · Parameter attributes must use merged attribute lists, RH5529 · Generic parameter attributes must use merged attribute lists — Fix All where the lists of several targets alternate

```csharp
// input
record R([property: A] [field: A] [property: B] [field: B] int X);

record S([property: A][field: A][property: B][field: B] int X);

class G<[typevar: A] [field: A] [typevar: B] [field: B] T>;

class H<[typevar: A][field: A][typevar: B][field: B] T>;
```

The diagnostics do not change: RH5524 reports `[property: B]` and `[field: B]` on `R` and `S`, RH5529 `[typevar: B]` and `[field: B]` on `G` and `H`. The result of a single fix does not change either. Fix All of both rules, applied once, before:

```csharp
// before
record R([property: A, B] [field: A] [field: B] int X);

record S([property: A, B] [field: A, B]   int X);

class G<[typevar: A, B] [field: A] [field: B] T>;

class H<[typevar: A, B] [field: A, B]   T>;
```

`[field: B]` on `R` and `G` stayed reported, and `S` and `H` got a gap of three spaces.

After: one application merges the lists of every target, as the single fixes applied one after another do.

```csharp
// after
record R([property: A, B] [field: A, B] int X);

record S([property: A, B] [field: A, B] int X);

class G<[typevar: A, B] [field: A, B] T>;

class H<[typevar: A, B] [field: A, B] T>;
```

The merges of one parameter or type parameter change the same stretch of code, and Fix All computed each of them on the starting code. This corrects the fixes to SHARED-FIX-002 and SHARED-ATTR-018, which do not change. RH5531 shares the merge, so its Fix All handles the lists of section 2 in the same way.

### 7 · The rules that require one attribute per list — the split fix on a line that begins inside another list

RH5502 · Assembly attribute lists must use one attribute per list, its counterparts RH5504 (module), RH5506 (class), RH5508 (struct), RH5510 (enum), RH5512 (constructor), RH5514 (method), RH5516 (property), RH5518 (field), RH5520 (event), RH5522 (interface), RH5526 (delegate), and RH5528 (return value), and RH5531 · Accessor attribute lists must follow shape rules where it splits. The list is complete.

```csharp
// input
class C
{
    [A,
        B] [D, E]
    void M()
    {
    }
}
```

The diagnostics do not change: RH5514 reports both lists. Before, the fix was offered for both. The single fixes applied one after another gave the first result below, and Fix All the second:

```csharp
// before, the single fixes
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

```csharp
// before, Fix All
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

After: the fix is offered for `[A, B]` only, and one Fix All application gives the result of that fix:

```csharp
// after
class C
{
    [A]
    [B] [D, E]
    void M()
    {
    }
}
```

There the fix is offered for `[D, E]`, and it gives the result of the single fixes shown above. The fix is withheld in the same way when the other list is not split by the same rule, such as a `return:` list or the list of a parameter in front of the reported list, or a list whose own fix is withheld for a comment. The rule pages do not change, because the shape is a corner case.

## Decisions

### A declaration on one line gets the verdict its `return:` lists already have

The maintainer decided that on a property, indexer, or event on one line whose accessor has a body or an expression body, RH5530 and RH5531 judge a list as RH5527 and RH5528 judge a `return:` list there: RH5530 reports every list that shares its line with what follows, RH5531 reports a list with several attributes and offers no fix, and separate lists are not asked to be merged. The reason is that the same layout gets the same verdict, and that RH5531 must not ask for a merge the formatter splits again.

The reason also gives the result where a comment stands inside the accessor list of an auto-property on one line (`U` in section 1): RH5527 reports a `return:` list there, and the formatter lays the accessor list out over several lines, so RH5530 and RH5531 follow. It gives the result for a `param:` list there (`T` in section 1) as well, which RH5530 checks by the decision on such lists below.

### On an inline auto-property, RH5531 judges the lists of every target

The maintainer decided that RH5531 reports the second and further lists of one target on an accessor of an auto-property on one line whatever the target, because the target does not decide whether the layout is reported. Lists of different targets stay unreported: merging them would move an attribute to another target. RH5531 takes this over for every target because it is the rule about the shape of an accessor's lists; the rules of the other targets, such as RH5528, ask for one attribute per list and never for a merge.

### The declaration's own rules check its `param:` and `typevar:` lists

The maintainer decided that a `param:` or `typevar:` list on a declaration or an accessor over several lines is checked by the declaration's own rules, for method, class, struct, enum, interface, delegate, constructor, property, field, and event, because on a declaration the target does not matter for the layout. The new warnings on existing code are accepted. Each rule covers the declarations it already covers, so a record follows the class or the struct, a union the struct, an operator, a finalizer, and a local function the method, an indexer the property, an enum member the field, and an event field the event.

### The specifier still decides which lists are merged

A `param:` list resolves to the owner's target only to find the rule that checks it. Which lists may be merged stays decided by the target the specifier names (SHARED-ATTR-015), so `int M { [A] [param: B] get; set; }` is not reported: the two attributes apply to different things.

### The split fix is withheld on a line that begins inside a list with several attributes

This follows the repository's policy for rare input classes (`sdd/policy.md`, *Special cases do not grow the source*): giving Fix All the result of the single fixes for this shape needs a calculation of the line on which the other split leaves the reported list, which a shape people seldom write does not justify. A check of the lists around the start of the line withholds the fix instead. SHARED-FIX-002 does not cover a fix that a guard withholds on the starting code and releases after another fix, so Fix All stays equal to the single fixes it offers.

## Alternatives considered

- **Keep the target specifier as the deciding factor** — rejected by the maintainer's answers: the rules and the formatter keep disagreeing on the inputs above.
- **Leave RH5530 silent on every declaration on one line, and only stop RH5531's merge there** — rejected: a `return:` list and a list without a specifier would keep different verdicts in the same place.
- **Check `param:` and `typevar:` lists on declarations by a new rule** — rejected: the rule of the declaration already asks for the same layout, and a rule named after a target that does not apply to the declaration tells the reader nothing.
- **Check `return:`, `field:`, and other named targets by the declaration's rule as well** — not done: each has a rule of its own that already asks for the same layout, so nothing would change but the ID of the diagnostic.
- **Compute the indentation the other split leaves in front of the reported list** — rejected: it needs a recursive calculation over the attributes of every list in front of the reported one, for a rare shape.
- **Withhold the split fix only where the other split removes the line** — rejected: a line that begins inside the last attribute of the other list, or inside a list no fix splits, would keep the fix, at the cost of further conditions for the same rare shape.
