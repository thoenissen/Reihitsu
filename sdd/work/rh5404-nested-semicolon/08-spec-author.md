Role: spec author
Commit: 27e4b6c
Verdict: text written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The work list is the two documentation findings of 07-auditor.md. Both are text only.

## Changed requirements
- RH5404-003: wording only (clarified). The closing paragraph of the `H`/`J` nested-type example now gives K's columns correctly: `class K` and its later lines move six columns to the left. Its braces and semicolon go from column 10 to column 4, and `int _x;` goes from column 14 to column 8, so every line stays right of column 0. The old text said all later lines go from 10 to 4, which is wrong for `int _x;`. I checked the columns against the example's input and output blocks. The normative sentence is unchanged.
- Change doc `sdd/changes/2026-12/rh5404-nested-type-semicolon.md`, *Why*, last sentence: it now holds only for probes in which the nested type is laid out. It also says that a nested type that keeps its code keeps its semicolon in the fix, even where formatting the document removes it (FMT-STRUCT-031), as the `J`/`K` example shows. I used "even where" rather than "which formatting removes" because FMT-STRUCT-031 *Another build* can keep that semicolon too.

## Examples for the tests
No change. The examples are the same as before. The existing test `VerifySpecificationExampleOfNestedTypesThatLoseAndKeepTheirSemicolonIsFixed` covers the `H`/`J` example.

## Examples checked
- RH5404-003 `H`/`J` example: I compared the columns of each line of the input and output blocks (awk on the spec lines). K's braces and `;` are at 10 → 4, and `int _x;` is at 14 → 8. No code block was changed.
- `scripts/verify-text-only.sh --base 68e5025 --head worktree`: `TEXT-ONLY PROOF: PASS — base=68e5025 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`

## Output questions
_None._

## Internal choices
- Change doc *Why*: I limited the sentence to probes where the type is laid out and named the kept-code case, rather than deleting the sentence. The alternative was to delete it.

## Follow-up candidates
_None._
