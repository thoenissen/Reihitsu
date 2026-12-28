Role: spec author
Commit: a8b4cc3
Verdict: spec written

Change doc: `sdd/changes/2026-12/excluded-string-directive-lines.md`, `Status: Draft`. No rule page changes: the diagnostics and the fix change only in a corner case. `documentation/rules/general-notes.md` says that a tab in the name of a region withholds the other fixes, which is no longer so on the kept lines; left alone for the same reason.

## Changed requirements

Added:

- FMT-PIPE-044 — Directive lines in uncompiled code stay as written where a string can run over them
- RH5601-005 — Tabs on a directive line that can be text of a string in another build are not reported
- RH5602-005 — Whitespace at the end of a directive line that can be text of a string in another build is not reported
- RH5604-007 — The line break of a directive line that can be text of a string in another build is not counted, reported, or converted
- RH7301-006 — The fix is withheld where the line can be text of a string in another build

Changed, each by the exception for the lines FMT-PIPE-044 keeps:

- Formatter: FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-019, FMT-PIPE-020, FMT-PIPE-028, FMT-PIPE-035, FMT-PIPE-037, FMT-TAB-001, FMT-TAB-002 (its last example is reversed), FMT-EOL-002, FMT-CLEAN-011, FMT-REGION-006, FMT-INDENT-010, FMT-INDENT-011
- Rules: RH5601-001, RH5602-001, RH5604-001, RH5604-005
- Shared: SHARED-FIX-003, SHARED-FIX-008, SHARED-FIX-013, SHARED-FIX-015

Clarified by a pointer only: FMT-PIPE-003, FMT-PIPE-033, FMT-PIPE-043. `sdd/formatter-architecture.md` names FMT-PIPE-044 in the pipeline paragraph and in four phase rows.

A search of every C# and text block under `sdd/specs/` for an opening and a nested directive in uncompiled code found one stale example, the last one of FMT-TAB-002.

## Examples for the tests

FMT-PIPE-044, RH5601-005, RH5602-005, RH5604-007, RH7301-006, FMT-PIPE-007, FMT-TAB-002, FMT-EOL-002, FMT-CLEAN-011, FMT-REGION-006, SHARED-FIX-015.

## Examples checked

All 32 new or changed blocks were written to fixtures. `scripts/compile-fixture.sh`: all 32 compile. `scripts/format.sh`, once, and `scripts/apply-fix.sh` on the code that exists: the lines this change is about come out as each *before* in the change doc, and every other line matches the example, apart from the notes below. No *after* is built yet.

- FMT-PIPE-044: `format.sh` on every block; `apply-fix.sh RH5404` on the two code-fix inputs. Outside the kept lines, both results equal the examples.
- FMT-PIPE-007, FMT-TAB-002, FMT-EOL-002, FMT-CLEAN-011, FMT-REGION-006: `format.sh`. The counter-example of FMT-TAB-002 (`"a"`) gives its output today.
- RH5601-005, RH5602-005, RH7301-006: `apply-fix.sh`. Today all of the lines are reported and changed; the diagnostics that stay are reported today.
- RH5604-007: compiled and formatted only. `apply-fix.sh` rewrites the line endings of its fixtures, so its diagnostics were not run; they follow from RH5604-001 and FMT-PIPE-007.
- SHARED-FIX-015: `apply-fix.sh RH5103` on the input with a space in place of each tab gives the example's layout; with the tabs, the fix is withheld today.
- `scripts/test.sh --project architecture`: `EveryRequirementOfAnEnforcedSpecIsCovered` fails for the five added requirements, which have no tests yet. `UsesListsExactlyTheReferencedRequirements` failed for three IDs missing in `formatter/pipeline.md`; they were added and the spec-structure tests run again:

The rerun, filtered to the SDD and phase-ownership tests: 104 passed, and only the coverage test fails, for the five added requirements.

Facts the tests rest on:

- A region pair with one directive inside the uncompiled branch and the other outside it is a syntax error, and so is a line such as `# Title` in uncompiled code. The formatter leaves both files unchanged.
- Today the RH5404 fix moves an inactive `#region` line inside a part with the part; other inactive directive lines keep their column.

## Output questions

**1 · RH7004 (using declarations should not be used) · the column of a region line the formatter keeps, in code a fix moves without the formatter**

2A keeps such a line from its start when a code fix *formats* the code around it. The RH7004 fix does not format the statements it wraps; it moves them four columns to the right, `#region` lines included.

Input, in a file with an opening elsewhere:
```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        using var s = new MemoryStream();
#if NEVER
        #region   Later
        #endregion
#endif
        s.Flush();
    }
}
```

Before (`main`, run), the method:
```csharp
    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
            #region   Later
            #endregion
#endif
            s.Flush();
        }
    }
```

After, A (recommended): the two region lines keep their column.
```csharp
    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
        #region   Later
        #endregion
#endif
            s.Flush();
        }
    }
```

After, B: as before.

With disabled text among the moved statements, the fix is not offered, before and after (RH7004-007). Without an opening in the file, the lines move, before and after. RH7004 is the only fix this was seen in; the list of fixes that move code this way was not checked for completeness.

Why A: the reason of the first batch, that what cannot be evaluated is not touched, gives this output, and every other directive line there already keeps its column.

Touches SHARED-FIX-007 (*Moved code*), which this draft leaves unchanged, and SHARED-FIX-003, whose new sentence leaves the indentation of such a line out until this is answered. Under A, both gain it. It does not block the tests of the rest.

## Internal choices

- The line breaks of the kept lines do not count for the file's line ending (FMT-PIPE-007, RH5604-007). FMT-PIPE-007 already counts only line breaks that formatting can change. The change doc lists the output (section 4). Alternative: they count.
- A tab on a kept line no longer withholds the other fixes: SHARED-FIX-015, unchanged, lets only a reported tab do so. The change doc lists it (section 8).
- The cause is stated once, in FMT-PIPE-044: the directive is not active, and disabled text of the document holds an opening. Alternative: a shared spec for the four rules and the formatter; a policy a formatter spec owns may stay there.
- `FormatNode` looks for the opening in its node only. Its two callers, the RH5401 and RH5419 fixes, read its result to decide and write nothing of it.

## Follow-up candidates

- The fixes of RH7302, RH7303, RH7306, and RH7310 change region lines inside such a string. RH7303 is new against handover 01: with the string in a method body, `apply-fix.sh RH7303` deletes the four region lines from it. Damages user code: yes, the value of a literal in the build that compiles the branch (SHARED-FIX-003). Corpus: no hit in `src/`, where no file holds an `#if`; Scruffy not searched. The diagnostics would stay and the fixes be withheld, as for RH7301. After this change, a tab on such a line no longer withholds these fixes.
