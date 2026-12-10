# Lead — rh5114-shared-doc-comment-test

- Issue: thoenissen/Reihitsu#1582 — `agent-filed` (goals are proposals); labels analyzer, maintenance; milestone 1.8.0. No maintainer clarifications (no comments).
- Branch: `claude/determined-clarke-dcaqha` (session-designated). Draft PR: thoenissen/Reihitsu#2200.
- Base at claim: `origin/main` 1cff47b.

## Intake check

The goal is a code refactor no repository script runs; checked by reading `main`: the RH5114 code fix still restates the documentation-comment test inline at `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs:94-95` (the issue names the `Organization` folder; the file lives under `Layout`). `Reihitsu.Core` owns `SyntaxTriviaUtilities.IsDocumentationCommentTrivia`. The goal does not hold yet — the run goes on.

## Lane

Bug fix: a production path, no change doc, no visible output in question (the issue states no behavior changes).

Roles: skeptic (premise), test implementer (reproduction / coverage-first check), implementer, cleaner, spec checker, auditor, validator. Skipped: spec author — the lane runs it only for a clarification, and none is needed so far.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Issue path names `Organization/`; file is under `Layout/` | Treat the goal as the `Layout/` provider; "Done when" `rg` check applies to that provider file only | Skeptic `01-skeptic.md`; `agent-filed` goal adjusted on evidence | Refactor of a guard to an identical predicate | — |
| 2 | Skeptic | Take in `SyntaxIndentationUtilities.cs:396-400` (inline copy of `IsCommentTrivia`) as an adjacent fix? | No — follow-up candidate | `Reihitsu.Core` is not a component the run changes (`findings.md`, *Scope*) | Not changed in this run | — |
| 3 | Skeptic | Run the test implementer? | Skip it, recorded here | No behavior changes, nothing to reproduce; coverage-first: both cells are pinned by existing RH5114 tests (`FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective`, `NoDiagnosticWhenSingleLineDocumentationCommentEndsThePreviousLine`), per `01-skeptic.md` | Tests stay unchanged | — |
| 4 | Skeptic | Lambda or method group for the helper call | Left to the implementer; skeptic proposes a method group, as `FieldDeclarationSplitTransform.cs:70` | Internal style | Internal | — |

## Follow-up candidates

- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs:396-400` restates `SyntaxTriviaUtilities.IsCommentTrivia` inline (same class of private copy) — `01-skeptic.md`.
- `src/Reihitsu.Tooling/TriviaFreeCommentRemover.cs:59-65` (`IsComment`) restates `SyntaxTriviaUtilities.IsCommentTrivia` — `05-auditor.md`; can share one issue with the item above.

## Audited SHA

b1b5275901db336cacd3c5a77288c6a116981c5b (auditor: pass, no findings; base 1cff47b)

## Worklist / next step

Skeptic proceed; implementer c72b5a0 tests pass; cleaner clean; spec checker consistent; auditor pass. Next: validator, then issue manager, note, publish.
