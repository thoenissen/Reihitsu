Role: implementer
Commit: 44d9420, merged with 738d9ca; this file is part of the merge commit
Verdict: tests pass

The conflicts in `src/` are resolved and the merge is concluded. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes

Both conflicts were in the summary of a type. No code needed a change beyond what git merged.

| File | What changed | Requirement |
|---|---|---|
| `DocumentationCommentUtilities` | Summary: this branch's "which of them keep their text as written" together with main's inline elements and content span | FMT-DOC-003, FMT-DOC-017 |
| `DocumentationCommentFormattingPhase` | Summary: main's new line between adjacent elements together with this branch's statement that a comment that documents nothing keeps its text, on a line of its own as behind code | FMT-DOC-003, FMT-DOC-020 |

## Policy owners

Read in the code that merged without a conflict, against the other side:

- `rg "IsLeftAsWritten|IsDocumentationOfNothing|IsKeptBehindSource" src -g '*.cs'`: `DocumentationCommentUtilities.IsLeftAsWritten` is the one decision for the formatter phase, RH8301, RH8304, RH8305, and RH8307. `IsKeptBehindSource` is gone, and main's additions do not call it. The phase asks before it lays out anything, so main's layout, the new line between elements included, needs no condition of its own.
- `rg "IsInlineElement|GetContentSpan" src -g '*.cs'`: one definition each, used by the formatter and RH8307. In RH8307, inline elements and comments left as written are two separate exclusions.
- `rg "NormalizeDocumentationText" src -g '*.cs'`: private to the phase; the using-directive phase no longer calls it, so a comment that sorting moves is not laid out.
- The fixes of RH8305 and RH8307 (main: `DocumentOrderFixAllProvider`) run their analyzers, which carry this branch's exclusion.
- `sdd/formatter-architecture.md` agrees with the result and is unchanged. Its row for the phase names neither the new line between elements nor `IsLaidOutElement`; main left it so, and nothing in it is wrong.

## Production diff size

`git diff --cached --shortstat 738d9ca -- src`: 33 files changed, 787 insertions(+), 463 deletions(-). Against this branch before the merge: 6 files, 346 insertions(+), 259 deletions(-), all of it main's own change apart from the two summaries. No new type in this step.

## Deleted special cases

_N/A._

## Tests run

Release, complete projects, on the merged tree. The build had 0 warnings and 0 errors, and `scripts/format.sh --force` over the 22 C# files that differ from 44d9420 changed none.

| Project | Result |
|---|---|
| architecture | 368 passed |
| core | 1195 passed |
| cli | 703 passed, 1 skipped |
| formatter | 14526 passed |
| analyzer | 21232 passed |

One formatter fixture outside the repository, LF only, with adjacent and inline elements: in front of a sorted using directive, in front of a local function, behind a statement, and behind an attribute list, the text stays as written; in front of a method and behind a field in front of another field, it is laid out. A second run changes nothing.

Not run: the separate `selfhosting` project.

## Disputed tests or scope

_None._ No test was changed.

## Architecture findings

_None._

## Follow-up candidates

_None._
