# Lead — rh3106-array-elements

- Issue: thoenissen/Reihitsu#1602 — RH3106: array elements are decided by the target their value reaches. Label `agent-filed`: its goals are proposals.
- Slug: `rh3106-array-elements`
- Branch: `claude/nice-hamilton-56juhl` (designated by the session). Draft PR: thoenissen/Reihitsu#2041.
- Base: `origin/main` at `2857c20`.
- Lane: **behavior change**. Reason: the issue asks for changed analyzer behavior (which anonymous methods in implicitly typed array creations RH3106 reports), removing the deliberate gap that RH3106-003 records; that changes a requirement and production code. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- GitHub access: the GitHub MCP tools are not available in this session. Roles read the issue with `gh api repos/thoenissen/Reihitsu/issues/1602` and `gh api repos/thoenissen/Reihitsu/issues/1602/comments` (read-only).

## Clarifications on the issue (summarized)

- The single issue comment (2026-11-28, under the maintainer's account, headed as a maintainer decision from 1.7.0 planning, but carrying the agent footer — so by `sdd/policy.md`, *Issue intake*, it is treated as agent text, a proposal) narrows the issue: an anonymous method that is an element of an implicitly typed array creation, none of whose other elements gives a delegate type, is never reported, because without its parentheses the array has no element type (CS0826). Example: `new[] { delegate () { } }[0]();` is no longer reported. The original goal "delegate-typed ones are reported and fixed" is dropped. The run is a run of its own.
- Because the comment is a proposal, the visible output change it implies (diagnostics that are reported today stop being reported) goes to the maintainer with the change doc's visible output changes before the test implementer.

## Maintainer answers

Pre-test batch, answered `1A, 2A, 3A`:
1. A — an anonymous method that is an element of `new[] { … }` none of whose other elements gives the array a delegate type is not reported anywhere the array or a value from it goes (invoked, typed local, assignment, argument, `params`, `IEnumerable<Action>`, `new List<Action>(…)`, `.First()`, nested array, a lambda inside an element returning it, `return`). Other side unchanged: another element of a delegate type keeps the report and the fix.
2. A — another anonymous method with a parameter list, or a lambda, as the other element gives the array a delegate type: `var u = new[] { delegate () { }, delegate () { } };` and `var w = new[] { delegate () { }, () => { } };` stay reported and fixed as on `main` (after the first fix the second is no longer reported); `Action[] a = new[] { delegate () { }, delegate () { } };` behaves the same (first reported and fixed, second no longer reported afterwards).
3. A — an array passed to a generic method (`Id(new[] { delegate () { } })`) or to overloads (`Run(Action[])`/`Run(Action<int>[])`) is not reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 7 | After audit 3 | Auditor hint: one doc-comment line is longer than its paragraph's wrap | Leave it | Cosmetic, no rule enforces it; a further edit would need another proof for no gain | Comment layout only | – |
| 6 | Repair round 3 | Auditor #2 hint: a summary says "lambda" where "anonymous function" is exact | Route to the cleaner as a comment fix with a text-only proof | Comment accuracy | Comment only | 33042ae |
| 5 | Repair round 3 | Auditor #3 (low): conditional and switch cases in the position walk no longer change output | Keep them | Last allowed repair round; the walk is covered by tests and removing it carries risk for no output gain | Keeping changes no output | – |
| 4 | Repair round 3 | Auditor #2 (medium): a repair-2 test pins a pre-existing wrong "not reported" (`b ? () => delegate () { } : fs` with a `Func<Action>` branch) | Delete that test; file the probe defect as a follow-up | The code output equals `main`'s; the defect is pre-existing and also outside arrays, so a new mechanism | Output stays as on `main`; no test pins a visible value the spec contradicts | db7d4c2 |
| 3 | Repair round 1 | Cleaner for a change-doc-only repair | Skip the cleaner this round | The repair changes no C# or build file, so there is nothing to format or build | Process only | – |
| 2 | Test implementer | Existing RH3106 test class would exceed the RH2111 line limit | Accept moving the array-element block into a new class `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests` | Keeps the Release build warning-free without a suppression | Test structure only | f79de22 |
| 1 | Start | The issue comment reads as a maintainer decision but carries the agent footer | Treat it as the run's working target (a proposal); confirm the resulting visible change in the output-question batch before tests | `sdd/policy.md`, *Issue intake*: a comment with the agent footer is agent text | The visible change is asked, not decided here | – |

## Follow-up candidates

- From `15-auditor.md`: RH3106 does not report an empty parameter list returned by an anonymous function whose delegate target comes from a conditional's other branch or a switch's other arm, when the whole expression converts to a non-delegate type (e.g. `object x = b ? () => delegate () { } : fs;` with `Func<Action> fs`; also `Delegate x =`, cast to `object`, `Run(object)`, `new object[]`, arrays with `object`/interface elements). Same on `main`. Cause per the auditor: `TakesNaturalType` judges from the probe's converted type.

## Worklist / next step

- Claim done (empty commit, draft PR thoenissen/Reihitsu#2041), `scripts/prepare.sh` passed.
- Spec author done (421e526, `01-spec-author.md`): change doc written; two output questions open for the pre-test batch (accept the visible changes; which other elements give the array a delegate type).
- Skeptic done (e46e545, `02-skeptic.md`): proceed. Unlisted visible changes (typed target with two anonymous methods, lambda/anonymous-method return inside an element, nested arrays, more positions) and spec wording points; one output question (array as argument of a generic or overloaded method). No follow-up candidates.
- Output-question batch sent to the maintainer (pre-test batch): 1 accept the not-reported change incl. the skeptic's unlisted shapes; 2 other anonymous method / lambda as the other element; 3 generic / overloaded argument.
- Answers received (1A, 2A, 3A).
- Spec author amendment done (db5b277, `03-spec-author.md`): spec written, change doc Accepted, no open questions, no follow-up candidates.
- Test implementer done (f79de22, dff581e, `04-test-implementer.md`): tests written; 38 fail on the unchanged code for the right reason. No follow-up candidates.
- Implementer done (aef3929, 5027aea, `05-implementer.md`): tests pass (analyzer 12924/12924). Production: one analyzer file, +110/-1, no new type. Noted untested shape: conditional branch inside an array element.
- Cleaner done (6a90dff, `06-cleaner.md`): clean; removed an unused private parameter (S1172); Release build 0 warnings.
- Spec checker done (937619d, `07-spec-checker.md`): findings — 1 minor (change doc line 28 says "not built yet"). Repair round 1: spec author fixes the change doc text; cleaner skipped for this round (no C# or build file changes), then spec checker again.
- Repair round 1 spec author done (a476b7b, `08-spec-author.md`).
- Spec checker after repair 1 (0e4509f, `09-spec-checker.md`): consistent. main up to date, build green.
- Auditor (72155ea, `10-auditor.md`, audited df40bf7, base 2857c20): findings — #1 high, PR-introduced: an element with its own delegate type (conditional/switch with delegate branch, lambda with declared or fixed return) in an array of object/Delegate/interface element type is no longer reported; main reports and fixes it. Same requirement (RH3106-003); nothing visible in question (restores main).
- Repair round 2: test implementer (tests per family + null-branch case), then implementer, cleaner, spec checker, auditor on the repair, validator.
- Repair 2 test implementer done (8c8d51e, dd9dc90, `11-test-implementer.md`): 20 tests, 13 fail for the right reason.
- Repair 2 implementer done (b8e3947, 185716a, `12-implementer.md`): tests pass (analyzer 12944/12944); src +142/-1 total, no new type.
- Repair 2 cleaner done (0cf27bb, `13-cleaner.md`): clean.
- Repair 2 spec checker (d6eab80, `14-spec-checker.md`): consistent.
- Repair 2 auditor (4bf23b4, `15-auditor.md`, audited 16ec613): findings — #1 closed; #2 medium (delete one test); #3 low (declined, decision 5); hint (comment wording).
- Repair round 3 (last allowed): test implementer deletes the #2 test; cleaner fixes the summary wording (text-only proof); then spec checker, auditor on the repair, validator.
- Repair 3 test implementer done (db7d4c2, 9265122, `16-test-implementer.md`): test deleted, RH3106 159/159.
- Repair 3 cleaner done (33042ae, `17-cleaner.md`): clean; text-only proof PASS; build 0 warnings.
- Repair 3 spec checker (7ceff45, `18-spec-checker.md`): consistent.
- Repair 3 auditor (39cf216, `19-auditor.md`): **pass**. Audited SHA: 1009c92.
- Validator (ed203b0, `20-validator.md`): pass.
- Next: issue manager (1 candidate), note, delete sdd/work, trigger commit, PR.
