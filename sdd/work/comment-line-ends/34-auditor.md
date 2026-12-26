Role: auditor
Commit: 5dedf4664432e6d66a58e8f036e6747bf26ed5b7
Verdict: pass

## Scope

Repair delta against `13b92c8` (the state of `26-auditor.md`): head `5dedf46`, base `e054353` (`git ls-remote` agrees, merged; the merge commit resolves nothing by hand). The tree was clean, and the diff is what `27` to `33` describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. The scope did not grow: one shared helper, two call sites, their specs and tests. Not audited: what came from `main` alone.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's messages copied into it as background were not used.

**Previous findings**

- #1 and #2: `superseded`, as in `26-auditor.md`; the repair does not touch their code.
- #3: `closed`. All seven fixes are withheld when the span SHARED-USING-012 names holds another line break than the detected one. Every listed member holds: the created line breaks (FMT-USING-013, the blank line between two groups), and the foreign ones (in a comment, in disabled text).

**Executed**, with the seven real analyzers and fix providers in a program outside the repository:

- 14,000 generated files: a block in the compilation unit, behind a file-scoped namespace, in a namespace with a body, and behind an extern alias, on the line of the token in front of it or below; headers; `//`, `/* */`, `///`, and `/** */` comments, with and without line breaks, in front of, between, and behind the directives; the next token on the last directive's line; the end of the file; `#pragma` in front of and inside the block; comments and disabled text behind it; `\n` and `\r\n` in both roles, and lone `\r`, `U+0085`, `U+2028`, and `U+2029` as foreign breaks.
- No failure in: the predicate equals an independent reading of SHARED-USING-012; no refusal in a file of one line ending; the 16,259 offered fixes change text, leave one line ending in the block and in all text they change, give the text the fix gives on the same file with `\n` everywhere, and leave no diagnostic of the seven rules; the fixes of one file agree.
- Of the 4,214 blocks refused for their line endings, the fix would have left two line endings in 3,233, so the check would have shown #3. In the other 981 it would have left one, not the detected one, which SHARED-FIX-008 forbids too.
- 4,244 diagnostics had no fix for another reason: SHARED-FIX-017 (a comment that RH5104 reports on a changed line), unchanged by this run.
- `scripts/test.sh --project analyzer`, the new line-ending classes and RH5104 (merged from `main`): 430 passed.

## Findings

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A using fix is withheld for another line ending (`CanOrganizeScopeUsings`) | the full span of the directives; where the last directive's trailing trivia does not end the line, up to the next token | what `UsingDirectiveOrderingPhase.OrganizeScope` moves, a documentation comment behind the last directive included (FMT-USING-006) | covers all of it, and the header in addition, as SHARED-USING-012 decides | ok |
| The detected line ending | the whole document, `LineEndingUtilities.DetectEndOfLine(root)` | `OrganizeUsingDirectivesInDocumentAsync`, which writes it | same detection on the same root | ok |
| A foreign break in the span (`HoldsOtherLineBreak`) | every line break that starts in the span, by the lines of `SourceText` | `LineEndingUtilities.IsLineTerminator` | same characters | ok |
| The block may be reordered (`CanSafelyReorder`) | unchanged | `UsingDirectiveOrderingRewriter`, RH7207's analyzer | unchanged | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a using fix is offered for a block | `UsingDirectiveCodeFixUtilities.CanOrganizeScopeUsings`, called by `UsingDirectiveOrderingCodeFixProviderBase` (RH7201 to RH7206) and RH7207's provider | one owner |
| Another line break in a span | `LineEndingUtilities.HoldsOtherLineBreak`; six other callers | reused |
| The code owner of SHARED-USING-012 (`5dedf46`) | `UsingDirectiveCodeFixUtilities` in line 7 of `using-directive-ordering.md` and in its row in `sdd/specs/README.md`; no other spec names the type | both lines agree with each other and the code |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The seven withheld tests of `UsingDirectiveBlockLineEndingTestsBase` | a foreign break at any place of the span withholds the fix, and the diagnostic stays | an offered fix, or a missing diagnostic; LF with CRLF and the reverse, and lone `\r` | `VerifyNoCodeFixIsOffered` | ok |
| The seven offered tests of the same class | a foreign break outside the span, or none, keeps the fix; the other side of each boundary | exact text with its line endings | `VerifyExactCodeFix`, `VerifyCodeFixWithEndOfLine` | ok |
| `GetFixAllScenario` of the same class | Fix All corrects two blocks and keeps a foreign break behind one | exact text | `BatchCodeFixTestsBase` | ok |
| `BlockWithAnotherLineEndingIsReportedWithoutCodeFix` (RH7201, RH7202, RH7204 to RH7206) | each provider asks the shared check | an offered fix | `VerifyNoCodeFixIsOffered` | ok |
| `FormatterReordersABlockWithAnotherLineEnding` | the formatter still reorders such a block | exact text, both directions | `Format` | ok |
| `BlockWithParagraphSeparatorBehindDirectiveIsReportedWithoutCodeFix`; `ReorderKeepsDelimitedDocumentationCommentBeforeParagraphSeparatorOnItsLine` (formatter) | the disputed test, split into the withheld fix and the kept comment (row 20) | an offered fix; exact text | `VerifyNoCodeFixIsOffered`, `ApplyPhase` | ok |

No visible output is undecided: the only changed expectations are withheld fixes for files with mixed line endings, a rare input class (`sdd/policy.md`, *Code-fix coverage*; rows 19 and 20), and the change doc names them.

## Failure classes dismissed

- Constructed and holding: FC-001 to FC-005, FC-016, FC-019 to FC-021 (span and boundaries, every comment kind, directives); FC-007 to FC-009 (one application converges, Fix All, no fix without a change); FC-030 (nothing outside the block changes); FC-033 (the fixtures keep their mixed line endings).
- FC-015: see *Policy ownership*. FC-044: the check reads trivia kinds and line breaks, and models no other component.
- FC-006, FC-018, FC-022 to FC-029, FC-036, FC-045: no token, name, literal, type, or node-level formatting changes.
- FC-010 to FC-014: no formatter phase and no analyzer changed.
- FC-017, FC-034, FC-035: see *Assertion adequacy*; the expected values come from SHARED-USING-012, and the example of #3 is a test row.
- FC-031: the summary and the inline comment of the new method describe it. FC-032: the cleaner's project results are from after the merge of `main`; only Markdown changed since. FC-037: not claimed to be text only.
- FC-038, FC-039, FC-041 to FC-043: no unsupported shape. FC-040 is retired.
- FC-046: one pass over the document per diagnostic, as the fix itself and the other moving fixes do.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
