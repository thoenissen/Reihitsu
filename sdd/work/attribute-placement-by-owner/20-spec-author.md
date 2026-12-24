Role: spec author
Commit: 5154ae3
Verdict: text written

Repairs finding 1 of `18-spec-checker.md` (decision 21). Only explanations change; no normative sentence and no example.

## Changed requirements
_None._ Only the last `Why:` sentence changes, in RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, and RH5531-006. It now reads:

> On a line that begins inside another list with several attributes, a further list would take the whitespace in front of a continuation of that list, not the indentation of the declaration.

This holds for every line SHARED-ATTR-030 names, whether or not a split removes it. The second paragraph of `Why` in the change doc gives the same reason and limits the different results of Fix All to the lines the other split removes. SHARED-ATTR-030 is unchanged: its `Why:` already names the lines that survive.

## Examples for the tests
_None._

## Examples checked
_None changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
