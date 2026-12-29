Role: skeptic
Commit: 2fa82b8
Verdict: proceed

No output question. Two corrections to the spec text (*Internal choices* 1 and 2) and one constraint on Fix All (*Breaking inputs*, defect 1) come before the tests.

## Premise

Real and reachable. `LambdaAlignmentContributor` moves an anonymous method's block to `async`, otherwise `delegate`, and `LineBreakContainedBlockRewriter` puts its braces on lines of their own; RH5205 registers only the two lambda kinds. The callers are the analyzer in a build or an editor and the IDE code fix.

The maintainer's answers settle the rule, its boundary, and its anchor. The issue comment's example (block under `static`) contradicts FMT-INDENT-031 and answer 2 and is not followed.

How the statements below were checked: with repository scripts, and, where marked *(trial)*, with a throwaway copy of RH5205 in a separate worktree outside the repository, now deleted, that also handled anonymous methods as RH5207-001 and -002 state. It is no implementation to follow.

- **Formatter parity (FC-013, FC-014): no conflict found.** `scripts/format.sh` on 37 multi-line anonymous methods, all with the brace on the line of `delegate`, in every parent listed below, was stable on the second pass, and its output is clean under the condition of RH5207-001 *(trial)*, LF and CRLF. No kept shape was found that the rule would report (SHARED-DIAG-010).
- **Fix convergence (FC-007):** the same file, fixed one diagnostic at a time *(trial)*, converged after 36 iterations (the nested one is laid out with the outer one) without an invalid result, and RH5204 reports nothing in the result. The three methods with a line break behind a modifier were assigned to a discard, which does not compile (CS8183); a test needs a typed target.
- **C# 10 interpolation:** the spec author's reason holds; a block that spans lines there is already CS8967, so RH5207 needs no counterpart of RH5206-004.

## Mechanism and candidates

_N/A._

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-007, FC-008, FC-013, FC-015, FC-019, FC-020, FC-021, FC-026, FC-027. Existing tests: `AnonymousMethodAlignmentTests` and `AnonymousMethodHoleAlignmentTests` pin the formatter's layout. For the RH5207 analyzer and fix: none found.

**Defect 1 — Fix All when two blocks share a line (FC-008, SHARED-FIX-002).** RH5205 uses `WellKnownFixAllProviders.BatchFixer`. Copying that breaks SHARED-FIX-002 when an anonymous method starts on the line of another one's closing brace: both fixes are computed from the old columns, the first moves the second `delegate`, and the second brace stays misplaced. Shown on `main` with RH5205 through a temporary test with `NumberOfFixAllIterations = 1`: "Fix all in document. Expected '1' iterations but found '2' iterations".

```csharp
using System;

internal class S
{
    private void Run(Action a, Action b)
    {
        Run(() =>
        {
            Console.WriteLine();
        }, () =>
        {
            Console.WriteLine();
        });
    }
}
```

With `DocumentOrderFixAllProvider`, which RH5206 already uses, the same test passed *(trial)*. The class, by where the second diagnostic stands relative to the first:

| Member | `BatchFixer` | Needed |
|---|---|---|
| on a line of its own in another statement | holds | boundary |
| nested in the block of the first | holds (RH5205's `GetFixAllScenario`) | yes |
| behind the closing brace of the first: next argument | fails (run) | yes |
| behind the closing brace of the first: chain (`}).Where(delegate …`), conditional branch, collection element | same mechanism; not run separately with Fix All | one of them |

**Defect 2 — a brace behind the last line of a comment that spans lines, standing in the anchor's column (FC-021, SHARED-COMMENT-012).** It must be reported whatever column it reaches. The spec's example `e` puts that brace in another column than the anchor, so it does not show the case. RH5205's condition (`CommentPositionUtilities.GetLineStartColumn`) misses it. Both members are needed; in both, the brace stands exactly in the column of `delegate`:

```csharp
        Func<int> before = delegate
        /* c
         d */              {
                               return 1;
                           };
        Func<int> tail = delegate /* c
         d */            {
                             return 1;
                         };
```

- `before`: the comment is in the brace's leading trivia. The lambda twin is not reported by RH5205 (`--diagnostics-only`, LF and CRLF). `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail` recognizes it.
- `tail`: the comment is in the trailing trivia of `delegate`, and `IsBehindMultiLineCommentTail` returns false *(trial: not reported)*.

For both, no fix is offered (FMT-UNSUP-026).

**Parents of the node** (brace on the line of `delegate`; each was formatted and fixed as above): field value, property initializer, expression body, `+=`, constructor argument, argument, chain links, conditional branches, switch-expression arm, parenthesized and cast operand, collection element, collection and array initializer element, query clause, lambda body, `??`, `??=`, tuple element, `foreach` and `while` header, `return` in a method and in a switch section, `yield return`, constructor initializer, primary-constructor base argument, a hole of `$"`, `$@"`, and a single-line and a multi-line raw string, and nested in another anonymous method. No parent changes the decision. Enough for tests: declaration value, argument, chain link, hole of an interpolated string, nested.

**Modifiers:** none; `static`; `async`; `static async`; `async static`; and a line break behind a modifier (`static⏎delegate {`, `async⏎delegate {`), which the fix joins and still converges.

**Form** (boundary of RH5207-002): braces on one line, with and without statements, on the line of `delegate` and below it: not reported. `{ return 1;⏎}`, `{⏎return 1; }`, and a line break only inside a string or a comment: reported; the fix puts both braces on lines of their own.

**Trivia in the gap in front of the brace, and on its line.** Results with `delegate` *(trial)*, LF and CRLF:

| Input | Reported | Fix |
|---|---|---|
| `delegate // c⏎{`, misplaced brace | yes | offered |
| comment on a line of its own between them, misplaced brace | yes | offered; the comment line moves to the anchor, with a blank line above it, as the formatter writes it |
| `/* c */ {` starting the line in another column | yes | offered; the line moves as a whole |
| `delegate {` with `/* c */` in front of `delegate` on that line | yes | withheld (SHARED-FIX-017) |
| comment behind the closing brace (`} /* c */;`, `}; // c`), or behind a statement in the block | yes | offered |
| `#pragma` line, or `#if X` / `#endif`, with and without disabled text, between `delegate` and `{` | yes | offered; the directive and the disabled text stay as written |
| `#if X⏎{⏎#else⏎{⏎#endif` | yes | offered; only the active brace moves |
| `#pragma` or `#if` … `#else` … `#endif` inside the block | yes | offered; disabled text stays as written |
| `#region` inside the block | yes | withheld (SHARED-FIX-010) |

**Syntax errors:** a missing brace has no line, so RH5207-001's condition does not hold and nothing is reported; RH5417 has that guard, RH5205 has none.

**Metadata:** `AnalyzerPackageMetadataTests` compares each message with its title. The accepted RH5207 texts differ, as RH5205's do, so RH5207 belongs in that test's list of intended differences next to RH5205. Title, rule-page heading, and README row are pinned there already.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | RH5207 new; RH5205 and RH5417 must stay |
| Code fix, Fix All | new; Fix All in document order (defect 1) |
| Formatter | output must stay |
| `Reihitsu.Core` | not needed for the behavior; see *Architecture findings* |
| Resources, package README, rule page, RH5204 and RH5205 pointers | must change (README, page, and pointers done) |
| CLI, Playground | not involved beyond listing the rule |

## Refuse option

- **No rule:** no cost, but the maintainer decided against it (answer 1).
- **A rule without a fix:** saves one provider of RH5205's size, but the formatter already produces the layout, and the maintainer chose a fix.
- The construct is rare: no anonymous method in this repository's `src/` or in `thoenissen/Scruffy` (`0a4f3f0`).
- **Declaring a shape unsupported:** not an option. A comment or directive between `delegate` and its brace has no special case in the formatter or in the fix that a declaration would delete.

## Output questions

_None._ The one-line block below `delegate` follows answer 2. The comment and directive cases above follow SHARED-COMMENT-011, SHARED-COMMENT-012, SHARED-DIAG-008, SHARED-FIX-010, and SHARED-FIX-017.

## Internal choices

1. **RH5207-001 states its boundary as a list that misses a member.** Its two bullets, "both ways of missing that place", are "on the line on which the token in front of it ends" and "starts a later line in another column". The brace behind a comment tail (defect 2) is on a later line and does not start it, so neither bullet covers it; only the reference to SHARED-COMMENT-012 does. Recommendation: state the cause — the brace does not start its line, which includes a brace behind the last line of a comment that spans several lines, or it starts its line in another column — and put `before` or `tail` in the anchor's column into the example.
2. **Directives are not mentioned.** SHARED-DIAG-008 gives one output: reported, and the fix is offered, because it leaves the directive, its line, and the excluded code in place. Recommendation: add SHARED-DIAG-008 to `Uses`, with one sentence and one example in RH5207-004.
3. **Fix All.** Recommendation: add SHARED-FIX-002 to `Uses` and give RH5207-004 the example of two anonymous methods as neighbouring arguments, so the choice of provider rests on a requirement.
4. **"Exactly one of the two rules judges each block"** (RH5207-002 `Why`, change doc) is too strong: before C# 11, RH5417-005 leaves a one-line body in a non-verbatim interpolation unreported, so neither rule reports it. Recommendation: say "at most one of the two rules reports it".

## Issue goals

- The issue comment's example with the block under `static`: drop. Its own text, FMT-INDENT-031, and answer 2 say `delegate`. The visible output is decided.
- "Whether to add it, one rule or two": answered. No other goal to change.

## Architecture findings

**The anchor of an anonymous function has two owners.** `LambdaAlignmentContributor.GetAnchorToken` (three private overloads, the anonymous method among them) decides it for the formatter, and `RH5205…Analyzer.GetAnchorToken` (two private overloads) repeats it for lambdas. An RH5207 analyzer with its own overload adds the third copy of the anonymous method's part of the rule. They agree today; no input shows them disagreeing. `Reihitsu.Core` has no helper for it. Options:

- one method in an existing `Reihitsu.Core` class, read by the contributor, RH5205, and RH5207: about 25 lines moved, fewer in total, no new type, no output change; or
- a private copy in RH5207, with the structure handed over as a cleanup for the deferred register.

Recommendation: the first, because the narrow way itself adds a copy (`findings.md`, *Change the structure in this run*).

## Follow-up candidates

1. **RH5205's Fix All needs two applications** for the input under defect 1, against the unchanged SHARED-FIX-002. It damages no code: the first application leaves the second block misplaced, and a second one corrects it. No corpus hit. Replacing the provider in that one line made the input pass, with RH5205's existing tests still green *(trial)*, so it is small enough for an adjacent fix with one test in this run; otherwise it goes to the deferred register.
2. **RH5205 does not report a brace behind a comment tail in the anchor's column** (`before` above with `() =>`), against SHARED-COMMENT-012. It damages no code, and the formatter refuses the file. No corpus hit: deferred register, next to `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`.
