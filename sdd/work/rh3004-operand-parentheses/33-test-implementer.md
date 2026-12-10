Role: test implementer
Commit: b950b5e
Verdict: tests written

This pass carries out the test-implementer part of Decision 23 in `00-lead.md` (finding #8 of `31-auditor.md`, an architecture finding; not a repair round), as `32-spec-author.md` names it. My prompt carried no intended fix, suspected cause, or hoped-for verdict. No production code was touched.

## Tests

All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix` (new, placed after `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix`) | RH3004-013 | `Verify` (iterative and Fix All, exact text), with `FixedState` and `BatchFixedState` `MarkupMode.Allow` so `{\|CS0103:Foo\|}` stays an expected diagnostic in the fixed source | pass |

- **Input and expected.** These are RH3004-013's block "In an argument, the same error leaves the conversion in place" (`sdd/specs/analyzer/RH3004.md`, lines 1825 to 1860), copied verbatim. `{|CS0103:Foo|}` is marked before and after the fix.
- **Expected now: pass.** The test pins main's unchanged output (`32-spec-author.md` checked that 2e9d7af gives the same fix), so passing on the head is the intended result. A passing run here is not evidence of a fix.
- **Comment corrections.** Three comments said "convert(s) to no type". They now say the compiler reports no conversion:
  - the comment in `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix` now ends "in these variable initializers";
  - the CS0246 comment in `SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix`;
  - the CS1660 comment after it.
- **Results.** `scripts/format.sh` changed nothing. The whole class passes: 61 tests, which is 60 before plus the new one.

## Scenarios (bug fix)

_Not applicable_: architecture finding, text only.

## Not covered, and why

- **Coverage first.** `rg CS0103` over the RH3004 tests found only the variable-initializer test. No existing test pinned the argument position.
- **Cast operand and `+=` value with a body error.** Decision 23 asks for the argument test only. These positions are named in the "elsewhere" sentence, but no spec example block shows them.
- **CRLF, trivia in gaps, formatter parity.** No layout or production code changed in this pass.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxOperandTests"
```

## Follow-up candidates

_None._
