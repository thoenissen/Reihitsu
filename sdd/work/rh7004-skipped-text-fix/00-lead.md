# Lead — rh7004-skipped-text-fix

- Issue: thoenissen/Reihitsu#2576 (`agent-filed`; goals are proposals). Its one comment is agent text about the milestone order, not a maintainer clarification.
- Branch: `claude/issue-2576-rh7004-skipped-text-fix`; draft PR #2580; base `80f77a3`.
- Intake check: the goal does not hold yet. `scripts/apply-fix.sh RH7004` reports `invalid-result` under LF and CRLF for the issue's input and for the same input with `]`.
- Lane: `bug-fix` — the difference is between the code and the unchanged requirement SHARED-FIX-003.
- Roles: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. The spec author runs after the skeptic, for the clarification of decision 2 only.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Where the boundary of the refusal runs | The fix is withheld when the trivia of any token of the using declaration, the trailing trivia of its `;` included, holds text the parser skips; it stays offered for skipped text in front of the declaration and between or behind the moved statements | It is the cause the failing cells share; separating the harmless cells would model the parser | SHARED-FIX-003 demands the failing cells; the harmless cells inside the boundary are a refusal for a rare input class | 332784f |
| 2 | Skeptic | Whether the RH7004 spec records the refusal | Yes: one clarifying requirement, no change doc; the spec author runs for it | `sdd/policy.md`, *Code-fix coverage*, asks for the gap in the rule's spec | It writes down what decision 1 and SHARED-FIX-003 give | 5f5c072 |
| 3 | Skeptic | Whether the tests cover only the issue's one input | No: cells 1 to 10 of `01-skeptic.md` | The issue's "Done when" is narrower than the class | No output changes by it | 1c4f44a |
| 4 | Spec author | Whether the skeptic runs again on RH7004-009 | No; the spec checker checks the text | It states the boundary the skeptic recommended and examined, and the spec author ran its examples | No output changes by it | 5f5c072 |
| 5 | Implementer | Disputed test `FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText` | The test's way of verifying changes, its source and expected text stay; a fresh test implementer does it, since the first one is large | The expected text is the Fix All example of RH7004-009; the helper applies single fixes to the first diagnostic in document order, which that requirement withholds | The asserted output is unchanged | 100d3b0 |
| 6 | Spec checker | Finding 1: RH7004-009 says more about skipped text outside the declaration than it decides | Repair round 1, spec author only: the sentence is brought back to what this requirement decides; the input of the finding stays the `register` candidate and is not specified. The cleaner is skipped, since no C# or build file changes | The withheld fix in that input comes from another condition and damages nothing | The code is unchanged, so no output changes | cb45a09 |
| 7 | Spec checker | Finding of `09`: the Fix All paragraph still promises a correction outside the examples | Repair round 2, spec author only, same class as decision 6: the paragraph states only what withholds a fix; every sentence of the requirement is read for such a promise. Cleaner skipped again | As decision 6 | The code is unchanged, so no output changes | 4f88591 |
| 8 | Auditor | Finding 1: the reason given in the `TryCreateChanges` summary and in `Why:` of RH7004-009 does not hold for every withheld input | Text cleanup, no repair round: the cleaner corrects the code comment, the spec author the sentence of `Why:`; proven with `verify-text-only.sh` against the audited SHA | Both statements are false for a declaration whose block ends on the line of the text | Only explanation changes | pending |

## Follow-up candidates

- `register` — a using declaration inside a lambda loses its RH7004 fix when `#pragma warning restore RH7004` stands in front of the lambda's `{` and the lambda holds `#pragma foo` with a skipped `,` (`03-test-implementer.md`). Damages no user code, no corpus hit: passes no condition of the follow-up filter.
- `register` — the inline look for skipped text in the RH7004 code fix is one more place, over a whole node, for the cleanup entry `squad/deferred/skipped-text-look-copies.md` (`04-implementer.md`).

## State

- Done: claim, intake check, skeptic (`01`, proceed), spec author (`02`, RH7004-009 in 5f5c072), test implementer (`03`, reproduced, 1c4f44a), implementer (`04`, 332784f; one test disputed, decision 5). Decision 5 done (`05`, 100d3b0, class green). Cleaner clean (`06`). Spec checker: one finding (`07`, decision 6). Repair rounds used: 2. Repaired (`08`, cb45a09). Spec checker: one finding (`09`, decision 7). Repaired (`10`, 4f88591). Spec checker consistent (`11`). Auditor: pass, text cleanup (`12`, decision 8). Audited SHA: 5643fb7bccea99bfef55fb0b3b4073869adb1161. Next: cleaner (`13-cleaner.md`) and spec author (`14-spec-author.md`) for decision 8, text-only proof, validator (`15-validator.md`), publish.
