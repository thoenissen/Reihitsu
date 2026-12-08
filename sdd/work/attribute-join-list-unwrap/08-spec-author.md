Role: spec author
Commit: 5c6762b
Verdict: change doc written

Amendment for the lead's decisions 11 and 12 (00-lead.md), from the disputes in 06-implementer.md. My prompt carried no intended fix or hoped-for verdict beyond those decisions. Markdown only; no build or test run, as instructed (a test implementer works on the test files in parallel).

## Changed requirements

- No requirement changes. The change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md`, *Existing tests whose expected value changes*: "Five" becomes "Seven", and two entries are added, named by their old names and marked as renamed in this run:
  - `AttributeListStructuralFinalOutputTests.LineBreakInsideTheFirstMergedListStillWrapsTheParameterList` — `[A,⏎C] [B]` / `[A⏎, C] [B]` shapes become one line, such as `void T([A, C, B] int x, int y)` (decision 11);
  - `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListStillWrapsTheParameterList` — `void U([A⏎       ] [B] int x, int y)` becomes `void U([A, B] int x, int y)` (decision 12).

Spec text checked, no change needed:
- FMT-STRUCT-029 already names both line breaks — "between two attributes of the first list or in front of its `]`" — among those the merge replaces by one line break between the merged list and the token behind the last list, which the line-break phase joins without wrapping the list (FMT-BREAK-062); its second example's `S` is decision 11's shape.
- FMT-BREAK-062, third bullet: a line break the phase keeps inside an attribute list (including in front of the `]`) counts, but "where lists of one target are merged, FMT-STRUCT-029 decides which line breaks inside them the merge keeps", with `[A,⏎D] [B]` → one line as its example. So both merged shapes are one line by the spec as accepted.
- Note for decision 13's tests: for a single, unmerged list, `void P([A⏎] int a, int b)`, FMT-BREAK-062's third bullet says a line break the phase keeps in front of the `]` counts and the list gets one parameter per line. If the phase removes that line break instead, the bullet defers to the requirement that removes it. The spec names no such requirement for a line break in front of an attribute list's `]`. A test of the single-list case must assert the spec's reading, or the case comes back to me as a gap. The idempotency itself (one pass gives the final layout) is the shared rail, not a spec change.

## Examples for the tests

- No new examples. The two renamed tests derive from FMT-STRUCT-029 (both line-break positions it names) and FMT-BREAK-062's third bullet.

## Examples checked

- None run: the amendment adds no example. The two outputs quoted in the change doc are the implementer's measured outputs on 091423e (06-implementer.md): `void T([A, C, B] int x, int y)` after one pass, and `void U([A, B] int x, int y)` as the final layout. The latter needs a second pass today, which decision 13 routes as a repair.

## Output questions

_None._ Answer 2A covers both cases (decisions 11, 12).

## Internal choices

- No example added to FMT-STRUCT-029 or FMT-BREAK-062 for `[A⏎] [B]`. FMT-STRUCT-029's prose already names the position. Alternative: add it to FMT-STRUCT-029's second example. I left it out because the formatter needs two passes for it today, and an example checked by `scripts/format.sh` twice would not show a one-pass result until decision 13's repair lands.

## Follow-up candidates

_None_ beyond those already in 00-lead.md.
