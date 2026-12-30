# Lead — attribute-list-in-front

- **Issue:** thoenissen/Reihitsu#2542, `agent-filed` (its goals are proposals). Milestone 1.12.0.
- **Branch / PR:** `claude/festive-mayer-vjhw5x`, draft PR 2549.
- **Lane:** behavior-change — the issue asks for new diagnostics and names an open output question.
- **Roles run:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. **Skipped:** none.
- **Clarifications:** the issue's one comment is agent text (scheduling: goes before #2543, whose rules judge this fix's output). No maintainer clarification.

## Intake check

The goal does not hold yet. The issue's two inputs, run on `b670827` with `scripts/apply-fix.sh`: RH5505 and RH5517 report `no-diagnostic` under LF and CRLF. `scripts/format.sh` splits both inputs as the issue shows.

Context: `sdd/changes/2026-12/header-element-diagnostics.md` holds the maintainer's answers for the same question on RH5501 and RH5503 (its *Decisions*).

## Maintainer answers

First batch, asked in the form of 01-spec-author.md, *Output questions*. The maintainer took the recommended option for each:

1. **1A** — a list behind the element in front of it (directive, file-scoped namespace head, type, member, accessor, enum member with its comma) is reported, and the fix breaks the line on both sides where both share it.
2. **2A** — the first list behind an opening brace (type, enum, extension block, accessor list, block) is reported, and the fix moves it off the brace's line. The one-line auto-property stays unreported.
3. **3A** — the list of a local function behind a statement and behind a `case` label is reported, next to RH5103 where that reports too.

The message also named, without a question, the cases 01-spec-author.md lists as settled and the withheld fix inside an initializer (decision 2); the maintainer raised no objection.

Second batch (questions 1 and 2 of 02-spec-author.md, question 3 of 03-skeptic.md). The first answer's numbering was unclear and was asked back; the maintainer confirmed this reading:

1. **1A** — the new *How to fix it* text on the twelve rule pages.
2. **2A** — a list behind a namespace's `{` or `}` and behind a top-level statement is reported and fixed.
3. **3B, against the recommendation** — a list behind an empty statement is reported and fixed too, in every place the question listed; all these lists should be reported, and the formatter is adjusted to match. The list behind a `goto` label stays unreported (first batch).
4. **Formatter, option A (recommended)** — everything behind an empty statement starts its own line, in a block, in a `case` section, and in top-level code, there also a type (`; class C`). An empty statement behind another statement stays on that statement's line (`i++;;`). Shown outputs, before -> after (the first token behind the `;` goes to the next line, no blank line added):
   - `; [A]` + line break + `void L()` -> `;` / `[A]` / `void L()`
   - `; void Q()` -> `;` / `void Q()`
   - `; i++;` -> `;` / `i++;`
   - `i++; ;` -> `i++;;` (unchanged from today)
   The formatter change is made in this run and PR.

Third batch (question 1 of 04-spec-author.md): **A (recommended)** — empty statements in a row stay together (`; ;` -> `;;`, `i++; ; ;` -> `i++;;;`); only other code behind them starts a new line. The message also named the outputs that follow from the earlier answers (blank line above a type behind `;`, `case 1: ;` / `break;`, the `{` behind `;`, the code fixes that lay out statements); the maintainer raised no objection.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | How is the requirement stated? | By its cause: the first list of a declaration whose `[` stands on the line of the token in front of it, with the exclusions the answers give | A list of token kinds would miss members | Spec wording; the answers fix the outputs | |
| 2 | spec author | Fix for a list inside an initializer (SHARED-ATTR-009) whose line has to break in front | Withheld | No column is known there; computing it is the machinery `sdd/policy.md` rules out | Rare input class, withheld by *Code-fix coverage*; name it under the PR's review notes | |
| 3 | skeptic | Wording of SHARED-ATTR-031 (findings 2 and 4) | State it by exclusion as 03-skeptic.md, *Internal choices*, recommends; RH5501 and RH5503 compare only a list whose parent is the compilation unit | The token list missed a directive in front of a top-level local function, which 1A covers; a pinned test decides RH5501 | 1A and an existing test decide the outputs | |
| 4 | skeptic | Scope of SHARED-ATTR-033 (finding 3) | Inside an initializer or anonymous object, withhold the fix for every list of a declaration whose first token stands behind code on its line | Refusal by the cause; same reason, no more cost | Rare input class, withheld by *Code-fix coverage*; name it under the PR's review notes | |
| 5 | skeptic | Architecture finding: SHARED-ATTR-032 and SHARED-ATTR-026 both decide the gap in front of a member's list | One owner per gap, in this run: SHARED-ATTR-032 owns the gap in front of the list, SHARED-ATTR-026 the gap behind the declaration, and SHARED-FIX-007 alone says which side a comment stays on; the code follows the same ownership | The run introduces the second statement; both components are the ones it changes | Same outputs either way; a growth above about 100 production lines or a new type is reported back first | |
| 6 | lead | When to write the skeptic's amendment | After the second batch, in one pass with its answers | Questions 2 and 3 change the same requirement; amending twice would rewrite it twice | Order of work only; the message names what the amendment adds | |
| 7 | lead | Does the amendment need a second skeptic pass? | Yes, on the formatter part and the empty statement only | The first pass never saw a formatter change | Order of work only | |
| 8 | skeptic (second pass) | The three wording corrections of 05-skeptic.md (FMT-BREAK-006 last sentence; SHARED-ATTR-032 comment on the line of the first list; SHARED-ATTR-032 skipped text in front of the first list withholds the fix) | Accept all three | They state what the code does or refuse a rare class | 1 and 2 change no output; 3 withholds a fix for code with a syntax error, a rare input class (*Code-fix coverage*) | |

## Follow-up candidates

- RH3102's fix turns an indented `; i++;` into `i++;` in the first column (05-skeptic.md) — `register`: only whitespace, no corpus hit.
- The formatter leaves a type on the line of an empty top-level statement, against FMT-BREAK-007 (03-skeptic.md) — taken into the run by the maintainer's answer 4 of the second batch; no follow-up.
- Register work for the note's commit (04-spec-author.md, *Follow-up candidates*): delete `block-behind-empty-statement-on-its-line.md` and the sentence in `block-open-brace-two-owners.md` that points to it; narrow `member-behind-empty-top-level-statement-or-directive.md` to an empty statement behind a directive.
- `squad/deferred/rh5517-attributed-enum-member-behind-another.md`: its *Output today* becomes stale with this change (02-spec-author.md) — `register`; the lead updates the entry in the note's commit.

## For the PR review notes

- Fix withheld inside an initializer for a list behind code on its line (decision 2).
- Fix lost for a list that spans lines, shares the line of its `[` with a comment, and has its declaration behind it (02-spec-author.md).
- Fix withheld where text the parser skipped stands in front of a declaration's first list; offered today (decision 8, 06-spec-author.md).

## State

Last step finished: audit passed with one text finding (13-auditor.md), audited SHA 906f4738b416cd7d36207ce23f36b54e73c32e69; re-check of the repair consistent (12). Running: fresh spec author for the text finding (14-spec-author.md), to be proven with verify-text-only.sh against the audited SHA. Next: validator (15), issue manager only if a candidate is marked issue (none is), publish.
