Role: spec checker
Commit: 34644c8
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. No finding puts a visible output in question; all four are requirement wording, and no production code or test has to change for them.

## thoenissen/Reihitsu#2252

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 4 (low) | 2 | `sdd/specs/analyzer/RH5114.md`, RH5114-001, last sentence | "A directive behind any other token ... MUST NOT be reported" is new in the diff and contradicts the code for a missing semicolon: in `using System using System.Linq;` the token in front of the second directive is `System`, and `StartsOnLineOfPreviousElement` still reports it, because that token lies in a using directive (decision 4 keeps this; found by reading the code, no run and no test). Narrow the MUST NOT to what is decided, such as the opening brace of a namespace. | spec author |

## thoenissen/Reihitsu#2251

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/shared/attribute-targets.md`, SHARED-ATTR-008 (unchanged) | It says the separate-line fix MUST replace the gap between the list's `]` and the first token after it with a line break. That was true while every reported list was reported for that gap. A list that only SHARED-ATTR-031 reports now gets a fix that leaves this gap as written (SHARED-ATTR-032, SHARED-ATTR-005 "MUST NOT change that gap"). For `using System; [assembly: A]` followed by `// c`, a blank line, or `#if` on the next lines, 008 contradicts 032, the code, and `TriviaBelowAListBehindUsingDirectiveStaysAsWritten`; followed literally it would drop the comment. Scope 008 to a list SHARED-ATTR-004 reports, and add 008 to the change doc's affected requirements. | spec author |
| 2 | 2 | SHARED-ATTR-032; `TargetAttributePlacementCodeFixProviderBase.TryGetFixableAttributeList` | The fix is withheld when the gap in front of the list holds anything but whitespace, which includes text the parser skipped. For comments SHARED-FIX-017 says the same; for skipped text no requirement does, and 032 says the fix MUST replace the gap. No test (decision 9 leaves the test to the auditor). State the withholding in 032. | spec author |
| 3 (low) | 2 | SHARED-ATTR-032, second paragraph | The list after "as SHARED-FIX-017 states" names "a comment on the line of the list's opening bracket, inside the list or behind it". `CommentThatDocumentsTheDeclarationBehindTheListDoesNotWithholdTheFix` offers the fix with a documentation comment behind the list on that line, which SHARED-FIX-017 does not count. Say "a comment that SHARED-FIX-017 counts". | spec author |

## Whole run

No finding of its own.

## Checked

1. Change doc: ok. Required and present, `Accepted`, has `Visible output changes`, no task list; the five maintainer answers are under `Decisions`, the `namespace N; /* c */ using System;` output follows answer 3, and the lost fix is a withheld fix for a rare class, recorded as such.
2. Specs match the diff: findings 1 to 4.
3. IDs: ok. SHARED-ATTR-031 and SHARED-ATTR-032 are the next free numbers, at their sorted position; nothing removed.
4. Code owners: ok. No owner added, renamed, or removed; `sdd/specs/README.md` matches. `SyntaxTokenPositionUtilities` stays a general-purpose utility without an owning spec.
5. User documentation: ok. RH5501 and RH5503 carry the text of answer 5, no formatter mention, footer present, examples unchanged; RH5114 needs no change.
6. Open questions: ok. Questions 1 to 5 are answered; the other candidates are under `Follow-up candidates` in `00-lead.md`; none is written into a spec.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368`.
8. Tags: ok. The tags in the diff match the `Tests` tables, and every requirement under the spec author's `Examples for the tests` is tagged.
9. Nothing left behind: ok. Only `sdd/work/header-line-sharing/`.
