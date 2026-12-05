Role: spec author
Commit: 261bca8
Verdict: #1648: spec written; #1863: spec written; #1646: spec written

Written on the maintainer's answers "1A 2A 3A" and the lead's decisions in `00-lead.md`. One change doc covers all three issues: `sdd/changes/2026-12/join-arrow-alias-equals.md` (`Status: Draft`; its `Decisions` section records the three answers and the lead's decision not to refuse a comment in front of a lambda's `=>`). No requirement ID is added, so `sdd/specs/requirement-ids.txt` and the code owners are unchanged. No rule page changes: no diagnostic changes what it reports or how it is fixed.

## thoenissen/Reihitsu#1648

### Changed requirements

- FMT-BREAK-041 — A continuation behind a keyword, …, a lambda, or `with` joins its line — changed: a new gap in the list, between the last token of a lambda's parameter list (the parameter of a simple lambda, or the `)` of a parenthesized lambda's list) and its `=>`, whatever the body. The gap is joined by this requirement and refused by no requirement; FMT-BREAK-001 refuses the join across a comment, directive, or disabled text, and the `=>` then keeps its line as a continuation line. The statement "FMT-BREAK-001 never has to refuse this join" now excepts this gap. The Why records the maintainer's answer and why a comment there is not declared unsupported. New example (the last one before FMT-BREAK-042).
- FMT-INDENT-034 — clarified: the sentence that says the joined gaps leave no continuation line now excepts the gap in front of a lambda's `=>`, where a `=>` kept behind a comment starts a continuation line. FMT-UNSUP-022 is added to its list of refusals (see #1646).
- FMT-UNSUP-013 — rationale only: its Why now says that FMT-BREAK-041 joins the gap in front of a lambda's `=>` and that no requirement refuses a comment there, because declaring that would delete nothing.
- `sdd/formatter-architecture.md`, line-break phase row: "a lambda's `=>`" added to the gaps joined in front of a token.

### Examples for the tests

FMT-BREAK-041, the new example: `f` (`()⏎=>⏎1`, both gaps), `g` (simple lambda), `h` (parenthesized lambda with a block body, which then aligns per FMT-INDENT-028), and `k` (a `//` comment in front of the `=>`: the arrow keeps its line and its continuation indent — the negative case). The change doc's RH5205 example is the code-fix seed: the fix formats the lambda, so its result joins `x =>` and keeps the brace aligned under `x`.

### Examples checked

- FMT-BREAK-041 example: input and output pulled out of the spec into `/tmp/jaae/ex/{in,out}/lambda.cs`. `scripts/format.sh` on a copy of the output, twice: unchanged both times (apart from the final newline the formatter drops). `scripts/format.sh` on the input today differs from the output only in the gaps in front of `=>` of `f`, `g`, `h`; `k` matches. `scripts/compile-fixture.sh`: both compile.
- Change doc, lambda example: the same checks under `/tmp/jaae/q/{in,afterA}/q1.cs` (handover 01). Matches and compiles.
- Change doc, RH5205: `scripts/apply-fix.sh RH5205 /tmp/jaae/fx5205` gives the Before shown (fixed, LF and CRLF). The After is `/tmp/jaae/fixafter/rh5205.cs`: compiles, and `scripts/format.sh` leaves it unchanged.

### Output questions

_None._

### Internal choices

- The lambda gap goes into FMT-BREAK-041's list, next to the gap behind a lambda's `=>`, and is not a requirement of its own. Alternative: a new FMT-BREAK requirement.
- The implementer has to keep this gap out of FMT-UNSUP-017's refusal. `sdd/formatter-architecture.md` says the precheck and the joins read their gaps from one place, `JoinedGapUtilities.GetGap`, so this gap is joined but not refused. The spec states the behavior, not the mechanism.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1863

### Changed requirements

- FMT-BREAK-026 — renamed to "Expression-bodied properties, indexers, and accessors are on one line with their arrow" (ID unchanged) — changed. An accessor's `=>` and the start of its expression MUST be on the line of the accessor's keyword, for every `get`, `set`, `init`, `add`, or `remove` accessor of a property, an indexer, or an event. Both gaps count. An accessor with a block body is not laid out by this requirement (FMT-BREAK-002). The joins never meet a comment (FMT-UNSUP-012, FMT-UNSUP-013). The Why records the maintainer's answer; no rule reports the accessor case (P11). New example right after the existing one.
- FMT-BREAK-031 — clarified: its list of joins now names "the arrow and expression of a property, an indexer, or an accessor".
- FMT-PIPE-014 — clarified: the list of each construct's own layout choices now includes the accessor's arrow.
- FMT-UNSUP-013 — rationale only: "FMT-BREAK-026 does not join an accessor's arrow" was stale. It now says the join would have to refuse a comment there, as it does for a property.

### Examples for the tests

FMT-BREAK-026, the new example: a property with `get⏎=> _v;` (gap in front) and `set =>⏎_v = value;` (gap behind); an indexer with `get⏎=>⏎i;` (both gaps) and a two-statement block `set`, which keeps its braces (the negative side of "expression-bodied"); an event with `add` and `remove`. The change doc's RH5417 example is the code-fix seed: the fix formats the whole property, so the sibling `get⏎=> _v;` joins as well.

### Examples checked

- FMT-BREAK-026 example: `/tmp/jaae/ex/{in,out}/accessor.cs`, pulled out of the spec. The output is unchanged by `scripts/format.sh` twice. On the input, today's formatter differs from the output only in the accessor arrow gaps; the block `set` matches. Both compile.
- Change doc, accessor example: `/tmp/jaae/q/{in,afterA}/q2.cs` (handover 01). Matches and compiles.
- Change doc, RH5417: `scripts/apply-fix.sh RH5417 /tmp/jaae/fx5417` gives the Before shown (fixed, LF and CRLF; the fix keeps the `set` block). The After is `/tmp/jaae/fixafter/rh5417.cs`. It compiles. Whole-document formatting would also turn its block `set` into `set => _v = value;` (FMT-STRUCT-009), but the fix does not do that today, so the After keeps the block and changes only the `get` line.

### Output questions

_None._

### Internal choices

- The accessor arrow widens FMT-BREAK-026 under its existing ID and gets a new title, rather than a new requirement. Alternative: a new FMT-BREAK requirement for accessors.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1646

### Changed requirements

- FMT-BREAK-016 — changed: the `=` of a using alias (also with `global` and inside a namespace) is added to the list, with its target type as its value. The join behind it never meets a comment (FMT-UNSUP-022). The join in front of it keeps FMT-BREAK-001's refusal, as for a declarator. The Why records the maintainer's answer; no rule reports it (P11). New example, the last one before FMT-BREAK-047: `global`, a plain alias, a target below the `=`, a namespace alias, and `using Kept // c⏎= System.Uri;`, where the comment in front of the `=` keeps it on a continuation line (the negative case).
- FMT-UNSUP-022 — rationale only: two sentences said no requirement joins the gap behind a using alias's `=`. They now say that FMT-BREAK-016 joins it and never meets a comment there, because such an input is refused first.
- FMT-INDENT-034 — FMT-UNSUP-022 added to the refusals of the joined gaps (also listed under #1648).
- `Uses` rows: `line-breaks.md` gains FMT-UNSUP-012, FMT-UNSUP-013, and FMT-UNSUP-022; `indentation.md` gains FMT-UNSUP-022.

### Examples for the tests

FMT-BREAK-016, the new alias example. A using-directive regression test needs whole-document formatting, because the using-directive phase also sorts the directives and puts a blank line after the `global` group, which the example's output shows. No code-fix test is needed: the RH7201–RH7207 fixes run only the using-directive phase (FMT-PIPE-030), so their results do not change. The change doc says so.

### Examples checked

- FMT-BREAK-016 example: `/tmp/jaae/ex/{in,out}/alias.cs`, pulled out of the spec. The output is unchanged by `scripts/format.sh` twice. On the input, today's formatter differs from the output only in the four alias gaps; the sorting, the blank line, and `Kept // c` match. Both compile.
- Change doc, alias example: `/tmp/jaae/q/{in,afterA}/q3.cs` (handover 01). Matches and compiles.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

From handover 01, unchanged: the line break behind `global` or behind `using static` in a using directive (`global⏎using System;`, `using static⏎System.Math;`) is kept with a continuation indent. The question form, with A (join) recommended, is in `01-spec-author.md`.

## Whole run

- Files: `sdd/changes/2026-12/join-arrow-alias-equals.md` (new), `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/indentation.md`, `sdd/specs/formatter/pipeline.md`, `sdd/specs/formatter/unsupported-syntax.md`, `sdd/formatter-architecture.md`.
- `scripts/test.sh --project architecture`: passed, 282 of 282, after the `Uses` rows were completed (the first run flagged FMT-UNSUP-012 and FMT-UNSUP-013 as missing from `line-breaks.md`).
- Stale examples: `rg` over `sdd/specs` for lines that start with `=>`, for accessor keywords followed by an arrow line, and for wrapped using aliases. Only inputs turned up: RH5401, RH5419, RH5040, RH5113, RH2008, the refused FMT-UNSUP-012 and FMT-UNSUP-013 examples, the `#if` example in `shared/get-only-expression-bodies.md` (a directive in front of the arrow, refused), and RH5042's alias example (a comment behind the `=`, refused). No output example shows a gap this change joins, so none needed an update.
- No special case was found that declaring a comment in front of a lambda's `=>` would delete. FMT-BREAK-001's general refusal covers it.
