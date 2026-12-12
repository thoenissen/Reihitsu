Role: spec author
Commit: b35e7058
Verdict: spec written

Architecture-finding decision 21 (auditor 33, finding 7). My prompt named decision 21, handovers 31 and 33, and the files to change; it carried no suspected cause or hoped-for verdict beyond decision 21 itself, which I checked against the compiler before writing (below).

Escapes: every `\u0077ith` in this handover, the spec, and the change doc is the six-character Unicode escape of `w` followed by `ith`, backslash included, as the file bytes hold it (`rg -F 'u0077'`). Tool input decodes the escape: my first write of this handover through a quoted here-document held a plain `with` in its place. So the spec, change doc, and this handover were written by Python scripts that build the backslash from `chr(92)`. `rg -F 'u0077'` on all three files shows the escape at every intended place and nowhere else, and `od -c` confirms the bytes.

## Changed requirements

- RH3002-013 — Parentheses that keep a collection-expression element from becoming a spread or a `with` element are not reported — changed:
  - Normative sentence: the identifier counts only when written exactly `with`; `@with` and a Unicode-escaped spelling such as `\u0077ith` are not the keyword and do not count. `[(\u0077ith(5))]` joins the RH3002-001 list, `(\u0077ith(5))` in `[(\u0077ith(5)).ToString()]` the RH3002-002 list.
  - `Why:`: the false sentence ("takes `with` for the keyword by its value, so `[\u0077ith(5)]` is a `with` element too") is replaced: the parser reads the `with` element only for the exact spelling; `[@with(5)]` and `[\u0077ith(5)]` call the method, so the condition compares the written text.
  - Example: `i` is now reported (`[{|RH3002:(\u0077ith(5))|}]` gives `[\u0077ith(5)]`); new line `l`, `[{|RH3002:(\u0077ith(5))|}.ToString()]` gives `[\u0077ith(5).ToString()]`.
- Change doc `sdd/changes/2026-12/rh3002-remaining-positions.md` (Status stays `Accepted`; decision 21 is the lead's):
  - `with (` section: input gains `l`; Before names `l` as reported on `main`; After reports `i` and `j` as new positions, lists the fixes of `i` and `l`, and drops "and so does the pair of `i`".
  - *Decisions*, `with (` subsection: the CS9355 evidence that did not reproduce is replaced by the byte-checked compile facts below; escaped and `@` element pairs and receivers are reported, as on `main`.
  - *A statement too deep to read again*: escaped receiver and operand added to "`main` reports at both depths"; `[(\u0077ith(5))]` moved from "kept" to "new position, reported" (the kept example is now `[(with(5))]`).
  - *Alternatives*: the rejected entry is now "`with` by the identifier's value, so an escaped spelling counts as the keyword", with the reason.
- Rule page unchanged: the normal case does not change for users.

## Examples for the tests

RH3002-013 example lines `i` and `l` (the `with` example). Test implementer 35: the three tests auditor 33 names (`…DelimitedPositionTests.PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReported`, line `i` of `…ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported`, `…DeepStatementTests.PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReportedAtAnyDepth`) now state the opposite of the spec; the escaped element, receiver, and operand are reported at both depths.

## Examples checked

Fixtures under `/tmp/sa34`, written by Python with `chr(92)`; bytes checked with `grep -n u0077` and `od -c`.
- Compiler facts (`/tmp/sa34/compile`, `scripts/compile-fixture.sh`, default and `--lang-version 12`), with `static int with(int x)` in scope: `int[] a = [\u0077ith(5)];`, `int[] a = [@with(5)];`, `string[] a = [\u0077ith(5).ToString()];`, `int[] a = [\u0077ith(5) + 1];` compile at both versions; `int[] a = [with(5)];` gives CS9355 (and CS9202 at 12); `string[] a = [with(5).ToString()];` gives CS1003 twice. Decision 21's premise holds; the change doc's old CS9355 claim for the escaped spelling does not.
- RH3002-013 `with` example (spec input stripped of markup, and its output; change-doc input): a Python check confirms the fixtures equal the doc blocks byte for byte. `compile-fixture.sh`: all compile, at default and C# 12. `apply-fix.sh --diagnostics-only RH3002` on head, LF and CRLF: e, f, the inner pair of g, j, k reported, 0 parse-error; i and l kept, the defect decision 21 removes. `apply-fix.sh RH3002` on head gives the spec's output on every line except i and l, which stay unchanged until the code is fixed. Output with i and l fixed compiles.
- On `main` c20d397 (temporary worktree, since removed): l (the escaped receiver) is reported at ordinary depth, as is `[(\u0077ith(5)) + 1]` (`/tmp/sa34/op`). In a 100 000-term statement (`/tmp/sa34/deep`), both the escaped receiver and the escaped operand are reported. This supports the change doc's "`main` reports at both depths" line. `main` also reports the outer pair of h (batch 3, known).
- `scripts/test.sh --project architecture` not run: no requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._ The escaped and `@` element pairs are new positions decided by the batch-1 pattern (decision 21). The escaped receiver and operand return to `main`'s output.

## Internal choices

- I added example line `l` (escaped receiver) to the spec and the change doc so the finding's counterexample is pinned as an example. The alternative was to change only `i`.
- I kept the claim narrow: only the `with` element is stated as needing the exact spelling. There is no general statement that escaped identifiers are never contextual keywords, which I did not verify.

## Follow-up candidates

_None._
