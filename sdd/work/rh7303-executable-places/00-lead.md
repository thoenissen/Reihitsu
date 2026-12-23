# Lead — thoenissen/Reihitsu#1265

- Issue: thoenissen/Reihitsu#1265, `agent-filed`; both blockers (#1260, #1262) are closed. Both comments carry the agent footer: proposals, no maintainer clarifications.
- Slug: `rh7303-executable-places`. Branch: `claude/issue-1265-region-executable-places`. Draft PR: thoenissen/Reihitsu#2462.
- Base: `dedcf3135b256798707d15ddecea0a54cc586388`.
- Lane: `behavior-change` — the issue asks for new reports and names a change doc. Roles: all, in lane order; the issue manager only with candidates marked `issue`. None skipped.

## Intake check

Run on `main` with `scripts/apply-fix.sh --diagnostics-only RH7303`, LF and CRLF, one region pair per input:

| Input | Result |
|---|---|
| Expression body (behind the arrow) | no diagnostic |
| Field initializer elements | no diagnostic |
| Constructor-initializer arguments | no diagnostic |
| Parameter default | no diagnostic |
| Attribute argument | no diagnostic |
| Base list of a class | no diagnostic |
| Pair around the only top-level statement | `#region` reported, `#endregion` not |

The goal does not hold yet. The base list is named only by the second issue comment, not by the issue's list.

## Maintainer answers

Batch 1 (`01-spec-author.md`, *Output questions*; options as labeled there). The maintainer answered "as recommended": 1A, 2A, 3A.

- **1A** — RH7303 reports every region directive behind the first and in front of the last token of a member, or in the header of a type, an extension block, or a namespace. The table's rows were given as examples, not as a complete list. Regions between the members of a nested type or an extension block are not reported.
- **2A** — a region that starts inside a member and ends directly behind it, with no other member in between: both directives are reported and the fix is offered, also for a block body. A region that ends behind the next member, or that starts above a member and ends inside it: only the directive inside is reported, no fix. These rows were given as complete for a region with exactly one directive inside a member.
- **3A** — in a file with top-level statements, a region is reported when it holds a top-level statement or stands between two of them; both directives, and the fix removes both. Regions only around usings, only around types, and between the members of a type are not reported. The rows were given as examples.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | How are roles spawned? The first session registered none of the role agents and planned to use `general-purpose` agents; it ended before it spawned one. | Each role by its own `subagent_type`, without a model argument | A new session took the run over and registers the role agents, so the workaround has no cause any more (the maintainer confirmed it when handing the run over) | Harness only | – |

## Follow-up candidates

None yet.

## Next step

The spec author writes the change doc and the full spec diff on these answers; then the skeptic.
