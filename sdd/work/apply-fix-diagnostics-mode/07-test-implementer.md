Role: test implementer
Commit: 6d73a08
Verdict: tests written

Repair round 1, auditor findings #1 and #2 (06-auditor.md), lead decisions 6 and 7. My prompt carried no intended fix or suspected cause beyond the lead's recorded decisions.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixRunCommandDiagnosticsOnlyTests.ExecuteAsyncListsTheDiagnosticsOfARuleDisabledByDefault` | finding #1, FC-016 (tooling, no spec) | `CodeFixRunCommand.ExecuteAsync` | fail: `== Example.cs [LF] == no-diagnostic` instead of `1 diagnostic(s)` (observed, also through `scripts/apply-fix.sh --diagnostics-only RH7305A`) |
| `...ExecuteAsyncListsTheFormattedMessageOfARuleWithMessageArguments` | finding #2, FC-017 | same | pass (implementation already formats; auditor ran it) |
| `...ExecuteAsyncListsASpanThatCrossesALineWithItsEndLine` | finding #2, FC-017 | same | pass |

No `[Requirement]` tags: no spec covers the tooling.

Details:
- RH7305A: the fixture is the RH7305A-001 input (`VerifyDiagnosticWhenClassHasPropertiesAndMethodsWithoutRegions`); the test asserts the descriptor is disabled by default (so the test keeps its meaning), one `Example.cs(1,16)-(1,23): RH7305A: <message>` line per ending, no `RH7305:` line (the enabled sibling that reports the same type is not listed), and the summary `2 diagnostic(s), 0 no-diagnostic`.
- RH2009: six nested `if` statements, cognitive complexity 1+2+...+6 = 21 over the default limit 15. The expected message is `string.Format(InvariantCulture, descriptor.MessageFormat, 21, 15)`; the test asserts the format holds `{0}` and `{1}` and the output holds neither, so a title or an unformatted format fails. Span `Complex.cs(3,19)-(3,20)` (identifier `M`).
- RH3207: arrow clause from line 3 to line 4, `Sample.cs(3,15)-(4,14)` under LF and CRLF, so an end line copied from the start line fails; the fixture stays untouched on disk.
- Every message is read from the analyzer descriptor; `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` passes.

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- Decision 6 turns the requested ID on "in both modes"; the code-fix mode cannot be reached with a disabled-by-default rule, because RH7305A, the only such descriptor (auditor's `rg`), has no code fix provider and is refused at resolution. A fake disabled-by-default analyzer with a provider would need injection the command does not offer; the fixture-level `FixtureRunner.RunAsync` path is the implementer's shared change, and no shipped rule exercises it.
- A test that a fixture-authored `#pragma warning disable RH7305A` still suppresses after the ID is enabled: the auditor lists suppression as holding today; whether enabling via global config keeps pragmas effective is the implementer's choice of mechanism (both `dotnet_diagnostic` severity and `WithSpecificDiagnosticOptions` keep pragmas), so no new condition is added on that side.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.CodeFixRunCommandDiagnosticsOnlyTests"   # 1 failed (RH7305A), 15 passed
scripts/test.sh --project architecture --filter "FullyQualifiedName~ResourceTextLiteralTests"                                    # passed
```

## Follow-up candidates
_None._
