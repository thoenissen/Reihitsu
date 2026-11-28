# 1.7.0 — analyzer, Playground, and docs runs: inventory and dependency graph

Checked on `coordinator` at 4e223d619 (origin/main + `sdd/work/coordinator/`), 2026-11-28. No open pull requests.
All issues here carry `agent-filed`; the maintainer decisions they cite (round 7a/7b/8 of #912, triage comments) are binding, the rest is hypothesis.
Blockers named in the issues are all closed: #1260, #1161, #1289 (shipped in 1.2.2).

"Registry" below: `sdd/specs/requirement-ids.txt` is a sorted ledger that each run adds new IDs to; inserts for different rules land in different lines, so it is soft-shared (mergeable), not a blocker. No run below adds a diagnostic ID, so `AnalyzerResources.resx`, `CodeFixResources.resx`, `Debug.ruleset`, `Release.ruleset`, `README.MD`, and `src/Reihitsu.Analyzer.Package/README.MD` stay untouched unless a run renames a title (only possible in #1452, see there).

---

## R1 · Analyzer/RH1001–RH1002 equality: #1290 → #1295 #1296 #1297

**Premise.** Holds on main; each "actual" is pinned by a characterization test:
- #1290: `RH1001…Tests.cs:1165` (`new(comparer: flag ? null : throw …)` not reported), `:1202` (`flag ? new(_comparer) : throw …` reports the declared type), `:1386–1397` (`default(TC)`/`default(TV)`, the #1247 Q6 instance from the issue comment). Parentheses and `!` are already looked through in some paths (`EqualityComparerArgumentUtilities.cs:221–227`, `RH1001…Analyzer.cs:159–164, 258–265`), so the run must test each instance rather than assume the gap. SHARED-DIAG-005 (`sdd/specs/shared/diagnostics.md:310`) already states the rule; `struct-equality.md:108` and `RH1001.md:115` still list the `throw` forms as unspecified.
- #1295: `RH1001.md:115` leaves `with(…)` collection-expression elements unspecified; outer-type-only judgement confirmed by reading.
- #1296: method list in `RH1002…Analyzer.cs:~55–80`; none of `CountBy`/`AggregateBy`/`LeftJoin`/`RightJoin`/query clauses present.
- #1297: pinned by `RH1002…Tests.cs:1836–1857` ("Characterizes a comparer passed for the value type of ToImmutableDictionary"). `HasExplicitEqualityComparerArgument` matches any `IEqualityComparer<T>` parameter.
- Reachable: analyzer on ordinary code.

**File set.**
- `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs`, `src/Reihitsu.Analyzer/Base/StructEqualityPerformanceAnalyzerBase.cs` (used only by RH1001/RH1002)
- `src/Reihitsu.Analyzer/Rules/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.cs`, `…/RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.cs`
- `sdd/specs/analyzer/RH1001.md`, `sdd/specs/analyzer/RH1002.md`, `sdd/specs/shared/struct-equality.md`
- `documentation/rules/RH1001.md`, `documentation/rules/RH1002.md` (#1296 must list methods and clauses)
- `tests/Reihitsu.Analyzer.Test/Performance/RH1001…Tests.cs`, `…/RH1002…Tests.cs`
- change doc(s) under `sdd/changes/2026-11|12/`; `requirement-ids.txt` if IDs are added

**Shares with.** Nothing in 1.7.0. #1291's struct-equality part is already done (comment 2026-11-16), so #1291 no longer touches `struct-equality.md`.
**Predecessors.** None. Within the run: #1290 first (roadmap order), since #1295/#1297 judge arguments through the same walk.
**Note.** #1290 and #1298 both implement SHARED-DIAG-005 transparency in different helpers (`EqualityComparerArgumentUtilities` vs `DebugMessageTextAnalysisUtilities`); there is no shared helper today. Not a dependency, but whichever runs second should look at reusing what the first writes (FC-015).

---

## R2 · Analyzer/small widenings: #973 #968 #1298 #1299 #1300 #1338 #1350 #1452 — proposed split into three runs

The eight issues touch eight disjoint rule file sets. Only #968 and #1338 share code (Core ordering/modifier utilities and the Organization code-fix bases), and both collide with the formatter agent's extension-block run (#1845). Proposed split:

### R2a · Organization: #968 #1338

**Premise.**
- #968 holds: `OrderingDeclarationUtilities.GetAccessibilityGroup` (`src/Reihitsu.Core/OrderingDeclarationUtilities.cs:38–82`) returns `None` for an unwritten modifier; RH7110 skips `None` (`RH7110…Analyzer.cs:62`); RH7109 has the interface-only effective variant (`:92`). Triage (2026-10-24) reclassified it as an extension (RH7103-003 specifies "written accessibility") → behavior-change lane, change doc. The issue comment widens scope to RH7102, RH7109 (classes), RH7110; the lead decides whether the run covers all four (recommended: yes, one definition, the issue asks whether the two helpers can share one).
  - Caution: `GetAccessibilityGroup` is also used by RH7104, RH7308, `PartialMemberUtilities`, `ConditionalGroupUnitUtilities`, `RegionBlockLayout` — changing it in place changes those rules; the effective grouping should be a separate member or the callers audited.
- #1338 holds: RH7105/RH7106 register only type/member kinds (`RH7105…Analyzer.cs:85–101`), no enum, destructor, local function, accessor. The code fix base `ModifierOrderingCodeFixProviderBase.TryCreateUpdatedDeclaration` takes `MemberDeclarationSyntax`, and `DeclarationModifierUtilities.WithModifiers` likewise, so local functions (a statement) and accessors need the base widened; "Done when" requires a fix for each input.

**File set.**
- `src/Reihitsu.Core/OrderingDeclarationUtilities.cs`, `src/Reihitsu.Core/DeclarationModifierUtilities.cs`, `src/Reihitsu.Core/ModifierOrderingUtilities.cs`
- `src/Reihitsu.Analyzer/Rules/Organization/RH7102…`, `RH7103…`, `RH7109…`, `RH7110…`, `RH7105…`, `RH7106…Analyzer.cs`
- `src/Reihitsu.Analyzer.CodeFixes/Base/TypeMemberOrderingCodeFixProviderBase.cs`, `…/Base/ModifierOrderingCodeFixProviderBase.cs`, `…/Rules/Organization/RH7102/RH7103/RH7109/RH7105/RH7106…CodeFixProvider.cs`
- `sdd/specs/analyzer/RH7102.md RH7103.md RH7109.md RH7110.md RH7105.md RH7106.md`, `sdd/specs/shared/modifier-ordering.md` (SHARED-MODORDER-001)
- `documentation/rules/` same six IDs
- `tests/Reihitsu.Analyzer.Test/Ordering/RH7102…, RH7103… (2 files), RH7109… (3 files), RH7110…, RH7105…, RH7106…Tests.cs`

**Shares with.** #1845 (formatter agent's extension-block run: "RH7102–RH7110 check extension-block members", output question): same analyzers, specs, rule pages, tests, and probably `OrderingDeclarationUtilities`. Cannot be open at the same time. No logical dependency found in either direction; it is a file collision only. Suggest R2a first (decided, no output question), then #1845 builds on the new grouping. Also touches `DeclarationModifierUtilities` used by RH2004/RH2005/RH7104 (no 1.7.0 run of mine touches those).
**Predecessors.** None, apart from the #1845 serialization.

### R2b · Small analyzer-only widenings: #973 #1298 #1300 #1350 #1452

**Premise.**
- #973 RH1003: holds (flattening every `AddExpression`, `RH1003…Analyzer.cs:~91`). Triage reclassified as extension (RH1003-001 "flattening nested additions" is today's behavior) → behavior change, change doc.
- #1298 RH2006/RH2007: partly stale. `DebugMessageTextAnalysisUtilities.IsConstantMessageWithoutText` uses `GetConstantValue`, so `const string E = ""` is **already reported** (instance 2 is done; keep a test). `string.Empty` and `flag ? "" : ""` are not constants → premise holds for those two.
- #1300 RH2002: holds (`MethodKind != Ordinary` returns, so `ExplicitInterfaceImplementation` is skipped). **The fix half of the issue is moot: RH2002 has no code fix** (`sdd/specs/analyzer/RH2002.md:10` "Code fix: None", non-goal at :19). And an explicit implementation of an interface method that returns a task cannot be `async void`, so "withhold when the interface dictates void" is every reported case. Drop that clause; analyzer-only.
- #1350 RH8501: holds (`IsSuppressMessageAttribute` matches only `SuppressMessageAttribute`, `RH8501…Analyzer.cs:46–51`; no `<Pending>` check).
- #1452 RH2109: holds (`_codeDirectivePattern = \G@code\s*\{`). "Same message": title and message in `AnalyzerResources.resx:331/334` say "Razor @code blocks"; keep them to avoid registry edits, or the run renames them (then `AnalyzerResources.resx`, `AnalyzerResources.cs` if generated, both README.MD tables, rule page heading) — a visible text change for the maintainer.

**File set (disjoint per rule).**
- RH1003: `src/Reihitsu.Analyzer/Rules/Performance/RH1003…Analyzer.cs`, `sdd/specs/analyzer/RH1003.md`, `documentation/rules/RH1003.md`, `tests/…/Performance/RH1003…Tests.cs`
- RH2006/RH2007: `src/Reihitsu.Analyzer/Core/DebugMessageTextAnalysisUtilities.cs`, `…/Rules/Design/RH2006…`, `RH2007…Analyzer.cs`, `sdd/specs/analyzer/RH2006.md RH2007.md`, `sdd/specs/shared/debug-message-text.md`, `documentation/rules/RH2006.md RH2007.md`, `tests/…/Design/RH2006…`, `RH2007…Tests.cs`
- RH2002: `src/Reihitsu.Analyzer/Rules/Design/RH2002AsyncVoidShouldNotBeUsedAnalyzer.cs`, `sdd/specs/analyzer/RH2002.md`, `documentation/rules/RH2002.md`, `tests/…/Design/RH2002…Tests.cs`
- RH8501: `src/Reihitsu.Analyzer/Rules/Documentation/RH8501…Analyzer.cs`, `sdd/specs/analyzer/RH8501.md`, `documentation/rules/RH8501.md`, `tests/…/Design/RH8501…Tests.cs`
- RH2109: `src/Reihitsu.Analyzer/Rules/Design/RH2109…Analyzer.cs`, `sdd/specs/analyzer/RH2109.md`, `documentation/rules/RH2109.md`, `tests/…/Design/RH2109…Tests.cs`
- change docs; `requirement-ids.txt`

**Shares with.** Nothing else in 1.7.0. **Predecessors.** None.

### R2c · RH2001: #1299

**Premise.** Holds. `RH2001…Analyzer.cs:44–47` reports when `IsAutoProperty()` (`src/Reihitsu.Analyzer/Extensions/PropertySymbolExtensions.cs:17`, "has an associated backing field", which a `field`-keyword property also has) and `symbol.GetAttributes().IsEmpty` (excludes `field:`-targeted and accessor attributes). Needs a judgement of "replaceable by an auto-property without losing logic" (SHARED-FIX-003); the fix is the largest in the set (`RH2001…CodeFixProvider.cs`, ~700 lines, four test files), hence its own run.

**File set.** `src/Reihitsu.Analyzer/Rules/Design/RH2001…Analyzer.cs`, `src/Reihitsu.Analyzer/Extensions/PropertySymbolExtensions.cs` (only RH2001 uses it), `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2001…CodeFixProvider.cs`, `sdd/specs/analyzer/RH2001.md`, `documentation/rules/RH2001.md`, `tests/…/Design/RH2001…Tests.cs` (+ `AnonymousMember`, `NameBinding`, `Trivia` test files).

**Shares with.** Nothing. #862 (formatter agent, accessor-list predicate) works on the syntactic `IsAutoPropertyAccessorList` copies in RH5047/RH5408/`LineBreakDetection`/`AttributeTargetUtilities`, not on `PropertySymbolExtensions` — no file overlap. **Predecessors.** None.

---

## R3 · Analyzer/RH3002: #877 (item 1) #1603 → #1278

**Premise.**
- #1603 holds: RH3002 keeps its own scan (`RH3002TypeArgumentListUtilities.cs`, 613 lines; `WouldLeaveCast`, `OpensDeclarationPosition`, `WouldStartDeclaration`, `WouldStartMemberInitializer` in the analyzer), `RewriteParseUtilities` is used only by RH3001/RH3005/RH3101/RH3105/RH3201 fixes.
- #877 item 1 overlaps #1603 (maintainer triage 2026-11-07: whichever runs first covers or narrows the other). Items 2–4 are not in the roadmap: item 3 (cancel the bound test) and item 4 (fixture hygiene) are test-only in the same test file and cheap → recommend including them; item 2 (per-tree decision cache) may vanish if #1603 removes the `decisions` map → decide after #1603.
- #1278 holds: characterization tests at `RH3002…AnalyzerTests.cs:2025ff` (`[Obsolete(("x"))]`, `if ((c))` not reported) and `RH3003…Tests.cs:546/562` (`case var x when x == ""`). Blocker #1161 closed.

**File set.**
- `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `…/RH3002TypeArgumentListUtilities.cs`, `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3002…CodeFixProvider.cs`
- `src/Reihitsu.Core/RewriteParseUtilities.cs` (also RH3001/3005/3101/3105/3201 fixes — the depth guard affects them; their tests are the regression net), `src/Reihitsu.Core/TokenSeparationUtilities.cs` (see flag below)
- RH3003 (#1278): `src/Reihitsu.Analyzer/Rules/Clarity/RH3003UseStringEmptyForEmptyStringsAnalyzer.cs`, `…CodeFixes/…/RH3003…CodeFixProvider.cs`
- `sdd/specs/analyzer/RH3002.md`, `RH3003.md`; `documentation/rules/RH3002.md`, `RH3003.md`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002…` (4 files), `RH3003…Tests.cs`, Core tests for `RewriteParseUtilities`

**Shares with.** `TokenSeparationUtilities.WouldMergeIntoOneToken` is also called by the formatter (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs`, `…/StructuralTransforms/Utilities/ExpressionBodyToBlockConverter.cs`). If #1603 decides it is subsumed by `ParsesAsWritten`, the run touches LineBreakPhase files that the formatter agent's line-break runs (#1517 #1519 #1654 #862 #1937 #1989, unowned joins) also edit. Recommend #1603 keep `WouldMergeIntoOneToken` as the cheap check with a stated scope; then R3 shares nothing with the formatter runs.
**Predecessors.** None external. Internal: #1603 (+#877 item 1) before #1278, because #1278 makes RH3002 report in new positions (`if`, `while`, lambda bodies, switch arms, attribute arguments) whose safety the shared parse check then decides instead of more hand-written guards.

---

## R4 · Playground and formatter query: #1816 #1723 (one run)

**Premise.**
- #1816 holds: the ordered checks are written out in `src/Reihitsu.Cli/FormatCommandHandler.cs:437–463`, `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs:215–231`, `src/Reihitsu.Playground/PlaygroundFormatter.cs` (`Format`), and inside `ReihitsuFormatter.FormatDocumentAsync`/`FormatSyntaxTree`. The trace drift it names is already fixed (`PipelineTraceCommand.cs:229` checks the hiding carrier); the issue is the remaining duplication. Owner decision in the run: the new public member's shape (comment 2026-11-17).
- #1723 partly stale: the Playground no longer has `HasSyntaxErrors`; it has `GetSyntaxErrors` (`PlaygroundFormatter.cs`) that returns the sorted error list PLAY-006 needs for its message. A boolean query cannot delete that list; the run can make the *decision* come from the formatter query and keep (or obtain from the formatter) the list for display. Adjust "Done when" accordingly.
- `ReihitsuCodeFixProviderBase.cs:111–130` keeps a third verdict cache (`HasSyntaxErrors`, `HoldsHidingCarrier`) — a sixth caller the issue does not list; the run should check whether it belongs to the query.

**File set.** `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs`, `src/Reihitsu.Cli/FormatCommandHandler.cs`, `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs`, `src/Reihitsu.Cli/Abstractions/ISourceFormatter.cs`, `…/DefaultSourceFormatter.cs`, `src/Reihitsu.Playground/PlaygroundFormatter.cs` (maybe `PlaygroundFormatResult.cs`), possibly `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs`; specs `sdd/specs/formatter/pipeline.md` (FMT-PIPE-005/006/033), `sdd/specs/cli/*`, `sdd/specs/playground/playground.md`; tests `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterTests.cs`, `tests/Reihitsu.Cli.Test/Unit/FormatCommandHandlerTests.cs`, `…/Unit/PipelineTraceCommandTests.cs`, `tests/Reihitsu.Playground.Test/PlaygroundFormatterTests.cs`.

**Shares with.** R5 (`PlaygroundFormatter.cs`, `PlaygroundFormatResult.cs`, `playground.md`). `ReihitsuFormatter.cs` and `pipeline.md` may also be touched by formatter-agent runs — flag for the coordinator.
**Predecessors.** None.

## R5 · Playground: #976 → #1950

**Premise.**
- #976 holds: `PlaygroundFormatter.Format` returns `Formatted = true` for generated input; `playground.md:20` lists it as a decided behavior change. The messages live in `Home.razor.cs` (`:108` holds PLAY-009's text), not in a resource file — "the wording lives in the resources" means `Home.razor.cs`.
- #1950: a measurement-backed performance issue; premise is the issue's own measurement (cannot be confirmed in this sandbox without a browser). Maintainer comment (2026-11-26) places it after #976.

**File set.**
- #976: `src/Reihitsu.Playground/PlaygroundFormatter.cs`, `PlaygroundFormatResult.cs`, `Pages/Home.razor.cs` (message), maybe `Pages/Home.razor`; `sdd/specs/playground/playground.md` (new PLAY requirement, non-goal line 20 removed); `tests/Reihitsu.Playground.Test/PlaygroundFormatterTests.cs`, `MessageBoxTests.cs`, `HomePageTests.cs`; change doc.
- #1950: `src/Reihitsu.Playground/Pages/Home.razor`, `Home.razor.cs`, `PlaygroundHighlighter.cs`; `tests/Reihitsu.Playground.Test/IncrementalHighlightingTests.cs`, `InputHighlightingTests.cs`, `HomePageTests.cs`.

**Predecessors.**
- #976 after R4: shared `PlaygroundFormatter.cs`/`PlaygroundFormatResult.cs`, and a concrete logical dependency: the Playground cannot reach the internal `ReihitsuFormatterHelpers.IsGenerated…` (no `InternalsVisibleTo`), so naming the generated reason needs a public formatter query — exactly the member R4 decides. Done before R4, #976 would have to add a second public query or a private copy (what #1723 removes).
- #1950 after #976: shared `Home.razor`/`Home.razor.cs` (maintainer comment). #1950 shares no file with R4 itself, but the chain makes it last.
- Recommend #976 and #1950 as two runs (behavior change vs. performance bug-fix lanes).

---

## R6 · Docs: #1291

**Premise.** Partly done (comment 2026-11-16): the struct-equality definition is stated. Remains, confirmed: `sdd/specs/formatter/line-breaks.md:1514` (FMT-BREAK-018) still says "RH5308 reports the same shapes"; FMT-BREAK-021 (`:1633–1637`) has no P11 statement for the nested member collection initializer RH5304 does not report. Text-only; no new IDs, so `requirement-ids.txt` unchanged.

**File set.** `sdd/specs/formatter/line-breaks.md` only.
**Shares with.** Every formatter-agent line-break run edits `line-breaks.md` (one-owner refactors, unowned joins, extension blocks, lists). Two paragraphs only, so conflicts are small, but not open at the same time as a run that edits FMT-BREAK-018 or FMT-BREAK-021. Recommend: a standalone docs run now, before the formatter runs open, or folded into the first formatter run that edits FMT-BREAK-018/021.
**Predecessors.** None.

---

## R7 · Judge: #1602 (RH3106 array elements) — recommendation: re-scope

The issue's goal "delegate-typed ones are reported and fixed" is wrong. An anonymous method that is the only element shape of an implicitly typed `new[] { … }` (no other element gives a delegate type) always supplies the array's element type through its natural type: without `()`, `new[] { delegate { } }` is CS0826 in every position, whatever consumes the array afterwards. So no such element can ever be fixed. The spec itself says so (`sdd/specs/analyzer/RH3106.md:408–413`: "The requirement's outcome would leave every such anonymous method not reported"); the deliberate gap is that some positions are still *reported, without a fix* (tests `RH3106…Tests.cs:2526–2690`, e.g. `new[] { delegate {|RH3106:()|} { } }[0]();`).

- Re-scope to: "an anonymous method that is an element of an implicitly typed array creation none of whose other elements gives a delegate type is never reported" — removes the gap in RH3106-003 by the requirement's own outcome, and needs no consumer/binding distinction (a cheap check on the array creation's other elements). It removes diagnostics (visible) → one output question (A: not reported; B: as today, close).
- If the maintainer prefers not to spend a run on rare code, close as rare-input (the reports carry no fix and change no code).
- Files: `src/Reihitsu.Analyzer/Rules/Clarity/RH3106…Analyzer.cs`, `src/Reihitsu.Core/RewriteBindingUtilities.cs` (only RH3106 uses it), `…CodeFixes/…/RH3106…CodeFixProvider.cs` (probably unchanged), `sdd/specs/analyzer/RH3106.md`, `tests/…/Design/RH3106…Tests.cs`. Shares nothing; no predecessor.

---

## R8 · Proposed: RH0001 duplicate setting, #1867

**Premise.** Unconfirmed, as the issue says; reading supports it (`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` reads with `Utf8JsonReader` and assigns per property). `RH0001.md` has no "duplicate" statement. The issue's argument against option A — "needs a JSON reader that sees duplicates, which the current parse does not give" — is wrong: `Utf8JsonReader` streams every `PropertyName` token, so A is a per-section name set (cheap). The recommendation (B) should be re-asked with that cost corrected.
**Run.** Own small run, analyzer lane: characterization test first (confirm "before"), then the output question A/B, then spec (and code for A). Files: `ConfigurationManager.cs`, `src/Reihitsu.Analyzer/Rules/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzer.cs` (A only), `sdd/specs/analyzer/RH0001.md`, `documentation/rules/RH0001.md` (A only), `tests/Reihitsu.Analyzer.Test/Analyzer/RH0001…Tests.cs`. `ConfigurationManager.cs` is also read by RH2009/RH4009/RH8402 config paths, but no other 1.7.0 run edits it. No predecessor; can start any time.

## R9 · Proposed: RH2009 initializer lambdas, #1916

**Premise.** "Not reported" follows from the spec (`sdd/specs/analyzer/RH2009.md:21` non-goal: a lambda judged on its own, also in an initializer; the analyzer registers only `MemberBodyUtilities.MemberKinds`, `RH2009…Analyzer.cs:55`); not run — the run starts with a characterization test. Output question is already written in the issue (A recommended).
**Run.** Own run, behavior change, output question first. Files: `src/Reihitsu.Analyzer/Rules/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.cs`, `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs` (RH2009 only), maybe `src/Reihitsu.Analyzer/Core/MemberBodyUtilities.cs` (shared with RH2008 — avoid changing `MemberKinds`; register a separate action), `sdd/specs/analyzer/RH2009.md`, `documentation/rules/RH2009.md`, `tests/…/Design/RH2009…Tests.cs`. Shares nothing; no predecessor.

---

## Dependency graph

```
R1 equality (#1290 → #1295 #1296 #1297)        independent
R2a organization (#968 #1338)  ── files ──  #1845 (formatter agent, extension blocks)   serialize; R2a first suggested
R2b small (#973 #1298 #1300 #1350 #1452)       independent
R2c RH2001 (#1299)                             independent
R3 RH3002 (#1603 + #877 → #1278)               independent if WouldMergeIntoOneToken stays (else collides with LineBreakPhase runs)
R4 query (#1816 #1723) ──► R5a #976 ──► R5b #1950
R6 docs #1291          ── files (line-breaks.md) ── formatter line-break runs
R7 #1602 (re-scope)    independent (after maintainer answer)
R8 #1867, R9 #1916     independent (output question in each)
```

## Proposed start-now set

R1, R2a (only while #1845's run is not open), R2b, R2c, R3, R4, R6 (only while no formatter run edits `line-breaks.md`), plus R8/R9 whenever capacity allows. Waiting: R5a (#976) on R4, R5b (#1950) on R5a, R7 (#1602) on the re-scope decision.

## Proposed closes / re-scopes

- #1602: re-scope to "never reported" (output question) or close as rare-input; its stated goal ("reported and fixed") is impossible.
- #1300: drop the fix clause (RH2002 has no fix); analyzer-only.
- #1298: instance `const string E = ""` already reported; keep as a test, implement the other two.
- #1723: "holds no copy" must allow the PLAY-006 error list; the decision moves, the list stays.
- #877: item 1 closed by #1603's run; items 3–4 recommended into R3; item 2 decided after #1603 (close with R3 if covered, else `Refs`).
- #1291: struct-equality part done; only FMT-BREAK-018/021 remain.
- #1867: correct the stated cost of option A before asking.
