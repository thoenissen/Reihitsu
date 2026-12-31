Role: implementer
Commit: e732796b
Verdict: tests pass

Answer 21 and decisions 30 and 31. The prompt carried no intended fix beyond the specs and decisions it names.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.SkippedText.cs` (new part of the existing type) | `FindSkippedText`: the first skipped text among the trivia of the input's tokens, without the inside of directives and documentation comments | FMT-UNSUP-027 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | The reason `text the parser skips`; the shape is a candidate behind FMT-UNSUP-026 and in front of FMT-UNSUP-023, and both comments about the order name it | FMT-UNSUP-001, FMT-UNSUP-027 |
| `src/Reihitsu.Core/UsingDirectiveOrderingSafety.cs` | Skipped text decides instead of a directive in trailing trivia; in leading trivia too, other than that of the block's first token. A directive without preprocessor directives is now also read when it holds skipped text | SHARED-USING-009 |
| `src/Reihitsu.Core/GapSeparationPoints.cs` and its callers | The refusal is gone (below). `HoldsSkippedText` stays for the rules, with a new summary | SHARED-HEADER-006 |

`FindSkippedText` is in a file of its own, as the shapes of FMT-UNSUP-023 to -026 are, because the main file otherwise exceeds the limit of RH2111 by three lines.

**Code owners and index:** unchanged. The precheck gains no type, and `PrecheckPhase` is already the owner of FMT-UNSUP in both places.

## Policy owners

- `rg "SkippedTokensTrivia|HoldsSkippedText|ContainsSkippedText" src -g '*.cs'`: in the formatter, only `PrecheckPhase.FindSkippedText`. In Core, `UsingDirectiveOrderingSafety` and `GapSeparationPoints.HoldsSkippedText`, whose only caller is `HeaderElementGapUtilities`. The others are the entries of *Checked and kept*, and they are unchanged.
- `rg "CanSafelyReorder" src -g '*.cs'`: one owner; the using phase, RH7207, and `UsingDirectiveCodeFixUtilities` ask it.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 22 files changed, 1262 insertions(+), 391 deletions(-). This step: 10 files changed, 95 insertions(+), 98 deletions(-). No new type.

## Deleted special cases

- **The refusal of the separation points:** the field `_holdsSkippedText`, the check in `FindMissingBlankLines`, and the sentences about it in `GapSeparationPoints` and `BlankLineMemberSpacingRewriter`. The constructor and the two methods of `BlankLineEditor` took the previous token or its trivia only for this check, and take again whether that token ends its line.
- **The refusal of the blank line above a comment:** the check, `StartsMemberHeaderElementOrSwitchSection`, and the sentence in the remarks of `BlankLineTriviaBoundaryRewriter`.
- **The exception in SHARED-DIAG-010 and the examples of FMT-USING-004:** spec only; no code belonged to them.

As on `main` again: `BlankLineTriviaBoundaryRewriter.cs`, `BlankLineBreakSpacingRewriter.cs`, and `UsingDirectiveOrderingRewriter.cs`. In the formatter and Core, apart from the precheck, `UsingDirectiveOrderingSafety`, and `HoldsSkippedText`, the code is that of the state before the first refusal was added (`git diff b5d7c01d~1`). No further special case was found.

## Tests run

Debug. The failing state was taken from `43-test-implementer.md` and not run again before the change.

- `--project formatter`, filter `~SkippedText|~BlankLine|~UsingDirective|~HeaderElementLineStart|~Precheck`: 6260 passed.
- `--project analyzer`, filter `~RH720|~SkippedText|~Formatting.RH505|~RH5020|~RH8303|~RH3202`: 2122 passed.
- `--project core`, filter `~UsingDirectiveOrderingSafety`: 79 passed.
- `--project cli`, filter `~SkippedText|~Unsupported`: 112 passed.
- `--project architecture`: 375 passed.

The Debug build shows no warning.

**Comparison with `main`** (`368f1a38`), a disposable program outside the repository, deleted afterwards: 60 seconds of random headers without a syntax error, LF and CRLF, both documentation modes, a file and both namespace forms, 43,738 files.

- 2,152 files with skipped text: all are refused and returned unchanged. Where the reason is this shape's, the location is the span of the first skipped token.
- 41,586 files without it: the reasons of refused files are those of `main` (1,239 files). 23,809 outputs differ from `main`, each only by added blank lines, and each file holds an extern alias directive or a file attribute list. The check did not look at where in the file the blank lines stand.
- Second pass: no file needs one here that needs none on `main`. Seven need one on both; they were not read.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
