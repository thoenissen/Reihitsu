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

Batch 1 (questions as asked: 01-spec-author with the corrections of 02-skeptic):

1. RH5114 behind an extern alias directive or a file-scoped namespace: A. The maintainer also wants something done for the extern alias directive itself (follow-up).
2. RH5501/RH5503 behind a directive: A, including a list that ends the file. The maintainer also wants something done for the `[Obsolete]` neighbour (follow-up).
3. A comment on that line: A (reported, no fix until the comment is moved).
4. A list that spans lines: A (later lines stay as written).
5. Rule pages of RH5501 and RH5503: A (the text of 02-skeptic).

Further wish, outside the run's issues: where not there yet, rules for the blank lines around these elements; the using directives, the file attribute list, and the type declaration behind it should each be separated by a blank line (follow-up).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | #2251's proposed fix keeps a comment on the directive's line | Goal dropped (`agent-filed`), subject to output question 3 | SHARED-FIX-017, unchanged, withholds a fix that splits a line a comment shares | An unchanged requirement decides it | spec-author commit |
| 2 | skeptic | #2251 says "the token in front of it"; the draft reports only behind a directive | Narrowed as drafted; the gap between two lists stays as SHARED-ATTR-004/005 decide | One shared line is not named twice; stated in the PR | Unchanged requirements decide that gap | spec-author commit |
| 3 | skeptic | A list over several lines with a comment on its opening line, or in front of it, and code behind its closing bracket loses today's fix | Accepted; the class is named in the PR's review notes. No output question | Rare class: every member violates RH5104; SHARED-FIX-017 withholds | Withholding a fix for a rare class is not in question (`sdd/policy.md`) | spec-author commit |
| 4 | skeptic | Missing semicolon between two using directives (CS1002) | No requirement and no test; keep today's comparison | Code with a syntax error, nothing in the issues needs it | Output does not change | - |
| 5 | skeptic | Three amendments (list that ends the file; `Why:` of SHARED-ATTR-031; rule-page text) | Accepted; routed to the spec author together with the answers | Correct against the specs | The page text is asked as question 5; the end-of-file list with question 2 | next spec-author commit |
| 6 | spec author | `namespace N; /* c */ using System;` (and behind an extern alias directive) was not shown to the maintainer | Follows the answered pattern of answers 1 and 3: RH5114 reports it, no fix. List it in the PR's review notes with before and after | Answer 3's reason is RH5114's existing treatment of a comment between two directives; SHARED-FIX-017 withholds the fix | An answered pattern gives exactly this output | 8e254bb |
| 7 | test implementer | `using System; [assembly: ...] /** c */ class C`: the fix is offered and breaks only the line in front of the list | Accepted; mention in the PR's review notes | SHARED-FIX-017 counts only comments RH5104 reports, and it names a comment that documents a declaration as one that does not count | An unchanged requirement gives exactly this output | 13f97dd |
| 8 | implementer | New public Core member `SyntaxTokenPositionUtilities.EndsHeaderElement`, now also used by the formatter's `MemberLineStartRewriter` instead of its private list | Accepted | Avoids a second statement of the same decision; small, no new type | The formatter's decision is meant to be unchanged; auditor and validator check it | fa1f91e |
| 9 | implementer | The RH5501/RH5503 fix is withheld when skipped text stands in the gap in front of the list | Accepted; the auditor judges whether it needs a test | Rewriting the gap would delete the text | Rare class (syntax error), a cheap check withholds the fix | fa1f91e |
| 10 | spec checker | Four wording findings (07-spec-checker) | Repair round 1: all four to the spec author; one test for the withheld fix at skipped text to the test implementer | The specs have to match the decided behavior; the withholding becomes a stated requirement and needs a covering test | No output changes | next commits |
| 11 | spec checker | Is the cleaner needed again in repair round 1? | Only when the new test changes C# (it does); the cleaner runs on that file | - | No output | - |
| 12 | spec author | SHARED-ATTR-008 is listed as clarified, not changed | Accepted | Its outcome for the lists it covered before is the same | Internal wording | 588faca |
| 13 | spec author | The separate-line fix may delete skipped text behind a list (`[assembly: A] ) class C`), on `main` and in the run's fix that breaks both sides; read, not run | Taken into repair round 1 as an adjacent fix, once a test reproduces it: the fix is withheld | Safety rail (SHARED-FIX-003), repairable in scope: same component, a cheap check, tested | Withholding a fix for a rare class (syntax error) is not in question | next implementer commit |
| 14 | test implementer | Decision 13 is reproduced for both inputs (09-test-implementer); no requirement states the withholding | SHARED-ATTR-008 states it, for every separate-line rule of the shared base; the implementer withholds the fix by a cheap check on the gap; the failing test also gets the SHARED-ATTR-008 tag. Name the fix for the defect on `main` in the PR's summary as an adjacent fix | One requirement owns the gap behind a list | Rare class (syntax error), the fix is withheld | next commits |
| 15 | spec checker | One low wording finding in SHARED-ATTR-008 (13-spec-checker) | Fixed by the spec author within repair round 1, before the auditor; no third spec check, the full audit reads the text | Wording of two sentences, no code or test | No output changes | next spec-author commit |
| 16 | auditor | `namespace` / `    N; using System;` (wrapped head): the RH5114 fix puts the directive at four spaces, and RH5204 then reports that line; the same for `{ extern alias X; using System;` on the brace's line | Accepted; named in the PR's review notes | The unchanged part of SHARED-USING-010 gives exactly this column | An unchanged requirement decides it | fa1f91e |
| 17 | auditor | Three low text findings (15-auditor) | Comments (#1, #3) to the cleaner, spec text (#2) to the spec author; proof by `scripts/verify-text-only.sh --base 22bf0f5`, no second audit | `lead.md`, section 7 | Text only | next commits |

## Follow-up candidates

- `issue` (the maintainer asked for it; 01-spec-author, 02-skeptic) A new rule for an extern alias directive that shares its line with the header element in front of it (`extern alias X; extern alias Y;`, `namespace N; extern alias X;`).
- `issue` (the maintainer asked for it; 02-skeptic) The other own-line attribute rules ignore the code in front of the list (`using System; [Obsolete]` above `class C`; confirmed for RH5505, RH5517).
- `issue` (the maintainer asked for it) Blank lines between the using directives, the file attribute lists, and the first type declaration. Target per the maintainer: `using System;`, blank line, `[assembly: Attr]`, blank line, `class C;`. Today: the formatter writes the blank line behind the using block (FMT-BLANK-023); it writes none between a file attribute list and the declaration behind it, nor behind an extern alias directive (FMT-BLANK-021 leaves both undecided); no analyzer rule reports either missing blank line. Open for the issue: whether two attribute lists stay together, the gap behind an extern alias directive, and that the RH5501/RH5503 fix was changed on purpose to insert no blank line (closed issue #726).
- `register` (02-skeptic) A member behind another header element on its line (`namespace N; class C`, `using System; class C`). No damage, no corpus hit in `src/`; Scruffy not available.

## Open output questions

None.

## Verified on `main`

Decision 13's defect was run on `origin/main` (d5716cb) in a separate worktree, LF: the RH5501 fix gives `[assembly: System.CLSCompliant(true)]` / `class C;` for `[assembly: System.CLSCompliant(true)] ) class C;`, and `using System; [assembly: CLSCompliant(true)]` / `class C;` for the list behind a directive. The `)` is deleted in both. Under CRLF only the reproduction's first ending was reached.

## State

Audit: `pass, text cleanup` on 22bf0f57e06a6fef1435d21ff2e718dd7262136d (full). Running in parallel: cleaner (16), spec author (17), issue manager (18, the three candidates marked `issue`). Then the text-only proof, validator (19), run note, register entry (candidate marked `register`), publish.
