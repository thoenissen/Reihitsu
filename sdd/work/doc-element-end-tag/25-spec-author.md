Role: spec author
Commit: ecea84e30d00a4cce79fbfb872ee9e0c2233b706
Verdict: spec written

Text cleanup for finding 3 of `24-auditor.md` only, as decision 26 in `00-lead.md` asks. The prompt carried no suspected cause or hoped-for verdict beyond that decision.

## Changed requirements

- FMT-DOC-019 — Moved lines take the indentation of the start tag's line — clarified: the exclusion no longer says "only". It holds where the enclosing element is rebuilt because of the layout of a nested element, also a second time after its content and end tag were joined onto the last line of its start tag.
- The change doc's FMT-DOC-019 bullet says the same; it stays `Status: Accepted`.

## Examples for the tests

_None._ No test should pin the output of the excluded case.

## Examples checked

No example was added or changed. The new wording was checked with `scripts/format.sh` on a fixture outside the repository; a second run changed nothing:

- Excluded: `<summary>s</summary></item>` behind the wrapped start tag, and the same with `</item>` on its own line, which is joined first. Both give the same misaligned lines.
- Not excluded, and aligned: the content on its own line below the start tag, with `</item>` behind it or on its own line (never joined); content that spans more than one line as written (rebuilt for that reason, not for the nested layout).

## Output questions

_None._

## Internal choices

- The text names the join, which the auditor's suggested wording mentions only for the rebuild: a `<note>` behind an `</item>` on its own line starts on the start tag's last line only after the join. Alternative: the suggested wording as it is, which would leave that element out.

## Follow-up candidates

_None._
