# Merge of main into thoenissen/Reihitsu#2441

- Issue thoenissen/Reihitsu#1433; lane behavior-change; the change was published before.
- Maintainer's request: merge `main` and resolve conflicts. Merge commit e69516d, no textual conflict.
- `main` now wraps long lines at operators, patterns, and collections; `scripts/format.sh --check` reports two test files of this pull request as not formatted.
- Next: cleaner; then CI. No second audit: the merge changes no code of this pull request beyond formatting.
