# Lead note

Slug: rh3002-receiver-pairs
Branch: claude/happy-ride-yxw4x8 (designated by the session). PR: #2084 (draft)

## Issues
- thoenissen/Reihitsu#2075 — `agent-filed` (goals are proposals). RH3002 Fix All writes a generic-looking invocation for receiver pairs in middle arguments.

## Lane
behavior-change. Reason: the issue's "Done when" requires recording the `(C)` output change in the spec's change doc, so the diff carries a change doc plus production paths (the issue's `Lane: bug-fix` is a proposal). Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer clarifications
None.

## Maintainer answers
- Output question 1 (RH3002 pairs between `<` and `>`): maintainer chose A — every pair whose `(` stands between the operators stays unreported, wherever it sits.
- Output question 2 (other visible changes a–d: `(C)` moves to second pass, `(C)` stays with `(A + 1)`, named arguments, non-leading operand pairs): maintainer chose A — accept all.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Inner-pair exemption of drafted RH3002-004 drops protection of other operators | Amend spec: limit exemption to the `<`/`>` the outer pair stands between; RH3002-011 decides directive-condition pairs | Keeps today's outputs for nested shapes, fixes nested issue shape | Output equals today's | pending |
| 3 | Audit 2 | Finding #5 (ancestor walk per pair is quadratic in expression depth) repeats the class of #1 | Not refused (a cost problem, not a rare input class; no structural cause of findings.md applies): narrow fix in the same component — walk only ancestors that own a bracket or hold a span; correct the linear-cost summary. Also #6 (one shared bracket-kind predicate) and the two hints. Repair round 2 | Refusal does not fit a cost defect; the fix stays inside the RH3002 helper | Output equals audited head (auditor proved equivalence) | pending |
| 4 | Audit 3 | Finding #7 (time still quadratic in bracket/holder nesting depth; third member of the cost class #1/#5/#7) | Architecture signal: no further repair round for it. Accept the bound — the remaining cost is ~10 ms at realistic depth, and the slow shapes (thousands of nested ifs, `else if` arms, calls or lambdas) are shapes people seldom write; file a follow-up that names the cause (links skip spans without a `<` or joining `>`). #8 (comment wording) goes to the cleaner as a text-only fix, proven by verify-text-only | Another narrow fix repairs one member per round (findings.md); no refusal fits a cost defect; escalation 9 would be for a top-down rewrite for rare depth | Output equals audited head (equivalence proven) | pending |
| 2 | Skeptic | Issue goal "Fix All test covers the input" | Replace with a no-diagnostic test on the `int` form | Nothing is reported there after the change | Same visible change the output question covers | pending |

## Follow-up candidates
- RH3002 parse check (`ParsesAsWrittenWithoutParentheses`) re-parses the whole file per reported pair, quadratic; exists on main (07-auditor.md).
- RH3002 analyzer time grows more than linearly from 2000 to 8000 array-initializer elements on main too; not traced (04-implementer.md, repair round 1).
- RH3002 between-operators check: time quadratic in nesting depth of brackets and span holders (4000-arm `else if` 778 ms vs 59 ms base); exact narrow fix: links skip spans holding no `<` or no joining `>`; a top-down structure is the alternative (11-auditor.md #7).
- RH3002-004: the two paragraphs overlap for arguments between the operators; a later change could remove the duplicate (02-skeptic.md).

## Open worklist / next step
Audited SHA 5211b97 (main 5b674b5 merged). Repair round 1 worklist (07-auditor.md): #1 quadratic scan in StandsBetweenJoiningOperators (implementer: scan each span once per tree run, shared state); #2 missing no-diagnostic tests at statement-level span: local initializer, return, expression body (test implementer, first); #3 dead `node.Parent == null` condition and #4 class summary comment (implementer). Then cleaner, spec checker, auditor (repair only), validator. Follow-up candidate: overlapping paragraphs of RH3002-004 (02-skeptic.md).

Repair round 1: test implementer 16aeba9, implementer 770b1a2 done. Next: cleaner, spec checker, auditor (repair only), validator.

Audit 2 (09-auditor.md, audited 77445ba): #1–#4 closed; repair round 2 worklist: #5 quadratic in nesting depth, #6 duplicated bracket-kind set, hints (ShouldReport seeding assumption, 160-char summary line). Owner: implementer (fresh). Then cleaner, spec checker, auditor (repair only), validator.

Audit 3 (11-auditor.md, audited 88cdfac): #5, #6 closed; #7 accepted as follow-up (decision 4); #8 comment fix → cleaner, text-only proof. Then validator, publish.
