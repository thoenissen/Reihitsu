# Lead — issue #2180

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2180 — `[FORMATTER BUG] A using directive followed by an assembly attribute, and stacked using statements, stay on one line`; labels `bug`, `formatter`, `agent-filed` (goals are proposals) |
| Slug | `issue-2180-using-line-breaks` |
| Branch | `claude/hopeful-mayer-z9a2rh` (session-designated) |
| Draft PR | #2246 |
| Lane | bug fix |
| Status | claimed; next: skeptic |

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (268afcf), fixtures in `/tmp/intake`. Output:

```csharp
using System;[assembly: CLSCompliant(true)]
class C
{
    void M()
    {
        using (var a = new System.IO.MemoryStream())using (var b = new System.IO.MemoryStream())
            {
            }
    }
}
```

The goal does not hold yet: both reported defects show (directive and attribute list on one line; stacked `using` statements on one line, no space after the first `)`, block one level too deep). The run goes on. The issue's blank lines are explicitly out of scope (the issue assigns them to a separate blank-line issue).

## Lane

Bug fix: the issue reports observed-versus-expected output against existing requirements (`sdd/specs/formatter/line-breaks.md`, `indentation.md`). Roles: skeptic (premise check) → test implementer (reproduction) → implementer → cleaner → spec checker → auditor → validator. Spec author only for a clarification. Issue manager once before publishing when there are follow-up candidates.

No maintainer clarifications on the issue (no comments).

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## Worklist

- [x] Claim, draft PR, prepare.sh
- [ ] Skeptic
