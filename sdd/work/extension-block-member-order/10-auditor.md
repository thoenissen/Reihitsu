Role: auditor
Commit: 13812b0
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#1845, `00-lead.md`, handovers 01 to 09, the specs, the change doc, and `git diff origin/main...HEAD`.

## Scope

- Full audit. Head `13812b0` (checked out). Base `origin/main` = `2cd52bd111ced78fabfc5234bf0b2b921bbd4d7c`; `git fetch` confirms that SHA, and `git merge-base --is-ancestor` confirms it is merged.
- The diff matches the handovers:
  - production: one `SyntaxKind.ExtensionBlockDeclaration` registration each in the RH7103 and RH7110 analyzers, plus one comment line in `RegionDirectiveUtilities` (decision 4);
  - two new test classes;
  - specs RH7103, RH7110, SHARED-ORDACC, SHARED-ORDER, and `requirement-ids.txt`;
  - rule pages RH7103 and RH7110;
  - the change doc and `sdd/work/`.
- `scripts/lane-check.sh behavior-change`: confirmed.
- No test re-run. The roles' focused results and the cleaner's Release build stand, and no finding turns on a run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Core/RegionDirectiveUtilities.cs:147-148`, summary of `GetOwningTypeDeclaration` | FC-031 | – | PR-introduced (decision 4's adjacent fix rewrote this line) | The corrected summary lists "class, struct, interface, record, record struct, enum, or extension block". The method returns any innermost `BaseTypeDeclarationSyntax`, and a union declaration is one: RH7103 and RH7110 register `SyntaxKind.UnionDeclaration` and cast it to `TypeDeclarationSyntax`, and `TypeDeclarationKindsTests` lists `UnionDeclarationSyntax` among the type-declaration syntax types. Decision 4 was meant to make the summary describe the code, and it still describes less. Text cleanup: a comment only, which cannot reach compiled behavior, diagnostics, or rule metadata. | Add "union" to the list, or name the return as the innermost `BaseTypeDeclarationSyntax`. Prove it with `scripts/verify-text-only.sh`. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations RH7103 walks (analyzer registration) | `ExtensionBlockDeclarationSyntax.Members` (it derives from `TypeDeclarationSyntax`) | RH7103 fix: `OrderingDeclarationUtilities.TryGetContainingTypeAndMember` takes the first ancestor member whose parent is a `TypeDeclarationSyntax`, which is the block for a block member; `TryGetTargetMember` and `TryCreateWholeLineMove` walk `block.Members` | Same list. A diagnostic on `E` still resolves to `E`, because the block member's parent is the block | holds |
| Which declarations RH7110 walks | same | none (no fix) | – | holds |
| Default accessibility of a block member (SHARED-ORDACC-002) | `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`: written modifiers, then `Parent is InterfaceDeclarationSyntax ? Public : Private` | RH7103 fix `TryGetStaticOrderingAccessibilityGroup` uses the same helper | Same helper; a block member's parent is the block, not an interface, so it is `Private` | holds (unchanged code) |
| Region ownership inside / around a block (SHARED-ORDER-004) | `GetOwningTypeDeclaration`: innermost `BaseTypeDeclarationSyntax` whose `Span` (no leading trivia) holds the directive | `GetTypeRegions(E)` keeps only directives owned by `E`; `GetTypeRegions(block)` keeps only the block's | A `#region` in the leading trivia of `extension` lies outside `block.Span`, so `E` owns it; a directive between block members lies inside it, so the block owns it. This matches both new SHARED-ORDER-004 sentences. The block-header directive (between `)` and `{`) differs from TYPEREGION-006's "braces" wording. That shape exists for types today, is rare, and the formatter refuses it | holds |
| Move safety inside a block | `OrderingMoveSafety.MoveRangeContainsDirectives(block, block.Members, …)`; `ChangesMemberOrder(block, blockSymbol, …)` | same helpers as for a class | `FieldOrderSetsLayout` is false for `TypeKind.Extension`. `AnyDeclarationHoldsConditionalDirective` reads the block's own declaration and can only withhold. A block holds no initialized member (CS9282), so only the conditional-directive arm is reachable | holds |
| Fix All across `E` and a block (`DocumentOrderFixAllProvider`) | changes sorted by diagnostic start; an `E` move's change spans target … moved member | block move's change lies inside the block | An `E` change that covers a block always starts after the block's diagnostic has been handled, so the block diagnostic is never lost. A block change is a permutation and keeps later offsets. Pinned by `FixAllFixesTheContainingTypeAndTheExtensionBlockOnTheirOwn` | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Declaration kinds an ordering rule walks | Each rule's own `RegisterSyntaxNodeAction` list (`rg "SyntaxKind.UnionDeclaration\)" src/Reihitsu.Analyzer/Rules/Organization`): RH7102, RH7103, RH7104, RH7109, RH7110, RH7308, RH7309, RH7311. No shared list exists; `TypeDeclarationKindsTests` only guards Roslyn's kind set | One owner per rule, as before. RH7102/RH7104/RH7109 are left out by decision 1 (no compiling input reaches them); the region rules are follow-up 2 |
| Default accessibility | `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` (one owner; `TryGetStaticOrderingAccessibilityGroup` delegates to it) | one owner |
| Region scope / ownership | `RegionDirectiveUtilities.GetTopLevelRegions` → `GetTypeRegions` → `GetOwningTypeDeclaration` (one owner, used by the analyzers and the RH7103 fix) | one owner |
| Static/instance group of a member | RH7103 analyzer `OnTypeDeclaration` and RH7103 fix `TryGetTargetMember` both build it from `IsConst`, `IsStatic`, `GetMemberKind`, `TryGetStaticOrderingAccessibilityGroup`, `GetContainingRegionIndex` | Both build the group from the same helpers, as before; this diff does not change it |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7103 `StaticMethodAfterInstanceMethodInAnExtensionBlockIsReportedAndFixed` (LF, CRLF) | RH7103-010 report and fix, one pass, line endings kept | no diagnostic; other output; CRLF changed | `VerifyCodeFixWithEndOfLine` (harness plus exact `ApplyCodeFixAsync` text) | adequate |
| RH7103 `MethodWithoutModifierAndPropertyInAnExtensionBlockAreGroupedAndFixed` | default `private`; kind groups; incremental and Fix All agree | a missing or extra diagnostic; other order | `Verify(source, fixed)` | adequate |
| RH7103 `PublicStaticMethodAfterMethodWithoutModifier…`, `StaticMethodAfterInstanceProperty…` | the other side of the accessibility and kind boundaries | any diagnostic | `Verify(source)` | adequate |
| RH7103 `StaticMethodMovesInFrontOfTheFirstOfTwoInstanceMethods…`, `…BehindTheLeadingStaticMethod…` | target pick with three elements | move in front of the wrong member | `Verify(source, fixed)` | adequate |
| RH7103 generic block, documentation comments | parent cell; `///` ownership travels | not reported; comment left behind | `Verify(source, fixed)` | adequate |
| RH7103/RH7110 block-boundary tests (other block, containing type, partial parts) | no comparison across declarations | any diagnostic | `Verify(source)` | adequate |
| RH7103 `FixAllFixesTheContainingTypeAndTheExtensionBlockOnTheirOwn` | two declarations fixed in one Fix All, neither diagnostic lost | one diagnostic left, or other order | `Verify(source, fixed)` | adequate |
| RH7103 region tests (around the block LF/CRLF; another region; same region fixed; same region without fix; nested region without fix) | SHARED-ORDER-004 both sides, including the crossed-span rule | wrong report or wrong offer | `Verify`, `VerifyCodeFixWithEndOfLine`, `VerifyNoCodeFixIsOffered` | adequate |
| RH7103 `ConditionalMemberInTheCrossedSpan…`, `PragmaDirectiveInFrontOf…` | SHARED-ORDER-008 / -005 cells in a block | a fix is offered | `VerifyNoCodeFixIsOffered` | adequate (one cell per guard family; the guards are shared with classes, whose tests pin the other cells) |
| RH7110 block tests (default private, order, indexer, property, static vs instance, regions) | RH7110-006, SHARED-ORDACC-002, SHARED-ORDER-004 | missing or extra diagnostic | `Verify(source)` (exact markup) | adequate |
| RH7110 `RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType` | decision 3 (a block's region does not divide `E`'s members) | none for a balanced region: `Cache` and `Options` lie outside the block's region whoever owns it | `Verify(source)` | see *Hints*; no stronger test exists for well-formed input, so not a finding |
| Inherited `FixAllCorrectsEveryDiagnostic` (two blocks) | Fix All over two diagnostics | one left | base | adequate |

## Failure classes dismissed
- FC-005, FC-019, FC-020, FC-021, FC-004 (trivia and directives): the run adds no guard and no rewrite. The move and its guards are shared with classes, and class tests pin every cell. The block gets one cell per guard family (region, conditional, pragma, doc comment).
- FC-006, FC-022, FC-023, FC-025, FC-026, FC-036, FC-018: no rewrite of tokens, literals, or names; the fix copies whole lines.
- FC-007, FC-008, FC-009: covered by tests (above).
- FC-010 to FC-014, FC-028, FC-029: no formatter change. Member order is not a formatter decision, and the RH7103 fix does not call `ReihitsuFormatter`.
- FC-024: a partial containing class is tested. Partial members in a block are CS0751.
- FC-027 / *Parents of the handled node*: a block can only sit directly in a top-level non-generic static class (CS9283), so nesting has one level. The generic-receiver cell is tested.
- FC-030: the fix changes only the span from the target to the moved member.
- FC-033, FC-034, FC-035: the expected values come from spec examples, which were checked against the class form with `apply-fix.sh` (02, 04). CRLF runs through `VerifyCodeFixWithEndOfLine`.
- FC-037: the text-only proof used `verify-text-only.sh` (08).
- FC-038 to FC-043: the run declares no unsupported shape.
- FC-044: default `private` is a syntactic rule that matches what the compiler does, confirmed by CS1061 (01). Nothing models a binding.
- FC-001, FC-002, FC-003, FC-015, FC-016: see *Guard scope* and *Policy ownership*. No new predicate; both sides of the block, region, accessibility, and kind boundaries are tested.
- FC-031: finding #1. The analyzers' `OnTypeDeclaration` summaries ("Analyze the type declaration") still fit, because a block is a `TypeDeclarationSyntax`.
- FC-017: see *Hints*.
- FC-032: the validator runs after this audit.

Check 10 (visible output): every expected value of the two new test classes is demanded by RH7103-010, RH7110-006, SHARED-ORDACC-002, or SHARED-ORDER-002/004/005/008, under maintainer answers 1A, 2A, 3A, and batch 2 A. The two withheld-fix region tests follow the unchanged last sentence of SHARED-ORDER-004 (decision 5). The rule page edits are covered by the same answers.

Check 11: two registration lines; no special case or guard.

Check 9: no edit outside the run's scope.

## Architecture findings
_None._

## Hints
- **Decision 3 cannot be observed.** For balanced regions, decision 3 (a region inside a block belongs to the block, not to `E`) changes no output of RH7103 or RH7110. A region that lies inside the block can never contain a member of `E`, so `E`'s region indexes are the same whoever owns it. So `RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType` only shows that `E` is still compared. It is harmless as a characterization of the spec sentence, which closes a spec gap rather than deciding output.
- **The rule pages' "Region scope" text speaks of "a type" only.** The RH7103 and RH7110 pages say "When a type uses top-level `#region` blocks". They do not say that regions inside an extension block scope the block's members. Under `create-rule-doc` this is a corner case that belongs in the spec, where SHARED-ORDER-004 states it, so it is not a finding.

## Follow-up candidates
_None new._ The two in `00-lead.md` stand: RH7103-002 and C# 14 instance operators, and SHARED-TYPEREGION-006 for regions inside a nested extension block (the region rules' side). Each is a spec gap or a pre-existing rule statement, not a structural cause.
