Role: spec author
Commit: 9779c94e4d (the change doc is in the commit that adds this file)
Verdict: change doc written

Repair round 1, decision 14. The change doc now holds decision 14. Decision 14 also changes outputs that its text does not name; they need the lead's record (`Output questions`).

## Changed requirements

_None._ No spec text becomes untrue: RH8203-001 covers at most one `<inheritdoc>` element, comments placed as SHARED-DOC-004 covers, and well-formed XML; every changed case is outside one of these limits. SHARED-DOC-020 is about rules that require an element, and SHARED-DIAG-004 still holds.

Change doc, all changed places:

- `What`: the RH8203 bullet covers an `<inheritdoc>` written in a later comment too; one new paragraph for more than one `<inheritdoc>` element and malformed XML
- `Visible output changes`: two new sections for RH8203
- `Decisions` and `Alternatives considered`: the limit to `<include>` and "its other reports stay" are gone

## Examples for the tests

- Change doc, *RH8203: an `<inheritdoc/>` in a later documentation comment, in front of an ordinary comment or a directive*
- Change doc, *RH8203: an `<inheritdoc>` in a later documentation comment next to a second one or to malformed XML*

## Examples checked

Compared: `main` (dedcf31), the head, and two disposable copies outside the repository: `main`, and the head with RH8203 reading every declaration through `GetExpandedDocumentation` (no `GetInheritdocOfPart`). Both copies resolve `docs.xml`. Every run used `apply-fix.sh --diagnostics-only RH8203`, LF and CRLF.

- Both new sections: the before blocks equal `main`, the after blocks the changed copy. `scripts/compile-fixture.sh`: both inputs compile.
- Matrix: 21 comment shapes, 4 separators (`//`, `/* */`, `#pragma`, disabled text) and none, as a declaration in one part and as either part, the other part with and without a comment. In the changed copy, every part equals the declaration in one part, and no declaration in one part changes against `main`.
- The head equals `main` for the 12 shapes run on it, which are the ones without an `<include>` and with the tag name in lower case and no prefix or namespace.

Not run, as instructed: `scripts/build.sh`, `scripts/test.sh`. No requirement-ID reference, `Uses` row, or code owner changed in a spec.

## Output questions

**RH8203 · `<inheritdoc>` must be used with inheriting class — more than one `<inheritdoc>`, or malformed XML, in the comments of a part**

Decision 14 names an `<inheritdoc/>` in front of a separator. Removing `GetInheritdocOfPart` also changes the parts below, two of them without a separator, and two of them get a **new** report. The reason of decision 14, the verdict of a declaration in one part, gives exactly these outputs, so I read them as an answered pattern for the lead to record and to list in the PR, not as a question to the maintainer. The change doc is written on that reading.

Input:

```csharp
public partial class C
{
    /// <inheritdoc/>

    /// <inheritdoc cref="object"/>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc cref="object"/>
    // Note
    /// <inheritdoc/>
    public partial void Stop() { }

    /// <remarks>Remarks

    /// <inheritdoc/>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Before (`main` and head): only `Close` of the defining part is reported.

After, A (recommended): the first `<inheritdoc/>` of `Run` and `Stop` of the implementing part are reported; `Close` is not.

After, B: reported as today.

Why A: a declaration in one part with the same comments gives these results today. B needs a separate reading of the later comments for parts, which decision 14 removes. Requirement IDs: RH8203-001 (does not cover them), SHARED-DIAG-004. For B, the second new section, the new paragraph under `What`, and the last sentence of the decision leave the change doc.

## Internal choices

- RH8203-001 is not extended to these comments; alternative: a sentence with the equality, as in SHARED-DOC-020. The rule's spec leaves the same comments on a declaration in one part open too, so the change doc states the change.
- The rule page stays unchanged: the normal case is the same.

## Follow-up candidates

_None._
