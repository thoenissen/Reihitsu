Role: spec author
Commit: e8f6951
Verdict: #2060: change doc written; #2061: spec written (unchanged from 01: no change needed)

## thoenissen/Reihitsu#2060

I wrote the draft on the maintainer's answers 1A and 2A and on the lead's decision 3 (`00-lead.md`).

Files changed:
- `sdd/changes/2026-12/member-access-join-list-layout.md`, with `Status: Draft`, so the lead sets `Accepted`. Its `Decisions` section records the answers 1A and 2A.
- `sdd/specs/formatter/line-breaks.md`
- `sdd/specs/requirement-ids.txt`

No rule page and no code owner changed. RH5101, RH5102, and RH5109 report neither layout, so `sdd/specs/README.md` is unchanged.

### Changed requirements
- FMT-BREAK-061 — A member access joined inside a list element does not wrap its list — added. It sits after FMT-BREAK-047, and the ID is in the ledger.
- FMT-BREAK-012 — A list is on one line or one element per line — changed. The "judged once … joined" sentence now names the member-access joins (FMT-BREAK-061).
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — changed. Same sentence; see the next subsection for why it is not an open output question.
- FMT-BREAK-020 — Split member names are rejoined, and split attached parts are no wrap — changed. It gains a paragraph that points at FMT-BREAK-061 for FMT-BREAK-012 lists and at FMT-BREAK-022 for collection expressions and patterns.

### A correction to 01: the element-access index list
In 01 I wrote that an element access's bracketed argument list already becomes one line. That holds for `e[e.⏎B, y]`, but not when a line break also stands between the elements. `e[e.⏎B,⏎y]` gives `e[e.B,⏎y]` on the first pass and `e[e.B, y]` on the second. That is a violation of FMT-PIPE-004 today; I ran whole-document formatting twice, and `e[x⏎+= 1,⏎y]` by comparison gives `e[x += 1, y]` in one pass.

The only stable output that FMT-BREAK-014 allows is `e[e.B, y]`. That rule demands a join of a list whose elements do not span lines, and the second pass sees exactly such a list. Unchanged requirements therefore already demand that output, so I treat it as not in question (`squad/maintainer.md`: a bug fix toward an unchanged requirement). The change doc lists it anyway, with that reason. If the lead judges otherwise, it is an output question: A is `e[e.B, y]`, B has no stable alternative under FMT-BREAK-014.

### Code fixes whose results change
These five fixes format a node that holds such a list. I checked each with `scripts/apply-fix.sh` (LF and CRLF, fixed in 1 iteration). The input, Before, and After are in the change doc's table.

| Rule | Before | After |
|---|---|---|
| RH5101 | `M(e.B,⏎y)` | `M(e.B, y)` |
| RH5111 | `x = M(e.B,⏎y);` | `x = M(e.B, y);` |
| RH5308 | `? M(e.B,⏎y)` | `? M(e.B, y)` |
| RH5305 | `M(e.B,⏎y)` inside the collection | `M(e.B, y)` inside the collection |
| RH3202 | `return M(e.B,⏎y);` | `return M(e.B, y);` |

The RH5112 fix formats only the chain. For `M(e⏎.B, y)` it already gives `M(e.B, y)`, which is unchanged and now matches the formatter. Every other formatting code fix whose node holds such a list follows the formatter; I did not enumerate them all.

### Examples for the tests
- FMT-BREAK-061, all three examples:
  - one line for argument lists, including a nested call, a lambda, a conditional branch, an object creation, `?.` in front of the first link and split inside it, and an assignment value;
  - the parameter list and the attribute argument list;
  - the other side: a line break between arguments, a chain wrapped at a later link, a comment in front of the first link, and a collection expression.
- FMT-BREAK-061 inline cases in the requirement text:
  - `e[e.⏎B,⏎y]` → `e[e.B, y]`, which is the FMT-BREAK-014 case above and also wants an idempotency check;
  - `M(e.⏎B,⏎y)` → `M(e.B,⏎y)`.
- Each one under LF and CRLF, as the issue's "Done when" asks.
- The code-fix results in the table above, where the test implementer judges a test worth it.

### Examples checked
- Fixture directory outside the repository: the three FMT-BREAK-061 examples, with inputs and outputs as separate files.
  - `scripts/compile-fixture.sh`: 6 of 6 compile.
  - `scripts/format.sh` on the inputs, twice. The other-side example (example 3) matches its output exactly today, and the second pass makes no change. In examples 1 and 2, today's output differs from the example's output only on the lines the change alters; those lines are today `<list>,⏎<last element>` instead of one line. Everything else matches, including the blank line in front of `var n`.
  - `scripts/format.sh` on the three output files: unchanged apart from the final newline, so each is a fixed point today.
- Change doc formatter examples: the inputs and outputs are the files from 01 (`args.cs`, `siblings.cs`) and the element-access probe. All compile, Before was produced by `scripts/format.sh`, and the same lines result under CRLF.
- Code-fix rows: `scripts/apply-fix.sh RH5101|RH5111|RH5308|RH5305|RH3202` on one fixture each. The fixtures compile, and the results are the Before column. The After column is derived, not built.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered: FMT-BREAK-061: no test covers it`, which is expected until the test implementer adds the tagged tests. The spec-structure and consistency tests pass.

### Output questions
_None._ 1A and 2A are answered, and the element-access case is demanded by FMT-BREAK-014 and FMT-PIPE-004 (above).

### Internal choices
- In FMT-BREAK-061 I named the member-access joins as a complete list of three gaps: behind `.`, in front of the first link's operator, and inside that operator. A later link that starts a line is the other side, by SHARED-CHAIN-002 and SHARED-CHAIN-005. The alternative was "every line break of a chain this phase removes", which is vaguer and would need its own proof of completeness.
- The positions in the element's expression are stated as FMT-BREAK-047 states them ("wherever … unless a construct between lays out its own lines"). I verified each named position with the formatter, including an interpolation hole.
- I left `sdd/formatter-architecture.md`'s phase table alone. It describes the decisions the phase owns, and those are unchanged.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2061
Unchanged from `01-spec-author.md`: no spec change is needed, because FMT-BREAK-022 states the maintainer's answer B. Test coverage of the issue's inputs under both line endings is the test implementer's coverage check. FMT-BREAK-061's third example now also shows `M([e.⏎B, y], y)` as the other side of the new requirement.

## Whole run
`scripts/test.sh --project architecture`: 1 expected failure (FMT-BREAK-061 has no covering test yet). Everything else passes.
