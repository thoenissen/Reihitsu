Role: spec author
Commit: 32dc50a1
Verdict: spec written

Repair round 2. The lead decided the auditor's architecture finding (`12-auditor.md`) in `00-lead.md`, Decisions taken, row 8. Under that decision, SHARED-FIX-010 is the one statement of which query form a context fix asks. My prompt carried that decision, and I followed it as the lead's routing. The prompt carried no suspected cause or hoped-for verdict beyond that. The source doc comments in `ReihitsuFormatter.cs` and `PrecheckPhase.cs` go to the cleaner and are not touched here.

Edits (text only; no requirement was added or removed, and no example changed):
- `sdd/specs/formatter/unsupported-syntax.md`, FMT-UNSUP-007, closing paragraph. Before, it restated which form a fix passes ("the node or the context a fix formats, or, where the field split splits the fix's target, the target and the context"). Now it names only the two inputs the query takes, "a node alone, or a target and a context", and says that which form a fix asks "is stated once, in SHARED-FIX-010". The requirement still has its own two paragraphs on what each query form returns, and those are unchanged.
- `sdd/specs/shared/code-fixes.md`, SHARED-FIX-010, context bullet. "and, where the field split splits the target …, the target and the context" became "or, where … the target and the context instead". This follows the auditor's hint: now the bullet can only be read as one form or the other.
- `Uses` rows: unchanged. FMT-UNSUP-007 no longer mentions the field split, but FMT-PIPE-029 was never in the `Uses` row of `unsupported-syntax.md`. Both specs still reference SHARED-FIX-010, FMT-UNSUP-007, and FMT-PIPE-029 as before.

`scripts/test.sh --project architecture`: 302 passed, 0 failed.

## Changed requirements
- FMT-UNSUP-007 — The formatter answers whether it refuses a node — clarified (it now cites SHARED-FIX-010 and no longer restates it)
- SHARED-FIX-010 — A fix whose formatting the formatter refuses is withheld — clarified (context bullet: "or" in place of "and")

## Examples for the tests
_None._ No example changed, and no visible behavior changed.

## Examples checked
_None changed._

## Output questions
_None._

## Internal choices
- In FMT-UNSUP-007 I kept a one-clause description of the two query forms, "a node alone, or a target and a context". I did not drop the sentence entirely, because the paragraph ties the query to `sdd/policy.md`, *Supported inputs*, and only SHARED-FIX-010 says which caller uses which form.

## Follow-up candidates
_None._

Memory: I used none and wrote none.
