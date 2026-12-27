# RH8306 checks indexers and judges each part of a partial member

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8306-001 (changed), RH8306-002 (changed), RH8306-003 (changed), RH8306-004 (changed), SHARED-DIAG-004 (second and last paragraph changed, example added), SHARED-DIAG-012 (documentation comment and RH8306 example removed) |
| Depends on | [Documentation rules: which elements and parts are reported](../2026-11/documentation-rules-reported-elements.md) |

## What

- **RH8306 checks the summary of an indexer** exactly as it checks the summary of a property: the same sentence terminators, the same leading verbs, and the same exception for a question on a `bool` or `bool?` type (RH8306-001 to RH8306-004).
- **RH8306 names indexers.** Its title and message say `Property or indexer summary` instead of `Property summary`, for properties as well.
- **RH8306 judges each part of a partial property or indexer on its own.** Every summary of either part that reads as a sentence is reported, instead of one summary for the whole property (RH8306-001, RH8306-004). SHARED-DIAG-004 names the wording of the summary among the text one part writes independently, and RH8306 no longer uses SHARED-DIAG-012, which places the single diagnostic of a member judged as a whole. A part in generated code still gets no diagnostic (SHARED-DIAG-001).

## Why

- An indexer describes a value just as a property does. One wording rule for both is easier to follow than an exception for one of them.
- `Property summary` on an indexer would read as a wrong report; other rule titles name properties and indexers separately.
- Each part of a partial member has a summary of its own, and both can be worded wrongly. Reporting one of them leaves the other unmarked until the first is corrected. Other rules, such as RH8201 and RH8203, already judge the documentation comment of each part.

## Visible output changes

### RH8306 — the summary of an indexer

```csharp
interface I
{
    int this[string key] { get; }
}

class C : I
{
    /// <summary>Value.</summary>
    public int this[int i] => 0;

    /// <summary>Gets the value at the index.</summary>
    public int this[long i] => 0;

    /// <summary>Gets the value at the index</summary>
    public int this[short i] => 0;

    /// <summary>Value at the index</summary>
    public int this[byte i] => 0;

    /// <summary>Is the bit set?</summary>
    public bool this[char i] => false;

    /// <summary>Value of the key.</summary>
    int I.this[string key] => 0;
}
```

Before (`main`): nothing is reported.

After:

```csharp
class C : I
{
    /// {|RH8306:<summary>Value.</summary>|}
    public int this[int i] => 0;

    /// {|RH8306:<summary>Gets the value at the index.</summary>|}
    public int this[long i] => 0;

    /// {|RH8306:<summary>Gets the value at the index</summary>|}
    public int this[short i] => 0;

    /// <summary>Value at the index</summary>
    public int this[byte i] => 0;

    /// <summary>Is the bit set?</summary>
    public bool this[char i] => false;

    /// {|RH8306:<summary>Value of the key.</summary>|}
    int I.this[string key] => 0;
}
```

### RH8306 — title and message

```csharp
class C
{
    /// <summary>Value.</summary>
    public int Size => 0;
}
```

Before (`main`): `<summary>Value.</summary>` is reported with the message `Property summary must use a noun phrase instead of a sentence`.

After: it is reported with the message `Property or indexer summary must use a noun phrase instead of a sentence`. An indexer gets the same message. The rule's title changes to the same text, also on the rule page and in the package's rule list.

### RH8306 — rule page

Before: "The rule applies only to the `<summary>` element of properties."

After: "The rule applies only to the `<summary>` element of properties and indexers." The other sentences of the page that speak of a property name indexers in the same way.

### RH8306 — a partial property or indexer

```csharp
partial class C
{
    /// <summary>Gets the size.</summary>
    public partial int Size { get; }

    /// <summary>Gets the length.</summary>
    public partial int Size => 0;

    /// <summary>Gets the width.</summary>
    /// <summary>Gets the height.</summary>
    public partial int Width { get; }

    /// <summary>Width</summary>
    public partial int Width => 0;

    /// <summary>Depth</summary>
    public partial int Depth { get; }

    /// <summary>Gets the depth.</summary>
    public partial int Depth => 0;

    /// <summary>Gets the item.</summary>
    public partial int this[int i] { get; }

    /// <summary>Gets the entry.</summary>
    public partial int this[int i] => 0;
}
```

Before (`main`):

```csharp
partial class C
{
    /// {|RH8306:<summary>Gets the size.</summary>|}
    public partial int Size { get; }

    /// <summary>Gets the length.</summary>
    public partial int Size => 0;

    /// {|RH8306:<summary>Gets the width.</summary>|}
    /// <summary>Gets the height.</summary>
    public partial int Width { get; }

    /// <summary>Width</summary>
    public partial int Width => 0;

    /// <summary>Depth</summary>
    public partial int Depth { get; }

    /// {|RH8306:<summary>Gets the depth.</summary>|}
    public partial int Depth => 0;

    /// <summary>Gets the item.</summary>
    public partial int this[int i] { get; }

    /// <summary>Gets the entry.</summary>
    public partial int this[int i] => 0;
}
```

After:

```csharp
partial class C
{
    /// {|RH8306:<summary>Gets the size.</summary>|}
    public partial int Size { get; }

    /// {|RH8306:<summary>Gets the length.</summary>|}
    public partial int Size => 0;

    /// {|RH8306:<summary>Gets the width.</summary>|}
    /// {|RH8306:<summary>Gets the height.</summary>|}
    public partial int Width { get; }

    /// <summary>Width</summary>
    public partial int Width => 0;

    /// <summary>Depth</summary>
    public partial int Depth { get; }

    /// {|RH8306:<summary>Gets the depth.</summary>|}
    public partial int Depth => 0;

    /// {|RH8306:<summary>Gets the item.</summary>|}
    public partial int this[int i] { get; }

    /// {|RH8306:<summary>Gets the entry.</summary>|}
    public partial int this[int i] => 0;
}
```

## Decisions

### An indexer is judged exactly like a property

Maintainer answer (question 1, option A, for thoenissen/Reihitsu#1349). A summary such as `Gets the value at the index.` is therefore reported on an indexer as on a property, although the issue lists it as valid.

### Title and message name properties and indexers

Maintainer answer (question 2, option A, for thoenissen/Reihitsu#1349): the text is `Property or indexer summary must use a noun phrase instead of a sentence`, for properties too, also on the rule page and in the package's rule list.

### Each part of a partial property or indexer is judged on its own

Maintainer answer (question 3, option A, for thoenissen/Reihitsu#1710): every summary of a part that reads as a sentence is reported.

### The requirements are widened, not doubled

RH8306-001 to RH8306-004 cover "a property or indexer" instead of gaining a separate set for indexers, because the reason is the same for both. The judgment part by part stays in SHARED-DIAG-004's second paragraph, and RH8306-001 refers to it.

## Alternatives considered

- **Leave indexers unreported** — rejected by the maintainer's answer (question 1, option B).
- **Accept a leading verb such as `Gets` on an indexer** — rejected by the maintainer's answer (question 1, option C): it would except the summaries the rule is mainly about.
- **Keep the title and message `Property summary …`** — rejected by the maintainer's answer (question 2, option B).
- **Report a partial property once, on the first part whose summary reads as a sentence** — rejected by the maintainer's answer (question 3, option B).
