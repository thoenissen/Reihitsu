Role: spec author
Commit: c18ec7dd (code of f48a93f9; the spec diff is in the commit that adds this file)
Verdict: spec written

Repair round 1. The change doc stays `Accepted` and holds decisions 11 and 12. One case beside decision 12 needs the lead's record (`Output questions`).

## Changed requirements

- SHARED-DOC-020 — A part of a partial member is judged by its own documentation — changed: with an ordinary comment, a preprocessor directive, or disabled text between two documentation comments, a part is reported exactly when a declaration in one part with the same leading trivia is. One example and one `Why:` sentence added
- RH8101-001, RH8108-001 — clarified (finding 3): the coverage sentence now says that both SHARED-DOC-011 and SHARED-DOC-012 apply, and that the judgment per part reaches as far as SHARED-DOC-020. The auditor's wording could still be read as adding parts without the conditions of the first two

Why a spec changes: without it, decision 11 stands only in the change doc, and the gap is where finding 1 came from. SHARED-DOC-020 states only the equality; what a declaration in one part gets stays open, as SHARED-DOC-004 leaves it. RH8203-001 is unchanged: it covers only leading trivia that SHARED-DOC-004 covers, so decision 12 contradicts nothing there.

Change doc: two new sections under `Visible output changes`, one decision, two rejected alternatives. The statement that only verdicts on the defining part change now names the rules it holds for; RH8203 changes on both parts.

## Examples for the tests

- SHARED-DOC-020, last example (`Run`, `Start`, `Close`, `Stop`; RH8101)
- Change doc, *An ordinary comment or a directive between two documentation comments* (RH8101, RH8020)
- Change doc, *RH8203: an included `<inheritdoc>` in front of an ordinary comment or a directive* (with `docs.xml`)

## Examples checked

A disposable program outside the repository (Roslyn 5.13.0, LF and CRLF, `docs.xml` resolved) ran 16 documentation rules with three analyzer builds: `main` (dedcf31), the head (f48a93f), and a disposable copy of the head with finding 1 repaired.

- SHARED-DOC-020, last example: marks equal the repaired build and `main`, not the head. `scripts/apply-fix.sh --diagnostics-only RH8101` reports today only `Run`.
- Change doc, both sections: the before blocks equal `main`, the after blocks the repaired build.
- `scripts/compile-fixture.sh`: all of these compile.
- 12 comments with a separator, in one part and as either part, with 5 comments on the other part, for 6 separators (`//`, `/* */`, `#pragma`, `#region`/`#endregion`, `#if`/`#endif` with and without disabled text): in the repaired build every part equals the declaration in one part, except the case below.

Not run, as instructed: `scripts/build.sh`, `scripts/test.sh`. No requirement-ID reference, `Uses` row, or code owner was added or removed in a spec; the next role that builds runs `scripts/test.sh --project architecture`.

## Output questions

**RH8203 · `<inheritdoc>` must be used with inheriting class — `<inheritdoc/>` written directly in a later documentation comment, in front of the separator**

Decision 12 names only an `<inheritdoc>` from an `<include>`. Its reason, like the declaration in one part, gives one output here too, so I read this as an answered pattern that the lead records, not as a question to the maintainer. It is on `main` already, and the repair of finding 1 alone does not change it.

Input:

```csharp
public partial class C
{
    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Runs</summary>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }
}
```

Before (`main` and head): RH8203 is reported on `Run` of the defining part; the same comment on the implementing part is reported there. A declaration in one part with it is not reported.

After, A (recommended): not reported, on either part.

After, B: reported as today.

Why A: the compiler ignores this `<inheritdoc/>`, and a declaration in one part is not reported for it. Requirement IDs: RH8203-001 (does not cover it), SHARED-DIAG-004.

What A costs: RH8203 reads every part through `GetExpandedDocumentation`, and `GetInheritdocOfPart` with its syntax branch goes away. Run in a disposable copy: only this case changes in the matrix above, and no difference to the declaration in one part is left. The test implementer and the implementer have to be told. In the change doc, the second bullet of the separator paragraph under `What` then reads "RH8203 no longer reports a part, defining or implementing, only because an `<inheritdoc>` element stands in front of such a separator in a later documentation comment or in the content of an `<include>` element, as it does not report a declaration in one part for it."; the input above joins the RH8203 section; and the decision drops "that an `<include>` element brings in" and "its other reports stay". For B, nothing changes in the doc.

An `<inheritdoc/>` in the first documentation comment is not affected: it is reported on a declaration in one part and on both parts, before and after.

## Internal choices

- Decision 11 goes into SHARED-DOC-020 as an equality with the declaration in one part; alternative: leave it uncovered and keep it in the change doc only.
- SHARED-DOC-004 is not extended; alternative: specify there which comments count. Rules read some elements of the first comment from the syntax although the compiler ignores them, so that would be a change for every documentation rule.
- The rule pages stay unchanged: the normal case is the same.

## Follow-up candidates

_None._
