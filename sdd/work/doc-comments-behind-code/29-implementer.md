Role: implementer
Commit: uncommitted merge of ffdb18c (origin/main) into 57b5eff; `src` is the automatic merge, unchanged by me
Verdict: tests pass, as far as they can build; the analyzer and architecture tests cannot before the test conflicts are resolved

No code change was needed. Every difference to the run before the merge is explained by a requirement of main. The prompt carried no intended fix.

## Changes

_None._ The two sides change no line of the same place: `git diff origin/main -- src` holds exactly the run's changed lines, and `git diff HEAD -- src` exactly main's. `ReihitsuFormatter.cs` is the only file both sides change.

## Main's changes read against the run

| Main | Meets the run as follows |
|---|---|
| `ConstructDelimiterUtilities`, `ListElementInteriorUtilities`, `ListElementInteriorJoinRewriter` | Token positions only. The line-break phase runs on the settled tree, so its new check for a line break behind an array initializer's brace sees a kept documentation comment as an ordinary one |
| `CommentRegionAnalyzerBase`, `CommentPositionUtilities`, `FluentChainAnalysisHelper`, RH5049 | They judge the tokens around a comment. Which comments count is still decided in `CommentPositionAnalyzerBase` through `DocumentingCommentUtilities.IsOrdinaryComment` |
| `KeepsSemicolonBehindClosingBrace` (a semicolon that ends the formatted node) | Any comment in the gap counts. The run leaves the comments in front of a semicolon as parsed until the transforms have run, which the check reads the same way |
| `GetReportedTabs`, `IsCommentOrDisabledTextTrivia`, tab checks of the fixes | Documentation comments count as comments, documenting or not |
| `HasLinesAbove`, `KeptPartLayout`, `CopyLineIndentation`, casing fixes, RH7311 | Do not ask what a comment documents; the run changes none of their callers |

## Policy owners

- "Documents a declaration": `rg -n "GetDocumentingCommentsStart|GetFirstDocumentingIndex|GetDeclarationStartingWith|IsDocumentingComment\b" src -g '*.cs'`: declared only in `DocumentingCommentUtilities`; main adds no copy.
- Constructs and their delimiters: `rg -n "IsOwningConstruct|StandsBetweenDelimiters" src -g '*.cs'`: declared only in `ConstructDelimiterUtilities`; the run holds no list of its own.
- Reported tabs: `rg -n "GetReportedTabs" src -g '*.cs'`: declared only in `FormattingTextAnalysisUtilities`.

## Production diff size

- This merge: no change of mine.
- Run, `git diff --shortstat origin/main -- src`: 18 files changed, 1125 insertions(+), 567 deletions(-).

## Deleted special cases

_N/A._

## Tests run

- Release build of `src/Reihitsu.Cli` and `src/Reihitsu.Analyzer.CodeFixes`: no warning, no error.
- `--project formatter`, which has no conflict: the classes of `27-implementer.md` and those main changed, 217 names: 7751 passed.
- `--project core`: 1122 passed.
- `--project architecture`: does not build, because it compiles the analyzer tests with their conflict markers. To be run after the test implementer.

### Generated shapes of 27-implementer.md

Same harness and inputs on the merged formatter, each file in LF and CRLF, twice, with the tree check of every phase.

| Set | Files | Outputs that differ from before the merge | Findings of the harness |
|---|---|---|---|
| Using directives and commas | 6762 | 0 | none, as before |
| `18-implementer.md` | 15444, 1158 of them refused | 0 of 14286 | identical list: the 1158, the 27 `#pragma` files, and the 450 false matches of its comment check |

### New shapes for main's changes

These sets hardly touch what main changed, so I added 14175 files and a twin with ordinary comments for each: nine comment forms in every gap of switch expressions, initializers, patterns, `is`/`as`, lambdas, queries, chains, strings over several lines, and semicolons behind a brace, mostly inside lists, with the other gaps on one line or wrapped.

- **Before and after the merge:** 243 outputs differ, the same 243 for documentation comments as for the twins. `switch` behind its operand (189) and the brace of a property pattern on one line (27) are now joined: FMT-BREAK-015. The brace of an array initializer on one line (27) is joined: FMT-BREAK-046.
- **Against the twins:** 1542 pairs differ, the same 1542 as before the merge. 924 are a `/** a */` on a new line with code behind it, which gets a blank line above (`28-spec-author.md` found the same on main); the rest are comments that document the next declaration, and comments in front of `#region`.
- **Not stable:** 36, all of one shape, before the merge and on main too: see *Follow-up candidates*.

**Analyzers**, `scripts/apply-fix.sh --diagnostics-only` on 175 of the pairs, LF and CRLF: RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, RH5047, RH5048, RH5104, and RH6025 report the same positions for a documentation comment as for its twin. RH5104 leaves out a comment that documents the next declaration (SHARED-COMMENT-001). RH5049, on 525 pairs, reports the same 36 positions in both.

**Code fixes**, 235 files: RH5110, RH5404, RH5106, and RH5305 give the same output before and after the merge. Against the twins, RH5404 differs only by the comment's own characters and where the comment documents a declaration; RH5106 and RH5305 do not differ. RH5110 differs in two ways, both the same before the merge: a space behind `} /** a */` at the end of the formatted type stays, and two `///` lines behind the declaration's name stay together as one comment. RH5101, RH5102, RH5107, RH5109, and RH5303 had no fix to offer on these files, so they are not evidence. The tab files (RH5110, RH5601) behave like their twins.

My files and scripts are in `/tmp/impl29`.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

- **A `/** */` comment on the line of a `#region` needs two passes** (FMT-PIPE-004). Also on main at ffdb18c. The input compiles:

  ```csharp
  class C
  {
      int q; /** a */ #region a
      int r;
      #endregion
  }
  ```

  The first pass puts `/** a */` and `#region a` on lines of their own without a blank line between them; the second pass adds the blank line. The same happens with the comment at the start of the line. With `/* a */` the input does not compile. Damages no code; corpus not searched.
