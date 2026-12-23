# Implementer — wrap-remaining-constructs, rewrite of the repository's files

Role: implementer
Commit: 19ae016 (pure formatter output), 7f76f4f (splits), and the commit that adds this file
Verdict: tests pass

The Release build is still red, because of one test type (*Left to the test implementer*). All test runs below are therefore Debug builds. My prompt carried no intended fix or suspected cause.

Issues thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 share this step; everything is in *Whole run*.

## Whole run

### Changes

**19ae016, the rewrite.** `scripts/format.sh --force src tests scripts` on c5ced94: 872 of 2436 files, 12293 insertions, 3740 deletions. `--force` is needed, because without it the CLI asks for a confirmation that a script cannot give.

- A second run reports 0 files.
- `scripts/verify-text-only.sh` on the uncommitted rewrite: in 868 files the tokens, literals, directives, and disabled text are identical and only layout changed. The other 4 gained only pairs of `{` `}` around the sections of a `switch`, where a wrapped line makes a section multi-line (12 pairs): the analyzers of RH5301 and RH5303, `PipelineTraceCommand`, `SpecCatalog` of the architecture tests. Without braces and whitespace, their text is the same as before.
- The seven file-based apps under `scripts/` are not formatted. Their first lines (`#:package` and the like) are no C# for the parser, so the formatter skips them, as `scripts/README.md` says. With those lines removed, only `benchmark.cs` differs from the formatter's layout in more than its first and last lines, partly in places that are older than this run. I left it.

**7f76f4f, the splits.** No behavior change intended, no suppression, no ruleset change.

| File | What changed |
|---|---|
| `Base/CasingRenamedCodeUtilities.cs` (new) | The checks that compare the renamed documents with the original ones, moved from `CasingRenameSafetyUtilities` (RH2111) |
| `Base/CasingRenameSafetyUtilities.cs`, `Base/CasingCodeFixProviderBase{T}.cs` | The checks behind the finished rename are `KeepsOtherCodeAsync`, in the same order (RH2008, RH2111) |
| `RH3004UseLambdaSyntaxCodeFixProvider.cs`, `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs` | The block's text is one concatenation instead of a `StringBuilder`; `GetIndentation` (RH2008) |
| `Data/ConfigurationSpanUtilities.cs` (new) | The spans of validation errors, moved from `ConfigurationManager` (RH2111) |
| `Rules/Clarity/RH3002PositionUtilities.cs` (new) | The two position checks and their helpers, moved from the RH3002 analyzer (RH2111) |
| `FileSelection.cs`, `FormatCommandHandler.cs` | `CollectFiles` moved to `FileSelection`, which already owns the selection rule (RH2111) |
| `ArgumentAlignmentContributor.cs` | `AlignBracketedList` holds the lists between brackets (RH2008) |
| `KeptPartLayout.cs` | `PlacePartLine` is the body of the loop (RH2008) |
| `PrecheckPhase.cs` | `FindTriviaBehindNameEquals`; `CreateDeclarationCandidates` finds the trivia in front of a comma itself (RH2008, twice) |
| `UsingDirectiveOrderingRewriter.cs` | `CreateTrailingTrivia` (RH2008) |
| `ReihitsuFormatter.SplitField.cs` | `ReplaceTargetField`, `GetTokenBehind` (RH2008) |
| `WidthWrapper.cs` | The summary of `Wrap` names the exception for nested queries with a wrapped `orderby` clause |
| `sdd/specs/README.md`, `shared/casing.md`, `analyzer/RH0001.md` | Only the `Code owners` rows: `CasingRenamedCodeUtilities`, `ConfigurationSpanUtilities` |

These are the 14 production diagnostics a build reported after the rewrite. None is left, and the formatter changes no file of `src` or `tests` after the splits.

### What I looked at in the diff

I read samples of wrapped operators, `? :`, `??`, patterns, collections, `for` headers, and the joined tuples. I found nothing that contradicts a requirement, so no formatter output was changed. The repository has no base list that the rewrite wraps. The lead may want to look at these outputs, which the requirements demand:

1. **An index broken at its operator, with the long part still behind it.** FMT-BREAK-089 breaks every operator chain, also one inside `[ ]`, and a line without another break point breaks there although it hardly gets shorter. In `src/Reihitsu.Core/DeclarationModifierUtilities.cs`:

   ```csharp
   tokens[tokens.Count
          - 1] = previousToken.WithTrailingTrivia(TrimTrailingWhitespace(previousToken.TrailingTrivia.AddRange(modifier.LeadingTrivia)).AddRange(modifier.TrailingTrivia));
   ```

   The rewrite wrote five such places in `src`; three remain after the splits. The requirements decide it: FMT-BREAK-083 says that a break point inside an index is one like any other. FMT-BREAK-090 excludes a comparison with a short literal because its break shortens nothing, and answer 1B names comparisons only. Treating `- 1` in an index alike would be an output question.
2. **Joined tuples become very long.** Answers 4.2 A and 4.4 A demand it. The longest are in the tests of RH8402, where `("reihitsu.json", CreateCopyrightConfiguration(…))` was on several lines and is now one line of well over 200 characters. In `src`, at least seven tuples were joined, for example in `FixtureRunner`, RH7103, and RH7109.
3. **A lambda's parameters break apart** when the line is still too long behind the break of its body: `Select((modifier,⏎modifierIndex) => …`. FMT-BREAK-083 demands it, and `main` does it too.

### Left to the test implementer

- `tests/Reihitsu.Analyzer.Test/Formatting/RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs(21,14)`: RH2111, 3030 lines, limit 3000. It is the only diagnostic of the whole build. It fails the Release build and the self-hosting row of RH2111.
- No test that compares lines or columns of repository files fails.

### Policy owners

- File selection of a run: `rg -n "IsInBuildOutputDirectory|IsGeneratedFile\(" src` finds `FileSelection` as the owner; `FormatCommandHandler` and `TriviaFreeCommand` ask it.
- Rename checks: `rg -n "CasingRenameSafetyUtilities\.|CasingRenamedCodeUtilities\." src` finds the two types and `CasingCodeFixProviderBase<T>` as their only caller.

### Production diff size

Whole run against `origin/main`: 368 files under `src`, 6438 insertions, 2097 deletions. The rewrite is 339 files, 3447 insertions, 1008 deletions of it. The splits, `sdd/specs` included: 20 files, 1030 insertions, 839 deletions, mostly moved code. New types, all internal: `CasingRenamedCodeUtilities`, `ConfigurationSpanUtilities`, `RH3002PositionUtilities`.

### Deleted special cases

_N/A._

### Tests run

Debug, on the code of 7f76f4f.

| Project | Result |
|---|---|
| Analyzer, without the cost tests | 17262 passed, 0 failed |
| Formatter, without the cost tests | 12763 passed, 0 failed |
| CLI | 703 passed, 0 failed, 1 skipped (Windows only) |
| Core | 1071 passed, 0 failed |
| Architecture | 367 passed, 0 failed |
| Playground | 179 passed, 0 failed |
| Tooling, without `TraceScriptDeepNestingTests` | 627 passed, 0 failed |
| Self-hosting, whole, formatter rows included | 7126 passed, 2 failed |

The two self-hosting failures: the row of RH2111 (the test type above), and `WorkingDocumentsDirectoryContainsNoFiles`, which fails as long as `sdd/work/` holds this run's files. Every formatter row passes.

Not run: the cost tests, `TraceScriptDeepNestingTests`, and any Release test run.

### Disputed tests or scope

_None._ The scope note: the three new types above, each forced by RH2111.

### Architecture findings

_None._

### Follow-up candidates

_None._ Item 1 of *What I looked at in the diff* is for the lead's decision.

### Processes

Two compiler servers that my tooling run left behind were stopped. No process of my runs is left.
