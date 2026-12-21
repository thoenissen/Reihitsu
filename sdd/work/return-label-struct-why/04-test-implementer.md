Role: test implementer
Commit: dae78e8
Verdict: #1659: tests written; #1538: nothing to test (spec text only)

The prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing to ignore.

## thoenissen/Reihitsu#1659

Specs and tests for existing behavior (lead decisions 2, 4): the test pins today's output, which unchanged FMT-SWITCH-004 and FMT-SWITCH-006 demand, and passes on the unchanged code.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SwitchCaseBraceRequirementTests.ReturnOnlyAndThrowOnlySectionsWithMultiLinePropertyPatternBraceTheSwitch` (`tests/Reihitsu.Formatter.Test/Regression/SwitchCaseBraces/SwitchCaseBraceRequirementTests.cs`) | FMT-SWITCH-004, FMT-SWITCH-006; FC-034 (the issue's own shape: typed property pattern, `{` on its own line at the `case` column, `return;` in a `void` method), FC-017 | `FormatterTestsBase.AssertRuleResult(input, expected)` (LF and CRLF, second pass) | passes |

Input and expected output are exactly the spec author's fixture and output in `01-spec-author.md` (confirmed by the skeptic in `02-skeptic.md`, fixture `A.cs`): the `return;`-only and the `throw`-only sections are braced one level under `case`, the property-pattern braces align under `Point` plus one column, the switch is braced, a blank line follows each section ending with `}`, and the last section keeps `break;` behind its block. Expected values come from the specs' statements and the handovers' format.sh output on unchanged main, not from a patched code copy (FC-035; no production change exists in this run).

### Scenarios (bug fix)
_N/A._ Not a bug fix: the output is already the specified one.

### Not covered, and why
- `return <expr>;`-only under a multi-line label: already pinned by `RecursivePatternAlignmentTests.CasePatternRecursivePatternKeepsBraceOnCaseLineAndBracesBody`, `JoinedDeclarationInsideWrappedConstructTests.PropertyPatternOfACaseLabelWrappedOnlyInADeclarationPatternKeepsItsBraceOnTheLabelsLine`, and `JoinedDeclarationInsideWrappedConstructTests.ListPatternOfACaseLabelWrappedOnlyInAVarPatternGetsOneElementPerLine` (skeptic's search; coverage-first).
- The `break`-only side of FMT-SWITCH-006 next to a multi-line label: pinned by `BreakOnlySectionWithMultiLinePropertyPatternDoesNotMakeTheSwitchMultiLine` and `BreakOnlySectionWithMultiLinePropertyPatternStaysBareWhenAnotherSectionBracesTheSwitch` in the same class, so both sides of the exemption are covered.
- `throw`-only under list, positional, and parenthesized patterns: same predicate `SwitchCaseBraceRewriter.LabelContainsMultiLinePattern` decides every pattern kind, and the terminal statement only meets `IsEmptySection` (`break`-only) before it; the pattern-kind axis is pinned for other bodies by `SwitchCaseBraceRewriterTests.SectionWithBodyAndMultiLineParenthesizedPatternAddsBraces`, `SwitchCaseBraceRequirementTests.MultiLinePropertyPatternInLabelMakesTheSectionMultiLine`, and the list-pattern test above. The skeptic ran B, E, F fixtures; all braced.
- Matrices of *Matrices for every change*, FC-003, FC-004/019–021, code-fix and Fix All classes: no condition, edit, gap, guard, or code fix changes in this run; the test pins existing behavior only. Line endings and idempotency are covered by `AssertRuleResult` (FC-010, FC-017).
- Existing tests asserting a changed output: none; no output changes.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1538

Nothing to test: the change is `Why:` text only in FMT-STRUCT-003 (and the adjacent FMT-SWITCH-010), proven text-only by `scripts/verify-text-only.sh` in `03-spec-author.md`; no example or statement changed, so no test derives from it.

## Whole run

### Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/return-label-struct-why/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.SwitchCaseBraces.SwitchCaseBraceRequirementTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/return-label-struct-why/timing.log scripts/test.sh --project architecture
```
Results: `SwitchCaseBraceRequirementTests` 29 of 29 passed (the new test included); architecture 331 of 331 passed. `scripts/format.sh` on the test file: `Formatted 0 of 1 file(s).` No memory was used.
