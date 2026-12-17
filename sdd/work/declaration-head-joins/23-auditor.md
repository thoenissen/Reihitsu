Role: auditor
Commit: 70151133080fa0c7ef0b441ef6f4d223413bfb8c
Verdict: #2117: findings; #2118: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: thoenissen/Reihitsu#2117 and #2118 (both `agent-filed`), `00-lead.md` (*Maintainer answers*, last entry; *Decisions taken*, rows 21–25), `16-auditor.md`, handovers `17` to `22`, the change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, the spec diff, and the repair diff.

## Scope

- Head `70151133080fa0c7ef0b441ef6f4d223413bfb8c` is checked out. `origin/main` is `74577ea34de2879e689427a52c0a3f2b65ea8a00` and is an ancestor of the head (merged in 9d5b735).
- The merge is pure `main`: `git diff 0640426 HEAD -- . ':!sdd/work'` is byte-identical to `git diff 9e8e845 74577ea` (the previous base to the new one). So the merge adds nothing of the run's own.
- This is the repair delta against 5e4ebdb, the commit `16` audited. The production delta is two files: `PrecheckPhase.DeclarationType.cs` (one line of logic plus its summaries) and `PrecheckPhase.cs` (doc comments). The test delta is the new `UnsupportedRefTypeCommentTests.cs` and additions to `DeclarationKeywordJoinTests`, `CliDeclarationKeywordAndDesignationCommentEndToEndTests`, and the RH5302 tests. `RefTypeKeywordGapTriviaTests.cs` was added and deleted inside the round, so it is absent from the tree. The spec delta widens FMT-UNSUP-024 and adjusts FMT-BREAK-066 and FMT-INDENT-034, plus the change doc. This matches handovers `17`, `19`, and `20`.
- The repair widened FMT-UNSUP-024, as the maintainer answered (row 22). That widening is the repair's own surface, so I audited it fully: its guard, its counterparts, its cost, and its tests. Scope did not grow beyond it.
- `scripts/lane-check.sh behavior-change`: confirmed.
- How it was measured: fixtures under `/tmp/aud23/` (outside the repository), run through `scripts/format.sh --force` on the head, and timed with `date` around each run.

## thoenissen/Reihitsu#2117

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | FMT-UNSUP-024 now refuses every comment, directive, and disabled text between two tokens of any `RefTypeSyntax` or `ScopedTypeSyntax`. `FindTriviaInsideDeclarationType` makes the node its own owner. Every member #1 listed is refused: the 14 positions, × 3 gaps (behind `ref`, between `ref` and `readonly`, behind `readonly`), × 8 trivia kinds, are in `EveryCommentAndDirectiveInAGapOfARefTypeIsUnsupportedInEveryPosition`, and documentation modes and builds have their own tests. The code-fix path #1 traced (RH5302 over `typeof(ref // c⏎int) == null && …`) is withheld (`VerifyTriviaInsideARefTypeInTheFormattedExpressionWithholdsFix`). I also measured members outside the test's list. `new List<ref // c⏎int>()`, a type argument of an object creation, is refused at (7,30) with exit 2. `typeof(ref // c⏎int)` under CRLF is refused at (5,27), and the file stays byte-identical. The two comments #1 called stale (the `ContinuationJoinRewriter` remarks and the `JoinedGapUtilities` summary) are now true as written. |
| Hint of `16` (own-line `/* */` adds a blank line) | superseded | That input is now refused. |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.DeclarationType.cs`, `FindTriviaInsideDeclarationType`, the line `var refType = node is RefTypeSyntax or ScopedTypeSyntax ? (TypeSyntax)node : null;`, called once per descendant from `PrecheckPhase.AddLastCandidates` | FC-046 | – | PR-introduced | Each `ref` type walks every token of its own subtree with `FindTriviaBetweenTokensOfType`. A `ref` type nested inside another `ref` type's type arguments is walked again by every `ref` type that encloses it. So the precheck's cost grows with the square of the `ref`-type nesting depth. The pre-existing `DeclarationTypePrecheckCostTests` guard this exact pattern ("a walk of each type's … subtree from each of them") for a declaration's type, but no test covers nested `ref` types. Measured with whole-document `scripts/format.sh`, the file refused, so only the parse and the precheck run. Inputs are `typeof(ref A<ref A<…ref /* c */ int>…>)`; a trivial file takes 1.7 s:<br>• depth 1500: 3.7 s;<br>• depth 3000: 7.2 s;<br>• depth 6000: 23.7 s.<br>Over the 1.7 s baseline, doubling the depth from 3000 to 6000 multiplies the time by about four. The same depth-6000 input with only the innermost `ref` (`typeof(A<A<…ref /* c */ int>…>)`) takes 2.5 s. So the cost is the nested walk, not the parse. Neither `main` nor 5e4ebdb walks a `ref` type outside a declaration's type. The input parses without a syntax error and only reports CS1073, so the CLI and the node-level check a code fix makes when it registers both reach it. Only absurd, non-compiling code holds it; at a depth like the cost tests' `GenericDepth = 400` the extra time is milliseconds. Members of the class:<br>• fails: a `ref` type nested in a `ref` type, along the axis "`ref`-type nesting depth";<br>• holds: a declaration's `ref` type, walked by two owners, which is linear (a factor of two);<br>• holds: `scoped ref`, one extra level, which is linear;<br>• holds: nesting without inner `ref` types (measured above);<br>• no other owner of FMT-UNSUP-024 nests itself. | Have each token walked by one owner only. One option is a `descendIntoChildren` predicate in `FindTriviaBetweenTokensOfType` that does not descend into a nested `RefTypeSyntax`/`ScopedTypeSyntax`, because that node is its own owner. The outer walk must still read the leading trivia of the nested type's first token and the trailing trivia of its last token, which lie between the outer type's tokens. Then add a nested-`ref` case to `DeclarationTypePrecheckCostTests` with and without the shape. The other option is the lead's: accept the cost for this rare, non-compiling class and record it as a decision. |
| 3 | low | `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs`, the type summary ("except the gaps inside a `ref` or `scoped` type, which it refuses inside a declaration's type (FMT-UNSUP-024)") and the `RefTypeKeyword` summary ("refused by FMT-UNSUP-024, not by FMT-UNSUP-017, where the type is a declaration's type"); `sdd/formatter-architecture.md` line 18, the seventeenth shape of `PrecheckPhase` ("between two tokens of a declaration's or a parameter's type, a lambda's return type, a conversion operator's type, or the name of an explicit interface specifier (FMT-UNSUP-024)") | FC-031 | – | PR-introduced | All three state FMT-UNSUP-024's scope before the widening: refused only where the type is a declaration's type. The repair's own summaries in `PrecheckPhase.DeclarationType.cs` and `PrecheckPhase.cs` name "a declaration's type or a `ref` or `scoped` type" as two things. So read in the code's own vocabulary, these sentences say a `ref` type elsewhere is not refused. The two `JoinedGap.cs` sentences were added by this run in 91282cd, and the run already edits `formatter-architecture.md`. Not a repeat of #1: #1's decision, the join against the refusal, now holds. These are stale statements of the refusal's former scope, and #1's comment list did not name them. | Add "or a `ref` or `scoped` type wherever it stands" (or equivalent) to each of the three, and drop "where the type is a declaration's type" from the `RefTypeKeyword` summary. Comments and documentation only. |
| 4 | low | `tests/Reihitsu.Cli.Test/EndToEnd/CliDeclarationKeywordAndDesignationCommentEndToEndTests.cs`, the summaries of `RefTypeUsingAliasSource` and `RefTypeTypeofSource` ("The auditor's example of …") | – (comment quality, check 8) | – | PR-introduced | The summaries name a role of a squad run, whose handovers are deleted before the merge. A reader cannot act on "the auditor's example", and no other source comment in the repository refers to a squad role (`rg -i "auditor\|skeptic" tests src`). | Describe the input instead, for example "An end-of-line comment behind the `ref` of a using alias's `ref` type, which starts in line 1, column 15". Comment only. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Refuse trivia inside a `ref`/`scoped` type (FMT-UNSUP-024, widened) | Every `RefTypeSyntax`/`ScopedTypeSyntax` in `node.DescendantNodesAndSelf()`. For each, the trailing trivia of every token but the last and the leading trivia of every token but the first, nested types included. The trivia is comments, directives (including `#region` and `#pragma`), and disabled text (`FindFirstUnsupportedOperatorTrivia`) | `ContinuationJoinRewriter.IsJoinedGap`, arm `JoinedGap.RefTypeKeyword` (unconditional). It joins the trailing trivia of `ref`/`readonly`/`scoped` with the leading trivia of the next token, where `GetKeywordGapBehind` keys on the token kind and its `RefTypeSyntax`/`ScopedTypeSyntax` parent | The join's span lies inside the refusal's span for every such node: the keyword is never the type's last token, and the next token is the inner type's first token. A missing inner type is a syntax error, and FMT-PIPE-005 leaves the tree unchanged | ok |
| Node-level locality (FMT-UNSUP-003) | A `ref` type is the owner of its own shape; an input holding only its inner type holds no owner | `ContinuationJoinRewriter` joins a gap only when the root holds both of its tokens. With the inner type as root, the keyword lies outside it | Agree. A declaration's bare `ref` type as a root is now refused, where before it was formatted. No caller passes that root (decision 18; `03-skeptic.md`, 16 call sites) | ok |
| Which reason wins when shapes overlap | `AddLastCandidates` order: FMT-UNSUP-017, 018, 020, 021, 022, then 024, 025, 023 | FMT-UNSUP-024's "the reason and the location are then the other requirement's" | Agree (FMT-UNSUP-009 and FMT-UNSUP-004 come earlier still) | ok |
| Type-argument hand-over (`ListElementInteriorJoinRewriter.IsOwnedGap` → `ContinuationJoinRewriter`) | `RefTypeKeyword` gaps in a type argument list | The refusal above | A formatted input now holds no trivia in such a gap | ok (this was the open part of #1) |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Trivia between two tokens of a type is refused | `PrecheckPhase.FindTriviaBetweenTokensOfType`, reached only through `FindTriviaInsideDeclarationType` (`rg -n "RefTypeSyntax\|ScopedTypeSyntax\|RefTypeKeyword" src`). No other copy | one owner |
| What counts as a `ref`/`scoped` type | `JoinedGapUtilities.GetKeywordGapBehind` (the join) and `FindTriviaInsideDeclarationType` (the refusal): two decisions keyed on the same two node kinds. `PrefixKeywordSpacingRule` reads `RefTypeSyntax` for spacing only | They agree. These are different decisions, not a duplicated policy |
| Reason text | `PrecheckPhase.DeclarationTypeCommentReason`, unchanged (decision 25); the tests mirror it in `RefTypeCommentReason` and the CLI test's `RefTypeReason` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnsupportedRefTypeCommentTests.SpecExample…`, `EveryCommentAndDirective…` (336), `DocumentationComment…` (84), `ConditionalGroup…` (28), `RefTypeIsCheckedWhereverItStands`, `RefTypeInDisabledTextIsNotChecked` (X defined) | Refused, input unchanged, reason and span of the first trivia, under LF and CRLF | Formatted, another reason, or another span | `AssertUnsupportedFor` | adequate |
| `…RefTypeWithoutTriviaIsSupportedInEveryPosition`, `…CommentInFrontOfOrBehindTheRefTypeIsSupported`, `…RefTypeInDisabledTextIsNotChecked` (X undefined) | Not refused, and a second pass is stable | Refused, or a second-pass change | `AssertSupported` | adequate for the boundary. The join output itself is pinned by `DeclarationKeywordJoinTests.KeywordsOfARefTypeOutsideADeclarationsTypeJoinTheTokenBehindThem` (`AssertRuleResult`: exact output, two passes, LF and CRLF) |
| `…FormatDocumentAsyncRefusesTheShape`, `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | Every entry point returns its input unchanged and reports reason and location; the method beside the shape is formatted | Changed output, no report, or the neighbour left unformatted | Direct entry-point calls, LF and CRLF | adequate |
| `…NodeThatHoldsOnlyAPartOfTheRefTypeDoesNotHoldTheShape`, `…FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003 locality; the answer for built nodes (FC-043) | A partial node refused, or a whole node not refused | `FindUnsupportedSyntax`, `FormatNode` | adequate |
| `…OutputOfTheFormatterIsNotUnsupported` | FMT-UNSUP-005 closure | Output refused or changed on a second pass | Two `FormatSyntaxTree` passes, LF and CRLF | adequate |
| CLI `TriviaInsideARefTypeOutsideADeclarationIsReportedAsUnsupported` | Exit 2, the exact error line, file unchanged | Any difference | `Program.Main` | adequate |
| RH5302 `VerifyTriviaInsideARefTypeInTheFormattedExpressionWithholdsFix` | Fix withheld, diagnostic kept, LF and CRLF | Fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| (missing) a cost test for nested `ref` types | — | — | — | part of finding #2 |

### Failure classes dismissed

Evidence byte-identical to `16` is reused for everything the repair did not move: the type, namespace, using, and designation joins and their refusals.

- FC-001 and FC-002: see *Guard scope*. The refusal covers the whole node, so "inside", "between two tokens", and "wherever it stands" are explicit conditions.
- FC-003: both sides are tested. Without trivia the input is supported; trivia in front of or behind the type is supported; trivia inside is refused; disabled text with and without `X` is covered.
- FC-004, FC-005, and FC-019 to FC-021: the trivia axis has 8 kinds plus documentation comments, a `#region` is caught by the same classifier, and the join never meets trivia (*Guard scope*).
- FC-006, FC-022 to FC-026, FC-029, FC-036, and FC-045: the change rewrites nothing and reads no literal, name, or type.
- FC-007 to FC-009 and FC-030: the code-fix outcome is withheld through SHARED-FIX-010. RH5302 is pinned, and every fix asks `FindUnsupportedSyntax` about its formatted node.
- FC-010 to FC-012: precheck only; the two-pass checks are in the join and closure tests.
- FC-013 and FC-014: no rule reports this shape.
- FC-015 and FC-016: one owner (*Policy ownership*). Positions beyond the test's list were measured (object creation's type argument).
- FC-017: see *Assertion adequacy*.
- FC-027, FC-039: a `ref` type nested in a type argument, and a lambda in a field initializer, are tested. `DescendantNodesAndSelf` has no stop.
- FC-028, FC-041: all entry points and the partial node are tested. The change of locality for a declaration's bare `ref` type root reaches no caller.
- FC-031: finding #3.
- FC-032: the build and test results were gathered after 6512523, the round's only compiled change. The merge 9d5b735 brings `main`'s tooling and RH5404 changes, and the lead's build on the merged head is green.
- FC-033 to FC-035: the tests use #1's own inputs, under both line endings and through the CLI. The expected values are refusals derived from the spec, not from code output.
- FC-037: not a text-only change.
- FC-038: no phase moves a comment between two tokens of a type. A comment behind a `ref` type's last token is its trailing trivia, outside the span. Pinned by four closure cases.
- FC-040: three documentation modes are tested.
- FC-042: `rg` finds no formatter or code-fix guard that serves only trivia inside a `ref` type. The `RefTypeKeyword` arm carries no `WouldJoinAcrossUnjoinableTrivia` check, which is the change doc's *Deleted* entry, and the diff matches it. `ListElementInteriorJoinRewriter`'s guard serves every other list element and stays (change doc, *Checked and kept*).
- FC-043: `FindUnsupportedSyntaxAnswersForABuiltNode` and RH5302.
- FC-044: nothing computed is modelled; the check is syntactic.
- FC-046: finding #2.

### Architecture findings

_None._ The join and the refusal share the decision as designed: the precheck refuses and the phase joins.

### Hints

- No test pins that a declaration's own `ref` type, given as a node-level root on its own, is now refused (FMT-UNSUP-024's new node-level sentence). No caller passes that root (`sdd/policy.md`, *Supported inputs*), so no test is required. I mention it only because the spec sentence changed what such a root returns.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

Pass. The repair changes nothing of #2118: no file of its surface (`GetPatternDesignationGap`, `PatternDesignationJoinTests`, the designation rows) is in the repair diff. `16`'s verdict and evidence stand unchanged.

## Whole run

### Visible output is decided (check 10)

- The refusal of trivia inside a `ref` type outside a declaration (formatter result, CLI line, exit 2) is decided by the maintainer's answer A (row 22), and its reason text by decision 25.
- `typeof(ref⏎int)`, `typeof(ref readonly⏎int)`, `using R = ref⏎int;`, and `M<ref⏎int>()` becoming one line are decided by decisions 23 and 24 (rare shape).
- RH5302 being withheld is decided by SHARED-FIX-010 together with the answer.
- No rule page changed.

### Cost of special cases (check 11)

The production change implements a shape the maintainer declared. It adds no guard to a phase or a code fix, and the declared deletion is absent from the diff, as the change doc lists it. Finding #2 is about cost, not about a special case.

### Scope (check 9)

Every edit is within #2117's repair. The merge is pure `main`.

### Comments (check 8)

No `TODO` and no tracker number in the repair's added lines. Stale or process-bound comments are findings #3 and #4.

### Commands

```shell
scripts/lane-check.sh behavior-change
scripts/format.sh --force /tmp/aud23/{a,b,c,d}          # refusal and join probes; c twice for stability
scripts/format.sh --force /tmp/aud23/{triv,cost1,cost2,c6r,c6p,cost3}   # timing, wrapped in date +%s.%N
```
