# Lead — directive-line-end-whitespace, merge of `main`

- Pull request thoenissen/Reihitsu#2444 for thoenissen/Reihitsu#960 and thoenissen/Reihitsu#1579, lane behavior-change. Audited and validated before the merge; the run's note is `squad/notes/2026-12-23-directive-line-end-whitespace.md`.
- Request of the maintainer: merge `main` and fix conflicts where there are any.
- `origin/main` is 51ea99d0 (wrapping of long lines, thoenissen/Reihitsu#2431). It reformats most files of the repository and changes how its own files are formatted.
- Conflicts: `sdd/formatter-architecture.md` (phase table rows `IndentationPhase`, changed on `main`, and `CleanupPhase`, changed here) and `sdd/specs/formatter/pipeline.md` (the `Uses` row). Both sides add independent entries.
- Steps: spec author resolves both files, keeping both sides, and commits the merge (01); cleaner formats this pull request's C# files by the rules now on `main` and builds (02); validator (03). No second audit: the sides overlap only in independent entries, unless a role finds more.
