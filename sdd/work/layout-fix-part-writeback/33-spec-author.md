Role: spec author
Commit: f3d4f503e5cfbe22f424fc51c0189da1c9a3cbbd
Verdict: spec written

My prompt carried the task, the slug, the lane, and the reads (decision 35, audit 32 finding #8). It also named the decision's outcome; that is the lead's recorded decision 35, which I followed as the decision of record, not as a hoped-for verdict.

## Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. *Joins inside a part* now decides each removed line break in a fixed order: 1. move (a line break written one token away on either side, whatever is written further away on the other side), 2. join (no line break written into a gap separated only by tokens on one line, on either side), 3. neither (a line break written two or more tokens away and one token away on neither side), which refuses the part. Case 1 now names the multi-token operand members: `s.Length +⏎s.Length +⏎c`, `o is int or⏎System.String or⏎long`, `F(s.Length⏎, s.Length⏎, c)`, and `a ?⏎s.Length :⏎c`. Case 3 names `!?.` beside `?.` and `!.`. *A part that cannot keep its lines*: its last sentence refers to case 3 and states that a move on one side is never refused. *Why*: one sentence on why the move on either side decides first. New example: RH5403 `if` with `var r = s.Length +⏎    s.Length +⏎    c;`, kept as written.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (Accepted, unchanged status): *What*, change 4's closing paragraph, change 15's prose, and the *Cases decided by an answered pattern* entry for change 15 state the same precedence. No visible output entry was added or changed: the kept move was already the stated output of FMT-PIPE-035 and change 2/4.

## Examples for the tests
- FMT-PIPE-035 — the new RH5403 example (`s.Length +⏎s.Length +⏎c` kept as written, `return  r;` kept, no blank line inserted); in prose, the members `o is int or⏎System.String or⏎long`, `F(s.Length⏎, s.Length⏎, c)`, and `a ?⏎s.Length :⏎c`.

## Examples checked
- FMT-PIPE-035, new RH5403 example: not run by me. My prompt said not to build, because the test implementer is building in the same tree, and `apply-fix.sh` and `compile-fixture.sh` both build. The input is byte-for-byte the auditor's fixture `/tmp/au32/cond/b.cs`, and the output is the round-2 (64f3ba60) result that the auditor measured with `scripts/apply-fix.sh` under LF and CRLF (`/tmp/au32/cond-r2.out`): fixed in 1 iteration, so the input parses and the result compiles. On the head (9a52835f), the same input gives the fallback layout (`/tmp/au32/cond.out`), which is finding #8.

## Output questions
_None._

## Internal choices
- I wrote the precedence as a numbered three-case list inside the *Joins inside a part* bullet, not as one more prose sentence. The alternative was to keep the prose and add "a move on either side wins". A list makes the order the normative part.
- The rule page was left alone: what is reported and how it is fixed does not change for the user.

## Follow-up candidates
_None._
