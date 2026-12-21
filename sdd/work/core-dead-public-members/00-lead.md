# Lead — core-dead-public-members

- Issue: thoenissen/Reihitsu#2220 — `agent-filed` (goals are proposals). Labels: maintenance, agent-filed. Milestone: Backlog.
- Branch: `claude/quirky-goldberg-vjfgav` (session-designated). Draft PR: thoenissen/Reihitsu#2393.
- Slug: `core-dead-public-members`
- Base: `origin/main` 9d2887a4c4f863071ac494aba78564f4571a0fbb

## Intake check

The issue's input is code removal; no repository script runs it, so no script-based intake check applies. A name search on `main` (9d2887a) finds all six members still declared, four referenced nowhere else and two referenced only by their own Core tests — the goal does not hold yet.

## Lane

**Bug fix.** The change removes production members of `src/Reihitsu.Core` (production paths) and tests, with no change doc and no visible output in question (`Reihitsu.Core` is internal per `sdd/policy.md`, *Supported inputs*). The issue's `Lane: bug-fix` line agrees.

Roles: skeptic (premise: are the members really unused, does any assertion only live in the removed tests, is the optional architecture test worthwhile) → test implementer (removes tests that exist only for the removed members; writes any test the skeptic shows is needed; no reproduction applies since there is no failing behavior) → implementer → cleaner → spec checker → auditor → validator. Spec author skipped: no spec clarification needed unless a spec names these members (none does: no Markdown hit on `main`).

## Maintainer clarifications

Only an agent triage comment (parked in Backlog); no maintainer clarification.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Add a test for the live `SyntaxTriviaUtilities.EndsWithLineBreak` when the `HasCommentDirectlyAbove` tests go? | Yes: the test implementer adds one small data-driven `EndsWithLineBreak` test covering the cases only those tests exercised (`///` ended by lone `\r` / `\n`, unterminated `///` at EOF, `/** */`), and removes the now-dead helper `GetTokenAt` | Keeps the live helper's only coverage (01-skeptic) | Core is internal; test-only | d2fbdb9, f8c72d5 |
| 2 | skeptic | Add the optional architecture test? | No, not in this run; follow-up candidate | Name-based check unreliable, IL-based check gives false positives (const fields, overrides) and would fail on existing dead members (01-skeptic) | Test tooling only | — |
| 3 | skeptic | Pull in `FluentChain.HasPrefix` (dead, used only by `FluentChainTests`)? | Yes, as an adjacent fix within the issue's purpose (its list is a stated lower bound). Its test rows are rewritten to assert what they pin through a live member, or dropped where another test already pins it | One-line removal in Core, same class as the issue | Core is internal | d2fbdb9, f8c72d5 |
| 4 | skeptic | Remove `FluentChain.AttachedParts` and its types? | No; follow-up candidate | Requires editing live code (`FluentChain.Collect`), larger than an adjacent fix | — | — |
| 6 | auditor | Act on the auditor's non-blocking hints (test summary claims lone-`\r` for directives; no disabled-text row)? | No | The summary is true of the code; no coverage was lost relative to `main` | Test-only | — |
| 7 | auditor | `FluentChain.AttachedParts` candidate: issue or register? | Register, as a cleanup of unread code (no defect, no corpus-visible effect) | Auditor's reading of `findings.md`, *Cleanups* | Internal | — |
| 5 | skeptic | Issue's "a search for each name finds nothing" | Read as a whole-word search over `src/` and `tests/`; `SpanContainsCommentOrDirective` stays and contains the substring | Plain substring search can never pass | — | — |

## Follow-up candidates

- Architecture test that fails for a public `Reihitsu.Core` member without a production caller (01-skeptic) — `issue` (test tooling: not filtered).
- Remove the unread `FluentChain.AttachedParts`, `FluentChainAttachedPart`, `FluentChainAttachedPartKind` (01-skeptic) — `register` (cleanup, decision 7). Note from 05-spec-checker: `FluentChainAttachedPart` is a code owner in `sdd/specs/shared/fluent-chain-layout.md` and `sdd/specs/README.md`, and SHARED-CHAIN-001 describes attached parts, so the removal touches specs.

## State

- Audited SHA: 2ec4176f0887e94b12d09db54c2e04ab68118251 (full audit, pass, 06-auditor at 4007738).
- Last step: auditor (pass).
- Next: validator, then publish.
