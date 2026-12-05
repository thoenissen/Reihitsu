Role: implementer
Commit: 187848e
Verdict: #955: tests pass; #1639: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Both joins extend the line-break phase's existing owners and reuse the shared join helpers; no new type, no new public member.

## thoenissen/Reihitsu#955

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationBraceLineBreakRewriter.cs` | New private static `JoinInitializerKeywordToColonLine`: when a SHARED-BLANK-008 line break (`SyntaxTriviaUtilities.AreSeparatedByEndOfLine`) separates the initializer's `:` from `this`/`base`, the keyword is joined through the shared `LineBreakTriviaUtilities.CollapseTokenToSameLine`, which refuses a gap holding a comment, a directive, or disabled text and removes the blank lines with the line break. `NormalizeConstructor` runs it before the existing FMT-BREAK-010 step (`EnsureConstructorInitializerOnNewLine`), which still moves the colon to its own line. Class and method summaries updated (FC-031). | FMT-BREAK-055, FMT-BREAK-010 |

### Policy owners
- `rg -n "ThisOrBaseKeyword" src`: only the new join. The colon's line start (FMT-BREAK-010) has one owner, `EnsureConstructorInitializerOnNewLine`, in the same rewriter; the indentation of a kept keyword stays with `ConstructorInitializerContributor` (unchanged).
- Join mechanics: `LineBreakTriviaUtilities.CollapseTokenToSameLine` (the same helper the base-list colon join of FMT-BREAK-042 uses through `CollapseFirstElementToSameLine`); unjoinable-trivia guard `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` inside it. No private copy written.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. All 23 #955 tests pass (19 in `ConstructorInitializerColonJoinTests`, 4 in the analyzer project).

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1639

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs` | `JoinUnstructuredWraps` adds the gap `where` → type parameter to the gaps it joins through the shared `LineBreakTriviaUtilities.JoinGaps`, under the same filter as the other gaps (separated by a SHARED-BLANK-008 line break, no comment/directive/disabled text in it). `IsWrapped` is unchanged, so a type parameter kept below `where` does not wrap the clause. Class remarks and the summaries of `JoinUnstructuredWraps` and `IsWrapped` updated (FC-031). | FMT-BREAK-037 |

### Policy owners
- `rg -n "WhereKeyword" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/Core`: `GenericConstraintLineBreakRewriter` (the join and FMT-BREAK-023's line start of the clause) and `JoinedGapUtilities` line 269, which is the query `where` clause (FMT-BREAK-048/FMT-UNSUP-017), a different construct. No second owner of the constraint-clause gap.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. 25 of the 26 #1639 formatter tests pass, and all analyzer tests pass; the one failure is disputed below.

### Disputed tests or scope
- **Test** `ConstraintClauseWhereJoinTests.VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ConstraintClauseWhereJoinTests.cs`). It asserts `where @V : IDisposable` for input `where⏎ @V : IDisposable`. The join happens. The output is `where@V : IDisposable`, and that is the only difference.
- **What the spec says.** FMT-BREAK-031 says the join writes no whitespace unless the two tokens would otherwise read back differently. `where@V` reads back as `where` plus `@V`, so the join writes no space. FMT-SPACE-002 then gives the joined gap the same spacing as the pair written on one line. No FMT-SPACE rule covers the space behind a constraint clause's `where`: FMT-SPACE-012's keyword list has no `where`, and FMT-SPACE-030 is about query `where` only. So the gap is only collapsed. Today's `main` shows the same thing: `where@V : class` written on one line stays `where@V` (checked with `scripts/format.sh`). `return@x` becomes `return @x` only because FMT-SPACE-012 lists `return`.
- **Why this is not mine to fix.** Writing a space in the join would break FMT-BREAK-031. A spacing rule for `where` would be new spacing behavior that no spec states, and it would change visible output for `where@V` written on one line. The two ways out are: change the expected output to `where@V : IDisposable`, which is what the spec gives, or add a spacing requirement for the space behind a constraint clause's `where` (and maybe other header keywords). The second is visible behavior, so it may be an output question.

### Architecture findings
_None._

### Follow-up candidates
- No spacing rule covers the gap behind a constraint clause's `where` in front of a verbatim identifier, so `where@T` stays as written (pre-existing, see above). Hand this to the lead if the dispute is settled by changing the test rather than the spec.

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 34 insertions(+), 9 deletions(-) (all from 187848e). No new type, no new public member.

### Tests run
- `scripts/build.sh --configuration Debug`: Build succeeded, no warnings in the output.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ConstructorInitializerColonJoinTests|FullyQualifiedName~ConstraintClauseWhereJoinTests"`: `Failed: 1, Passed: 44, Total: 45` (the disputed test).
- The handover's analyzer filter (`04-test-implementer.md`, *Commands*), Debug: `Passed! - Failed: 0, Passed: 19, Total: 19`.
- `scripts/test.sh --configuration Debug --project formatter`: `Failed: 1, Passed: 8678, Total: 8679` (the disputed test only).
- `--project analyzer`: `Passed! - Failed: 0, Passed: 13889, Total: 13889`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 282, Total: 282`.
- `--project core`: `Passed! - Failed: 0, Passed: 1003, Total: 1003`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.
