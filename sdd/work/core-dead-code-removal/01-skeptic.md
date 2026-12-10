Role: skeptic
Commit: e870f38
Verdict: #1475: proceed; #1740: proceed

My prompt named no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Everything below comes from the issues (read through `gh api`), `00-lead.md`, and the code at e870f38.

## thoenissen/Reihitsu#1475

### Premise
The premise is real. `DocumentationCommentUtilities.ShiftContinuationExteriorMarkers` (`src/Reihitsu.Core/DocumentationCommentUtilities.cs:352`) has no caller in production code. The only other place that uses it is its own unit test.

- `rg -n 'ShiftContinuationExteriorMarkers' --glob '!sdd/work/**' .` finds two lines: the declaration and `tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.cs:264` (test `ShiftContinuationExteriorMarkersAppliesColumnOffset`). The search found nothing else in `src/` (analyzers, code fixes, formatter, CLI, playground), `tests/`, `sdd/specs`, `sdd/changes`, or `documentation/`, including string or `nameof` uses that reflection would need.
- No caller reaches the method, so no visible output depends on it (`sdd/policy.md`, *Supported inputs*). Removing it changes no analyzer, code-fix, formatter, or CLI output.
- The method's two private helpers stay in use. `RewriteContinuationExteriorMarkers` (line 513) and `CreateExteriorTrivia` (line 480) are still called by `AlignContinuationExteriorMarkers` (line 67), which production code calls. Only the shift lambda goes away, including its `Math.Max(0, currentColumn + columnOffset)` clamp.

### Mechanism and candidates
_N/A._ This is a dead-code removal, not a bug. The class "public Core member referenced only by its own tests" is enumerated under *Follow-up candidates*.

### Breaking inputs
- No input can break this change, because no caller passes one. None of the failure classes reach a change that touches no reachable code. None of the *Matrices for every change* apply: no token is removed by a fix or phase, no gap is touched, no node type is handled, and nothing on the analyzer path is walked.
- FC-031 (a stale comment): no other doc comment or `cref` names the method (the `rg` above), so nothing is left describing it.
- Coverage that stays: `AlignContinuationExteriorMarkersUsesRequestedColumn` (`DocumentationCommentUtilitiesTests.cs`, just above the deleted test) still exercises the shared path through `RewriteContinuationExteriorMarkers` and `CreateExteriorTrivia`. The deleted test has no assertion that needs to move.

### Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` (`DocumentationCommentUtilities`) | Must change: delete the method |
| Core tests | Must change: delete `ShiftContinuationExteriorMarkersAppliesColumnOffset` |
| Analyzer, code fix, Fix All | Not involved |
| Formatter phases, CLI | Not involved |
| Specs, rule docs, change doc | Not involved (no spec or doc names the method) |

### Refuse option
The refuse option is to make no change and keep the method. That keeps about 12 production lines and one test alive for no consumer. Removing them costs nothing at runtime and adds no type or mechanism. Declaring a shape unsupported does not apply, because no shape is involved. _None_ simpler.

### Output questions
_None._

### Internal choices
_None._

### Issue goals
- "Files or areas" names `src/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.cs`. That path is wrong: the file is `tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.cs`. The fix is to correct the path. No visible output changes.
- The "Done when" item says "every test project passes". The goal is sound. Running the default test set is the validator's job, so nothing needs to change here.
- The proposed `Lane: tooling` does not match the paths involved. The lead has already decided this (`00-lead.md`, decision 1).

### Architecture findings
_None._

### Follow-up candidates
See *Whole run*.

## thoenissen/Reihitsu#1740

### Premise
The premise is real. `UsingDirectiveOrderingUtilities.OrderUsings` (`src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs:344`) has no caller in production code.

- `rg -n 'OrderUsings\b' --glob '!sdd/work/**' .` finds the declaration plus `tests/Reihitsu.Core.Test/UsingDirectiveOrderingUtilitiesTests.cs` at lines 365 (a `cref`), 376, 418, 425, and 445. The search found nothing in `Reihitsu.Analyzer`, `Reihitsu.Analyzer.CodeFixes`, `Reihitsu.Formatter`, `Reihitsu.Cli`, the specs, or the docs, and no string or reflection use.
- Production code reaches the canonical order through `ComputeCanonicalOrder`, which `RH7207...Analyzer.cs:57` and `Formatter/.../UsingGrouping.cs:39` call. The RH72xx code fixes reach it through `ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync`, which runs `UsingDirectiveOrderingPhase` and then `GetUsings` and `WithUsings`. None of these paths goes through `OrderUsings`, so removing it changes no visible output.
- After the removal, the private `OrderSubset` (line 414) has no caller. It is used only at lines 346 and 347, inside `OrderUsings`, so it goes too. Its comment about positional leading-trivia reassignment goes with it (FC-031). `IsGlobalUsing`, `GetUsingDirectiveGroup`, `ComputeCanonicalOrder`, and `SyntaxTriviaUtilities.IsCommentTrivia` (still used at line 195) all keep production callers.
- How the two methods relate, read from the code and not executed: `OrderUsings` splits the global and local directives, runs `ComputeCanonicalOrder` on each part, and joins the results. `ComputeCanonicalOrder` already sorts global directives first (line 237), and its sort keys after that are the same within each part. So the two methods produce the same order. They differ only in leading trivia: when no directive carries a comment, `OrderSubset` reassigns leading trivia by position within each group. The tests compare `ToString()`, which leaves out leading trivia. So every order these tests assert is also what `ComputeCanonicalOrder` gives for the same input. The test implementer confirms this if it retargets any assertion.

### Mechanism and candidates
_N/A._ This is a dead-code removal, not a bug.

### Breaking inputs
No input can break this change, because no caller passes one. No failure class or matrix of *Matrices for every change* reaches it. The removal moves no token and touches no gap. The ordering fixes and `OrderingMoveSafety` are not involved, so the *Directive in the span an ordering fix moves* matrix does not apply either.

Here is what each test that calls `OrderUsings` asserts, and which existing test pins the same value on a member production code calls (`coverage-first.md`):

| Test (Core) | What it asserts | Already pinned by | Action |
|---|---|---|---|
| `OrderUsingsOrdersAliasesByTargetRootNamespace` | Aliases are ordered by target root, not alias name (`Z = A.B` before `A = Z.Q`) | `ComputeCanonicalOrderOrdersAliasesByTargetRootNamespace` (same property, Core); RH7207 `AliasUsingsAreGroupedByRootNamespace` | Delete |
| `UsingHelpersReorderCompilationUnitAndNamespaceUsings` | Mixed block order: global, then System, then other, then static, then alias. File-scoped namespace block through `GetUsings` and `WithUsings` | Order: `ComputeCanonicalOrderPlacesEveryGlobalUsingBeforeEveryLocalUsing`, `ExactSystemRootOrdersFirstAndGroupsOnlyWithItsChildren`, `ComputeCanonicalOrderKeepsOrdinalRootGroupsContiguousForEveryUsingType` (Core); RH7207 `GlobalDirectivesComeFirst`, `RegularThenStaticThenAliasDirectives`. Namespace scope: RH7207 `FileScopedNamespaceUsingGroupsAreReportedAndFixed` (production path through `GetUsings` and `WithUsings`) | See *Internal choices* |
| `OrderUsingsKeepsCommentWithItsDirective` | `OrderSubset`'s comment guard keeps a comment with its directive | The guard exists only in `OrderSubset`. On the production path, RH7207 `CodeFixPreservesAttachedCommentWhenReordering` pins that a comment travels with its directive | Delete (no assertion to move) |

None of these tests carries a `[Requirement]` tag. Only the `IsLedByComment` and `HasBlankLineAbove` tests further down the file carry tags (SHARED-USING-008/011). So `RequirementCoverageTests` loses no covering test.

### Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` (`UsingDirectiveOrderingUtilities`) | Must change: delete `OrderUsings` and the now-dead private `OrderSubset` |
| Core tests | Must change: the three tests in the table above |
| Analyzer RH7201–RH7207, their code fixes, Fix All | Must stay (they do not call `OrderUsings`) |
| Formatter `UsingDirectiveOrderingPhase` and `UsingGrouping` | Must stay |
| CLI | Not involved |
| Specs (`sdd/specs/shared/using-directive-ordering.md`), rule docs, change doc | Not involved (no spec or doc names the method) |

### Refuse option
The refuse option is to make no change and keep `OrderUsings`. That keeps about 45 production lines (`OrderUsings` plus `OrderSubset`) alive for no consumer. Those lines also carry their own trivia-reassignment policy, which has to be kept in step with the ordering policy. Removing them costs nothing at runtime and adds no type or mechanism. Declaring a shape unsupported does not apply. _None_ simpler.

### Output questions
_None._

### Internal choices
- **`UsingHelpersReorderCompilationUnitAndNamespaceUsings`: delete it, or retarget it to `ComputeCanonicalOrder`.** Its order assertions are already pinned (see the table). However, it is the only Core test that calls `GetUsings` on a namespace and `WithUsings` at all. Those members are still covered through production paths (RH7207 `FileScopedNamespaceUsingGroupsAreReportedAndFixed` and the formatter's using phase). Deleting the test loses only direct Core-level coverage of two public helpers. Retargeting keeps that coverage at the cost of a few test lines. No visible output is affected either way. Recommendation: retarget. That is what the issue's own "move the assertion to the member production code calls" asks for, and the Core test project is meant to cover the shared assembly directly.

### Issue goals
- "Files or areas" names `src/Reihitsu.Core.Test/UsingDirectiveOrderingUtilitiesTests.cs`. That path is wrong: the file is `tests/Reihitsu.Core.Test/...`. The fix is to correct the path. No visible output changes.
- "Move any assertion about the canonical order that no other test covers": every canonical-order assertion is already pinned (see the table), so the move comes down at most to the one retarget in *Internal choices*. No visible output changes.
- "The build and the Core tests pass": the goal is sound. Removing a public Core member can break any project that compiles against Core, so the default test set (validator) is the right check, not only Core.
- The proposed `Lane: tests` does not match the paths involved, because production code is deleted. The lead has already decided this (`00-lead.md`, decision 1).

### Architecture findings
None remain after the change. `OrderSubset`'s positional reassignment of leading trivia is a second way of deciding how trivia travels when directives are reordered. The formatter's `UsingDirectiveOrderingPhase` owns that decision on every production path. The removal deletes the second statement, so no shared decision is left with two owners.

### Follow-up candidates
See *Whole run*.

## Whole run

### Order of the stages
Neither issue has a bug to reproduce, so the test implementer has no failing test to write. The test deletions and the retarget compile against the current tree. If they land first, every commit builds, and the implementer's production deletion then compiles against tests that no longer reference the removed members.

### Follow-up candidates
Both issues are instances of one class: a public `Reihitsu.Core` member referenced only by its own tests, or not at all. I enumerated the class over the `public static` methods of `src/Reihitsu.Core` (253 names, matched by `rg -w` name across `src/` outside Core and within Core). Six more members have no caller in production code:

| Member | Declared at | References outside its declaration |
|---|---|---|
| `LineEndingUtilities.CountLineTerminators` | `src/Reihitsu.Core/LineEndingUtilities.cs:171` | none (no test either) |
| `SyntaxTriviaUtilities.GetLineIndentationTrivia` | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:594` | none (no test either) |
| `RegionDirectiveBlankLineUtilities.IsAdjacentToNonFormattableLine` | `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs:62` | none (no test either) |
| `SyntaxNodeUtilities.SpanContainsComment` | `src/Reihitsu.Core/SyntaxNodeUtilities.cs:73` | none (no test either) |
| `SyntaxTriviaUtilities.HasCommentDirectlyAbove` | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:276` | `tests/Reihitsu.Core.Test/SyntaxTriviaUtilitiesTests.cs` only |
| `TokenGapAnalysis.OfLeadingTrivia` | `src/Reihitsu.Core/TokenGapAnalysis.cs:96` | `tests/Reihitsu.Core.Test/TokenGapAnalysisTests.cs` only |

- Two limits on this scan: it matched names only, and it did not cover instance members, properties, or types. A name that is also used for an unrelated symbol elsewhere would have been missed, so the list is a lower bound.
- `gh api search/issues` finds no open issue for any of the six.
- They sit in the component this run already changes and put no visible output in question. The lead can either take them in as an adjacent fix or file one follow-up for the class. A test that guards the class (for example, an architecture test for public Core members without a production caller) would be a further follow-up option. Whether to file it is the lead's decision.
