Role: auditor
Commit: 8c401a1130dfb1a0f622555d382b501723ada3c4
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer statements quoted to the coordinator as background ("the target is irrelevant: `param:`, `return:` and plain lists are treated alike, on separate lines, also on setters") agree with answers 1A–4A in `00-lead.md`. This audit works from those answers, the change doc, the specs, and the diff, not from the background.

## thoenissen/Reihitsu#1557

### Scope

- Head `8c401a1130dfb1a0f622555d382b501723ada3c4` (checked out, clean tree). Base `origin/main` = `git ls-remote origin refs/heads/main` = `6670289cbf6e1b819beb01effa9eaa81d3182a99`, an ancestor of the head (merged in `cedb8cf`).
- Full audit. The diff is what the handovers describe: one production line in `AttributeTargetUtilities.TryResolveLayoutTarget` (`return true;` → `return attributeList.Parent is ParameterSyntax or TypeParameterSyntax;`), XML summaries in five formatter files and that method, the spec and change-doc edits of `01`/`03-spec-author.md`, the tests of `04`/`06-test-implementer.md`, and the deferred-register and run-note edits of `00-lead.md`. Nothing compiled changed after the cleaner's commit `1c03736` (`git diff --stat 1c03736 HEAD`: handovers and `squad/deferred/` only).
- `scripts/lane-check.sh behavior-change`: confirmed.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Core/AttributeTargetUtilities.cs`, XML summary of `TryResolveLayoutTarget` (lines 144–153) | FC-031 | – | PR-introduced | The new sentence "a `param:` or `typevar:` specifier on either keeps the target it names (SHARED-ATTR-003)" cites SHARED-ATTR-003 for the crossed case (`typevar:` on a parameter, `param:` on a type parameter). SHARED-ATTR-003 states only the specifier that names the owner's own target; the crossed behavior is the change doc's decision *A crossed specifier on a parameter or a type parameter keeps today's diagnostics*, and the run's spec author removed exactly this overclaim from FMT-BREAK-027's Why and SHARED-ATTR-028 (`03-spec-author.md`). The code behaves as the sentence says; only the citation is wrong. Comment-only: it cannot reach compiled behavior, diagnostics, or rule metadata. | Cite SHARED-ATTR-003 only for the specifier that names the owner's own target, and state the crossed case without it (or name SHARED-ATTR-028, which says such a list is not exempted). |

### Checks

1. **Against the specs.** FMT-BREAK-027, FMT-BREAK-032, FMT-STRUCT-028, FMT-STRUCT-029, FMT-BREAK-024 (`U`, `V`), FMT-BREAK-068, FMT-PIPE-034, SHARED-ATTR-015, SHARED-ATTR-028, RH5523-001, RH5524-001, RH5529-001 hold in the code. Traced: every consumer reads the one decision `TryResolveLayoutTarget` — formatter `AttributeTargetFormattingShared.UsesParameterLayout` (placement mode, list-shape mode, and through `AttributeListShapeUtilities.UsesMergedListShape` the structural split/merge and `AttributeTargetFormattingRewriter.ShapeAccessorAttributeLists`), the analyzer bases `TargetAttributePlacementAnalyzerBase`/`TargetAttributeListShapeAnalyzerBase`, and the code-fix bases. A `param:`/`typevar:` list on a non-parameter owner now resolves no layout target → declaration layout in the formatter, early return in every attribute-target analyzer and fix (SHARED-ATTR-028, RH5530/RH5531/RH5513 included). The single-line accessor merge keeps `keepAccessorListsSingleLine` and `HaveSameTarget` (`TryResolveTarget`, unchanged), so `int P { get; [param: A] [param: B] set; }` still merges (3A). Lambda own lists are decided by `IsLambdaAttributeList` before the layout target in both surfaces (unchanged outcome). Crossed specifiers still resolve (decision 12).
   - Universal property of the answers ("the target is irrelevant"), sampled on a fresh corpus outside the repository (`/tmp/aud/`): three fixtures covering struct, interface + member, record, record struct with a parameter list, enum + members, primary-constructor class, delegate with type parameter and parameter, constructor, finalizer, operator, conversion operator, auto property, expression-bodied indexer, event field, event with `add`/`remove`, combined field, single-line accessor lists with expression bodies / block bodies / `init` / getter / mixed targets (`[param: A] [B] [param: F] set`), multi-line accessor lists, an initializer behind the accessor list, an indexer setter, local functions (in a method, in a lambda block, top-level), a lambda's own lists, a nested type; and the trivia cells `/* */` and `//` behind a list, `/** */` behind a list, a comment inside a list, `///` in front of and between lists, `#if`/`#endif` between lists, `#pragma` around, a blank line behind a list, a comment line between lists and the method, a line break behind `[param:`, a line break inside an attribute's arguments, a directive inside a list. The same files with every `param:` → `event:` and `typevar:` → `return:` (targets that already take the declaration layout) were formatted with `scripts/format.sh`; mapped back, the outputs are byte-identical under LF and CRLF, CRLF output equals LF output, and a second pass changes 0 of 6 files.
   - FC-013: `scripts/apply-fix.sh --diagnostics-only` for every rule RH5501–RH5531 on the formatted output: 0 diagnostics in every run, both line endings. RH6007, RH6008, RH6013, RH6014: 0. RH5033/RH5044 report only the comments the inputs hold (content rules, unchanged by the run).
   - Code fixes (FC-030, FC-032): `apply-fix.sh` RH5408, RH5417, RH7101, RH5412, RH5413, RH5404 on accessor, field, and type fixtures in the `param:` variant and the proxy variant: identical outputs mapped back; every `fixed` run converged, no `invalid-result` or line-ending drift. RH5417 on a single-line property with block bodies leaves the lists in the layout-only header as written (`[param: A] [param: B] set⏎{`), as for `event:` lists (FMT-PIPE-035).
   - The deleted register entry's input (`int P { get; [param: A]⏎[return: B]⏎set; }`) now gives `[param: A]⏎[return: B]⏎set;`, as FMT-BREAK-027 requires.
   - #1557's requirements and the change doc's sections 1–5 are each covered by a tagged test (`04`/`06-test-implementer.md` tables); the change doc lists no *Special cases* (no shape declared).
2. **Failure classes.** See *Failure classes dismissed*; the classes that reach the change were traced or constructed above (FC-002, FC-003, FC-004, FC-005, FC-010, FC-013, FC-015, FC-016, FC-017, FC-019–FC-021, FC-027, FC-028, FC-030, FC-031, FC-032, FC-040) and hold, except FC-031 (finding 1).
3. **Classes, not instances.** Finding 1 is a single comment; its class is "a summary in the diff cites SHARED-ATTR-003 for a crossed specifier". `rg -n "SHARED-ATTR-003" src`: only this summary. Every other changed summary (`AttributeTargetFormattingShared.UsesParameterLayout`, `AttributeListShapeUtilities.UsesMergedListShape`, `AttributeListSplitTransform`, `AttributeListMergeTransform`, `AttributeTargetFormattingRewriter.ShapeAccessorAttributeLists`) was read against the code and holds.
4. **Guard scope.** Table below.
5. **Policy ownership.** Table below.
6. **Assertion adequacy.** Table below.
7. **Code quality.** The change narrows one branch of the single owner instead of adding a predicate; no new type, member, or walk. `UsesParameterLayout`'s fallback (`Parent is ParameterSyntax or TypeParameterSyntax`) and the new return value test the same parent kinds, so the two cannot disagree. Public XML documentation updated.
8. **Comments.** Finding 1. No `TODO`, no commented-out code, no tracker number in `src` or `tests` (`git diff … | grep -E "TODO|#[0-9]{2,}"`: none).
9. **Scope.** Only the run's files, its deferred-register entries (one deleted, two added as `00-lead.md` decision 8 and *Follow-up candidates* state), and the run note.
10. **Visible output is decided.** Every added or changed expected value of a formatter, analyzer, or code-fix test is decided: formatter placement/shape and accessor layout by answers 1A–3A; RH5523/RH5524 not reporting (also RH5524's flipped single-line-accessor test) by 4A; RH5529 by decision 9 (answered pattern); the owner rules' unchanged silence by decision 10; the crossed specifiers by decision 12 (rare shape, recorded in the change doc); the code-fix outputs by decisions 11 and 13 (answered pattern, change doc section 5); the trivia cells (`c1`, `c7`, `c9`, `c10`, the `/** */` cells) by the answered pattern recorded under *Maintainer answers* in `00-lead.md` ("every other position where a `param:`/`typevar:` list sits on a non-parameter owner") and decision 15 — each equals the output a `return:` list gets, which the proxy run above confirms; the accessor column correction by decision 17 (unchanged indentation requirements). No rule page changed.
11. **Cost of special cases.** The production change removes a special case (a specifier giving the parameter layout on every owner); nothing added.
12. **Structure.** _None_ (one owner; see *Policy ownership*).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a `param:`/`typevar:` list takes the parameter layout and is checked by the parameter/type-parameter rules | `attributeList.Parent` kind, in `TryResolveLayoutTarget` (after `TryResolveTarget` gave `Parameter`/`GenericParameter`) | `UsesParameterLayout`'s fallback `attributeList.Parent is ParameterSyntax or TypeParameterSyntax`; the switch below in the same method; `IsLambdaAttributeList` (`Parent is LambdaExpressionSyntax`), checked first in the formatter and, in the analyzer base, after the target (outcome the same: a lambda's `param:` list now returns early, before it was excluded by `IsAttributeListInScope`) | Same node, same kinds; boundary cells parameter, type parameter (crossed), lambda, method, accessor are each tested (`ParameterAttributeTargetLayoutTests`, `VerifyCrossedSpecifier…`, `LambdaOwnAttributeListLayoutTests`, the new placement tests) | holds |
| Whether an accessor's lists are merged on the declaration's line | `keepAccessorListsSingleLine` (property standing on one line) or `UsesMergedListShape` | Analyzer `IsAttributeListOnInlineAutoPropertyAccessor` / RH5530/RH5531 `IsAttributeListOnSingleLinePropertyAccessor` | Unchanged by the run; `param:`/`typevar:` lists no longer reach the analyzer side (SHARED-ATTR-028), so no rule reads the merge either way | holds |
| Which lists form a merge group | `HaveSameTarget` → `TryResolveTarget` (specifier) | Analyzer shape base's sibling filter (`TryResolveLayoutTarget` + `HaveSameTarget`) | The formatter merges only where every list has the merged shape (single-line accessors, parameters, lambdas); the analyzer no longer sees `param:` lists on other owners, so no group straddles the changed decision | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Layout target of an attribute list (`param:`/`typevar:` on which owner keeps the parameter layout) | `rg -n "TryResolveLayoutTarget\|UsesParameterLayout\|UsesMergedListShape\|AttributeTargets\.(Parameter\|GenericParameter)" src`: owner `AttributeTargetUtilities.TryResolveLayoutTarget`; readers `AttributeTargetFormattingShared.UsesParameterLayout` (→ `ResolvePlacementMode`, `ResolveListShapeMode`, `AttributeListShapeUtilities.UsesMergedListShape`), `TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase`, `TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeCodeFixProviderBase`. The parent-kind map in `TryResolveImplicitTarget` is the implicit target, a different decision | one owner |
| Reading an attribute specifier | `rg -n "Target\?\.Identifier\|AttributeTargetSpecifier" src`: `TryResolveTarget`, `IsIgnoredTypeTarget` (`type:` only), and two spacing/join checks of the specifier's colon token | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParamAndTypevarListOnOtherOwnerPlacementTests` (21 tests incl. the four spec examples, owner groups, trivia, doc-comment modes) | Exact formatter output per FMT-BREAK-027/-032, FMT-STRUCT-028/-029, FMT-BREAK-001 | Any other text, a non-fixed point, a phase that changes the output, CRLF drift | `AssertRuleResult` (LF and CRLF, second pass, per-phase stability), `DocumentationMode` Parse/None where FC-040 applies | adequate |
| `AttributedAccessorListInsideJoinTests` (9 changed) | Exact output with the list and the accessor at the accessor's column | Any column or placement difference | `AssertRuleResult` | adequate |
| `AttributeListStructuralFinalOutputTests` (renamed + `FormatNode…`/`FormatNodeInDocumentAsync…`) | Exact output, also through the node-level entry points (FC-028) | Different text from a node-level entry point | `AssertRuleResult`; node-level calls under LF and CRLF | adequate |
| `AttributeListStructuralTransformTests.ParamAndTypevarListsOfAnotherOwnerAreSplitAndNotMerged` (8 rows) | The structural phase's lists of the owner, exactly | A merged or unsplit list | phase output per line ending | adequate |
| `AccessorAttributeMergeCommaTests` (1 replaced, 3 inputs moved to single-line accessor lists) | No merge over several lines (exact list texts); merge commas without trivia on the declaration's line | A merged list over several lines; trivia on a merge comma | line-break phase output, `AreSequenceEqual` on list texts | adequate; the removed multi-line merge path no longer exists for any target |
| `NoElasticPhaseOutputTests` (reduced example, 4 changed) | No elastic trivia in any phase output; exact final text | An elastic marker; different text | existing two-step checks, `AssertRuleResult`, `FormatNodeInDocumentAsync` | adequate |
| RH5523/RH5524/RH5529 analyzer tests (negative example, shared example, every other owner, crossed specifier, flipped RH5524 single-line accessor) | Exactly the marked diagnostics | Any extra or missing diagnostic | `Verify` (exact diagnostic set) | adequate |
| RH5505/RH5506/RH5513/RH5514/RH5530/RH5531 `VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner` | Owner rules stay silent (decision 10) | Any diagnostic | `Verify` | adequate (pins against a future resolution of such lists to the owner's target) |
| RH5523/RH5524/RH5513/RH5529 formatter-parity tests | Formatter output is analyzer-clean (FC-013) | A diagnostic on the formatter's output | `VerifyFormatter` | adequate |
| Code-fix tests RH5412, RH5413, RH5417 (setter, method), RH5408, RH5401, RH5419, RH5404, RH7101 | Exact fix output under LF and CRLF, full verifier loop (re-analysis, convergence) | Other text, non-convergence, line-ending drift | `VerifyCodeFixWithEndOfLine`; `VerifyEachCodeFixWithEndOfLine` where two diagnostics are marked | adequate |

### Failure classes dismissed

- FC-001: no guard was narrowed to a symptom; the one predicate now inspects exactly the node that decides (the list's parent).
- FC-006, FC-022, FC-023, FC-036, FC-045: no rewrite of literals, identifiers, names, or types; the formatter only places and splits lists, and every proxy and fix output compiled where the input did.
- FC-007, FC-008, FC-009, FC-018, FC-043: no code-fix provider changed; the attribute-target fixes are no longer reached for these lists (their analyzers return first on the same predicate), and the fixes that format through the formatter converged in every `apply-fix.sh` run.
- FC-011, FC-012: no loop or phase interaction changed; `ApplyPlacement`'s loop and `TryReportChange` are untouched, and the second pass changed nothing.
- FC-014: no new rule.
- FC-024, FC-025, FC-026, FC-029: partial/explicit-interface members, expression-bodied kinds (operator, conversion operator, indexer, property, local function covered above), repeated tokens, and key/value layout are not decided by the changed predicate; the owner kinds were sampled above.
- FC-033, FC-034, FC-035: behavior change, not a reproduction; expected values come from the spec examples and the `return:` proxy on unchanged code (`04-test-implementer.md`), not from patched code; my proxy run on the head agrees.
- FC-037: not a comment-only change.
- FC-038–FC-042: no shape declared unsupported; the precheck is untouched.
- FC-044: the decision is syntactic (parent kind), not a model of a computed result.
- FC-046: no walk, recursion, or pairwise comparison added.
- Matrices: *Converted type and declared type*, *Cost on the analyzer path*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, *Tab width across formatter phases*, *Picking the last element*, *Tokens that touch once elastic trivia is removed*: none applies (no type reading, cost, anchored column, ordering fix, tab handling, positional pick, or `SyntaxFactory`-built node in the change). *Both sides of a removed token* (the comma the split removes), *Trivia in a gap*, *Parents of the handled node*, and *Documentation-comment ownership* apply and were sampled in the corpus above; every cell matched the `return:` proxy and was stable.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None_ beyond those already recorded in `00-lead.md` and the deferred register.

## thoenissen/Reihitsu#1131

### Scope

Same head and base as above; the issue changes only spec `Uses` references.

### Findings

_N/A — no finding._

### Checks

The `Uses` rows of `line-breaks-attributes-accessors.md` (SHARED-ATTR-003, -004, -006, -014, -018, -027, -028), RH5523, RH5524, and RH5529 (SHARED-ATTR-028) name requirements that FMT-BREAK-027's Why and the rule requirements reference; the architecture run of `08-spec-checker.md` (302 passed) checks them. No code, test, or visible output.

### Guard scope

_N/A — no predicate changed for this issue._

### Policy ownership

_N/A — no policy changed for this issue._

### Assertion adequacy

_N/A — no test for this issue._

### Failure classes dismissed

All: the issue changes only spec references, which reach no code.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- Commands: `scripts/format.sh` (corpus, proxy, second pass, LF and CRLF), `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only` for RH5501–RH5531, RH6007, RH6008, RH6013, RH6014, RH5033, RH5044, `scripts/apply-fix.sh` for RH5408, RH5417, RH7101, RH5412, RH5413, RH5404, `scripts/lane-check.sh behavior-change`. Fixtures under `/tmp/aud/`, outside the repository.
- No `scripts/build.sh` or `scripts/test.sh` run, so no `timing.log` entry: no finding turned on a test result, and nothing compiled changed after the cleaner's Release build and focused runs.
