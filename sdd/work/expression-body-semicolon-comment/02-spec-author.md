Role: spec author
Commit: 12da7d8 (no code differs from `main` at dedcf31)
Verdict: spec written

Written on the maintainer's answer A to output question 1 (`00-lead.md`): the output stays as on `main`. No visible output changes, so there is no change doc and no new requirement ID.

## Changed requirements

- FMT-STRUCT-006 — The converted body keeps the expression's trivia — clarified: the comments in the trailing trivia of the removed `;` follow the created `}`, outside the block, for every member FMT-STRUCT-004 and FMT-STRUCT-005 convert. The other side is stated too: a comment in the leading trivia of the next token stays with that token, and a member that keeps its expression body keeps the comment behind its `;`. `Why:` extended, one example added.
- FMT-STRUCT-026 — The phase writes only the separators its text needs — clarified: the bullet on kept gaps named a comment "in front of the converted statement's semicolon", which FMT-UNSUP-017 refuses; it now names the comments behind the expression body's `;`. One example added. The bullet that moves the trailing trivia to the created `}` is unchanged.
- FMT-PIPE-013 — Wrapping code in a block keeps the comments' layout — clarified: a comment behind an expression body's `;` is behind the member, not behind a statement, and FMT-STRUCT-006 places it. The spec's `Uses` gains FMT-STRUCT-006.
- SHARED-BODY-003 — The fix converts only the body, as the formatter does — one RH3202 example added; no normative change.

## Examples for the tests

| Requirement | Example | Coverage today (from 01, not searched again) |
|---|---|---|
| FMT-STRUCT-006 | `Get`, `Run`, `Sum`, `P`, `Next`, `Last` | No test pins the document formatter's output for a comment behind the `;` of a converted member |
| FMT-STRUCT-026 | `}    // x` and `}// y` | The phase's carry is pinned by `StructuralTransformSeparatorTests.CreatedCloseBraceOfAConvertedBodyTakesTheSemicolonsTrailingTrivia`; the final output is not |
| FMT-PIPE-013 | None of its own; `/* a */ // b` behind `Run` in FMT-STRUCT-006 shows the kept space | As FMT-STRUCT-006 |
| SHARED-BODY-003 | RH3202 with `// why` | `VerifyCommentTrailingTheSemicolonSurvivesFix` exists for RH3205, RH3206, RH3207, and RH3208, untagged; no such test for RH3202 and RH3203 |

## Examples checked

All fixtures lay outside the repository, each input and output in its own file.

| Example | Commands | Result |
|---|---|---|
| FMT-STRUCT-006 | `compile-fixture.sh` on input and output; `format.sh` twice | both compile; the output is the example's; the second run formats 0 files |
| FMT-STRUCT-026 | the same | the same |
| SHARED-BODY-003 | the same, and `apply-fix.sh RH3202` with `\n` and `\r\n` | fixed in one iteration; the result is the example's, as is the formatter's |
| Reach of FMT-STRUCT-006, no spec example: constructor, finalizer, operator, conversion operator with a comment over two lines, `throw`, a `#if` group in front of `;`, local functions with `// l` and with code behind `/* k */`, an indexer, `/** d */` in front of a field | `compile-fixture.sh` on the input; `format.sh` twice | compiles; every carried comment stands behind `}`; the indexer keeps its body and comment; `/** d */` leads the field; the second run formats 0 files |

By reading: the six transforms (method, constructor, finalizer, operator, conversion operator, local function) all build the block through `ExpressionBodyToBlockConverter.CreateBlock`, which gives the created `}` the `;`'s whole trailing trivia.

`scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- Clarified the existing requirements instead of adding one: the placement is part of the decision FMT-STRUCT-006 already states. Alternative: a new ID for the comment alone.
- The dead clause in FMT-STRUCT-026 is corrected in this run, because it describes the same comment's carry and contradicted FMT-STRUCT-006 and FMT-UNSUP-017. Alternative: leave it.
- No non-goal added: the opposite side of each condition is in FMT-STRUCT-006 itself.
- Rule pages unchanged: what is reported and how to fix it stay the same.

## Follow-up candidates

_None._
