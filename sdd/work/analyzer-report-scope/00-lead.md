# Run analyzer-report-scope — lead state

- Issues (prompt order): thoenissen/Reihitsu#973, #1298, #1300, #1350, #1452 — all labeled `agent-filed` (goals are proposals).
- Slug: `analyzer-report-scope`
- Branch: `claude/great-dijkstra-kyh28y` (session-designated)
- Draft PR: thoenissen/Reihitsu#2020
- Lane: **behavior change** (whole run)
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Lane per issue

- #973 (RH1003, numeric sub-additions count as one part, so `x + y + "a"` and `"a" + (x + y)` are no longer reported): removes diagnostics; triage found RH1003-001 ("flattening nested additions") describes today's behavior, so it changes a spec requirement → behavior change with change doc.
- #1298 (RH2006/RH2007, `string.Empty` and all-empty conditionals are "no text"): new diagnostics → behavior change.
- #1300 (RH2002, `async void` explicit interface implementations reported): new diagnostics → behavior change.
- #1350 (RH8501, `UnconditionalSuppressMessage` and a `"<Pending>"` justification reported): new diagnostics → behavior change.
- #1452 (RH2109, Razor `@functions` reported like `@code`): new diagnostics → behavior change.

## Clarifications (summarized; all are agent comments, so proposals, not maintainer clarifications)

- #973: a triage comment reclassified the issue from bug to extension, because RH1003-001 matches today's behavior.
- #1298: a coordinator note says that `const string E = ""` is already reported on `main` (constant value is used); only `string.Empty` and the all-empty conditional remain open. To be verified.
- #1300: a coordinator note says that RH2002 has no code fix (spec says "Code fix: None"), so the fix-withholding clause does not apply; analyzer-only. To be verified.

## Maintainer answers

1. Escalation 8 (batch shares no mechanism; six rules): maintainer chose **A** — keep all five issues in one run with one PR.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- `"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""` carry no text on any path but are not reported by RH2006/RH2007 (01-spec-author).

## Worklist / next step

- Done: claim (draft PR #2020), prepare.sh green; spec author 01 (commit 39c9262): five Draft change docs, spec diff; lane check confirmed.
- Open output questions from 01 (ask in the batch before the test implementer): Q1 RH2006/7 switch expression all-empty arms; Q2 RH8501 placeholder texts (A `<Pending>` + 13 Roslyn translations / B only `<Pending>` / C case-insensitive and trimmed); Q3 RH2109 title/message to "Razor @code and @functions blocks should not be used." (already written; B reverts).
- Also to the implementer later: RH2109 analyzer class doc comment quotes the old title.
- Next: skeptic (handover 02).
