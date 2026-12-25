Role: spec author
Commit: 6eac36a
Verdict: spec written

Amendment for answers 10A to 14A and decisions 20 and 21. It replaces 08-spec-author.md, whose content for 9C is taken over here. 04-spec-author.md and 05-spec-author.md stay valid next to it, except where *Changed requirements* says otherwise. The change doc stays `Accepted`: every change it lists has an answer. No test has to be held back any more.

## Changed requirements

Against 04 and 05, with 9C to 14A together:

- FMT-DOC-020 — An element directly behind another one starts its own line when one of the two spans lines — added (9C); retitled and rewritten (10A to 13A, decision 20)
- FMT-DOC-019 — Moved lines take the indentation of the start tag's line — changed: the line is read as it is laid out, not as written; the entry point for one element reads the line of that element's start tag as written (14A)
- FMT-PIPE-032 — The documentation entry point lays out one documentation element — changed: nested elements follow FMT-DOC-020; the element itself and the one behind it are not moved; the indentation exception of 14A
- RH8305-004, RH8307-004 — changed: nested elements follow FMT-DOC-020; the lines the fix moves are indented as the start tag's line is written (14A)
- FMT-DOC-017 — clarified: an inline element also stays directly behind another element; two elements nested in it are separated (decision 20)
- FMT-DOC-011 — clarified: text beside the tags stays; an element behind the end tag is FMT-DOC-020's
- FMT-DOC-018 — clarified: no new line in front of an element inside `<code>`
- FMT-DOC-003, -004, -012, -013, FMT-PIPE-037 — clarified: they name FMT-DOC-020
- RH8304-001, SHARED-DIAG-010 — clarified: the exception is stated by its cause, that RH8304 judges every top-level pair whatever the formatter does with it (decision 21). RH8304 reports what it reported

Change doc: item 8 gains the fixes of 14A, item 10 five examples (10A to 13A, decision 20); `Decisions` has an entry for each answer, and the options not chosen stand only under `Alternatives considered`.

Left alone: the rule pages of RH8304, RH8305, and RH8307 and all resource texts; they stay true.

## Examples for the tests

| Requirement | Examples | Answer |
|---|---|---|
| FMT-DOC-020 | the list | 9C |
| | the top level, with a one-line summary in front (`A`) | 9C, decision 17 |
| | only the element behind spans lines; a start tag that spans lines | 9C |
| | the collapsed element in front and behind, and `<term>` in block form | 10A |
| | elements that consist of one tag: `<br/>`, `<hr/>`, a wrapped `<include/>`, and the last line, which stays | 11A |
| | an inline element in front: on one line, wrapped, and `<see/>` | 12A |
| | two elements nested in `<i>` | decision 20 |
| | the end tag in front indented differently, and a start tag in front that spans lines | 13A |
| | the other side, unchanged: text, XML comment, inline element behind, inside `<code>` | 9C |
| FMT-DOC-019 | the last pair: a start tag on a line that an end tag moves to, with text between | decision 16 |
| FMT-PIPE-032 | the last two pairs: nested elements separated and the neighbours not; `<example>` behind a deeper indented end tag | 9C, 14A |
| RH8305-004 | nested elements behind each other; the summary behind a deeper indented end tag | 9C, 14A |
| RH8307-004 | nested elements behind each other, with `<example>` behind the reported element; the element behind a deeper indented end tag | 9C, 14A |
| RH8304-001 | `D`: an inline element behind and in front, both pairs reported. Behavior of today, so its test passes before the implementation | decision 21 |

Conditions FMT-DOC-020 states without a block of their own:

- White space between the two goes with the move (the `<returns>` example has one space).
- `&#32;` or a CDATA section between them keeps the element on its line.
- `<remarks>Text.</remarks><summary>Total</summary>`: the summary spans lines only once it is laid out, so it moves.
- Three elements of which only the middle one spans lines, in an indented list: the second and the third move.
- `</para><br/>More text.`: `<br/>` moves, and the text stays behind it.
- 10A: whether a pair is separated is a matter of the final shape. Splitting before the collapse gives `<term>Name</term>` and `<description>` on two lines, which is wrong and also stable, so a second pass does not show it; assert the exact output.

Run the formatter cases with a second pass, and the indented list and the fixes under LF and CRLF.

Existing tests the amendments make wrong:

- `DocumentationElementTagLayoutTests.ElementThatStartsBehindAMovedEndTagStaysOnItsLine` (`tests/Reihitsu.Formatter.Test/Unit/DocumentationComments/`) asserts the opposite of FMT-DOC-020. In its result, `/// </remarks><param name="x">` becomes `/// </remarks>` and `/// <param name="x">` on two lines; its name and its summary change too.

No other is known. For 9C, the throwaway build of 08 ran every formatter test with `Documentation` or `DocComment` in its name (2272 passed, that one failed) and the analyzer tests of the documentation rules, RH5205, and RH5404 (2511 passed). For 10A to 14A no test run exists: 10A, 12A, and 14A keep the output of ae57c08, and a search of the `///` lines of `tests/` and `src/` for an element that is not inline next to an element without an end tag (11A) found none on one line. 13A differs from what the 08 build may have done only where the element in front ends in another indentation.

`EveryRequirementOfAnEnforcedSpecIsCovered` fails until a test names FMT-DOC-020.

Not part of the spec change, but open for the tests by the lead's decisions: 14 (`///` right behind a start tag is kept when the element is rebuilt, FMT-DOC-011; input in 07-implementer.md, `Disputed tests or scope`, item 2) and 15 (direct tests of the two new `Reihitsu.Core` members).

## Examples checked

This branch builds everything but 9C to 13A (ae57c08 plus documents).

- New FMT-DOC-020 examples (five pairs): `scripts/format.sh` leaves every output unchanged; the results shown were not produced from the inputs by code, because no build contains the change. The change doc uses the same blocks; its *Before* blocks are the output of `scripts/format.sh` on `origin/main` (c0c1e29).
- 14A (FMT-PIPE-032, RH8305-004, RH8307-004, change-doc item 8): `scripts/apply-fix.sh RH8307` and `RH8305`, LF and CRLF, on this branch give the shown result, on `origin/main` the *Before* blocks.
- RH8304-001: `scripts/apply-fix.sh --diagnostics-only RH8304` reports the seven marked spans, LF and CRLF.
- `scripts/compile-fixture.sh`: all 33 changed or added C# blocks compile.
- The 9C examples are unchanged from 08, where a throwaway build produced each of them, stable on a second pass.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, the coverage test named above.

## Output questions

_None._

## Internal choices

Taken over from 08 (accepted in decision 18): a character reference between two elements keeps the element on its line; an element whose start tag alone spans lines counts as spanning several; FMT-DOC-020 is a requirement of its own; the fixes move neither the reported element nor the one behind it.

New:

- The specs say "an element that consists of one tag" for `<br/>`. Alternative: "an element without an end tag". Reason: FMT-DOC-013 uses that phrase for an element whose end tag is missing.
- 14A stands in FMT-PIPE-032 as the one difference from the phase, and FMT-DOC-019 refers to it. Alternative: in the two analyzer specs only. Reason: the entry point writes the lines.
- Formatting the result of a fix of 14A puts `<example>` on a line indented as `<remarks>` and leaves `</example>` where the fix put it, while formatting the original input indents both alike. FMT-DOC-010 (an end tag on its own line keeps its indentation) and 13A give exactly this output, so it is no open question; nothing is lost and no diagnostic is raised. It follows from the requirements; no build contains it yet.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
