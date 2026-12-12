Role: spec author
Commit: 68b9798
Verdict: spec written

The prompt asked me to resolve the merge conflict of `origin/main` (4350724). It carried no intended fix, suspected cause, or hoped-for verdict.

The conflict covered one hunk of `sdd/specs/formatter/structural-transforms.md`, the body of FMT-STRUCT-018. Against the merge base, main changed one phrase in the `Why:` paragraph. It rewrote "where the declaration's line does not begin with a member" as "where the line where the declaration's chain starts does not begin with a member", following SHARED-EMPTY-011's new wording from #2245. I kept this run's side as a whole: the three bullets (kept semicolon, disabled text behind the brace, outside the formatted node), the paragraph on what does not keep the braces, and the longer `Why:`. Then I applied main's rewording to it. Every other file merged without conflict.

Checks: no conflict markers remain. `sdd/specs/requirement-ids.txt` has no duplicate entries, and `structural-transforms.md` has no duplicate requirement headings. `scripts/test.sh --project architecture` passed 295 of 295. I committed the merge as `Merge main [skip ci]` (68b9798, parents a2534d7 and 4350724).

## Changed requirements
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — clarified (main's SHARED-EMPTY-011 wording merged into this run's text; no behavior change)

## Examples for the tests
_None._ The merge changes no example.

## Examples checked
_None._ The merge changed only one phrase in a `Why:` paragraph, and no example changed.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
