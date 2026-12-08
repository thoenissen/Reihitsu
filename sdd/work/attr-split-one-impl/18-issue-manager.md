Role: issue manager
Commit: d37a30dd
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Formatter: line break in front of an attribute list's `]` shifts it one column | created (output question, A recommended) | #2172 | agent-filed, enhancement, formatter | none |
| Formatter: `[/* c */ A, B]` loses the space behind the comment | created (output question, A recommended); #1553 (closed) is a different cause | #2173 | agent-filed, enhancement, formatter | none |
| Join a line break between a list's specifier and its first attribute (answer C1) | extended: open `agent-filed` #1549 already covers the formatter's declaration wrap in that gap; an addendum carries the split code fix and the maintainer's decided output | #1549 | agent-filed, enhancement, formatter (unchanged) | none |

Before-outputs for #2172 come from `scripts/format.sh` on `main` (skeptic handover); for #2173 from the test implementer's run of the formatter.
