Role: auditor
Commit: d9340d25d44c9e392e78a344a19b83d6d7489559
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head d9340d25d44c9e392e78a344a19b83d6d7489559 against `origin/main` 5a93487e0556d8d669a7e8ad66ca5cd949fdabec (merged, tree clean). `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.

Main check: a property sweep. It inserted uncompiled blocks, with openings and untidy directive lines, at random line boundaries of sources taken from the test corpus, with LF, CRLF, and mixed line ends on the directive lines. Each sample ran the formatter twice, all analyzers, and the offered code fixes one by one.

- Head, 45,000 samples: 43,673 ran, 40,138 formatted, 152,704 fixes applied. The whole-document formatter changed no kept line, and RH5601 and RH5602 reported none. Nine fix results changed a kept line; they are findings 1 and 2.
- Base, the same 9,000 samples as a first head run: the formatter changed kept lines in 8,047. The change repairs the issue's class.
- Not swept: Fix All (read, apart from the RH5601 timing) and `FormatNode`, which the tests cover.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs:458`; `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider.cs:118` | FC-020, FC-016, FC-044 | – | same requirement (SHARED-FIX-018, SHARED-FIX-003) | A renaming fix is offered and rewrites kept lines, see *Finding 1* | Refuse the class: withhold the fix, at registration and as a Fix All candidate, when the computed rename result changes a kept line in any document it changes. Read the result, as `RenameChangesCommentLineAsync` does for SHARED-FIX-017; do not model when the Renamer qualifies. Add tests for both providers |
| 2 | high | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs:309` (`FromValues`), used by `KeptParts.Restore` and `KeptLinesAbove` | FC-020, FC-004 | – | same requirement (FMT-PIPE-044, SHARED-FIX-018) | The fixes on the layout-only mode, confirmed for RH5110 and RH5404, rewrite kept lines inside the code they lay out, see *Finding 2* | Let the restored directive keep whether it was active, or keep the original trivia, so the later phases still see an inactive directive. If that grows the source, withhold the fix for a part that holds a kept line. Add tests for RH5110 and RH5404 and a layout-only formatter test |
| 3 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5601UseTabsCorrectlyCodeFixProvider.cs:76`; `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs:424` | FC-046 | – | PR-introduced | Each registration of the RH5601 fix now searches the whole file for an opening when the tab's token has an inactive directive in its trivia. A file of `#if NEVER`, `#pragma`, `#endif`, and a tab-indented field, repeated: registering 4000 diagnostics took 5.7 s (base 0.2 s), 8000 took 24 s (base 1.0 s). A document Fix All of 8000 took 23 s (base 19 s; it was already quadratic). One run each. No cost test covers this fix | Pass the document's answer in once; `ReihitsuCodeFixProviderBase` already caches it per tree (`_keptDirectiveVerdicts`) |

### Finding 1: renaming fixes

When the new name hides another symbol, the Renamer qualifies the reference (`this.`, `global::`, a type name). SHARED-CASING allows that. Roslyn then formats the qualified node, and that rewrites the directive lines in front of it. Confirmed with `scripts/apply-fix.sh RH4002`, LF and CRLF (`→` is a tab):

```csharp
class X
{
    class Order
    {
    }
#if NEVER
    string q = @"
  →#region  na→me Impl  
  #pragma→warning disable X
 #endregion
";
#endif
    order _value;
}

class order
{
}
```

`order _value;` becomes `global::Order _value;`, `  →#region` becomes `    #region`, and `  #pragma→warning disable X` becomes `#pragma warning disable X`. In the build that defines `NEVER`, the value of `q` changed.

| Axis | Fails | Holds |
|---|---|---|
| Rule | RH2001, RH4002, RH4103, RH4106, RH4111, RH4114. The other rules on `CasingCodeFixProviderBase<T>` share the call and are not run one by one | – |
| Reference | qualified by the Renamer | renamed only |
| Document | the diagnostic's own, and another document of the project (RH4002) | – |
| Tab on the kept line | with a tab: newly offered, because change doc section 8 lifts the withholding; without a tab: also on base | – |

The CRLF run also reports `line-ending-drift`: one LF is written.

The guard cannot see this: SHARED-FIX-018 speaks of the line a fix changes, while `GetDiagnosticsOutsideKeptDirectiveLinesAsync` checks only the diagnostic's start. The explanation in the requirement and in the earlier handovers, that a fix with its diagnostic elsewhere leaves such a line, does not hold for renames.

### Finding 2: fixes on the layout-only mode

The layout-only mode (FMT-PIPE-035) records a part's trivia as text and parses it back when a phase changed the gap. A directive parsed on its own is active, so `IsInactiveDirective` is false from then on. The indentation and cleanup phases then treat the line as an ordinary directive. Confirmed with `scripts/apply-fix.sh RH5110`, LF and CRLF (`→` is a tab, `·` a space):

```csharp
class C<T> where T : class
{
    int _a;
#if NEVER
    string q = @"
  →#region  na→me Impl··
  #pragma→warning disable X··
 #endregion
";
#endif
    void M()
    {
    }
}
```

The fix moves the `where` clause to its own line, and also turns `  →#region` into `   #region` and removes the two spaces behind the `#pragma` line.

| Axis | Fails | Holds |
|---|---|---|
| Gap that holds the block | the phases would change its blank lines: none between two members, one too many, none next to an active `#region` or `#endregion`; also a gap behind an attribute with a documentation comment | the gap already has the blank lines the formatter wants |
| Opening | inside the part, or elsewhere in the document | – |
| Declaration (RH5110) | type and method | – |
| Fix | RH5110; RH5404 with two blank lines in front of and behind the block in a method body | RH5110, RH5303, RH5305, and RH5308 with that same gap between statements |

RH3005, RH5101, RH5102, RH5105 to RH5109, RH5307, RH5403, and RH5417 use the same mode. My fixtures for some of them raised no diagnostic or got no fix, the others I did not run, and the sweep hit none. The repair belongs in the shared helper, so it covers them.

RH5110 rewrites these lines on base too, so the defect is a part of the requirement the change misses, not a regression.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The document has an opening | all disabled text of the root (`KeepsDisabledText`); a node in a document gets the document's answer as a fact | FMT-PIPE-043 uses the same search | same | ok |
| A line is kept | an inactive directive, first character through line break | formatter phases and RH5601, RH5602, RH5604 | same, except after `KeptParts.FromValues` | finding 2 |
| A fix is withheld | the line of the diagnostic's start | the lines the fix changes (SHARED-FIX-018) | narrower for renames | finding 1 |
| A line break counts for the line ending | everything but strings, kept disabled text, and kept directive lines | `NormalizeLineEndings` | same | ok |
| A region line keeps its column in moved code | `KeepsItsColumn` with the document's answer; RH3004 and RH3005 pass `false`, because they withhold for every directive | `KeptPartLayout` uses the same predicate | same | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Opening of a string that can span lines | `LineEndingUtilities.KeepsDisabledText` | one owner |
| Reported tabs | `FormattingTextAnalysisUtilities.GetReportedTabs`, used by the analyzer, the fix, and SHARED-FIX-015 | one owner |
| Column of moved lines | `SyntaxIndentationUtilities.KeepsItsColumn` | one owner |
| Withholding for a diagnostic on a kept line | `ReihitsuCodeFixProviderBase`, for registration and Fix All | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptDirectiveLineTests`, `ReihitsuFormatterKeptDirectiveLineEndingTests` | kept lines and their line breaks stay; without an opening they are formatted | any changed character | exact text, two passes, both sides of the opening | ok |
| `ReihitsuFormatterNodeKeptDirectiveLineTests` | the opening is looked for in the document, or in the node for `FormatNode` | the wrong scope | exact text, LF and CRLF; without parts | ok; the layout-only mode is missing (finding 2) |
| RH5601, RH5602, RH5604 | no report on kept lines, a report on the other side | a diagnostic too many or too few | verifier | ok |
| RH3201, RH7301, RH7302, RH7303, RH7306, RH7310 | reported, no fix; Fix All corrects the others | an offered fix | `VerifyNoCodeFixIsOffered` and exact Fix All output | ok |
| RH5103, RH5404, RH7004, RH7107 | the fix is offered and leaves kept lines | a changed or moved line | exact text | ok |
| `KeptDirectiveLineCostTests` | linear cost of analyzers and formatter | growth above the bound | cost helper | ok; the RH5601 fix is missing (finding 3) |

Not read: the added tests of RH7108, the counterpart of RH7107 for events.

Check 10: every changed expected value I read follows from answers 1A, 2A, 3A, and A, from decisions 3 to 6 on unchanged requirements, or from unchanged SHARED-FIX-015. No undecided visible output found.

## Failure classes dismissed

- FC-001, FC-002, FC-005: the guards match their counterparts except as in findings 1 and 2.
- FC-003, FC-034: both sides of the opening are tested, on the issue's shape.
- FC-006, FC-022: the sweep found no changed disabled text and no other changed kept line.
- FC-007, FC-009: `apply-fix.sh` converged on every fixture run, and every offered fix changed the document.
- FC-008: withheld diagnostics are filtered before a Fix All computes its edits (read).
- FC-010, FC-012: three samples needed a second pass; the cause is on base as well (*Follow-up candidates*).
- FC-011, FC-014, FC-045: no new loop, no new rule, no converted type.
- FC-013: no RH5601, RH5602, or RH5604 is left on formatter output, apart from one input with a hiding carrier that comes back unchanged (FMT-PIPE-033). The sweep's 18 RH5604 reports on kept lines come from its text comparison: in those I viewed, the same line also stands in active code.
- FC-015: one owner per policy.
- FC-017, FC-033, FC-035: exact assertions under LF and CRLF; the values come from the specs.
- FC-018, FC-036: the rename mechanism is unchanged; its side effect is finding 1.
- FC-019, FC-021, FC-023 to FC-027, FC-029, FC-030: the change joins no lines and decides on no name, member kind, or key/value layout.
- FC-028: node and document entry points agree, as the specs define them.
- FC-031: the changed comments I read describe the new code; no `TODO`, no tracker number.
- FC-032, FC-037: process classes; the compiled head was used.
- FC-038 to FC-043: no unsupported shape is declared or changed.
- FC-046: finding 3; the analyzers ask once per file.

## Architecture findings

_None._ Both high findings are local: one guard reads the diagnostic instead of the result, one helper loses a fact when it rebuilds trivia.

## Hints

- `documentation/rules/general-notes.md` names a tab in a region name without the kept-line exception (decision 7 of the lead).
- RH1001 throws `AD0001` inside Roslyn's binder on two of the first 9,000 samples, with the same count on base.

## Follow-up candidates

- The formatter needs two passes for a documentation comment with an empty source line inside and the closing tag behind text: `/// <summary>`, an empty line, `/// x</summary>`. The first pass removes the empty line, the second moves `</summary>` to its own line (FMT-PIPE-004). Reproduced with `scripts/format.sh`; base does the same. It does not damage code; no corpus hit in `src/`, `thoenissen/Scruffy` not searched. Structural cause: not traced.
- Already registered by the lead: formatting many regions in one uncompiled branch takes more than linear time.
