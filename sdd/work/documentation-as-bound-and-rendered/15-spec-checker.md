Role: spec checker
Commit: 4fc2a54
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The full check covered the changes since 9e3a405; the region changes that `ebec4b8` merged from `main` are not part of `origin/main...HEAD` and were not checked.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2, 6 | SHARED-DOC-010, *The value of an attribute* and its `Why:`; change doc, *Visible output changes* entry 2 and *What counts as text*; `00-lead.md` rows 13 and 15 | A `<paramref>` (and `<typeparamref>`) whose `cref` has nothing behind the prefix is newly reported, but the editor shows the value there: `11-spec-author.md` measured the tooltip `!:` for `<paramref cref=""/>`. The `Why:` and the change doc say the editor shows only what stands behind a `cref` prefix, which that measurement contradicts for these two tags; rows 13 and 15 rest on an empty `<see>` tooltip, so their reason does not reach this case. No maintainer answer, unchanged requirement, or answered pattern gives the output, and it was settled as an internal choice. The change doc shows no `<paramref>` row | spec author (the lead asks question 1, then the doc and `Why:` follow the answer) |

The code and the tests match SHARED-DOC-010 as it is written (`<paramref cref=""/>` and `<paramref cref="T:"/>` are entries of `_contentsWithoutText`). An answer that keeps them unreported also reaches the implementer and the test implementer.

## Output questions

**1 · RH8030 · Element documentation must have summary text — `<paramref>` or `<typeparamref>` with a `cref` that names nothing**

Input:
```csharp
/// <summary><paramref cref=""/></summary>
public class A { }
```

Before (`main`): not reported.

On this branch: RH8030 on `<summary>`. The editor's tooltip reads `!:`.

The same answer holds for `<paramref cref="T:"/>` (tooltip not measured) and for RH8031, RH8104, RH8106, and RH8111. The list is complete. The neighbour `<see cref=""/>`, whose tooltip is empty, is reported in either case.

## Checked
1. Change doc required, present, `Accepted`, no task list, has `Visible output changes`: finding 1. The finding of `10-spec-checker.md` is resolved (entry 2, `extension` blocks of `int` and `long`). Apart from finding 1, the rule and core diffs of `src/` against `origin/main` showed no visible change that the list and its decisions leave out.
2. Specs match the diff: finding 1 (the `Why:` of SHARED-DOC-010). Otherwise ok: the attribute bullet and the new examples agree with `DocumentationText`, and the `extension(decimal)` example with RH8031-001.
3. IDs: ok. RH8030-003 is the only new ID; none added since 9e3a405.
4. Code owners and index: ok.
5. User documentation: ok; no rule page changed or needs to, and no code since 9e3a405 changes what a page says.
6. Open questions routed: finding 1. `13-implementer.md`'s `cref` outside the basic plane is row 16 of `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Requirement tags: ok. The new method `VerifySummaryWithContentButWithoutTextThatAnotherElementBringsIn` carries the three tags of the table in `12-test-implementer.md`; the other changes extend tagged tests.
9. Nothing left behind: ok; `sdd/work/` holds only the folder of this run.
