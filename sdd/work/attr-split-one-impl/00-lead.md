# Lead — attr-split-one-impl

- Issue: thoenissen/Reihitsu#1555 — `agent-filed` (goals are proposals). Labels: analyzer, formatter, maintenance. Milestone 1.8.0. No comments.
- Branch: `claude/loving-allen-lfwv52` (session-designated). Draft PR: thoenissen/Reihitsu#2168. Base at claim: `f487f27`.
- Slug: `attr-split-one-impl`.
- Lane: **bug-fix** (provisional). Reason: the issue asks to remove a duplicated implementation (the code fix's attribute-list split vs. the formatter's FMT-STRUCT-028 split) with production paths and no visible output change intended (SHARED-ATTR-017 output stays, formatter output unchanged), so no change doc; its `Lane:` line also says bug-fix.
- Roles: spec author only for a clarification; skeptic (premise check); test implementer (reproduction, then matrix); implementer; cleaner; spec checker; auditor; validator.

## Intake check

`scripts/apply-fix.sh` on `main` (`f487f27`) with the issue's two-pass input (`[A,` + line break + ` B]`):

- RH5514 on a method: `fixed (1 action(s), 1 iteration(s))`, output `[A]` / `[B]` at the list's indentation, LF and CRLF.
- RH5506 on a type: `fixed (1 action(s), 1 iteration(s))`, output `[A]` / `[B]`, LF and CRLF.

The reported two-pass defect does not show on the surface checked. Per `lead.md` section 3, the test implementer runs a reproduction-only pass first. The issue's main goal (one split implementation) is a structural goal independent of that evidence.

## Maintainer answers

- Escalation 4 (two-pass evidence not reproduced; options A request evidence, B accept and close, C continue with the structural goal): **C** — continue: the code fix's split is to reuse the formatter's split with its separators passed in, output unchanged (SHARED-ATTR-017 for the code fix, formatter output unchanged). PR goes back to `Closes #1555` and notes that the two-pass evidence did not reproduce.

- Escalation 10 (declare unsupported a line break between an attribute list's target specifier and its first attribute). The maintainer asked whether it could instead be joined onto one line; offered A keep / B declare / C1 join in a follow-up issue / C2 join in this run. Answer: **C1** — not declared; this run stays output-neutral; a follow-up issue carries the join: for `[method:⏎    A, B]` both the code fix and the formatter write `[method: A]` / `[method: B]` (as they already do for a bare `[⏎    A, B]`); a comment between the specifier and the attribute keeps the line as written and the fix stays withheld.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Not reproduced | Run spec checker and validator before or after asking escalation 4? | Ask first; run them once the answer decides which roles follow | If the maintainer chooses to continue, the remaining roles run anyway and a spec-checker/validator pass now would be repeated | Ordering of internal roles only | — |
| 2 | Skeptic | Issue goal "one split decides which lists split" | Narrow to: one shared construction decides what each created list holds between its brackets, given the original list and the separator; which lists split stays with each caller | Sharing the selection would make a single fix split the owner's other lists (against SHARED-ATTR-017 "change nothing else") or carry the code fix's withholdings into the formatter (`02-skeptic.md`, *Issue goals*) | Dropping the selection part changes no output; the narrowed goal keeps both surfaces' outputs unchanged | — |
| 3 | Skeptic | Issue's two-pass evidence paragraph | Drop it; PR states it did not reproduce | Not reproduced (`01-test-implementer.md`) and does not follow from the code (`02-skeptic.md`) | No output involved | — |
| 4 | Skeptic | Where the shared per-list split lives | `Reihitsu.Core`, next to `MergeAttributeListGroup` | Matches the merge the issue cites; needs only `AttributeTargetUtilities.WithAttributeLists` | Placement is internal | — |
| 5 | Skeptic | Pin the formatter's output for trivia in front of `]` (cell f02) | Yes, as a characterization test whose comment says FMT-STRUCT-028 leaves that trivia outside its requirement | The refactor touches exactly this trivia, and the maintainer's answer keeps formatter output unchanged | Pins today's output; the open question about it is a follow-up | — |
| 6 | Skeptic | Clarify SHARED-ATTR-017: a created list holds only its specifier (with its trailing whitespace) and its attribute | Yes; spec author runs for this clarification (bug-fix lane allows it) | So the trivia-before-`]` cells test a stated requirement | States today's output (cells 1–4, 7–11 of `02-skeptic.md`) | — |
| 7 | Implementer | New public member `AttributeTargetUtilities.CreateSplitAttributeLists` in `Reihitsu.Core` with a `bool` for the trivia mode | Accept; keep the `bool` rather than a new enum | Decision 4 places it there; a `bool` avoids a new type for two callers | Internal API (`sdd/policy.md`, *Supported inputs*) | `89dfb95` |
| 8 | Implementer | No direct `Reihitsu.Core.Test` test for the new method | Accept | Both callers' handed-over tests pin its outputs exactly (`04-test-implementer.md`) | Tests only | — |
| 9 | Audit 1 | Finding #1: split fix on a reported list with a syntax error (missing `]`) merges the last attribute into the next token (PR-introduced); base already breaks the same class for a line break behind the missing `]` and for `[A,, B]` | Refuse the class by its cause: withhold the split fix when the reported list holds a syntax error (missing token or a diagnostic inside the list); take the base-broken members in as an adjacent fix, since the same guard covers them. Repair round 1: spec author (record the withheld case next to SHARED-ATTR-019/023), test implementer (reproduction, both sides), implementer, cleaner, spec checker, auditor on the repair, validator | A list with a syntax error is a rare input class (`sdd/policy.md`, *Code-fix coverage*); the guard is a cheap syntactic check | Withholding a fix for a rare input class puts nothing in question (`maintainer.md`) | — |
| 10 | Repair 1 | Implementer left two outside-edge rows untested (a token skipped behind `]`; a malformed doc comment in front of the list), where the fix stays offered | Route to the test implementer before the cleaner, so both sides of the new condition are tested (FC-003) | Cheaper now than as an audit finding | Pins the fix staying offered, as SHARED-ATTR-025 states | — |

## Follow-up candidates

- Formatter · a line break in front of an attribute list's `]` (`[B⏎    ]` becomes `[B⏎     ]`); no spec decides it, not specific to the split; the accessor path shows the same one-column shift (`04-test-implementer.md`). Source: `02-skeptic.md`, *Follow-up candidates* (carries the output question).
- Formatter · `[/* c */ A, B]` becomes `[/* c */A, B]` (space between a block comment behind `[` and the attribute removed); no split involved. Source: `04-test-implementer.md`.
- Join a line break between an attribute list's target specifier and its first attribute onto one line, in the code fix (SHARED-ATTR-023 specifier clause lifted) and in the formatter: maintainer's answer C1 to escalation 10 (see *Maintainer answers*), carrying that answer.

- Issue manager → `18-issue-manager.md`: created thoenissen/Reihitsu#2172 (line break in front of `]`), thoenissen/Reihitsu#2173 (`[/* c */ A, B]` space), extended thoenissen/Reihitsu#1549 (C1 join).

## Worklist / next step

- Done: test implementer reproduction pass → `01-test-implementer.md`, verdict **not reproduced** (commit `1269dfd`; five characterization tests in the RH5514 analyzer and formatter test classes, all green).
- Per *Not reproduced*: PR link changed to `Refs #1555`; escalation 4 asked (request evidence / accept and close / continue with the structural goal anyway).
- Maintainer answered C. `Closes #1555` restored.
- Spec author skipped: bug-fix lane, no clarification needed so far (no visible output changes; SHARED-ATTR-017 and FMT-STRUCT-028 stay as they are).
- Done: skeptic → `02-skeptic.md`, verdict proceed narrower (commit `c986dbf`). No output questions.
- Escalation 10 asked: declare unsupported a line break between a list's `[` or specifier `:` and its first attribute (skeptic recommends not declaring). Run refuses the class locally meanwhile (code fix already withholds it, SHARED-ATTR-023).
- Answered C1.
- Done: spec author → `03-spec-author.md` (commit `cfd4415`), clarification written, no open questions.
- Done: test implementer matrix → `04-test-implementer.md` (commit `b772b5e`), all tests green on `main` behaviour (output-neutral refactor). FC-046 cost check left to the auditor.
- Done: implementer → `05-implementer.md` (commit `89dfb95`), tests pass; production 3 files +90/−61, no new type.
- Done: cleaner → `06-cleaner.md` (commit `80581d7`), clean, Release build 0 warnings.
- Done: spec checker → `07-spec-checker.md` (commit `b0f923b`), consistent, no findings.
- Done: auditor → `08-auditor.md` (commit `2f312dc`), audited SHA `33efca2`, base `f487f27`: **findings** (#1 high, PR-introduced). Escalation 10 for the syntax-error shape: not an option — a file with a syntax error is already refused by the formatter (FMT-PIPE-005), so the precheck has nothing to declare.
- Repair round 1 (decision 9): spec author → `09-spec-author.md` and test implementer → `10-test-implementer.md` (parallel), then implementer → `11-implementer.md`, cleaner, spec checker, auditor (repair only), validator.
- Done (repair 1): spec author → `09-spec-author.md` (commit `4902f71`, new SHARED-ATTR-025); test implementer → `10-test-implementer.md` (commit `9342936`), reproduced (16 withheld rows failing, 10 kept-fix rows green).
- Done: implementer → `11-implementer.md` (commit `a03fb60`), tests pass.
- Done: test implementer → `12-test-implementer.md` (commit `cfeaaa9`), edge rows green.
- Done: cleaner → `13-cleaner.md` (commit `b0e2a63`), clean (one MSTEST0037 rewrite, assertion unchanged).
- Done: spec checker → `14-spec-checker.md` (commit `2f98f70`), consistent.
- Done: auditor (repair) → `15-auditor.md` (commit `b772c28`), audited SHA `ae4235a`: **pass, text cleanup** (finding #2: headings and `Why:` of the withholding requirement in 14 split-mode rule specs omit the syntax-error cause).
- Done: spec author → `16-spec-author.md` (commit `db5d15c`), text only (14 rule specs, no `.cs`).
- Next: validator → `17-validator.md`; publish.
