Role: implementer
Commit: 46cabdd92b3b648cc1032aeeecffad9fc620ca5c
Verdict: tests pass

Intake note: the prompt carried the auditor's suggested change and named it a suggestion; the change below is derived from finding #1's failing members, not copied from it. No other intended fix or hoped-for verdict was carried.

Text cleanup after audit 05 (lead decision 4): finding #1 and the hint on example 2's *Before*. Example 1's option A is kept (decision 3); the spec `Example:` follow-up candidate is the lead's.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/asking-the-maintainer.md` | *Surfaces that are not code*, lead-in: only the parts that are not code change shape; code the case starts from or ends in (a file's content, code pasted into the Playground, a file the CLI writes) stays in a `csharp` block as items 2-4 give it. | Audit 05 finding #1 |
| `sdd/asking-the-maintainer.md` | *Input* bullet: when the outcome depends on the code the command or action works on, that code follows in a `csharp` block (members a, b, c). | Audit 05 finding #1 |
| `sdd/asking-the-maintainer.md` | *Before*/*After* bullet: code the user gets back (a formatted file) is a `csharp` block (member d); marks or highlighting on code are that code with the marked span named, as item 4 shows a diagnostic (member b); "Text the user sees verbatim" became "Other text …". | Audit 05 finding #1 |
| `sdd/asking-the-maintainer.md` | Example 2, *Before* cell: "a second press starts a second format" became "a press during the run formats again once the run ends", matching the synchronous `FormatInput`. | Audit 05 hint 1 |

The pointers (`spec-author.md`, `skeptic.md`, `sdd/README.md`, `change.md`, `follow-up-issue.md`) summarize the owner as "C# for code, *Surfaces that are not code* otherwise" and stay true; they are unchanged.

## Policy owners
Shape of an output question: one owner, `sdd/asking-the-maintainer.md` *Output questions* and *Surfaces that are not code*; the pointer list is the one audit 05 recorded under *Policy ownership* (`rg "as C#\|in C#\|csharp"` over `squad`, `sdd/*.md`, `sdd/templates`). Only the owner changed.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. No new type. Delta of this round: one Markdown file.

## Deleted special cases
_N/A._

## Tests run
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 295, Skipped: 0, Total: 295`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
