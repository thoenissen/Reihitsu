Role: skeptic
Commit: 3f1bab6
Verdict: proceed

## Premise

Real. thoenissen/Reihitsu#2576 reproduces as filed, and its `Required output` follows from the unchanged SHARED-FIX-003 (first condition: a compile error the code did not have).

- **Caller:** the RH7004 code fix, offered by an IDE or `dotnet format`, single or Fix All. `RegisterCodeFixesCoreAsync` of `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider` looks at no skipped text. Fix All is `DocumentOrderFixAllProvider`, which asks the same `RegisterCodeFixesAsync` per diagnostic on the current document, so what registration withholds, Fix All withholds.
- **The input compiles:** `scripts/compile-fixture.sh` prints `ISSUE.cs == compiles`. The issue's source, unchanged, is the fixture.
- **The result does not:** `scripts/apply-fix.sh RH7004` prints `invalid-result (1 iteration(s))` under LF and CRLF, with the output the issue quotes.
- **SHARED-FIX-021 does not reach it:** the diagnostic is on `using` (`ISSUE.cs(5,9)-(5,14)`), a token of the code. That requirement says such a fix is still subject to SHARED-FIX-003, so the two do not contradict each other.
- The issue's sentence about `)` and the `,` is right only for `)`: in front of a `,` of the declaration, a skipped `]` or `in` gives a result that compiles (table below).

## Mechanism and candidates

**Mechanism:** the fix turns the `;` into `)` and puts a `{` behind it, so text the parser skipped while it read the declaration or looked for the next statement (the trivia of the declaration's tokens, up to and including the trailing trivia of its `;`) is then read inside the parentheses or where the embedded statement must start, and there the parser reports errors about it in most cells.

**Dispatch:** the two change sets of `TryCreateChanges` (statements move; empty block in front of code on the same line), and the gaps of `LocalDeclarationStatementSyntax` and of `BlockSyntax.Statements`. The parser gives skipped text to the trailing trivia of the token in front, so text in front of `using` belongs to the previous statement or the `{`, not to the declaration (known from the parser's rule, not printed; cell 7 below settles it).

**Sweep:** 390 fixtures in one run (20 positions and 17 tokens, plus line shapes and containers), each with `#pragma foo` above the token unless named otherwise. LF and CRLF agree in every cell. `parse-error` means the input itself has a visible error.

| Position of the skipped text | Result today |
|---|---|
| behind the `;`, a statement follows | **fails** for `)`, `]`, `,`, `:`, `=>`, `.`, `in`, and `) ]` |
| behind the `;`, the declaration is the last statement, `}` on a line of its own | **fails**, same tokens |
| behind the `;`, another using declaration follows | **fails**, same tokens (the first declaration) |
| behind the `;` of the second of two using declarations | **fails**, same tokens (the second; the first fix is harmless) |
| behind the `;` with a `//` comment behind the token; two skipped lines; `#warning foo` instead of `#pragma foo`; `await using` | **fails** for `)`, `]`, `,`, `:` |
| in front of the `;` (own line, and `) ;` on one line) | **fails** for `)`, `]`; own line also `in`, `) ]` |
| in front of a `,` of the declaration | **fails** for `)`, `) ]`; holds for `]`, `in` |
| block of a lambda, a local function, a getter, an `if`, or a switch section | **fails** (`)` behind the `;`) |
| behind the `;`, and `}` of the block on the line of the skipped text (`) }`) | holds: the empty block is written in front of the text |
| inside a block lambda of the initializer | holds for `=>`, `,`, `.`, `in`; `)`, `]`, `:` are `parse-error` |
| in front of the using declaration, also as the first statement of the block, also on its line | holds |
| between two moved statements, inside a block of one, behind the last one | holds; the text moves with its line |
| behind the `;` with a statement on the line of the skipped text | no fix offered today (RH7004-007) |
| between `await`, `using`, type, name, `=`, value, behind a `,`, inside an argument list | `parse-error` in every cell |
| `#pragma foo )`, the `)` on the directive's own line | holds: not skipped text (FMT-UNSUP-027) |

**The class does not depend on the `#pragma`.** Without it the input has one error, the fix is withheld by nothing in the provider (read, not run: `apply-fix.sh` refuses such an input), and the result has errors the input did not have, so SHARED-FIX-003 fails there too. Input and hand-applied result, compiled with `compile-fixture.sh`:

- `using var o = a;`, `)`, `o.Dispose();` on three lines: CS1513. With `using (var o = a)`, `)`, `{ o.Dispose(); }`: CS1002, CS1513, CS1525, CS0103.
- `using var o = a`, `);`, `o.Dispose();`: CS1003. With `using (var o = a`, `))`, `{ … }`: CS1002, CS1513, CS1525, CS0103.

## Breaking inputs

Failure classes: FC-003, FC-004, FC-006, FC-008, FC-016, FC-017, FC-031 (the summary of `TryCreateChanges` lists every refusal), FC-033, FC-034, FC-046 (`RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests` exists).

Matrices that apply: *Both sides of a removed token* and *Trivia in a gap*, for the `;`. Their comment, documentation-comment, and directive cells without skipped text are pinned by `RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests` (`NoFixIsOfferedForACommentInFrontOfTheSemicolon`, `NoFixIsOfferedForADirectiveInFrontOfTheSemicolon`, `DocumentationCommentInFrontOfTheSemicolonWithholdsTheFixInEveryDocumentationMode`, `ACommentBehindTheDeclarationWithholdsTheFix`, `DocumentationCommentBehindTheUsingDeclarationWithholdsTheFixInEveryDocumentationMode`, `FixIsOfferedForAPragmaWarningDirectiveWithoutRestoreAmongTheFollowingStatementsUnderBothLineEndings`). *Parents of the handled node*: a using declaration outside a block has no fix (RH7004-005); the containers above fail alike, so one is enough.

No existing RH7004 test holds skipped text (searched for `skipped` and `#pragma foo`). `SkippedTextCodeFixVerifier` runs LF and CRLF, the modes `Diagnose` and `Parse`, single fix and Fix All, and takes inputs with a visible error (`compiles: false`).

Must be withheld, test "none found" for each:

1. The issue's input; the same with `]`.
2. Skipped `)` behind the `;` of a declaration that is the last statement.
3. Skipped `)` in front of the `;`.
4. Skipped `)` in front of a `,`: `using System.IDisposable o = a` / `#pragma foo` / `)` / `, p = a;`.
5. `await using var o = b;` with skipped `)` behind it.
6. The issue's input without the `#pragma` line (input with a visible error).

Must stay offered, and compile, test "none found" for each; these are the other side of the boundary:

7. Skipped `)` in front of the using declaration:

```csharp
class C
{
    void M(System.IDisposable a)
    {
        a.ToString();
#pragma foo
        )
        using var o = a;
        o.Dispose();
    }
}
```

   gives `using (var o = a)` / `{` / `    o.Dispose();` / `}` below the unchanged `)`.

8. Skipped `)` between or behind the moved statements. `using var o = a;` / `o.Dispose();` / `#pragma foo` / `)` gives

```csharp
        using (var o = a)
        {
            o.Dispose();
#pragma foo
            )
        }
```

Fix All, test "none found":

9. Two using declarations with the skipped `)` behind the first: only the second is fixed. `using var o = a;` / `#pragma foo` / `)` / `using (var p = a)` / `{ p.Dispose(); }` compiles.
10. The skipped `)` behind the second: only the first is fixed. `using (var o = a)` / `{ using var p = a;` / `#pragma foo` / `)` / `p.Dispose(); }` compiles.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7004 analyzer | must stay: the diagnostic is still reported |
| RH7004 code fix | must change: no action for cells 1 to 6; must stay for 7 and 8 |
| RH7004 Fix All | must stay as code; its result follows from registration (9, 10) |
| `ReihitsuCodeFixProviderBase` (SHARED-FIX-021) | must stay: `DiagnosticOnATokenKeepsItsFix` and `DiagnosticOnATokenWhoseTriviaHoldsSkippedTextKeepsItsFix` pin that a fix on a token stays offered |
| Formatter, CLI | not involved: `format.sh --check` on the input prints `unsupported syntax: text the parser skips. The file was left unchanged.` |
| `Reihitsu.Core` | not involved; holds no shared check for this |
| Rule page `RH7004` | not involved: `general-notes.md` covers a diagnostic without a fix |
| `sdd/specs/analyzer/RH7004.md` | see *Internal choices* 2 |
| Tests | must change: cells above |

**Siblings (FC-016):** the same shapes (`#pragma foo` and `)` next to the tokens each fix edits) were run for RH3004, RH3102, RH3104, RH3106, RH3108, RH5121, RH5122, RH5405, RH5406, RH5407, RH5409, RH5410, RH5411: every offered fix gives a result that compiles. RH5412 to RH5415 and RH7501 offer none. RH3002, RH3202, RH3205, RH3206, RH3207, RH3209, RH3210 had no fixture that parses, so nothing is established for them.

## Refuse option

The requested change is the refuse option: the fix is withheld by one syntactic check, with no new type or mechanism. The class is rare: an input holds a stray token, and the formatter already refuses it (FMT-UNSUP-027), so there is no further shape to declare and no special case to delete. Making the fix work instead would need a prediction of how the parser reads the text in its new place; not an option under `sdd/policy.md`.

## Output questions

_None._ The unchanged SHARED-FIX-003 demands every failing cell, and withholding the few harmless cells inside the boundary below is a refusal for a rare class.

## Internal choices

1. **Where the boundary runs.**
   - A: skipped text in the trivia of any token of the using declaration, its `;` with trailing trivia included. It is the cause the failing cells share, and it covers all of them. It also withholds harmless ones: `) }` on one line, `]` or `in` in front of a `,`, and text inside a block lambda of the initializer.
   - B: only the cells that fail. That needs the token kind and the nesting, which is a model of the parser.
   - C: anywhere in the enclosing block. It also withholds cells 7 and 8, which are safe.
   - Recommended: A. Because the declaration does not own skipped text in front of its `using`, A keeps cell 7 without a further condition.
2. **Whether the RH7004 spec records it.** `sdd/policy.md`, *Code-fix coverage*, says a class of inputs a fix deliberately leaves to manual correction is recorded in the rule's spec; RH5119-004 does so for the same cause. RH7004-004 says the fix MUST replace the declaration, and RH7004-005 to RH7004-007 list the refusals; none names this one. Recommended: one clarifying requirement in `RH7004.md` that states boundary A, which the bug-fix lane admits (`squad/lanes.md`: spec author for a clarification) and for which nothing visible is open. The alternative, tests tagged only with SHARED-FIX-003, leaves the harmless cells A withholds undocumented.
3. **An existing helper.** `ReihitsuFormatter.FindUnsupportedSyntax` on the declaration would also refuse for every other unsupported shape, so it is broader than the cause. The checks for skipped text that exist are private to their owners (`squad/deferred/skipped-text-look-copies.md`); each looks at a gap or at one trivia list, none at a whole node outside the formatter. Roslyn's `SyntaxNode.ContainsSkippedText` answers for a node in one property; whether it also counts what the parser skips inside a documentation comment was not checked, and FMT-UNSUP-027 does not count that.

## Issue goals

"Done when" holds as written and is kept; it names one input, so it is narrower than the class. Recommended: cover cells 1 to 6 and 9 to 10 instead of that input alone. No visible output is in question.

## Architecture findings

_None._ A further private look for skipped text adds a place to the cleanup entry `squad/deferred/skipped-text-look-copies.md`; it causes no defect.

## Follow-up candidates

_None._
