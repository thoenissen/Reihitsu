Role: issue manager
Commit: c05ee37
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH7501: the fix copies a comment in front of the block's closing brace as if it were indentation | created | thoenissen/Reihitsu#2470 — https://github.com/thoenissen/Reihitsu/issues/2470 | `agent-filed`, `bug`, `analyzer` | none |

## Notes

- Reachable through the RH7501 code fix; passes the follow-up filter because it damages user code. Both inputs reproduced with `scripts/apply-fix.sh RH7501` under LF and CRLF on this branch.
- No open or closed issue covers this shape (searched by rule ID and by wording). No parent: thoenissen/Reihitsu#2291 has none.
- The required output (no fix offered, recommended, or `break` at the brace's indentation) is stated in the issue as an open question; its second reading was not run.
