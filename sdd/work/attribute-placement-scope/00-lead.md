# Lead — attribute-placement-scope

- Issue: thoenissen/Reihitsu#1789 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance. Milestone 1.8.0.
- Slug: `attribute-placement-scope`
- Branch: `claude/peaceful-brown-p1evys` (designated by the session). Draft PR: thoenissen/Reihitsu#2166.
- Base at claim: `origin/main` f487f27.

## Issue summary

`TargetAttributePlacementCodeFixProviderBase.HasUnusableEnclosingScope` (with its helper `GetScopeBraces`) keeps a private list of the brace-scope node kinds that `SyntaxIndentationUtilities` also decides (`IsIndentingAncestor` / public `IsIndentingScope`). The issue asks that the fix base ask `SyntaxIndentationUtilities` instead and the private list be deleted. Done when: no private list of scope kinds remains in `HasUnusableEnclosingScope`, and the attribute-placement fixes behave as before, including for a class, struct, record, interface, or union declared with a semicolon whose attribute list does not start the file. No maintainer comments on the issue.

## Intake check

No script runs the issue's input: the goal is the code's structure (a single owner of a decision), with unchanged behavior. No intake check; the skeptic keeps the premise check. The lead's one read on `main` confirms the private list exists (`src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs`, `GetScopeBraces`).

## Lane

`bug-fix` — production paths without a change doc. The issue is an architecture defect (two owners of one decision) with no intended visible change; no spec requirement changes, so no change doc.

Roles: skeptic (premise, reachability, whether both owners really answer the same question, behavior that must stay) → test implementer (tests that pin today's behavior, the semicolon-declared types included; coverage-first) → implementer → cleaner → spec checker → auditor → validator. Spec author: skipped unless a clarification is needed (bug-fix lane runs it only for a clarification).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn skeptic.
