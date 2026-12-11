Role: spec author
Commit: e0bd85c
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the routing of finding #7 (decisions 25 and 27); I worked from `26-auditor.md` and `00-lead.md`. `⏎` is a line break below.

## Changed requirements

- SHARED-EMPTY-012 — No fix for a documentation comment behind the semicolon — clarified: it now defines "the semicolon's line" as decision 25 reads it. The line ends at the first line break that stands between two trivia, outside a comment. A line break inside a delimited comment does not end it, so `; /* a⏎b */ /// x` is withheld. A documentation comment behind a line break that ends the line does not withhold the fix. The requirement now has an example for each side of the qualifier (FC-002): namespace `U` is withheld and namespace `V` is offered, with its output.
- Change doc `sdd/changes/2026-12/empty-type-trivia-semicolon.md`, section *No fix for a documentation comment behind the semicolon*: one sentence that states the same reading and names `} // note⏎; /* a⏎b */ /// x⏎class E;` as withheld.
- The SHARED-EMPTY-006 *Behind the semicolon* sentence is unchanged. It defers the documentation-comment case to -012, which now carries the definition.
- No rule page changes: this is a withholding in a corner case.

## Examples for the tests

SHARED-EMPTY-012: the new negative example (namespace `U`, decision 25's input, not pinned yet according to 26-auditor.md) and the new positive example (namespace `V`).

## Examples checked

- SHARED-EMPTY-012, namespace `U`: `scripts/apply-fix.sh RH5412 /tmp/sa27/neg --lang-version 12` gave `no-fix-offered` under LF and CRLF. `scripts/compile-fixture.sh /tmp/sa27/out --lang-version 12`: compiles.
- SHARED-EMPTY-012, namespace `V`: `scripts/apply-fix.sh RH5412 /tmp/sa27/pos --lang-version 12` gave `fixed` under LF and CRLF, with exactly the example's output. Input and output both compile (`compile-fixture.sh`, output copied to `b_after.cs` under a renamed namespace).
- Documentation modes: `apply-fix.sh` runs only the ad-hoc project's default mode (Parse), not None. The claim "in every documentation mode" rests on a trace:
  - `U`: 26-auditor.md traced None and Diagnose to the same result.
  - `V`: the `///` follows an end-of-line trivia, so it is `class E`'s leading trivia in every mode, and `/* a */` is the `;`'s trailing trivia in every mode.
  - The test implementer should pin both examples in None, Parse, and Diagnose.
- `scripts/test.sh --project architecture`: 282/282 passed.

## Output questions

_None._ Decision 25 already decided the withheld input. The positive example's output follows SHARED-EMPTY-006 and answer 3A, and the code gives it today.

## Internal choices

- I added the positive-side example (`V`) as well as the auditor's optional negative example, so that the qualifier "on the semicolon's line" has an example on each side (FC-002). The alternative was the negative example alone.

## Follow-up candidates

_None._
