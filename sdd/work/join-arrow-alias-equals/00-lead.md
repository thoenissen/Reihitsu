# Lead — join-arrow-alias-equals

- Branch: `claude/serene-sagan-03rg22` (designated by the session)
- PR: thoenissen/Reihitsu#2094 (draft claim)
- Base at claim: `4ed267c` (origin/main)
- Slug: `join-arrow-alias-equals`
- Lane: **behavior change**

## Issues

| Issue | agent-filed | Lane | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1648 — a lambda `=>` written alone on its line is joined | yes | behavior change | requested change of formatter output (layout of a lambda arrow below its parameter list); needs a change doc |
| thoenissen/Reihitsu#1863 — an accessor's `=>` on its own line is joined onto the accessor keyword's line | yes | behavior change | requested change of formatter output (accessor arrow layout); needs a change doc |
| thoenissen/Reihitsu#1646 — the `=` of a using alias below its name is joined onto the alias line | yes | behavior change | requested change of formatter output (using-alias `=` layout); needs a change doc |

Shared mechanism: the formatter's line-break decision for a token written at the start of its own line (an arrow or an alias `=`) that is joined onto the preceding line. Three issues, no code fix, one component (the formatter) — the batch size is fine.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Clarifications (comments on the issues)

All three comments are coordinator notes under the maintainer's account with the agent footer, so they are agent text (proposals), not maintainer clarifications:

- #1648: observed on `main` at `6bb4a8ada`: the gap *behind* a lambda's `=>` is already joined (FMT-BREAK-041); only the gap *in front of* `=>` remains open. To be verified by the run.
- #1863: the issue's Before block is outdated: since the continuation indent change (FMT-INDENT-034), `get⏎=> _v;` keeps the `=>` line with a continuation indent, which is the issue's option B. The output question needs a new Before.
- #1646: the issue's Before block is outdated: since FMT-INDENT-034, `using Alias⏎= System.String;` keeps the `=` line with a continuation indent (the issue's option B). The output question needs a new Before.

## Maintainer answers

- Batch 1 (shape questions from `01-spec-author.md`), answered "1A 2A 3A":
  - 1 (#1648): A — a lambda's `=>` written below its parameter list joins the parameter list's line for every lambda, block bodies included.
  - 2 (#1863): A — an accessor's `=>` and the start of its expression both join the accessor keyword's line (get/set/init/add/remove of property, indexer, event).
  - 3 (#1646): A — a using alias's `=` and the start of its target both join the alias name's line (also `global` and inside a namespace).
- Batch 2 (escalation 10 from `03-skeptic.md` + code-fix result changes from the change doc), answered "as recommended":
  - 1 (#1648, escalation 10): A — declare a comment, directive, or disabled text between a lambda's last parameter token and its `=>` unsupported (also on one line, `x /* c */ => x`), in this run; the file is left unchanged and reported; formatting fixes (RH5205, RH5404, RH5417) withheld on code holding it. A comment above the statement stays supported. This supersedes decision 2.
  - 2 (RH5205): A — the fix's result joins `x =>` as whole-document formatting does.
  - 3 (RH5417): A — the fix's result joins a sibling accessor's wrapped arrow as whole-document formatting does.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | One change doc for all three issues, or one per issue? | One change doc, `sdd/changes/2026-12/join-arrow-alias-equals.md` | The issues share one cause (a token starting its own line is not joined onto the line it belongs to); `several-issues.md` allows it | Change-doc structure is internal | — |
| 2 | spec author | (superseded by batch-2 answer 1A) On a join of the gap in front of a lambda's `=>`, extend FMT-UNSUP-017 to refuse a comment in that gap? | No: a comment in front of a lambda's `=>` keeps today's layout (the join is refused under FMT-BREAK-001, the construct left as written); not declared | A declaration must delete a special case (`sdd/policy.md`, *Special cases do not grow the source*); FMT-BREAK-001's general refusal stays, so declaring deletes nothing. Revisit only if the spec author or skeptic shows a special case it would delete | The input with the comment keeps its current output | — |
| 3 | skeptic | Skeptic's wording recommendations (FMT-BREAK-016 "name is its target / namespace or type is its value"; FMT-UNSUP-022 Why as counterfactual; change doc lists FMT-BREAK-031 as clarified) | Accept all three; route to the spec author with the batch-2 answers | Internal spec wording; they remove an inaccuracy and a contradiction | Spec text only | — |
| 4 | implementer | `ArrowSpacingTests.CommentInFrontOfTheArrowKeepsItsPlace` asserts `y/* a */=>y` is formatted; the declaration refuses it | The test's asserted output is wrong: maintainer answer batch-2 1A explicitly refuses the one-line form (`x /* add one */ => x + 1`). Route to the test implementer to update it (refusal, and keep FMT-SPACE-017/013's intent covered by a supported input if no other test pins it) | Covered by a maintainer answer | Covered by batch-2 answer 1A | — |

## Follow-up candidates

- Formatter — a wrap behind `global` or behind `using static` in a using directive (`global⏎using System;`, `using static⏎System.Math;` keep the wrap); A (join) recommended; from `01-spec-author.md` (#1646 section).
- Formatter — an async method or local function whose expression body the formatter keeps (FMT-STRUCT-025) keeps a wrap on either side of its `=>`; A (join) recommended; from `03-skeptic.md` (#1648 follow-ups).
- Formatter — an attributed lambda written on one line is split: `Func<int, int> a = [A] (int x) => x;` becomes `[A]⏎    (int x) => x;`; no requirement names a lambda's attribute list (undecided output, carries an output question); from `10-auditor.md` (also observed in `05-test-implementer.md`).
- Spec — FMT-BREAK-041's sentence "laid out by the requirements that lay it out when it is written on one line" can be read to put `[x⏎=> x]` on one line, while the formatter (and FMT-BREAK-022's as-written rule) gives `[⏎x => x⏎]`; pre-existing ambiguity, spec clarification; from `10-auditor.md` (hint).

## Worklist / next step

- Spec author handed over a shape question for all three issues (`01-spec-author.md`, commit 261bca8). Answers 1A 2A 3A routed to the spec author (continued, warm cache) for the full draft → `02-spec-author.md`.
- Skeptic (`03-skeptic.md`, 2b407e4): #1863, #1646 proceed; #1648 raises escalation 10 (declare a comment/directive in front of a lambda's `=>` unsupported), challenging decision 2: the joining rewriter has no refusal of its own, so decision 2 needs a new guard plus three spec exception clauses. Batch 2 answered as recommended (1A declare, 2A, 3A).
- Spec author amendment done (`04-spec-author.md`, 33685f3): declaration as a row of FMT-UNSUP-017; change doc Accepted. Two existing tests change expected result (now refused) per answer 1A.
- Test implementer done (`05-test-implementer.md`, 5fdf6ca/d229b26): 104 formatter + 6 code-fix tests fail on unchanged code as intended; 3 existing tests updated per answer 1A.
- Implementer done (`06-implementer.md`, caacd41/2837eb3): all handed-over tests pass; one older test disputed (decision 4).
- Test implementer follow-up done (`07-test-implementer.md`, 254eeb2/925f5f8): disputed test now asserts the refusal; formatter project 8097/0.
- Cleaner clean (`08-cleaner.md`, 0059a2f).
- Spec checker consistent (`09-spec-checker.md`, 6280a8d). main merged-check: up to date. No open output questions.
- Auditor: pass, text cleanup (`10-auditor.md`, 95a260c). **Audited SHA: d07911d** (base 4ed267c). One comment-only finding in `ListElementInteriorJoinRewriter.cs` (class remarks + `IsOwnedGap` comment omit the gap in front of a lambda's `=>`).
- Cleaner comment fix (`11-cleaner.md`, 2a20e02): TEXT-ONLY PROOF: PASS vs d07911d — no second audit.
- Issue manager (`13-issue-manager.md`, 350f448): created #2097 (global/using static wrap), #2098 (async expression body wrap), #2099 (FMT-BREAK-041 wording); commented on existing #1549 (attributed lambda split). Used `gh api` REST (no GitHub MCP in this cloud session).
- Next: validator → `12-validator.md` (running); then note, delete sdd/work, trigger, PR.
- (done) skeptic; output questions batch 2 (change doc's visible output changes beyond the answered ones) before the test implementer.
