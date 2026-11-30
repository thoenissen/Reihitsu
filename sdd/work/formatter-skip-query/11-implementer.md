Role: implementer
Commit: b9dd9a354a7cd5295ceff85421c7d7e3072e4b14 (production); this handover is in the commit after it
Verdict: tests pass

Repair round 1, finding #1 of `10-auditor.md`, as decision 11 states for the production code. The prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing was ignored. The auditor's suggested change was re-derived from decision 11 and the three switches and matches it. The test that pins the members of `DocumentSkipReason` is the test implementer's, and I did not write it.

## thoenissen/Reihitsu#1816

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Cli/FormatCommandHandler.cs` | `GetSkipResult` lists `None` (returns `null`, so the file is formatted) and throws `UnreachableException`, naming the value, in `default`. Summary updated (FC-031) | CLI-007, CLI-008, CLI-021 |
| `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` | `GetInvalidTraceExitCode` does the same: it lists `None` and throws in `default`. Summary updated | — (trace has no spec) |
| `src/Reihitsu.Playground/PlaygroundFormatter.cs` | `Format` now lists `None` and `Generated` explicitly as the formatting path (generated input goes through `FormatSyntaxTree`, which returns it unchanged), and throws in `default`. The formatting code moved into that case. The formatter added braces to every section for consistency. Summary updated | PLAY-006, PLAY-009 |

Output is unchanged for every existing reason. Each switch now names all four members, so the `default` is reached only by a value added later.

How a later reason surfaces:
- **Trace and Playground:** the exception escapes.
- **CLI:** the throw lands in `ProcessFileAsync`'s general `catch (Exception)`, so the file is reported as an error, not as unchanged.

In every caller, the first test that reaches the new reason fails.

`UnreachableException` was chosen because the value is the result of a query, not an argument. The repository's only other switch default that throws (`UsingDirectiveOrderingUtilities`) uses `ArgumentOutOfRangeException` for an argument. Both projects target net11.0.

### Policy owners

`rg -n "DocumentSkipReason" src --glob '*.cs'`:
- **Owner:** `ReihitsuFormatterHelpers.GetDocumentSkipReason`, unchanged.
- **Callers that compare against `None`:** `FormatDocumentAsync` and `FormatSyntaxTree`. They need no listing, because any value other than `None` skips the document.
- **Callers that map each reason:** the three switches above. Each one now lists every member.

There is no other switch on the enum.

### Production diff size

- Whole branch: `git diff --shortstat origin/main...HEAD -- src` gives 8 files changed, 203 insertions(+), 105 deletions(-).
- Delta of this round: 3 files, +48/−16.
- New types: none. New public members: none.

### Deleted special cases

_N/A._

### Tests run

- `scripts/format.sh` on the three files: `Formatted 1 of 3 file(s).`, which was the Playground switch-section braces.
- `scripts/build.sh --configuration Debug`: `Build succeeded.` `0 Warning(s)`.
- `scripts/test.sh --configuration Debug --project playground`: `Passed! - Failed: 0, Passed: 113`
- `scripts/test.sh --configuration Debug --project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1`. The skip is the Windows-only test.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281`
- Not run: the formatter project. No formatter file changed in this round.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1723

No change in this round. The audit verdict for this issue was pass.
