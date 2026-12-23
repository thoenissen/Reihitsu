# Lead — merge-main-1078

- Issue: thoenissen/Reihitsu#1078, PR thoenissen/Reihitsu#2440. The run's record is `squad/notes/2026-12-23-spacing-comment-gaps.md`.
- The maintainer asked to merge `main` and to resolve the conflicts. `main` moved from 1787428 to 51ea99d (thoenissen/Reihitsu#2431: the formatter wraps long lines at more places, and the repository's files are re-wrapped).
- Nine test files conflict; the merge is in progress in the working tree, uncommitted.
- Decision: the test implementer resolves the conflicts, keeping both sides (this branch's changed expectations, `main`'s layout), then the cleaner formats the files this branch changes. Focused tests run locally; CI runs the full set. No second audit: in the files both sides change, `main` changes layout only.
