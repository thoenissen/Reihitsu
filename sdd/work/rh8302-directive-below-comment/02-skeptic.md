Role: skeptic
Commit: 8c4ef02 (production code as at base c0c1e29)
Verdict: proceed

One wording correction to the spec draft (*Internal choices*, 1) before tests are written. One escalation-10 option (*Output questions*, 1) that the run does not depend on: it does not block the tests or the fix. The lead's prompt carried no intended fix or hoped-for verdict.

## Premise

Real, and reached by a code fix: RH8302's own provider, single and Fix All.

- `RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider.RegisterCodeFixesCoreAsync` registers for every diagnostic and deletes the reported span; it reads nothing around it.
- `scripts/apply-fix.sh RH8302` on the issue's input: `invalid-result` under LF and CRLF. The same input with the declaration directly below the run: `fixed`.
- The result breaks SHARED-FIX-003 (compile error the code did not have). No regression is claimed.
- The formatter needs no change. `scripts/format.sh --force` over my fixtures that compile: every result compiles, a second pass changes nothing, and `--diagnostics-only RH8302` reports nothing on the formatted files.

The issue's severity is right for the shape: rare (no file in `src/` holds `*/` followed by `///` as two comments on one line), but the result does not compile.

## Mechanism and candidates

An ordinary `/* */` comment in a token's leading trivia ends the state in which the compiler accepts a directive, and only a line break that is trivia of its own restores it; the line break of a `///` comment is part of the comment, so when a `///` comment ends the line above the run, the run holds the only restoring line break, and deleting it makes any directive that follows without another such line break CS1040.

- Dispatch: `SyntaxTrivia` kinds in one token's leading trivia. The decision already has one owner, `TokenGapAnalysis.IsBlankLineRequiredForDirective`, reached from a text position through `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective(root, runStart, contentSearchStart)`. The RH5022 fix, `RegionDirectiveBlankLineUtilities`, and the formatter read it.
- I compared the helper's condition, read from its code, with 71 fixtures run through the RH8302 fix. Every `invalid-result` lies inside the condition; no broken result lies outside it. It refuses more than it must only where a comment follows the run and no directive is reached (*Internal choices*, 2).

## Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-005, FC-008, FC-015, FC-016, FC-020, FC-033, FC-034. FC-046 does not: the helper walks one token's leading trivia once per diagnostic, as for RH5022. Of *Matrices for every change*, only *Trivia in a gap* applies; its gap is what follows the run.

"Today" is `scripts/apply-fix.sh RH8302`, the same under LF and CRLF. "Target" is the draft's requirement. All inputs compile. Unless stated otherwise the frame is

```csharp
class C
{
    int _a;

    /* b */ /// c
    /// d

<below>
    int _x;
}
```

### What follows the run (*Trivia in a gap*)

| Cell | Today | Target | Existing test for RH8302 |
|---|---|---|---|
| nothing: `int _x;`, or `[System.Obsolete]` above it | fixed | offered | `VerifyFixRemovesTheBlankLines` without the `/* */`; with it, none found |
| `#pragma warning`, in column 0 or indented | invalid-result | withheld | none found |
| `#nullable enable`, `#line 5`, `#warning x` | invalid-result | withheld | none found |
| `#if !NEVER` ... `#endif` | invalid-result | withheld | none found |
| `#if NEVER` ... `#endif` (disabled text, also with a `#region` inside) | invalid-result | withheld | none found |
| `#else`, `#endif` (comments and run inside the `#if` branch) | invalid-result | withheld | none found |
| `/// e`, then `#pragma` | invalid-result | withheld | none found |
| `/// e`, then the declaration | fixed | withheld | none found |
| `// e` on its own line, with and without a `#pragma` below it | fixed | withheld | none found |
| `/* e */` on its own line; `/* e */ int _x;` | fixed | withheld | none found |
| `/** e */` on its own line; `/** e */ int _x;` | fixed | withheld | none found |
| active `#region` | not reported | not reported | `VerifyBlankLineBeforeRegionDirectiveDoesNotProduceDiagnostics` |

An end-of-line `//` on a joined line cannot occur: the fix joins no lines.

### What stands above the run (`#pragma` below it)

| Cell | Today | Target |
|---|---|---|
| `/* b */ /// c` + `/// d` | invalid-result | withheld |
| `/* b *//// c` + `/// d` (no space) | invalid-result | withheld |
| `/* a` newline `b */ /// c` + `/// d` | invalid-result | withheld |
| `/* a */ /* b */ /// c` + `/// d` | invalid-result | withheld |
| `/** a */ /* b */ /// c` + `/// d` | invalid-result | withheld |
| `/* a */ /** b */ /// c` + `/// d`, also with a `/** */` that spans lines | invalid-result | withheld |
| `/// a` on the line above `/* b */ /// c` + `/// d` | invalid-result | withheld |
| `int _a; /** a */ /* b */ /// c` + `/// d`; the same behind `{` and behind an enum member's comma | invalid-result | withheld |
| first token of the file | invalid-result | withheld |
| `int _a; /* b */ /// c` + `/// d` (the `/* */` is trailing trivia of `;`) | fixed | offered |
| `/* b */` newline `/// c` + `/// d` | fixed | offered |
| `// b` newline `/// c`; `/// c` alone | fixed | offered |
| `/* b */ /** c */`, one line or spanning lines | fixed | offered |

### The run itself and several diagnostics

| Cell | Today | Target |
|---|---|---|
| two blank lines; a blank line holding spaces; both orders of the two | invalid-result | withheld, one diagnostic, no line removed |
| `/* b */ /// c`, blank, `/// e`, blank, `#pragma` (fixture `two_runs`) | invalid-result after both removals | first withheld, second offered; the result with the first line kept compiles |
| one document with a withheld run, an ordinary run, and a `/* b */ /// c` + `/// d` run directly above a declaration | invalid-result | Fix All fixes the last two and leaves the first |
| a tab on the blank line | no fix offered | no fix offered (SHARED-FIX-015), with or without a directive |

The test implementer need not repeat every cell. The shared condition is pinned by `RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests` (comments above, content below, mode `Diagnose`, Fix All) and by the formatter's `BlankLineThatDirectiveNeedsTests`. RH8302 needs the issue's exact input (FC-034, with its `/// d` line: without that line nothing is reported and the test would pass for the wrong reason), both spec examples, one cell of each kind below the run (`#pragma`, `#if` with disabled text, `/// `, `//`, `/* */`, declaration), a run of two lines, `two_runs`, and the mixed document as Fix All, under LF and CRLF.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8302 code fix | must change: withheld by the existing check |
| Fix All | changes with it: the batch fixer registers per diagnostic, so the same guard applies |
| RH8302 analyzer | must stay: same reports, spans, and message |
| Formatter | must stay; not involved |
| `Reihitsu.Core` | must stay: the helper exists; it needs no second condition |
| Specs | RH8302-004 and SHARED-BLANK-011 as drafted, with *Internal choices*, 1 |
| `documentation/rules/RH8302.md` | must stay (`general-notes.md` covers a withheld fix) |
| Tests | must change |

## Refuse option

The requested change is the refuse option: the fix is withheld for the class by one call of an existing helper, with no new type or mechanism. The class is rare. Nothing cheaper exists; making the rewrite safe would mean moving a comment, which RH8302-004 rules out.

Declaring the shape unsupported does not help this issue: the RH8302 fix edits text and formats no node, so SHARED-FIX-010 would not withhold it, and the guard would still be needed. It is an option for the formatter's own use of the check; see *Output questions*, 1.

## Output questions

No case of the run's issue is in question. The withheld fix in front of a directive is demanded by SHARED-FIX-003; in front of a comment it is a refusal for a rare class and goes under `Review notes`.

**1 · Formatter · a `///` comment that documents nothing, behind a `/* */` comment on its line, with a blank line and a directive or comment below it** (escalation 10; not about the run's issue; named because `sdd/policy.md` asks for every such option to be named)

Input:
```csharp
class C
{
    void N(int a)
    {
        a++;

        /* b */ /// c

#pragma warning disable CS0168
        a--;
    }
}
```

Before (`main`): the formatter leaves the code unchanged and formats the rest of the file.

After, A (recommended): unchanged from today.

After, B: the shape is declared unsupported; the code is the input unchanged, and the whole file is left as it is.
```csharp
class C
{
    void N(int a)
    {
        a++;

        /* b */ /// c

#pragma warning disable CS0168
        a--;
    }
}
```
The CLI reports a line of the form `error: N.cs(7,17): unsupported syntax: <reason>. The file was left unchanged.` Code fixes that format a node holding this code, such as one that lays out the method, are no longer offered on it. It would be declared in a change of its own.

Why A: today's output is correct and stable, and the refusal would leave the rest of the file unformatted.

Special cases B would delete: the formatter's check that keeps such a blank line below a comment, and the one that keeps it below an opening brace.

Both sides of the boundary: with `/* b */` on a line of its own, or with `a--;` directly below the blank line, nothing changes under A or B. Where the `///` comment documents a declaration, the formatter moves it onto its own line today, and it would stay outside the shape.

For the lead: the span runs from the `/* */` comment through the first directive, comment, or disabled text below the blank lines, all in one token's leading trivia. It excepts a `/* */` that is trailing trivia, a line that ends in a `/** */` comment, and a `///` comment that documents a declaration. Common code refused: none known. The shared helper stays under B, because the RH5022, RH8302, RH7303, and RH7310 fixes still read it; only `KeptDocumentationComments.IsBlankLineBelowBraceRequiredForDirective`, the check in `RemoveBlankLinesAfterDocumentationComment`, and the exception sentence for FMT-BLANK-018 would go.

## Internal choices

1. **RH8302-004 says more than holds.** "It is offered for every reported run except one in which SHARED-BLANK-011 keeps a blank line" is false: a run whose blank line holds a tab is reported and gets no fix (SHARED-FIX-015; `apply-fix.sh`: `no-fix-offered`), and a document with a hiding carrier gets none either (SHARED-FIX-012). Recommendation: state only the refusal, "It is not offered for a run in which SHARED-BLANK-011 keeps a blank line; that run is still reported, and all of its lines stay." The visible behavior is the same. RH5022-004 carries the same "every ... except" sentence; correcting it in the same edit is optional.
2. **Withhold for the whole class, or only where a directive can be reached?** I agree with the lead's decision 2. The narrower check would have to follow `///` lines below the run and would sit beside the shared one (FC-015).
3. **The refusal is stated by its cause.** RH8302-004 points at SHARED-BLANK-011, which states the cause in terms the code decides by. No member that breaks is missing from it (question 12).
4. **How the provider takes the guard.** `BlankLineSpanRemovalCodeFixProviderBase` already does what this provider does by hand (whitespace-only check, text removal, batch Fix All, the equivalence key) and has the `CanOfferFix` hook RH5022 uses; with `removesRun: false` it deletes the reported span. Deriving from it or adding the call to the existing provider are both fine and give the same output. The first removes a private copy.

## Issue goals

- "Fix not offered for this input under LF and CRLF, a regression test covers it": keep.
- "Still offered where the declaration itself follows the blank line": keep.
- "Other shapes of this class should be covered by one check of the trivia, not listed one by one": keep; the check exists.

None dropped.

## Architecture findings

_None._ The decision has one owner; the RH8302 fix did not ask it.

## Follow-up candidates

1. **The RH3201 fix produces code that does not compile, by the same mechanism.** `sdd/policy.md`, *Follow-up filter*: damages user code (the result does not compile), so it qualifies as `issue`; no corpus hit.

   ```csharp
   class C
   {
       int _a;

       /* b */ /// c
       //
   #pragma warning disable CS0169
       int _x;
   }
   ```

   - Compiles today. `scripts/apply-fix.sh RH3201`: `invalid-result` under LF and CRLF; the fix removes the `//` line, and the `#pragma` below `/// c` is CS1040.
   - Class, all run: an empty `//` line and an empty `/* */` line fail, below `/* b */ /// c` alone and with a further `/// d` line. With `/* b */` on a line of its own, or without it, the result compiles.
   - Not an output question: SHARED-FIX-003 demands the withheld fix. `IsBlankLineRequiredForDirective` takes the start of the removed lines and the start of the content behind them as separate positions, so the existing check can answer it.
   - Not an adjacent fix of this run: another rule's component. It differs from the deferred entry `rh3201-fix-joins-detached-doc-comment.md`, whose result compiles.
   - No open issue turned up in a search for `RH3201` or `CS1040`.
   - Siblings that hold: the RH5023 fix leaves one blank line (`fixed`); the RH3102 fix is not offered with these comments in front of the `;`.
2. The spec author's candidate 1 (nothing reported below a one-line `/* b */ /// c`) reproduces, also behind code, as in `int _a; /* b */ /// c`. I agree with `register`. Once it is fixed, the guard of this run covers its fix too.
