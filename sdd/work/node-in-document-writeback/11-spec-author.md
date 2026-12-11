Role: spec author
Commit: b5b9b2a (statements derived from this commit's working tree; audited SHA 5b7ca0f57c5dedba55b08bbfc1abcd9fb0e3886d)
Verdict: spec written

Repair round after a passing audit: documentation findings 2 and 3 of `09-auditor.md`. Finding 1 (the `<remarks>` of `FormatNodeInDocumentAsync`) is the cleaner's; I touched no C# file. My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

- Finding 2: FMT-PIPE-018, second paragraph, now names the FMT-PIPE-036 exception right after the sentence that lays out the target's other lines from the first token's column: only for the `if` of an `else if` target of `FormatNodeInDocumentAsync` are the lines placed by the depth laid out from the line-start column; its `if` keyword still keeps its column. The change doc's `Affected requirements` row lists FMT-PIPE-018 as changed.
- Finding 3: the change doc `sdd/changes/2026-12/else-if-target-under-else.md` gains the `Decisions` subsection *An `else if` behind a loop header: no handling of its own (maintainer answer of the third batch)*, with the input `while (b) if (x) { } else if (y) { M(b, y, x); }` and the fix output (braces column 8, body column 12), and a note that the line breaks the maintainer expects reported belong to a change of their own. `Alternatives considered` lists column 12 as rejected by that answer. `Status` stays `Accepted`; no visible output is added or altered (decision 10 already fixed the output, and the test `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` pins it).

## Changed requirements
- FMT-PIPE-018 — The node-in-document entry points write back their target's leading trivia as in the document — clarified (names the FMT-PIPE-036 exception; no behavior change)

## Examples for the tests
_None new._ The loop-header example in the change doc is already pinned by `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts`.

## Examples checked
- Change doc, third-batch decision (loop header): `scripts/apply-fix.sh RH5403 /tmp/sa11/in` — fixed under LF and CRLF, output matches the example; `scripts/compile-fixture.sh /tmp/sa11/in` — compiles.
- `scripts/test.sh --project architecture` — 282 passed.

## Output questions
_None._

## Internal choices
- FMT-PIPE-018 references FMT-PIPE-036 instead of restating its conditions; alternative: repeat the two conditions in FMT-PIPE-018 (rejected: one owner per rule).

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
