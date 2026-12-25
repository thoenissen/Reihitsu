# Lead record — 2482-brace-fix-following-comments

- Issue: thoenissen/Reihitsu#2482 (`agent-filed`, bug, milestone 1.10.0)
- Branch: `claude/trusting-clarke-ik03kg`; pull request: #2499 (draft)
- Lane: **tests**. Every requested behavior already holds on `main` (0aabc44), and no existing test pins its central case.
- Roles: skeptic, test implementer, cleaner, spec checker, validator. Skipped: spec author (no spec text is added), implementer and auditor (not in the lane).

## Intake check

`scripts/apply-fix.sh` for RH5405, RH5406, and RH5407 on `main` at 0aabc44, LF and CRLF, with `/// x` and `/** x */` behind the body:

| Body | Result |
|---|---|
| RH5405, below its `if`; followed by `/// lead` + statement, `// lead` + statement, a statement alone, the end of the method, `/// lead` + `else`; also an `else` body and a nested `if` | Fix offered. The brace closes behind the body's line, no empty line in front of `}`, the following comment and lines stay in place |
| RH5406, several lines below its `if`; followed by `/// lead` + statement, or the end of the method; also a nested `if` | Same |
| RH5407, an `if` body in front of `/// lead` + `else`, and an `else` body in front of `/// lead` + statement | Same |
| RH5405 and RH5407, on the line of its `if` (the issue's literal input) | Diagnostic reported, no fix offered |

The reported outputs were observed at 487bdf7. Commits on `main` since: da0ea35 (`sdd/changes/2026-12/comment-that-documents-nothing.md`, entry 13) and 0aabc44 (`sdd/changes/2026-12/comments-withhold-fixes.md`, SHARED-FIX-017).

Existing tests with a `///` or `/** */` comment behind the body:
- `RH5405BracesMustNotBeOmittedAnalyzerTests.SpecExampleDocumentationCommentsBehindTheHeaderAndTheBodyStayOnTheirLines`
- `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.DocumentationCommentsBehindTheHeaderAndTheBodyStayOnTheirLines`
- `RH5407UseBracesConsistentlyAnalyzerTests.DocumentationCommentsBehindTheElseAndTheBodyStayOnTheirLines`

None of them has a comment on its own line in front of the code behind the body.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Lane of an issue labeled bug-fix whose behavior already holds | Tests lane, `Closes #2482` | Goal holds, central case not pinned (`squad/lead.md`, section 3); the "Done when" asks for a code-fix test per rule | No output changes | – |
| 2 | Intake | The issue's required output shows a fix for a body on the line of its `if`; `main` offers none | Keep `main`; the PR states the difference | The goal is a proposal (`agent-filed`), and the accepted change doc `comments-withhold-fixes.md` (SHARED-FIX-017) decided it | Decided by an accepted change doc | – |
| 3 | Skeptic | Which of the 14 inputs in `01-skeptic.md` get tests | Inputs 1, 2, 4, 8, 9, 11, 13, 14 | They cover the issue; the other six pin branches of a shared helper that its own tests cover | No output changes | – |
| 4 | Skeptic | Issue or register for the comment that documents a type below a top-level `if` | Register | The text and the documented type stay the same, so no user code is damaged; no corpus file is named | Outside the issue; today's output stays | – |
| 5 | Validator | The default run is split into one `test.sh --project` call per project, run side by side, although `roles/validator.md` says never to split it | Split | The session's instructions ask for slow suites to be split and run at the same time; the set of projects and tests is the same | Process only | – |

## Follow-up candidates

- `register` — RH5405, RH5406, RH5407: a comment behind the body that documents the type directly below a top-level `if` moves to its own line below the brace (`01-skeptic.md`, *Follow-up candidates*).

## State

Skeptic done (proceed). Next: test implementer, cleaner, spec checker, validator, publish.
