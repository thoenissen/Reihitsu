# Lead — issue #2180

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2180 — `[FORMATTER BUG] A using directive followed by an assembly attribute, and stacked using statements, stay on one line`; labels `bug`, `formatter`, `agent-filed` (goals are proposals) |
| Slug | `issue-2180-using-line-breaks` |
| Branch | `claude/hopeful-mayer-z9a2rh` (session-designated) |
| Draft PR | #2246 |
| Lane | behavior change (widened from bug fix, decision 4) |
| Status | skeptic done (`01-skeptic.md`, verdict proceed narrower); spec author done (`02-spec-author.md`, change doc written, 162f76c); change doc Accepted (adfd586); implementer done (ef48b68, all tests pass); cleaner clean (9366273, 31afd85); spec author docs (db967cd); spec checker consistent (66f47bb); audit 1 at 2e322a1 vs main 268afcf: findings (#1 medium weak `/** */` test, #2 low spec citation); repair round 1: #1 fixed (4896875), #2 fixed (5969c11); cleaner clean (2bfca36); spec checker consistent (ac44f24); audit 2 (repair) pass at 8c50ca2 (9ec3686). AUDITED SHA: 8c50ca2; issue manager filed #2250, #2251, #2252 (0c906f1); next: validator result, then publish, spec checker, auditor on repair, validator |

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (268afcf), fixtures in `/tmp/intake`. Output:

```csharp
using System;[assembly: CLSCompliant(true)]
class C
{
    void M()
    {
        using (var a = new System.IO.MemoryStream())using (var b = new System.IO.MemoryStream())
            {
            }
    }
}
```

The goal does not hold yet: both reported defects show (directive and attribute list on one line; stacked `using` statements on one line, no space after the first `)`, block one level too deep). The run goes on. The issue's blank lines are explicitly out of scope (the issue assigns them to a separate blank-line issue).

## Lane

Bug fix: the issue reports observed-versus-expected output against existing requirements (`sdd/specs/formatter/line-breaks.md`, `indentation.md`). Roles: skeptic (premise check) → test implementer (reproduction) → implementer → cleaner → spec checker → auditor → validator. Spec author only for a clarification. Issue manager once before publishing when there are follow-up candidates.

No maintainer clarifications on the issue (no comments).

## Maintainer answers

1. (asked, shape question, first batch) Header elements — extern alias, using directive, file attribute list — sharing a line with the directive in front: A each starts its own line (comment behind a directive stays on its line) / B unchanged. Recommended A. Answer: **A** ("as recommended"), with the shown neighbours: a comment behind a directive stays on that directive's line; file-scoped namespace head `namespace N;` followed by a using starts the using's line; block-namespace extern alias + using split; an element already starting a line is unchanged; no blank lines added; RH7201–RH7207 fix output unchanged.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Keep goal B (stacked `using` statements on separate aligned lines, space behind `)`, block at owner level)? | Drop B from the run; follow-up candidate 1 | Today's output follows the line-breaks non-goal, FMT-SPACE-002, and FMT-INDENT-004; the aligned layout contradicts FMT-INDENT-004 and the repository's own sources; the issue is `agent-filed` | Dropping keeps `main`'s output for B unchanged | — |
| 2 | skeptic | Which component owns the header-element line start, if the maintainer picks A? | The whole-document line-break decision, not the using phase: RH7201–RH7207 fix output stays unchanged (FMT-USING-007, FMT-PIPE-030) | The using-phase reading would change code-fix output, which nobody asked for | Code-fix output unchanged; formatter output is decided by question 1 | — |
| 3 | skeptic | PR link | `Closes #2180` when A is implemented: B's remainder is carried by a follow-up issue; the PR summary states the departure | Issue's purpose (trivia-free header line starts) met; B contradicts a spec | Link only | — |
| 4 | spec author | Spec author wrote a change doc (`sdd/changes/2026-12/header-element-line-starts.md`): clarification or behavior change? | Accept the change doc; widen the lane bug fix → behavior change (lane check confirmed) | The new FMT-BREAK-064 adds behavior today's formatter does not have; `sdd/README.md` requires a change doc | Every visible output change the doc lists is covered by maintainer answer 1 and its shown neighbours | 162f76c |
| 5 | spec author | Behavior-change lane adds the skeptic on the spec diff; run it again? | No second skeptic pass | The skeptic already ran the premise check and enumerated the full class matrix the spec now states; the spec diff writes down maintainer answer 1 verbatim; spec checker and auditor still check it | No output decided by this | — |
| 6 | spec author | Output-question batch before the test implementer | None open | Answer 1 decides every cell the change doc lists | — | — |
| 7 | implementer | `LineBreakPhase` row in `sdd/formatter-architecture.md` and the `LineBreakPhase` class summary describe only one member per line | Route the class summary to the cleaner, the architecture-doc row to the spec author | Doc gap the change creates; owners per role split | Internal documentation | — |

## Follow-up candidates

1. Unbraced embedded statements in trivia-free input (B of #2180) — line start, stacked-using alignment, space behind `)`; output questions (a)–(c) in `01-skeptic.md`; check extending #2232. (`01-skeptic.md`)
2. RH5501/RH5503 (P11 own gap): a file attribute list sharing a line with the directive in front of it is not reported. (`01-skeptic.md`)
3. RH5114 (P11): silent on a using behind an extern alias or a file-scoped namespace head; extern alias line starts a new-rule candidate. (`01-skeptic.md`)

## Worklist

- [x] Claim, draft PR, prepare.sh
- [x] Skeptic
- [ ] Output question 1 answered → spec author clarification → test implementer

## Repair round 1 (audit `09-auditor.md`)

| Finding | Class | Owner |
|---|---|---|
| #1 `/** */` test does not assert the comment survives | PR-introduced | test implementer |
| #2 FMT-USING-003 / FMT-BREAK-064 cite only FMT-USING-007 for the block's leading edge | same requirement | spec author |
