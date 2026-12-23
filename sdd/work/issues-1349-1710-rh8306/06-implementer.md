Role: implementer
Commit: 9ae1446
Verdict: tests pass

The one production file is `src/Reihitsu.Analyzer/Rules/Documentation/RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.cs` ("the analyzer" below). The prompt carried no intended fix or cause.

## thoenissen/Reihitsu#1349

### Changes

| File | What changed | Requirement |
|---|---|---|
| the analyzer | The action also runs for indexer declarations and reads the type from the symbol of the property or indexer | RH8306-001 to RH8306-004 |
| the analyzer | The documentation comments of the class, the verb list, `IsSentence`, and the action name indexers; the class comment quotes the new title | RH8306-001, FC-031 |

### Policy owners

- The top-level `<summary>` elements: `rg -l DirectDocumentationSyntaxChecker src -g '*.cs'` — `DirectDocumentationSyntaxChecker` owns them, and the analyzer uses it for indexers as well.
- What reads as a sentence: `rg -ln '"Gets"|SentenceTerminator' src -g '*.cs'` — the analyzer only.
- Whether a type is `bool` or `bool?`: `rg -n 'bool Is\w*Bool\w*\(' src -g '*.cs'` — `IsBooleanType` in the analyzer and `IsBooleanOrNullableBoolean` in `CognitiveComplexityWalker`, both private and both older than this run (see *Follow-up candidates*).

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

- Cleanup, not a defect: the two private `bool`/`bool?` checks named under *Policy owners* state the same test. The change edits neither. Behavior is the same for every non-null type, so no user code is affected. No entry in `squad/deferred/` names them.

## thoenissen/Reihitsu#1710

### Changes

| File | What changed | Requirement |
|---|---|---|
| the analyzer | The branch for partial properties, which chose one part and reported its first summary, is gone; each declaration reports every summary of its own that reads as a sentence. `GetSentenceSummaries`, left with one caller, is merged into the action | RH8306-001, RH8306-004, SHARED-DIAG-004 |

### Policy owners

- The one reported part of a partial member (SHARED-DIAG-012): `rg -n 'GetReportedPart\(' src -g '*.cs'` — `PartialMemberUtilities` owns it. The analyzer no longer calls it; RH2002 and the two region base classes still do, so nothing in it became unused.
- Generated parts (SHARED-DIAG-001): the compiler's analyzer driver skips them; the analyzer has no check of its own.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 20 insertions(+), 52 deletions(-). This includes the spec author's resource texts and README row; the analyzer alone is 17 insertions and 49 deletions. No new type.

### Deleted special cases

_N/A._

### Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8306Property"`: before the change 36 failed, 45 passed, as handed over; after it 81 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed, 0 failed.
- `scripts/format.sh` on the analyzer: nothing to change, no build warning.
