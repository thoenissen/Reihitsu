Role: auditor
Commit: ec696968756148b9106f9f568e3a981b94340f7b
Verdict: findings

## Scope

Full audit of `origin/main` (`d50842aa534fa62dc8d9a293bc516f8dda7394ed`) to head `ec696968756148b9106f9f568e3a981b94340f7b`. Checked: the checkout is the head, `git ls-remote` gives the base in the prompt, the base is the merge base, and the diff is what the handovers describe. The prompt carried no intended fix, cause, or hoped-for verdict.

Run, with fixtures under `/tmp/aud`: `apply-fix.sh` for RH5120, RH5121, RH5403, and RH5204 over 22 fixtures under LF and CRLF, for C# 10 and the newest version in the interpolations; no result failed to compile or drifted in its line endings, and a comparison without whitespace found no other difference in the 19 fixtures it covered. `format.sh` twice over the same 22 files: the second pass changes nothing, and none of the three rules reports the output. No test was re-run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | RH5120 fix (`RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider.GetParts` with the layout-only mode); `RH5120.md` RH5120-004, RH5120-005; change doc item 3 | FC-027, FC-016 | – | undecided output | The body of a `do` whose later lines are written from the start of the owner's line is not laid out. `do ` is three characters wide, so the body moves one column to the right, and its later lines move with it to column 9, where nothing stands. RH5120-005 (`Why:`) and change doc item 3 say that a body whose later lines are written from the start of the owner's line cannot move as one piece and is laid out like formatted code; the statement of RH5120-005 leaves the decision to FMT-PIPE-035, which keeps every body whose lines do not land left of the owner's line. For a `do` the two give different outputs. No spec example, test, handover, or maintainer question shows a `do` with a body over several lines. Input, output, and members below | Decide the output with the maintainer, or under answer 1B of batch 2 if the lead reads its reason as giving B. Then state the case in RH5120-004 or RH5120-005 and in the change doc, and add a test for a `do`. The owner of the change derives how; a condition on the owner's kind alone would reformat bodies that keep their code rightly (*holds* below) |
| 2 | low | `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs:101` (`HasCommentInFrontOfLabelAnchor`); `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs:146` (`GetTokenRunPart`) | FC-031 | – | PR-introduced | Both summaries list the fixes that use the method, and the lists are now incomplete. The first says "for which the RH3208 and RH5403 code fixes are withheld (RH3208-003, RH5403-003)"; the fixes of RH5120 (RH5120-006) and RH5121 (RH5121-005) are withheld by it as well. The second names RH5403-003, RH5404-003, and RH5417-003, and RH5120-004 uses it too | Add the two rules to the first list and RH5120-004 to the second |
| 3 | low | `sdd/formatter-architecture.md`, row `LineBreakPhase` | FC-031 | – | PR-introduced | The row now reads `SyntaxNodeUtilities.GetEmbeddedStatement`/`EnsureEmbeddedStatementStartsLine`. In this table, `Type.A`/`B` names two members of one type, and it was `LineBreakContainedBlockRewriter.GetEmbeddedStatement`/`EnsureEmbeddedStatementStartsLine`. `EnsureEmbeddedStatementStartsLine` is still a member of `LineBreakContainedBlockRewriter`, which the row no longer names | `SyntaxNodeUtilities.GetEmbeddedStatement`; `LineBreakContainedBlockRewriter.EnsureEmbeddedStatementStartsLine` |
| 4 | low | `RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider.IsInsideCodeReportedForOneLine`, called from `RH5121ElseMustStartOnItsOwnLineCodeFixProvider` | – (code quality) | – | PR-introduced | The condition RH5120-008 and RH5121-007 share lives in the provider of one rule, and the other provider calls into it. It is the only call from one code-fix provider into another; what several fixes share stands in `src/Reihitsu.Analyzer.CodeFixes/Core/` | Move the method, with its private helper `StartsOnHeaderLine`, to a static class there; no behavior changes |

### Finding 1 — input and output

Inside a method body, run with `apply-fix.sh RH5120`, the same under LF and CRLF:

```csharp
// input
do if (b)
{
    c--;
} while (a);
do N(c,
    c); while (a);
```

```csharp
// output today (A)
do
    if (b)
 {
     c--;
 }
while (a);
do
    N(c,
     c);
while (a);
```

```csharp
// what change doc item 3 describes, and what the fix writes for a while with the same body (B)
do
    if (b)
    {
        c--;
    }
while (a);
do
    N(c,
      c);
while (a);
```

No code is lost, the result compiles, and RH5120 reports nothing afterwards. RH5204 reports the braces in column 9, and its fix gives B for the `if` (run).

Class: the shift of the body (the width between the owner's first token and the body, against the four columns of one level) × where the later lines are written from × the kind of the body.

| Member | Result |
|---|---|
| `do` + `if`, `if`/`else`, `foreach`, `switch`, `try` with braces in the owner's column | fails: braces and contents one column right of the `do` |
| `do` + a call with a lambda block in the owner's column; a wrapped argument; an unbraced `if` body, one level deeper than the owner | fails: one column off |
| `do` + `if` with braces one level deeper than the owner, which is what the fixes of RH5403 and RH5204 leave of `do if (b) { c--; } while (a);` | fails: braces in column 13 below an `if` in column 12 |
| `do  if (b)` with two spaces, braces in the owner's column | fails: the braces stay in the owner's column, left of the `if` |
| `c++; do if (b)` with braces in the column where the line starts | fails, as the first row; RH5103 reports the `do` |
| `c++; c++; while (a) if (b)` with braces under the `while` | fails: the braces land left of the `while`, because the bound is the start of the line and not the owner; RH5103 reports the `while`, so the shape is rare |
| `do` + body whose later lines are written from its own first token | holds |
| `while (a)`, `for(;;)`, `foreach`, `lock`, `using`, `fixed`, with every one of these bodies | holds: the shift is at least three columns to the left, so the body is laid out |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5120 reports a body | From the end of the header's last token to the body's first token | `LineBreakContainedBlockRewriter.EnsureEmbeddedStatementStartsLine` | Agree, also behind a comment over two lines and behind directives | holds |
| RH5121 reports an `else` | The line of the block's `}` and of the `else` | `FMT-BREAK-004` in the line-break phase | Agree; the formatter's output is never reported | holds |
| RH5403 `IsReported` | The block's two braces | `LineBreakContainedBlockRewriter`; `StatementBlockParentPolicy` | Agree | holds |
| RH5405, RH5417 `IsReported` | As the inline conditions on `main` | The analyzers' own report | Each analyzer reads its method; same conditions | holds |
| `IsInsideCodeReportedForOneLine` | The owner (RH5120) or the chain's first `if` (RH5121) and every statement around it | The `IsReported` methods | Reads the reports instead of copying them; no other rule reports a block or body for standing on one line | holds |
| `StartsOnHeaderLine` | The gap between header and body | `StatementBracesCodeFixProviderBase`, SHARED-BRACE-002 | Agree: a line break inside a comment does not count | holds |
| `AddsBraces` | Whether the span of the target's embedded statement is among the parts | The parts each fix passes | No other fix passes it: RH5403 passes the statements inside a block, never the block | holds |
| Whether a body keeps its lines | FMT-PIPE-035: the later lines against the start of the owner's line | RH5120-005 and change doc item 3: lines written from the start of the owner's line | Disagree for a `do` | finding 1 |
| The column of the `else` | The `}` in front, the chain's tokens on the line of the `if`, the first `if` or its label | RH5121-004 | Agree for every chain of three, label, `else` above its `if`, string over lines, and interpolation run | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The statements that own an embedded statement | `SyntaxNodeUtilities.GetEmbeddedStatement`, read by `SyntaxIndentationUtilities`, `LineBreakContainedBlockRewriter`, `ReihitsuFormatter`, RH5120 and its fix. `StatementBlockParentPolicy` lists the seven plus `if` and `else` | One owner; the second list is already in `00-lead.md` for the register |
| What RH5403, RH5405, RH5417 report | `IsReported` of each analyzer | One owner each |
| Code that waits for another rule's fix | `IsInsideCodeReportedForOneLine` | One owner, in the wrong place: finding 4 |
| No braces in the layout-only mode | `FormattingContext.AddsBraces`, set in `ReihitsuFormatter.FormatNodeInDocumentAsync`, read by `StructuralTransformPhase` and `SwitchCaseBracePhase` | One owner; these are the only phases that add braces inside a statement |
| The label anchor and a comment in front of it | `SyntaxTokenPositionUtilities` | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5120…AnalyzerTests`, `RH5121…AnalyzerTests` | What is reported, and where | A missing, extra, or moved diagnostic | `Verify` with markup, exact spans | adequate |
| `RH5120…CodeFixTests`, `RH5120…LaidOutBodyTests` | The exact result, LF and CRLF, one iteration | Any other text, or a second iteration | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | the `do` is tested with one-line bodies only: gap of finding 1. Otherwise adequate |
| `RH5120…WithheldCodeFixTests` | The diagnostic without a fix | An offered fix, or no diagnostic | `VerifyNoCodeFixIsOffered` | adequate; both sides of RH5120-006 and RH5120-008 are tested |
| `RH5121…CodeFixTests` | The `else` alone moves, to the stated column, in both orders | Any other text | As above, and `ApplyCodeFixesAtInOrderAsync` | adequate |
| `EmbeddedStatementRuleOrderTests` | One layout in every order of the rules | An order that ends elsewhere or keeps a diagnostic | `VerifyEveryOrderAsync`, compares the final text | adequate for the shapes it holds; it holds no `do` |
| `RH5403…EmptyBlockTests`, the changed `RH5403…AnalyzerTests` | Every covered empty block is reported and laid out; `try` is not | A missing diagnostic or other text | `Verify`, `VerifyFixOfTheElseIfBlock` | adequate; the two moved tests keep their old assertions and add one |
| `ReihitsuFormatterLayoutOnlyModeEmbeddedStatementTests` | FMT-PIPE-045 on both sides, two passes, LF and CRLF | Braces, or a second pass that changes the text | `AssertFormats` | adequate |
| `EmbeddedStatementRuleCostTests` | Linear analysis and registration | A ratio above 20 for an eight-fold or larger input | `LinearCostVerifier` | adequate; one of the registrations was seen failing (`06-test-implementer.md`) |
| The three formatter tests, `ElseBehindABodyThatStaysWithoutBracesStartsItsOwnLine` | The formatter's output is not reported; FMT-BREAK-004 | Other text, or a diagnostic | `VerifyFormatter`, `AssertRuleResult` | adequate |

Visible output (check 10): every changed expected value and every changed rule page follows batches 1 to 4 or an unchanged requirement (FMT-PIPE-035, RH5403-003, SHARED-FIX-017). The output that nothing decides is that of finding 1, which no test pins.

Requirements (check 1): items 1 to 3 of the issue and its extension are addressed; RH5120-001 to RH5120-008, RH5121-001 to RH5121-007, RH5403-001, FMT-PIPE-045, and the clarified requirements hold for their examples and for the skeptic's inputs, apart from finding 1.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — see *Guard scope*; both sides of each boundary were run or are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021 — comments, `#if`, `#else`, and `#pragma` in, in front of, and behind each gap were run: SHARED-FIX-017 withholds on ordinary lines; inside an interpolated string over lines, the RH5120 fix keeps each comment on its side and RH5121 is withheld. A directive ends the line, so none stands in a reported gap.
- FC-006, FC-022 — the changes are whitespace; raw, verbatim, and interpolated strings keep their value, and no `else` changes its `if`.
- FC-007, FC-008 — one iteration per diagnostic; nested bodies and chains run in document order. RH5204 behind the fix is stated in RH5120-004, apart from finding 1.
- FC-009 — every offered fix changed the document.
- FC-010, FC-011, FC-012 — the formatter's own output is unchanged and stable; the layout-only mode is stable in its tests.
- FC-013, FC-014 — none of the three rules reports the formatter's output.
- FC-015 — see *Policy ownership*.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the expected values come from the spec examples.
- FC-018, FC-036 — no rename.
- FC-023, FC-024, FC-025, FC-029, FC-045 — no identifier, member kind, key/value layout, or type decides anything here.
- FC-026 — chains of three on one line, in both orders, hold.
- FC-028 — the fixes use the document-scoped entry point only.
- FC-030 — only the owner is formatted, and RH5121 changes one gap.
- FC-032 — every role's results after `55ebe3c9` are of the same compiled code; later commits change Markdown only.
- FC-037 — no proof of a comment-only change is claimed.
- FC-038 to FC-044 — no shape is declared; RH5120 asks `FindUnsupportedSyntax` about the node the formatter receives, and the guards read the analyzers' decisions and the formatter's instead of modelling them.
- FC-046 — one walk over the ancestors per registration, one over the chain; the analyzers look at one gap. No recursion in the new code.
- Matrices: *Trivia in a gap*, *Parents of the handled node*, *What stands in front of an anchor token*, and *Cost on the analyzer path* apply and were walked; the others do not (no removed token, no list element picked, no documentation comment, no built node, no converted type, no ordering fix, and SHARED-FIX-015 withholds both fixes in a file with tabs).

Checks 8, 9, 11: no `TODO`, commented-out code, or tracker number; no edit outside the run's scope; no code that only serves a rare input class.

## Architecture findings
_None._ Finding 1 is a condition that the spec and the formatter state differently, not a decision with two owners in the code.

## Hints

- The RH5403 fix inside a block that RH5417 reports: `void N(bool a) { while (a) { } }` is reported by RH5417 alone on `main`, whose fix gives the block of `N` its lines (read, not run there). Now RH5403 reports the inner empty block too, and its fix, run first, gives `{ while (a)` ⏎ `{` ⏎ `} }`, which neither rule reports. `if (a) while (b) { }` with RH5405 is the same. This is the class `00-lead.md` already hands to the register for blocks that hold statements (the fix itself follows the unchanged RH5403-003); the entry should name the empty block as well.

## Follow-up candidates
_None_ beyond the three in `00-lead.md`.
