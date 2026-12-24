Role: implementer
Commit: 811873a (the production change; its child carries this handover)
Verdict: tests pass

All 21 red tests of `26-test-implementer.md` pass, and no test I ran is red. No test was changed. The prompt carried no intended fix. I did not take over the suggestion for finding 2, because FMT-USING-007 keeps the ending the using phase carries.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `EndOfLineWhitespace.cs` | Findings 1 and 2: every whitespace trivia at the end of the trailing trivia goes, also when a line break already stands in front of it | FMT-CLEAN-001, FMT-CLEAN-010 |
| `CleanupPhase.cs` | Finding 1, a further member: a run of several whitespace trivia in front of a line break in one trivia list goes as a whole (`B , ` with a space behind the comma, then a line break) | FMT-CLEAN-001 |
| `KeptDocumentationComments.cs` | Finding 4: one walk with `TokenRewriter`, neighbours through `SyntaxTokenNavigationUtilities`. Finding 3: `RestoreComments` parses adjacent `///` lines as one comment, also across the two tokens in `Restore` | FC-046, FMT-PIPE-021 |
| `UsingLeadingTriviaBuilder.cs` | Finding 3: `InsertDocumentationLines` restores the whole lead at once, so the joined `///` run is parsed | FMT-PIPE-021, FMT-USING-006 |
| `UsingDirectiveOrderingRewriter.cs` | Finding 5: branch removed. `SeparateDocumentationComments`: see *Same mechanisms* | FMT-PIPE-021, FMT-USING-008 |
| `UsingTrailingTriviaBuilder.cs` | `RequiresSeparatingLineBreak` also holds for a successor whose first comment got its own line from the rebuild | FMT-USING-006, FMT-CLEAN-010 |

No repair of findings 1 and 2 asks for a documentation comment: the members with an ordinary comment or none are covered by the same lines.

## Finding 5

The branch could still be reached, but not for the reason its comment gave. The input is `using B; using C; /** c */` above `using A;` in front of a type: `C` becomes the last directive, its comment gets a line of its own, and `B` and `C` were neighbours in the source, so `B` got no line break of its own. The branch then wrote the missing one, behind the space `B` carried.

`RequiresSeparatingLineBreak` now decides this case like every other: `B` gets its line break in place of the space. A lead that starts with a line break therefore always has a finished line in front of it, and the branch cannot be reached. It is removed; the output of the input is the same.

## Same mechanisms

**Whitespace in front of a line break**
- Repaired: the case under *Finding 5*. By reading, the code fixes, which run no cleanup phase, kept the space behind `using B;` there. RH7203 and RH7201 do not report that exact input; on the variant `using System.Linq; using System.Text;   /** c */` above `using System;` the fix output holds no trailing whitespace. I did not run the fixes on 7252c77.

**Documentation trivia put together**
- Repaired, introduced by the run: sorting can bring `/// s` behind one directive directly above `/// v`, which leads the next one. The using phase returned two comments where the text parses as one. The same holds for a `///` comment behind the token in front of the block (an extern alias) and for one that leads the token behind it (a namespace or an attribute list).
- Joining the two is wrong here: `/// v` would leave its directive, and the final output would lose its blank line. The using phase now writes that blank line itself. Whole-document output is as on 7252c77, because the blank-line phase wrote the line before. The code fixes now write it too. See *Disputed tests or scope*.
- Repaired through `RestoreComments`: a blank line removed between `{ /// x` and `/// y` joins the two in the tree as in the text.

**Work per comment over the whole tree**
- `KeptDocumentationComments` holds none any more. The rest is on `main`; see *Follow-up candidates*.

## Time

`Reihitsu.Cli`, Release, start-up included, one run each; "before" is 7252c77. The outputs are byte-identical.

| 8,000 lines | Before | After |
|---|---|---|
| `a++; /// x` | 71.2 s | 5.3 s |
| `a++; /** x */` | 94.9 s | 5.4 s |
| `a++; // xx` | 2.8 s | 3.5 s (2.5 s in an earlier run) |

16,000 lines `a++; /// x` take 10.5 s.

## Policy owners

- Whitespace at the end of a line: `rg -n "StripBeforeFollowingLineBreak" src`: `EndOfLineWhitespace`, called by `CleanupPhase` only. It reuses `TriviaListUtilities.RemoveTrailingWhitespace`.
- Line break between two directives: `rg -n "RequiresSeparatingLineBreak\(" src`: one owner, `UsingTrailingTriviaBuilder`.
- Settled comments back to documentation: `rg -n "RestoreComments\(" src`: one owner, `KeptDocumentationComments`.

## Production diff size

- This round, `src`: 6 files changed, 158 insertions(+), 57 deletions(-). No new type and no new public member.
- Run: 18 files changed, 1125 insertions(+), 567 deletions(-).

## Deleted special cases

_N/A._

## Tests run

Release, on the committed code; the Release build has no warning, and `scripts/format.sh` changes none of the six files.

- `--project formatter`, 210 classes on comments, documentation, using directives, trailing commas, cleanup, whitespace, blank lines, and spacing: 7550 passed.
- `--project analyzer`, RH5020, RH5409 to RH5411, RH6025, RH7201 to RH7207, RH8301 to RH8307: 1172 passed.
- `--project cost`, `DocumentationCommentsBehindStatementsGrowLinearly`, on its own: 2 passed in 28 s.
- `--project selfhosting`, the rows of the `src` files the run changes, RH2008, and RH2111: 194 passed.
- `--project architecture`: 367 passed.

### Generated shapes

22206 files: the 15444 of `18-implementer.md` and 6762 new ones. The new ones combine eight comments behind a directive, eight leads (six with `///`), and sixteen followers (a type, a namespace, or an attribute list, on the last directive's line or below it), and fifteen comma-separated lists with eight texts in front of the comma, up to three spacings, and eleven texts behind it. Each went through `FormatterPass.Format`, which checks the tree of every phase (FMT-PIPE-021), in LF and CRLF, twice.

| | 7252c77 | Now |
|---|---|---|
| New files not stable, with trailing whitespace | 430 | 0 |
| New files with a phase tree that does not parse back | 603 | 0 |
| Old files refused as unsupported | 1158 | 1158 |
| Old files not stable | 27 | the same 27 |

- The 27 hold a `#pragma` or a `///` comment inside an interpolation and do not compile; the formatter's entry points leave such files as they are.
- No comment is lost. My check matched 450 old files, all because it read `/** a *//// b` or `/** a */// b` wrongly.
- Compiler: all 6762 new outputs compile. Of the 14286 old outputs, 87 do not: the inputs with a comment that ends an interpolation or a directive behind a comment on its line, as in `18-implementer.md`.
- Against 7252c77: the 14286 old outputs are identical. Of the new ones, 430 differ, by whitespace at the end of a line only. The 603 files of the second row were compared through the CLI and are identical.
- The element split over a lead and a trailing comment, checked on its own, is now laid out in the first pass.

The fixtures and scripts are in `/tmp/tmp.dHllldx3a9`.

## Disputed tests or scope

- **Spec gap, for the spec author:** FMT-USING-010 says the using phase places no blank line above a leading comment where the source has none. Where that comment and the one behind the token in front are both `///`, FMT-PIPE-021 and FMT-USING-008 cannot hold without one. I followed those two. The requirement needs this exception, and FMT-USING-007 the one for the line behind the block. Whole-document output does not change; the output of the RH7201 to RH7207 fixes gains the blank line.
- **No test covers** three of my changes: that blank line (between two directives, behind an extern alias, in front of a namespace), the space and line break behind a removed comma, and the input under *Finding 5* with a space behind `using B;`.
- **Adjacent-fix candidate, one line:** `/// <summary>h` above the first directive and `/// q</summary>` above the one that takes its place form one comment in the text and two in the tree, and the second pass lays the element out. `CreateLeadingTrivia` puts the header and the lead together. The same line is on `main`, so I left it.

## Architecture findings

_None._

## Follow-up candidates

- **Time for documentation behind many declarations.** `MoveDocumentationToItsOwnLine` and `NormalizeDocumentationText` replace all comments with one `ReplaceTokens` and one `ReplaceTrivia` call. 8,000 fields `int _a; /// <summary>x</summary>` take 9.3 s and 16,000 take 30.8 s, the same as before this round; both calls are on `main`. Which of the two costs the time is not measured. Damages no code; corpus not searched.
