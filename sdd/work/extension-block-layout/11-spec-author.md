Role: spec author
Commit: 13b4254
Verdict: change doc written

Repair round 1, finding 1 of `10-spec-checker.md`: the change doc did not name the RH5404-004 clarification (lead decision 9). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ Only `sdd/changes/2026-12/extension-block-layout.md` changed:
- `Affected requirements` now reads `clarified: FMT-BREAK-007, RH5404-004`.
- *What*: the clarification paragraph is now a list. It gains one line for RH5404-004. That requirement names the extension block among the declarations that are not reported when their closing brace is followed by `;`, which is the exception to RH5404-001. The analyzer does this today.
- *Decisions*, *An extension block is named in each requirement it follows*: RH5404-004 joins the list of requirements that name the extension block, so the section agrees with the new line.

No visible output change was added or altered, so the maintainer does not need to be asked again.

## Examples for the tests

_None new._ RH5404-004's examples are already tagged on tests (`10-spec-checker.md`, check 8).

## Examples checked

- No example added or changed. `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._

## Internal choices

- I aligned the *Decisions* list of requirements that name the extension block with the new clarification. Alternative: change only *Affected requirements* and *What*, as the finding asked. Then the Decisions list would be incomplete.

## Follow-up candidates

_None._
