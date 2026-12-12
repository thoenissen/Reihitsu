Role: spec author
Commit: 185f440
Verdict: spec written

Amendment after the skeptic (`03-skeptic.md`), carrying out decisions 1–3 in `00-lead.md`. The change doc is now `Status: Accepted`, as the lead asked.

## Changed requirements

- RH3004-003 — The fix writes a lambda — changed (amended wording). The trailing trivia of the closing brace is written behind the lambda "as written, with the whitespace in front of the comment".
- Non-goal — changed. The code on the next line behind a `//` comment is now an open list: "such as `)`, `,`, `;`, `:`, or `}`".
- Change doc `sdd/changes/2026-12/rh3004-brace-comment-behind-lambda.md`:
  - Its *Visible output changes* now lists the inputs that become fixable under A because a block-body-path gate withheld them only while the comment counted as part of the block:
    - a tab in front of a moving line (RH3004-006);
    - a comment over several lines in the parameter list (RH3004-008, second condition);
    - a block over several lines in an interpolation hole (RH3004-008, third condition).
  - It gives one before/after pair, the tab case: `no-fix-offered` before, `p = () => 1 /* c */;` after.
  - `Status: Accepted`.

## Examples for the tests

These are unchanged from `02-spec-author.md`: the two RH3004-003 examples. In addition, there are the skeptic's cells 2–9 in `03-skeptic.md`, which are the lead's decision to pin. They include the gap cells, where the whitespace is kept as written, for example `p = () => 1    /* c */;`, and the three cells that become fixable.

## Examples checked

- Change doc tab pair: I ran `scripts/apply-fix.sh RH3004 /tmp/rh3004tab`.
  - `TabC.cs`, the input with tabs and ` /* c */`: `no-fix-offered` under LF and CRLF, which matches "Before".
  - `TabNo.cs`, the same input without the comment: fixed to `p = () => 1;` under LF and CRLF.
  - The "After" line is that result with the comment behind it, as answer A and decision 1 give. The fix is not built yet, so this is not a run result.
- **Correction to `02-spec-author.md`.** That handover said `scripts/format.sh`, run twice on the RH3004-003 positive output, left it byte-identical, including the `);` line behind `// g`. That was wrong. The CLI refuses that file because of FMT-UNSUP-017 (a comment in front of the `;` of a statement) and leaves it unchanged, so the run showed nothing about the layout. Formatted on its own, the `//` case gets its `)` indented one level by the formatter, as `01-spec-author.md` also saw. That `)` is outside the node the fix formats; the non-goal covers it. The claim that the output compiles still holds (`scripts/compile-fixture.sh`). The change doc's "No formatter output changes" holds because no formatter code changes.
- I did not re-run the architecture tests: this amendment adds or removes no requirement-ID reference, `Uses` row, or code owner.

## Output questions

_None._

## Internal choices

- I chose the tab case as the one before/after pair. Its input and its sibling without the comment are the simplest of the three. The other two are listed in words with their requirement IDs.

## Follow-up candidates

_None._
