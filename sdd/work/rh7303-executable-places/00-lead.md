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
| 2 | Spec author | Are 2A and 3A stated as two new shared requirements (SHARED-TYPEREGION-007, -008) or inside -005 or RH7303? | Two shared requirements | RH7304, RH7310, and the type rules need the same line; each has its own reason | Spec structure only | 3e8b36f |
| 3 | Spec author | Continue the first spec author for the full draft, or spawn a fresh one? | Fresh | Its context had grown by about 142 thousand tokens and its cache was cold | Harness only | – |

## Follow-up candidates

None yet.

## Open output questions (batch 2)

Asked in one message before the test implementer, after the skeptic and any amendment it causes:

- `02-spec-author.md`, *Output questions* 1 to 4 (region around a type's body; part of a top-level statement; inside a using or extern alias directive; a region around one that crosses a member).
- To settle: a region directive between an enum member and its comma. `02-spec-author.md` lists it as an internal choice, but it decides whether a diagnostic is reported; ask it with the batch unless an unchanged requirement or an answer decides it.

## Next step

Skeptic on the change doc and spec diff.
