Role: test implementer
Commit: a2f81f96 (production code as audited at dc91cfe5)
Verdict: #960: tests written; #1579: tests written

Repair round 3: finding 6 and the members of finding 5 of `16-auditor.md`, with the outputs of FMT-CLEAN-011 as amended by `17-spec-author.md`. Every test this file does not name is as `12-test-implementer.md` describes. Both issues share the requirement, so the tables are written once. The auditor's handover suggests a change for finding 5; the expected values come from the spec, not from it.

DLE = `Formatter.Test/Regression/Cleanup/DirectiveLineEndWhitespaceTests`, 5404 = `Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`.

## Tests

"Fails" means: `ArgumentException` (Parameter 'kind') in `CleanupPhase`, the failure of finding 5, and nothing else. A row stops there, so its later whitespace variants and CRLF are not observed on this head.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| DLE `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` (extended, 6 rows): each character behind a space for nine directives, `CS0169` and `#define FOO` included, and directly behind a message, a comment, an open and a closed string, and `0169` | FMT-CLEAN-011; FC-003, FC-017 | `AssertRuleResult` | passes |
| DLE `WhitespaceCharacterDirectlyBehindAnIdentifierIsRemoved` (5 rows, every character but U+FEFF): `CS0169`, `#define FOO`, `#nullable enable`, `#pragma foo bar` | FMT-CLEAN-011; FC-003 | `AssertRuleResult` | passes |
| DLE `ByteOrderMarkDirectlyBehindAnIdentifierStays` (9 rows): alone, and with spaces, a tab, or both behind it, which are removed | FMT-CLEAN-011; FC-016 | `AssertRuleResult` | 9 fail |
| DLE `ByteOrderMarkDirectlyBehindAnIdentifierStaysInConditionsAndInactiveDirectives` (2 rows): behind the symbol of an `#if` and an `#elif`, and behind `#define FOO` and `#pragma foo bar` in a branch the build does not compile | FMT-CLEAN-011; FC-016, FC-027 | `AssertRuleResult` | 2 fail |
| DLE `ByteOrderMarkDirectlyBehindAnIdentifierThatEndsTheFileStays` | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| 5404 `FixKeepsTheByteOrderMarkOfAnIdentifierAtTheEndOfAPragmaLine` (LF, CRLF) | FMT-CLEAN-011; FC-016 | `VerifyCodeFixWithEndOfLine` | 2 fail |

`AssertRuleResult` runs LF and CRLF and a second pass.

- Focused runs: Formatter 12 failed, 82 passed; Analyzer 2 failed, 160 passed; Architecture 367 passed.
- The fixtures can be met: in a throwaway worktree whose cleanup phase shortened no identifier, all 94 Formatter tests and both rows of the 5404 test passed.
- U+FEFF is written as the escape `\uFEFF` once per file, in a constant. The bytes `EF BB BF` occur in neither file, except as the encoding mark at offset 0 of the 5404 file, which was there before.

## Not covered, and why

- **U+FEFF directly behind `#else`, `#endif`, `#nullable enable`, `#line default`, `#warning`**: the compiler reports a syntax error, so no caller formats the file (16-auditor).
- **The other node-level entry points**: the same `CleanupPhase` call as 5404; `ReihitsuFormatterNodeDirectiveLineEndTests` holds each entry point.
- **U+2028, U+0085**: the compiler reads them as line breaks, not as whitespace.
- **Fix All**: no code fix changes.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
