Role: spec checker
Commit: 3eb6495
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It asked to check that the finding of `26-spec-checker.md` is closed and that the change doc lists every output that differs from `main` in and next to a marked part. Checked: the changes since 0b84865; the change doc against efa8bef.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | Change doc, entry 7 (and the row for merged `long` blocks in entry 3) | A report on a **hand-written** part disappears, and no entry lists it: an extension block without a `<summary>`, merged with a block in a marked part whose `<include>` brings in an empty summary. `main` reports RH8031 on both `extension` keywords, this head reports nothing. Entry 3 says the report moves to the `<include>` element, entry 7 removes that one, and entry 7 ends "The same code on a hand-written part next to a marked one is reported as on any other declaration", which does not tell a reader that the hand-written keyword is no longer reported | spec author |

Input of finding 1 (`empty.xml` is that of entry 3):

```csharp
using System.CodeDom.Compiler;

/// <summary>Text</summary>
public static partial class C
{
    extension(long v) { }                       // main: RH8031; head: not reported
}

[GeneratedCode("g", "1")]
public static partial class C
{
    /// <include file='empty.xml' path='doc/*'/>
    extension(long v) { }                       // main: RH8031; head: not reported
}
```

The same with a hand-written block that holds only `<remarks>`. The behavior follows the specs and answered patterns (an included empty summary counts as a summary like a written one, and a written `<summary></summary>` in the marked block leaves the hand-written one unreported on `main` already; SHARED-DIAG-001 forbids the report on the `<include>`), so no code or spec change is asked.

## The finding of `26-spec-checker.md`
Closed. RH8032, RH8033, RH8101, RH8108, RH8306, and RH8031 on the keyword ask `PartialTypeDocumentation.IsInMarkedPart`; RH8030, RH8104, RH8106, and RH8111 go through `DocumentationText`, which asks it too.

## How the outputs were compared
A scratch harness outside the repository (removed) ran all analyzers of `Reihitsu.Analyzer.dll` of efa8bef and of this head, both built in Release, over generated inputs: the changed shapes of entries 1 to 6 and their neighbours as a member, an extension declaration, and on a type's own part, each alone, in a marked part, next to one, and in a nested part inside and beside a marked outer part; plus every pair of seven documentation forms on two merged `extension` blocks, one hand-written and one marked.

- No report of the ten rules stands inside a marked part on this head.
- The members and extension declarations of a hand-written part next to a marked one differ from `main` as the same code alone does, except for the merged blocks (finding 1, and new reports that entries 2 and 3 explain).
- Outside the ten rules, the only differences are the type-required reports of entry 8.

## Checked
1. Finding 1. Otherwise ok: required, present, `Accepted`, no task list, decisions recorded for every listed output.
2. Ok: SHARED-DOC-026, RH8030-001, and the new example of RH8101-001 agree with the code and with each other; SHARED-DIAG-001, unchanged, covers the reports left out.
3. Ok: no ID added, removed, or renumbered since 0b84865.
4. Ok: no spec header changed.
5. Ok: no rule page changed or needs to.
6. Ok: the questions of `27` and `29` are answered (batches 4 and 5); none is open.
7. Ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Ok against the tables of `27`, `30`, `32`, and `34`; the examples named under *Examples for the tests* in `29` and `31` are tagged. The cost test carries none; its table names a failure class.
9. Ok: `sdd/work/` holds only the folder of this run.

## For the lead
- `origin/main` has moved from efa8bef to fd2a029 (two commits). `git merge-tree` shows a content conflict in `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs`. Nothing was merged or checked against it.
- The scratch builds and runs of this role are not in `timing.log`.
