Role: spec author
Commit: 0a7fab5d
Verdict: spec written

Repair round 1. No code, test, or resource text changed. The prompt carried no intended fix, cause, or hoped-for verdict.

## Worklist

1. SHARED-FIX-007 — now names both departures of the RH5120 fix: it adds no braces and no block body, and it lays out its lines from the column the owner has in the document. The statement about RH5121 named only an `else` under a closing brace; the same departure holds for an `else` under an `if` in the middle of a line, so the sentence now covers every column RH5121-004 states. `Uses` gains RH5120-004, RH5120-005, and FMT-PIPE-045.
2. Change doc, `Affected requirements` — SHARED-FIX-007 added. A comparison of all requirement sections with the merge base found no other changed requirement missing.
3. `documentation/rules/RH5120.md` — the half sentence about a body that is only `;` is gone. The pointer to RH5405 for `if` and `else` stays: it says which rule covers the sibling statements, as the pages of RH5005, RH5406, and RH5407 do.
4. Change doc — the texts of batch 4 are item 11 of `Visible output changes` and the section *The texts of the new rules* in `Decisions`; both also state that RH5403 keeps its texts. The strings match the resource files.

## Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed

## Examples for the tests

_None new._ The behavior SHARED-FIX-007 now names is the one RH5120-004, RH5120-005, RH5121-004, and FMT-PIPE-045 state, with their examples.

## Examples checked

- SHARED-FIX-007 (no example added; the statement was checked): `scripts/apply-fix.sh` for RH5120 on `c++; while (a) c--;` and `L: while (a) c--;`, and for RH5121 on `while (b) if (a) { c++; } else { c--; }` and `L: if (a) { c++; } else { c--; }`, then `scripts/format.sh` on the results: formatting adds the braces and moves the `while`, the `if`, and the lines under them to another column. The inputs compile.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed, 0 failed.

## Output questions

_None._

## Internal choices

- SHARED-FIX-007 points to the rule requirements for the reasons and does not repeat them; the alternative was a sentence in its `Why:`.

## Follow-up candidates

_None._
