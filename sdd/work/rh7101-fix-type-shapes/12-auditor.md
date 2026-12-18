Role: auditor
Commit: 11f0ff9305240fb6fc5d91c5b9c707e35eb22528
Verdict: findings

My prompt named the issue, the slug, the lane, the SHAs, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict. The repair routing it points to (`00-lead.md`, rows 6 and 7) is the lead's record of decisions, not something I was asked to confirm, so I had nothing to ignore.

## Scope

Repair delta against `13c34be6daffbc95d1e8b102d0b493fb383cc0cd`. Head `11f0ff9305240fb6fc5d91c5b9c707e35eb22528` is the checked-out commit, and the working tree is clean. Base `origin/main` at `42be21379268ba5f995a65504f63407942e1c3a2`: a fresh fetch gives the same SHA, and it is an ancestor of the head. `scripts/lane-check.sh behavior-change` confirmed the lane.

The repair diff matches handovers 09 to 11. It has two spec sentences: the SHARED-FIX-010 context bullet, plus FMT-PIPE-029 added to the `Uses` row, and the closing paragraph of FMT-UNSUP-007. It also has the summary of `ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)` and these changes to `ReihitsuFormatter.SplitField.cs`: one type summary, four usings removed, and a remark rewrapped. Finally, `FindCorrespondingNode` moved back to `ReihitsuFormatter.cs`, and its body is byte-identical. The scope did not grow: no test, no guard, and no behavior changed, and no visible output is in question. Evidence from `08-auditor.md` about unchanged code is reused.

Evidence I ran myself: I built a temporary worktree of the head (`/tmp/aud1835r`, since removed) with four more usings removed from `ReihitsuFormatter.SplitField.cs`: `Reihitsu.Formatter.Data`, `Reihitsu.Formatter.Data.Enumerations`, `Reihitsu.Formatter.Pipeline`, and `Reihitsu.Formatter.Pipeline.Core.Utilities`. `scripts/build.sh` gave Build succeeded, 0 warnings, 0 errors, and the run is logged in `timing.log`. I also checked statically that the part uses no type and no extension method from these namespaces.

Previous findings:
- #1: **closed**. It listed two members, the SHARED-FIX-010 bullet and the `FindUnsupportedSyntax(SyntaxNode)` summary, and both now match the callers. RH7101 uses the pair form. RH5111, RH3208 (`ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs:142`), and `FluentChainCodeFixHelper.cs:47` ask about the context with the single-node form. FMT-UNSUP-007 was reworded the same way. A member #1 did not list still fails; it is reported as #3.
- #2: **open**. Members (1) duplicate summary and (3) placement of `FindCorrespondingNode` are closed. Member (2), unused usings, is partly open: four are still unused. Member (4), the long remark line, is still open.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 (open) | low | `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs`, lines 9–12 and 143–145 | FC-031 (form) | – | PR-introduced | (2) Four of the usings the run added in this new file are still unused: `Reihitsu.Formatter.Data`, `Reihitsu.Formatter.Data.Enumerations`, `Reihitsu.Formatter.Pipeline`, `Reihitsu.Formatter.Pipeline.Core.Utilities`. Without them the Release build is clean with 0 warnings and 0 errors (constructed above). The cleaner kept three of them because "build is clean with them", but a clean build does not show that a using is used, because the build does not report IDE0005. (4) The `FormatSplitFieldInContext` remark was rejoined rather than rewrapped. Line 144 is now 197 characters long, against 193 on the line the finding named. It runs from "trivia, and its first token the line and column …" to "… with the line it ends". The ragged line that follows ("ended as the phases end every other line (FMT-PIPE-010); every") is the same on `main` and is not the run's. Nothing here reaches compiled behavior: an unused using binds nothing. | Delete the four usings. Wrap the remark's sentences from "The first field keeps …" to "… (FMT-PIPE-010)" at the width of the lines around them. |
| 3 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, summary of `FindUnsupportedSyntax(SyntaxNode, SyntaxNode)`, about lines 469–473 | FC-031, FC-015 (one rule stated in several places) | #1 | PR-introduced | The summary still says "A code fix that formats its target in a context asks it when it registers (SHARED-FIX-010)". That states the old rule the repair removed from SHARED-FIX-010, FMT-UNSUP-007, and the single-node summary: that every context fix asks the pair form. After the repair, SHARED-FIX-010 says a context fix asks about the context and uses the pair form only where the field split splits its target. RH5111, RH3208, and the fluent-chain fixes format in a context and do not ask this overload. This sentence was written by the run (it is present at `13c34be6`, line 472). The enumeration of #1 did not list it: the same statement, about which query form a context fix asks, fails in a fourth place. The places that hold are the SHARED-FIX-010 bullet, the FMT-UNSUP-007 paragraph, the `FindUnsupportedSyntax(SyntaxNode)` summary, the `FormatNodeInDocumentWithContextAsync` returns clause (line 232, which claims only that the answer is the same, and that is true for every target), and the `PrecheckPhase` summary. This is a documentation comment only, so it cannot reach compiled behavior. | Narrow the sentence to the case SHARED-FIX-010 names: "A code fix whose target the field split splits asks it when it registers (SHARED-FIX-010)". Or drop the restatement and cite SHARED-FIX-010 alone (see *Architecture findings*). |

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. `FindCorrespondingNode` moved unchanged; every other change is a comment, a using, or spec text. The guard table in `08-auditor.md` holds unchanged._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which query form a context fix asks (SHARED-FIX-010) | `rg -n "target in the context\|target and the context\|FindUnsupportedSyntax\(SyntaxNode, SyntaxNode\)" sdd/specs sdd/changes/2026-12/rh7101-fix-type-shapes.md src documentation`. Spec: the SHARED-FIX-010 bullet (`code-fixes.md:2410`), the FMT-UNSUP-007 paragraph (`unsupported-syntax.md:2748`), and the change doc, line 14, which speaks of RH7101 only. Doc comments: `ReihitsuFormatter.cs:232`, `:458–460`, `:473`, and `PrecheckPhase.cs:16–18`. Callers: `rg -n "FindUnsupportedSyntax\(" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core`, where RH7101 uses the pair form and RH5111, RH3208, and `FluentChainCodeFixHelper` use the single form with the context | One spec owner, SHARED-FIX-010, which FMT-UNSUP-007 repeats in agreement. Five doc comments; one of them (`:473`) disagrees, which is finding #3 |
| Where `FindCorrespondingNode` lives | `rg -n "FindCorrespondingNode" src`: declared once in `ReihitsuFormatter.cs`, with one caller, `ReihitsuFormatter.cs:305` | one owner |

## Assertion adequacy
_N/A — the repair adds or changes no test. The table in `08-auditor.md` holds unchanged._

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044 — no predicate or guard changed.
- FC-004, FC-005, FC-019, FC-020, FC-021 — no edit of trivia or tokens in user code. The repair moves a private method and removes usings in the formatter's own source.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045 — no rewrite changed. `FindCorrespondingNode` is byte-identical after the move. It uses `Take`/`ToArray`, and `ReihitsuFormatter.cs` still holds the `System.Linq` import it had on `main`; the cleaner's Release build is clean.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — no code-fix registration or query changed. The three single-form callers ask about the context, which is what the entry point gives the phases for a target that is not split (`IsSplitFieldInContext` falls back to the context, as `08-auditor.md` traced).
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028 — no phase and no entry point changed.
- FC-015 — finding #3 is a doc comment that restates the policy and disagrees with it; there is no second code owner.
- FC-016 — siblings of #1 enumerated under *Policy ownership*; #3 is the one failing member.
- FC-017, FC-032 to FC-035 — no test or expected value changed.
- FC-031 — findings #2 and #3. The other changed comments describe the code: the single-node summary and the `ReihitsuFormatter.SplitField.cs` type summary.
- FC-037 — the repair claims no text-only change for a C# file. The using removal and the method move change the token stream, and the build together with the validator's run decides them.
- FC-038 to FC-042 — no shape declared, and the precheck is unchanged.
- FC-046 — no cost change.

## Architecture findings
One rule is stated in more than one place: the statement of which `FindUnsupportedSyntax` form a context fix asks. SHARED-FIX-010 owns it. FMT-UNSUP-007 and three doc comments in `ReihitsuFormatter.cs` (lines 458–460, 473, and the returns clause at 232) restate it. Repair round 1 corrected three of these statements, and the fourth (line 473) still carries the old rule, which is finding #3 and repeats the class of #1. The input that shows it is the code-fix callers listed under *Policy ownership*. The lead decides how to handle it (`findings.md`, *Architecture findings*). A narrow fix is one sentence. The structural option is for the two summaries to cite SHARED-FIX-010 instead of restating which fix asks which form.

## Hints
- The SHARED-FIX-010 bullet reads "— the context (FMT-UNSUP-002), and, where the field split splits the target …, the target and the context". Read alone, "and" could mean the fix asks both. The requirement's preamble ("exactly the node the formatter would receive") and its Why ("a wider one would withhold a fix the formatter carries out") allow only the reading where one form replaces the other, and FMT-UNSUP-007 says "or, where". So there is a single reading and this is not a finding; "or, where" in the bullet would match FMT-UNSUP-007 word for word.

## Follow-up candidates
_None._

Memory: I used none and wrote none.
