Role: spec author
Commit: a2a1e24
Verdict: spec written

This draft follows the maintainer's answer A to output question 1 of `01-spec-author.md`, as recorded under `Maintainer answers` in `00-lead.md`. The change doc is `sdd/changes/2026-12/rh3004-brace-comment-behind-lambda.md` (`Status: Draft`; the lead sets it to `Accepted`). Its visible output changes are the ones the maintainer answered, with the neighbours the maintainer saw.

## Changed requirements

- RH3004-003 — The fix writes a lambda — changed.
  - The first item now decides on the trivia between the braces: from the opening brace's trailing trivia through the closing brace's leading trivia.
  - A new paragraph says the closing brace's trailing trivia belongs behind the anonymous method, not to the block, in every position. The fix writes it behind the expression body, behind the block body's closing brace, or behind the closing parenthesis that RH3004-012 adds. A comment in front of the brace keeps a block body.
  - The Why is extended, and two new examples are added.
- RH3004-012 — The lambda of a cast, binary, or null-forgiving operand is written in parentheses — clarified. Its trivia sentence now points to RH3004-003 instead of being the only place the rule was stated. Its operand results are unchanged.
- Non-goals: one added. The code behind a `//` comment behind the brace, such as `);` on the next line, stays where it stood.
- No new requirement IDs. `requirement-ids.txt` and `sdd/specs/README.md` are unchanged; the code owners are unchanged.

## Examples for the tests

RH3004-003: the two new examples at the end of the requirement.
- **Positive, one test per position:** argument `/* c */`, assignment value `/* d */`, conditional branch `/* e */`, variable initializer with a block over several lines `/* f */`, `//` comment in an argument with `);` on the next line `// g`, expression inside parentheses `/* i */`, return value `/* h */`.
- **Negative:** a comment in front of `}` keeps the block body; a block with two statements and a comment behind `}` keeps the block body with the comment behind its `}`.

RH3004-012: the existing operand example (`(() => 1) /* c */ + p`) is unchanged. Its tests stay as they are.

## Examples checked

- **RH3004-003 positive example.** Fixture files in `/tmp/rh3004ex/vin` (input) and `/tmp/rh3004ex/vout` (output).
  - `scripts/compile-fixture.sh`: both compile.
  - `scripts/apply-fix.sh RH3004 /tmp/rh3004ex/vin`: 2 of 2 arms `fixed` (LF and CRLF). Today's result is still the block body, which the change is meant to alter.
  - `scripts/format.sh`, run twice on a copy of the output, leaves it byte-identical, including the `);` line behind `// g`.
- **RH3004-003 negative example.** `/tmp/rh3004ex/neg` and `/tmp/rh3004ex/negout`.
  - `scripts/apply-fix.sh RH3004`: the diff equals the example's output under LF and CRLF.
  - Both compile.
- **Change doc "Before".** It matches the `scripts/apply-fix.sh RH3004` runs on `/tmp/rh3004fx` from `01-spec-author.md`.
- **Change doc "After".** The same outputs compiled and stayed stable under `scripts/format.sh` (`/tmp/rh3004after`). The change doc snippets are fragments without declarations; the spec examples above are the complete versions.
- **Architecture tests.** `scripts/test.sh --project architecture`: 295 of 295 passed. A first run failed on a wrong relative link in the change doc's `Depends on` row; I fixed it.

## Output questions

_None._ Question 1 is answered (A).

## Internal choices

- The block boundary is drawn by which token owns the trivia, not by a list of positions. The closing brace's leading trivia is inside the block; its trailing trivia is behind the anonymous method. Alternative: a list of the parent nodes where the brace's trivia counts as outside the block. I rejected it because it misses positions.
- The rule page `documentation/rules/RH3004.md` is left unchanged. A comment behind the closing brace is a corner case and changes nothing in what is reported or how to fix it in the normal case.
- RH3004-008's span ("from its first token through the block's closing brace") is unchanged. Under A, a comment over several lines behind the brace now takes the expression-body path. RH3004-008 already lets the expression-body path through for a spanning carrier without a `#` line, and the fix does not move that comment.

## Follow-up candidates

_None._

## Code fixes that format the affected node

Only the RH3004 fix writes this node. No formatter output changes.
