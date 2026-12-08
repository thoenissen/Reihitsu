Role: auditor
Commit: ec1b9de6e6542f7c2d20c82df12f84ab617828d4
Verdict: findings

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing of that kind to ignore.

## Scope

- Head `ec1b9de6e6542f7c2d20c82df12f84ab617828d4` (checked out).
- `origin/main` is `f487f27d9a2684c3c4de9d737c994c40810cfc2e`, confirmed by `git ls-remote origin refs/heads/main`, and it is an ancestor of the head.
- This is a full audit, the first of the run.
- The diff matches the handovers:
  - production: `SyntaxIndentationUtilities.TryGetEnclosingBraces` added, `IsIndentingAncestor` reads it, `IsBetweenBraces` deleted; `GetScopeBraces` deleted and `HasUnusableEnclosingScope` reads the Core owner;
  - tests: the 21 tests of `02-test-implementer.md`, the two helpers, and the cost test;
  - the handovers.
- `scripts/lane-check.sh bug-fix`: confirmed.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, `TryGetEnclosingBraces` (`position > openBrace.SpanStart`), as read by `TargetAttributePlacementCodeFixProviderBase.HasUnusableEnclosingScope` | FC-001, FC-002, FC-003 | – | PR-introduced | The enclosure test compares the list's start with the opening brace's `SpanStart` strictly. A missing opening brace is a zero-width token at the end of the previous token's full span. When the list's `[` has no leading trivia, it starts at exactly that position, so the namespace "does not enclose" the list. The SHARED-ATTR-012 guard then skips the scope, and the fix is offered with the namespace level dropped from the SHARED-ATTR-008 count. That is exactly what SHARED-ATTR-012 forbids. On `origin/main` (and on the test commit ba22cd90, before the change) the fix is withheld. Counterexample, RH5505: `using System;\n\nnamespace N\n[Serializable] internal class C\n{\n}\n}\n` (`{` missing after `N`; `[` at column 0). The head offers the fix and writes `namespace N\n[Serializable]\ninternal class C\n...`, the class at column 0 instead of its depth. The class members follow. | Make a missing opening brace enclose a list that starts at its position. For example, compare with the brace's end, `position >= openBrace.Span.End`. That is identical to today's test for a present brace (width 1). It keeps the list's own declaration excluded, because its brace comes after the list. `IsIndentingAncestor` is unaffected, because it also requires both braces present. Add the boundary cell (FC-003) next to `RH5505…NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace`: the list at column 0, and the list on the namespace's line, LF and CRLF, with `VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>`. |

**Class of finding 1.** The guard decides whether a scope with a missing opening brace encloses the list. It fails when the list's first token starts at the missing brace's zero-width position. Members, each run on the head through `TryApplyCodeFixAsync` in a scratch worktree that is now deleted:

| Member | Head | `main` |
|---|---|---|
| Namespace, `[` at column 0 on the next line, LF | **fix offered** (wrong) | withheld |
| Namespace, `[` at column 0 on the next line, CRLF | **fix offered** | withheld |
| Namespace, `[` on the namespace's line after a space (`namespace N [Serializable] internal class C`) | **fix offered**, writes `namespace N [Serializable]\ninternal class C` | withheld |
| Namespace line ends in `// c`, `[` at column 0 on the next line (the comment is trailing trivia of `N`) | **fix offered** | – |
| `namespace N /* c */ [Serializable] …` on one line | **fix offered** | – |
| `[` indented on the next line (`RH5505…NamespaceIsMissingItsOpeningBrace`) | holds (withheld) | withheld |
| `/* c */` or `//` comment line in front of `[` (leading trivia of `[`) | holds (withheld) | – |
| The list is not the namespace's first member | holds (withheld) | withheld |
| Missing closing brace of any enclosing kind | holds: a descendant always ends before the closing brace | – |

Other scope kinds with a missing opening brace do not reach this member. I parsed each candidate shape: block, type, enum, accessor list, switch statement (same line and next line), and array initializer with a lambda.

- None of them puts an attribute list at a missing opening brace of an ancestor.
- The type and the enum do not take the following members.
- The switch statement and the accessor list lose the list, or the list's first token is `case`.

So the class is the namespace, for every rule whose target can be a namespace member, all of which go through the same base guard: RH5505, RH5507, RH5509, RH5521, and RH5525. The parser-shape claim is checked for these kinds only, not exhaustively.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does a scope's brace pair enclose the list (`TryGetEnclosingBraces`) | `attributeList.SpanStart` strictly between `openBrace.SpanStart` and `closeBrace.SpanStart`, with missing braces at their zero-width positions | SHARED-ATTR-012 "whose braces enclose the attribute list". The level `ComputeBaseIndentLevel` would count if the brace were present. | Disagree when a missing opening brace sits at the list's start | finding 1 |
| Missing-brace arm (`openBrace.IsMissing \|\| closeBrace.IsMissing`) | the enclosing scope's two braces | `IsIndentingAncestor` requires both present | Complementary: a scope the count drops for a missing brace is exactly one the arm withholds for, apart from the finding 1 boundary | ok |
| Column arm (first enclosing scope outside anchors) | open brace of the innermost enclosing scope | SHARED-ATTR-021 "innermost opening brace that encloses the list"; former `found.Open.SpanStart < attributeList.SpanStart` | Equal for present braces: a descendant list always ends before the scope's closing brace | ok |
| Type declared with a semicolon | `OpenBraceToken.IsKind(None)` | the former `Open.RawKind == None` skip; the former `IsBetweenBraces` on default tokens (false) | Agree | ok |
| The list's own declaration | not enclosing, because its braces follow the list | SHARED-ATTR-012 (enclosing only); the count's `IsBetweenBraces` was already false there | Agree (cell 6 now follows the spec) | ok |
| `IsIndentingAncestor` (the count) | `TryGetEnclosingBraces` && both braces present; the switch-section arm is unchanged | former `IsBetweenBraces` (false on a missing brace, strict comparisons) | Identical for every input | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Brace-scope kinds and their braces that the SHARED-ATTR-008 count uses | `rg -n "AccessorListSyntax \w+ (=>\|:)\|case AccessorListSyntax" src` and `rg "IsBetweenBraces\|GetScopeBraces" src tests`: `SyntaxIndentationUtilities.TryGetEnclosingBraces` (owner); `GetScopeBraces` and `IsBetweenBraces` are gone | One owner. The skeptic and the implementer keep `GetIndentingScopeRange` deliberately: it holds the layout model's question (missing brace means no range, no initializers, switch sections included). `RegionDirectiveUtilities.IsWithinElementBody` and `AttributeTargetFormattingRewriter.StandsInOneLineProperty` decide other things. ok |
| Callers of the count | `rg "ComputeBaseIndentLevel\(\|TryGetEnclosingBraces\|IsIndentingAncestor\(" src`: `TargetAttributePlacementCodeFixProviderBase` only (`GetIndentationTrivia`, `HasUnusableEnclosingScope`, `IsOffItsDepthColumn`) | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 7 cell-6 tests (RH5505 class, record (closing brace), and class (opening brace); RH5507 struct; RH5509 enum (closing and opening brace); RH5521 interface), LF and CRLF | The fix is offered when only the list's own declaration misses a brace, and writes the SHARED-ATTR-008 column | The fix is withheld, or it writes other text or other line endings | `VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing`. It checks the parse shape (own brace missing, no ancestor brace missing), one diagnostic on the list, the exact fixed text, and no diagnostic on the result. | ok |
| 12 cell-5 tests (namespace, block, switch statement, object, collection, array and `with` initializers, anonymous object, enum, accessor list), LF and CRLF | The fix is withheld when an enclosing brace is missing | An action is registered | `VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<TScope>`. It checks that exactly that brace is missing among the list's ancestors, one diagnostic on the list, and no action. | ok. The boundary member of finding 1 is missing (FC-003), listed there. |
| `RH5505…NoFixIsOfferedForASemicolonRecordWhenTheEnclosingBraceIsOffItsDepthColumn` | The walk continues past a braceless type to the off-column outer brace | A fix offered | `VerifyNoCodeFixIsOffered` | ok |
| `RH5513…FixIndentsAMethodOfAnExtensionBlockAtTheBlocksDepth` | An extension block counts as a level | Another column | `Verify`: exact text, Fix All, iterations | ok |
| `TargetAttributePlacementCodeFixProviderBaseCostTests.RegisteringTheFixGrowsLinearlyWithTheNestingDepth` | Registration cost grows linearly with the brace depth | A per-registration ratio above 16 between 1600 and 200 nested blocks | Own helper. Parsing is outside the timed region (the root is cached before measuring), the exact fixed text is checked at both depths, and the bound sits between linear (8) and quadratic (64). The test implementer saw a ratio of 57 with a quadratic guard. | ok |

## Failure classes dismissed

- FC-004, FC-005, FC-019, FC-020, FC-021: the change edits no gap and no token. The trivia in front of `[` only moves the boundary of finding 1, and is enumerated there.
- FC-006, FC-022–FC-025, FC-029, FC-036, FC-045: no rewrite changes, and no literal, identifier, member kind, rename, or type reading is involved.
- FC-007, FC-008, FC-009, FC-030: the fix's edit is unchanged. The cell-6 tests check that no diagnostic remains. Fix All runs through the same registration guard and is pinned by each class's `FixAllCorrectsEveryDiagnostic`.
- FC-010–FC-014, FC-028, FC-038–FC-043: the formatter is not changed. The placement edit does not pass through the formatter, and no unsupported shape is involved.
- FC-015, FC-016: resolved by the change. No third owner was found (*Policy ownership*).
- FC-018: no naming fix.
- FC-026: no token re-resolution.
- FC-027: the nested semicolon type (cells 2 and 3) and the enclosing kinds are covered.
- FC-031: the summaries of `HasUnusableEnclosingScope`, `TryGetEnclosingBraces`, and `IsIndentingAncestor` describe the new code. The stale "mirror / checks parity explicitly" text is gone.
- FC-032: no formatter change.
- FC-033, FC-034: the reproductions run through the code-fix path under LF and CRLF.
- FC-035: the expected values come from SHARED-ATTR-008 and SHARED-ATTR-012, and were failing before the implementation.
- FC-037: not a text-only change.
- FC-044: the guard reads parser tokens and models nothing computed elsewhere.
- FC-046: each ancestor costs O(1), and there is one `ComputeBaseIndentLevel` per call. The cost test pins it.

Matrices: *Cost on the analyzer path* is covered by the cost test. *Parents of the handled node* is covered by the skeptic's dispatch table and cells 5, 7, and 8. *Trivia in a gap* applies only to the gap the guard inspects in front of `[`; its members are in finding 1. *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type and declared type*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, and *Tab width across formatter phases* do not reach a change that edits nothing.

Visible output (check 10):

- The cell-6 outputs are demanded by unchanged requirements (SHARED-ATTR-012 limits withholding to enclosing braces, RH55xx-003 requires the fix, and SHARED-ATTR-008 gives column 0). Decision 2 in `00-lead.md` records this.
- The no-fix expectations come from SHARED-ATTR-012 and SHARED-ATTR-021.
- The extension-block column comes from SHARED-ATTR-008's brace count of a type declaration, and pins existing behavior.

No expected value is undecided.

Cost of special cases (check 11): nothing added serves only a rare class. The diff deletes 33 production lines net.

## Architecture findings

_None._ The run resolves the two-owner finding the issue names. Finding 1 is a boundary of the new single owner, not a second owner.

## Hints

- The summary of `TryGetEnclosingBraces` says "This is the one list of those kinds and their braces". `GetIndentingScopeRange` in the same file still switches over an overlapping set of brace kinds (namespace, `BaseTypeDeclarationSyntax`, block, switch statement, accessor list) for the layout model's question. The phrase is correct for "the kinds `ComputeBaseIndentLevel` counts", but a reader may take it as broader. Wording only, and pre-existing in substance.
- Its sentence "A brace the parser could not find still encloses by the position the parser gave it" is where finding 1 lives. Whoever repairs the comparison should restate this sentence to match.

## Follow-up candidates

_None._
