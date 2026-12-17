# Lead — accessor-list-gap-unsupported

- Issue: thoenissen/Reihitsu#2136 — `agent-filed` (goals are proposals). Labels: enhancement, formatter, cli. Milestone 1.8.0.
- Branch: `claude/inspiring-cannon-ibyooz` (designated by the session). Draft PR: thoenissen/Reihitsu#2318.
- Slug: `accessor-list-gap-unsupported`.
- Lane: **behavior-change** — the issue declares a new unsupported shape (a new FMT-UNSUP requirement, a visible output change: the precheck refuses and reports whole files, code fixes are withheld), which needs a change doc and production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if follow-up candidates are marked `issue`. None skipped.

## Intake check

Ran the issue's input (Q, R, S, T, V properties and an indexer, each with a comment between the token before `{` and `{`) through `scripts/format.sh` on `main` at e9b2395: every accessor list is spread over several lines (`{`, `get;`, `set;`, `}` on their own lines; `= 5;` behind `}` for V). The file is reported `Formatted`, not unsupported. **The goal does not hold yet** — the run goes on.

## Maintainer's relevant clarifications

- The issue body states that the maintainer decided, in an earlier run (escalation 10), to declare this shape unsupported in a change of its own, instead of deciding its layout. This is the follow-up that carries that answer.
- Triage comment (agent footer, so agent text, not a clarification): milestone 1.8.0, run after thoenissen/Reihitsu#2122 (now closed), same precheck and FMT-UNSUP spec, each shape in a change of its own.

## Maintainer answers

- (earlier run, carried by the issue) Declare "trivia between the token in front of an accessor list's `{` and the `{`" (properties and indexers) unsupported, in a change of its own. Scope of the answer: the shape as the issue states it; boundary cases the answer does not name stay in question.

- Batch 1, question 1 (scope, this run): **B**, "as recommended". Only the accessor lists the deleted guard served — lists of plain auto accessors (no accessor attribute, no comment or directive inside the list) of properties and indexers — are refused when a comment, directive, or disabled text stands between the token in front of `{` and `{`. Lists with accessor bodies, attributed accessors, get-only bodies, or interior comments stay formatted as today and keep their fixes; events stay formatted. CLI line as shown: `error: <path>(L,C): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.` Withheld fixes on refused code: RH5111, RH5417, RH7101, RH5404, RH5110, chain line-break fixes.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Reason reported for a `#region`/`#endregion` in the gap (today FMT-UNSUP-023 `a region directive inside a member` at the `#region`) | Rare shape: take the spec author's draft — the gap's own reason (FMT-UNSUP-025) wherever FMT-UNSUP-025 refuses the list; listed in the PR's Review notes as Before/After | Rare shape (no corpus hit in `src/` or Scruffy); input already refused today, only the reason text changes | Rare shape, decided by the lead per maintainer.md | (spec author amendment) |
| 2 | skeptic | Where the maintainer's answer is recorded | Cite `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md`, *Decisions*, Item 15 (thoenissen/Reihitsu#1442, first batch, answer C), not the agent-filed issue | Accepted record of the answer | Change-doc text only | (spec author amendment) |
| 3 | skeptic | Change doc section 4 misses withheld fixes RH5404, RH5110, the chain fixes (RH5201, RH5112, attached-part base) | Amend section 4 to list them with before/after; withholding follows SHARED-FIX-010 under the carried answer | Visible change that follows from the declaration; must be listed | Follows the carried answer (declaring implies SHARED-FIX-010) | (spec author amendment) |

| 4 | spec author 03 | RH5417 was in the withheld list shown to the maintainer; under B it is not affected (its fix formats a member with an accessor body, never refused) | Accept: RH5417 not withheld; PR must not list it | Follows from answer B itself; the listed fixes were consequences, not the answer | The answer (B) decides it; RH5417 keeps today's output | b970f1c |
| 5 | implementer 05 | `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndEveryNamedBraceOrBracket` holds `int P⏎// accessor⏎⏎{⏎get;⏎}`, which FMT-UNSUP-025 refuses; the test pins the deleted guard (FC-042) | The test is wrong: the test implementer takes the accessor-list member out of that test's input (the other constructs stay); the refusal of an own-line comment in the gap is covered by the new matrix | Answer B refuses the input; FMT-BLANK-020's examples hold no such member | Answer B decides the output (refused) | (test-implementer repair) |
| 6 | test implementer 06 | No test pins FMT-BLANK-020 for an own-line comment in front of a still-formatted (bodied/attributed) property list's `{` | No test in this run: that output (blank line above the comment) is unchanged by the run and is the registered candidate's shape (deferred entry `doc-comment-between-property-name-and-accessors.md`, sighting) | Out of the run's change; FMT-BLANK-020 stays covered by its other tests | Run does not change that output | 2bc18d8 |

## Follow-up candidates

- Event accessor list with own-line or `/** */` comment in front of `{` gets a blank line above the comment (02-skeptic.md) — `register` (sighting in `doc-comment-between-property-name-and-accessors.md`; rare, no damage, no corpus hit). Under reading B, property lists with bodies too.
- Cleanup: the joined-list condition (two Core predicates) is spelled out in `AccessorListLayout.Apply`, `PrecheckPhase.FindTriviaInFrontOfAccessorList`, and the RH5408 analyzer (09-auditor.md) — `register` (cleanup: a rule stated in more than one place; findings.md).

## Audited SHA

348758c (auditor pass, no findings; handover 1226d76)

## Open worklist / next step

- Spec author done (967619a): change doc `sdd/changes/2026-12/unsupported-accessor-list-gap.md` (Draft), FMT-UNSUP-025. Lane check: confirmed.
- Pending output questions for the batch before the test implementer: (1) scope — every property/indexer accessor list (bodies, attributes, get-only, directive) vs. only auto-accessor lists FMT-BREAK-024 joins; (2) the CLI reason text; events excluded shown as neighbour. Sections 1 and 4 of the change doc follow from the carried answer.
- Skeptic done (ab115f0): verdict output question — scope reading A (every property/indexer list, the draft) vs. B (only the auto-accessor lists the deleted guard served; recommended by skeptic).
- Batch 1 answered: B.
- Spec author follow-up done (b970f1c): FMT-UNSUP-025 narrowed to answer B; FMT-STRUCT-015 and SHARED-GETONLY-003/007 reverted; change doc Accepted, decisions 1–3 carried out. Lane check after push.
- Test implementer done (48c7acb): tests written; new tests fail for the right reason, others pass.
- Implementer done (55cf9ca): verdict test disputed (decision 5); everything else passes.
- Test implementer repair done (2bc18d8): formatter 9673/9673.
- Cleaner done (42230f9): clean, Release 0 warnings.
- Spec checker done (7d58e2f): consistent, no findings.
- Auditor done (1226d76): pass.
- Next: validator (10-validator.md); then note, register entries (sighting + correct *Output today* in `doc-comment-between-property-name-and-accessors.md`; new cleanup entry), delete sdd/work, trigger commit, PR. No `issue` candidates, so no issue manager.
- After the answer: one spec-author follow-up (fresh — spec author is large) carrying the answer plus decisions 1–3; then status Accepted; then the test implementer.
- Follow-up candidate: event list with own-line or `/** */` comment in the gap gets a blank line above it — sighting for `squad/deferred/doc-comment-between-property-name-and-accessors.md` (rare, no damage, no corpus hit) → `register`; that entry's *Output today* needs correcting.
