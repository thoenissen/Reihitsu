# Lead — thoenissen/Reihitsu#1830

- Issue: thoenissen/Reihitsu#1830 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: `accessor-list-wrapped-decl`
- Branch: `claude/eager-dijkstra-kl0gnu` (session-designated). Draft PR: thoenissen/Reihitsu#2121.
- Base at claim: `a13a845` (origin/main).
- Lane: **behavior change**. Reason: the issue asks for changed formatter output (an accessor list that today is expanded stays on one line) and raises output questions; FMT-BREAK-024 is to be clarified, so a change doc is expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context from the issue's comments (all agent text, carrying the agent footer — proposals, not maintainer clarifications)

- Triage note: planned for 1.7.0 after thoenissen/Reihitsu#1829 (now closed) and #953; the output question is to be asked in this run.
- Coordinator plan: item 15 of thoenissen/Reihitsu#1442 (an accessor list that cannot be joined because of a comment or a line break in its declaration is expanded instead of left as written) uses the same accessor-list code and was planned alongside this run, linked with `Refs`.
- A later change (FMT-BREAK-056, thoenissen/Reihitsu#2116) now joins `public int⏎P { get; set; }`; per that note the property case of the issue remains only where a comment in the gap keeps the line break (`public int // c⏎P { get; set; }`).
- thoenissen/Reihitsu#2054 (closed, PR) pinned the one-line list for an indexer wrap the phase joins (before `[`/`]`) and extended this issue with the indexer members of a declaration that stays over several lines. Related open: thoenissen/Reihitsu#2058 (two-pass indexer layout), thoenissen/Reihitsu#2059 (attributed accessor list behind a joined declaration).

## Maintainer answers

- Batch 1, question 1 (auto-accessor list behind a declaration that stays over several lines): **B** — the list goes on the line the declaration ends on, however it was written (inputs 1–3 as shown in 01-spec-author). The maintainer added that the indexer itself (its wrapped signature, e.g. `int this[int a,⏎int b]`) should also become single-line, and said this may be a follow-up.
- Batch 2 (RH5111 fix result) + ask-back (escalation 10): the maintainer said a comment between a declaration's type and its name is not supported at that position, and chose to declare that shape unsupported **in a separate change** (follow-up), not in this run. Meanwhile this run keeps RH5111 option A: the fix result has the one-line list (`Q { get; set; } = 5;`).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | GitHub MCP server is not available in this session; how to read and write GitHub? | Use `gh api` (REST) read-only for issue reads by roles; the lead uses `gh api` for the PR | The session's environment offers only `gh api`; no MCP tools exist | Tooling only | – |
| 3 | Spec author | Ask the issue's two questions as one? | Yes, one shape question (property behind a comment; declarations that stay wrapped) | One decision; separate answers could contradict | Internal question layout | 6865b2c |
| 4 | Batch 1 | Join the wrapped indexer signature in this run or as follow-up? | Follow-up | Maintainer allowed a follow-up; joining a wrapped parameter list is another mechanism and would need its own output questions | Decided by the maintainer's answer; nothing built on it here | – |
| 5 | Spec author | FMT-BREAK-024 changed in place vs new ID | In place | One rule, one statement | Spec structure only | b6c60b9 |
| 6 | Spec author | State the comment/directive gap in front of `{` as not decided | Yes | Prevents reading the new wording as joining across `//` (item 15 of #1442, outside the run) | Wording; output unchanged there | b6c60b9 |
| 7 | Skeptic | FMT-BREAK-024 "not decided" sentence covers only a brace kept off the line | Take skeptic's wording: the requirement does not decide a list with a comment, directive, or disabled text between the token in front of `{` and `{` | Read literally, `int Q /* q */ { get; set; }` would be demanded on one line, which is #1442 item 15 and outside the run | Keeps today's output for that case | 8a0b3ff |
| 8 | Skeptic | "stays over several lines" reads as a closed list | Make it open ("for whatever reason — such as …") | Misses multi-line literals and spanning `/* */` | Spec wording | 8a0b3ff |
| 9 | Skeptic | Show RH5111 result to maintainer though skeptic reads it as decided by RH5111-004 + B | Ask in batch 2 | The change doc lists it as a visible output change and the answer did not show it | – | – |
| 10 | Test impl. | `ListFollowedByACommentAndAnInitializerOnTheNextLineStaysOnTheNameLine` pins today's column of `= 5` | Keep; an implementation that moves it is a finding back to the lead | Today's output, unchanged by FMT-BREAK-024 | Pins unchanged output | f385a53 |
| 11 | Publish | Link thoenissen/Reihitsu#1442 from the PR? | No | Its item 15 (comment in front of `{`) is explicitly left undecided by this run; nothing of #1442 is met | Link only | – |
| 12 | Publish | Issue manager has no GitHub MCP tools | It uses `gh api` (REST) for reads and writes | Only `gh api` works in this session | Tooling only | – |
| 2 | Start | Is thoenissen/Reihitsu#1442 part of the run? | No: the prompt names only #1830. Where #1442 item 15's inputs coincide with #1830's case (an accessor list behind a declaration the phase cannot join), they are neighbours of the run's question; the PR may link #1442 with `Refs` | `lead.md` §1 and `several-issues.md`: only the prompt selects issues | Scope only | – |

## Follow-up candidates

- Escalation 10 answer: declare a comment, directive, or disabled text between a declaration's type and its name (the gap FMT-BREAK-056 joins) unsupported, in a change of its own. The maintainer decided it; the follow-up must check which special cases it deletes (FMT-UNSUP contract) — 00-lead; details and neighbours in 05-spec-author.
- Maintainer wish (batch 1): a wrapped indexer signature such as `int this[int a,⏎int b] { get; }` should become single-line; may be a follow-up (maintainer said so). Carry it as an output question with concrete inputs — 00-lead; details in 02-spec-author candidate 1.
- RH5408 does not report a multi-line auto-accessor list behind a wrapped property signature that the formatter would collapse (rule gap per P11) — 02-spec-author candidate 2.

## Audited SHA

f845d29aa3f8e18ac45def08e81475fddf063794

## Worklist / next step

- 01-spec-author: shape question (1 question, options A/B/C, recommended B). Asked as batch 1; answered B.
- 02-spec-author: change doc written (`sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, Draft). Visible change not covered by answer B: RH5111 code-fix result on `public int // c⏎Q { get; set; } =⏎5;` → goes into batch 2.
- 03-skeptic: proceed, no output questions; 2 wording fixes (decisions 7, 8); three existing tests contradict new FMT-BREAK-024 and must be updated (named in 03-skeptic).
- Batch 2 asked: RH5111 fix result. Spec-author amendment (04) runs meanwhile (fresh agent: first one is large).
- 04-spec-author: amendment done (8a0b3ff), Draft kept.
- Batch 2 answered (see Maintainer answers).
- 05-spec-author: change doc Accepted (3f5af75). Follow-up candidate for the shape declaration detailed in 05-spec-author.
- 06-test-implementer: 33 new/updated tests, 28 fail on 313f14a as expected (f385a53).
- 07-implementer: tests pass (8d5114f), one file changed (AccessorListLayout.Apply).
- 08-cleaner: clean, 0 warnings (2be8e59).
- 09-spec-checker: consistent, no findings (86b199b).
- Build green on head. Auditor (10) spawned with main a13a84588e56248ecf3ad935a71cdee62a841f85, head 86b199bc2a34180528453bd88579287ce278548b.
- 10-auditor: pass, one comment finding (FC-031, LineBreakRewriterTests.cs:795-797). Audited SHA f845d29aa3f8e18ac45def08e81475fddf063794. Routed to cleaner (11); prove with verify-text-only.
- 11-cleaner: comment fixed (0b65b92); TEXT-ONLY PROOF: PASS vs audited SHA — no second audit.
- 13-issue-manager: filed #2122 (declare type/name comment unsupported), #2123 (wrapped indexer signature single-line), #2124 (RH5408 gap) — 74bfd3d.
- Waiting: validator (12). Then note, delete sdd/work, publish.
