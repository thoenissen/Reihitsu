Role: implementer
Commit: 4e9c31a
Verdict: tests pass

No intended fix, cause, or hoped-for verdict was in the prompt. On the unchanged code the handed-over tests failed as 04-test-implementer.md says (207 of 373). No test was changed.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Analyzer/Core/BracketedListLayoutUtilities.cs` (new) | The one check of a list in square brackets, for both rules: brackets, elements, commas | RH5305-001, -002, RH5306-001, -002 |
| `Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | `StartsLineInColumn`: a token starts its line in a column, with the comment cases of the two shared requirements | SHARED-COMMENT-011, SHARED-COMMENT-012 |
| `RH5305…Analyzer`, `RH5306…Analyzer` | Call the check; the exemptions of RH5306 (`CanSafelyFormat`) and the comment exemption of RH5305 are gone | RH5305-001 to -003, RH5306-001 to -003 |
| `RH5207…Analyzer` | Its private copy of the same condition calls `StartsLineInColumn`; no output changes | SHARED-COMMENT-011, SHARED-COMMENT-012 |
| `Reihitsu.Analyzer/Base/CommentPositionAnalyzerBase.cs` | `IsReportedComment`: the condition the analysis had inline, now also readable for the fixes | SHARED-FIX-019 |
| `Reihitsu.Analyzer.CodeFixes/Core/MisplacedCommentUtilities.cs` (new) | The list of the comment-placement rules, and the question whether one of them reports a comment in front of a token | SHARED-FIX-019 |
| `RH5305…CodeFixProvider`, `RH5306…CodeFixProvider` | One more condition for offering the fix | SHARED-FIX-019, RH5305-004, RH5306-004 |
| `sdd/specs/shared/code-fixes.md`, `sdd/specs/README.md` | `MisplacedCommentUtilities` as a code owner | - |

## Policy owners

- Where a line starts (`rg "GetLineStartColumn|IsBehindMultiLineCommentTail|IsFirstOnLine" src -g '*.cs'`): `SyntaxTokenPositionUtilities` and `CommentPositionUtilities`, both reused. RH5207 held the same three conditions privately and now calls the shared method. RH5201 and RH5206 combine them differently and are unchanged.
- Whether a rule forbids a comment at a place (`rg "IsMisplaced\(|IsReportedComment" src -g '*.cs'`): each rule on `CommentPositionAnalyzerBase`. The fixes call that verdict; no place or token kind is repeated.

## Completeness test for the test implementer

`MisplacedCommentUtilities.CommentPositionRules` (internal, in `Reihitsu.Analyzer.CodeFixes.Core`) is an explicit list of 16 rules. The test has to check that the types in it are exactly the non-abstract classes of the `Reihitsu.Analyzer` assembly that derive from `CommentPositionAnalyzerBase`, directly or through `CommentRegionAnalyzerBase`, each once, and to name the missing type when it fails. SHARED-FIX-019 is the requirement. `Reihitsu.Analyzer.Test` can read the internal member already.

RH5048 is left out of the list on purpose. It does not derive from the base class and reports only comments in front of the first link of a chain, never in front of `[`.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 9 files changed, 141 insertions(+), 87 deletions(-). New types: `BracketedListLayoutUtilities` (41 lines), `MisplacedCommentUtilities` (60 lines, 16 of them the list).

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter` on `RH5305`, `RH5306`, `RH5207`, and the `Formatting` tests of RH503x and RH504x: 1110 passed, 0 failed
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~WrappedListAnalysis|FullyQualifiedName~CommentPositionAnalyzerBaseCost"`: 14 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed

Not run: the two rules over `src/` and `tests/` of this repository. The spec author measured RH5305 with the comma check on `src/` (0 diagnostics); RH5306 and `tests/` were not measured with it.

## Disputed tests or scope

- RH5207 was changed although no handover names it: three lines became one, instead of a second copy of its condition. Its tests pass.
- `BracketedListLayoutUtilities` is named as a code owner in no spec: a type may be the owner of at most one spec, and it serves RH5305 and RH5306 alike.

## Architecture findings

_None._ Decision 4 of `00-lead.md` settles the one the skeptic reported.

## Follow-up candidates

_None._
