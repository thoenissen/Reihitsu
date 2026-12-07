# RH2001 reports only properties a field can replace without losing logic, and exempts every attribute list and every partial property

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH2001-001 (changed: coverage sentence and the spec's summary), RH2001-002 (changed: the attribute exemption covers every attribute list of the declaration, and a `partial` property is exempt), RH2001-013 (added), RH2001-014 (added, a clarification of today's withheld fix) |

## What

RH2001 decided whether a private property is "auto-implemented" by whether the compiler created a backing field for it. Since C# 14, the compiler creates one for every property that uses the `field` keyword, so RH2001 also reported properties whose accessors carry logic of their own, such as `set => field = value * 2;`. It now reports a property that has an expression body or an accessor body only when every accessor adds no logic to reading and writing `field`: an accessor without a body, `get => field;` or `{ return field; }`, `=> field;` as the property's expression body, and `set`/`init` as `=> field = value;` or `{ field = value; }`. Only these forms count, token for token: `field` or `value` in parentheses or behind `!` are other forms. The setter's parameter counts however it is spelled, so `@value` and `\u0076alue` are `value`. One accessor that does anything else keeps the whole property from being reported (RH2001-013).

RH2001 exempted only attributes that apply to the property itself, although its rule page exempts every property decorated with attributes. It now exempts a property whose declaration holds any attribute list: on the property with any target, `field:` included, and on any accessor with any target (RH2001-002).

RH2001 reported a `partial` property once when it had a backing field. It now never reports a `partial` property (RH2001-002).

The code fix stays withheld for every property with an expression body or an accessor body, as it is today; RH2001-014 writes that down. The fix for auto-implemented properties without attributes does not change.

## Why

The maintainer decided both cases in question round 7b (thoenissen/Reihitsu#1251, Q4 and Q5, recorded in thoenissen/Reihitsu#1299): a property that uses `field` is reported only when it can be replaced by a field without losing logic, and properties decorated with attributes are exempt, as the rule page says — including attributes on the backing field and on accessors. In this run, the maintainer answered that only the exact forms of RH2001-013 add no logic and that a `partial` property is never reported (see *Decisions*). The rule's reason is that a private property adds nothing a field does not have; a property whose accessor transforms, checks, or ignores the value adds exactly that, and a field cannot hold it. An attribute written on the backing field or on an accessor was written for that property, and what it would become on a field is the author's decision.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH2001` on this branch's base (e624ec4). Each "after" is the behavior this change specifies; it is not built yet. No case gains a code fix and none loses one.

### 1. A property whose accessor has logic of its own

```csharp
class C
{
    private int Value { get => field; set => field = value * 2; }

    private int Ignored { get; set { } }
}
```

Before:

```csharp
class C
{
    private int {|RH2001:Value|} { get => field; set => field = value * 2; }

    private int {|RH2001:Ignored|} { get; set { } }
}
```

no code fix is offered.

After: not reported.

### 2. An attribute list on the backing field or on an accessor

```csharp
using System;
using System.Diagnostics.CodeAnalysis;

class C
{
    [field: NonSerialized]
    private int Cache { get; set; }

    private int Covered { [ExcludeFromCodeCoverage] get; set; }

    private string Text { get; [param: DisallowNull] set; } = "";
}
```

Before:

```csharp
using System;
using System.Diagnostics.CodeAnalysis;

class C
{
    [field: NonSerialized]
    private int {|RH2001:Cache|} { get; set; }

    private int {|RH2001:Covered|} { [ExcludeFromCodeCoverage] get; set; }

    private string {|RH2001:Text|} { get; [param: DisallowNull] set; } = "";
}
```

no code fix is offered.

After: not reported.

### 3. `field` or `value` in parentheses or behind `!`

```csharp
class C
{
    private int Wrapped { get => (field); set => field = (value); }

    private string Forgiven { get => field!; set => field = value; } = "";
}
```

Before:

```csharp
class C
{
    private int {|RH2001:Wrapped|} { get => (field); set => field = (value); }

    private string {|RH2001:Forgiven|} { get => field!; set => field = value; } = "";
}
```

no code fix is offered.

After: not reported.

### 4. A `partial` property

```csharp
partial class C
{
    private partial int Value { get; set; }

    private partial int Value { get => field; set => field = value; }
}
```

Before: `Value` is reported once, and no code fix is offered.

After: not reported. A `partial` property whose accessors have logic of their own, or whose parts carry an attribute list, is not reported either, before and after.

### 5. Properties whose accessors only read and write `field` — unchanged

```csharp
class C
{
    private int {|RH2001:Other|} { get => field; }

    private int {|RH2001:Plain|} => field;

    private int {|RH2001:Mixed|} { get; set => field = value; }

    private int {|RH2001:Escaped|} { get => field; set => field = @value; }

    private int {|RH2001:Unicode|} { get => field; set { field = \u0076alue; } }
}
```

Reported before and after, without a code fix. The setter's parameter written `@value` or `\u0076alue` counts as `value`.

### 6. The rule page

The description of `documentation/rules/RH2001.md` gains that a property using `field` is flagged when every accessor with a body is written exactly as `get => field;`, `set => field = value;`, or `init => field = value;`, or as their block-bodied forms, or the property is written as `=> field;`, with `@value` counting as `value`, that an accessor with logic of its own keeps it compliant, that the attribute exemption includes attributes targeting the backing field or an accessor, and that partial properties are exempt.

## Decisions

### A property using `field` is reported only when no accessor has logic

Maintainer answer, thoenissen/Reihitsu#1251 Q4 (round 7b, 2026-10-20): report a property that uses `field` only when it can be replaced by a field without losing logic. An accessor adds no logic when it only reads `field` (`get`, or the property's expression body) or only assigns `value` to it (`set`, `init`), as an expression body or as a block of exactly that one statement. The check is syntactic: it looks at the accessor's body, not at what a called member does.

### Every attribute list of the declaration exempts the property

Maintainer answer, thoenissen/Reihitsu#1251 Q5 option A (round 7b, 2026-10-20): properties with accessor attributes or `[field: ...]` are exempt, as the rule page says. The exemption is decided by where the attribute list stands — on the property or on one of its accessors — not by its target or by the attribute it names.

### Only the exact forms add no logic

Maintainer answer, output question 1 of this run, option A: `get => (field);` and `get => field!;` are not reported. Only the forms RH2001-013 lists count as adding no logic — `get => field;`, `{ return field; }`, `set`/`init` as `=> field = value;` or `{ field = value; }`, an accessor without a body, and `=> field;` as the property's expression body. One exact syntactic check decides, and a rare form that stays unreported costs nothing. RH2001-013 states this as a departure from SHARED-DIAG-005, which judges an expression in parentheses or behind `!` as the expression inside them: seeing through them was rejected, because SHARED-DIAG-005's `throw`-branch clause would make a guard such as `get => ok ? field : throw …` count as no logic.

### The setter's parameter is compared by its value

Maintainer answer, output question 3 of this run, option B: `set => field = value;`, `set => field = @value;`, and `set => field = \u0076alue;` are all reported, without a code fix. The three bind to the same parameter, and SHARED-DIAG-002 compares a name by its value for every rule, so the spelling of `value` is not a form of its own. Output question 1 also listed `set => field = @value;` as not reported; that cell went against SHARED-DIAG-002, which the question did not name, and this answer replaces it. A field named `value` is reached only as `this.value`, which is another member and keeps the property unreported.

### A `partial` property is never reported

Maintainer answer, output question 2 of this run, option A: RH2001 never reports a `partial` property, whatever its parts write. A partial property exists for its other part, often one a source generator writes or reads, so no field can replace it without removing both declarations. The exemption also keeps the attribute check from depending on which part carries an attribute list.

### The fix stays withheld for properties with an accessor body

A property whose accessors only read and write `field` is a rare way to write an auto-implemented property, and a diagnostic without a fix is a supported end state (`sdd/policy.md`, *Code-fix coverage*). Today's behavior is kept and written down as RH2001-014.

## Alternatives considered

- **Keep reporting every property with a backing field** — rejected: the maintainer decided against it; it reports properties a field cannot replace.
- **Report no property that has an accessor body** — rejected: `{ get => field; }` and `=> field` add nothing to an auto-implemented property, and the maintainer's answer reports them.
- **See through parentheses and `!`** — rejected: the maintainer chose the exact forms (output question 1).
- **Compare the setter's parameter by its spelling, so `@value` is not reported** — rejected: it departs from SHARED-DIAG-002, and the maintainer chose to report every spelling (output question 3).
- **Judge a `partial` property by its implementing part's accessors and report it once on the defining part** — rejected: the maintainer chose to exempt every `partial` property (output question 2).
- **Exempt only attributes that need property syntax, and move `[field: X]` onto the field as `[X]` in the fix** — rejected: the maintainer chose to exempt every attributed property, as the rule page states.
