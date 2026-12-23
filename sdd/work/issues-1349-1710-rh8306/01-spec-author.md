Role: spec author
Commit: fdab280dd8d8cd1c4745bab32564e105dc556c0b
Verdict: shape question

No spec, change doc, rule page, or resource text is written yet. Each issue asks for a visible change that no unchanged requirement and no maintainer answer decides, and the answers decide the shape of the draft. The questions are numbered through both issues, so they can be asked as one batch.

## thoenissen/Reihitsu#1349

### Changed requirements

_None yet._

### Examples for the tests

_None yet._

### Examples checked

`scripts/apply-fix.sh --diagnostics-only RH8306 <fixture-dir>` (LF and CRLF, same result) and `scripts/compile-fixture.sh <fixture-dir>`, on fixtures outside the repository:

- The input of question 1: compiles; nothing is reported.
- The same six summaries on properties: compiles; `Value.`, `Gets the value at the index.`, `Gets the value at the index`, and `Value of the key.` (explicit interface implementation) are reported; `Value at the index` and `Is the bit set?` (on a `bool` property) are not. Option 1A is this result carried over to indexers; it is not built, so its output on indexers is derived, not run.

The issue contradicts itself. It asks for an indexer summary to be reported "like the same summary on a property", and it lists `Gets the value at the index.` on an indexer as valid. On a property, that summary is reported for two reasons: it ends with `.`, and it starts with `Gets`. Option 1A follows the first statement, option 1C the listed instance.

### Output questions

**1 · RH8306 · Property summary must use a noun phrase instead of a sentence — the summary of an indexer**

Input:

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

Before (`main`): nothing is reported. The same summaries on properties are reported as option A shows.

After, A (recommended): an indexer is judged exactly like a property.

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

After, B: nothing is reported, as today.

After, C: an indexer is judged like a property, except that a summary starting with one of the rule's verbs, such as `Gets`, is accepted, with or without a period at the end.

```csharp
class C : I
{
    /// {|RH8306:<summary>Value.</summary>|}
    public int this[int i] => 0;

    /// <summary>Gets the value at the index.</summary>
    public int this[long i] => 0;

    /// <summary>Gets the value at the index</summary>
    public int this[short i] => 0;

    /// <summary>Value at the index</summary>
    public int this[byte i] => 0;

    /// <summary>Is the bit set?</summary>
    public bool this[char i] => false;

    /// {|RH8306:<summary>Value of the key.</summary>|}
    int I.this[string key] => 0;
}
```

Why A: an indexer describes a value just as a property does, and one wording rule for both is easier to follow than an exception for the summaries the rule is mainly about.

**2 · RH8306 · Property summary must use a noun phrase instead of a sentence — the message on an indexer** (only when 1 is answered A or C)

Input:

```csharp
class C
{
    /// <summary>Value.</summary>
    public int this[int i] => 0;
}
```

Before (`main`): not reported. On a property, the message is `Property summary must use a noun phrase instead of a sentence`.

After, A (recommended): `<summary>Value.</summary>` is reported with the message `Property or indexer summary must use a noun phrase instead of a sentence`. A property gets the same new message, and the rule's title changes to the same text, also on the rule page and in the package's rule list.

After, B: `<summary>Value.</summary>` is reported with today's message, `Property summary must use a noun phrase instead of a sentence`; message and title stay, and only the description on the rule page names indexers.

Why A: other rule titles name properties and indexers separately, so "Property summary" on an indexer would read as a wrong report.

Requirement IDs, for the run and not for the question: question 1 touches RH8306-001 (coverage, "Indexers are not covered"), RH8306-002, RH8306-003, and RH8306-004; question 2 touches none, because the resources and the rule page own the text.

### Internal choices

- Under 1A or 1C, RH8306-001 to RH8306-004 are widened to "a property or indexer" instead of a separate indexer requirement; the reason is the same for both. Under 1C, the accepted verb becomes a requirement of its own, because its reason differs.
- The rule page names indexers under 1A and 1C: what is reported changes in the normal case.
- The analyzer's type name stays in either case; it is internal.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1710

### Changed requirements

_None yet._

### Examples for the tests

_None yet._

### Examples checked

Same two commands, LF and CRLF alike; every input compiles.

- First input of question 3: only `Gets the size.` on the defining part is reported.
- Second input of question 3: only `Gets the width.` is reported.
- Third input of question 3: only the implementing part is reported.
- Fourth input of question 3: nothing is reported, because indexers are not checked today.

The issue's claim that RH8306 is the one documentation rule that reports a partial member once holds: among the rules under `Rules/Documentation`, only RH8306 calls `PartialMemberUtilities.GetReportedPart`, which chooses the one reported part.

The maintainer's recorded answer for RH8201 and RH8203 (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, "A partial member is judged part by part by RH8201 and RH8203") does not decide this: that change doc states that RH8306 is unchanged, and the issue names the case as an output question.

### Output questions

**3 · RH8306 · Property summary must use a noun phrase instead of a sentence — a partial property with a summary on both parts**

Input 1, both parts read as a sentence:

```csharp
partial class C
{
    /// <summary>Gets the size.</summary>
    public partial int Size { get; }

    /// <summary>Gets the length.</summary>
    public partial int Size => 0;
}
```

Before (`main`): only `<summary>Gets the size.</summary>` is reported.

After, A (recommended): each part is judged on its own.

```csharp
partial class C
{
    /// {|RH8306:<summary>Gets the size.</summary>|}
    public partial int Size { get; }

    /// {|RH8306:<summary>Gets the length.</summary>|}
    public partial int Size => 0;
}
```

After, B: as today, one diagnostic for the property.

Input 2, one part with two summaries that read as a sentence:

```csharp
partial class C
{
    /// <summary>Gets the width.</summary>
    /// <summary>Gets the height.</summary>
    public partial int Width { get; }

    /// <summary>Width</summary>
    public partial int Width => 0;
}
```

Before (`main`): only `<summary>Gets the width.</summary>` is reported. A property that is not partial gets a diagnostic on each such summary.

After, A: `<summary>Gets the width.</summary>` and `<summary>Gets the height.</summary>` are both reported.

After, B: as today, only the first.

Input 3, the other side of the boundary, where only one part reads as a sentence:

```csharp
partial class C
{
    /// <summary>Depth</summary>
    public partial int Depth { get; }

    /// <summary>Gets the depth.</summary>
    public partial int Depth => 0;
}
```

Before (`main`), after A, and after B: only `<summary>Gets the depth.</summary>` is reported.

Input 4, a partial indexer (only when 1 is answered A; under 1C both of these summaries are accepted, and a partial indexer with `Item.` and `Entry.` gives the same results):

```csharp
partial class C
{
    /// <summary>Gets the item.</summary>
    public partial int this[int i] { get; }

    /// <summary>Gets the entry.</summary>
    public partial int this[int i] => 0;
}
```

Before (`main`): not reported.

After, A: both summaries are reported.

After, B: only `<summary>Gets the item.</summary>` is reported.

In every case, a part in generated code gets no diagnostic, as today.

Why A: each part has a summary of its own, and both can be worded wrongly, so reporting one leaves the other unmarked until the first is corrected; RH8201 and RH8203 already report the documentation of each part.

Requirement IDs, for the run and not for the question: RH8306-001 ("reported once"), RH8306-004, SHARED-DIAG-004 (its paragraph on verdicts it does not cover names RH8306), and SHARED-DIAG-012 (its RH8306 example).

### Internal choices

- Under 3A, the summary text joins the documentation comment that SHARED-DIAG-004's second paragraph names as text one part writes independently; the sentence that names RH8306 as an exception goes, and RH8306 stops using SHARED-DIAG-012. SHARED-DIAG-012 itself stays, because other rules use it, and loses only its RH8306 example.
- One change doc covers both issues if 1 and 3 both change output: they change the same requirements and cross in the partial indexer.

### Follow-up candidates

_None._
