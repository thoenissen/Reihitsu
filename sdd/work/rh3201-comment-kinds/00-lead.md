# Lead — rh3201-comment-kinds, after publishing

Issue thoenissen/Reihitsu#1280, pull request thoenissen/Reihitsu#2443, lane behavior-change. The run's record is `squad/notes/2026-12-23-rh3201-comment-kinds.md`.

The maintainer asked to merge `main` and fix conflicts. `main` (51ea99d) merged without conflicts. It makes the formatter wrap long lines, and `scripts/format.sh --check` now reports three test files of this pull request:

- `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs`
- `tests/Reihitsu.Analyzer.Test/Base/CommentPositionAnalyzerBaseCostTests.cs`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3201CommentsMustContainTextAnalysisCostTests.cs`

Next step: cleaner (01), then push for CI.
