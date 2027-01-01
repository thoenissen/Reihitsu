Role: spec checker
Commit: cc0b07e
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Scope: repair round 3, everything since e04d4f0, on top of the previous check (`19-spec-checker.md`).

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH5309.md`, RH5309-006, the last sentence of the statement; `sdd/changes/2027-01/rh5309-pattern-combinators.md`, *The fix changes only the chain*, the last paragraph | RH5309-006 says that behind "an opening brace or parenthesis with which the chain starts" the closing delimiter gets the column of the `is`. A positional pattern starts with an opening parenthesis, and its `)` gets the column of that `(`, not of the `is` (input and output below). The change-doc sentence also says that formatting the document would give such a parenthesis a line of its own; `scripts/format.sh` leaves the `(` of a positional pattern behind the `is` (FMT-BREAK-022; the RH5309-003 example says the same). | spec author |

Finding 1, input and the output of `scripts/apply-fix.sh RH5309` (LF and CRLF); `scripts/format.sh` on the input gives the same output:

```csharp
class C
{
    void M((int, int) p)
    {
        var a = p is (1,
            2) or
            (3, 4);
    }
}
```

```csharp
class C
{
    void M((int, int) p)
    {
        var a = p is (
                         1,
                         2
                     )
                  or (3, 4);
    }
}
```

Only the text is wrong: the output is the formatter's.

## Checked
1. Change doc: ok. Still `Accepted`, under the merge month, no task list. The two new `Visible output changes` entries repeat the spec's inputs and outputs; their decisions are recorded under `Decisions` (unchanged requirements for the delimiter, withholding for a rare class for the other), and neither is an output question.
2. Specs match the diff: finding 1. Otherwise ok: RH5309-008 states the condition the code fix evaluates (line of the `is` as written and in the output of `FormatNode` without a maximum line length); the analyzer's lazy and cached joined-construct search and `DecideFromParent` change no stated behavior. Probed: a switch expression alone and in a tuple, and a tested expression that spans two lines, get no fix.
3. IDs: ok. The round adds none; the ledger diff against `main` is RH5309-001 to -008.
4. Code owners: ok. No header owner changed; `SpecConsistencyTests` is part of the run under check 7.
5. User documentation: ok. The rule page is unchanged in the round, and the new cases are corner cases the page need not name.
6. Open questions: ok. `21` and `22` raise none and name no follow-up candidate.
7. Coverage and consistency: ok. `scripts/test.sh --project architecture --no-build`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Requirement tags: ok. The added tags agree with the `Tests` table of `22-test-implementer.md`, and each example the spec author named is tagged. `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5309&TestCategory!=Cost"`: 303 passed, 0 failed.
9. Nothing left behind: ok. Only this run's `sdd/work/`.

Probes ran on fixtures in temporary directories. The first `apply-fix.sh` run used a temporary worktree, removed afterwards. A second `apply-fix.sh` run and the `format.sh` run on a fixture were started from this tree by mistake (a failed `cd`); they changed no tracked file, and `apply-fix.sh` may have built its runner's inputs here.
