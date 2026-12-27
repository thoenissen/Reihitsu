# Run graph: 1.11.0 (milestone 19)

Read-only plan, written 2026-12-27 from `origin/main` at `09564af0` (Bump version to 1.10.0, #2507; no open PRs, so no run in progress). It re-derives the 1.11.0 part of `git show 8d935473:sdd/work/coordinator/inventory/plan-parallel.md` (written against `64c0b2e8`). Every 1.10.0 run of that plan (R1–R22, P1–P15, P34) has merged, and every issue it named as a blocker or as part of a chain (#1448, #1292, #1293, #1294, #1349, #1710, #1709, #1711, #1352, #1354, #1265, #1356, #1139; PR #2457) is closed. So every predecessor that was a 1.10.0 run has dropped out.

Registry = `*.resx`, `*Resources.cs` (the designer files are `AnalyzerResources.cs` and `CodeFixResources.cs`), `.editorconfig`, `sdd/specs/README.md`, package `README.MD`. "OQ" = an output question for the maintainer; `cond.` = only on one reading.

## 1. Issues

| Issue | Lane | File set (short) | Registries? | OQ? |
|---|---|---|---|---|
| #1091 | behavior-change | `shared/element-documentation.md` SHARED-DOC-004…007, -010, -011, -013…016; `Analyzer/Core/DocumentationAnalysisUtilities` (`HasRequiredDocumentation`), `XmlDocumentationExpander`, `DirectDocumentationSyntaxChecker`, `Base/SplitElementDocumentationAnalyzerBase`; RH8001–RH8033, RH8101, RH8105, RH8107, RH8108, RH8201, RH8203, RH8305, RH8306, RH8309 analyzers+specs(+fix tests for RH8201/RH8309); change doc | no | cond. (report count for partial types, Q3a) |
| #1449 | behavior-change | `element-documentation.md` SHARED-DOC-009, -010, -012, -014, -015; `DocumentationAnalysisUtilities`, `DirectDocumentationSyntaxChecker`; RH8030–RH8033, RH8101–RH8111, RH8202, RH8306 analyzers+specs; change doc | no | cond. (several-summaries verdict for RH8030/RH8031) |
| #1092 | bug-fix | `element-documentation.md` SHARED-DOC-002 coverage; `DocumentationAnalysisUtilities.MatchesAccessibilityGroup`, `SplitElementDocumentationAnalyzerBase`; RH8001–RH8016 specs + rule pages `documentation/rules/RH8001.md`…`RH8016.md` | no | no |
| #1341 | behavior-change | **residue only:** RH8401 analyzer + fix + `analyzer/RH8401.md` + `documentation/rules/RH8401.md` + tests; change doc. Reads Core `DocumentingCommentUtilities` (no edit expected) | no | cond. (the fix output of an XML-holding `///` turned into `//`) |
| #1444 | behavior-change | RH5601, RH6004, RH6005, RH6021, RH7302 analyzers+fixes+specs+pages; Core `FormattingTextAnalysisUtilities` (RH5601/RH6004), `AdjacentTokenSpacingUtilities` (RH6005/RH6021), `RegionDirectiveUtilities` (RH7302); change doc | no (titles and messages stay) | no |
| #1083 | behavior-change | RH5601 analyzer+fix+spec+page; `formatter/tab-replacement.md` FMT-TAB-002 (FMT-CLEAN-003 is retired), `Pipeline/TabReplacement/TabReplacementPhase`, cond. `formatter/region-formatting.md` FMT-REGION-008 (the `#endregion` repeat); Core `FormattingTextAnalysisUtilities`; change doc | no | no |
| #1355 | behavior-change | `formatter/documentation-comments.md` FMT-DOC-008 (+ any FMT-DOC that names a tag), `DocCommentElementNormalizer` (`summary` and `code` matched `OrdinalIgnoreCase`), cond. Core `DocumentationCommentUtilities._inlineElementNames` (`OrdinalIgnoreCase`, used by the formatter); change doc | no | cond. (namespaced forms) |
| #1585 | behavior-change | `formatter/pipeline.md` FMT-PIPE-006, `cli/reihitsu-format.md`, `Formatter/Utilities/ReihitsuFormatterHelpers`, CLI `DefaultSourceFormatter`, `FormatCommandHandler`, `GeneratedFileUtilities` (+ `FileSelection` cond.), `Analyzer/Core/PartialMemberUtilities.IsGeneratedCode`; change doc | no | **yes** (A/B; CLI file names) |
| #1450 | behavior-change | RH8402 analyzer+fix+`analyzer/RH8402.md` RH8402-003, -005, -006+`documentation/rules/RH8402.md`+tests; change doc | no | cond. (fix output for `// </copyright> extra`) |
| #1712 | behavior-change (new rule or RH8307 widening) | new RH83xx analyzer+fix+spec+page, or RH8307 analyzer+fix+`analyzer/RH8307.md`+page; fix delegates to `ReihitsuFormatter.FormatDocumentationElementInDocumentAsync`; cond. `formatter/documentation-comments.md` FMT-DOC-017 and Core `DocumentationCommentUtilities.IsInlineElement` (if inline elements count) | **yes** for a new rule (both `.resx`, both `*Resources.cs`, `.editorconfig`, `sdd/specs/README.md`, package `README.MD`); cond. for a widening (RH8307 title) | **yes** (which elements; rule or widening) |

Drift against the previous plan:

- **#1341 is mostly done on `main`.** PR #2486 (closes #1077, merged 2026-12-25, change doc `sdd/changes/2026-12/comment-that-documents-nothing.md`) made RH8301–RH8305, RH8307 and RH8308 skip a comment that documents nothing (each spec has a `-002` "documents nothing is not reported" clause). PR #2457 did RH8309 (RH8309-008). The test `VerifyDocumentationAfterSwitchLabelProducesDiagnostic` no longer exists. That change doc says "RH8401 is unchanged" (item 3), and RH8401-002 still exempts every `///` that holds XML. What remains is the RH8401 instance (#1315 Q1) and this issue's change doc. SHARED-DOC-004 needs no edit, and none of the doc-chain files are touched, so the old predecessors P18/P16/P5 and R1/R10/R12/R13 all fall away.
- **#1083:** FMT-CLEAN-003 is retired. The tab rule now sits in `formatter/tab-replacement.md` FMT-TAB-002, which keeps a tab inside a region description on purpose (`TabReplacementPhase`), so `cleanup.md`/`CleanupPhase` are no longer in the set.
- **#1450** was not in the previous plan. RH8402-003 still covers only a header followed by a line break or end of file, and the analyzer still compares by prefix (`StartsWith`), so the issue is open. RH8402-006 still leaves a mixed comment run "not covered".
- **#1712:** RH8307 no longer shares anything with #1341. Its predecessor inside 1.11.0 is #1355 instead (see section 2).
- Issues that were 1.10.0 R-runs (R13 RH8305/RH8307, R20 `documentation-comments.md`, R6/R20/R21 `pipeline.md`, R18 RH6005, R11 RH6021, R10 the RH5601 gate, R14/R20 `cleanup.md`) have all merged and no longer block.

## 2. Runs

All runs are singletons, as in the previous plan. No two of these issues can share a run: #1092 is in the bug-fix lane while #1091 is behavior-change, and the other issues differ in mechanism.

| Run | Issues | Predecessors (reason) |
|---|---|---|
| A1 | #1091 | — |
| A2 | #1449 | A1 (`element-documentation.md` SHARED-DOC-010…015, `DocumentationAnalysisUtilities`, RH8030–RH8033/RH8101/RH8105/RH8108/RH8306 analyzers+specs; the issue asks for both change docs to be coordinated) |
| A3 | #1092 | A2 (`element-documentation.md`, `DocumentationAnalysisUtilities`, `SplitElementDocumentationAnalyzerBase`); also logically A1 (the 2026-11-14 comment: decide together with #1091 Q3a, or the report moves from RH8002 to RH8001) |
| A4 | #1341 | — (RH8401 files only) |
| A5 | #1444 | — |
| A6 | #1083 | A5 (RH5601 analyzer+fix+spec+page, `FormattingTextAnalysisUtilities`) |
| A7 | #1355 | — |
| A8 | #1585 | — |
| A9 | #1450 | — |
| A10 | #1712 | A7: (1) the run rule says a code fix that delegates layout to the formatter runs after a formatter run that could change its expected output. #1712's fix goes through `FormatDocumentationElementInDocumentAsync`, and #1355 changes how that phase matches tag names, `code` included. (2) Cond.: `documentation-comments.md` FMT-DOC-017 and Core `DocumentationCommentUtilities._inlineElementNames`, which both issues would touch if inline elements count for #1712. Registries are needed if it becomes a new rule. |

1.12.0 interaction (not to be started now): as a new rule, A10 shares every registry file with the 1.12.0 chain head `#2145 #2144`, which adds two rules and also changes the RH5106 title in `.resx`. Both runs open at once would conflict, so they need an order. Inside 1.11.0 no other run touches a registry, so A10 needs no 1.12.0 run first and can run ahead of the 1.12.0 new-rule chain once A7 merges. If it becomes an RH8307 widening without a title change, it shares no registry and does not conflict.

## 3. Start-now set (6 runs)

- A1 `/squad #1091`
- A4 `/squad #1341`
- A5 `/squad #1444`
- A7 `/squad #1355`
- A8 `/squad #1585`
- A9 `/squad #1450`

After-merge list:

- after #1091 merges → `/squad #1449`
- after #1449 merges → `/squad #1092`
- after #1444 merges → `/squad #1083`
- after #1355 merges → `/squad #1712` (as a new rule, not at the same time as 1.12.0 `#2145 #2144`)

Pairwise check: A1, A4, A5, A7, A8 and A9 share no file except `sdd/specs/requirement-ids.txt` and their own change docs. A4 and A9 only read `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation`, which A1 changes elsewhere in the file, and they edit nothing there. A7 and A1 meet only in the namespaced-summary decision (round 8 item 22b split the analyzer side to #1091 and the formatter side to #1355), with no shared file. A8 edits `PartialMemberUtilities.IsGeneratedCode`, while A1 only calls `TryGetParts`/`GetReportedPart` through `XmlDocumentationExpander`. That is no dependency, but if A1's plan edits `PartialMemberUtilities.cs`, hold the later of A1/A8 to claim until the other merges.
