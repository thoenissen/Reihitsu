Role: cleaner
Commit: 4dea047
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 24 C# files changed against `origin/main`: 0 formatted.)

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer`, filtered to RH5122, RH5123First, RH5011, EmbeddedStatementRuleOrder, RH5405Braces, RH5406Braces, RH5407Use, RH2112, SelfHosting, FixAllProviderCreation, RH5103, RH5030, and RH3208: 1047 passed, 0 failed.
- `scripts/test.sh --project cost`, filtered to EmbeddedStatementRuleCostTests, RH5122, and RH5123: 16 passed, 0 failed.

## Follow-up candidates
_None._
