Role: issue manager
Commit: cf49c0a
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1 (RH2005 fix offered for a field used as a named attribute argument, CS0617) | created | thoenissen/Reihitsu#2582 | agent-filed, bug, analyzer | none |

Filter: the fix result does not compile; reachable through the RH2005 code fix. Reproduced again with `scripts/apply-fix.sh RH2005` on the first input: `invalid-result` under LF and CRLF. The other shapes are quoted from 01-skeptic.md.

Duplicates searched (open and closed issues): `CS0617`, `RH2005`, `"named attribute argument"`, `RH2005 attribute`, `FieldsMustBePrivate`, `"attribute argument" field private`. None covers this concern. thoenissen/Reihitsu#2577 (this run) and thoenissen/Reihitsu#967 (closed; indentation and references outside the type) are the nearest. thoenissen/Reihitsu#2577 has no parent, so no sub-issue link.

Candidate 2 is marked `register`; nothing filed.
