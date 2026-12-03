Role: issue manager
Commit: 31d2dee
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| `MemberLineStartRewriter` uses its own gap test, leaves a member behind a multi-line comment's `*/` (SHARED-COMMENT-012, FMT-BREAK-007) | created; names the several owners of the shares-a-line-across-a-comment decision and links the helper issue | #2074 | agent-filed, bug, formatter | – |
| `FormatMemberOnLinesOfItsOwnAsync` leaves a sibling behind a comment on the changed member's last line (RH5110, RH3202) | commented: the open agent-filed issue #1775 already holds this comment-gap class, so no duplicate was created; the RH5110 facts were added | #1775 | agent-filed, bug, analyzer, maintenance (existing) | – |

Related, not changed: #1572 (SHARED-COMMENT-012 principle for members, open) may reframe the expected output of #2074; #1864 covers other constructs, not members.
