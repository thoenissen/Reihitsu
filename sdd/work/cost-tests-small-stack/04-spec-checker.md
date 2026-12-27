Role: spec checker
Commit: 9aa4aed7fd9541add44ec16889e293164ca749bd
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | issue goal: the summary states what holds | `tests/Reihitsu.Analyzer.Test/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests.cs`, summary of `FixBaseDepth` | "the large input needs more stack than a test thread has on every platform" reads as: on each platform the test thread is too small. That does not hold: at 8192 KB (Linux default) the large input fit the test thread (the unchanged test passed there). What holds is that not every platform's test thread has enough, for example "more stack than a test thread is sure to have on every platform". | test implementer |

## Checked
1. Change doc: ok; no intended behavior changes, none added.
2. Specs match the diff: ok; test code only, no spec names the changed helpers or tests as behavior.
3. IDs: ok; none added or changed.
4. Code owners: ok; no spec header touched, no production type changed. Not run (no `dotnet` in this role's pass).
5. User documentation: ok; no rule page is affected.
6. Open questions: ok; no output question; the one follow-up candidate is in `00-lead.md`.
7. Requirements covered: ok; `sdd/specs/` is untouched, so the architecture run is not required.
8. Requirement tags: ok; the diff adds and retags no test.
9. Nothing left behind: ok; only `sdd/work/cost-tests-small-stack/`.

Other written claims compared with the code: `LargeStackThread`, `DeepSourceParser`, `Measure`, `GetChangedTextAsync`, and `FixRepetitions` summaries match; "No step behind that parses a document again" matches the fix and Fix All paths as read; the note in `squad/deferred/analyzer-cost-test-setup-copies.md` about `DeepSourceParser` still holds.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.
