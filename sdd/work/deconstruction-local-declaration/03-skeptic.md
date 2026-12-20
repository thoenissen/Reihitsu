Role: skeptic
Commit: 0c09772
Verdict: proceed

Read: thoenissen/Reihitsu#1095 (no comments), `00-lead.md` (maintainer answers batch 1: Q1 B, Q2 B; decisions 1–4), `01-spec-author.md`, `02-spec-author.md`, the change doc `sdd/changes/2026-12/deconstruction-local-declaration.md`, and the spec diff against `origin/main`. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Premise

The issue is real, and the CLI and the analyzers both reach it. I checked it on 0c09772; the spec author's commits change no code.

- **Callers.** Whole-document formatting reaches the case through the CLI (`scripts/format.sh`). RH5029 and RH5021 report in any build, and their code fixes run on what they report.
- **Fixture** `/tmp/sk/issue/Issue.cs`, the input of thoenissen/Reihitsu#1001 Q1:
  ```csharp
  class C
  {
      void M(int a, (int, int) t)
      {
          a++;
          var (b, c) = t;
          var d = b + c;
          M(d, t);
      }
  }
  ```
- **`scripts/format.sh` output:** `a++;` / `var (b, c) = t;` / blank / `var d = b + c;` / blank / `M(d, t);`.
- **`scripts/apply-fix.sh --diagnostics-only RH5029`:** `Issue.cs(7,9)-(7,12): RH5029`, which is `var d`, under LF and CRLF.
- **`scripts/apply-fix.sh --diagnostics-only RH5021`:** `Issue.cs(8,9)-(8,10): RH5021`, which is `M`.

**Why this happens today.** RH5029, RH5021, and the formatter each decide by whether a node is a `LocalDeclarationStatementSyntax`, or has kind `SyntaxKind.LocalDeclarationStatement`. A deconstruction is an `ExpressionStatementSyntax` that holds an `AssignmentExpressionSyntax`:

- `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind`, lines 82 and 109;
- `RH5029…Analyzer`: it registers only `SyntaxKind.LocalDeclarationStatement`, and its `IsRelevant` checks `is not LocalDeclarationStatementSyntax`;
- `RH5021…Analyzer.IsRelevant`: `is LocalDeclarationStatementSyntax && Expression is AssignmentExpressionSyntax == false`.

The behavior is a matter of decision, not a regression, and #1001 Q1 decided it.

**The repository's own code already writes deconstructions as declarations.** A regex scan of `src/` and `tests/` (`/tmp/sk-tools/scan.py`, a heuristic) found about 567 deconstruction declarations. It found none in real repository code whose neighbours would newly need a blank line; every hit sits inside a test-fixture string. The self-hosting scan should therefore not gain RH5029 or RH5021 violations. This is a heuristic; the CI self-hosting workflow is the proof.

## Mechanism and candidates

_N/A_ — this is a behavior change, not a bug.

These are the shapes that decide the inputs, taken from the syntax, not from the issue:

- **Statement lists.** Only statements whose parent is a `BlockSyntax` or a `SwitchSectionSyntax` are judged. This holds for the analyzer base's `IsWithinStatementList`, for `BlankLineStatementSpacingRewriter`, and for `LineBreakBlockRewriter`.
- **Left side.** The deconstruction is an `ExpressionStatementSyntax` → `AssignmentExpressionSyntax` (`SimpleAssignmentExpression`). Its left side is one of:
  - a `DeclarationExpressionSyntax` with a `ParenthesizedVariableDesignationSyntax`;
  - a `TupleExpressionSyntax` whose `ArgumentSyntax` elements are `DeclarationExpressionSyntax`, nested `TupleExpressionSyntax`, or other expressions.

## Breaking inputs

**Failure classes that reach the change:**

| Class | How it reaches the change |
|---|---|
| FC-002 | The qualifiers "simple assignment", "on its left side", and "as an element, directly or inside a nested tuple" |
| FC-003 | Both sides of the left-side boundary, and both slots: the statement in question and the statement in front of it |
| FC-013 | Analyzer and formatter parity |
| FC-015 | Three statements of the predicate (see *Architecture findings*) |
| FC-016 | The line-break phase is a second consumer of the policy |
| FC-019 / FC-020 / FC-021 | Trivia in the gaps in front of and behind the deconstruction |
| FC-027 | Multi-line form, nested tuples, and parents |
| FC-010 / FC-017 | LF and CRLF, and a second pass |
| FC-031 | XML summaries of `BlankLineSpacingPolicy`, `BlankLineStatementSpacingRewriter`, and the two analyzers that speak of a "local declaration statement" |
| FC-046 | A new walk over the left side on the analyzer path |

**Matrices that apply:**
- *Parents of the handled node* (the handled node is a new kind of statement for these rules).
- *Trivia in a gap* (the gaps where a blank line is now inserted).
- *Cost on the analyzer path* (a walk or recursion over tuple elements).
- *Picking the last element* does not apply.

**Coverage today.** No existing test pins any deconstruction cell for RH5029, RH5021, FMT-BLANK-002, or FMT-BREAK-006. `rg` over the RH5029 and RH5021 analyzer and formatter tests, `BlankLineRequirementTests`, `RequiredBlankLineBehindDirectiveTests`, and `BlankLineSpacingPolicyTests` finds only `LocalDeclarationStatement` inputs. So every candidate below is **none found**, except where noted.

### Left-side axis (SHARED-BLANK-009)

Each shape is needed in both slots: as the statement after `a++;` (RH5029 and FMT), and as the statement in front of `M(…);` (RH5021 and FMT). All of them compile (`scripts/compile-fixture.sh /tmp/sk` → `/tmp/sk/shapes/Shapes.cs compiles`).

| # | Input | Counts as a declaration |
|---|---|---|
| L1 | `var (b, c) = t;` | yes |
| L2 | `(int e, int g) = t;` | yes |
| L3 | `(var h, f) = t;` (mixed, Q1 B) | yes |
| L4 | `var (_, _) = t;` (Q2 B) | yes |
| L5 | `(var _, f) = t;` and `(int _, f) = t;` (decision row 2) | yes |
| L6 | `(f, (var i, _)) = n;` (declaration in a nested tuple) | yes |
| L7 | `(f, var (i, j)) = n;` (a declaration expression with a parenthesized designation as a tuple element; not in any spec example) | yes |
| L8 | `var (k, (l, m)) = n;` (nested designation) | yes |
| L9 | `var (b, c) = (d, e) = t;` (chained; the outer left side declares) | yes |
| L10 | `(a, f) = t;`, `(_, _) = t;`, `(a, (f, _)) = n;` | no |
| L11 | `(_arr[M(out var x)], f) = t;` (a declaration expression inside a left element, not as one) | no, by the "as an element" qualifier (FC-002) |
| L12 | `(a, f) = (M(out var y), 1);` and `a = M(out var z);` (the declaration is on the right side) | no (decision row 1) |

### Position axis (*Parents of the handled node*)

Checked today with `/tmp/sk/lab/Lab.cs` and `/tmp/sk/top/Program.cs`, both through `scripts/format.sh`:

- **P1 — method block:** the issue input above.
- **P2 — switch section:** the deconstruction as the first statement (not checked) and after another statement (reported).
- **P3 — labeled statement** (`L: var (b, c) = t;`, which compiles; a labeled local declaration statement does not). Today the formatter writes `L: var (b, c) = t;`, then a blank line, then `var d = b + c;`, and RH5029 reports `var d` at (7,9). SHARED-BLANK-009 gives the same output after the change, because a labeled statement is not an expression statement. Pin it on both sides (see *Internal choices*).
- **P4 — embedded statement** (`if (x) var (e, f) = t;`, which compiles): not checked (SHARED-STMT-002). Today the formatter wraps it in braces, so it becomes a block's first statement.
- **P5 — top-level statements:** not checked (SHARED-STMT-002). The formatter leaves `var (a, b) = t;` between two calls unchanged today.
- **P6 — lambda block inside an object initializer:** covers the SHARED-STMT-007 column of the RH5029 fix, with first token `(`. Its local-declaration analog is pinned by `VerifyDiagnosticWhenLocalDeclarationInsideObjectInitializerIsNotPrecededByBlankLine`.
- **Form:** single line, and multi-line. Both multi-line shapes compile:
  ```csharp
  (var o,
   var p) = t;
  var (q, r) =
      t;
  ```

### Trivia axis (*Trivia in a gap*)

This covers the gap in front of the deconstruction, whose first token is `(` or `var`, and the gap behind its `;`:

- **T1** `/* c */ (int e, int g) = t;` with the comment on the same line, and `// c` on its own line above.
- **T2** `#if DEBUG` … `#endif` directly above: the SHARED-STMT-003 exemption, on both sides.
- **T3** `#pragma warning disable` plus a comment above. The analog for local declarations is pinned by `RequiredBlankLineBehindDirectiveTests.BlankLineBeforeLocalDeclarationGoesBehindPragmaInFrontOfComment` and `…BlankLineBehindLocalDeclaration…`.
- **T4** An end-of-line `//` comment trailing the statement in front.
- **T5** A multi-line `/* */` that starts behind the previous statement's code. This is the first exception of FMT-BREAK-006 and a visible change; see *Surfaces*. Fixture `/tmp/sk/mlc/Mlc.cs`:
  ```csharp
  class C
  {
      void M(int a, (int, int) t)
      {
          a++; /* first
                  comment */ int x = 1;
          a++; /* second
                  comment */ var (b, c) = t;
          var (d, e) = t; /* third
                  comment */ M(a + x + b + c + d + e, t);
      }
  }
  ```
  `scripts/format.sh` today moves `int x = 1;` below `comment */`, with a blank line above and below it. It leaves `var (b, c) = t;` and `M(…)` behind their `*/`. A second pass leaves the output unchanged. After the change, unchanged FMT-BREAK-006 requires `var (b, c) = t;` and `M(…)` to start their own lines below the comment, as `int x` does today.
- **T6** An empty statement next to a deconstruction. This is FMT-BREAK-006's empty-statement clause and a visible change; see *Surfaces*. Fixture `/tmp/sk/empty/Empty.cs`, with these lines in a method:
  ```csharp
  a++;
  ; int x = 1;
  a++;
  ; var (b, c) = t;
  a++;
  var (d, e) = t; ;
  int y = 1; ;
  M(a + x + y + b + c + d + e, t);
  ```
  `scripts/format.sh` today splits `; int x = 1;` into `;`, a blank line, `int x = 1;`, and another blank line. It keeps `; var (b, c) = t;` on one line, writes `var (d, e) = t;;`, writes `int y = 1;;` followed by a blank line, and writes `M(…)`. After the change, `; var (b, c) = t;` has to split as `; int x = 1;` does. `var (d, e) = t; ;` is unchanged, because an empty statement has no rule after a declaration.
- **LF and CRLF** for every formatter and fix cell. `AssertRuleResult` and `apply-fix.sh` run both.

### Cost axis (FC-046)

- **C1** A left-side tuple nested deeply, with no declaration anywhere, which is the worst case for any walk. Use a depth the parser still reads without CS8078.
- **C2** A long flat left-side tuple without a declaration.
- Each needs a small and a deep cell. I did not compile these, so their parse limit is not established.

### Fix All

A document with two reported deconstruction declarations, for RH5029 and for RH5021. The existing `GetFixAllScenario` overrides use local declaration statements only.

### Existing tests whose expected values change

Their new values follow FMT-BLANK-002 and the Q1/Q2 answers.

- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs`, `DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation` (around line 805). The expected `N(out int x);` / `(int c, int d) = t;` gains a blank line between the two. This is not a spec example and is not named in either spec-author handover.
- The same file, `SpecExampleEveryDeclarationKindJoinsItsTypeAndName` (FMT-BREAK-056). The spec author already updated its example.
- `tests/Reihitsu.Formatter.Test/Regression/Spacing/HorizontalSpacingRequirementTests.cs`, `ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` (FMT-SPACE-024). The spec author already updated its example.
- `tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs` makes 19 calls of `RequiresBlankLineForStatementKind` and `RequiresBlankLineBetweenStatements`. They change only if the internal signature changes.

The issue's "also observed" shape, `var b = a; var (c, d) = t;`, gets no blank line before or after the change. No test pins it yet.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer` | Must change. It registers only `LocalDeclarationStatement`, and its generic base is typed to `LocalDeclarationStatementSyntax`. |
| `RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer` | Must change: its previous-statement test. |
| RH5029 and RH5021 code fixes, and Fix All | Must stay. `StatementShouldBePrecededByABlankLineCodeFixProviderBase` is not tied to the statement type, and the fixes only receive new diagnostics. |
| `Reihitsu.Core` `BlankLineSpacingPolicy` | Must change. It is the owner SHARED-BLANK-009 names, and today it receives only the previous statement's `SyntaxKind`, which for a deconstruction is `ExpressionStatement`, the same as `a++;`. |
| Formatter `BlankLinePhase` / `BlankLineStatementSpacingRewriter` | Must change: it passes `previousStatement.Kind()` (around line 97). |
| Formatter `LineBreakPhase` / `LineBreakBlockRewriter` (FMT-BREAK-006) | Code must stay, because it already passes both nodes to `RequiresBlankLineBetweenStatements`. **Its output changes** through the policy in cells T5 and T6. The change doc's *Visible output changes* does not list these yet; they follow from unchanged FMT-BREAK-006 with exactly one output, so they are not output questions. |
| Other code fixes that format a node through `ReihitsuFormatter` | Not involved beyond following the formatter. The spec author checked the RH5417 and RH5403 fixes. |
| `SwitchCaseBraceRewriter` (`GetDirectlyDeclaredLocalNamesOfStatement`) | Not involved: it already counts deconstruction names through `GetDesignatedNames`. |
| `PrecheckPhase`, `DeconstructionVariableUtilities`, RH4115/RH4117/RH4125 | Not involved. |
| Rule pages RH5029 and RH5021 | Changed by the spec author with one sentence each, and listed in the change doc. |
| Change doc | Must change: add the T5 and T6 consequences of FMT-BREAK-006. |
| Tests | Must change: the four existing tests above, plus new deconstruction cells. |
| CLI, Playground | Not involved beyond the formatter's output. |

## Refuse option

**Refusing** means leaving a deconstruction as an assignment, as today.

- It costs 0 production lines.
- It contradicts the maintainer's #1001 Q1 B answer and the batch 1 answers.
- It would leave common code unchanged: about 567 deconstruction declarations in `src/` and `tests/` alone, for example `src/Reihitsu.Cli/FormatCommandHandler.cs:203`.

**The requested change** needs one syntactic predicate over the assignment's left side: a walk over tuple elements and the kinds of their nodes. That is a cheap check on nodes the tree already provides. It needs no new mechanism, no semantic model, and no special case for a rare class. It is read at the three places listed under *Architecture findings*.

**Declaring the shape unsupported** is not an option. The shape costs no special case that a declaration would delete, and it is common code.

**Other simpler options:** none. No `Reihitsu.Core` helper makes this decision (`rg DeclarationExpressionSyntax src/Reihitsu.Core` finds nothing). `DeconstructionVariableUtilities.IsDeconstructionVariable` makes a different decision: whether one designation belongs to a deconstruction, for RH4115 and RH4117. It also lives in `Reihitsu.Analyzer`, which the formatter cannot reference, so it is not reusable here.

## Output questions

_None._

- The left-side shapes are decided by Q1 B, Q2 B, decision row 2, and SHARED-BLANK-009's statement of the cause.
- T5 and T6 are decided by unchanged FMT-BREAK-006, which reads FMT-BLANK-002.
- The labeled statement (P3) is decided by SHARED-BLANK-009's own wording: only an expression statement qualifies. Its output is unchanged from today.

## Internal choices

- **Labeled deconstruction (P3).** SHARED-BLANK-009 says "an expression statement whose expression is …", so `L: var (b, c) = t;` is not a local declaration in either slot, and its output stays as today. This matches the other statement-kind rules: SHARED-STMT-002 does not judge a statement behind a label, and the formatter's policy has no rule for `LabeledStatement`. I recommend pinning it with one test on each side, so an implementation that unwraps labels fails. The `SwitchCaseBraceRewriter` does unwrap labels, but only for scoping. Adding a sentence to SHARED-BLANK-009 is optional. The shape is rare: `rg` finds no labeled deconstruction in `src/`.
- **RH5029-002 wording.** It says "the first token of the local declaration statement", but for a deconstruction declaration that is an expression statement. "The first token of the local declaration (SHARED-BLANK-009)" would be exact. The wording is internal and changes no output.
- **Repeated gloss.** RH5021-002 and FMT-BLANK-002 each repeat the gloss "a deconstructing assignment that holds no declaration is an assignment" next to their reference to SHARED-BLANK-009. That is a small spec-level restatement. Keeping only the reference would remove the risk of the copies drifting apart; this is the lead's choice.

## Issue goals

- **Goal: reading B of #1001 Q1, with a change doc first.** Keep. It is met by the spec diff and the maintainer answers.
- **"Done when": analyzer and formatter give the reading-B output, including the "also observed" shapes, with regression tests.** Keep. The shape `var b = a; var (c, d) = t;` has the same output before and after, so its test is a pin, not a change. `M(c + d, t);` directly after a deconstruction is a real change, cell L1 behind `M`.
- I would drop or change no goal, and nothing visible is in question.

## Architecture findings

**One decision, three statements (FC-015, "one rule stated in more than one place").** The decision is which statement counts as a local declaration for the blank-line rules, together with RH5021's assignment exemption. It is stated today in three places:

1. `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind`, which the formatter's `BlankLineStatementSpacingRewriter` reads, and through `RequiresBlankLineBetweenStatements` also `LineBreakBlockRewriter`;
2. `RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer`: its registration on `SyntaxKind.LocalDeclarationStatement`, plus `IsRelevant` (`GetPreviousStatement(statement) is not null and not LocalDeclarationStatementSyntax`);
3. `RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.IsRelevant` (`GetPreviousStatement(statement) is LocalDeclarationStatementSyntax && statement.Expression is AssignmentExpressionSyntax == false`).

The three agree for every input today, and this change has to alter all three. The new spec makes `BlankLineSpacingPolicy` the owner of SHARED-BLANK-009, and RH5029 and RH5021 now list it under `Uses`. This is a pre-existing duplication that the change newly depends on. It stays inside the components the run changes.

## Follow-up candidates

_None._
