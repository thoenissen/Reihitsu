# Lead — header-line-sharing

- Issues, in the prompt's order: thoenissen/Reihitsu#2252 (`agent-filed`), thoenissen/Reihitsu#2251 (`agent-filed`)
- Branch: `claude/exciting-noether-8umq23` (designated by the session); draft PR: #2539
- Lane: behavior-change. Both issues request new diagnostics of existing rules (RH5114; RH5501 and RH5503).
- Batch: both issues are the analyzer counterpart of FMT-BREAK-064 and share its mechanism (a header element sharing the line of the token in front of it).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.

## Intake check

Run on `main` at `d5716cb` with `scripts/apply-fix.sh` and `scripts/format.sh`, LF and CRLF, on the issues' inputs.

- #2252: the diagnostic goal does not hold: RH5114 reports nothing behind an extern alias directive (in the file and in a block namespace) or behind a file-scoped namespace head, and nothing is reported for `extern alias X;extern alias Y;`. The issue's "Today's output" for the formatter is outdated: the formatter now splits all of these (FMT-BREAK-064, `sdd/changes/2026-12/header-element-line-starts.md`).
- #2251: the diagnostic goal does not hold: RH5501 and RH5503 report nothing for a list behind a using directive or an extern alias directive on the same line. The formatter statement is outdated in the same way: the list already starts its own line.

## Maintainer's clarifications

None. The issue comments are agent text (triage only).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | #2251's proposed fix keeps a comment on the directive's line | Goal dropped (`agent-filed`), subject to output question 3 | SHARED-FIX-017, unchanged, withholds a fix that splits a line a comment shares | An unchanged requirement decides it | spec-author commit |
| 2 | skeptic | #2251 says "the token in front of it"; the draft reports only behind a directive | Narrowed as drafted; the gap between two lists stays as SHARED-ATTR-004/005 decide | One shared line is not named twice; stated in the PR | Unchanged requirements decide that gap | spec-author commit |
| 3 | skeptic | A list over several lines with a comment on its opening line, or in front of it, and code behind its closing bracket loses today's fix | Accepted; the class is named in the PR's review notes. No output question | Rare class: every member violates RH5104; SHARED-FIX-017 withholds | Withholding a fix for a rare class is not in question (`sdd/policy.md`) | spec-author commit |
| 4 | skeptic | Missing semicolon between two using directives (CS1002) | No requirement and no test; keep today's comparison | Code with a syntax error, nothing in the issues needs it | Output does not change | - |
| 5 | skeptic | Three amendments (list that ends the file; `Why:` of SHARED-ATTR-031; rule-page text) | Accepted; routed to the spec author together with the answers | Correct against the specs | The page text is asked as question 5; the end-of-file list with question 2 | next spec-author commit |

## Follow-up candidates

- `register` (01-spec-author, 02-skeptic) A new rule for an extern alias directive or a member behind another header element on its line. No damage, no corpus hit in `src/`; Scruffy not available.
- `register` (02-skeptic) The other own-line attribute rules ignore the code in front of the list (confirmed for RH5505, RH5517). No damage, no corpus hit in `src/`; Scruffy not available.

## Open output questions

Batch 1, asked in the chat: questions 1-5 of 01-spec-author with the corrections of 02-skeptic (question 2: neighbour RH5505 and the list that ends the file; question 3: neighbour between two lists; question 5: replaced text).

## State

Last step: skeptic (proceed, three amendments). Waiting for the maintainer's answers to batch 1. Next: fresh or continued spec author with the answers and the three amendments, status Accepted; then the test implementer.
