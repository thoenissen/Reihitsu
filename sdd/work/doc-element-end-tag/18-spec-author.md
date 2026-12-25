Role: spec author
Commit: dbf49fb17e0a9f216ed8f983f1bf0d4d7126bde7
Verdict: spec written

Repair round 2, spec side of decision 24 in `00-lead.md` only. The prompt carried no suspected cause or hoped-for verdict beyond that decision.

## Changed requirements

- FMT-DOC-019 — Moved lines take the indentation of the start tag's line — changed: one exclusion, with its reason in `Why:`. Members 3 and 4 of finding 1 stay covered by the unchanged sentence "The line is read as it is laid out".
- The change doc names the exclusion in its FMT-DOC-019 bullet under *What*; it stays `Status: Accepted`. None of its examples shows the class.

The cause: an element that starts on the last line of a wrapped start tag, whose own element becomes a rebuild candidate only through the layout of a nested element. If the enclosing element already needs rebuilding as written, it is rebuilt first and the requirement holds.

## Examples for the tests

No new example. Members 3 and 4 follow from the existing sentence; no test should pin the output of the excluded case.

## Examples checked

No example was added or changed. The cause was checked with `scripts/format.sh` on a fixture outside the repository, before the repair of the code; the second run changed nothing:

- Excluded, as stated: `<item` / `     a="1"><summary>s</summary></item> and <note>First.` / `Second.</note>` — the lines of `<summary>` and of the `<note>` behind `</item>` keep the attribute line's indentation. The same for a `<summary>` one level deeper, and for a `<para>` behind `</item> and <note` / `b="1">x</note>` that FMT-DOC-020 moves, which is why the exclusion names FMT-DOC-020.
- Not excluded, and correct today: the start tag on one line; an enclosing `<i>`, which is never rebuilt; an enclosing element whose content already spans lines as written; an enclosing element whose end tag, not its start tag, spans lines.

## Output questions

_None._

## Internal choices

- The exclusion says what the lines keep, but has no example, so the misaligned output does not read as intended. Alternative: an example on that side of the condition.
- The exclusion covers the elements behind the enclosing element on that line and the line FMT-DOC-020 adds as well, since the cause is the same. Alternative: the nested `<summary>` alone, which would miss both.

## Follow-up candidates

_None._
