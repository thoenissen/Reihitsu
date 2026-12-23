# Run `issues-1349-1710-rh8306`

- Branch: `claude/issues-1349-1710-rh8306-indexers-partial-properties`; pull request: thoenissen/Reihitsu#2459 (draft, the claim).
- Lane: behavior change.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a follow-up candidate is marked `issue`. None skipped.

## thoenissen/Reihitsu#1349

- `agent-filed`: yes; its goals are proposals.
- Lane reason: it requests new diagnostics (indexers), a visible output change.
- Intake check, `scripts/apply-fix.sh --diagnostics-only RH8306` on `main` (dedcf31), LF and CRLF: an indexer with `<summary>Value.</summary>` is not reported; the same summary on a property is. The goal does not hold yet.
- The decision the issue cites (#912, round 8, item 14; #1311 Q4) is on record only in comments that carry the agent footer, and in no change doc. By `sdd/policy.md`, *Issue intake*, that is a proposal, not a maintainer answer; the reporting of indexers is therefore asked with the first batch of output questions.

## thoenissen/Reihitsu#1710

- `agent-filed`: yes; its goals are proposals. The issue names an output question.
- Lane reason: it requests an additional diagnostic, a visible output change that departs from RH8306-001.
- Intake check, same command: for a partial property whose two parts both have a summary that reads as a sentence, only the defining part's summary is reported. The goal does not hold yet.

## Maintainer answers

First batch (questions 1 to 3 of `01-spec-author.md`); the maintainer answered all three as recommended:

- **1A** — an indexer is judged exactly like a property.
- **2A** — title and message become `Property or indexer summary must use a noun phrase instead of a sentence`, for properties too, also on the rule page and in the package's rule list.
- **3A** — each part of a partial property or partial indexer is judged on its own; every summary of a part that reads as a sentence is reported. A part in generated code still gets no diagnostic.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The session does not offer the role definitions of `.claude/agents/` as subagent types | Each role runs as a general-purpose agent that follows its role file, with the model, effort, and tool list its definition names | The roles stay separate agents with their own handovers; only the launcher differs | Process only | – |
| 2 | Spec author | The role definitions became available as subagent types after the first spawn | Every later spawn uses its `subagent_type`; row 1 holds for the first spec-author spawn only | The process asks for it | Process only | – |
| 3 | Skeptic | RH8306-001 says the type of a partial member is the same for both parts; `partial dynamic` with `partial object` disproves it | Correct the sentence | It is false (`03-skeptic.md`, finding 1) | Wording only; no output changes | a11ba7a |
| 4 | Skeptic | SHARED-DIAG-004's second paragraph can be read as a complete list of rules | Correct the wording | Cheap in the same amendment (finding 2) | Wording only | a11ba7a |
| 5 | Skeptic | #1349 lists `Gets the value at the index.` on an indexer as valid | Drop that goal; `Closes` stays; the PR states the difference | It contradicts the issue's first instance | Answer 1A decides it | – |
| 6 | Skeptic | Accept the change doc | Accepted once the amendment of rows 3 and 4 is written | Every listed visible change is answered by 1A to 3A | Answered | a11ba7a |

## Follow-up candidates

- `register` (cleanup: private duplicate of a check): `IsBooleanType` in the RH8306 analyzer and `IsBooleanOrNullableBoolean` in `CognitiveComplexityWalker` are the same `bool`/`bool?` check (`06-implementer.md`).

## State

- The run continues in a second session; the first spec-author spawn ran in the first one, so `scripts/usage.sh` may not show it (state this in the run's note).
- Audited SHA: 4596b14b40705327818d2b075a1ee29bce69eebd, `pass`, no findings (`09-auditor.md`).
- Last step finished: auditor.
- Next step: validator (`10-validator.md`), then publish (`squad/lead.md`, section 8). No issue manager: no candidate is marked `issue`.
