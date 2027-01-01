Role: spec author
Commit: 67a06a28
Verdict: text written

Merge of `origin/main` (`011226db`) into the branch. The only text conflict was `sdd/formatter-architecture.md`. The prompt carried no intended fix, cause, or hoped-for verdict.

## The conflict

Merged at word level from the merge base `d50842aa`. Every change of each side is in the result, and nothing else is:

| Row | From this branch | From `main` |
|---|---|---|
| `LineBreakPhase` | `SyntaxNodeUtilities.GetEmbeddedStatement`; `LineBreakContainedBlockRewriter.EnsureEmbeddedStatementStartsLine` | `PatternChainUtilities` and `PatternLineStartUtilities.StartsOwnLineBehindCombinator` |
| `SwitchCaseBracePhase` | no braces in a run that adds none (FMT-PIPE-045); `FormattingContext.AddsBraces` | unchanged |

The type and member names of both rows exist under `src/`.

## Contradictions without a text conflict

None found that needs an edit. Checked:

- `sdd/specs/requirement-ids.txt` holds the IDs of both sides, with no duplicate; `sdd/specs/README.md` holds the four rows of RH2011, RH5120, RH5121, and RH5309.
- RH5120, RH5121, RH5309, and RH2011 each have their entries in the package README, `Reihitsu.sln`, `.editorconfig`, and the resource files.
- No spec file besides `sdd/specs/README.md` was changed on both sides. FMT-PIPE-045 says that no other caller passes an embedded statement as a part; the RH5309 fix passes only its chain and the `is` expression, so this still holds.
- RH5120 on `while (a) r = x is 1⏎or 2;`, with the `or` under the `is`: the fix moves the chain as one piece, and the `or` is still under the `is`.

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

No example changed. `scripts/test.sh --project architecture` on the merge commit: 375 passed, 0 failed; the solution builds with 0 warnings. The analyzer, formatter, and other test projects were not run.

## Output questions

_None._

## Internal choices

- The RH5121 fix leaves the later lines of a wrapped condition as written. When such a line starts with `or` or `and`, RH5309 now reports it, as RH5302 reports `&&`: in `} else if (x is 1⏎or 2)` with the `or` under the `is`, the fix moves the `is` two columns left and the `or` stays. This follows from RH5121 and RH5309 as they stand. RH5121 and the change doc name only RH5302, for a condition with `&&`, which stays true, so both texts stay. Alternative: name RH5309 there as well.

## Follow-up candidates

_None._
