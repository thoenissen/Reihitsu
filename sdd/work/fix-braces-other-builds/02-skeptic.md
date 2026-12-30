Role: skeptic
Commit: 82e126b11c0f1e590db35484f7748ed3e193217a
Verdict: proceed

The requirement holds: on 39 fixtures, the three conditions refuse every body whose braces break or change another build, and keep the fix where they change none. Two amendments are asked for, both without a visible output in question: the removed SHARED-FIX-008 example has a live replacement (*Internal choices*, 1), and the change doc misses one visible consequence (*Internal choices*, 2).

## Premise

Real. The code fixes of RH5405, RH5406, and RH5407 reach it: `StatementBracesCodeFixProviderBase.TryCreateChanges` checks directives only between header and body, and split pairs (`SplitsDirectivePair`); an `#if` behind the body, a group wholly inside it, and a group in the header are not checked.

`scripts/apply-fix.sh RH5406 <dir>`, LF and CRLF, on the issue's input: `fixed (1 action(s), 1 iteration(s))`, the new `}` in front of `#if X`. With `X`, the `else` then belongs to `if (a)`.

The change is a further withholding case against today's SHARED-BRACE-002/003, so the lane and the change doc are right. SHARED-BRACE-003 showed the opposite result for a group in an argument list; no change doc records that example as a maintainer answer.

## Mechanism and candidates

The fix places its two braces from one build's tokens, and a conditional directive between the owner's first token and the token behind the body can put another build's code there, which ends the header earlier, moves the body's end, or continues the body.

Dispatch: `TryGetOwnerTokens` (`IfStatementSyntax`, `ElseClauseSyntax`). For the directive behind the body, the dispatch is every `StatementSyntax` that ends with an embedded statement (`while`, `for`, `foreach`, `foreach` with a deconstruction, `using`, `lock`, `fixed`, `if`, `else`), plus `try`; `else`, `catch`, and `finally` are the only tokens that continue a finished statement. `do`, `switch`, a block, and a lambda end in a token of their own.

How the cells were checked (fixtures outside the repository, deleted): `scripts/apply-fix.sh` for the three rules; `scripts/format.sh --force` on the inputs, then `--diagnostics-only` to see which bodies stay unbraced; then every fixed result and its input reduced to the plain code of the four builds none / `X` / `Y` / `X` and `Y`, compiled, formatted, and compared.

- **Formatter and draft agree in 39 of 39 fixtures**: the formatter leaves unbraced exactly the bodies SHARED-BRACE-004 withholds. Formatting is stable on the second pass.
- **No cell that keeps the fix differs in any of the four builds**; every one still compiles.
- **Every cell with a continuing `else`, `catch`, or `finally` directly behind the body, or an `else` removed inside it, differs** in the build that has it: `else` cells change meaning; `try` cells fail with CS1513 (and CS1002, CS0119 for an added `catch`).

## Breaking inputs

Classes that reach the change: FC-001, FC-002, FC-003, FC-005, FC-008, FC-015, FC-016, FC-020, FC-026, FC-027. FC-046: the existing directive-pair scan already runs over the root per diagnostic, so a scan of the body is no worse; the walk from the last token upward is needed only once an `#if` is found behind the body.

Existing tests in the RH5405 to RH5407 analyzer test classes pin only: a directive between header and body, a group split by one brace (`NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody`, `...ThatStartsInFrontOfTheBody`, `...ThatEndsBehindAnElseBody`), and `#pragma` pairs. For every cell below: none found in the code-fix tests.

`W` = withheld, `O` = offered. Today, the fix is offered in every cell, unless noted. `E` stands for `#if X` / `else` / `M(b, a);` / `#endif` directly behind the body.

| Cell | Rule | Expected |
|---|---|---|
| Issue input; the same with a `// c` behind the body and a comment line in front of the `#if`; the same with `#pragma warning disable CS0618` in front of the `#if` | RH5406 | W |
| Body ends in an `else if` without `else` (`if (b) {…} else if (a == b) {…}`), then `E` | RH5406 | W |
| Body is `while`, `for`, `foreach`, `foreach (var (x, y) in ys)`, `using (d)`, `lock`, or `fixed` around `if (b) M(a, b);`, then `E` | RH5406 | W for the outer body, O for the inner RH5405 body on its own line |
| Body is `if (a == b) M(b, b); else while (b) if (b) M(a, b);`, then `E` | RH5406 | W |
| `try` with `catch`, then `finally` in `#if X`; then a further `catch` in `#if X`; `try` with `finally`, then `#if X M(b, b); #endif` | RH5406 | W |
| `try` as the body of an `else` whose `if` has braces, then `finally` in `#if X` | RH5407 and RH5406 | W |
| Body ends in an `if`, then an empty `#if X` / `#endif` | RH5406 | W |
| Body ends in an `if`, in the branch of a group that starts in front of it: `#else` holding a nested `#if Y` | RH5406 | O |
| The same group, then a second group `#if Y` behind its `#endif` | RH5406 | W |
| The same group, with a nested `#if Y` / `else` / `#endif` directly behind the body | RH5406 | W |
| Body ends in an `if`, only a `#pragma` behind it | RH5406 | O |
| Body ends in the last token of a block (`while (b) { if (a) {…} }`), of a `switch`, of a `do … while (a);` around an `if`, or of a call whose lambda holds a `try`; an `#if` behind it | RH5406 | O |
| Top-level statements, the `#if` in front of the end of the file: body `if (b) {…}` / body `while (b) {…}` | RH5406 | W / O |
| Group in a lambda block in an argument; `#elif` and `#endif` in the block of a `lock` | RH5406 | W |
| `if (b) M(a, b); else` / `#if X M(b, b); #endif` / `M(b, a);` as the body of `if (a)` | RH5406 | W |
| Group in the condition, body on the header's last line; group in the condition of an `else if` | RH5405 | W |
| `#if X M(b, b); #endif` in front of the `if`; `#if X else #endif` in front of an `if` that follows another `if` | RH5405 | O |
| Body of the last `else if`, or of the last `else`, with an `#if` behind it | RH5405, RH5407 | O |
| `if (a) if (b) M(a, b);` on one line, then `E` | RH5405 | W for both bodies, see *Internal choices*, 2 |

Line endings: each `W` and `O` value is the same under LF and CRLF today. Fix All: one document that holds a `W` body next to at least two `O` bodies, one of them inside the `W` body.

Tests to change besides those the spec author lists: `NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody` (RH5406) can no longer fail for its own reason, since SHARED-BRACE-004 withholds the fix with uniform line endings too. Its value is pinned for SHARED-FIX-008 by the RH7107 tests below, so recommend removing it rather than retagging it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5405, RH5406, RH5407 | must stay: spans and messages |
| Code fix `StatementBracesCodeFixProviderBase` | must change |
| Fix All (batch fixer) | follows from the registration; needs a test |
| Formatter `ControlFlowBraceTransform` | output must stay; code moves with the lead's decision 5 |
| `ReihitsuFormatter`, node-level entry points | output must stay; its two uses of `ReihitsuFormatterHelpers.StartsConditionalGroup` follow the move |
| `Reihitsu.Core` | must change (decision 5); `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary` is already there |
| Rule pages, resources, CLI | not involved |
| Specs | SHARED-BRACE-002 to -004; SHARED-FIX-008 example, see *Internal choices*, 1 |

## Refuse option

The requested change is the refuse option: the fix is withheld for the class by a cheap check, and the class is rare, since every member already violates RH5405, RH5406, or RH5407.

Declaring the shape unsupported — a conditional directive between the first token of a statement with an unbraced body and the body's last token, or an `#if` directly behind such a body that ends in an `if` or a `try` — is not open: the maintainer declined it for a conditional group inside an unbraced body (`brace-embedded-statements.md`, *Alternatives considered*), and answered for further shapes that only the body stays unbraced. It would also not remove the check from these fixes, which never call the formatter.

A narrower change, only the `#if` behind the body as the issue asks, saves one condition and leaves proven damage: removing an `else` inside the body changes the build with `X`. Not recommended.

## Output questions

_None._ Every visible change withholds a fix for a rare class, and the recorded answer *What cannot be formatted safely is not formatted* gives the same outcome for each.

## Internal choices

1. **The SHARED-FIX-008 example needs a replacement, and one exists.** The spec author's reason for removing it without one (internal choice 4, the lead's decision 4) does not hold: accessor moves are not withheld for a balanced conditional pair (SHARED-ORDER-006). RH7107 moves a `get` in front of a `set` whose body holds `#if NEVER` / `_a = 1;` / `#endif`, and is withheld when the line break behind `_a = 1;` differs. Both sides are pinned with the tag SHARED-FIX-008 in `RH7107PropertyAccessorsMustFollowOrderAnalyzerTests` (`FixMovesTheGetAccessorInFrontOfASetAccessorWithDisabledTextInItsBody`, `NoCodeFixWhenDisabledTextOfTheCrossedAccessorHoldsAnotherLineBreak`). Without an example, the words "or inside disabled text" for moving fixes have none left. Recommend: use this input as the example, in both variants. Alternative: leave the statement without an example.
2. **Name one more consequence in the change doc.** For `if (a) if (b) M(a, b);` on one line with `E` behind it, today's RH5405 fix braces both bodies in two steps:

   ```csharp
           if (a)
           {
               if (b)
               {
                   M(a, b);
               }
           }
   ```

   Afterwards no fix is offered for either body: the outer one by SHARED-BRACE-004, the inner one by SHARED-BRACE-003 (other code in front of its `if`), whose obstacle the outer fix used to remove. Input 3 of the change doc shows only the two-line form, where the inner body keeps its fix. Recommend one sentence there. The requirements already decide it.
3. **SHARED-BRACE-004 says FMT-STRUCT-003 "states three such conditions".** For an `if` or `else` body, a conditional directive between the header and the body is a fourth, which SHARED-BRACE-003 decides with the same result. Recommend one clause that says so; no output differs.

Boundary check (question 12): the requirement is stated by its cause and refers to the one list in FMT-STRUCT-003; no member was found that the cause covers and the conditions leave out.

## Issue goals

- "SHARED-BRACE-003 states the case" — change: a requirement of its own is fine, no visible effect.
- The scope "an `#if` directly behind the body" — widen to all three conditions, as the draft does. It changes visible output only by withholding more fixes in the rare class.
- Purpose, no fix alone or with Fix All, and tests for it — keep.

## Architecture findings

The one the spec author reported is confirmed; no further one. The shared decision has three parts: a conditional directive from behind the owner's first token through the body, the body's ending in an `if` without `else` or a `try`, and an active `#if` in front of the next token. The last has a second source in the formatter only, `FormattingContext.IsRootFollowedByIfDirective`, for a root that ends with the body; the fixes always see the whole document. The `while (…) ;` condition does not concern the fixes.

## Follow-up candidates

_None._ The one other fix found that puts a closing brace behind statements it does not lay out, RH7004, was run on a last statement `if (b) {…}` with `#if X else {…} #endif` behind it: no fix is offered (RH7004-007).
