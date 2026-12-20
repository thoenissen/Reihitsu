Role: test implementer
Commit: 76c69bd
Verdict: tests written

Repair round 1, from `00-lead.md` decisions 4, 6, and 7 and `06-auditor.md`. No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Tests

All in `tests/Reihitsu.Tooling.Test/Unit/TextOnlyProofPathClassTests.cs`, each running the real proof over a fixture repository (`TextOnlyProofFixture`). No requirement covers the tool, so no `[Requirement]` tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FileUnderClaudeOrOutsideTheNonCompiledPathsCarriesBehavior(".claude/settings.json")`, `(".claude/launch.json")`, `(".claude/hooks/session-start.sh")` | decision 4: every file under `.claude/**` is behavioral | `TextOnlyProofFixture` | pass (unchanged rows) |
| `…(".claude/agents/sample.md")`, `(".claude/agents/README.md")`, `(".claude/commands/sample.md")`, `(".claude/README.MD")` | decision 4, Markdown included (audit finding 1, FC-001/FC-016); upper-case extension | same | fail: `text-only … non-compiled text file`, PASS, exit 0 |
| `…("plans/sample.txt")` | decision 6: `plans/` is no text prefix (row flipped) | same | fail, same way |
| `MarkdownOutsideClaudeAndFilesUnderNonCompiledPathsAreText("scripts/sample.md")` | FC-003, other side of the Markdown check: Markdown under another behavioral prefix stays text | same | pass |
| `…("plans/sample.md")` | Markdown under the removed prefix stays text | same | pass |
| `…(".github/ISSUE_TEMPLATE/config.yml")`, `…("documentation/assets/sample.json")` | remaining text prefixes keep non-Markdown as text | same | pass |
| `MarkdownUnderClaudeFailsADiffWithMarkdownOutsideItNextToIt` | mixed diff (replaces `NonMarkdownFileUnderClaudeFailsADiffWithMarkdownNextToIt`): `documentation/sample.md` text, `.claude/agents/sample.md` behavioral, `1 of 2` | same | fail, both reported text, PASS |

Removed: the earlier text rows `.claude/agents/sample.md`, `.claude/commands/sample.md`, `.claude/README.MD`, `plans/sample.txt` (moved to the behavioral test, decision 4 and 6). The behavioral assertions still pin only the `BEHAVIORAL <path>  —  ` prefix, so the implementer may word the reason (`.claude` and `plans/` may report different details).

Decision 7: `RepositoryScriptRunner` gained `RunProcessAsync(executable, arguments, workingDirectory, environment, cancellationToken)`, the process-launch code; its Bash `RunAsync` now delegates to it, and `TextOnlyProofFixture` lost its private `RunAsync` copy and calls `RunProcessAsync` for git and `dotnet`. The seven existing callers of `RunAsync` are unchanged and pass.

## Scenarios (bug fix)

_Not a bug-fix run._

## Not covered, and why

- A near-miss prefix such as `.claude-notes/x.md`: `IsNonCompiledPath` matches prefixes with their trailing `/` for every array alike; the change adds no new matching form.
- `.github/workflows/*.md`: the same Markdown branch as `scripts/sample.md`, one shared check.
- File status, `--head worktree`, backslash paths, line endings, the failure catalog: as in `01-test-implementer.md`; the repair changes none of those reaches.
- `scripts/README.md` (audit finding 2, decision 5): documentation, the implementer's.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TextOnlyProofPathClassTests"
```

Observed at 76c69bd: tooling 6 failed (the rows above marked fail, each `text-only … non-compiled text file` and `TEXT-ONLY PROOF: PASS`), 411 passed; architecture 302 passed.

## Follow-up candidates

_None._
