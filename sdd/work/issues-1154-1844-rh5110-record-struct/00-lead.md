# Lead — RH5110 record struct constraint clauses

- Slug: `issues-1154-1844-rh5110-record-struct`
- Branch: `claude/focused-mccarthy-ye36jt` (designated by the session); draft PR thoenissen/Reihitsu#2537; base `c2cfb76`
- Lane: **behavior-change** for both issues: RH5110 gains diagnostics on a construct its spec does not list, so a change doc is required.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only when a candidate is marked `issue`. None skipped.

## thoenissen/Reihitsu#1154

- `agent-filed`: yes. Goals are proposals.
- Intake check (`scripts/apply-fix.sh RH5110`, `scripts/format.sh` on `main`): goal does not hold. `record struct R<T> where T : class;` (also with a brace body) gives no diagnostic; the same clause on `record R<T>` is reported and fixed. The formatter moves the clause to its own line. The form with the clause already on its own line is not reported.

## thoenissen/Reihitsu#1844

- `agent-filed`: yes. Goals are proposals.
- Asks for the same change as thoenissen/Reihitsu#1154 and states it as an output question; same intake result.

## Clarifications

- `sdd/README.md`, section P11, names this exact input as RH5110's own gap and a behavior change of RH5110.
- The issue text and comments that attribute a decision to the maintainer carry the agent footer or the `agent-filed` label.

## Maintainer answers

- Output question 1 (both issues, `01-spec-author.md`): **A**. The maintainer's words: "report record structs like the other types".

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | How RH5110-001 names what it covers | By its cause (the declaration owns constraint clauses), with the kinds as explanation | RH5108-001 does so; a list misses the next kind | The skeptic enumerated every owner kind: the record struct is the only one missing, so both wordings give the same reports | `4748fc9` |
| 2 | Skeptic | Kind list repeated in the `Why:` of FMT-BREAK-023 | Replace it by a pointer to RH5110-001 | One statement of the rule | `Why:` text only | `4748fc9` |
| 3 | Skeptic | The same `Why:` is false behind the closing line of a multi-line comment (FMT-UNSUP-026) | Correct it in this run | The run edits that sentence | `Why:` text only | `4748fc9` |
| 4 | Skeptic | Rule page edit asked by thoenissen/Reihitsu#1844 | Dropped | The page names no declaration kinds and stays true | The page does not change | none |
| 5 | Spec checker | Cleaner in repair round 1 | Skipped | The repair changes one Markdown file; there is nothing to format or build | Change-doc text only | none |
| 6 | Auditor | The new test file has no byte order mark | Left as it is | Nothing enforces it and 663 tracked C# files have none | File encoding only | none |

## Follow-up candidates

_None yet._

## State

Spec author (`3ebe427`, `4748fc9`), skeptic (`48670d6`, proceed), output question 1 (A) done; change doc accepted. Test implementer done (`64d559c`, 22 failing tests). Implementer done (`ccdb4df`). Cleaner clean (`a092630`). Spec checker: one minor finding (`07`). Repair round 1 repaired (`ee42532`). Spec checker consistent (`64e0f39`). Auditor pass, no findings (audited SHA `5a64c5a6d604462dfe8bad80d733c64f6a2a26c1`). Next step: validator (`11`), then publish.
