Role: auditor
Commit: de42f8f117c137211f948ecd69ac5bc11e79afbb
Verdict: #1549: findings; #2237: pass

My prompt named the issues, the slug, the head and base SHAs, the handovers, and the timing-log prefix. It carried no intended fix, suspected cause, or hoped-for verdict. Nothing from memory was used.

## thoenissen/Reihitsu#1549

### Scope
Full audit. Head de42f8f, base `origin/main` d6bc83d (checked with `git ls-remote`, merged: `git merge-base --is-ancestor` holds). The diff `d6bc83d...HEAD` matches the handovers: 8 production files (+79/−79 as 06 states, plus the cleaner's member move), the tests of 05 and 07, the spec and change-doc edits of 02, 04, 07, and 10.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, `IsJoinedAttributeListGap` (`&& LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false`); FMT-BREAK-068's sentence "A comment, a directive, or disabled text in a gap keeps its line break (FMT-BREAK-001), and the column of the line it keeps is the indentation phase's" and the `O` half of its second example | auditor check 11 (a special case that only serves a shape that could be declared unsupported); FC-042's neighbour | – | PR-introduced | The join adds a local refusal that only serves one shape: a comment, a directive, or disabled text in one of the four FMT-BREAK-068 gaps (behind `[`, between the target and `:`, behind `:`, in front of `]`). The precheck could recognize that shape with a cheap check on the trailing trivia of the token in front of each gap and the leading trivia of the token behind it, as FMT-UNSUP-017 does for every other gap family of this rewriter. So declaring it unsupported is an option. `sdd/policy.md`, *Special cases do not grow the source*, says such an option is "escalated to the maintainer, never decided or dropped on the way". The skeptic dismissed it (03, *Refuse option*: "costs no special case … the generic join refusal … inside `CollapseTokenToSameLine` … already handle[s] it"). The implementation does not support that premise. `ContinuationJoinRewriter` joins through `LineBreakTriviaUtilities.JoinGaps`, which does not refuse. So the implementer added the guard above, the first gap family of this rewriter that is refused locally rather than declared. The class remarks still say: "No gap it joins holds a comment … the precheck refuses an input that holds one in the other gaps". FMT-UNSUP-017's *Why* records that the maintainer declared each earlier join's gaps "in the same change" (FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, the lambda `=>`). No output is wrong today: `[A /** d */⏎]`, `[A⏎#pragma …⏎]`, `[return⏎#if NEVER … #endif⏎: A]`, `[return: /* c */⏎A]`, and `[method: // c⏎A]` keep every comment, directive, and disabled text, LF and CRLF, and a second pass is stable (fixtures `/tmp/aud/f2`). The shape is rare: RH5044 reports every comment inside an attribute list. | The lead escalates it (escalation 10) with the next batch, before publishing. The options to put to the maintainer: (a) declare a comment, a directive, or disabled text in the four FMT-BREAK-068 gaps unsupported (a new row of FMT-UNSUP-017's table, or an FMT-UNSUP requirement of its own). That deletes the guard above, the trivia sentence of FMT-BREAK-068 and the `O` half of its example, and turns `AttributeListBracketJoinTests.TriviaInAGapKeepsItsLineBreak` and `CommentBehindTheOpeningBracketOfAParameterListKeepsOneParameterPerLine` into refusal tests. (b) Do not declare, and keep the local refusal as built. The policy calls (b) usually enough for a single construct; (a) matches how this rewriter's other gaps were decided. A wider shape — any comment or directive between an attribute list's brackets, which is RH5044's shape — would also delete `AttributeListShapeUtilities` line 101's split guard, `AttributeTargetFormattingRewriter` line 228's placement guard, and FMT-STRUCT-028's and FMT-BREAK-027's comment carve-outs. It is not #1549's shape, so per policy it belongs in a change of its own. Until the answer, the run keeps the local refusal; no code change is needed now. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which gaps FMT-BREAK-068 joins (`IsJoinedAttributeListGap`) | The token pair of one gap: `[` whose parent is `AttributeListSyntax` (gap behind it), `]` whose parent is `AttributeListSyntax` (gap in front of it, a trailing comma in front included), `:` whose parent is `AttributeTargetSpecifierSyntax` (both sides) | FMT-BREAK-068's four gaps. `JoinedGapUtilities.GetGap` and the precheck have no row for them. FMT-STRUCT-028/029 (the split copies the specifier, the merge keeps a line break behind `[`) | The spec's qualifiers each became a condition: "behind `[`", "between the target name and its `:`", "between `:` and the first attribute", "in front of `]`", "in every attribute list, wherever it stands" (no owner condition). No `:` of a `NameColon` or an argument, and no `]` of a collection or index, is matched | holds |
| Trivia refusal of that join | `previousToken.TrailingTrivia` and `token.LeadingTrivia` through `SyntaxTriviaUtilities.ContainsUnjoinableTrivia`: `//`, `/* */`, `///`, `/** */` (structured or not, FC-040), directive, disabled text | `CollapseTokenToSameLine` in the attribute placement uses the same Core predicate | Same predicate, same two trivia lists, so the spans agree (FC-001, FC-005) | holds, but see finding 1 |
| Where the join runs (FMT-BREAK-063, FMT-BREAK-062, FMT-BREAK-024) | `LineBreakPhase` order: `ContinuationJoinRewriter` (48) runs after `LineBreakInitializerRewriter` (43) and the first conditional run (42), and before the list, property-layout, attribute, second conditional, and array-initializer rewriters | FMT-BREAK-063: does not count for argument, parameter, index, and angle lists, conditionals, and array initializers; counts for FMT-BREAK-022 constructs | Constructed: `b ? [⏎A] (int x) => x : …`, `new F[] { [A⏎] (int x) => x, … }`, `Take([⏎A] (int x) => x, 1)`, `int this[[⏎A] int i, int j]`, `class G<[⏎A] T, U>`, `record R([property:⏎A] int X, int Y)`, and `int P { [return⏎: A] get … }` each end on the joined lines. `[null, [⏎A] (int x) => x]` gets one element per line (FMT-BREAK-022 counts). An object initializer is decided as written, as for every other join of this rewriter (see *Hints*) | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The gaps inside an attribute list that are joined | `rg -n "AttributeTargetSpecifierSyntax\|OpenBracketToken.*AttributeList" src/Reihitsu.Formatter`: only `ContinuationJoinRewriter.IsJoinedAttributeListGap` joins them; `AttributeTargetColonSpacingRule` writes the space behind `:` on one line (FMT-SPACE), which is not a join. The merge's removal of trivia in front of the first list's `]` (FMT-STRUCT-029) is the stretch the merge rewrites, decided before this phase | one owner |
| A list in front of `]` / behind `[` on one line | RH6013/RH6014 report whitespace on one line; no rule reports the line break (P11), as FMT-BREAK-068's *Why* states | no second owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributeListBracketJoinTests.SpecExample…`, `GapsAreJoinedOn…` (both), `LineBreakInFrontOfTheClosingBracketBehindATrailingCommaIsJoined`, `SplitListWithAWrappedSpecifier…`, `DocumentationCommentInFrontOfAJoinedListKeepsDocumentingTheMethod` | Exact output after one pass, every owner FMT-BREAK-068 names | Any differing character, a second pass that moves anything, a phase run alone that changes the output, either line ending | `AssertRuleResult` (LF and CRLF, two passes, `PhaseStabilityCheck`) | adequate |
| `AttributeListBracketJoinTests.TriviaInAGapKeepsItsLineBreak` (8 rows), `CommentBehindTheOpeningBracketOfAParameterListKeepsOneParameterPerLine` | The line break next to the trivia stays; output is a fixed point | The trivia joined onto the line, or an unstable second pass | `AssertLineBreakIsKept` | adequate for the line break. The disabled-text row checks the `#endif` line, not the disabled `B,`; FMT-PIPE-021's parse-back check in `FormatterPass` covers its loss. Cells not tested — `/** */` and directives in front of `:` or `]` — run through the same symmetric predicate; constructed in `/tmp/aud/f2` (K2–K5), they hold |
| `ParameterAttributeJoinInsideListTests.LineBreak{Behind…,InFrontOf…}IsJoinedAndLeavesTheListOnOneLine`, `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketIsJoinedInTheLastCreatedList`, `AccessorTriviaInFrontOfTheClosingBracketIsRemoved`, `RH6014…FormatterTests.VerifyContinuationLineClosingAttributeBracketIsJoinedAndStaysAnalyzerClean` | Changed expectations: exact output, or formatter output plus analyzer-clean | As above; for RH6014, a diagnostic on the formatter's output | `AssertRuleResult` / `VerifyFormatter(source, fixed)` | adequate |

### Failure classes dismissed
See *Whole run*; the walk covers both issues.

### Architecture findings
_None._

### Hints
_None_ beyond *Whole run*.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Scope
Full audit, same head and base as above.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | none | – |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| "A lambda's own list" (`AttributeTargetUtilities.IsLambdaAttributeList`) | `attributeList.Parent is LambdaExpressionSyntax` | FMT-BREAK-027, FMT-STRUCT-028/029, SHARED-ATTR-027 all name "an `AttributeListSyntax` whose parent is the lambda expression". The formatter's `AttributeTargetFormattingShared.UsesParameterLayout` (placement and shape) and the analyzer's `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope` read this one helper | Identical, by construction. A simple lambda with a list does not compile (CS8916), so `LambdaExpressionSyntax` versus `ParenthesizedLambdaExpressionSyntax` makes no reachable difference. A lambda's parameter lists (parent `ParameterSyntax`) and a local function's lists in a lambda block (parent `LocalFunctionStatementSyntax`) are excluded, as the specs require | holds |
| The merge of a lambda's lists by target | `AttributeTargetUtilities.HaveSameTarget`: no specifier and `method:` resolve to Method on a lambda, and `return:` to ReturnValue; `type:` (`IsIgnoredTypeTarget`) and unknown specifiers never match | FMT-STRUCT-029: "A `type:` list and a list whose specifier names no target the compiler knows … MUST NOT be merged" | Constructed: `[A] [type: B]` and `[A] [foo: B]` stay two lists; `[method: A] [B]` becomes `[method: A, B]`; `[A] [return: B] [B]` becomes `[A, B] [return: B]` (`/tmp/aud/f1`, `/tmp/aud/f2`). No merge moves an attribute to another target, so meaning is unchanged (FC-006) | holds |
| Rule scope in the code-fix bases | `TargetAttributePlacementCodeFixProviderBase.IsAttributeListInScope` and `TargetAttributeListShapeCodeFixProviderBase.IsAttributeListInScope` keep `target == Target` | The analyzer base now also excludes a lambda's own list | They differ, but a fix only acts on the list a reported diagnostic locates, and on that list's same-owner siblings. A lambda's list is never reported, and no declaration's list has a lambda's list as a sibling, so outcomes agree (06 justifies the same) | holds; cleanup under *Follow-up candidates* |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "A lambda's own attribute list" | `rg -n "is (Parenthesized)?LambdaExpressionSyntax" src --type cs`: `AttributeTargetUtilities.IsLambdaAttributeList` only (`GetAttributeLists`/`WithAttributeLists` switch on the owner type, which is not this decision). Readers: `AttributeTargetFormattingShared.UsesParameterLayout`, `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope`. The old private copy in `LineBreakListRewriter.SpansLinesAfterThisPass` is deleted | one owner |
| Rule scope (`IsAttributeListInScope`) | the analyzer base and the two code-fix bases, with overrides in RH5513, RH5514, RH5530, RH5531 (analyzer and fix), each calling `base` | three statements, pre-existing; the difference is justified above → cleanup candidate |
| RH5205's withholding for an attributed lambda | `RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider` line 71 (`AttributeLists.Count == 0`) | unchanged (RH5205-004); 00-lead already registers whether it is still needed |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LambdaOwnAttributeListLayoutTests` (all 10 methods), `ParameterAttributeJoinInsideListTests.SpecExampleLambdaOwnLists…`, `LineBreaksBehindTwoOwnListsOfDifferentTargets…`, `ListElementAttributeLayoutSinglePassTests`, `IndexList*` tests, `AttributeListStructuralFinalOutputTests.Lambda*`/`ParamListsOfALambdaAreMerged`, `ArgumentListClosingParenthesisJoinTests` | Exact layout of a lambda's lists in 14 parents, every token behind the list, block column under `(`/`async` (FMT-INDENT-028), merge by target, the comment row as written | Any differing character, LF or CRLF, a second pass, a phase run alone | `AssertRuleResult` | adequate |
| `LambdaOwnAttributeListLayoutTests.TriviaBehindTheListKeepsItsLineBreak` (6 rows) | The line break behind the list stays across a comment, directive, or disabled text | The line joined | `AssertLineBreakIsKept` | adequate (the `/** */` own-line row is dropped, as registered) |
| `RH55xx…AnalyzerTests.VerifyNoDiagnosticForTheOwnAttributeListsOfALambda` (17 classes, `LambdaOwnAttributeListSources.EveryTarget`) | No RH5501–RH5531 diagnostic on a lambda's own list, whatever its target, line, or count | Any diagnostic. The source holds, for each class, a list its rule reports on `main` (red in all 17 per 05) | `Verify(source)` | adequate. The source has no repeated-target pair for RH5514/RH5528 (`[A] [B]`), but the sibling check in `TargetAttributeListShapeAnalyzerBase` sits behind the same early `IsAttributeListInScope` return that the tested cells reach |
| `RH5513…VerifyDiagnosticForTheListOfALocalFunctionBesideALambda`, `RH5524…VerifyDiagnosticForTheListsOfALambdasParameter` | The boundary: neighbours keep being reported (FC-003) | No diagnostic | `Verify(source)` | adequate |
| `RH5111…VerifyFixOfADeclaratorKeepsTheAttributeListOfTheLambdaOnItsLine`, `RH3202…FixKeepsTheAttributeListOfALambdaInTheExpressionOnTheLambdasLine` | Fix output through `FormatNode`/document formatting (FC-028), LF and CRLF | A differing fix result | `VerifyCodeFixWithEndOfLine` | adequate |
| `RH5513`/`RH5514…FormatterTests` (3 new) | Formatter output is analyzer-clean (FC-013) | A diagnostic on the formatter output | `VerifyFormatter` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None_ beyond *Whole run*.

### Follow-up candidates
- **Cleanup: the rule-scope predicate is stated in three bases.** `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope` (now with the lambda exclusion), `TargetAttributePlacementCodeFixProviderBase.IsAttributeListInScope`, and `TargetAttributeListShapeCodeFixProviderBase.IsAttributeListInScope` (`target == Target`). No defect, because no lambda list reaches a fix. This is a rule stated in more than one place: per `findings.md`, *Architecture findings*, it goes to the deferred register as a cleanup, not to the tracker.

## Whole run

### Checks 1–12
1. **Against the specs.** I checked FMT-BREAK-027, -013, -014, -062, -063, -024, -068, FMT-STRUCT-028/029, SHARED-ATTR-001/013/015/022/024/027, and RH5513/5514/5527/5528-001 against the code and against fixtures `/tmp/aud/f1`–`f5` (formatted twice, LF and CRLF, each compiled first). Every example class the skeptic listed holds, with these results:
   - parents, including a conditional, a switch arm, an array initializer, a cast, a nested lambda, and an interpolation: on one line;
   - tokens behind the list (`static`, a return type, `async`, another list): on the lambda's line;
   - block columns: under the lambda's `(` or `async`;
   - merges by target: as FMT-STRUCT-029 states;
   - FMT-BREAK-068 owners (assembly, delegate, enum member, type parameter, indexer parameter, multi-line accessor, record parameter, local function, lambda): joined.

   Both issues' goals are addressed, or dropped with a recorded decision: #1549's split-fix addendum by row 9.
2. **Failure classes.** See *Dismissed* below.
3. **Classes.** Finding 1 is not a defect class. No defect was confirmed.
4. **Guard scope.** See the tables above.
5. **Policy ownership.** See the tables above.
6. **Assertion adequacy.** See the tables above.
7. **Code quality.**
   - `IsLambdaAttributeList` is a small public Core helper with full XML documentation.
   - `IsJoinedAttributeListGap` is O(1) per token.
   - `SpansLinesAfterThisPass` lost its two-mode replay and is simpler.
   - No duplicated logic was added.
8. **Comments.**
   - Every changed summary describes the new code, and the four methods of `LineBreakListRewriter` no longer mention the lambda exception (FC-031).
   - One sentence in `ContinuationJoinRewriter`'s remarks reads stale next to finding 1, until the maintainer answers: "No gap it joins holds a comment …".
   - `git diff … -- '*.cs'` adds no `TODO` and no tracker number.
9. **Scope.** `scripts/lane-check.sh behavior-change`: "confirmed". The edit to `sdd/formatter-architecture.md` is row 14's adjacent fix. Nothing else falls outside the run.
10. **Visible output decided.** Every changed expected value is decided:
    - lambda layout and merge: answers 1A and 2A;
    - other targets on a lambda: row 10 (rare shape, change doc decision 5);
    - the brackets join, the trailing-comma `[A,⏎]` included: row 3 (decision 3) and FMT-BREAK-068's "in front of `]`";
    - the collection-expression row: unchanged FMT-BREAK-063 (row 12);
    - the RH5111 and RH3202 fix outputs: change doc item 5, which follows 1A;
    - the RH5513 and RH5514 pages: drop lambdas from the owner list, which follows 1A and 2A;
    - the RH5514 and RH5528 sources moved to local functions: they keep `main`'s behavior for local functions;
    - the split fix for `[method:⏎A, B]`: no expected value changed (row 9 keeps `main`).
11. **Cost of special cases.** Finding 1.
12. **Structure.** _None._

### FC-013 sweep
I formatted `/tmp/aud/f1`, then ran `apply-fix.sh --diagnostics-only` over it for every RH2xxx, RH3202, RH5xxx, RH6xxx, and RH7xxx rule. Only RH2004, RH7002, and RH7305 report, on the fixture's top-level type declarations, which the change does not touch. RH5205, RH5513/5514/5527/5528, and RH6013/6014 report nothing.

On the formatted `/tmp/aud/f2`, RH5044, RH6013, RH6014, RH5513, RH5514, RH5527, RH5528, RH5205, RH6021, RH5517, RH5523, and RH5524 report only RH5044. That is on the two lists that hold a comment, and is expected.

`apply-fix.sh RH5307 /tmp/aud/f5`, an index list around an attributed lambda with a line break inside or behind its list: no diagnostic. The formatter joins the list (P11).

### Failure classes dismissed
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix changed. The attribute rules' fixes are no longer reached for a lambda's list. The RH5111 and RH3202 fixes change only through the formatter and are tested.
- FC-011: no loop was added.
- FC-012: the join runs after the merge, which keeps the line break behind `[`, and after the split, which copies the specifier. Nothing undoes the other: two passes are stable on f1–f5.
- FC-022, FC-023: no literal or identifier is rewritten.
- FC-025: the arrow-body parent converted to a block is in `AttributedLambdaWrittenOnOneLine…`.
- FC-026: `[A] [A]` merges to `[A, A]`, which is CS0579 before and after.
- FC-029, FC-036, FC-045: not reachable.
- FC-032: the full projects ran at 1964958. The later changes are the cleaner's member move, Markdown, and the `main` merge, which only touched analyzer-test usings. The Release build is green, and the validator runs the default set.
- FC-033, FC-034, FC-035: the spec examples are used verbatim, both line endings are run, and the expected values were red before the code.
- FC-037: no text-only claim.
- FC-038 to FC-042: no shape declared. FC-042's neighbour is finding 1.
- FC-044: no computed result is modelled.
- FC-046:
  - `SelectJoinableGaps` adds O(1) per token, and `IsLambdaAttributeList` is O(1).
  - `SpansLinesAfterThisPass` keeps the per-element attribute visit that argument lists already had.
  - `LongExpressionCostTests.IndexListsNestedAroundAnAttributedLambda…` still guards the nested case.

The classes that reach the change were traced or constructed and hold:
- FC-001 to FC-005, FC-019 to FC-021 (the trivia matrix on each of the four gaps and behind a lambda's list: `/* */`, `/** */`, `//`, `#pragma`, `#if` with disabled text, a blank line, same line and own line), FC-006, FC-010, FC-013, FC-015 to FC-017, FC-024, FC-027, FC-028, FC-031, FC-040 (the predicate covers structured documentation trivia).
- *Documentation-comment ownership*: the join touches no trivia in front of `[`, so `///` and `/** */` in front of the first list keep their member, as `DocumentationCommentInFrontOfAJoinedListKeepsDocumentingTheMethod` pins and K6 in f2 shows.

### Hints
- An object initializer is decided as written, also when a line break a later join of the phase removes is its only wrap. Examples: `new H { F = [A⏎] (int x) => x }`, and equally `new H { G = y.⏎GetHashCode() }` and `new H { G = -⏎y }`, which never touch the run's code. FMT-BREAK-063 lists neither object initializers among constructs where the line break counts nor among those where it does not. This is pre-existing and unrelated to the run. No damage; corpus not searched.
- A lambda's list with a line break between two attributes (`[A,⏎B] (int x) => x`) keeps it, as a parameter's list does (FMT-BREAK-062). No requirement names the lambda for that gap, and no test pins it. FMT-BREAK-068 says such a gap is "kept or removed as other requirements state". No damage; corpus not searched, so rare.

### Commands
- `scripts/compile-fixture.sh /tmp/aud/f{1,2,3,4}`
- `scripts/format.sh` twice over `/tmp/aud/f1`, `f1crlf`, `f2`, `f2crlf`, `f3`, `f4`, `f5`
- `scripts/apply-fix.sh --diagnostics-only <id> /tmp/aud/f1|f2`
- `scripts/apply-fix.sh RH5307 /tmp/aud/f5`
- `scripts/lane-check.sh behavior-change`

No `build.sh` or `test.sh` run was needed, so the timing log has no entry of mine.
