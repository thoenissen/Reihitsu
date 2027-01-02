# Lead — comma-comment-line-terminators

- Issue: thoenissen/Reihitsu#2604
- Branch: `claude/issue-2604-comma-comment-line-terminators`; draft PR: thoenissen/Reihitsu#2635
- Lane: `bug-fix` — observed versus expected difference against FMT-UNSUP-009 ("every line break in the text").
- Roles run: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author (no clarification known yet).

## Intake check

`scripts/format.sh` on the issue's argument-list input at `fdd8624`, one file per terminator:

| Terminator | Result |
|---|---|
| LF, CRLF, CR | refused with FMT-UNSUP-009's reason, file unchanged |
| U+2028, U+2029, U+0085 | formatted to `M(a // c,` / `b);` — the comma is inside the comment |

The goal does not hold yet; the run goes on.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Should FMT-UNSUP-009 name the five line terminators? | No; the spec stays unchanged and no spec author runs | "Every line break in the text" already covers them | The unchanged requirement gives exactly one output | – |
| 2 | Skeptic | U+2029, which the issue does not name | Part of the run | Same class, same decision | The unchanged requirement demands the refusal | 60b4020 |
| 3 | Skeptic | Architecture finding: the precheck holds a private copy of the line-terminator check | The precheck uses the shared owner | Removing the copy is the repair; it stays in the component the run changes | Output follows the unchanged requirement | 60b4020 |
| 4 | Skeptic | Shapes refused today with another shape's reason (multi-line comment, `#region`, omitted type argument, tuple type in a declaration) | They give FMT-UNSUP-009's reason | The precedence the spec states | Unchanged requirements give the reason | 60b4020 |
| 5 | Auditor | Hint: the RH3202 test has no lone-`\r` row | No row added | The formatter test pins `\r` at the same check; adding it would repeat the audit | The behavior holds as run by the auditor | – |

## Follow-up candidates

From `01-skeptic.md`; each is a private copy of the line-terminator check, damages no user code, and has no corpus hit:

- RH3201 fix leaves a trailing space — `register`
- RH5401 fix (RH5419 shares the helper) offered where LF withholds it — `register`
- RH5603 does not report a file ending in U+2028 — `register`
- RH2109 `StartsLine` (read, not run) — `register`
- `CommentPositionUtilities.cs:48`, `FormattingTextAnalysisUtilities.cs:330` — `register` (cleanup)

## State

- Audited SHA: ecfab77bf60a8354deaa1e566c45061c9a375d82 (pass, no findings)
- Last step finished: auditor (`06-auditor.md`, pass). Next: validator (`07-validator.md`), then publish.
