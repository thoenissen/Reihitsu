Role: spec checker
Commit: cd96b6fd575ea4c071a4a72e0abcdd83b1c9cf60
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH8203.md` (RH8203-001) or SHARED-DOC-020 / SHARED-DIAG-004; change doc, `Affected requirements` | No requirement states the RH8203 behavior the diff changes and the maintainer chose in batch 2: a part gets the verdict of a declaration in one part with the same documentation comments, also with content the compiler ignores, more than one `<inheritdoc>`, or malformed XML. RH8203-001 covers none of these, SHARED-DOC-020 covers only rules that require an element, and SHARED-DIAG-004 says only that each part is judged on its own. The answer stands only in the change doc, so a later change that undid it would break no spec. `PartialMemberInheritdocTests` leaves the tests of these cases untagged for that reason | spec author; then test implementer (tags) |
| 2 | 1, 2 | Change doc, `Visible output changes`; SHARED-DOC-020 (coverage: well-formed XML only) | The diff adds reports of the rules that require an element on a defining part whose comment is malformed XML. The change doc does not list it, no requirement states it, and `00-lead.md` records no decision or answer for it. Its `What` reads the other way: a defining part whose comment "has every required element is no longer reported". Run below | spec author (change doc, and a requirement if it is to be stated); lead records the pattern or answer it follows |

### Finding 2, run

`scripts/apply-fix.sh --diagnostics-only RH8101` and `RH8108`, LF and CRLF alike; `main` is a detached worktree of `origin/main` (2ad336e2).

```csharp
/// <summary>Service</summary>
public partial class C
{
    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Run<T>(int value);

    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Run<T>(int value) => 0;
}
```

| Defining part | `main` | Head |
|---|---|---|
| RH8101 on `value` | not reported | reported |
| RH8108 on `T` | not reported | reported |

A declaration in one part with the first comment is reported on both builds. RH8105 reports nothing on either.

## Checked
1. Change doc: finding 2. Otherwise ok: required, `Accepted`, no task list, has `Visible output changes`; `Decisions` holds the three maintainer answers and the pattern for the separator case. The mapping of `One` to `Five` in `00-lead.md` agrees with the directions shown in the RH8203 sections.
2. Specs match the diff: findings 1 and 2. No requirement found that contradicts the diff.
3. IDs: ok. SHARED-DOC-020 is the next free number and sorted in the ledger, checked against the merged `main`.
4. Code owners: ok. No owner added, renamed, or removed; `SpecConsistencyTests` is in the architecture run.
5. User documentation: ok. No rule page changed; the partial wording of `RH8108.md` is about partial types, which the run does not change.
6. Open questions: ok. The questions of 01, 02, 09, and 12 are answered; 14, 16, and 18 raise none; the primary-constructor candidate is under `Follow-up candidates`. The case of finding 2 was raised by no role.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
8. Test tags: ok. The tags of both test classes match the `Tests` tables of 04, 10, 13, 15, and 17; SHARED-DOC-020 and RH8101-001 are tagged.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder; the timing log is ignored.

`scripts/lane-check.sh behavior-change`: confirmed.
