Role: test implementer
Commit: 5ad9259
Verdict: tests written

No intended fix, suspected cause, or hoped-for verdict was in the prompt; the tests come from the issue's "Done when" alone.

## Tests

All in `tests/Reihitsu.Tooling.Test/Unit/TextOnlyProofPathClassTests.cs` (`[DoNotParallelize]`). Each runs the real proof, `dotnet run scripts/proof/verify-text-only.cs -- --repository <fixture> --base <base> --head HEAD`, over a temporary git repository whose head commit modifies the named paths (new helper `tests/Reihitsu.Tooling.Test/Helpers/TextOnlyProofFixture.cs`; git runs with an empty global and no system configuration so machine signing settings stay out). No requirement covers the tool, so no test carries a `[Requirement]` tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NonMarkdownFileUnderClaudeCarriesBehavior(".claude/settings.json")` | issue goal: non-Markdown under `.claude/**` carries behavior | `TextOnlyProofFixture` | fail (reported `text-only … non-compiled text file`, PASS, exit 0) |
| `NonMarkdownFileUnderClaudeCarriesBehavior(".claude/launch.json")` | same | same | fail, same way |
| `NonMarkdownFileUnderClaudeCarriesBehavior(".claude/hooks/session-start.sh")` | same, nested non-JSON file | same | fail, same way |
| `NonMarkdownFileUnderClaudeFailsADiffWithMarkdownNextToIt` | same, both classes in one diff: `1 of 2` behavioral | same | fail, same way |
| `MarkdownUnderClaudeAndFilesUnderOtherNonCompiledPathsAreText(".claude/agents/sample.md")` | issue goal: Markdown under `.claude/**` stays text | same | pass |
| `…(".claude/commands/sample.md")` | same | same | pass |
| `…(".claude/README.MD")` | same, upper-case extension | same | pass |
| `…(".github/ISSUE_TEMPLATE/config.yml")` | other side of the moved condition: remaining non-compiled prefixes keep non-Markdown as text | same | pass |
| `…("documentation/assets/sample.json")` | same | same | pass |
| `…("plans/sample.txt")` | same | same | pass |

The behavioral tests assert the `BEHAVIORAL <path>  —  ` line prefix, exit code 1, and the FAIL verdict, but not the detail text, so the implementer may word the reason. The text tests pin the existing detail `non-compiled text file`.

The red tests fail for the issue's own reason: the proof prints `text-only  .claude/settings.json  —  non-compiled text file` and `TEXT-ONLY PROOF: PASS`, exit 0.

## Scenarios (bug fix)

_Not a bug-fix run._

## Not covered, and why

- File status (added, deleted) of a non-C# file: `Proof.Verify` returns for any non-C# path before it looks at `changedFile.Status` (`scripts/proof/verify-text-only.cs`, the `isCSharp == false` branch calls only `IsNonCompiledPath(changedFile.Path)`), so modified files cover it. A rename is refused before that branch for every path and is not reached by the change.
- `--head worktree`: it changes only how C# blobs are read, after the non-C# branch has returned.
- Backslash paths and prefix case: `IsNonCompiledPath` normalizes `\` and compares case-insensitively for every prefix alike; the change does not touch this, and git reports forward-slash paths.
- `scripts/**` and `.github/workflows/**` behavioral classes: unchanged and not reached.
- `scripts/README.md` paragraph: documentation, no test; the implementer writes it (lead decision 1).
- Line endings: no layout is involved; the proof's verdict for non-C# files does not read content.
- Failure catalog: the analyzer, code-fix, and formatter classes cannot reach a standalone tooling script; none apply.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TextOnlyProofPathClassTests"
```

Observed at 5ad9259: 4 failed, 6 passed. `scripts/test.sh --project architecture` passes with the new files (302 passed).

## Follow-up candidates

_None._
