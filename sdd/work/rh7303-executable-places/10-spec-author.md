Role: spec author
Commit: 54ff057
Verdict: spec written

Decision 20 is carried out. The change doc gains change 21 and a `What` bullet. No sentence of the change doc or of the spec diff called the report of an `#endregion` that no `#region` opens unchanged. The specs did not state the case clearly: RH7303-001 reached it only through "each directive on its own", and no requirement withheld the fix for a directive without a partner. Both are stated now.

## Changed requirements
- RH7303-001 — A region directive inside an element is reported — clarified: a directive without a partner is reported too, with an example. An `#endregion` in a branch of an `#if` has none when its `#region` stands outside that branch.
- RH7303-005 — The fix is withheld for a region that reaches between declarations or lacks a directive — clarified: no fix for a directive without a partner, with an example; the title names it.

## Examples for the tests
RH7303-001 (the `#endregion` example), RH7303-005 (the example without partners). The implementation already gives both. Not looked up: whether a test covers an `#endregion` in a branch of an `#if` whose `#region` stands outside it.

## Examples checked
`scripts/apply-fix.sh` refuses these inputs as `parse-error`, because they do not compile. A throwaway program outside the repository ran the RH7303 analyzer and fix provider of `origin/main` and of this branch on them, each from its own worktree; both worktrees and the program are removed.
- Change 21: `main` 0 diagnostics; the branch 3, no fix, none on the last directive. Parsed only, CS1028 four times.
- RH7303-001: `main` 0; the branch 1, no fix. Parsed only, CS1028 twice.
- RH7303-005: `main` 1 (the `#region`); the branch 2, no fix. Parsed only, CS1028 and CS1038.
- `#endregion` in front of a top-level statement: `main` 0; the branch 1, no fix. Behind the last type of that file: not reported by either.
- `#endregion` in an `#if true` and in an `#if false` branch, its `#region` outside: `main` reports the `#region` only; the branch all three, no fix. CS1027 for each `#endregion`.
- `#region` that nothing closes, in a block body and in front of a top-level statement: both report it, no fix. In an expression body: the branch only, no fix.

The architecture tests were not run, as instructed; no requirement ID, `Uses` row, or code owner was added or removed.

## Output questions
_None._

## Internal choices
- RH7303-005 is extended instead of adding a requirement: the reason is the same, only one of the region's two directives is there to remove. Alternative: a new RH7303-007.
- The change is appended as number 21, so the numbers other texts refer to stay.
- The rule page is unchanged: the case is a corner case in code that does not compile.

## Follow-up candidates
_None._

For the cleaner: building the committed branch printed IDE0005 in `PrecheckPhase.RegionInsideMember.cs` (line 2) and S3267 in the RH7303 and RH7310 code-fix providers (lines 134 and 114).

The prompt carried no intended fix and no hoped-for verdict.
