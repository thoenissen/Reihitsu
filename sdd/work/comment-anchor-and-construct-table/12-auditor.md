Role: auditor
Commit: 4b1d7c96330e68c59a457d430fe2e2afe1a79f6d
Verdict: #1097: pass; #1098: pass

First, full audit. State verified: `HEAD` is the SHA above, `git ls-remote origin refs/heads/main` gives 2ad336e23ba83049e94fafbe83ddb0c38e549046, which is `origin/main` here and an ancestor of `HEAD`. The diff is the one `07` to `09` describe. The prompt held no intended fix, suspected cause, or hoped-for verdict. "Main" below is a clone of 2ad336e built outside the repository; both formatters were built in Debug.

## thoenissen/Reihitsu#1097

### Scope

Head 4b1d7c9, base 2ad336e; full audit of `FluentChainAnalysisHelper`, `FluentChainUtilities`, `CommentPositionUtilities.IsBinaryOperator`/`IsTypeTestOrConversion`/`IsValidInsideRegion`, RH5049, its rule page, SHARED-COMMENT-007 and -009, RH5049-001, FMT-UNSUP-011.

Requirements: every example of the issue has its decided verdict and a regression test (the seven chain examples; `is Color.Red`, `is null`, `+ b`). The sentence that RH5048 and the region rules never report the same comment is dropped by decision 1; the PR has to state it.

Checked beyond the tests: 40 comments in one file that compiles but for two errors outside the comments' positions, verdicts written down before the run, `apply-fix.sh --diagnostics-only RH5038`: all 40 as SHARED-COMMENT-006 to -009 give them (15 reported). Among them null-conditional assignments (`a?.Next?[0] /*c*/ .Next = b`, `a?[0] /*c*/ .Next = b`), roots `typeof(P)`, `int`, `G<int>`, `base`, `this`, a cast and a unary operator in front of the chain, `is` behind `==`, and a mixed chain with `?[0]` twice.

### Findings

_N/A — no finding._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsAnchoredLink`: the comment stands before a link with a link in front of it | The token's parent, then the receiver leftwards to the chain's root; every ancestor for a pattern | `IsGapWithin` and `IsOwnedByNestedConstruct`, asked only when it is false | The token must be the operator's first token, so gaps inside `!.`, `?.`, `!?.` do not count; a link in parentheses, an argument, or an index is not reached | holds |
| `HoldsLink` behind `?[0]` | `GetConditionalAccess`: the nearest conditional access whose right side holds the binding, an assignment in between included | Roslyn's nesting of `?.` | One step per access, right- and left-nested | holds |
| Pattern exclusion: any `PatternSyntax` ancestor | Every ancestor | The `QualifiedNameSyntax` behind `is`, which is no member access | Both report; a `when` clause and an arm's value have no pattern ancestor | holds |
| `IsBinaryOperator` without `is`/`as` | The token and its parent | `IsTypeTestOrConversion`; the precheck's own test for FMT-UNSUP-011 | A token directly in a binary expression is its operator; the precheck does not call either method and refuses the same inputs as before | holds |
| RH5049 behind `is`/`as` | The previous token | The region rules, which report the comment on the other side | Two positions, no shared one | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment before a chain link stays valid | `FluentChainAnalysisHelper.IsAnchoredLink`, one caller | one owner |
| What a binary operator is for the comment rules | `CommentPositionUtilities.IsBinaryOperator`; callers RH5049 and `IsValidInsideRegion` | one owner |
| Which links a chain has | `FluentChain` (SHARED-CHAIN-001) and `FluentChainAnalysisHelper` | two models by the maintainer's decision; the change doc and the class summary state the difference (anchor, `->`) |
| Which token starts a link operator | `FluentChain.GetLinkOperatorTokens`; `FluentChainUtilities.GetLinkOperator` with `FluentChainAnalysisHelper.GetReceiver`/`IsOperatorStart`/`IsMemberLink` | the copy exists on main and is part of the separate model; traced equal for `.`, `?.`, `!.`, `!?.`, and the tests pin each form; cleanup, see *Follow-up candidates* |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5038ChainAnchorAnalyzerTests` | The verdict in front of every link form, attached part, operator part, root, and name position | A missing or an extra diagnostic at the marked span | `Verify`, spec examples under LF and CRLF | adequate |
| `RH5049TypeTestAndConversionAnalyzerTests` | A report behind every form of `is`/`as`, none in front or behind a pattern operator | as above | `Verify` | adequate |
| Nine rewritten tests of RH5038, RH5039, RH5049 | The decided verdict | as above | `Verify` | adequate |
| `CommentPositionAnalyzerBaseCostTests`, the two chain tests | The anchor search is linear for one comment | Growth above the bound | `AnalysisCostVerifier` | adequate for the new search; many comments in one chain are not guarded, which `06` and `00-lead.md` record |
| `FluentChainUtilitiesTests` | `!` starts `!.` | Another token kind | direct call | adequate; the new `++` side is pinned by `Q++ /*c*/ .ToString()` |

### Visible output

Every changed expected value is decided by the issue, answers 1A and 2A of batch 2, or row 14 of *Decisions taken*. The rule page's sentence is answer 1A.

### Failure classes dismissed

- FC-001, -002, -003: traced above, both sides of each boundary are tested.
- FC-015: see *Policy ownership*. FC-016: every parent kind the operators can have was traced.
- FC-046: measured faster than main in `07`; the ancestor walk per comment is main's.
- FC-004, -005, -006 to -014, -018 to -030, -032, -036, -038 to -045: no rewrite, no fix, no formatter code, and no type is involved; FMT-UNSUP-011 is reworded only.
- FC-017, -033, -034, -035: expected values come from the spec; the issue's own shapes are tested. FC-031: summaries read, all describe the new code. FC-037: no text-only claim.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

- Cleanup: `FluentChain.GetLinkOperatorTokens` calls itself the one statement of which tokens form a link operator; `FluentChainUtilities.GetLinkOperator` and the private helpers of `FluentChainAnalysisHelper` state it again, as their predecessors on main did. No defect: they agree on every operator both know, and only the second knows `->`. It damages no code; no corpus hit applies.

## thoenissen/Reihitsu#1098

### Scope

Head 4b1d7c9, base 2ad336e; full audit of `ConstructDelimiterUtilities`, its five consumers, `ListElementInteriorUtilities`, `ListElementInteriorJoinRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `RootConstruct`, SHARED-COMMENT-006, FMT-BREAK-015, -046, -063, FMT-PIPE-024, FMT-INDENT-013.

Requirements: all seven examples of the issue have their verdict and a test; analyzer and list-element join read one table. FMT-INDENT-013 keeps the wide boundary by decision 2, derived from the same table.

Checked beyond the tests:

- **Formatter, generated statements.** 36,500 documents, random line breaks between all tokens of nested switches, patterns, initializers, lambdas, queries, conditionals, strings, `for` headers, tuples, and indexes; 12,000 of them also with comments, `#if`, and `#pragma` in the gaps, 8,000 with lines over the maximum length; a fifth with CRLF. On `HEAD`, a second run changes none, and no token or comment is lost. For 35,000 of them, main's formatter was run on the output of `HEAD` and changes none, so each result, a brace of an array initializer included, is the layout main gives the joined text. About 2,430 of the 35,000 differ from main's own output. Of the 12,000 with comments, 4,095 come back unchanged, mostly because the precheck refuses them, so about 7,900 test the joins.
- **What stays.** In the outputs without comments, the `switch`, `{ … }`, and `(` lines still in front of a delimiter were sampled: all stand in a query clause, between a construct's delimiters, or outside a list element, as FMT-BREAK-015 states.
- **Code fixes.** RH5206 on 466 fixtures (18 switched-on expressions, 13 contexts, with and without a break in front of `switch`), LF and CRLF: all fixed in one iteration. Formatting the results changes only the list, collection, or conditional around the fixed node, never the node. RH5206, RH5302, RH5308, RH5111, RH5301, and RH5201 on 400 random fixtures: the same status per fixture as main.
- **Cost.** Deeply nested patterns, array creations, and switches (depth 50 and 200) and lists of 1,000 and 4,000 elements grow as on main.
- `Reihitsu.Cli --check` over `src` and `tests`: 0 of 2472 files.

### Findings

_N/A — no finding._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `StandsBetweenDelimiters` | Behind the opening delimiter up to and including the closing one; all of a query body | One predicate for the comment rules, the join, and the node-level fact | Same call | holds |
| `IsOwningConstruct` | Every token of the construct, but not a collection's `[` | The narrow question above | Different on purpose (FMT-INDENT-013). The switch section of the old list is gone, but the switch statement around it holds the same tokens; the two pattern clauses are new but lie inside a recursive pattern that already counted | holds |
| `StandsInsideConstruct` | From the token's parent up to the element or root, that node included | `LiesInListElement`, which asks it about the root's first token | A root's own delimiters decide its inner lines; its first token never stands behind them | holds |
| `IsBraceOfAnotherOwner` | An opening brace; for a property clause its lines, for an array initializer the gap behind the brace | FMT-BREAK-022's rewriter, which runs before; FMT-BREAK-046's, which runs after | Empty object, collection, `with`, and anonymous initializers, empty switches, and empty blocks get their own lines from their owners also when written on one line, so none is left half joined | holds |
| Gap in front of a string over several lines | The token behind the gap | The interpolated-string test below it | Verbatim, raw, and interpolated alike | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Constructs and their delimiters | `ConstructDelimiterUtilities` | one owner |
| Which braces count for the indent level | `ConstructDelimiterUtilities.TryGetEnclosingBraces`; callers `SyntaxIndentationUtilities` and `TargetAttributePlacementCodeFixProviderBase` | one owner, moved with the same body |
| Which scopes indent their children | `SyntaxIndentationUtilities.GetIndentingScopeRange` | another question, unchanged |
| Line of an array initializer's brace | `ArrayInitializerBraceLineBreakRewriter`; the join does not judge the initializer | one owner (decision 8) |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5038NestedConstructDelimiterAnalyzerTests`, `IsOwnedByNestedConstruct…` | Both sides of every delimiter of every construct in the table | A missing or an extra diagnostic; the other ownership | `Verify`; direct call | adequate |
| `ConstructInsideListElementJoinTests`, `ArrayInitializerBraceInListElementTests` | Exact output in one pass, the kept side, trivia in the gap | Other text, a changing second pass, a difference under CRLF | `AssertRuleResult` | adequate |
| `ReihitsuFormatterNodeJoinedConstructTests`, two new tests | The node-level result on both sides of the boundary | Other text | `FormatNodeInDocumentAsync`, LF and CRLF | adequate |
| Fix tests of RH5111, RH5206, RH5302, RH5308, RH5401, RH5419 | The fix's exact result; for the last two, that it is offered | Other text, a remaining diagnostic, no fix | code-fix verifiers, LF and CRLF | adequate |
| `SpecExampleKeptLineInFrontOfAnOpeningDelimiter…` | The wide boundary keeps its columns | Another column | `AssertRuleResult` | adequate |
| Cost tests | Linear, or comparable to the one-line form | Growth above the bound | cost helpers | adequate |

The dropped formatter half of `IsOwnedByNestedConstruct…` (decision 16) is replaced by stronger output tests on both boundaries.

### Visible output

Every changed expected value is decided by the issue, answers 1A to 4A of batch 1, answer 3A of batch 2, rows 4 to 6 and 11 of *Decisions taken*, or an unchanged requirement (FMT-BREAK-022 for `{ Length:⏎1 }`, the wrap by width for the long line).

### Failure classes dismissed

- FC-001, -002, -003, -015, -016: see the two tables. FC-004, -005, -019 to -022: the join refuses every comment, directive, and disabled text through the shared check; the comment runs above lost none.
- FC-007, -009, -013: fix runs above; RH5206 on two switches behind each other makes no progress as often as on main. FC-008: Fix All is tested for RH5206.
- FC-010, -011, -012, -027, -028: the runs above. FC-032: fix results were gathered on the audited formatter.
- FC-006, -018, -023 to -026, -029, -030, -036, -045: no token is added, replaced, or renamed, and no type is read. FC-014: a formatter-only decision, as FMT-BREAK-015 says.
- FC-038 to -043: no shape is declared, and no phase brings a comment into a declared one. FC-044: the join no longer needs a later rewriter's result (decision 8). FC-046: cost runs above.
- FC-017, -033 to -035, -037: expected values come from the spec; no text-only claim. FC-031: summaries and comments of every changed method read.

### Architecture findings

_None._ Both structures the skeptic named are changed as decisions 8 and 9 say.

### Hints

_None._

### Follow-up candidates

_None._ The RH5206 candidate of `00-lead.md` is unchanged by this run.

## Whole run

- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.
- Scope: no edit outside the run. The edit of `TargetAttributePlacementCodeFixProviderBase` follows from decision 19.
- Special cases: none added that a refusal would replace.
- No tracker number, `TODO`, or commented-out code in the changed source.
- No `scripts/build.sh` or `scripts/test.sh` run: no finding turned on a test.
