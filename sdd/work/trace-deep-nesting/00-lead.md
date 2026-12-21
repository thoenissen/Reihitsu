# Lead — trace-deep-nesting

- Issue: thoenissen/Reihitsu#2389 — `agent-filed` (goals are proposals). No comments.
- Slug: `trace-deep-nesting`
- Branch: `claude/nifty-archimedes-0swywp` (session-designated); draft PR thoenissen/Reihitsu#2391
- Lane: **tooling** — the change is to `scripts/trace/` (a repository script) and a test under `tests/Reihitsu.Tooling.Test/`; the issue's `Lane: tooling` agrees. No visible surface (`squad/maintainer.md`) is touched.
- Roles: test implementer (the tool has tests in `Reihitsu.Tooling.Test`) → implementer → cleaner (C# and a `.props` change) → spec checker → auditor → validator. Skipped: spec author, skeptic (tooling lane runs neither).

## Intake check

Ran on `main` (9d2887a) with the issue's fixture shape (the `CreateNestedSource` shape of `ApplyFixScriptDeepNestingTests`, 6400 levels), `scripts/trace.sh <file> --passes 1 --no-install`:

- `ulimit -s 1024`: `Stack overflow.` with `Repeated 3801 times`, exit code 2, no pass report.
- `ulimit -s 8192`: `trace: pass 1: Formatting phase 'StructuralTransformPhase' failed. Insufficient stack to continue executing the program safely. ...`, exit code 2.

Result: the goal does not hold yet; the run goes on.

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Implementer | Give the 64 MB thread-stack setting a shared owner instead of a third copy? | Accept: `scripts/ThreadStack.props` owns it; trace, apply-fix, and compile-fixture import it | Adjacent cleanup (`findings.md`, *Scope*) the issue itself offers; removes a rule stated in three places; sibling tests pass unchanged | Tooling only; no visible surface | 40b2c2e |
| 2 | Spec checker | `scripts/trivia-free` (named "not checked" in the issue) as a follow-up? | No candidate | No find: nothing was observed failing; it runs on corpus files, and no corpus file is known to be nested deeply enough | Tooling only | — |
| 3 | Spec checker | Repair round 1: `ThreadStack.props` comment over-claims its importers | Route to implementer (continued once, small correction in its own area) | Comment-only finding | Comment only | (pending) |

## Follow-up candidates

(none)

## State

- Audited SHA: —
- Last step: spec checker (findings, 1 comment); repair round 1 at implementer.
- Next step: cleaner, spec checker, then auditor.
