Role: cleaner
Commit: 0062798f (base; repair committed on top)
Verdict: clean

The prompt carried no intended fix or hoped-for verdict.

## Formatted
- src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs (moved a method, formatter normalized the blank line).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7103 static before instance | BlankLineEditor.cs line 346, HasCommentStartingItsLine | Moved the public static method, with its documentation, up behind HasBlankLineBeforeToken so public static members precede the instance members; no body change |

## Unresolved
_None._ The three failing tests of 09-cleaner no longer fail.

## Checks
- scripts/build.sh: 0 Warning(s), 0 Error(s).
- scripts/test.sh --project formatter: Passed 10498, Failed 0.
- scripts/test.sh --no-build --project selfhosting: Passed 6817, Failed 1 (WorkingDocumentsDirectoryContainsNoFiles, fails only because sdd/work/ holds this run's working files; not a formatting result).
- Self-hosting formats every .cs file under the FormatterSourceCatalog directories (Core, Analyzer, Analyzer.CodeFixes, Cli, Formatter, and the Analyzer, Cli, Formatter, SelfHosting test projects) with the run's formatter, one test row each; all those rows pass, so those sources are formatted. Not covered by it: tests/Reihitsu.Core.Test, ArchitectureTests, Tooling.Test, Playground.Test, and src/Reihitsu.Analyzer.Package.

## Follow-up candidates
_None._
