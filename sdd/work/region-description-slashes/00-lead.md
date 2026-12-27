# Lead state — region-description-slashes

- Issue: thoenissen/Reihitsu#2522 (`agent-filed`, milestone 1.11.0). Its one comment carries the agent footer: placement information only, no maintainer clarification.
- PR: #2525 (draft). Branch: `claude/keen-fermi-v6e0rs`. Base: `d8b2b03`.
- Lane: bug-fix — an observed output differs from the unchanged requirements FMT-REGION-002, FMT-REGION-007, and FMT-REGION-008.
- Roles run: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author (no clarification needed so far).
- Intake check: the goal does not hold yet. `scripts/format.sh` on the issue's input, in a compiled and in an uncompiled branch, writes a bare `#region` and keeps `#endregion // Fields of the type`.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Is a spec change or a change doc needed? | No; the spec author stays skipped | SHARED-REGDESC-001 and FMT-REGION-002, -007, -008 state each output for the shape | Unchanged requirements give exactly one output | - |
| 2 | Skeptic | Refuse the rare class instead of reading the text? | Read the text | The refusal needs the same check, contradicts FMT-REGION-002 and -007, and keeps RH7301's false report | Unchanged requirements demand the output | - |
| 3 | Skeptic (architecture finding) | `GetRegionDescription` and `GetEndRegionText` read the same kind of text differently | One reader for both, when every description and text that is read correctly today keeps its result (`#region <U+FEFF>Name` included) and it stays within a few lines; otherwise a narrow fix, and the shared reader goes to the register as a cleanup | Both are in the class the run changes. Outcome: the condition does not hold (U+FEFF), so the narrow fix was made | No output beyond the issue's shape changes | 912c601 |
| 4 | Skeptic | Kind of the trivia `BuildRegionTrivia` writes | Unchanged | No later phase reads it | The text is the same | - |
| 5 | Auditor (hint 3) | The `Why` of SHARED-REGDESC-001 calls region text a preprocessing message, which is untrue for text that starts with `//` | Correct the text in this run; docs only, proven text-only against the audited SHA | The statement contradicts what the changed method reads | The requirement does not change | e098931 |

## Follow-up candidates

- `register`, cleanup (`03-implementer.md`): `GetRegionDescription` and `GetEndRegionText` read the text behind the keyword in two ways; one reader would change the result for U+FEFF on one side.
- `register` (`01-skeptic.md`): RH3201 reports `#region //` as an empty comment and its fix removes the `//`. No corpus hit; it removes only the textless `//` the rule is about. Passes no filter condition.

## State

- Audited SHA: ee3a3c3e7b1ddc557083379a6776b8a185da2fb6 (pass, `06-auditor.md`). Text correction done in e098931, proven text-only against it. Next: validator (`08-validator.md`), then publish.
- The PR names the changed diagnostics of RH7301, RH7306, RH7308, RH7311, and the changed message text of RH7309.
