Role: spec author
Commit: ec7222f
Verdict: change doc written

This is the amendment after the skeptic (02-skeptic.md). It follows the lead's decisions 1, 2 and 5 in `00-lead.md`. My prompt named those decisions and the files to change. It carried no intended fix beyond them, and no suspected cause.

The changed files are `sdd/changes/2026-12/rh5113-fix-guards.md` (still `Status: Draft`) and `sdd/specs/analyzer/RH5113.md`. The ledger and the rule page are unchanged: no new ID was issued, and the rule page says nothing about when the fix is withheld.

## Changed requirements

- RH5113-004: the retired note now points at RH5113-006's new boundary (an error outside the declaration). It stays retired.
- RH5113-005: unchanged from 01.
- RH5113-006 — The fix is offered in a file with a syntax error outside the declaration — rewritten (it is still a new requirement of this run). The span the fix checks runs from the declaration's first token through its `;`, both included. The trivia in front of the first token and behind the `;` is left out. Only errors count. Its `Why:` no longer claims that the edit "changes no token". It cites SHARED-ATTR-025 as the same boundary. The examples are:
  - an error elsewhere: offered;
  - a conflict marker in front of the first token: offered;
  - an unterminated string in front of the gap: withheld;
  - a skipped `)` in the gap: withheld;
  - a missing initializer value: withheld.
- `Uses` gains SHARED-ATTR-025.
- Change doc:
  - *What* bullet 2 and *Why* are rewritten. *Why* now covers the refused-shape evidence and the syntax-error hazards.
  - *Visible output changes* §2 now holds: an error elsewhere (offered); a conflict marker above (offered); and four withheld boundary inputs (`"abc`, `M(1` / `] ;`, `) ;`, `=`), each with the text the edit would write.
  - The *Decisions* boundary section is rewritten to "the boundary is the declaration".
  - *Alternatives considered*: the gap-trivia check is now rejected, with the reason. Two alternatives are added: the whole node with its trivia, and counting warnings.

## Examples for the tests

- RH5113-005: three examples, unchanged.
- RH5113-006: five examples.
- Every example runs under LF and CRLF. The skeptic's candidate list in `02-skeptic.md` (*Breaking inputs*, items 1 to 9) still applies in full. Items 6 and 9 are now decided by the draft: `int _a =` / `;` gets no fix, and b1 (a conflict marker above the declaration) is offered.
- Fix All in one document that holds both e1's declaration and s1's must join only e1's `;` (item 7).
- Existing tests whose tag or expectation changes are listed in 01-spec-author.md. They are unchanged by this amendment, except that `NoFixIsOfferedInAFileWithASyntaxError` now becomes RH5113-006's first example.

## Examples checked

The RH5113-006 inputs have syntax errors, so `scripts/apply-fix.sh` refuses them. I checked them with a file-based app instead (`/tmp/rh5113-amend/app/run.cs`, outside the repository):
- it references `Reihitsu.Analyzer.CodeFixes` and runs the real RH5113 analyzer;
- it calls the real `ApplyCodeFixAsync` by reflection, so the rewrite is today's and only the registration guard is bypassed;
- it evaluates the drafted guard: errors of `declaration.WithoutLeadingTrivia().WithoutTrailingTrivia()`;
- every fixture is a whole file, run under LF and CRLF, with the same result under both.

| Example | Reported | Errors in the declaration span | Guard | Rewrite |
|---|---|---|---|---|
| e1, error elsewhere (`void M(`) | 3,8 | none | offer | the shown output |
| b1, conflict marker above | 4,8 (0-based) | none; CS8300 is in leading trivia only | offer | `int _a;`, markers kept |
| s1, `string _a = "abc` | yes | CS1010 | withhold | `string _a = "abc;` |
| s3, `$"abc` | yes | CS1039 | withhold | `$"abc;` |
| m1, `M(1` / `] ;` | yes | CS1026 | withhold | `int _a = M(1;` |
| e3, `) ;` | yes | CS1003 | withhold | `int _a;` |
| eq, `int _a =` | yes | CS1525 | withhold | `int _a =;` |
| s5, conflict marker in the gap | yes | CS8300 | withhold | `int _a;` |
| `/// <summary>A</summar>` above, no error in the file | yes | none | offer | `int _a;` (default `Parse` documentation mode) |

`scripts/compile-fixture.sh /tmp/rh5113-amend/cf` showed that every RH5113-006 example parses only:
- b1 input and output: CS8300 ×3;
- e1 input and output: CS0501, CS1002, CS1026;
- s1: CS1010;
- e3: CS1003;
- eq: CS1525;
- m1: CS0103, CS1026;
- s3: CS1039;
- s5: CS8300.

RH5113-005 is unchanged and was checked in 01.

`scripts/test.sh --project architecture` fails only in the expected places:
- three RH5113-004 tags on retired IDs (test lines 467, 619, 642);
- RH5113-005 and RH5113-006 have no covering test yet.

The `Uses`, ledger, and owner checks pass.

## Output questions

**1 · RH5113 · Declaration semicolon must stay on the declaration line — a declaration that holds a comment or directive the formatter refuses**

Input:
```csharp
class C
{
    int /* c */ _a
        ;
}
```

Before (`main`): reported; no fix offered. The same holds for `private int _a,` / `#pragma warning disable CS0169` / `_b` / `;` and for `int P { get; } = /* five */ 5` / `;`.

After, A (recommended):
```csharp
class C
{
    int /* c */ _a;
}
```
The other two inputs likewise get only their `;` joined: `_b;` above the closing `#pragma`, and `int P { get; } = /* five */ 5;`. The list is not complete: this holds for every such shape inside the declaration. A comment or directive in the gap in front of `;` stays not reported, as today.

After, B: no fix offered; the diagnostic stays (as `main`).

Why A: the fix only removes the line break in front of `;` and never touches the comment or directive.

Requirement IDs: RH5113-004 (retired), RH5113-005.

**2 · RH5113 · Declaration semicolon must stay on the declaration line — a file with a syntax error**

Input:
```csharp
class C
{
    private int _a
        ;

    void M(
}
```

Before (`main`): reported; no fix offered in any file with a syntax error. Fix All leaves such a file unchanged.

After, A (recommended): the fix is offered unless the declaration itself holds the syntax error.
```csharp
class C
{
    private int _a;

    void M(
}
```

Both sides of the boundary under A. Every input is reported, and on `main` none gets a fix.

Offered: a merge-conflict marker line directly above the declaration. The markers stay.
```csharp
class C
{
<<<<<<< HEAD
    int _a
        ;
=======
    int _b;
>>>>>>> other
}
```
becomes
```csharp
class C
{
<<<<<<< HEAD
    int _a;
=======
    int _b;
>>>>>>> other
}
```

Still no fix offered, because the declaration holds the error. Each input below is followed by what joining would write.
```csharp
class C
{
    string _a = "abc
        ;
}
```
Joining would write `string _a = "abc;`: the `;` moves into the string.
```csharp
class C
{
    int _a = M(1
        ] ;
}
```
Joining would write `int _a = M(1;`: the `]` is deleted.
```csharp
class C
{
    int _a
        ) ;
}
```
Joining would write `int _a;`: the `)` is deleted.
```csharp
class C
{
    int _a =
        ;
}
```
Joining would write `int _a =;`. Nothing is lost here, but the declaration holds the error, so the fix stays withheld.

After, B: no fix offered in any file with a syntax error (as `main`).

Why A: an error elsewhere in the file does not affect what joining the `;` writes, while an error inside the declaration can turn that join into deleting code or editing a string.

Requirement IDs: RH5113-004 (retired), RH5113-006. Under answer B, RH5113-006 becomes a withholding requirement ("no fix in a file with a syntax error"), and RH5113-005 stands alone.

## Internal choices

- The span of the check is from the first token through the `;`, with the outer trivia left out and errors only, per decisions 1 and 2. The alternative was the whole node with its trivia, or all diagnostics; both are listed as rejected in the change doc.
- RH5113-006 states its condition by the cause, a syntax error inside the declaration. It names missing tokens, skipped tokens, unterminated literals, and conflict markers only as an explanation. The alternative was a list of trivia or token kinds.
- `Uses` cites SHARED-ATTR-025 as the same boundary. Whether the predicate is shared (decision 3) is the implementer's concern and is not stated in the spec.
- Some evidence in the change doc's *Why* is the skeptic's measurement, not mine: the refused-shape rewrites, and the `'a` and `"""abc` literal rows. I re-measured e1, b1, s1, s3, m1, e3, eq, and s5 on this branch, and the documentation-comment case in the default `Parse` mode.
- The rule page stays unchanged.

## Follow-up candidates

_None._
