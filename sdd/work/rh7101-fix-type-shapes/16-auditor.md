Role: auditor
Commit: 0b2b857798d37ea33ddd2434d30eda0aaf49cc77
Verdict: pass, text cleanup

My prompt named the issue, the slug, the lane, the SHAs, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. `14-cleaner.md` and `00-lead.md` row 8 state the lead's routing; I audited the result, not the routing.

## Scope

This audit covers the repair delta against `11f0ff9305240fb6fc5d91c5b9c707e35eb22528` (repair round 2, `11f0ff93..0b2b8577`).

State:
- Head `0b2b857798d37ea33ddd2434d30eda0aaf49cc77` is the checked-out commit.
- A fresh fetch and `git ls-remote origin refs/heads/main` both give `42be21379268ba5f995a65504f63407942e1c3a2` for `origin/main`, and it is an ancestor of the head.
- `scripts/lane-check.sh behavior-change` confirmed the lane.

The diff matches handovers 13 to 15:
- Two spec sentences: the closing paragraph of FMT-UNSUP-007 and the SHARED-FIX-010 context bullet.
- Doc comments in `ReihitsuFormatter.cs` (the returns clause at line 232 and both `FindUnsupportedSyntax` summaries) and in the `PrecheckPhase` summary.
- In `ReihitsuFormatter.SplitField.cs`: four usings removed and one remark rewrapped.

Why this is a delta audit even though the repair touched the spec:
- Both spec edits are rewordings with the same meaning. No requirement, ID, example, or `Uses` row changed.
- FMT-UNSUP-007 now refers to SHARED-FIX-010 instead of restating it.
- The SHARED-FIX-010 bullet changed from "and, where" to "or, where … instead". This is the one reading that `12-auditor.md`, *Hints*, had already found the requirement allows.
- No guard, test, or compiled behavior changed. The only token change is the removed usings (`00-lead.md` row 9).
- So the scope did not grow, the same way round 1 was handled in `12-auditor.md`. The evidence from `08-auditor.md` and `12-auditor.md` on unchanged code still holds.

Evidence I gathered myself:
- I read the repair diff and the head text of every changed comment.
- I compared the `FormatSplitFieldInContext` remark with `main`, where it is `ReihitsuFormatter.cs` lines 828–837 at `42be2137`, and measured line widths with `awk`.
- I ran `rg` for every remaining statement of which query form a code fix asks (*Policy ownership*).
- I ran `rg` for the `FindUnsupportedSyntax(` callers in `src/Reihitsu.Analyzer.CodeFixes`.
- I ran `rg` to confirm that every using left in `ReihitsuFormatter.SplitField.cs` binds something: `List`/`IReadOnlyList`, `SyntaxFactory`, `TextSpan`, `SyntaxTriviaUtilities`/`SyntaxTokenNavigationUtilities`, the Rewriter namespace, and `TargetWriteBackUtilities`.
- I reused the cleaner's Release build (0 warnings, 0 errors) and the spec checker's architecture run (302 passed). No finding depends on running them again.

Status of the previous findings:
- #1: **closed**. It was already closed in `12-auditor.md`, and the repair does not reopen it: SHARED-FIX-010 still matches the callers. RH7101 asks the pair form (`RH7101DoNotCombineFieldsCodeFixProvider.cs:115`). RH5111, RH3208 (`ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs:142`), and `FluentChainCodeFixHelper.cs:47` ask about the context with the single form.
- #2: **open**, for member (4) only.
  - Member (2), the unused usings, is closed: all four are gone, and the remaining ones are used.
  - Member (4), the remark wrap, still fails. The 197-character line is gone, but the rewrap merged the next two lines into line 141, which is now 154 characters. The lines around it are 115–127 characters, and the longest line of this remark on `main` is 127. See the finding below.
  - Members (1) and (3) were closed in `12-auditor.md` and are unchanged.
- #3: **closed**. The pair-form summary (`ReihitsuFormatter.cs:468–472`) no longer says which fixes ask it: "SHARED-FIX-010 states which query form a code fix asks when it registers".
- The architecture finding of `12-auditor.md` (the query-form rule stated in six places) is **closed** by the structural change in `00-lead.md` row 8. SHARED-FIX-010 is now the only statement, and every other place refers to it (*Policy ownership*).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 (open) | low | `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs`, line 141 (the `FormatSplitFieldInContext` remark) | FC-031 (form) | – | PR-introduced | Member (4): the remark is still not wrapped at the width of the lines around it. Line 141, from "/// line (FMT-PIPE-010); every other line of the fields is the phases' layout." to "… shares the target's first or last line,", is 154 characters. The other lines of the remark are 115–127, and the longest on `main` is 127. The rewrap removed the old 197-character line but joined `main`'s ragged "every" line with the line after it. This is an XML doc comment only and cannot reach compiled behavior. | Rewrap lines 139–141 at the width of lines 138 and 142 (about 120–127 characters). |
| 4 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs`, lines 140–141 (the `FormatSplitFieldInContext` remark) | FC-031 | – | PR-introduced | The rewrap for #2 dropped a word from the sentence it moved. On `main` (`ReihitsuFormatter.cs:830–831` at `42be2137`) and at `11f0ff93`, the sentence reads "the last keeps the target's trailing trivia, with the line it ends ended as the phases end every other line (FMT-PIPE-010)". That means the line on which the last field ends gets its line ending the way the phases end every other line. The head reads "with the line it ended as the phases end every other line", with "ends" removed. The sentence no longer names the line (the one the field ends on), and "it ended" now reads as something the target did. A rewrap must keep the words. This is an XML doc comment only and cannot reach compiled behavior. It is not the class of #2: #2 is line width, and this is a change of content. | Restore `main`'s words: "with the line it ends ended as the phases end every other line (FMT-PIPE-010)". Wrap them together with #2. |

Why `pass, text cleanup`: both findings are inside one `<remarks>` XML documentation comment of a private method. Neither can reach compiled behavior, diagnostics, or rule metadata.

## Guard scope
_N/A: the repair adds or changes no predicate, guard, or exemption. It changes four usings (verified as unused), comments, and spec text. The guard table in `08-auditor.md` holds unchanged._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `FindUnsupportedSyntax` form a context fix asks (SHARED-FIX-010) | `rg -n "target and the context\|target in the context\|query form\|FindUnsupportedSyntax\(SyntaxNode, SyntaxNode\)" src sdd/specs documentation sdd/changes/2026-12/rh7101-fix-type-shapes.md`. The statement is the SHARED-FIX-010 bullet (`code-fixes.md:2410`). These places refer to it without restating it: FMT-UNSUP-007 (`unsupported-syntax.md:2748`), `ReihitsuFormatter.cs:232`, `:458`, `:471–472`, and `PrecheckPhase.cs:18–19`. The change doc, line 14, records RH7101's decision and states no general rule. Callers: `rg -n "FindUnsupportedSyntax\(" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core`. RH7101 alone uses the pair form, and every other caller uses the single form | One owner. Every other place refers to it, and none restates it. The architecture finding of `12-auditor.md` is closed |

## Assertion adequacy
_N/A: the repair adds or changes no test. The table in `08-auditor.md` holds unchanged._

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044: no predicate or guard changed.
- FC-004, FC-005, FC-019, FC-020, FC-021: no change to the trivia or tokens of user code.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045: no rewrite changed. The removed usings bound no type or extension method, as the head's Release build and the `rg` above show.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code-fix registration or query call changed. Only the doc comments that describe the query changed, and they now refer to SHARED-FIX-010, which matches the callers.
- FC-010 to FC-014, FC-028: no phase and no entry point changed.
- FC-015: one owner (*Policy ownership*).
- FC-016: the siblings of the earlier query-form statements are enumerated under *Policy ownership*, and all of them hold.
- FC-017, FC-032 to FC-035: no test and no expected value changed.
- FC-031: findings #2 and #4. Every other changed comment describes the code: the returns clause at line 232, both `FindUnsupportedSyntax` summaries, and the `PrecheckPhase` summary.
- FC-037: the repair claims no text-only change for `ReihitsuFormatter.SplitField.cs`. `verify-text-only` fails there because the removed usings are tokens (`14-cleaner.md`, `00-lead.md` row 9). The other two C# files are text-only according to the cleaner's run of the tool.
- FC-038 to FC-042: no shape declared, and the precheck is unchanged.
- FC-046: no change in cost.

## Architecture findings
_None._ The repair removed the restatements that `12-auditor.md` reported.

## Hints
- The single-node summary (`ReihitsuFormatter.cs:457–458`) says "A code fix asks it when it registers". The pair-form summary (`:471–472`) says code fixes ask a query form "when it registers". Both repeat the timing that SHARED-FIX-010 requires. This is not a finding: the timing is not the drifting part, both match SHARED-FIX-010, and neither says which fix asks which form.

## Follow-up candidates
_None._

Memory: I used none and wrote none.
