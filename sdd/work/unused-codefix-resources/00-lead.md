# Run: unused-codefix-resources

- Issue: thoenissen/Reihitsu#1032 — remove the unused code-fix resources `RH4116Title` and `RH4118Title` (`agent-filed`: goals are proposals).
- Slug: `unused-codefix-resources`
- Branch: `claude/modest-ride-wrptzp` (session-designated)
- Draft PR: thoenissen/Reihitsu#2211
- Lane: `bug-fix`

## Intake check

No repository script runs this issue's input, and its goal is not a text goal (it removes entries from `CodeFixResources.resx` and properties from `CodeFixResources.cs`). Checked by reading `main` (29cc728): both entries still exist in `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx` and `CodeFixResources.cs`. The goal does not hold yet; the skeptic keeps the premise check.

## Lane and reason

The change removes code (`CodeFixResources.cs`, production) and resource entries (`CodeFixResources.resx`, wording), with no visible output in question, so no change doc: the lane check gives `bug-fix` for production without a change doc.

Roles run: skeptic (premise and reachability), test implementer (a test that fails while the dead entries exist, or "no new test" under coverage-first), implementer, cleaner, spec checker, auditor, validator.
Roles skipped: spec author — the bug-fix lane runs it only for a clarification; none is needed unless a role reports one.

## Maintainer clarifications

None (the issue has no comments).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Add a test that every code-fix resource title belongs to a rule with a code-fix provider, or rely on coverage-first (no new test)? | Add the test, as the reproduction: it fails on `main` on exactly RH4116Title and RH4118Title | Without it nothing keeps the next dead title out; the analyzer side already has the matching guard | Tests and internal resources only; the removed strings are never shown, no provider registers them | 6df308d |
| 2 | skeptic | Lane | Keep `bug-fix` | Narrowest lane admitting a production `.cs` change without a change doc | No visible output changes | — |
| 3 | validator | `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed (CRLF wall-clock ratio 17.0 > bound 16; LF arm passed) | Not caused by the PR: the diff changes only `CodeFixResources.*` and `CodeFixResourcesTests.cs`, which the formatter does not reference; a timing bound under machine load. File a follow-up; re-run the validator fresh so the unreached projects (Core, Cli, ArchitectureTests, Tooling, Playground) are covered | Failure is independent of the change; publishing needs every project's result | Test-timing only; no output changes | — |

## Follow-up candidates

- The wall-clock linearity bound of `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed on an unrelated tree (CRLF ratio 17.0 against the upper bound 16; processor-time ratio 29.9; LF arm passed) — a timing assertion sensitive to machine load (named in `07-validator.md`).

## Worklist

- Last step finished: auditor (06-auditor.md, pass). Audited SHA: 0be3ada755167d5ead65c1876c2b04b391f7ada9.
- Validator 1 (07-validator.md): FAIL on the unrelated formatter timing test; five projects not reached.
- Validator 2 (08-validator.md): pass, all seven projects green; the timing test passed.
- Next: issue manager (one follow-up), note, publish.
