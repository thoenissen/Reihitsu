Role: spec author
Commit: d52c425
Verdict: spec written

My prompt carried only the maintainer's batch 2 answers ("as recommended": question 2 answer A, question 3 answer B), as `00-lead.md` records them, and the lead's decision 9. It carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed. The new bullet *Outside the formatted node* says that at a node-level entry point, both keep cases are also read where the semicolon, the next token that stays, or the disabled text lies outside the formatted node, as when the formatted node is the empty type itself. The braces stay in the node-level result wherever whole-document formatting keeps them. The Why gains the reason and names the maintainer's decision. There is a new example: the empty `C<T>` formatted alone, as the RH5110 fix formats it, keeps its braces. This gives answer 2A. No other requirement changed. Line 812 already applies every FMT-STRUCT requirement other than 009 to 015 through every entry point, so RH5110 and RH5404 needed no wording change.
- Change doc `sdd/changes/2026-12/type-semicolon-other-builds.md`:
  - `Status: Accepted`.
  - *What*: the FMT-STRUCT-018 and code-fix bullets state the node-level reach.
  - *Visible output changes*:
    - *Code fixes* lists the RH5110 and RH5404 results for an empty type with `#if X⏎;⏎#endif` behind it (answer 2A).
    - *Rare shapes left as written* adds `D` (members) and `G` (empty), the shape `}⏎#if X⏎#else⏎;⏎#endif` (decision 9), and says why they are kept while `}⏎#if !X⏎;⏎#endif` is still removed.
  - *Decisions*: two new entries, for question 2 (fixes keep the braces) and question 3 (not declared unsupported, with what the option not chosen would have done).
  - *Alternatives considered*: the declaration entry now says "rejected by the maintainer (question 3)". There is a new entry for withholding the RH5110 and RH5404 fixes (question 2). The question numbers follow `00-lead.md`; in chat they were 1 and 2.

## Examples for the tests

- FMT-STRUCT-018: the new node-level example. Test it through `FormatNodeInDocumentAsync` on the empty type and through the RH5110 fix test.
- Change doc, *Code fixes*: the RH5404 result `class E { }⏎#if X⏎;⏎#endif` → `class E⏎{⏎}⏎#if X⏎;⏎#endif`, as an RH5404 fix test.
- Change doc, *Rare shapes*: `D` and `G` (skeptic's K7), both unchanged.

## Examples checked

Fixtures are in `/tmp/sa5`, outside the repository. "Both builds" means `scripts/compile-fixture.sh` on the file and on a copy with the conditions flipped (`#if X` ↔ `#if !X`, `#if DEBUG` → `#if !DEBUG`).

- FMT-STRUCT-018 node-level example, and the change doc's RH5110 example:
  - `scripts/apply-fix.sh RH5110 /tmp/sa5/r5110` on main gives the change doc's "Before" (`class C<T>⏎    where T : class;⏎#if X⏎;⏎#endif`), under LF and CRLF.
  - With `--lang-version 11`, where FMT-STRUCT-017 does not convert, it gives exactly the expected "After", braces kept. So every line of the answer-A output matches today's layout.
  - Input and output compile in both builds.
- Change doc RH5404 example: `scripts/apply-fix.sh RH5404 /tmp/sa5/r5404` gives `class E;⏎#if X⏎;⏎#endif` (the "Before"). With `--lang-version 11` it gives exactly the "After". Both compile in both builds.
- Change doc *Rare shapes* with `D` and `G`:
  - `scripts/format.sh` on `/tmp/sa5/rare/fmt.cs` gives exactly the "Before" block.
  - A second pass changes nothing.
  - Input and "Before" compile in both builds. The "After" is the input.
- `scripts/test.sh --project architecture`: fails only on `FMT-INDENT-040: no test covers it`, as before. The test implementer tags that test.

## Output questions

_None._ Both batch 2 answers are recorded.

## Internal choices

- The node-level reach is stated in FMT-STRUCT-018 alone. RH5110-005 and RH5404-004 are not reworded, because they concern the declaration's own semicolon and already defer to the formatter for the rest. The alternative was a sentence in each fix spec; I rejected it because it would restate FMT-STRUCT-018.
- I did not add the K7 shape to FMT-STRUCT-031's Why. Decision 9 asks only for the change doc, and the Why already names the rare class with `}⏎#if X⏎;⏎#else⏎;⏎#endif`.
- I set `Status: Accepted` as the lead's prompt directed. `sdd/README.md` assigns that step to the lead in a squad run.

## Follow-up candidates

_None_ new. The RH5404-003 wording candidate from 02-spec-author.md stands.
