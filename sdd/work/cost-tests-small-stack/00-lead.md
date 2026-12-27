# Run cost-tests-small-stack

- Issue: thoenissen/Reihitsu#2514, `agent-filed` (its goals are proposals). Its one comment is agent text, no maintainer clarification.
- Branch `claude/kind-bohr-i9k12i`, PR #2518 (draft claim).
- Lane: tests. The issue asks for test classes to pass under a smaller stack; no shipped behavior changes.
- Roles run: skeptic, test implementer, cleaner, spec checker, validator. Skipped: spec author (no spec is added), implementer and auditor (not in the lane).
- Cost tests compare times, so a cost measurement needs an otherwise idle machine and never runs next to another build or test run.

## Intake check

On `2803b10`, `(ulimit -s 1536; scripts/test.sh --project cost --filter "FullyQualifiedName~RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests|FullyQualifiedName~LongExpressionCostTests")` gave:

- `Reihitsu.Analyzer.Test`: `Stack overflow.`, test run aborted after 1 passed test.
- `Reihitsu.Formatter.Test`: 8 of 39 failed (the issue names 4). The failures seen carry `InsufficientExecutionStackException`: `ParenthesizedConditionalChainGrowsLinearly`, `ChainWrappedByWidthGrowsLinearly`, `OperatorChainWrappedByWidthGrowsLinearly`, `NestedOrderByClausesCostAboutAsMuchAsNestedWhereClauses`, `ConditionalChainInFalseBranchOnOneLineGrowsLinearly`, `ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly`, `ConditionalChainInFieldInitializerGrowsLinearly`, `ConditionalChainInTrueBranchGrowsLinearly`.

Full log: `/tmp/lead/intake.log` (this session only). The goal does not hold yet; the run goes on.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | after skeptic | Which tests of `LongExpressionCostTests` the change covers | Every formatting test of the class, at one place, not a list of 8; input sizes and bounds stay unchanged | The depth that fits varies between runs (4 against 8 failures) | Test code only | |
| 2 | after skeptic | Own thread code per class, or shared | One shared owner in the test helpers for running work on a large stack, which `DeepSourceParser` uses too; no further copy | A third copy would add to a known cleanup | Test code only | |
| 3 | after skeptic | Replace the four private `Parse` copies of `squad/deferred/analyzer-cost-test-setup-copies.md` in this run | No, they stay in the register | Four files the run does not otherwise touch, and they pass at this stack size | Test code only | |
| 4 | after test implementer | RH8205 reads the action's result through an `UnsafeAccessor` on a protected Roslyn member, so the test no longer measures Roslyn's cleanup | Accept | The cleanup parses on a thread pool thread whose stack a test cannot choose; the cleanup is Roslyn's cost, not the fix's; smaller inputs miss quadratic costs | Test code only | 13e1b59 |
| 5 | after test implementer | Output checks of `LongExpressionCostTests` still format base-size inputs on the test thread | Accept | 125 calls, where 500 passed 60 times at 1536 KB; both classes pass at 1536 KB | Test code only | 13e1b59 |
| 6 | repair round 1 | Who repairs the one spec-checker finding (summary of `FixBaseDepth`, `04-spec-checker.md`) | A fresh cleaner, not the test implementer | Comment only, and the test implementer's context is large; the text-only proof covers it | Test code only | |
| 7 | repair round 1 | The validator had started next to the spec checker | Stopped during its first build and run afresh after the repair | The repair changes a path under `tests/`, so its result would not have counted | Test code only | |

## Follow-up candidates

- `register` (passes no condition of the filter): the formatter throws `InsufficientExecutionStackException` on deep call chains, conditional chains, and nested `orderby` queries at 1.5 MB. A sighting for `squad/deferred/formatter-insufficient-stack-very-long-binary-chain.md`. From `01-skeptic.md`.

## Done-when checks

Each class as a whole, in one run at `ulimit -s 1536`, and again at the default stack.
