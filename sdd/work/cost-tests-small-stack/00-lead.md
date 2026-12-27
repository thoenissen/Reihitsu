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

## Follow-up candidates

_None._
