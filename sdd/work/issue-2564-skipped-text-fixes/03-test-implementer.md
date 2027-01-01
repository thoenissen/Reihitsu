Role: test implementer
Commit: d3aaf682fcba (branch head before this handover; `src/` is unchanged from `main`)
Verdict: reproduced

New files in `tests/Reihitsu.Analyzer.Test/Shared/`: `CodeFixNextToSkippedTextTests.cs` (37 cases), `FixAllNextToSkippedTextTests.cs` (9 cases), and their helper `SkippedTextCodeFixVerifier.cs`. 46 cases: 39 red, 7 green. `scripts/test.sh --project architecture`: 375 passed.

The helper runs each source in the modes `Diagnose` and `Parse`, each under LF and CRLF. It checks that the source holds text the parser skips, that it compiles in `Diagnose` (unless the test says `compiles: false`), that the rule reports exactly the marked spans, and that a fix is offered for `{|offered:…|}` and none for `{|withheld:…|}`. `VerifyFixAllAsync` runs the Fix All provider directly at the scopes document, project, and solution, so it also reaches one that registers nothing. `MarkupMode` and `AnalyzerTestsBase` are not used: `TryApplyCodeFixAsync` parses in `Parse` only, and the testing library runs no Fix All when no fix is offered.

## Tests

F21 = SHARED-FIX-021, F3 = SHARED-FIX-003. Helper: S = `VerifyOfferedFixesAsync`, A = `VerifyFixAllAsync`.

`CodeFixNextToSkippedTextTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TripleSlashCommentInFrontOfSkippedTextHasNoFix` (RH8401, reproduction) | F3, F21, RH8401-004 | S | red, CS1022 |
| `CommentOnTheLineOfSkippedTextHasNoFix` (RH5104, 3 rows, reproduction) | F3, F21, RH5104-004 | S | red, CS1022, CS1513 |
| `TripleSlashCommentInFrontOfSkippedTextHasNoFixInEveryPlace` (RH8401, 7 rows) | F3, F21, RH8401-004 | S | red, CS1022, CS1513, CS1001, CS1014 |
| `ElementOfAMemberWithoutAReturnValueHasNoFix` (RH8107) | F3, F21, RH8107-006 | S | red, CS1022 |
| `ValueElementHasNoFix` (RH8202) | F3, F21, RH8202-003 | S | red, CS1022 |
| `PlaceholderElementHasNoFix` (RH8204) | F21, RH8204-003 | S | red, offered |
| `TagInDifferentCasingHasNoFix` (RH8205) | F3, F21 | S | red, CS1022 |
| `ContentBehindAClosingTagHasNoFix` (RH8308) | F3, F21 | S | red, CS1022 |
| `BlankLineInDocumentationHasNoFix` (RH8302) | F3, F21 | S | red, CS1022 |
| `BlankLineBehindAnOpeningBraceHasNoFix` (RH5022) | F3, F21 | S | red, CS1513 |
| `BlankLineThatKeepsADirectiveValidHasNoFix` (RH5022, candidate 2) | F3, F21 | S | red, CS1040 |
| `EmptyCommentHasNoFix` (RH3201) | F3, F21, RH3201-005 | S | red, CS1001 |
| `EmptyRegionHasNoFix` (RH7310) | F3, F21 | S | red, CS1001 |
| `RegionWithItsStartNextToSkippedTextHasNoFix` (RH7303) | F3, F21 | S | red, CS1513 |
| `RegionWithItsEndNextToSkippedTextHasNoFix` (RH7303, candidate 3) | F21 | S | red, throws |
| `HarmlessFixNextToSkippedTextIsWithheld` (RH6025) | F21, RH6025-004 | S | red, offered |
| `TabNextToSkippedTextHasNoFix` (RH5601, decision 5) | F21 | S | red, offered |
| `WellFormedCommentNextToSkippedTextHasNoFix` (RH8401) | F21 | S | red, offered |
| `OrdinaryCommentInFrontOfSkippedTextHasNoFix` (RH5104) | F21 | S | red, offered |
| `CommentBehindSkippedTextInTheSameTriviaHasNoFix` (RH8401, 2 rows) | F21 | S | red, offered |
| `WhitespaceBehindSkippedTextOnItsLineHasNoFix` (RH5602) | F21 | S | red, offered |
| `SkippedTextInTheTriviaOfAnotherTokenDoesNotWithholdTheFix` (RH8401) | F21, FC-003 | S, A | green |
| `CommentWithoutSkippedTextKeepsItsFix` (RH8401) | F21, FC-003 | S, A | green |
| `SkippedTextInTheTrailingTriviaDoesNotWithholdAFixInTheLeadingTrivia` (RH8401) | F21, FC-003 | S, A | green |
| `SkippedTextInTheLeadingTriviaDoesNotWithholdAFixInTheTrailingTrivia` (RH6025) | F21, FC-003 | S, A | green |
| `SkippedTextInsideARegionDoesNotWithholdTheFix` (RH7303) | F21, FC-003 | S, A | green |
| `DiagnosticOnATokenKeepsItsFix` (RH4115) | F21 | S, A | green |
| `DiagnosticOnATokenWhoseTriviaHoldsSkippedTextKeepsItsFix` (RH4101) | F21 | S, A | green |

`FixAllNextToSkippedTextTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TwoCommentsInFrontOfSkippedTextAreNotChanged` (RH8401) | F3, F21, FC-008 | A | red, CS1022 |
| `SingleFixesOfTwoCommentsInFrontOfSkippedTextAreWithheld` (RH8401) | F21 | S | red, offered |
| `RegisteredFixesSkipTheCommentNextToSkippedText` (RH8401) | F3, F21 | A | red, CS1022 |
| `DocumentOrderFixesSkipTheElementNextToSkippedText` (RH8204) | F21 | A | red, both changed |
| `UnregisteredTagFixesSkipTheTagNextToSkippedText` (RH8205) | F3, F21 | A | red, CS1022 |
| `UnregisteredTagFixAloneNextToSkippedTextIsNotApplied` (RH8205) | F3, F21 | A | red, CS1022 |
| `UnregisteredEmptyRegionFixesSkipTheRegionNextToSkippedText` (RH7310) | F3, F21 | A | red, CS1001 |
| `UnregisteredRegionFixesSkipTheRegionThatStartsNextToSkippedText` (RH7303) | F3, F21 | A | red, CS1513 |
| `UnregisteredRegionFixesSkipTheRegionThatEndsNextToSkippedText` (RH7303) | F21 | S, A | red, throws |

The red cases stop at the first variant. A temporary change of the helper, since reverted, ran all four variants of every case: each red case fails in each of them on the difference above, and no premise check fails.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| RH8401, the issue's input | LF, CRLF | single fix, `Diagnose` and `Parse` | reproduced | offered, result has CS1022; expected: not offered |
| RH5104, the issue's input, with and without `#pragma foo` | LF, CRLF | as above | reproduced | as above |

**Candidate 2 (RH5022): covered by SHARED-FIX-021.** The reported position is the blank line, which lies in the trailing trivia of the brace, together with the skipped text.

**Candidate 3 (RH7303): covered for the region itself, and only in part for the rest of the document.** The `#endregion` stands next to the text, so SHARED-FIX-021 withholds both diagnostics of that region. But the exception today ends the registration for every diagnostic of the document, also for a region in another method with no skipped text near it. SHARED-FIX-021 does not withhold that fix and demands it in a Fix All. A check in front of the provider's code does not reach this case, because that code then still runs for the other region. `UnregisteredRegionFixesSkipTheRegionThatEndsNextToSkippedText` pins it.

## Not covered, and why

- **RH8402:** it replaces ordinary comments, needs a configuration, and `01-skeptic.md` saw no failure. Withheld by the same shared condition.
- **The other fixes that never failed** (RH5020, RH5023, RH5028, and so on): RH6025, RH5601, RH5602, and RH8204 stand for them. This holds as long as the condition has one owner for all providers. If the implementer states it per rule, each needs a test.
- **`/** */` variants of RH8107, RH8202, RH8205:** the requirement asks for the trivia list, not the comment kind; RH5104 covers the kind.
- **A `#if` in the gap:** pinned by the tests of RH5104-007 and RH8401-009.
- **The Fix All of RH3002, RH7101, the attribute-list shapes, and the casing rules:** they report tokens or nodes, never a position in trivia. RH4115 and RH4101 cover the casing Fix All.
- **FC-044:** the requirement excludes looking for an error; the `compiles: false` tests and the run in both modes pin that.
- **Matrices for every change:** none applies beyond *Trivia in a gap*, as `01-skeptic.md` states.
- **Existing tests:** searched for `#pragma foo` and for skipped text in names and comments; none asserts a fix for a position in trivia with skipped text, so none was changed. The search does not see a stray token that no comment or name mentions; the validator's default run would. Tests to keep green: `RH3202…VerifyFixIsWithheldOnlyForTheMethodThatHoldsSkippedText`, the other sides in RH7203, RH5119, RH5113, and RH5513.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~NextToSkippedTextTests"
scripts/test.sh --project architecture
```

One look per diagnostic at a long trivia list can become quadratic when the list holds many reported comments; `scripts/test.sh --project cost` with the filters `RH8401`, `RH5104`, `RH3201`, and `RH8205` holds the existing scaling tests. Not run here.

## Output questions

_None._

## Architecture findings

None beyond `01-skeptic.md`.

## Follow-up candidates

_None._
