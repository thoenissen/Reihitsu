# Lead — RH5113 fix guards

- Issue: thoenissen/Reihitsu#1777 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer. Milestone 1.8.0. No comments, so no maintainer clarifications.
- Slug: `rh5113-fix-guards`
- Branch: `claude/focused-thompson-bmf3ws` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2222
- Lane: behavior-change — the issue asks to change a visible output (whether the RH5113 code fix is offered) that `sdd/specs/analyzer/RH5113.md` (RH5113-004) currently decides; a changed requirement needs a change doc.
- Roles: spec author → skeptic → (output-question batch) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5113` on `main` (962b685) over two fixtures (LF and CRLF):

- `int /* c */ _a` + newline + `;` inside a class: `no-fix-offered`.
- the same declaration without the comment in a file whose method `M(` is unclosed: `parse-error` (the runner does not run fixtures with a syntax error, so this case is only checkable by a test).

The goal does not hold yet; the run goes on.

## Maintainer answers

- Batch 1, question 1 (refused comment/directive inside the declaration): **A** — offer the fix, which joins only the `;`.
- Batch 1, question 2 (file with a syntax error): **A** — offer the fix unless the declaration itself (first token through `;`) holds the syntax error; the four boundary inputs shown stay without a fix.
- The maintainer answered "as recommended", which selects A for both.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Which syntax-error check replaces the file-wide guard in the draft of question 2 | Redraw option A as the skeptic proposes: withhold only when the declaration itself (first token through `;`, trivia outside excluded) holds a syntax error; spec author amends RH5113-006, change doc, and question 2 | The drafted gap-only check lets the fix corrupt unterminated literals and delete skipped tokens on missing tokens (02-skeptic.md), a SHARED-FIX-003 break | The output itself is asked as question 2 | — |
| 2 | Skeptic | Count every diagnostic or parser errors only | Parser errors (severity Error) only | A CS1570 warning in a `///` comment would otherwise withhold the fix in an error-free file, where it is offered today | Keeps today's output for error-free files | — |
| 3 | Skeptic | Second private copy of `HoldsSyntaxError` or a shared one | Share it with `TargetAttributeListShapeCodeFixProviderBase` | Avoids two statements of one rule (FC-015) | Internal structure | — |
| 4 | Skeptic | Keep the existing `GapContainsComment` check | Leave it unchanged | Out of the issue's scope; removing it is not asked | No change | — |
| 5 | Skeptic | Issue goal "remove both guards" and the stale "Done when" | Adjusted: remove the refused-shape guard; the syntax-error guard is narrowed or kept per question 2; `NoFixIsOfferedInAFileWithASyntaxError` is updated, not removed | `agent-filed` goals are proposals; the evidence shows deleting both drops code | The visible part is question 2 | — |
| 6 | Skeptic | Continue or spawn the spec author for the amendment | Fresh agent | The first spec-author agent is large (about 125k tokens) and its cache is cold | — | — |
| 7 | Implementer | The shared predicate counts errors only, so the attribute split fix is now offered for a list holding only a warning (e.g. `[A(1 is int switch { _ => 0 }), B]`, parser warning CS8848), where the old private copy withheld it | Take it in as an adjacent fix; the test implementer adds a test pinning it | SHARED-ATTR-025 (unchanged) withholds the fix only for a syntax error; a warning is none, so the new behavior is what the requirement demands; a few lines in a component the run changes | Brings the code back to an unchanged requirement | 6f5c7a8 |
| 8 | Implementer | New public `SyntaxNodeUtilities.InteriorContainsSyntaxError` in Reihitsu.Core without a direct test | The test implementer adds a focused Core unit test | Core tests cover the shared utility assembly directly (AGENTS.md) | Internal | — |
| 9 | Auditor | Repair round 1: missing RH5113-006 tests on the checked span's far edge and trailing-trivia edge | Route to a fresh test implementer: withheld for `[A int _a` / `;`; offered for `int _a` / `; )` giving `int _a; )`, LF and CRLF | Finding #1, same requirement | Both outputs follow answer 2A's pattern (error inside the declaration withholds; error outside it does not) and match HEAD | — |
| 10 | Auditor | Hint: RH5113-006 `Why:` says the edit never reaches the leading trivia, though the shared-line separation rewrites whitespace around it | Leave as is | Non-blocking; no behavior affected, and the trivia itself is never touched | Spec wording only | — |
| 11 | Validator | `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed a timing-ratio bound (18.1 > 16) in the default run | Not caused by the run: the diff changes no formatter code (only two code-fix providers and `SyntaxNodeUtilities`); the test passed 3 of 3 runs alone on the same head. File a follow-up for the timing test's sensitivity to machine load; re-run a fresh validator for the full default set | The default run stopped before Core, Cli, Architecture, Tooling, and Playground | Test infrastructure only | — |
| 12 | Validator | Two timing-ratio failures of `LongExpressionCostTests` in full default runs on HEAD | Treat as load-induced, not caused by the run; re-run a fresh validator on a quiet machine after shutting down lingering compiler servers | The diff changes no formatter code (the Core change is one additive method); the formatter project passes 9152/9152 alone on HEAD and on main; the full default run on main passed; a lingering VBCSCompiler was consuming ~170% of 4 cores between runs | Test infrastructure only | — |

## Follow-up candidates

- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` fails its timing-ratio bound under machine load (CRLF case: processor ratio 25.9, wall-clock 18.1 against a bound of 16) while it passes alone; a wall-clock/processor-time ratio assertion is sensitive to contention. Named in `15-validator.md` (its logs). Decision 11.

## State

- Last step finished: spec author (01-spec-author.md, commit cd59e8c): change doc written, Status Draft; two output questions (1: refused shapes; 2: syntax-error file, with a cheap skipped-token gap guard departing from the issue's "delete both guards"). Lane check confirmed behavior-change.
- Skeptic (02-skeptic.md, e3c4a19): proceed narrower; question 1 fine, question 2 / RH5113-006 must be redrawn (declaration-scoped syntax-error check).
- Spec author amendment (03-spec-author.md, 54747ad): RH5113-006 redrawn (declaration-scoped check); both output questions in final form there. Lane check confirmed.
- Change doc accepted by the lead (skeptic ran, amendment written); the spec author sets `Status: Accepted` with its next follow-up after the answers.
- Batch 1 answered: 1A, 2A.
- Spec author (04-spec-author.md, 4d6cc38): answers recorded, change doc Accepted.
- Test implementer (05-test-implementer.md, 83e03c8): tests written, 11 tests (26 cases) fail on unchanged code as expected.
- Implementer (06-implementer.md, 6f5c7a8/0481aca): 78/78 RH5113 tests pass; shared `InteriorContainsSyntaxError` in Core replaces the attribute fix's private copy.
- Test implementer (07-test-implementer.md, 48e13c4): RH5514 parser-warning test (CS8848, not CS0078) and 7 Core tests; all pass.
- Cleaner (08-cleaner.md, f3b94a7): clean; MSTEST0037 rewrites in Core tests; Release build 0 warnings.
- Spec checker (09-spec-checker.md, c4de8e0): consistent, no findings.
- main merged: up to date. No open output questions. Release build checked before the audit.
- Auditor (10-auditor.md, 54184c9) on 6388908 against main 962b685: findings — #1 medium (missing tests). Repair round 1 of 3.
- Test implementer (11-test-implementer.md, 96d690b): two RH5113-006 edge tests, 84/84 pass.
- Cleaner (12-cleaner.md, 0af810c): clean.
- Spec checker (13-spec-checker.md, 46128d1): consistent.
- Auditor (14-auditor.md, 58e6933): pass. Audited SHA: 56b7a22f7144278367486db0b17256164de9bbae.
- Validator (15-validator.md, 38d6edd): FAIL — one timing test in the formatter project, unrelated (decision 11); default run incomplete.
- Validator (16-validator.md, 37b1328) on 7ded562: FAIL — another timing-ratio case of `LongExpressionCostTests` (`...OnOneLineGrowsLinearly`, 16.6 > 16); Core, Cli, Architecture, Tooling, Playground still not run. The formatter project alone passes 9152/9152 on HEAD and on main.
- Full default run on main: all projects passed. Decision 12.
- Validator (17-validator.md, e75544c) on 458ef55: pass, every project.
- Next: publish — lane check, issue manager (18), note, delete sdd/work, trigger, PR body, ready, watch CI.
