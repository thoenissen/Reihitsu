# Run: anonymous-method-brace-rule

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1988 (`agent-filed`; goals are proposals) |
| Branch | `claude/optimistic-cannon-litfvm` |
| Pull request | thoenissen/Reihitsu#2536 (draft claim) |
| Lane | behavior-change: a new or widened diagnostic; every role of the lane runs, none is skipped |
| Audited SHA | 6f40702185932c3d619710a7430db7f81394bca5 (pass, no findings) |

## Intake check

The goal does not hold on `main`. `scripts/apply-fix.sh --diagnostics-only RH5205` on a fixture with four misaligned anonymous-method blocks (`static delegate`, `delegate(int a)`, `async delegate`, an argument) and one misaligned `static () =>` block reports only the lambda. `scripts/format.sh` puts each anonymous-method block under `async`, otherwise under `delegate`, also behind `static` (FMT-INDENT-031).

The issue's comment carries the agent footer, so it is a proposal and no clarification of the maintainer. Its text says "under `delegate`", but its example shows the block under `static`.

## Maintainer answers

1. Escalation 5: a rule of its own, RH5207, with a code fix (option A). Departing from the option as asked, an opening brace on the line of `delegate` whose block spans several lines is reported too.
2. Boundary of answer 1 (option A): a block written completely on one line (`delegate { return 1; }`, `delegate { }`) is not reported by RH5207 and stays with RH5417. A brace on the line of `delegate` whose block spans several lines is reported, and the fix gives the formatter's layout. Shown with the question and accepted with it:
   - ID and title: RH5207, "Anonymous method opening braces should be aligned"; Layout, warning, enabled by default, with a code fix.
   - Message: "Anonymous method opening brace should be on its own line, aligned with the anonymous method anchor."
   - RH5205 stays unchanged: a lambda's brace on the arrow's line (`() => {`) is still not reported.
   - Anchor: `async`, otherwise `delegate`, also behind `static`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Anchor of a `static` anonymous method: `delegate` (text) or `static` (example of the issue's comment) | `delegate` | FMT-INDENT-031 is unchanged and states it; the maintainer decided it (`sdd/changes/2026-11/lambda-paren-hole-break.md`, answers 4 and 6) | an unchanged requirement and a recorded answer demand it | – |
| 2 | Spec author | One-line block on a line of its own below `delegate`, in another column | not reported | answer 2 covers it: it names every block written completely on one line, and its reason (one brace, one diagnostic; RH5417 reports it) gives only this output | follows the answered pattern of answer 2; listed in the PR as input and output | 41d8a32 |
| 3 | Spec author | Code-fix title | "Normalize anonymous method brace alignment" | the counterpart of RH5205's "Normalize statement lambda brace alignment" | the list of visible surfaces names what a fix writes and whether it is offered, not its title; the PR names it | - |
| 4 | Skeptic | Spec corrections: internal choices 1 to 4 of `02-skeptic.md` | all taken | the spec states its boundary by the cause, and Fix All and directives rest on requirements | the outputs follow from the unchanged SHARED-COMMENT-012, SHARED-DIAG-008, and SHARED-FIX-002 | - |
| 5 | Skeptic | Architecture finding: the anchor of an anonymous function has two private owners, and RH5207 would add a copy | change the structure in this run: one method in an existing `Reihitsu.Core` class, read by `LambdaAlignmentContributor`, RH5205, and RH5207 | the narrow way itself adds a copy; about 25 lines moved, no new type, so escalation 9 does not apply | no output changes | - |
| 6 | Skeptic | RH5205's Fix All needs two applications when a second lambda starts on the line of the first one's closing brace | adjacent fix in this run, with a test | small, in the counterpart of the new rule | the unchanged SHARED-FIX-002 demands it | - |
| 7 | Skeptic | The change doc | accepted, with the amendment of decision 4 | no output question is open | every listed change is decided by answers 1 and 2 or an unchanged requirement | - |
| 8 | Spec checker | Its finding on the anchor's wording, and which roles run again after it | repair round 1, routed to the spec author; the cleaner is skipped, the spec checker runs again on the repair | the repair changes Markdown only, so there is nothing to format or build | the rule page is brought in line with answer 2 | - |
| 9 | Repair 1 | The `Why:` of FMT-INDENT-031 says "its own first token", inaccurate behind `static` | corrected in this run by the spec author, continued for it | one phrase, the requirement RH5207 rests on, same mistake as the repaired finding | the reason of a requirement; no normative sentence changes | - |
| 10 | Auditor | Hint: the `Why:` of RH5205-001 says "the lambda's own start", inaccurate behind `static` | left as it is | it predates the run, does not block, and its normative sentence is correct | the reason of a requirement; no output changes | - |

## Follow-up candidates

- `register`: RH5205 does not report a brace behind the last line of a comment that spans lines, in the anchor's column, against SHARED-COMMENT-012 (`02-skeptic.md`). It damages no code and has no corpus hit.

## Next step

Spec author done (41d8a32). Skeptic done (99b798c, proceed, no output question). Spec author amended (86db53d). Tests written (1578827). Implemented (561fefc). Clean (e669c68). Repair round 1 written (78c7038, 2924e0e). Repair confirmed (53488ba). Audit passed (acf78f5). Validator running, then publish (lead.md, section 8); no issue manager, because no candidate is marked `issue`.
