# Run rh5104-comment-kinds

- Issue: thoenissen/Reihitsu#1433 (`agent-filed`: its goals are proposals)
- Branch: `claude/kind-ptolemy-qzksw4`; draft PR: thoenissen/Reihitsu#2441
- Lane: **behavior-change** — the issue changes what RH5104 reports and rewrites RH5104-001 and RH5104-002, so a change doc is due.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Intake check

Run on `main` (1787428) with `scripts/apply-fix.sh --diagnostics-only RH5104`; the script parses with documentation comments on.

- **Q3** — does not hold yet: `void M() { } /// tail` (last member and in front of another member) and `M(); /// tail` inside a body are not reported; neither are the `/** */` twins.
- **Q5** — does not hold yet: the comment in `M($"""⏎{x}⏎""" /* c */);` and in `M($@"a⏎{x}" /* e */);` is not reported.
- **Q6** — superseded, stated in the issue's comment of 2026-10-25 and by RH5104-005 as it stands. Not part of the run.
- The issue's blocker thoenissen/Reihitsu#951 is closed.

## Context

- thoenissen/Reihitsu#1077 (open) records for RH5104 that a `/** */` that documents nothing is an ordinary block comment (P6, from thoenissen/Reihitsu#1117 Q2). SHARED-COMMENT-001 states the same for every comment kind.
- Environment: the .NET 11 SDK is in `~/.dotnet`; the scripts find it.

## Maintainer answers

Batch 1 (shape questions 1-3 of `01-spec-author.md`), answered `1A, 2A, 3A`:

1. A `///` or `/** */` behind code that documents the next member or enum member: not reported in any documentation mode.
2. A documentation comment in front of its own member on the same line: not reported in any documentation mode.
3. A `///` or `/** */` that documents nothing, but that the fix would move in front of a declaration that takes documentation (behind the last member): reported, no fix offered. Where the moved comment still documents nothing, the fix is offered and keeps the comment's text.

Batch 2 (questions 1 and 2 of `03-skeptic.md`), answered `1A, 2A`:

1. Every comment outside a multi-line interpolated string that shares a line with code is reported, in front of the string and behind it. Behind the string no fix is offered; in front of it the comment is moved.
2. A comment that starts with `/***` is an ordinary comment in every documentation mode: reported and moved by the fix, as today, also where it ends up in front of a declaration.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | `dotnet-install.sh` is unreachable; stop or install otherwise? | SDK 11.0.101 unpacked into `~/.dotnet` from Microsoft's package feed, checksums and signature verified | Same vendor and version, on an allowed host | Environment only | – |
| 2 | Spec author | Cover a `/** */` that documents nothing together with `///`? | Yes | SHARED-COMMENT-001 treats every kind alike; the maintainer's answer to thoenissen/Reihitsu#1117 Q2 decides the output | Answered in thoenissen/Reihitsu#1117 Q2 | – |
| 3 | Spec author | How is the interpolated-string exemption stated? | By position: between the first and the last token of a multi-line interpolated string | The issue asks to replace the token-ownership wording; answer thoenissen/Reihitsu#1117 Q5 | Output decided by that answer | – |
| 4 | Spec author | Issue goal Q6 and the shared string-line helper constraint | Dropped | Settled by RH5104-005; RH5104 does not use the helper | No output changes | – |
| 5 | Skeptic | Architecture finding: what counts as `/** */` by its text is stated in several places that differ on `/***` | Narrow: the shared helper and SHARED-COMMENT-001 stay; RH5104 states and reads its own answer from the parsed tree's classification; the cleanup goes to the deferred register | An RH7501 test pins the helper's text reading; correcting the shared clause touches rules outside the run | The output for `/***` is question 2 of batch 2 | - |
| 6 | Skeptic | Fix for a `///` behind the first top-level statement | Keep the draft (fix offered) | CS1587 means it documents nothing; answer 3A offers the fix there; the `Why` of RH5104-008 is corrected | Follows answer 3A | - |
| 7 | Skeptic | Change doc overstates RH8303 and which comments in front of a string are exempt today | Correct the text | Facts checked by the skeptic | Text only; answer 1A names `/** */` and every member | - |
| 8 | Skeptic | Last sentence of RH5104-008 (documentation mode) | Keep; test the fix in `Parse` and `Diagnose` | No known host passes `None` to a code fix | Not reachable | - |
| 9 | Implementer | `CommentPositionUtilities` changes although other rules use it | Accept: `GetDocumentationStartIndex` extracted, `GetDeclarationStartingWith` linear in depth | The cost tests need both, and a private copy would restate the shared rule | Answers for the other consumers are meant to stay the same and their tests pass; the auditor checks it | 487603b |
| 10 | Implementer | Adjacent fix: `SyntaxTriviaUtilities.FindTrivia` in the RH5104 fix | Not taken; sighting in the register entry `per-line-findtrivia-without-shared-helper.md` | Four other callers stay, so the entry stays; the fix makes one lookup per diagnostic | Cost only | - |
| 11 | Spec checker | Re-run the cleaner after repair round 1 (one sentence of RH5104-009)? | No; the spec checker re-checks that sentence only | The repair changes one Markdown sentence: nothing to format or build | Wording only | 01876ec |
| 12 | Auditor | Cleanup in `squad/deferred/horizontal-whitespace-skip-copies.md` names two helpers of the RH5104 fix file | Not taken in this run | This run does not change those helpers; the fix text they produce has to stay byte for byte the same | Internal | - |
| 13 | Repair round 2 | Re-run the spec checker? | No | The repair removes a filter that decided nothing; no spec, document, test, or requirement tag changed since its last pass, and the auditor checks the repair against the spec | Output unchanged | 3b404af |

## Follow-up candidates

- RH5034 does not report `/*** note ***/` between a documentation comment and its declaration (`03-skeptic.md`): `register` - damages no user code, no corpus hit.
- What counts as `/** */` by its text is stated in several places that differ on `/***` (`03-skeptic.md`, *Architecture findings*): `register`, cleanup.

## For the PR

- `Refs #1077`: its RH5104 instance is done here.

## Next step

Audit passed (`14-auditor.md`); audited SHA b8b0e1625e6b70fdaebed098aedb4bad0bedea0b. Validator, then section 8: run note, register (decision 10 sighting, two new entries), delete this folder, publish. No issue-manager candidates.
