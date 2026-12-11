Role: spec author
Commit: 584d18f
Verdict: change doc written

The issue thoenissen/Reihitsu#1777 says that neither guard protects the fix's text edit. That is true of the refused-shape guard and **false of the syntax-error guard**. In a document with a syntax error, the parser can keep a token it skipped as `SkippedTokensTrivia` in the gap in front of the `;`. RH5113 still reports that semicolon, and removing the gap would delete the token. So deleting both guards as the issue proposes would drop user code (SHARED-FIX-003). The draft keeps a cheap trivia check for that gap instead. That changes the issue's "Done when" goal, and the change is visible, so it is part of output question 2.

I worked from the issue, `00-lead.md`, the specs and the code. The lead's prompt carried no intended fix.

Change doc: `sdd/changes/2026-12/rh5113-fix-guards.md` (Status: Draft). The spec diff is in `sdd/specs/analyzer/RH5113.md` and `sdd/specs/requirement-ids.txt`. It is written on the recommended answer (A) of both output questions.

## Changed requirements

- RH5113-004 — No fix is offered in a file with a syntax error or for a declaration the formatter refuses — retired
- RH5113-005 — The fix is offered for a declaration that holds a shape the formatter refuses — added
- RH5113-006 — The fix is offered in a file with a syntax error where the gap holds only whitespace — added
- `Uses` of RH5113.md: FMT-PIPE-005 and FMT-UNSUP-007 dropped (only the retired body used them). FMT-UNSUP-010, FMT-UNSUP-020, SHARED-FIX-003, SHARED-FIX-010 and SHARED-FIX-011 added.

Rule page `documentation/rules/RH5113.md` is unchanged. Only corner cases of whether the fix is offered change; what is reported and how to fix it in the normal case do not.

No formatter output changes, so no other code fix's result changes (job step 7 does not apply).

## Examples for the tests

RH5113-005 (three examples) and RH5113-006 (three examples), each under LF and CRLF. Fix All in a document with a syntax error now fixes each reported semicolon whose gap holds only whitespace. Today it leaves the document unchanged.

Existing tests whose expectation or tag the change affects:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs`:
  - `NoFixIsOfferedInAFileWithASyntaxError` (line 467, tagged RH5113-004): the expected output becomes RH5113-006's first example.
  - `SpecExampleNoFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration` (line 619, RH5113-004): the expected output becomes RH5113-005's first example.
  - `SpecExampleFixIsOfferedForTheDeclarationWithoutTheComment` (line 642): tagged RH5113-004, which is now retired.
  - `NoFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators` (line 670, tagged SHARED-FIX-010 and FMT-UNSUP-010): the expected output becomes RH5113-005's second example.
- `scripts/test.sh --project architecture` on this commit fails only on those three retired RH5113-004 tags and on RH5113-005 and RH5113-006 having no covering test. Both failures are expected until the tests are written. The spec-structure tests (`Uses`, ledger, owners) pass.

## Examples checked

- RH5113-005 ex. 1 to 3:
  - On the input, `scripts/apply-fix.sh RH5113` gives `no-fix-offered` under LF and CRLF, which is today's behavior and confirms each is reported.
  - On the outputs, `scripts/apply-fix.sh --diagnostics-only RH5113` gives `no-diagnostic`.
  - `scripts/compile-fixture.sh`: inputs and outputs all compile.
  - The "after" is not built yet. It is the input with only the gap in front of `;` removed.
- RH5113-006: the examples have syntax errors, so `apply-fix.sh` refuses them (`parse-error`). I checked them with a file-based app (`/tmp/rh5113-exp2/run.cs`, outside the repo) instead:
  - The app runs the real `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer` (via `#:project`) and applies the fix's edit (`TextSpan.FromBounds(prev.Span.End, semicolon.SpanStart)` replaced by empty) under LF and CRLF.
  - Ex. 1 (`void M(` unclosed): reported at 3,8. The edit gives the shown output.
  - Ex. 2 (`int _a =` / `;`): reported. The edit gives `int _a =;`.
  - Ex. 3 (`int _a` / `) ;`): reported at 3,10. The bare edit gives `int _a;`, which deletes the `)` — the hazard RH5113-006 guards against.
  - Raw Roslyn shows the `)` is `SkippedTokensTrivia` in the trailing trivia of `_a`. The same holds for `:`, `@`, `1`, `]` in the gap, and for `int _a 1` / `;`.
  - Parsed only. `scripts/compile-fixture.sh` gives: ex. 1 CS0501, CS1002, CS1026 (input and output alike); ex. 2 CS1525 (input and output alike); ex. 3 CS1003.
- RH5113-003 sanity (`int _a` / `;`): `apply-fix.sh` gives `fixed` with `int _a;`, matching today's output.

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

After, A (recommended):
```csharp
class C
{
    private int _a;

    void M(
}
```
Both sides of the boundary:
- `int _a =` / `;`, where the declaration itself is broken, becomes `int _a =;`.
- `int _a` / `) ;`, where the parser skipped the `)` in the gap, stays reported with no fix, because the edit would delete the `)`.

After, B: no fix offered in any file with a syntax error (as `main`).

Why A: removing only whitespace and line breaks in front of `;` is correct however the rest of the file is broken. The one gap that holds stray code keeps the fix withheld.

Requirement IDs: RH5113-004 (retired), RH5113-006. Answer B for question 2 would turn RH5113-006 into a withholding requirement and leave RH5113-005 standing alone.

## Internal choices

- I retired RH5113-004 and added two requirements, one per withholding with its own `Why:`, instead of rewriting RH5113-004. The alternative was to rewrite RH5113-004 in place.
- RH5113-006 states its boundary on the gap's trivia ("nothing but whitespace and line breaks"), not on skipped tokens alone. In an error-free document the two conditions are the same (SHARED-JOIN-001 excludes comments, directives and disabled text). The alternative was a skipped-tokens-only wording.
- The rule page stays unchanged (see above).

## Follow-up candidates

_None._
