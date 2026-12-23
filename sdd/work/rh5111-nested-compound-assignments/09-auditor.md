Role: auditor
Commit: eb7a8ef5acd17e3340e056aed678cd77b4092709
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

One finding, medium, about structure. No wrong report, wrong fix, or unaddressed requirement was found. Both issues share one mechanism, one code path, and one set of tests, so everything but the requirement check stands under `## Whole run`.

## thoenissen/Reihitsu#1155

Addressed. RH5111-001 to RH5111-006 hold for a simple assignment that is the whole value of a declaration's `=`: the parent check is gone and nothing else skips a place. Answer 1A is met. Findings and tables: see `## Whole run`.

## thoenissen/Reihitsu#1649

Addressed. All 13 kinds are registered, and the list equals `SyntaxFacts.IsAssignmentExpression` (pinned by `VerifyRegisteredKindsCoverEveryAssignmentExpressionKind`). Answers 2A and 3A are met; the resource text is the answered text. Findings and tables: see `## Whole run`.

## Whole run

### Scope

Head `eb7a8ef5`, base `dedcf313` (`git ls-remote` agrees; it is the merge base, so `main` is merged). Full audit. The diff is what the handovers describe: 3 production files, 4 test files, the rule page, the change doc, 4 specs, `sdd/work/`.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| #1 | medium | `src/Reihitsu.Analyzer/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.cs:158` (and its `using Reihitsu.Analyzer.Rules.Spacing`) | none (check 7, unnecessary coupling) | – | PR-introduced | The layout rule RH5111 reads its kinds from an internal field of another rule's analyzer, `RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.AssignmentExpressionKinds`. A search over the analyzers and code fixes (rules, `Core`, `Base`) found no other rule that uses another rule's analyzer class. Kinds that two rules share stand in `src/Reihitsu.Analyzer/Core`: `MemberBodyUtilities.MemberKinds` (RH2008, RH2009), `RangeVariableDeclarationUtilities.DeclarationKinds` (RH4105, RH4124). What RH5111 reports now depends on a field that RH6023 owns for its own registration, and the field's summary ("rather than hand-listing the kinds again at the registration call") knows no second user, so a change made for RH6023 alone would change RH5111. No output is wrong today, and a second list would be worse (FC-015). | Move the one list, with its completeness test, to a neutral owner in `Reihitsu.Analyzer/Core` that both analyzers read, and let its summary say so. No output changes. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which assignments are judged (parent check removed, 13 kinds) | every `AssignmentExpressionSyntax` | `LineBreakAssignmentRewriter.VisitAssignmentExpression`, no condition on kind or parent | equal | ok |
| Is it wrapped | line of the target's end, of the operator, of the value's first token | the joins of FMT-BREAK-016, both gaps | equal; formatter output is not reported, long lines wrapped by width included (run) | ok |
| Fix withheld in front of the operator (renamed only) | trailing trivia of the previous token, leading trivia of the operator | `WouldJoinAcrossUnjoinableTrivia` in `NormalizeOperatorPlacement` | same predicate, same two tokens | ok |
| Fix withheld behind the operator | the node or chain context the fix formats | `PrecheckPhase` (FMT-UNSUP-020), every `AssignmentExpressionSyntax` | same node is asked and formatted (FC-043) | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Kinds of assignment expressions | `AssignmentExpressionKinds` in RH6023's analyzer, read by RH6023 and RH5111 | one owner, in the wrong place: #1 |
| Trivia that blocks a join | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`; forwarder in `LineBreakTriviaUtilities` | ok |
| Context of an assignment behind `?.` | `FluentChain.GetOutermostChainNode`, no condition on the operator | ok |
| Other checks for `SimpleAssignmentExpression` | RH3002, RH2001, `BlankLineSpacingPolicy` | other decisions, not this policy |

### Assertion adequacy

E, G, C, F as in 05-test-implementer.md.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| E and C spec examples | reported spans and exact fix text, LF and CRLF | a missing or shifted span, another text | `Verify`, `VerifyFixAllInOneIterationWithEndOfLine` (each single fix and one Fix All) | ok |
| E `EveryOperatorIsReportedAndJoined` | 13 operators, three wraps, statement and declaration, one-line form silent | a kind not registered | same | ok |
| E `AssignmentInEveryPlace…` (63 places, `=` and compound) | no place is skipped, the code around stays | a parent check | exact text, both endings | ok |
| E `AssignmentWithoutACompoundForm…`, `LineBreakBehindTheRef…`, `WrappedEqualsSign…` | `with`, `ref`, deconstruction reported; the other side silent | a widened or narrowed reach | exact text; `Verify` | ok |
| E `OuterFixCorrectsEveryNestedAssignment` | one diagnostic each, one application | a second iteration | iteration counts and exact text | ok |
| E `InnerFixLeavesTheWrappedConstruct…`, `FixLeavesTheCodeOnTheLine…` | nothing outside the assignment moves | an edit outside | exact text | ok |
| E `FixOfAMultiLineValueMatches…` | fix equals the formatter | another layout | comparison with formatter output, then clean | ok |
| G trivia tests | report kept, no action, 11 trivia kinds in both gaps; not reported on one line; offered outside the gaps | an action, a lost comment | `VerifyNoCodeFixIsOffered`, exact text | ok |
| G mixed pairs | inner and outer fix decided separately | the other diagnostic lost, a fix offered for it | iteration counts, then no action on the rest | ok |
| Fix All scenarios of E and G; F | one Fix All; formatter output clean | more iterations; a diagnostic left | base classes | ok |

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"`: 460 passed, 0 failed.

Visible output (check 10): every new expected value follows from 1A, 2A, 3A or an unchanged statement of RH5111-003 to RH5111-006. The rule page follows them as well.

### Fixtures run

Own fixtures outside the repository, `scripts/apply-fix.sh RH5111`, LF and CRLF, removed afterwards. All reached `fixed`, and the layout of each assignment matched `scripts/format.sh`, apart from what RH5111-004 leaves as written: multi-line values in both parts of a `for` header, a tuple, an argument, a condition, a second field declarator, and a property; chains behind `?.` inside a conditional branch, a declaration, and as the value of another assignment; `ref`, pointer, lambda default, switch arm, interpolation hole, and disabled text next to the assignment; raw and verbatim strings and blank lines in the gap.

One difference was seen and is not a finding: with a tab in front of the statement, the fix aligns a raw string's lines with the tab counted as one column, as FMT-PIPE-017 states for node-level targets.

### Failure classes dismissed

- FC-001, FC-002, FC-003, FC-016, FC-027: no condition on kind or parent is left; both sides of the boundary are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: both gaps hold for every trivia kind of the matrix (test G, guard table).
- FC-006, FC-022, FC-023, FC-026: no token changes; raw and verbatim strings run.
- FC-007, FC-008, FC-010, FC-012, FC-013, FC-014, FC-028: fixes converge, one Fix All suffices, formatter output is clean; the formatter is unchanged.
- FC-009, FC-030, FC-043: the fix asks about and formats the same node; the code around stays.
- FC-011, FC-024, FC-025, FC-029, FC-036, FC-018, FC-045, FC-044: no loop, member rewrite, key/value layout, rename, type read, or modelled result.
- FC-015: one owner per policy; its place is #1.
- FC-031: the changed summaries and comments describe the code; the summary of `AssignmentExpressionKinds` is part of #1.
- FC-017, FC-032 to FC-035: exact assertions under both endings; the focused run is on the audited commit; expected values are derived from the spec.
- FC-037: not claimed as text-only.
- FC-038 to FC-042: no shape is declared.
- FC-046: constant work added per node, no new walk; nested `=` chains already took this path.

Checks 8, 9, 11: no `TODO`, commented-out code, or tracker number; no edit outside the scope; no special case was added, one was removed.

### Architecture findings

_None._ #1 is a misplaced single owner, not a decision that two components own or copy.

### Hints

- `squad/deferred/rh5111-nested-simple-assignment.md` still exists, and `anonymous-member-and-let-equals-on-own-line.md` still offers widening RH5111, which the new non-goal rules out. Both are on the lead's publishing list in 00-lead.md; neither is done in the audited tree.

### Follow-up candidates

_None_ beyond the attribute argument in 01-spec-author.md.
