Role: auditor
Commit: 85135def3b2625adb302e7caf7bc0eae2acfc765
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It gave the SHAs, the slug, the lane, and the handover list.

## Scope

- Head: 85135def3b2625adb302e7caf7bc0eae2acfc765. The checkout is at this SHA, and the tree is clean.
- Base: `origin/main` = 4350724c2c38b1da0919bfed41857d9707d8f57e. I re-read it with `git ls-remote`, and `git merge-base --is-ancestor` confirms it is merged.
- This audits repair round 1 only: the delta `e8608472..85135def` against the audit in `13-auditor.md`.
  - Production: `EmptyTypeDeclarationSemicolonAnalysisUtilities` (+56/−22) and a summary-only edit of `ConditionalGroupUnitUtilities`.
  - Tests: one new class, `DeclarationClosingBraceSemicolonDirectiveInsideTests`, and new tests in five existing classes.
  - Specs: FMT-STRUCT-031, an FMT-STRUCT-018 example, and the FMT-INDENT-040 wording. The change doc was amended.
- The diff matches 14-spec-author.md, 15-test-implementer.md, and 16-implementer.md. The spec change stays inside FMT-STRUCT-031's own decision, so this is a delta audit, not a full one: scope did not grow.
- `scripts/lane-check.sh behavior-change` says: confirmed.
- My fixtures are in `/tmp/aud19/`, outside the repository. "Other build" means the fixture with `#define X` prepended, checked with `scripts/compile-fixture.sh`.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `KeepsSemicolonBehindClosingBrace` now also keeps the semicolon when `HasConditionalDirectiveInsideDeclaration` holds. I copied the previous audit's fixtures to `/tmp/aud19/prev` and ran `scripts/format.sh` on them. Every member the enumeration listed as failing now keeps its `;`: `a1` (A1,B1,C1), `a2` (A1,B1,C2), `c1` (A2,B1,C1), `c2` (A1,B2,C3), and `c3` (A3,B1,C1). Every output compiles in both builds. The one exception is `c4`, whose input already fails in the `X` build (CS0103), and its output equals its input. The A4 and boundary members still hold (see *Guard scope*). Tests pin each member (15-test-implementer.md, table rows 1 to 3 and the nested `c2` test). |
| 2 | closed | The `ContainsDisabledText(closeBrace.TrailingTrivia)` branch is gone. The `KeepsBracesForAnotherBuild` summary now states why the brace's trailing trivia never holds disabled text. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._ No finding of this round, so none repeats the class of #1 or #2.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Keep the semicolon: a conditional directive inside the declaration (FMT-STRUCT-031 *Another build*, first cause), `HasConditionalDirectiveInsideDeclaration` | `TextSpan.FromBounds(firstToken.Span.End, closeBrace.SpanStart)` over `closeBrace.Parent`. It reads trivia whose start lies in the span and that `SyntaxTriviaUtilities.IsConditionalDirective` accepts (`#if`, `#elif`, `#else`, `#endif`), through `ConditionalGroupUnitUtilities.GetConditionalDirectives`. The span includes the first token's trailing trivia (which never holds a directive) and the closing brace's leading trivia. It excludes the first token's leading trivia and the brace's trailing trivia, which belongs to the gap. | The spec wording: "in the trivia of a token of the declaration behind its first token, up to the closing brace, the closing brace's leading trivia included"; directives of no group excluded. | Agrees. I checked the boundaries against mutants. Starting the span at `FullSpan.Start` would take in the first token's leading trivia, and the row "if in the class keyword's trivia" plus the spec's removal example fail it. Ending at `closeBrace.FullSpan.Start` would drop the brace's leading trivia, and the `a1` and `a2` rows fail it. The `Span.End` versus `FullSpan.End` choices are equivalent, because directives never stand in trailing trivia. | ok |
| The same decision against what another build compiles (FC-044, the cause of finding #1) | As above | The compiler's parse in another build: which brace the `}` closes. | Agrees by cause, not by modelling. With no conditional directive behind the first token, the tokens from the first token to `}` form one run that every build compiles whole or not at all. That run starts a type declaration, so the brace ends this declaration. Any directive inside refuses, also where every build pairs the braces alike. That is the stated rare class (`E` / `};`). My probes `/tmp/aud19/in/p1` to `p8` cover a base-list group (`p2`, untested in the run), a constraint-clause group (`p3`), an attribute group with `#if` in front of the first token (`p4`), `} ;` and `} /* c */ ;` on the brace's line (`p1`, `p5`), a nested type in a namespace (`p6`), an enum (`p7`), and `};` followed by a type (`p8`). All are kept or removed as the spec states, and every output compiles in both builds. | ok |
| Withhold the empty-type fixes, `HasConditionalBoundaryInFrontOfSemicolon` (SHARED-EMPTY-007, gap only, unchanged code) versus braces kept, `CanConvertSafely` → `KeepsBracesForAnotherBuild` → `KeepsSemicolonBehindClosingBrace` | The gap only; the declaration condition reaches the fixes through `CanConvertSafely`. | `RegisterCodeFixesCoreAsync` requires both `CanConvertSafely` and `HasConditionalBoundaryInFrontOfSemicolon == false`. | Agrees. An empty type with an inside directive and a `;` is withheld through `KeepsBracesForAnotherBuild`. One with a body directive is also withheld through `HasMeaningfulBodyTrivia`. The formatter keeps braces and `;` for the same inputs (`p2`, `p3`, and the RH5412 `F` test). | ok |
| Keep an empty type's braces, `KeepsBracesForAnotherBuild` with the dead branch removed | Kept own semicolon; then the next token's leading trivia, or the removed semicolon's leading trivia, or the root fact | The removal transform's split, which never gives the brace disabled text | Agrees; unchanged otherwise from 13-auditor.md | ok |
| Column of a kept semicolon (FMT-INDENT-040), `ContinuationLineContributor.IsScopeToken` | Unchanged | A `};` kept on the brace's line begins no line, so nothing places it. | Agrees. `p1` gives `};`, `p6` gives `    ;` in the nested brace's column, and a second pass changes nothing. | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Keep decision for a semicolon behind a closing brace | `rg "KeepsSemicolonBehindClosingBrace\|HasConditionalDirectiveInsideDeclaration\|HasConditionalBoundaryInFrontOfSemicolon\|KeepsBracesForAnotherBuild" src`. The decision lives in `KeepsSemicolonBehindClosingBrace`, which calls the private `HasConditionalDirectiveInsideDeclaration` and the existing `IsGapReadByAnotherBuild`. Its callers are `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon` and `KeepsBracesForAnotherBuild`. `ContinuationLineContributor` and the fix base use only `IsSemicolonBehindClosingBrace`. | one owner |
| Reading the conditional directives of a span | `ConditionalGroupUnitUtilities.GetConditionalDirectives` is reused, not copied. Its other users, `OrderingDeclarationUtilities` and `OrderingMoveSafety`, decide ordering policies over their own spans. `SyntaxTriviaUtilities.IsConditionalDirective` owns the kind set. | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationClosingBraceSemicolonDirectiveInsideTests` (all; keep rows, removal rows, kinds, nested, comment row) | Kept or removed `;`, as exact text | Any changed character under LF or CRLF; a second pass that changes the output; a phase that changes the output when run alone | `AssertRuleResult` | adequate. It kills the span-boundary mutants above. |
| `EmptyTypeDeclarationAnotherBuildTests.SpecificationExampleOfAConditionalGroupBetweenTheAttributeListsKeepsTheBraces` | Braces and `;` kept | Conversion to `class E;` | `AssertRuleResult` | adequate |
| `KeptDeclarationSemicolonColumnTests.SemicolonKeptByADirectiveInsideTheDeclarationWrittenDeeperMovesToTheBracesColumn` | The `;` column after a move | A wrong column, or the `;` removed | `AssertRuleResult`, explicit expected text | adequate |
| `ReihitsuFormatterNodeClosingBraceSemicolonTests`, 2 new tests | The node-level result through both entry points; the target's own `;` | A text mismatch, a second pass that changes it, LF/CRLF drift | `AssertFormatsTarget` (two passes), `AssertFormatsNode` | adequate |
| RH5110 and RH5404 `…DirectiveInside…StaysInTheFix` | The fix output keeps the `;` | A removed `;`; non-convergence | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |
| `RH5412…VerifyConditionalGroupBetweenTheAttributeListsInFrontOfASemicolonIsReportedWithoutCodeFix` | The fix is withheld and the diagnostic kept | An offered action; a missing diagnostic | `VerifyNoCodeFixIsOffered` | adequate |

Expected values (check 10):
- Kept outputs equal the input, as FMT-STRUCT-031 and the change doc state.
- The RH5412 withholding is the change doc's decided rare class (decision 15).
- The initializer layout in the nested `c2` test is FMT-INDENT-022 (creation initializers align to their keyword), which this run leaves unchanged.
- The blank line above `// c` is FMT-BLANK-011.
- No expected value is undecided.

## Failure classes dismissed

Delta only. The rest of the catalog is as 13-auditor.md records it, byte-identical where the repair did not reach.

- **FC-001, FC-002, FC-003:** see *Guard scope*. "Behind its first token" and "the closing brace's leading trivia included" are explicit span bounds, and tests stand on both sides of each bound.
- **FC-004, FC-005, FC-019 to FC-021:** the new condition only keeps tokens. `#pragma`, `#region`, and `#nullable` are tested on the removal side, which is unchanged code. A comment row is tested on the keep side. `p5` (`} /* c */ ;`) keeps the comment.
- **FC-010, FC-012:** I ran a second `scripts/format.sh` pass over `/tmp/aud19/o1`, and 0 of 8 files changed. A directive inside a declaration stays inside it under every transform the run touches. The removal of a nested declaration's semicolon moves gap trivia to a later token inside the same outer declaration, so the outer decision is the same on both passes.
- **FC-013, FC-014:**
  - `scripts/apply-fix.sh --diagnostics-only` over the outputs, LF and CRLF, for RH5113, RH5204, RH5404, RH6003, RH6009, RH6010, RH5024, RH5030, RH5602, and RH5001 to RH5015: 0 diagnostics.
  - RH5412 reports the empty classes `p2` and `p3`, whose braces the inside condition keeps. That is the change doc's decided "reported without code fix" outcome for a rare class (`sdd/policy.md`, *Code-fix coverage*).
  - RH5412's reports on `p1`, `p5`, `p6`, and `p8` are classes with only disabled text in their bodies. They are reported the same way on `main` and are not this run's.
- **FC-016:** the condition sits in the one method every declaration kind reaches. Rows cover struct, record, interface, enum, block-scoped namespace, and extension block. Union and record struct take the same `BaseTypeDeclarationSyntax` arm.
- **FC-017:** see *Assertion adequacy*.
- **FC-022:** a `#if` inside a literal is text, not trivia, so `IsConditionalDirective` never sees it.
- **FC-027, FC-028, FC-041:** the check reads only the declaration's own subtree. A detached node, a node-level target, and a whole document give the same answer for a declaration inside the target. The nested-in-target test runs `FormatNode` and `FormatNodeInDocumentAsync` alike.
- **FC-031:**
  - The summaries of `KeepsSemicolonBehindClosingBrace`, `HasConditionalBoundaryInFrontOfSemicolon`, `KeepsBracesForAnotherBuild`, and the new method describe the new code. So does the `ConditionalGroupUnitUtilities` class summary.
  - `IsScopeToken` and the removal transform's summaries still hold.
  - `rg` found no stale "never stands on the brace's line" wording in `src`.
  - There is no `TODO` and no tracker number in the changed files.
- **FC-038 to FC-043:** nothing is declared unsupported (answer 3B; decision 15 restates it). No guard serves a declared shape.
- **FC-044:** the repair refuses by the cause, a cheap trivia-kind check. It computes no brace pairing.
- **FC-046:**
  - `ContainsDirectives` short-circuits, and the walk runs only for a `;` behind a brace, linear in that declaration.
  - Nested declarations that each end in `};` make it O(depth × size) in theory. I measured: 300 nested classes, each with `};` and one inner `#if`, format in 1.5 s, and 1200 in 2.5 s, process start-up included (`/tmp/aud19/deep`). That is no practical growth.
- **FC-006, FC-007 to FC-009, FC-011, FC-015, FC-018, FC-023 to FC-026, FC-029, FC-030, FC-032 to FC-037, FC-045:**
  - The repair adds no rewrite, rename, loop, literal, or member-kind handling.
  - The fix tests check convergence.
  - I ran my fixtures on the head build that `format.sh` and `apply-fix.sh` built.
  - The expected values come from the spec and change-doc examples (15-test-implementer.md).

## Architecture findings

_None._ The repair refuses finding #1's class by its cause in the one owner of the decision. It adds no second owner and no prediction.

## Hints

- **Still open from 13-auditor.md: condition 3 read in a detached node-level root (FC-041).** It is uncertain and not run, and the repair did not touch it. I carry it only so it is not lost. The repair's own declaration condition is local to the node and does not have this property.
- **A new probe shape outside the run's tests: a group in the base list.** `class A⏎#if X⏎    : I⏎#endif⏎{⏎}⏎;` (`p2`) is kept with its braces. That is correct under the spec. 15-test-implementer.md notes that no test pins this header place; the attribute-list and opening-brace rows cover the same span.

## Follow-up candidates

_None_ new. The candidates in `00-lead.md` stand: the RH6003 `/* c */ ;` disagreement and the RH5404-003 wording.
