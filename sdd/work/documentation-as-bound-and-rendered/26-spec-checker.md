Role: spec checker
Commit: 3c89412
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The full check covered the changes since 695d889; the change doc was compared with `origin/main...HEAD`.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `RH8101`, `RH8108`, `RH8306` analyzers (by the same cause `RH8032`, `RH8033`, not run) against SHARED-DIAG-001; change doc, entries 1 and 4 and the decision *An element without text in a part marked `[GeneratedCode]`* | The run adds reports inside a part of a partial type marked `[GeneratedCode]`, which SHARED-DIAG-001 forbids. The correction of rows 17 and 18 covers only "an element without text" in the five text rules, so what entries 1 and 4 newly report still appears in a marked part, and the change doc does not say so (entry 7 says it for entries 2, 3, and 5 only). Row 17's own floor, "only the reports the run added go", is not met. The follow-up candidate in `00-lead.md` about other rules in marked parts does not cover reports this run adds | implementer and test implementer (the lead decides; the change doc then follows, spec author) |

Observed for finding 1 with a scratch program (removed) on the Release assemblies of this head, in a marked part next to a hand-written one, no compile errors:

```csharp
using System.CodeDom.Compiler;

/// <summary>Service</summary>
public partial class Service { }

[GeneratedCode("Generator", "1.0")]
public partial class Service
{
    /// <summary>Runs</summary>
    /// <PARAM name="value">Value</PARAM>
    public void Casing(int value) { }

    /// <summary>Runs</summary>
    /// <TYPEPARAM name="T">Element</TYPEPARAM>
    public void Generic<T>() { }

    /// <summary>Ge<!-- c -->ts value</summary>
    public int I => 0;
}
```

Reported: RH8101 on `value`, RH8108 on `T`, RH8306 on the summary of `I`. On `main` none of them is, by the *Before* columns of entries 1 and 4 (not run on `main` here).

## Output questions
_None._ An unchanged requirement demands the output.

## Checked
1. Change doc required, present, `Accepted`, no task list, has `Visible output changes` and the decisions behind them: finding 1. Otherwise the list is complete for the whole diff: the changes since 695d889 are the read count (no output change), `cref="@"` (same as `main`: not reported), and entry 7. The finding of `15-spec-checker.md` is resolved (`AE` to `AJ` and the decision of batch 3).
2. Specs match the diff: finding 1. Otherwise ok: the new paragraph of SHARED-DOC-010 on what it does not cover and its `Why:` agree with the code; an `<include>` in an earlier, blank-line separated comment is still reported (probed).
3. IDs: ok; none added, removed, or renumbered since 695d889.
4. Code owners and index: ok; no spec header changed since 695d889.
5. User documentation: ok; no rule page changed or needs to.
6. Open questions routed: ok; no handover since `15` holds an unanswered output question, and the follow-up candidates are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Requirement tags: ok against the tables of `19`, `21`, and `23`. `IncludedDocumentationReadCountTests` carries none; its table names a failure class, not a requirement.
9. Nothing left behind: ok; `sdd/work/` holds only the folder of this run.

For the run's note: the scratch builds of this role ran outside the repository and are not in `timing.log`.
