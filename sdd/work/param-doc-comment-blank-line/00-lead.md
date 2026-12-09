# Lead — param-doc-comment-blank-line

- Issue: thoenissen/Reihitsu#1554 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.8.0. No comments.
- Branch: `claude/keen-turing-4ib3mx` (session-designated). Draft PR: thoenissen/Reihitsu#2183.
- Slug: `param-doc-comment-blank-line`.

## Intake check

Ran the issue's input through `scripts/format.sh` (temp dir outside the repo) on `main` at 09320fb. The goal does not hold yet: a blank line follows `[A]` inside the parameter list. Real output on `main` differs from the issue's "today's output" — the doc comment is also expanded to multi-line form and the parameters are aligned:

```csharp
class C
{
    void M([A]

           /// <summary>
           /// x
           /// </summary>
           [B] int p,
           int q)
    {
    }
}
```

## Lane

Behavior change — the issue requests changed formatter output that no spec decides (its own `Lane:` line agrees). Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. No role skipped.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- Next: spawn spec author (01).
