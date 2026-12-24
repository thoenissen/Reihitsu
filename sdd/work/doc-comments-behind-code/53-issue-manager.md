Role: issue manager
Commit: b2e1802
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH5405 fix moves the next statement's comment into the block | created | thoenissen/Reihitsu#2482 (covers RH5406 and RH5407 too) | agent-filed, bug, analyzer | none |
| Comment moves onto the line of a namespace's brace, with its extension | created | thoenissen/Reihitsu#2483 | agent-filed, bug, formatter, analyzer | none |

No duplicate found in open or closed issues. The three run issues have no parent.

## How established

Each input run from `git archive` copies of HEAD (25adfe1) and of origin/main (487bdf7), on fixtures outside the repository, with `scripts/format.sh`, `scripts/apply-fix.sh` (RH5405, RH5406, RH5407, RH7201, RH7207), and `scripts/trace.sh`. The working tree was not built.

## For the lead

- thoenissen/Reihitsu#2483, `///` comments: with `{`, `namespace N;`, or `extern alias X;` in front of the block, HEAD and main give the same first formatter run. A second run on main moves `/// v` back onto its own line; a second run on HEAD keeps it behind the token. So on the run's branch the displacement is permanent where main repaired it in a second run.
- The lead file says that behind an extern alias or a file-scoped namespace only the tree differs. That holds only for the final formatter output with an ordinary comment. The RH7207 fix writes `; // v`, and the formatter's output with `/// v` keeps the comment behind the `;`. I did not check any tree comparison itself.
- Corpus: not searched beyond what the handovers state; both pass the follow-up filter because they relocate a comment.
