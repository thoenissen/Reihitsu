Role: test implementer
Commit: 1c16160e3a54c352c735e8d0a6a94555cc2812f6
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. Scope follows *Decisions taken* 1 and 2 in `00-lead.md`: tests of existing behavior, so every test passes on the unchanged code.

## Tests
All in `tests/Reihitsu.Core.Test/FormattingTextAnalysisUtilitiesTests.cs`, through `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices`, each a `[DataRow]` over LF (`"\n"`) and CRLF (`"\r\n"`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `GetNonFormattableLineIndicesReturnsAllLinesOfMultiLineVerbatimUtf8Literal` (LF, CRLF) | SHARED-DIAG-003; FC-033 (CRLF row), FC-035 (literal index set) | private `AssertNonFormattableLineIndices` | pass: exactly lines {4..8} — the literal's opening line, a `///no space` line, a whitespace-only line, an empty line, and the closing `last"u8;` line; lines 3 and 9 excluded |
| `GetNonFormattableLineIndicesReturnsAllLinesOfMultiLineRawUtf8Literal` (LF, CRLF) | SHARED-DIAG-003; FC-033 (CRLF row), FC-035 (literal index set) | private `AssertNonFormattableLineIndices` | pass: exactly lines {4..10} — opening `"""`, `first`, `///no space`, whitespace-only, empty, `last`, closing `"""u8;`; lines 3 and 11 excluded |

`AssertNonFormattableLineIndices` also asserts that the fixture parses without diagnostics and holds exactly one literal, of kind `Utf8StringLiteralExpression` with token kind `Utf8StringLiteralToken` (verbatim) or `Utf8MultiLineRawStringLiteralToken` (raw), so a fixture that drifts out of the `Utf8StringLiteralExpression` branch fails instead of passing on another branch (FC-034). The expected sets are written as literal integers, not computed from spans (FC-035). The exact-set comparison covers both sides of the boundary: the lines before and after the literal must not be in the set.

Falsifiability check: temporarily changing the expected sets (dropping line 8 from the verbatim case, adding line 11 to the raw case) made all four rows fail; the change was reverted (`git diff` shows only the additions).

## Scenarios (bug fix)
_N/A — tests lane, existing behavior._

## Not covered, and why
- **Content axis (`///`, whitespace-only, empty lines) as a separate helper dimension**: `GetStringLineIndices` selects lines by node kind and span only (`AddIntersectingLineIndices` over `literalExpression.Span`), never by line text; the fixtures still hold such lines. Rule-level content skipping is pinned by the RH5023, RH8301, RH8302, and RH6004 tests the skeptic lists (`01-skeptic.md`, *Candidate inputs at rule level*). Dropped per decision 1.
- **Regular, verbatim, raw (single and multi-line), single-line `"..."u8`, `$"`, `$@"`, `$"""` single-line, `$$"""` multi-line**: pinned by `GetStringLineIndicesReturnsLinesForAllSupportedStringVariants` (coverage first).
- **Single-line raw `"""..."""u8`**: same `Utf8StringLiteralExpression` branch as the pinned `"..."u8` and single-line, so the span mapping adds nothing (skeptic's cell table).
- **Rule-level test through a consumer**: dropped per decision 1; every consumer's literal skip is pinned for at least one literal kind and the rules do not distinguish kinds.
- **Failure-class walk**: no production change, so the guard, trivia, rewrite, code-fix, formatter-stability, and unsupported-shape classes have nothing to reach; none of the *Matrices for every change* applies (no token removed, no gap joined, no node type newly handled). FC-017/FC-033 are addressed by the CRLF rows and exact sets; FC-035 by literal expectations. The FC-035 shape in the existing test's `GetIntersectingLineIndices` was left unchanged (out of scope, noted by the skeptic).

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/literal-line-tests/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.FormattingTextAnalysisUtilitiesTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/literal-line-tests/timing.log scripts/test.sh --project architecture
```
Results: class 10/10 passed (6 existing + 4 new rows); architecture 331/331 passed. `scripts/format.sh` left the file unchanged.

## Follow-up candidates
_None._
