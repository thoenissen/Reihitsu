# Second merge of main into thoenissen/Reihitsu#2441

- Issue thoenissen/Reihitsu#1433; lane behavior-change; the change was published before. Maintainer's request: merge `main` and resolve conflicts.
- `git merge origin/main` (0e7e719) is in progress in the working tree, not committed. One conflict: `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs`.
- Both sides restructured `IsDocumentingComment`: this branch extracted `GetDocumentationStartIndex`, used by the RH5104 analyzer; `main` (thoenissen/Reihitsu#2443) extracted `GetDocumentingCommentsStart`. The behavior of both sides stays: the specs of both sides hold after the merge, RH5104-009 among them.
- Next: implementer resolves and commits the merge; cleaner; then CI.
