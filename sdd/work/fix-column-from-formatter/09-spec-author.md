Role: spec author
Commit: 3b397db
Verdict: text written

This is repair round 1 for finding 1 of `08-spec-checker.md`. I re-derived the repair from `.claude/commands/create-rule-doc.md`. It says a rule-specific limitation or corner case "is not written on the rule page at all; it belongs in the rule's spec". SHARED-STMT-007 and RH5103-003 state the column of the moved statement, so the page needs no hint. The prompt carried no intended fix or hoped-for verdict.

Files:
- `documentation/rules/RH5103.md`: I removed the sentence "After applying the fix inside a `switch` that is written on a single line, check the indentation of the moved statement." I did not trim it further. Against `main`, the page now only loses the hint that `main` carried.

## Changed requirements
_None._ Only the rule page changed. No spec, change doc, or requirement ID was touched.

## Examples for the tests
_None new._

## Examples checked
- Not applicable: the page's Violation and Correction examples are unchanged.
- `scripts/test.sh --project architecture`, which includes `RuleDocumentationConventionTests`: Passed 295, Failed 0.

## Output questions
_None._

## Internal choices
- The page keeps the line "No code fix is offered when a stray semicolon separates the statements. Split the line by hand there." It is on `main` and this run neither touched nor required it. Strictly, `create-rule-doc` also excludes withheld fixes, but removing it is outside this finding and this run's issue. Alternative: remove it now. That would widen the diff with a documentation change that is not tied to issue #1684.

## Follow-up candidates
- `documentation/rules/RH5103.md` still states a withheld fix (the stray-semicolon sentence, present on `main`). `create-rule-doc` keeps withheld fixes off rule pages; the behavior belongs only in `sdd/specs/analyzer/RH5103.md`. Other rule pages may carry the same kind of sentence; a docs-lane sweep would find them. Source: this repair.
