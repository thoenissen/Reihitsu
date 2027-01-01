# Lead — embedded-statement-own-line

- Issue: thoenissen/Reihitsu#2233 (`agent-filed`; goals are proposals, except the recorded maintainer decisions below)
- Branch: `claude/issue-2233-embedded-statement-own-line`; draft PR #2567
- Lane: behavior-change — requested new diagnostics and a new rule
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped
- Started by the coordinator session (`@parent`), which hands out rule IDs and shared requirement numbers

## Intake check (on `f3add54`)

The goal does not hold yet. Fixtures run with `scripts/apply-fix.sh --diagnostics-only` and `scripts/format.sh`:

- `while (b) if (x) { } else if (y) { M(b, y, x); }`: only RH5403 reports, once, on the last block. RH5103, RH5204, RH5402, RH5405, RH5406, RH5407 report nothing.
- `while (a) if (c > 0) { c--; }`: only RH5403 reports, on the block.
- One-line unbraced bodies of `while`, `do`, `for`, `foreach`, `lock`, `using`: none of the seven rules reports. RH5405 reports the one-line bodies of `if` and `else`.
- Whole-document formatting now braces the unbraced body of every one of these statements and puts each brace on its own line (thoenissen/Reihitsu#2412, merged after the issue was written; `sdd/changes/2026-12/brace-embedded-statements.md`). The issue's expected layout, with an unbraced `while` body, is no longer what whole-document formatting writes for these inputs. FMT-BREAK-073 still applies to bodies that stay unbraced.

That change doc records that RH5405 and RH5406 are not widened to the bodies the formatter braces. It concerns missing braces; the issue asks for a report on line placement.

## Maintainer clarifications in the issue

- Item 1 is decided as a **new rule**: an embedded statement that shares its owner's header line is reported, for more than an `if` on a `while` line; its fix moves the statement to its own line, one level deeper than its owner. The rule has to work for a body that is not braced.
- The RH5403 fix result on `while (a) if (c > 0) { c--; }`, which keeps the `if` on the `while` line with the braces under the `if`, stays.
- A fix that goes through the formatter gets no special handling for the shape; its output is what the general mechanism gives. Otherwise `{` stands under the `else` of an `else if`, or under the `if` of a plain `if`.
- Open: items 2 and 3 (new rule or widening per item), and whether the new rule also covers the unbraced bodies of `if` and `else`.

These are recorded in an agent-written issue text, so they are summaries, not quotes.

## Maintainer answers

Batch 1 (questions and options in `01-spec-author.md`): the maintainer chose the recommended option of every question, `1A, 2A, 3A, 4A, 5A`, and gave no further reason.

1. **1A** — the new rule reports the bodies of `while`, `for`, `foreach`, `lock`, `using`, `fixed`, and `do`, a complete list; `if` and `else` bodies stay with RH5405 alone.
2. **2A** — its fix moves the statement one level deeper, adds no braces, and gives the `while` of a `do` its own line.
3. **3A** — a body that is only `;` is not reported by the new rule.
4. **4A** — RH5403 also reports an empty block on one line, for the statements it covers today, whichever line the block stands on; `try` and `finally` stay unreported; no fix for a block that holds a comment.
5. **5A** — a second new rule reports an `else`, with or without an `if` behind it, on the line of the closing brace in front of it; its fix moves only the `else`. `catch`, `finally`, the `while` of a `do`, and an `else` behind an unbraced body stay unreported.

Batch 2: the maintainer again chose the recommended option of every question, `1B, 2A, 3A, 4A`, and gave no further reason.

1. **1B** (`03-skeptic.md`, question 1) — every reported statement of that question gets the RH5120 fix; where its later lines cannot move along, it is laid out like formatted code, without new braces around it.
2. **2A** (`03-skeptic.md`, question 2) — the `else` goes under its `if`, also when the `if` does not start its line.
3. **3A** (`03-skeptic.md`, question 3) — an `else` behind the closing brace of a loop that is the unbraced body of the `if` is not reported.
4. **4A** (`02-spec-author.md`, question 2) — only the `else` line moves; the later lines of the condition stay as written. The question told the maintainer that RH5302 then reports the condition and that its fix gives the layout of B.

The same message told the maintainer decision 3 below as decided.

Batch 3 (questions of `04-spec-author.md`): the maintainer chose the recommended option of both, `1B, 2A`, and gave no further reason.

1. **1B** — the RH5120 fix adds no braces anywhere, inside the moved statement neither: not for the body of an `if` or `else`, of a loop, `using`, `lock`, or `fixed`, nor in a switch section.
2. **2A** — when the closing brace in front of the `else` starts its line, the `else` goes under that brace; behind a block on one line it goes under its `if`, as batch 2 decided.

Batch 4: the maintainer chose the recommended option A for the texts of the two new rules and gave no further reason; the texts in the code stand:

- RH5120, title and message: "Embedded statements must start on their own line"; fix: "Move embedded statement to a new line".
- RH5121, title and message: "An else must start on its own line"; fix: "Move else to a new line".
- The question stated that RH5403 keeps its title, message, and fix title, although it now also reports empty blocks.

Batch 5 (finding 1 of `12-auditor.md`): the maintainer chose the recommended option B and gave no further reason. The question showed four `do` statements, each with its output:

- Braces in the column of the `do`; a wrapped argument one level deeper than the `do`; braces one level deeper than the `do`: the body is laid out like formatted code, without new braces, exactly as the fix writes the same body of a `while`.
- A body whose later lines are already aligned with its own first token (`do if (b)` with the braces under the `if`): it moves as one piece, as today.

The reason the question gave for B: the same body gets the same layout under every statement the rule covers.

Batch 6 (the finding of `18-spec-checker.md`, with inputs of the lead): the maintainer chose option A, the recommended one. `do Push(c+1,` with `c` under `c+1`, a column that is also two levels right of the `do`, is laid out like formatted code, so `c+1` becomes `c + 1`. The question also showed, as the same in both options: the same body of a `while` moves as one piece and keeps `c+1`, and so does `do N(c+1,` with `c` under `c+1`, a column that is not one or two levels right of the `do`. The reason the question gave for A: the lines stand in the same place either way, and B needs a special case only for the spacing.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Architecture finding: RH5120 needs the list of statements that own an embedded statement, of which two private copies exist (Core, formatter) | One owner in `Reihitsu.Core` that the analyzer, its fix, and both existing places read; the register entry `squad/deferred/embedded-statement-owner-list-copies.md` is deleted with it | A narrow fix would add a third copy; the change is a few lines | The copies agree today, so every output stays | open (implementer) |
| 2 | Spec author | Full draft went to a fresh agent although it answers the first agent's questions | Fresh | The first agent was above the cold-cache number after the wait | Process only | – |
| 3 | Skeptic | Both new fixes can remove the fix of RH5403, RH5405, or RH5417 when the reported construct stands in a one-line block or an unbraced `if`/`else` body that one of these rules reports (`03-skeptic.md`, D2) | Withhold both fixes there, stated by the cause and checked cheaply; the diagnostics stay; the `else while` example of RH5120-004 moves to the withheld side | The class is rare: another rule reports every member, and once it is fixed the new fix is offered | Withholding a fix for a rare input class (`sdd/policy.md`) | open (spec author) |
| 4 | Skeptic | RH5121-004 can pick a chain token in the middle of a line | An `else` or `}` counts only when it starts its line; otherwise the column of the chain's first `if` or its label decides, whose own case is batch 2, question 2 | SHARED-FIX-007 asks for the formatter's column | An unchanged requirement decides it | open (spec author) |
| 5 | Skeptic | Wording: the labeled statement in RH5120-001 does not compile; `await foreach` and `await using` are unnamed; RH5120-004 does not say that RH5204 reports the result behind an owner that does not start its line, nor that a part the formatter cannot keep is laid out by it; change doc item 7 claims "any order" without RH5204 | Amend all | The statements are wrong or incomplete | Text only | open (spec author) |
| 6 | Spec author | Cases batch 3 did not show (`05-spec-author.md`, *Internal choices*): an expression-bodied local function inside a laid-out statement; the header and the condition of a `do`; a closing brace behind a comment | The function keeps its `=>` and no braces are added in the other two either (answer 1B of batch 3); the `else` behind such a brace goes under its `if` (answer 2A of batch 2) | The answers give exactly one output each | Answered patterns; the first is listed in the PR with its input and output | `13a4ed7f` |
| 7 | Spec author | `if (b) c++; else N(…)` inside a laid-out statement | The `else` gets its own line, `c++;` stays | Answer 1B of batch 2 and the unchanged FMT-BREAK-073 | An answer and an unchanged requirement decide it | `13a4ed7f` |
| 8 | Spec author | Whether to accept the change doc | Accepted, with no second skeptic run after the amendments | All questions are answered; each example ran in a prototype | Every visible change is covered by batches 1 to 3 | `13a4ed7f` |
| 9 | Implementer | Scope: the RH5405 and RH5417 analyzers got an `IsReported` method the handovers did not name | Kept | The two fixes read what these rules report instead of repeating their conditions | What the two rules report is unchanged | `55ebe3c9` |
| 10 | Spec author, repair 2 | RH5120-009 also changes the layout under owners other than `do`, which batch 5 did not show: `for(;;) if (b)` with braces one level deeper, `while (a) N(c,` with an argument two levels deeper (`13-spec-author.md`, *Output questions*) | Laid out like formatted code, as RH5120-009 states | The reason of batch 5, the same body gets the same layout under every statement the rule covers, gives exactly one output | Answered pattern; listed in the PR with both inputs and outputs | `f0126076` |
| 11 | Spec author, repair 2 | `LaterLineInTheColumnOfTheOwnerDecidesWhetherTheBodyKeepsItsLines` asserts the other output for a `while` | The test implementer changes it to RH5120-009 | It pinned the general boundary of FMT-PIPE-035, which no answer showed | Follows row 10 | open (test implementer) |
| 12 | Merge of `main` | RH5309, new on `main`, reports a wrapped pattern behind a moved `else`, as RH5302 does for `&&`; RH5121 and the change doc name only RH5302 (`17-spec-author.md`) | Texts unchanged | They name RH5302 for their own `&&` example, which stays true | Answer 4A of batch 2 covers the output: only the `else` line moves | – |
| 13 | Repair 2 | No further spec checker run after batch 6 | Skipped | The change is the recorded answer, one example, and its test; the architecture tests check the tags, and the auditor checks the text | No output changed | – |

## Follow-up candidates

- `catch`, `finally`, and the `while` of a `do` behind a closing brace as new rules (`01-spec-author.md`) — `register`: damages no code, no corpus hit, and the maintainer did not ask for it (5A).
- The RH5403 fix already removes the fix of RH5417 or RH5405 in the same way (`03-skeptic.md`) — `register`: damages no code, no corpus hit.

## Numbers

Assigned by the coordinator: RH5120, RH5121, FMT-PIPE-045 — the draft's placeholders, now final. No other open run holds a lower one, and no merge is to wait for. An unused number is reported back to the coordinator.
- `StatementBlockParentPolicy` lists the seven statements of `SyntaxNodeUtilities.GetEmbeddedStatement` plus `if` and `else` (`07-implementer.md`) — `register`: cleanup, a second list of the same statements.

## Open worklist (repair round 2, from `12-auditor.md`; audited SHA `ec696968`)

1. Finding 1, `do` with a body over several lines: answered by batch 5 (B); spec author, test implementer, implementer.
2. Finding 2, two summaries with incomplete lists: implementer.
3. Finding 3, `sdd/formatter-architecture.md`, row `LineBreakPhase`: spec author.
4. Finding 4, the shared condition of RH5120-008 and RH5121-007 moves to `src/Reihitsu.Analyzer.CodeFixes/Core/`, no behavior change: implementer.

The auditor's hint for the register: the entry on the RH5403 fix that removes the fix of RH5417 or RH5405 also names empty blocks, such as `void N(bool a) { while (a) { } }`.

## State

Audited SHA: `ece80523`; verdict pass, text cleanup (`21-auditor.md`). Two text findings run now: #5 (spec author, `22-spec-author.md`) and #6 (cleaner, `23-cleaner.md`). Then the proof `scripts/verify-text-only.sh --base ece80523 --head worktree`, the validator (`24-validator.md`), publishing.
