Role: spec author
Commit: c960631
Verdict: spec written

Repair round 2: the spec side of audit finding #4 (`17-auditor.md`), on the maintainer's answer to question 12 ("B", `00-lead.md`). My prompt gave the answer and named the finding. It held no intended fix, suspected cause, or hoped-for verdict beyond that.

Files:
- `sdd/specs/formatter/structural-transforms.md`, FMT-STRUCT-031:
  - one bullet restated;
  - a sentence added to `Why:`;
  - class `E` of the block example changed;
  - two examples added.
- `sdd/changes/2026-12/type-semicolon-removal.md`:
  - the FMT-STRUCT-031 bullet of *What*;
  - *Why*;
  - a new *Visible output changes* section;
  - a new *Decisions* entry (question 12) and the count of questions and batches;
  - a rejected alternative.

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — changed, per answer 12.
  - The bullet *A line that ends at a line break* becomes *A comment or directive that ends its line*. It is now stated by its cause, not by comment kind: when the comment or directive nearest in front of the `;` ends before the `;`'s line (a line break lies between it and the `;`), exactly one line break stays behind it.
  - This always holds for `//`, `///`, and a directive. It holds for `/* */` and `/** */`, on one line or several, when the `;` stands on a later line, whether the comment is on its own line or behind the closing brace.
  - Other side: a delimited comment that ends on the `;`'s line (`/* c */ ;`, `} /* note */;`) keeps what stood behind the `;` on its line.
  - Disabled text is never the nearest trivia, because a directive always follows it.
  - The class `E` output is now `}⏎⏎/* g */⏎class E` (it was `/* g */ class E`).
  - New example: both sides of a delimited comment. The cases are a multi-line comment, `/** */`, a comment behind the brace, `/* e */⏎; // f`, and `/* g */ ; class F` on the `;`'s line.
  - New example: an empty type at top level and inside a namespace.

## Examples for the tests

FMT-STRUCT-031. The test implementer changes the expected class `E` value of `SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective`, and adds tests from the two new examples. Further cells:
- `}⏎/* g */⏎⏎; class E` gives `}⏎⏎/* g */⏎class E`. The blank line between the comment and the `;` goes with the `;`, as for `//` (answer 4). This intentionally differs from deleting only the `;` character, which would keep the blank line.
- `/* g */⏎; // h` gives `⏎/* g */⏎// h`.

These cells differ from head today, with head's current output in brackets:
- class `E` [`/* g */ class E`];
- the new block's `B` [`b */ class B`], `C` [`/** c */ class C`], and `E` [`/* e */ // f`];
- both types of the empty-type example [`/* g */ class B;`, `/* h */ class D;`].

Cells that already match on head: `} /* d */⏎; class D` and `/* g */ ; class F`.

## Examples checked

The fixtures are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/r18/`:
- `in/` ex1–ex8, with the oracle without the `;` in `nosemi/`;
- `ex/in` ex9 and ex10, with the oracle in `ex/nosemi`;
- compile copies in `c_*`.

What I ran:
- `scripts/format.sh` twice on each oracle, the same code without the `;`. The second pass changed nothing.
- The spec outputs are those oracle outputs. For ex8, the blank line between the comment and the `;` is dropped, per the bullet *What goes with it*.
- `diff` of head's output against the oracle. Every cell that answer 12 does not change matches today's head output: classes A–D of the block example, `} /* d */`, and `/* g */ ; class F`.
- `scripts/compile-fixture.sh` on the inputs and outputs of the block example, ex9, and ex10: all compile.
- The change doc's new "Before" was formatted on `main` 6c62eb8 in a temporary worktree, now removed. It gives `}⏎⏎    /* g */⏎    ;⏎class E`, which is what the doc shows.
- The inline claims in the change doc come from the oracles ex2, ex6, and ex9.
- `scripts/test.sh --project architecture`: 282/282 passed.

## Output questions

_None._ Answer 12 decides every cell. The `/* g */⏎⏎; class E` cell, where the blank line goes, follows the blank-line rule that answer 4 already decided and the `//` cell in round 1.

## Internal choices

- I restated the bullet by its cause, "the nearest comment or directive ends before the `;`'s line", and dropped the split by comment kind. The alternative was to keep the `//`/directive bullet and add a separate `/* */` bullet. The causal wording covers multi-line comments, `/** */` in every documentation mode, and a comment behind the brace without a list.
- The case of a comment behind the brace (`} /* g */⏎; class E` gives `} /* g */⏎class E`) is named as part of the rule. It is the output on head and equals the oracle.

## Follow-up candidates

_None._
