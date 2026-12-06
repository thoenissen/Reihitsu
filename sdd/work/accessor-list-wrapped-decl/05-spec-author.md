Role: spec author
Commit: 49251ae
Verdict: change doc written

I recorded the maintainer's batch 2 answer, as summarized in `00-lead.md` under *Maintainer answers*, in `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`. Its status is now `Accepted`. The new `Decisions` subsection says three things:
- The maintainer said a comment between a declaration's type and its name is not supported at that position.
- The maintainer chose to declare that shape unsupported in a separate change.
- This change keeps the RH5111 result shown, `Q { get; set; } = 5;`, and declares nothing unsupported.

The *Visible output changes* section and the spec are unchanged.

## Changed requirements

_None_ in this round. FMT-BREAK-024 stays as amended in `04-spec-author.md`.

## Examples for the tests

These are unchanged from `02-spec-author.md` and `04-spec-author.md`. The RH5111 *After* in the change doc stands for this run.

## Examples checked

No example changed, so nothing was re-run.

## Output questions

_None._

## Internal choices

- I recorded the answer as a decision subsection rather than in *Alternatives considered*. The maintainer took a decision about scope and did not reject an option of this change. The alternative was to add a rejected "declare unsupported in this run" item to *Alternatives considered*.
- The change doc says nothing about a `Special cases` section. This change declares no shape, so `sdd/policy.md` *Special cases do not grow the source* applies to the follow-up, not here.

## Follow-up candidates

- **Declare a comment between a declaration's type and its name unsupported**, as the maintainer decided in batch 2. Example: `public int // c⏎    Q { get; set; } =⏎        5;`. Until that change lands, the formatter and the RH5111 fix give the one-line list (FMT-BREAK-024). The follow-up has to:
  - state the shape by its cause: trivia inside the declaration between its type and its name;
  - list the special cases it makes unnecessary, with `Deleted` and `Checked and kept`;
  - say what this means for the comment members the skeptic measured. Those include `List<int // c⏎> T` and `(int, // c⏎int) U` (the comment is inside the type), and `int this /* c */⏎[byte a]` (between `this` and `[`). Each is a neighbour whose answer is not yet decided.
