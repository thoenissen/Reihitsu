Role: spec author
Commit: 6a9f63c37a5e318584427f639b74965441e90641
Verdict: change doc written

## Changed requirements

- RH5419-003 — The fix puts the indexer on one line — changed: the fix formats the indexer through the formatter alone and removes no line break by an edit of its own; the parameter list is joined where FMT-BREAK-058 joins it. The old `Why:` sentence about the fix joining more than the formatter is gone.
- RH5419-004 — The fix is withheld where the indexer cannot be put on one line — changed: the measure "laid out as RH5419-003 states, the code from the first token behind the attribute lists through the `;` would still span several lines" is now the first sentence and the whole boundary for the parameter list; a list the formatter keeps on several lines (FMT-BREAK-058) is named as a cause, with both sides of "a parameter spans lines" (a kept line break inside it withholds; one the formatter joins does not). The separate MUST about a comment, directive, or disabled text inside the list became an explanation of that cause; the outcome for those inputs is unchanged. Two examples added.
- SHARED-DIAG-010 — RH5419 exception text — changed (normative sentence and `Why:`): the fix and the formatter now draw the same boundary.
- FMT-BREAK-058 — `Why:` only — changed: no longer describes the fix joining more than the formatter.
- RH5419 spec, non-goal on FMT-BREAK-058 — adds that the fix is withheld for such a list.
- No requirement ID added or retired; `requirement-ids.txt`, `Uses` rows, and code owners unchanged. `scripts/test.sh --project architecture`: 282 passed.
- Change doc: `sdd/changes/2026-12/rh5419-fix-follows-formatter.md` (Status: Draft; its `Decisions` section awaits the maintainer's answer).
- Rule page `documentation/rules/RH5419.md` left alone: the change withholds a fix for a rare class, which `general-notes.md` already covers.

## Examples for the tests

- RH5419-004 — new example "a parameter that spans lines through a line break the formatter keeps" (four indexers: binary wrap, tuple type, attribute list over several lines, conditional wrap; reported, no fix).
- RH5419-004 — new example "a line break inside a parameter that the formatter joins does not withhold the fix" (member access `byte⏎.MaxValue`, type/name `uint⏎a`; before/after).
- RH5419-003 — existing main example (unchanged; its results equal the formatter's output).

Existing tests that may assert the old behavior were not searched exhaustively: the test implementer checks `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests` and `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests` for a fixed result that joins a parameter spanning lines. `rg "= 1 \+|\(int X"` in the analyzer test file found none.

## Examples checked

Fixtures in `/tmp/sa2141/ex/{in,out}` (example inputs and outputs) and `/tmp/sa2141/fix` (12-shape sweep).

- RH5419-004, new withheld example: `scripts/apply-fix.sh --diagnostics-only RH5419` — 4 diagnostics, one per indexer. `scripts/apply-fix.sh RH5419` on today's code — fixed, joining each list onto one line (the change doc's *before*). `scripts/format.sh` (twice, idempotent) — the formatter keeps all four lists one parameter per line, so under the changed RH5419-003 the formatted indexer spans lines and RH5419-004 withholds the fix. `scripts/compile-fixture.sh` — compiles.
- RH5419-004, new offered example: `apply-fix.sh` — 2 diagnostics, fixed; diff equals the example's output. `format.sh` twice — equals the example's output (apart from the final newline the cleanup phase removes) and is idempotent. Input and output compile.
- RH5419-003, main example: `apply-fix.sh` — 6 diagnostics, fixed to the example's output; `format.sh` twice on the input gives the same output, so formatting through the formatter alone keeps this result. Input and output compile.
- Sweep of 12 parameter shapes (`/tmp/sa2141/fix`): the fix's result and the formatter's output differ exactly for a binary wrap (twice), a parenthesized binary wrap, a conditional wrap, a tuple type over several lines, and an attribute list over several lines; they agree for `byte⏎.MaxValue`, `uint⏎a`, `int b =⏎1`, `Dictionary<int,⏎int>`, `default(⏎int)`, and a plain wrapped list.

## Output questions

**RH5419 · Expression style get-only indexers should be single lined — a parameter that spans lines**

This is the change doc's one visible output change; it is the issue's own question (option B "move the formatter's boundary" is already rejected by the maintainer in `sdd/changes/2026-12/indexer-parameter-list-join.md`, so it is not offered again).

Input:
```csharp
class C
{
    int this[int a,
             int b = 1 +
                     2] => a;

    int this[long a, (int X,
                      int Y) b] => 1;
}
```

Before (`main`): reported; the fix gives
```csharp
class C
{
    int this[int a, int b = 1 + 2] => a;

    int this[long a, (int X, int Y) b] => 1;
}
```

After, A (recommended): still reported; no fix offered; the code stays as written.

After, B: unchanged from before.

Neighbouring shape on the other side of the boundary, the same under A and B — reported, and the fix gives `int this[byte a, byte b = byte.MaxValue] => 1;` for:
```csharp
class C
{
    int this[byte a, byte b = byte
                 .MaxValue] => 1;
}
```

Why A: the fix then never writes a layout that the formatter would not give the same brackets.

Requirement IDs: RH5419-003, RH5419-004, SHARED-DIAG-010, FMT-BREAK-058. The spec diff is written on A.

## Internal choices

- No new requirement ID: RH5419-003 and RH5419-004 are changed in place, because the decision ("the fix's layout is the formatter's; withheld where that is not one line") is the same decision those two requirements already own. Alternative: retire them and add new IDs — more churn, no gain.
- The comment/directive/disabled-text guard inside the list is no longer a requirement of its own; it is named as one cause of a list the formatter keeps (FMT-BREAK-058), so the boundary is stated once, by its cause. Every input it covered keeps its outcome. Alternative: keep it as a separate MUST — it would restate FMT-BREAK-058's condition as a second boundary.
- The rule page stays unchanged (withheld fix in a rare class).

## Follow-up candidates

_None._ `LineBreakTriviaUtilities.JoinGaps` is used by no other code fix (`rg JoinGaps src/Reihitsu.Analyzer.CodeFixes`), so no other fix has a join of its own to align.

The lead's prompt carried no intended fix or suspected cause; the issue's option A is a proposal, written up here as the recommendation of the output question, not taken as decided.
