Role: spec checker
Commit: b153d23
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2027-01/type-closing-brace-semicolon.md`: header `Affected requirements`, `What` ("Not changed: ..."), `Visible output changes` | The change doc says the RH5404 result is the only changed result of an existing code fix and calls RH5110-003 "wording only". The RH5110 fix result changes too: on an extension block with constraint clauses below a conditional directive, where the body is laid out and only whitespace stands in front of the semicolon, the semicolon now stays. RH5110-003 (*The semicolon behind a body that is laid out*) already says so, and `main` states "the semicolon goes". "Wording only" is also wrong for RH5404-004, whose result the same doc lists as changed. | spec author |
| 2 | 1 | Same doc, *The formatter keeps the semicolon of an extension block below a conditional directive*, last two sentences | The changed RH5404 result is described in prose only. The input has no conditional directive and no before and after output, but `sdd/README.md` (*Change docs*) lists each change as input with output before and after. The RH5110 change of finding 1 needs the same form. | spec author |

Observed for finding 1, with `scripts/apply-fix.sh RH5110` on this branch (LF and CRLF, `fixed`), in a build without `X`:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension<T>(T value) where T : class
{
        public int P => 1; };
}
```

The fix keeps `};` behind the body. The result on `main` was not run; it follows from `main`'s `KeepsSemicolonBehindClosingBrace`, which has no condition for this input, and from `main`'s RH5110-003.

Neither finding puts an output in question: the semicolon stays for a rare input class, as decision 1 of `00-lead.md` settles. No code or test changes for them.

## Checked
1. Change doc exactly when required: required, present, `Accepted`, no task list, the maintainer's answers are in `Decisions`; the formatter change is decided by the rare-class rule. Findings 1, 2.
2. Specs match the diff: analyzer, code fix, and helper match RH3108-001 to -007 and FMT-STRUCT-031; no requirement contradicts the diff. Change doc: finding 1.
3. IDs: ok (RH3108-001 to -007 new, sorted in the ledger, none removed; architecture tests pass).
4. Code owners: ok (both new types exist and are in the spec header and the index; no owner changed elsewhere).
5. User documentation: ok (`documentation/rules/RH3108.md` follows `create-rule-doc`, matches the spec, Clarity range fits, footer present; its correction is what the fix writes, covered by the implementer's SelfHosting run).
6. Open questions: ok (questions 1 to 5 and the skeptic's question are answered and recorded; no open one; no follow-up candidate).
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok (the added tests' tags match the `Tests` table; every requirement under `Examples for the tests` is tagged).
9. Nothing left behind: ok (only this run's `sdd/work/` folder).

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
