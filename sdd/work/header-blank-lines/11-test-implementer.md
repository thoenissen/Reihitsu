Role: test implementer
Commit: 50891d27 (tests; production code as audited at 83c41619)
Verdict: tests written

Repair round 1, finding 1 of `10-auditor.md` (SHARED-HEADER-006). The finding names a cause and a suggested change; both were ignored. The expected values come from the requirement. For each input, a disposable program outside the repository printed the parser's result with no code of this repository: the next token, the skipped text in the gap, and the position of each error.

## Tests

Each row runs under LF and CRLF, with documentation comments parsed and not parsed. The rows of the first two tests run in all four rule classes.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderElementBlankLineTestsBase.SyntaxErrorBehindTheElementInFrontOfAnotherOneSilencesTheRule` (new, 6 rows) | SHARED-HEADER-006; FC-001, FC-017 | `VerifyNotReported` | RH5052: all 6 fail. RH5053: the 2 rows with `}` fail. RH5050, RH5051: pass |
| `HeaderElementBlankLineTestsBase.SyntaxErrorElsewhereChangesNothing` (4 rows added: `}` in front, on its own line and on the element's; `[` as the next element; `)` inside the next type) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | pass |
| `RH5050….SkippedTextBehindTheDirectiveOfANamespaceSilencesTheRule` (new, 2 rows) | SHARED-HEADER-006 | `VerifyReported` | both fail |
| `RH5052….SkippedUsingKeywordOrDirectiveBehindTheListSilencesTheRule` (new, 7 rows) | SHARED-HEADER-006 | `VerifyReported` | the 5 rows with `using` on the line of the next element fail; `using` / `class C;` and `using X;` / `class C;` pass |
| `RH5053….SkippedTextBehindTheHeadSilencesTheRule` (new, 7 rows) | SHARED-HEADER-006 | `VerifyReported` | the 5 rows with nothing, `#error E`, `#endregion`, `[assembly: A]`, or `;` in front of `x extern alias X;` fail; `}` / `x extern alias X;` and `[assembly: A]` / `class C;` pass |
| `RH5053….SyntaxErrorOfANeighborChangesNothing` (new, 2 rows) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | pass |

20 cases fail, each because a diagnostic is reported where none is expected; 766 of the 786 cases of the rule classes pass. `Reihitsu.ArchitectureTests` passes (375).

The passing rows pin the other side of the boundary:

- `using namespace N;` / `class C;`: CS1041 stands at `namespace`, the head's first token, but is about the unfinished using directive in front. The head is reported.
- `namespace N;` / `global class C;`: CS0116 stands at the first character of the next element, and the gap holds no skipped text. The error is the next element's, so the head is reported.

## Scenarios (bug fix)

_None._ Not a bug-fix lane; the failing rows are listed above.

## Not covered, and why

- **RH5050 with the auditor's input as written** (`extern alias X;` / `(` / `[module: B] using System;` in a file without a namespace): there the parser reads `(` as the start of a top-level statement, skips nothing, and reports every error behind the first token of that statement. By SHARED-HEADER-006 the directive is to be reported, so this input is no member of the class. Inside a namespace, `(` and the list are skipped; the two new rows use both namespace forms.
- **RH5051:** no failing input found, as in the audit. The shared rows run for it and pass.
- **Skipped text without a compiler error** (`#pragma foo` / `)` / `class C;`, only the warning CS1633): no test. The requirement's first sentence asks for an error the compiler reports, its second names skipped text without that condition. The audit accepts either result.
- **Cost of reading the errors** (FC-046): pinned by `ManyNamespacesWithASyntaxErrorAreAnalyzedInLinearTime`.
- **Formatter parity, Fix All, and the other matrices:** the finding concerns only whether a rule reports at a syntax error; the tests of `06-test-implementer.md` pin the rest.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH505"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
