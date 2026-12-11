Role: lead
Commit: 268afcf
Verdict: waiting on escalation 4 (close without a run?)

# Run fmt-node-blank-lines

- Issue: thoenissen/Reihitsu#1474 — `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/great-mendel-rttstq` (session-designated). Draft PR: #2248.
- Lane: not yet claimed; the issue proposes `tests`.

## Intake check

- Text goal: on `main`, FMT-PIPE-018 (`sdd/specs/formatter/pipeline.md`) states that both `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` write back the target's leading trivia as it stands, blank lines included, overriding FMT-BLANK-001/011/012/013/014; its Why names SHARED-FIX-006. FMT-PIPE-010 repeats it. Landed with PR #1760, which noted #1474 might be resolved.
- Behavior: `scripts/apply-fix.sh RH5403` over two fixtures (comment above the `if` with no blank line above it; two blank lines above the comment), LF and CRLF: 4 fixed, no blank line inserted or removed.
- Existing tests pinning it: `ReihitsuFormatterNodeBlankLineTests` (70 tests tagged FMT-PIPE-018, e.g. `KeepsTwoBlankLinesAboveRewrittenProperty`, `KeepsTwoBlankLinesAboveRewrittenStatement`, `DoesNotInsertBlankLineAboveCommentOfRewrittenStatementAfterDeclaration`, `DoesNotInsertBlankLineAboveCommentOfRewrittenFirstMember`); fix level: `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheStatement` and siblings tagged SHARED-FIX-006, plus RH5401/RH5404/RH5408 SHARED-FIX-006 tests.
- Result: text goal and behavior already hold with tests -> escalation 4.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none)

## Next step

Wait for the maintainer's answer to escalation 4. Close -> close draft PR #2248 and end the run. Continue -> claim the tests lane and decide what remains.
