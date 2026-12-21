Role: spec checker
Commit: d9f50aeff85d1576f1d77fda1b99bf1eacd28dc0
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH3002.md`, *Non-goals*, new bullet, second sentence | The bullet says the parse is of the code "without that pair and the reported pairs inside it". `ParsesAsWrittenWithoutParentheses` removes an inner reported pair only when `IsFixable` holds; a reported inner pair with a comment or a directive inside it stays in the parsed code. Its own doc comment says "every reported pair inside them that the code fix removes". Input `s = ((/* c */ a));` (`a`, `s` of type `dynamic`): both pairs are reported (run: `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF), so by the spec sentence the check of the outer pair parses `s = /* c */ a;`; by the code it parses `s = (/* c */ a);` (read, the rewritten root was not observed). | spec author |

## Checked
1. Change doc: ok. No requirement or behavior changes, none added.
2. Specs match the diff: 1. The other statements of the new bullet and of the two comments held against the code:
   - `for (await (task); ; )`: not reported (run, `apply-fix.sh`); `for (await task; ; )` parses as a `ForStatement` with a declaration `await task` and no initializer (run, Roslyn parse outside the repository). That the guards alone report it was not rerun.
   - Growth per check and quadratic total for one list: read against `GetOnlyChangedChildNode` and `OnSyntaxTree`; the timings in 01 were not rerun, their two programs were read and measure what the tables name.
   - "Only the innermost member declaration ... that is not a namespace, or the whole root": read against the loop in `ParsesAsWritten`; holds.
   - "The parser can reuse parts of the original tree": holds as worded.
   - "One parse for several pairs shows whether they can all go together, not whether each can go alone": holds logically; no input was built where the two differ.
3. IDs: ok, none added.
4. Code owners: ok, header unchanged; architecture run below.
5. User documentation: ok. `documentation/rules/RH3002.md` is unaffected, what is reported and fixed is unchanged.
6. Open questions: ok. No output question; the one follow-up candidate is under `Follow-up candidates` in `00-lead.md`.
7. Coverage: ok. No new requirement. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331`.
8. Requirement tags: ok, the diff adds no test.
9. Leftovers: ok, `sdd/work/` holds only the folder of this run.

Also run: `scripts/verify-text-only.sh --base origin/main`: `TEXT-ONLY PROOF: PASS`. `scripts/lane-check.sh docs`: `confirmed`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.
