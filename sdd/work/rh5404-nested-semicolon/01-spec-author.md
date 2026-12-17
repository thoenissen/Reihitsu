Role: spec author
Commit: 359e49b
Verdict: change doc written

## Changed requirements

- RH5404-003 — The fix lays out the declaration — changed: the normative sentence now names the case of a member that cannot keep its lines (FMT-PIPE-035, *A part that cannot keep its lines*). Such a member is laid out as formatting the document lays it out. A nested type laid out that way gets its body laid out and loses the semicolon behind its closing brace (FMT-STRUCT-031). A nested type whose later lines start in the column of the reported declaration's line, or right of it, keeps its code and its semicolon. The Why gained one sentence. There is one new example, with both sides of the qualifier.
- RH5404-004 — No fix where a comment, a directive, or disabled text stands in front of the declaration's own semicolon — changed wording only: "keeps its code with its semicolon unless it cannot keep its lines (RH5404-003)".
- Change doc: `sdd/changes/2026-12/rh5404-nested-type-semicolon.md` (Status: Draft). No new IDs and no ledger change. No rule page change: this is a corner case, so `documentation/rules/RH5404.md` is left alone.

## Examples for the tests

- RH5404-003, the new example "a nested type whose later lines would start left of the reported declaration's line ...". It holds two declarations, `H` (semicolon removed) and `J` (semicolon kept). They can be split into two tests. The `J` side is the qualifier's other side, and the existing test `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` covers it only for a one-line nested type.

## Examples checked

- RH5404-003 new example: input and output written as separate files under /tmp/sa2274/ex. Ran `scripts/apply-fix.sh RH5404 /tmp/sa2274/ex/in` and got `fixed` under LF and CRLF, in 2 iterations, one per reported declaration. The diff matches the example's output exactly. `scripts/compile-fixture.sh /tmp/sa2274/ex`: input and output both compile. `scripts/format.sh` on a copy of the output removes `K`'s semicolon (and the final newline), which the example's closing sentence states.
- Boundary probes on HEAD (`apply-fix.sh RH5404 --max-iterations 1`). These are the facts behind the change doc's *Why*:
  - The semicolon is removed when the nested type's later lines would land left of column 0: the issue input, the `};` variant, `I` behind a field on `H`'s line, and a nested enum.
  - The body is laid out too in `class H { class I { int _x; }⏎    ;⏎}` and `class H { class I { int _x;⏎    };⏎}`.
  - The semicolon is kept, with the nested type as written, when the later lines stay in column 0 or right of it: lines indented to column 10/14 behind `class H { class I`, and `class H⏎{ class I⏎  {...}⏎  ;⏎}`.
  - The semicolon is kept for one-line nested types (`class H { class I { int _x; }; }`, `class H { class I { };⏎}`), which stay reported and do not converge in one iteration. This is the known behavior SHARED-FIX-013 *Nested constructs* states.
- RH5404-004 amended sentence: `class H { class I⏎    {⏎        int _x;⏎    } /* c */⏎    ;⏎}` is fixed under LF and CRLF. `I` is laid out, `/* c */` stays behind its brace, and the semicolon is removed. This agrees with FMT-STRUCT-031 *Inside the formatted node* (a token of `H` follows the semicolon). No example was added for it.
- `scripts/test.sh --project architecture`: 302 passed.

## Output questions

_None._ The issue's case was decided by the lead (Decisions taken, row 1, rare shape). The other side of the qualifier, where the nested type keeps its lines and its semicolon, is not in question: RH5404-003's unchanged statement that members keep their code and SHARED-FIX-013 demand it, and `main` produces it.

Facts for the follow-up filter on the decided case: it damages no user code (the semicolon declares nothing). The lead's intake scan found no corpus hit. I did not scan again.

## Internal choices

- **Lead decision row 1 is broader than the code.** Row 1 frames the question as "a nested type, with its braces on their own lines, followed by a semicolon: remove it, as the code does". The code removes it only when the nested type cannot keep its lines (FMT-PIPE-035). With the same shape indented further, it keeps the semicolon (probe `k4`: `class H { class I⏎          {⏎              int _x;⏎          }⏎          ;⏎}` keeps `;`). I wrote the spec on "the code stays", which is row 1's binding part, and stated the actual boundary. The alternative, removing every nested type's semicolon, would be a code change and a special case against SHARED-FIX-013. I recorded it as rejected in the change doc. The lead may want to reword row 1.
- **Change doc vs clarification.** The code's output already follows from SHARED-FIX-013 + FMT-PIPE-035 + FMT-STRUCT-031, and from RH5404-003's own `class E` example. Only RH5404-003's normative sentence, read alone, said otherwise. So this could be treated as a clarification needing no change doc (`sdd/README.md`). I followed Decisions taken row 2 and wrote the change doc, because it records which of two readings was chosen and so lets the maintainer overrule it. The doc lists *Visible output changes: None* and shows both readings' outputs. Dropping the doc and keeping only the spec diff is the alternative.
- **The issue's premise is partly a misreading.** The spec did not uniformly say A. The disagreement is between RH5404-003's sentence and the FMT-PIPE-035 fallback that the same requirement references. Nothing in the run depends on this beyond the PR text.

## Follow-up candidates

_None._
