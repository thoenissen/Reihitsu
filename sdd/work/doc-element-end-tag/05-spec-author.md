Role: spec author
Commit: d2446db
Verdict: spec written

Amendment for answer 8A only; 04-spec-author.md stays valid next to it, except that its output question is answered and its held-back tests are released. The change doc stays `Accepted`.

## Changed requirements

- FMT-DOC-011 — Rebuilding keeps the content — changed: gains the `<code>` example with empty lines at the edge of the sample. Its normative sentence already covers the case.
- FMT-DOC-018 — Elements inside `<code>` stay as written — changed: states that a `<code>` element that is laid out loses the empty lines at the edges of its content, by reference to FMT-DOC-011; the `Why:` gives the reason.

Change doc: item 6 gains the `<code>` case, `Decisions` and `Alternatives considered` one entry each.

## Examples for the tests

FMT-DOC-011, the example "Empty lines at the edge of a `<code>` sample":

| Member | Input | Result |
|---|---|---|
| `A` | empty first line, `</code>` behind the last content line | the empty line goes; changes against `main` |
| `B` | content beside `<code>`, empty last line | the empty line goes; as on `main` |
| `D` | both tags on lines of their own, empty first and last line | unchanged; as on `main` |

## Examples checked

- FMT-DOC-011 and change-doc item 6, inputs and outputs: `scripts/compile-fixture.sh`, 4 fixtures, all compile.
- `scripts/format.sh` on `main`'s formatter: the inputs of `A` and `D` stay unchanged and `B` gives its shown result, as the change doc says; the outputs stay unchanged.
- The result of `A` was not produced by code: the throwaway build of 04-spec-author.md is gone and was not rebuilt.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` still names FMT-DOC-016 to FMT-DOC-019, which have no test yet.

## Output questions

_None._

## Internal choices

- FMT-DOC-018 names the empty lines, although the example in FMT-DOC-011 alone would decide the case. Alternative: the example only. Reason: its `Why:` says that a line removed inside `<code>` changes the sample, which would read against 8A.

## Follow-up candidates

_None_ beyond those of 04-spec-author.md.
