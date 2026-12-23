# Lead — partial-member-documentation

- Issue: thoenissen/Reihitsu#1711 (`agent-filed`: yes, so its goals are proposals; no comments, no maintainer clarifications)
- Branch: `claude/issue-1711-partial-member-documentation`; draft PR: thoenissen/Reihitsu#2458
- Slug: `partial-member-documentation`
- Lane: behavior-change
- Audited SHA: none yet

## Lane reason

The issue proposes the bug-fix lane. RH8101-001, RH8105-001 and RH8108-001 each state that a part of a partial element (RH8105: a partial method) declared in several parts "is not covered", so no rule spec decides the output for the issue's case. A change adds specified behavior and changes diagnostics, which is a visible output in question.

Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when there are candidates marked `issue`. Roles skipped: none.

## Intake check

Run on `main` (dedcf31) with `scripts/apply-fix.sh --diagnostics-only <rule> <fixtures>`, fixtures outside the repository. LF and CRLF agree everywhere.

Fixture: `public override partial int M<T>(int value)` in a `partial class C : Base`, where `Base.M<T>` is fully documented. "Summary only" is a comment with only `<summary>`; "full" also has `<typeparam>`, `<param>` and `<returns>`; "include" is an `<include>` of a file that does not exist.

| Defining part | Implementing part | RH8101 | RH8105 | RH8108 |
|---|---|---|---|---|
| inheritdoc | summary only | implementing | implementing | implementing |
| summary only | inheritdoc | none | none | none |
| inheritdoc | full | none | none | none |
| full | inheritdoc | none | none | none |
| summary only | full | none | none | none |
| full | summary only | both parts | implementing | both parts |
| include | summary only | both parts | both parts | both parts |
| summary only | include | both parts | both parts | both parts |

RH8032 and RH8033 report nothing on these fixtures. On two `extension<T>(T source)` blocks in two parts of a partial static class: one block alone with summary only is reported; both with summary only are both reported; one full and one summary only, in either order, reports nothing. SHARED-DOC-013 and the specs of both rules state that merged extension declarations are decided on the documentation they share.

Not run: properties, indexers, events, constructors, partial types, an `<include>` whose file exists, an undocumented part.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Bug fix, as the issue proposes, or behavior change | Behavior change | The three rule specs leave the case uncovered | The visible outputs go to the maintainer as output questions | this commit |
| 2 | Spawning | The session does not register the agent types under `.claude/agents/`, because the repository was attached after the session started | Spawn `general-purpose` agents with the model and effort of the role's wrapper, the wrapper's instructions, and its tool list stated in the prompt | Same job and tier; only the tool allow-list is not enforced by the harness | Process only | this commit |

## Follow-up candidates

None yet.

## Next step

The run moves to a new session, at the maintainer's request, because this one started without the repository. The new session takes over this branch and thoenissen/Reihitsu#2458. The spec author was started and stopped before it wrote anything, so its stage starts from the beginning. Decision 2 applied to the old session only: spawn the roles by their `subagent_type`.

Spec author, then skeptic, then the output questions before the test implementer.
