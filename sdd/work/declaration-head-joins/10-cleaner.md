Role: cleaner
Commit: 4d7aa11 (base; cleanup committed on top)
Verdict: clean

Applies to both #2117 and #2118 (one shared tree; no warning is specific to one issue except where noted).

## Formatted
_None._ `scripts/format.sh` over the 19 changed C# files reformatted nothing; the later form-only edits below were re-formatted (0 changes).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2009 cognitive complexity 20 > 15 (#2118) | src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs, GetGapInFrontOf | Moved the pattern-designation condition into a new private helper GetPatternDesignationGap; same condition and result |
| RH2008 135 lines > 120 (#2118) | tests/Reihitsu.Formatter.Test/Regression/LineBreaks/PatternDesignationJoinTests.cs, DesignationJoinsInEveryParentAndEnclosingPatternsKeepTheirLayout | Moved the unchanged input and expected raw strings into two private consts in a Constants region; assertion and texts unchanged |
| RH7110 member order (#2117) | RH5111...AnalyzerTests.cs, RH5417...AnalyzerTests.cs (tests/Reihitsu.Analyzer.Test/Formatting) | Moved the private helper VerifyUnderBothLineEndings from the Tests region into the Methods region (static before instance in RH5111); body unchanged |

## Unresolved
_None._

## Checks
- scripts/build.sh: 0 Warning(s), 0 Error(s)
- formatter focused (DeclarationKeywordJoin, DeclarationTypeNameJoin, PatternDesignationJoin, UnsupportedDeclarationKeywordAndDesignationComment): Passed 163/163
- analyzer RH5111 and RH5417: Passed 390/390
- cli CliDeclarationKeywordAndDesignationCommentEndToEndTests: Passed 6/6

## Follow-up candidates
_None._
