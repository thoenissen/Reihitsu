Role: issue manager
Commit: dacfa6b
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| C1 | created | #2399 | agent-filed, maintenance | none (#2187 has no parent) |

## Notes
- Searches of open and closed issues found no issue on the same concern.
- C1's summary "the self-hosting scans pass without checking" holds only in part. From reading the code: project discovery and `ProjectModelMarksExactlyTheTestProjectsAsTestProjects` fail loudly; the nested `.editorconfig` checks and some `FindRepositoryFiles` scans pass without checking. The issue states this and says it was not run.
