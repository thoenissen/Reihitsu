Role: auditor
Commit: 4efbb1085b69c387e99fc8329d77f37b9b3868f4
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named lead decision 11 as the decision behind the repair, and I audited against the specs and handovers, not against that decision.

## Scope

- Head `4efbb10` (checked out, clean tree) on `claude/sharp-ptolemy-emr8ah`.
- `origin/main` is `2cd52bd`, as `git ls-remote` gives it now. It is the claim commit's parent and an ancestor of the head, so it is merged.
- This is the repair delta against `a9c1e40`, the commit of `13-auditor.md`. The delta matches the handovers:
  - Production: one file, `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs`. It adds one guard and reuses the first token in `AnalyzeConstraintClauses` (`16-implementer.md`).
  - Tests: 19 analyzer tests and 3 formatter tests in the two RH5110 classes (`15-test-implementer.md`).
  - Spec: RH5110-006 is new, RH5110-001 gets one sentence and wider `Uses`, `requirement-ids.txt` is updated, and the change doc gets a section (`14-spec-author.md`).
  - The rest is handovers and `00-lead.md`.
- The scope did not grow. The repair stays in RH5110's analyzer, spec, and tests, which the run already changes.
- Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/au19/`. Every fixture compiled with `scripts/compile-fixture.sh`, except `fx/b_toplevel.cs`, which holds top-level statements: it gives CS8805 as a library, and `apply-fix.sh` compiles it as a console application.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every failing member that #1 listed now holds: `/* */` and `/** */` in front of `extension`, and the `/* */` cell for a nested class, a method, a local function, a struct, an interface, a record, a union, and a delegate. Each one has a not-reported test that passes (`16-implementer.md`: 123 of 123). The formatter-closure tests pin the auditor's input. My probes `fx/d_attr.cs` (`/* c */ [Obsolete] void M<U>()`) and `fx/g_twocomments.cs` (`/* a */ /* b` ⏎ `c */ void M<U>()`) give `no-diagnostic`, and so do their formatted outputs, under LF and CRLF. Members of the same class that #1 did not name still fail: finding #2 |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs`, `AnalyzeConstraintClauses`: the new guard `TryGetLineStartComment(firstToken, true, …)` and `expectedColumn` (first token + 4). The counterpart is FMT-INDENT-017 in the indentation phase, which anchors at the declaration's first line (`LineStartIndex`) | FC-013, FC-016 (SHARED-DIAG-010) | #1 | same requirement (RH5110-001 and RH5110-006; the extension block is newly reported) | RH5110-006 refuses only a comment in the **first token's own leading trivia**. The class of #1 is "something the formatter keeps stands in front of the declaration's first token on its line", and two members of it are still reported. In both, the formatter's own output is reported, the fix moves the clause and the body to the first-token column, and formatting the document moves them back: a cycle between the fix and the formatter. **(a) A multi-line comment in the previous token's trailing trivia that ends on the first token's line.** Run-introduced for the extension block. `fx2/ext_trailml.cs`: `static int _a; /* x` ⏎ `       y */ extension<T>(T value) where T : class`. `format.sh` gives `       y */ extension<T>(T value)` ⏎ `        where T : class` (column 8). RH5110 reports this output (`fx2f/ext_trailml.cs`, `fixed`, LF and CRLF). The fix moves `where` to column 16 and the braces and member to column 12 (`fx3`). `format.sh` on that result (`rt2/ext_fixresult.cs`) restores column 8. The same cell fails for a method (`fx/c_trailml.cs`, `fmt/c_trailml.cs`) and for a nested class (`fx2/class_trailml.cs`, `fx2f/class_trailml.cs`), which predate the run. **(b) A label in front of a local function.** Predates the run and reaches only the local function. `fx/a_label.cs`: `L: void F<T>() where T : class { }`. `format.sh` gives `L: void F<T>()` ⏎ `            where T : class` (column 12, the line start `L` at 8, plus 4). RH5110 reports this output (`fx2/label_formatted.cs`, `fmt/a_label.cs`). The fix moves the clause to column 15 and the braces to 11, and `format.sh` on that result (`rt/a_label_fixresult.cs`) restores column 12. **Holding** (no diagnostic on the formatter's output, or fixed in one iteration with a result the formatter keeps), LF and CRLF: a `/* */` or `/** */` comment in the first token's leading trivia (RH5110-006); a comment ahead of an attribute list (`fx/d_attr.cs`); two comments where the second starts on the first's line and ends on the token's line (`fx/g_twocomments.cs`); a `#pragma` or an active `#if` above the line (`gap/p1.cs`, `gap/p2.cs`); a `//` comment on the line above (`gap/p4.cs`); and a token in front that the formatter breaks away: `int _a; /* c */ void M<U>()` (`gap/p3.cs`), `System.Console.WriteLine(); void F<T>()` at the top level (`fx/b_toplevel.cs`), `case 1: void F<T>()` (`fx/e_case.cs`), and `() => { void L<T>() … }` (`fx/f_lambda.cs`). Both members are rare inputs | Refuse the class by its cause, as `findings.md` says for a repeated class. The cause is that the declaration's first token does not start its line while what stands in front of it stays there. A cheap check that covers both failing members and keeps every holding one: the first token does not start its line (SHARED-BLANK-008, SHARED-COMMENT-012), and either the token in front of it ends on an earlier line, so that only comment text stands in front, or the declaration is the statement of a labeled statement. The check must keep SHARED-FIX-007's `private int _a; public void M<T>()` reported (`VerifyFixGivesAMethodThatSharesItsLineWithAFieldInFrontALineOfItsOwn`). The spec author restates RH5110-006 by that cause |
| 3 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/MemberLineStartRewriter.cs`, the `<remarks>` of `EnsureMembersStartOnSeparateLines` | FC-031 | – | PR-introduced | The remark says "extension blocks have no such owner, so this rewriter also moves their first member". Since `df8f0cd`, `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration` names `ExtensionBlockDeclarationSyntax`, so extension blocks have a brace-placement owner, which puts their first member on a new line behind `{` (FMT-BREAK-002). The method is unchanged, but the run made its comment false. This is a comment only and cannot reach compiled behavior. `13-auditor.md` missed it | Drop the extension-block clause from the remark, or say that this rewriter also covers the first member there |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5110 does not report a declaration behind a comment (RH5110-006; `TryGetLineStartComment(firstToken, true, out _)`) | The first token's leading trivia, walked backwards over whitespace and `/* */` or `/** */` comments to the trivia that starts the line (`TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`). It stops at an end-of-line, a `///`, a directive, or any other trivia | RH5110-006 says: a comment of any kind in the first token's leading trivia, with no line break between it and the token. A token's leading trivia always begins behind a line break, a directive, or the start of the file, so the walk and the spec's condition name the same set. A `//` comment and a `///` comment carry or are followed by a line break, so neither of them is in the set | Agree with the spec. They hold under DocumentationMode Parse and None, because the walk accepts both `MultiLineCommentTrivia` and `MultiLineDocumentationCommentTrivia` (FC-040) | holds |
| The column a `where` line must start in | RH5110: the first token + 4, now except under RH5110-006. The formatter: the line start of the declaration's first line + 4 (FMT-INDENT-017, `LineStartIndex`) | — | Disagree whenever the formatter keeps something in front of the first token that is not in that token's leading trivia: a multi-line comment from the previous token's trailing trivia, or a label | finding 2 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A comment starts the token's line (SHARED-COMMENT-011) | `CommentPositionUtilities.TryGetLineStartComment` (`rg -n "TryGetLineStartComment" src`). Its callers are RH7304, RH5305, `InitializerLayoutAnalysisUtilities`, `GetLineStartColumn`, and now RH5110's guard. RH5201 has a private `GetLineStartColumn`, unchanged and outside this run | The repair reuses the owner and adds no copy |
| Column of a `where` line | RH5110 `AnalyzeConstraintClauses` (first token) and the indentation phase, FMT-INDENT-017 (line start) | Still two owners with different anchors. Decision 11 refuses the disagreement instead of aligning the anchors, and the refusal misses members (finding 2) |
| Whether a member starts its line | `MemberLineStartRewriter` uses its own test, a line break anywhere in the gap, "including one inside a multi-line comment". The shared line-start fact is SHARED-COMMENT-012 and `SyntaxTokenPositionUtilities.StartsLine` | Predates the run. Under SHARED-COMMENT-012 a member behind a multi-line `*/` does not start its line, and FMT-BREAK-007 asks it to. This is why member (a) of finding 2 stays behind the comment. See *Follow-up candidates* |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 13 not-reported analyzer tests: example 1, one per owner kind, the formatter layout of the extension block, `/** */`, and two clauses | RH5110-006, not reported, for every owner kind | Any diagnostic | `Verify(source)`, exact diagnostic set | adequate. Per-kind CRLF is unnecessary for a trivia-kind condition: the CRLF boundary is pinned on the reported side |
| `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed` (LF, CRLF) | The reported side: a comment behind the first token, ahead of a later token, and on the line above. Iterative and Fix All | A missing diagnostic, or a different fix result | `Verify(source, fixed)` | adequate |
| `VerifyExtensionBlockBelowABlockCommentIsFixedInOneApplication`, `…BelowASingleLineDocumentationComment…`, `…BelowAMultiLineComment…`, `…BelowADirective…` (LF, CRLF) | The line-break side of the condition, one application, line endings kept | A second iteration, or a different text | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifySpecificationExampleOfAMethodInsideAClassBehindACommentIsFixedAlone` (LF, CRLF) | The nested declaration is judged by its own first token. The refused parent stays as written | A diagnostic on the class, or the class laid out | `VerifyCodeFixWithEndOfLine`, exact markup | adequate |
| The 3 formatter tests | The formatter's output for a block or method behind a comment is not reported and stays unchanged on a second pass (FC-013) | A diagnostic on the output, or a change | `VerifyFormatter`, LF and CRLF | adequate for their inputs. No test has a member whose leading line holds something the formatter keeps outside the first token's leading trivia (finding 2) |

## Failure classes dismissed

- FC-001, FC-002: the guard's span is the span the spec names (*Guard scope*). The spec's own cause is too narrow for the class, which is finding 2, not a span mismatch inside RH5110-006.
- FC-003: both sides of the condition are pinned (comment in front versus above, behind, or ahead of a later token; directive; `///`).
- FC-005, *Trivia in a gap*: a directive cannot share the first token's line. Checked with `#pragma` and an active `#if` above a commented declaration (`gap/p1.cs`, `gap/p2.cs`: `no-diagnostic`, and the formatter's output too). Directive below a line: `VerifyClassBelowADirectiveIsReportedAndFixed`.
- FC-004, FC-006, FC-019 to FC-027, FC-029, FC-036: the repair rewrites nothing. It only suppresses a report.
- FC-007, FC-009: for the refused class, no diagnostic is raised, so no fix is offered. For the rest, see finding 2.
- FC-008, FC-030: the Fix All and nested-scope behavior is unchanged. Example 3 pins a nested declaration fixed alone.
- FC-010 to FC-012: no formatter change in the repair.
- FC-014, FC-018: no new rule and no rename.
- FC-015: the guard reuses the SHARED-COMMENT-011 owner (*Policy ownership*).
- FC-017: see *Assertion adequacy*.
- FC-028: the repair changes no formatter code. The RH5110 fix formats the declaration through `FormatNodeInDocumentAsync` (`BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`), and its result differs from the document's layout in finding 2. For the label member, FMT-PIPE-017 demands that difference: the target's first token keeps its column. For the trailing-comment member, see *Hints*.
- FC-031: the summary of `AnalyzeConstraintClauses` describes the new guard and why. Finding 3 is a stale remark outside the repair delta.
- FC-032 to FC-035, FC-037: the test implementer's expected values come from spec examples and from layouts demanded by unchanged requirements. Nothing was reused from a patched run.
- FC-038 to FC-043: no shape is declared, and the guard is in an analyzer, not in a phase or a code fix.
- FC-044: the guard reads trivia the syntax tree already gives. It does not model a later phase.
- Matrices:
  - *Parents of the handled node*, local function: block, switch section, global statement, lambda body, and labeled statement. The labeled statement fails, finding 2 (b).
  - *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Tab width*: nothing is removed, moved, built, picked, or column-computed by the repair.

## Visible output (check 10)

- The not-reported expectations narrow RH5110 for a rare input class. Lead decision 11 records why nothing visible is in question, and the change doc's new *Decisions* section states the narrowing for every owner kind.
- The reported side's expected results follow from rules the run does not change: RH5110-003, FMT-INDENT-017, and FMT-BREAK-001 for the comment that stays. The formatter test's output for the commented block is FMT-BREAK-023 (answer 2A) with FMT-INDENT-017.
- No `undecided output`.

## Scope, comments, cost (checks 7 to 9, 11)

- No edit outside the run.
- The added lines hold no `TODO` and no tracker number (`git diff a9c1e40 HEAD -- src tests | rg '^\+.*(TODO|#[0-9]{3,})'`: none).
- The guard is the refusal itself, one condition, and no special case beyond it.

## Architecture findings

Finding 2 repeats the class of #1, so `findings.md` treats it as an architecture finding.

- **Components:** `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.AnalyzeConstraintClauses` and the indentation phase's FMT-INDENT-017.
- **Shared decision:** the column of a `where` line. RH5110 anchors it at the declaration's first token, the indentation phase at the declaration's first line's start (`LineStartIndex`).
- **Inputs that show the disagreement:** `fx2/ext_trailml.cs` (run-introduced), `fx/c_trailml.cs`, `fx2/class_trailml.cs`, and `fx/a_label.cs`.
- **Why it came back:** RH5110-006 refuses one member of the class (a comment in the first token's leading trivia) instead of its cause, and the next members turned up in this audit.

## Hints

- For member (a) of finding 2, the RH5110 fix's node-level result may diverge from the document's layout (FC-028). FMT-PIPE-017 says: when the target's first token stands behind the last line of a multi-line comment, the indentation phase does not place its line and the offset is zero. That reads as `where` in column 8 and the braces in 4, as in the document. The fix gives 16 and 12 (`au19/fx3`). I did not trace `FormatNodeInDocumentAsync` far enough to confirm it. The formatter code is unchanged by the run. If FMT-PIPE-017 held here, finding 2 (a) would be a no-progress fix instead of a cycle, so the finding does not depend on this.

## Follow-up candidates

- **A member behind a multi-line comment's `*/` is not put on its own line.** This contradicts SHARED-COMMENT-012, whose exceptions are only a statement, a switch section, and a switch label, together with FMT-BREAK-007. The repro is `m/m.cs`: `int _a; /* x` ⏎ `y */ int _b;` and `/* p` ⏎ `q */ void N()` both stay as written after `format.sh`. Structural cause: `MemberLineStartRewriter` decides "starts its line" with its own gap test, a line break anywhere in the gap, "including one inside a multi-line comment". It does not use the shared line-start fact of SHARED-COMMENT-012 (`SyntaxTokenPositionUtilities.StartsLine`), so there is a private copy of a shared decision. This predates the run. Fixing it would also take member (a) of finding 2 out of the formatter's output, but not out of RH5110's input. It is not a substitute for the refusal.

## Commands run

- `scripts/compile-fixture.sh`: `au19/fx`, `fx2`, `gap`.
- `scripts/apply-fix.sh RH5110`, LF and CRLF: `au19/fx`, `fmt`, `fx2`, `fx2f`, `fx3`, `gap`, `gapf`.
- `scripts/format.sh`: `au19/fmt`, `fx2f`, `rt`, `rt2`, `gapf`, `m`.
- No test was re-run. The implementer's and cleaner's results are taken as reported.
