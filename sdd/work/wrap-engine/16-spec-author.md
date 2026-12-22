Role: spec author
Commit: the commit that adds this file (parent 49fddee)
Verdict: text written

Both text findings of 15-auditor.md are repaired. **A test failure of the audited commit, unrelated to these texts, blocks the run** (*Findings for other roles*, 1).

## Changed requirements
_None._ Changed text:
- `AGENTS.md`, *Workflow expectations* (finding 1): the format command carries `--max-line-length 2147483647`, with its reason, the change that ends it, and that fixtures are formatted without it.
- `CONTRIBUTING.md`, step 4: the same command, and a link to `AGENTS.md` for the reason.
- `squad/roles/cleaner.md`, *Job* 1 and 3, and `squad/roles/test-implementer.md`, last line: refer to the command in `AGENTS.md` and no longer repeat it.
- `scripts/README.md`: the `format.sh` row points to `AGENTS.md`; the example formats a repository file, so it carries the option. Its path did not exist (before this run too) and is corrected.
- `sdd/changes/2026-12/wrap-by-width.md`, *The cost of a wrap* (finding 2): states what decides the number of layouts, then the three cases. The counts are those of 15-auditor.md, not counted again.

## Checked for the same errors
- Every `format.sh` in tracked files outside `sdd/work` and C#: the rest concern fixtures (`squad/lead.md`, `squad/roles/skeptic.md`, `auditor.md`, `spec-author.md`, `squad/deferred/`) or are records. The header of `scripts/format.sh` names `AGENTS.md` for the step. `.claude/` has no format command.
- Decision 6's wording in specs, scripts, and tests: FMT-PIPE-042 and `scripts/README.md` state no number of layouts. One C# comment is untrue (below).

## Findings for other roles
1. `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` fails in its three `false` rows (151 LF, 151 CRLF, 187 LF). It fails the same way in a clean worktree of 7e17b74. The rows expect an authored wrap whose joined line is over 150 to be a differing gap; the formatter now wraps that line itself, so there is no gap (`1 / 1 passed, 0 accepted gaps`). The expected value looks outdated, not the code. The rule in `scripts/README.md` still holds for constructs that are not wrapped by width, so rows on such a construct could keep covering it. Owner: test implementer.
2. `LongExpressionCostTests.AssertCostComparableToControl`, summary: "the wrap by width lays a document out once per nesting level (FMT-PIPE-042)" is untrue for lists side by side and for `orderby` clauses, and FMT-PIPE-042 states no number. Suggested: "the wrap by width lays a document out again after each repetition (FMT-PIPE-042)". Owner: cleaner or test implementer, comment only.

## Examples for the tests
_None._

## Examples checked
- `TEXT-ONLY PROOF: PASS — base=7e17b74 head=worktree — 8 changed file(s) (8 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` (taken before this handover was written)
- `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`
- Example of `scripts/README.md`, run with `--check`: `0 of 1 file(s) need formatting.`
- Architecture tests: 331 passed. Tooling tests: 569 passed, 3 failed (finding 1 above).

## Output questions
_None._

## Internal choices
- `CONTRIBUTING.md` and the example in `scripts/README.md` keep a full command, since their readers copy it. Alternative: only a link. `AGENTS.md` names both places for the change that removes the option.

## Follow-up candidates
_None._
