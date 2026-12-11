Role: skeptic
Commit: ee4dbad
Verdict: proceed narrower — output question 1 as drafted; output question 2 and RH5113-006 must be redrawn before the batch is asked, because the drafted option A has the fix corrupt code in a file with a syntax error (SHARED-FIX-003)

My prompt carried no intended fix or suspected cause. The issue thoenissen/Reihitsu#1777 is `agent-filed`, so I treated its prescribed solution ("delete both guards") and its "Done when" as proposals and challenged them below.

## Premise

**Reachable.** The caller is the RH5113 code fix in the IDE, through `RegisterCodeFixesAsync`, and through Fix All via `DocumentOrderFixAllProvider`, which registers each fix again per diagnostic. The intake check in `00-lead.md` already shows `no-fix-offered` for a refused shape on `main`. The syntax-error case is the same path on a document the user is still editing.

**The issue's claim "neither guard protects the text edit" is wrong for the syntax-error guard, in more ways than the spec author found.** I ran the real rewrite (`RH5113...CodeFixProvider.ApplyCodeFixAsync`, called by reflection so the registration guards are skipped; the code was not patched) and the real analyzer. The harness was a file-based app in `/tmp`, run under LF and CRLF, and every result was the same under both. Each fixture below is a whole file:

| # | Fixture (inside `class C { … }`) | Reported | Gap `prev.Span.End..semicolon.SpanStart` | Fix result |
|---|---|---|---|---|
| s1 | `string _a = "abc` ⏎ `    ;` | yes, 3,8 | whitespace and line break only | `string _a = "abc;` — the `;` is now inside the unterminated literal, and the declaration's `;` is missing |
| s2 | `char _c = 'a` ⏎ `    ;` | yes | whitespace only | `char _c = 'a;`, `;` missing |
| s9 | `char _c = '` ⏎ `    ;` | yes | whitespace only | `char _c = ';`, `;` missing |
| s3 | `string _a = $"abc` ⏎ `    ;` | yes | whitespace only (the line break is trivia of the zero-width missing `"`) | `string _a = $"abc;`, `;` missing |
| s6 | `string _a = """abc` ⏎ `    ;` | yes | whitespace only | `string _a = """abc;`, `;` missing |
| s4 | `string P { get; } = "abc` ⏎ `    ;` | yes | whitespace only | `string P { get; } = "abc;`, `;` missing |
| s8 | `string _a = "a" + "abc` ⏎ `    ;` | yes | whitespace only | `string _a = "a" + "abc;`, `;` missing |
| m1 | `int _a = M(1` ⏎ `    ] ;` | yes, 3,10 | holds `]`, but **only as trivia of the missing `)`**: the trailing trivia of `1` plus the leading trivia of `;` hold just `EndOfLineTrivia` | `int _a = M(1;` — the `]` is deleted |
| s5 | `int _a` ⏎ `<<<<<<< HEAD` ⏎ `    ;` | yes, 4,8 | `ConflictMarkerTrivia` | `int _a;` — the conflict marker is deleted |
| e3 | `int _a` ⏎ `    ) ;` (spec author's case) | yes, 3,10 | `SkippedTokensTrivia` | `int _a;` — the `)` is deleted |

The literal rows (s1–s9) change a literal's text and add a compile error (CS1002) that the input did not have. Every row breaks SHARED-FIX-003.

**What this means for the drafted RH5113-006.** Its condition is: the trailing trivia of the token in front and the leading trivia of the `;` hold only whitespace and line breaks. That condition offers the fix for s1, s2, s3, s4, s6, s8, s9 and m1. Its `Why:` sentence, "Removing whitespace and line breaks in front of a semicolon changes no token", is false wherever the token in front is an unterminated literal, because that token ends at the line break the fix removes. The change doc's alternative "only where the declaration itself holds no error — not proposed: … no input it protects" is refuted by every row above.

**The refused-shape guard really does protect nothing.** The real rewrite on error-free files, LF and CRLF alike, changed only the gap in front of `;`, and the output had 0 syntax errors in every case. `FindUnsupportedSyntax` was non-null for every fixture except where marked:
- the spec examples `int /* c */ _a`, the `#pragma` between declarators, and `int P { get; } = /* five */ 5` gave exactly the drafted outputs of RH5113-005;
- `int /** c */ _a`;
- `private /* c */ int _a` sharing its line with `int _x;` in front gave `int _x;` ⏎ `    private /* c */ int _a;`;
- a field whose lambda body holds `#region`/`#endregion` (FMT-UNSUP-023) only had its `;` joined behind the `}`;
- `event Action /* c */ E`.

In error-free files the gap of a reported semicolon holds only whitespace (SHARED-JOIN-001), so the edit cannot reach any refused shape.

## Mechanism and candidates

This is a defect of the drafted spec, not of `main`. Mechanism: where the declaration holds a syntax error, the parser's error recovery can put code into the text between the token in front of the `;` and the `;` (skipped tokens, conflict markers, or trivia of a zero-width missing token), or it ends the token in front at the line break because that token is an unterminated literal. Removing the gap then deletes code or merges the `;` into that token.

Membership is decidable: every member holds a syntax error between the declaration's first token and its `;`, both included. A skipped or missing token, conflict-marker trivia, or an unterminated literal each carries a parser error on a token or trivia of the declaration.

Dispatch: the analyzer registers `FieldDeclaration`, `EventFieldDeclaration`, `DelegateDeclaration`, and `PropertyDeclaration` (only with an initializer). The fix maps these through `GetDeclarationNode`/`GetSemicolonToken` to `FieldDeclarationSyntax`, `EventFieldDeclarationSyntax`, `DelegateDeclarationSyntax`, `PropertyDeclarationSyntax`. The hazard depends on the token in front, not on the declaration kind. A field (s1, m1, s5, e3) and a property (s4) are measured.

## Breaking inputs

Failure classes: FC-004 (the edit collapses a gap and drops trivia in it), FC-001 (the drafted guard inspects only two trivia lists, which is a smaller span than the edit removes), FC-003 (both sides of each boundary), FC-006/FC-022 (literal contents), FC-008/SHARED-FIX-002 (Fix All in a document with a syntax error), FC-040 (documentation mode, below). Matrix *Trivia in a gap*: every comment or directive member in the gap keeps the semicolon unreported. That is unchanged, and it is pinned by `VerifyNoDiagnosticWhenCommentSitsInSemicolonGap`, `VerifyNoDiagnosticWhenDirectiveSitsInSemicolonGap`, `VerifyNoDiagnosticWhenDisabledTextSitsInSemicolonGap`, and `VerifyNoDiagnosticWhenCommentPrecedesTheSemicolon`, so no new tests are needed there.

The defect's class matrix has one axis: what the parser's recovery leaves at or in front of the gap. Every member is measured above or below:

| Member | Fails under the bare edit | Drafted RH5113-006 offers the fix | Declaration-scoped guard (Output question 2, A) offers the fix |
|---|---|---|---|
| unterminated `"…`, `'…`, `'`, `$"…`, `"""…` as the token in front (s1, s2, s9, s3, s6; also s4 property, s8 right operand) | yes | **yes — defect** | no |
| skipped token in trivia of a missing token in the gap (m1) | yes | **yes — defect** | no |
| skipped token in the gap's own trivia (e3) | yes | no | no |
| conflict marker in the gap (s5) | yes | no | no |
| missing token in front of the gap, gap whitespace only: `int _a =`, `int _a = 1 +`, `int _a = (1`, `int _a = new[] { 1` | no (`int _a =;`, `int _a = 1 +;`, `int _a = (1;`, `int _a = new[] { 1;`) | yes | no (a safe input withheld; this is the price) |
| error elsewhere only: `void M(` below (e1), `; void M(` on the `;`'s line (sl1), `void M( int _b; int _a` / `;` (sl2), class with no closing brace (b2) | no (`private int _a;`; `int _a;` ⏎ `    void M(`; `void M( int _b;` ⏎ `    int _a;`; `int _a;`) | yes | yes |
| conflict marker in front of the declaration's first token (b1: `<<<<<<< HEAD` ⏎ `int _a` ⏎ `;` ⏎ `=======` …) | no (`int _a;`, markers kept) | yes | yes, when the check leaves out the trivia in front of the first token (as SHARED-ATTR-025 does); no, when it does not |

I did not try an interpolated raw string `$"""abc` (unterminated). It is the same mechanism, and a test should cover it.

Candidate inputs the test implementer must cover, each under LF and CRLF:

1. RH5113-005, all three drafted examples, plus `int /** c */ _a` (FC-040: run it in `Parse` and `Diagnose` documentation modes). Existing tests: `SpecExampleNoFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration` and `NoFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators` pin the opposite today, so they are updated, not duplicated. `SpecExampleFixIsOfferedForTheDeclarationWithoutTheComment` keeps its assertion and needs its tag moved off the retired RH5113-004. No existing test covers the FMT-UNSUP-020 property case.
2. Error elsewhere in the file, the fix is offered: e1. `NoFixIsOfferedInAFileWithASyntaxError` pins the opposite today, so update it. Also sl1 (shared line across a broken sibling, so `BreakGaps` runs in a broken document): none found.
3. Unterminated literal in front of the gap, no fix: s1 and s3 at least (s3 is the case where the token in front carries no diagnostic of its own). None found.
4. Skipped token in trivia of a missing token: m1, no fix. None found.
5. e3 and s5, no fix: none found.
6. Missing token in front, whitespace-only gap: `int _a =` / `;`. Its result depends on the answer to question 2 (A: no fix). None found.
7. Fix All in one document that holds both e1's declaration and s1's: only e1's `;` is joined. None found.
8. Error-free document, a `///` comment with malformed XML in front of the field (`/// <summary>A</summar>`). Measured: CS1570 **warning** in `Diagnose` mode, and `ContainsDiagnostics` is true on the declaration. The fix must stay offered, as it is today. This protects an implementation that tests `ContainsDiagnostics` without limiting it to errors or without leaving out the leading trivia. None found.
9. b1: the side of the boundary decided by question 2's wording. None found.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH5113...Analyzer` | must stay: what is reported does not change; every row above is reported today |
| Code fix `RH5113...CodeFixProvider` registration | must change: drop the `FindUnsupportedSyntax` condition; replace the document-wide syntax-error withholding (`FormatsThroughFormatter => true`) with the per-declaration one question 2 decides |
| Code fix rewrite (`BreakGaps` + `MoveSemicolonAsync`) | must stay |
| `ReihitsuCodeFixProviderBase` | must stay: the hiding-carrier withholding (SHARED-FIX-012) still applies once RH5113 no longer overrides `FormatsThroughFormatter` |
| Fix All (`DocumentOrderFixAllProvider`) | must stay: it registers each fix again on the current code, so it follows the single-fix guard |
| Formatter, `FindUnsupportedSyntax` | not involved (RH5113 stops calling it) |
| `Reihitsu.Core` | not involved: no Core helper decides "this node holds a syntax error". The same decision exists as private `HoldsSyntaxError` in `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` (SHARED-ATTR-025) |
| Rule page `documentation/rules/RH5113.md` | not involved (it says nothing about withholding) |
| Spec `RH5113.md`, change doc | must change: RH5113-006 and its `Why:`, plus the change doc's section 2, *Decisions*, and *Alternatives considered* |
| Tests | must change (see `Breaking inputs`) |

## Refuse option

- **Refuse everything (B for both questions): close the issue.** Cost is zero lines. The classes are rare. A refused shape inside a declaration whose `;` stands on a line of its own already violates two rules at once. A declaration `;` on its own line in a file the user is editing mid-error is rare too. A diagnostic without a fix is a supported end state.
- **Requested change (question 1):** delete one condition and its comment. The source shrinks.
- **Question 2 as drafted:** replace the override with a gap-trivia check. It is unsafe (see `Premise`), so it is not a valid option at all.
- **Question 2, declaration-scoped:** replace the override with one node-level condition, about the same size, with an existing precedent (`HoldsSyntaxError`, SHARED-ATTR-025: offered in a file with a syntax error unless the construct the fix edits holds one, from its first token through its last, with the trivia in front and behind left out).
- **Declaring a shape unsupported is not an option here.** The change deletes a refusal and adds none. A document with a syntax error is already refused whole (FMT-PIPE-005), so declaring would delete no special case.
- **Simpler options:** question 2 B (keep today's withholding) is the simplest safe one. No narrower check than the declaration-scoped one covers all the failing members: m1 and s3 put the hazard on a zero-width token between the two tokens the drafted condition looks at.

## Output questions

Question 1 as the spec author wrote it stands. I agree with A.

Question 2 must be replaced, because its drafted option A writes `string _a = "abc;`. Proposed form:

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
Both sides of the boundary:
- Still reported with no fix, because the declaration holds the error: `string _a = "abc` ⏎ `;`, since joining would put the `;` inside the string (`string _a = "abc;`); `int _a = M(1` ⏎ `] ;`, since joining would delete the `]`; `int _a` ⏎ `) ;`; and `int _a =` ⏎ `;`.
- Offered: a merge-conflict marker line (`<<<<<<< HEAD`) directly above the declaration gives `int _a;` with the marker line kept.

After, B: no fix offered in any file with a syntax error (as `main`).

Why A: an error elsewhere in the file does not affect what joining the `;` writes, and an error inside the declaration can turn that join into deleting code or editing a string.

## Internal choices

- **Span of the check.** Recommend from the declaration's first token through its `;`, both included, with the trivia in front of the first token and behind the `;` left out, and parser **errors** only. The model is SHARED-ATTR-025's `HoldsSyntaxError`, which strips that trivia but tests `ContainsDiagnostics`, so it counts parser warnings inside the construct as well. This wording leaves a malformed `///` comment in front (a CS1570 warning) without effect (candidate 8). The alternative, the whole node with its trivia, withholds b1 and, done with `ContainsDiagnostics` alone, also candidate 8 in an error-free file, which would be a regression. The b1 difference is visible, so it is in question 2's boundary list.
- **Where the predicate lives.** Recommend one shared owner for "a node holds a syntax error between its first and last token" (lift `HoldsSyntaxError` so that it serves both fixes) over a second private copy (FC-015). There is no visible difference.
- **RH5113-006's statement.** It should state the condition by the cause (a syntax error inside the declaration), not by trivia kinds. A trivia-kind list is the cell enumeration `findings.md` warns against, and it already missed m1 and the literal rows. Its `Why:` loses the claim that removing whitespace "changes no token". `Uses` could cite SHARED-ATTR-025 as the parallel decision.
- **`CanApplyCodeFix`'s `GapContainsComment` check** cannot fire for a reported diagnostic: the analyzer already leaves a gap with a comment unreported (SHARED-JOIN-001). Keeping it or deleting it changes nothing visible. I recommend leaving it, since it is outside this change.

## Issue goals

- "Both guards … are removed": keep this for the refused-shape guard. For the syntax-error guard, change it to "narrowed to the declaration" (A) or "kept" (B). Removing that guard outright drops user code in every failing member above, and the choice is visible: it is question 2.
- "The test `NoFixIsOfferedInAFileWithASyntaxError`, and its SHARED-FIX-011 tag are removed": stale. The test is tagged RH5113-004, not SHARED-FIX-011. Under A, I would change it to the new expectation (fix offered for an error elsewhere) rather than remove it, which is internal.
- The premise "Neither guard protects the text edit": wrong for the syntax-error guard; see `Premise`.
- "The inputs above have tests under LF and CRLF": keep.

## Architecture findings

_None._ The drafted RH5113-006 would have put a second, different statement of the syntax-error boundary for text-only fixes next to SHARED-ATTR-025. The declaration-scoped form avoids that. No code on `main` shows two components disagreeing.

## Follow-up candidates

_None._ I checked whether sibling line-joining fixes that stay on offer in files with a syntax error share the unterminated-literal hazard. I ran the real analyzer and fix for RH5106 (`M("abc` ⏎ `);`), RH5116 (`s ?? "abc` ⏎ `!;`), and RH5107 (`M("abc` ⏎ `, b);`) inside a method, and none of them reported a diagnostic, so nothing reaches a fix there.
