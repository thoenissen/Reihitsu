Role: auditor
Commit: 348758c07a4e250cfae62c7dd0cd73776092cbbf
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 348758c, which is the checkout (`git rev-parse HEAD`). Base `origin/main` e9b2395b9c6affad024cd09d56f1fabedd719ed6: `git ls-remote origin refs/heads/main` gives that SHA, and it is an ancestor of HEAD. The diff `git diff e9b2395...HEAD` is what handovers 01 to 08 describe. Production code:
- `PrecheckPhase.AccessorListGap.cs` (new partial);
- `PrecheckPhase.cs`: reason constant, one switch case, and candidate order;
- `AccessorListLayout.Apply`: the `WouldJoinAcrossUnjoinableTrivia` branch condition is deleted.

The rest of the diff is specs, the change doc, `formatter-architecture.md`, and tests.

Read in full: `sdd/policy.md`, `squad/findings.md`, `squad/failure-classes.md`, `squad/maintainer.md`, and the `PrecheckPhase` row of `sdd/formatter-architecture.md`.

Executed one `scripts/format.sh` spot check on fixtures in `/tmp/audit-fx`, outside the repository:
- `int this[int a // c⏎] { get; }` and `int this[int a /* c */⏎]⏎{⏎get;⏎}` are formatted, and a second pass changes nothing. The list joins `]`'s line, and no comment enters the gap.
- `int P⏎#if A⏎{ get; }⏎#else⏎{ get; set; }⏎#endif` is refused at (4,1).
- An empty list, `int P /* c */ { }`, is refused at (3,11).
- `int P /* c */ { get; } // t` is refused at (3,11).
- `} /* after */ = 5;` behind a list is formatted to `int Q { get; } /* after */ = 5;`, and a second pass changes nothing.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which lists FMT-UNSUP-025 refuses (`FindTriviaInFrontOfAccessorList`) | The declaration's `AccessorList`: `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` (every accessor without a body, and no comment or directive in `accessorList.Span`, from `{` through `}`), and not `HasAttributedAccessor` | The branch of `AccessorListLayout.Apply` that reaches `CollapseAutoAccessorList`: `ShouldNormalizeAccessorListBraces == false` (the negation of the same Core predicate, plus the null and missing-brace check, which the precheck repeats) and not `HasAttributedAccessor` | Same two shared predicates, same conjunction, on the same node (the declaration `Apply` receives). `{`'s leading trivia is outside `accessorList.Span`, so a gap comment never takes the list out of scope. | ok |
| What counts as trivia in the gap | `GetPreviousToken({).TrailingTrivia` and `{.LeadingTrivia`, via `FindFirstUnsupportedOperatorTrivia` (`IsCommentTrivia` or `IsDirectiveOrDisabledTextTrivia`) | The deleted condition `WouldJoinAcrossUnjoinableTrivia(GetPreviousToken({), {)`, which is `ContainsUnjoinableTrivia` over the same two lists with the same two predicates. RH5408's `CanJoinSignatureOntoAccessorList` reads the same gap. | Identical spans and trivia kinds. Doc comments count in both, through `IsDocumentationCommentTrivia` in `IsCommentTrivia` (FC-040). | ok |
| Whether the tree `Apply` sees can differ from the tree the precheck saw | The input, before every phase | The phases that run before `LineBreakPhase`: Preparation, the `StructuralTransformPhase` rewriters (none removes an accessor body or an accessor attribute, or moves trivia into the gap; accessor attribute lists are split but never emptied), Region, DocumentationComment, and UsingOrdering | No phase turns an unrefused list into a joined list with gap trivia. `ExecutePhases` is called with a custom phase list only for `PreparationPhase` alone, so every path to `Apply` runs the precheck first. | ok (FC-038 traced, plus the two-pass tests) |
| Node-level input with only part of the gap (FMT-UNSUP-003) | The precheck looks only at `PropertyDeclarationSyntax` and `IndexerDeclarationSyntax` in `DescendantNodesAndSelf` | `Apply` runs only from the property and indexer visits (`PropertyLayoutLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`). `LineBreakBlockRewriter.VisitAccessorList` returns early for a list with `ShouldNormalize == false`, so an accessor-list root or an accessor root never reaches the collapse. `FormatNodeInDocumentWithContextAsync` prechecks the context, which holds the declaration whenever `Apply` runs on it. | Agree: wherever `Apply` collapses, the input holds the declaration, so the precheck saw both tokens of the gap. | ok |
| Reason order: region directive in the gap | `AddLastCandidates` order: …, FMT-UNSUP-024, FMT-UNSUP-025, FMT-UNSUP-023 | FMT-UNSUP-001 (first shape in the text decides; on a tie, the listing order) | The region directive is the first trivia of both shapes, so the listing order decides, as the spec and decision 1 require | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "A list the line-break phase joins" (auto, no interior trivia, no attributed accessor) | `rg 'IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective\(\|HasAttributedAccessor\('`: Core owners `SyntaxNodeUtilities`. Compositions: `AccessorListLayout.Apply` (through `LineBreakDetection.ShouldNormalizeAccessorListBraces`), `PrecheckPhase.FindTriviaInFrontOfAccessorList` (new), and `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer:55-56`. `AttributeTargetUtilities:49` uses only the first predicate. | One owner for each predicate, and no private copy. The conjunction now appears in three places. The change doc (*Decisions*, answer B) justifies this, and parity holds because all three use the same shared predicates. Not a finding; offered as a cleanup below. |
| Trivia in the gap in front of an accessor list's `{` | `rg 'WouldJoinAcrossUnjoinableTrivia\('`: `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` (RH5408 reporting) and the precheck's `FindFirstUnsupportedOperatorTrivia` read. The formatter's former owner, `Apply`, is deleted. `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams` serves bodied getters, which are not refused. | ok. One formatter owner (the precheck). The analyzer reads the same span with the same trivia kinds. |
| "First comment, directive, or disabled text of a trivia list" in the precheck | `FindFirstUnsupportedOperatorTrivia` (`PrecheckPhase.cs:843`), reused | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnsupportedAccessorListGapCommentTests` refusal rows (spec examples, every trivia kind, both sides, documentation modes, every member kind, nesting, disabled text, the region order, first-shape order) | Input refused, returned byte-identical, with this reason and the exact span of the first gap trivia, under LF and CRLF | Formatted output, another reason, or another location | `AssertUnsupportedFor` (text equality, reason, same tree, location span); `AssertStartsAt` for line and column | adequate |
| Other-side rows (bodies, attribute, interior, event, trivia outside the gap) | Not refused, and the output is a fixed point | A refusal, or an unstable output | `AssertSupported` (LF/CRLF, second pass, `PhaseStabilityCheck`). `SpecExampleNeighboursAreFormatted` adds the exact output through `AssertRuleResult`. | adequate |
| `TriviaOutsideTheGapIsSupported` whitespace rows | A blank line or line break alone joins the list (FMT-BREAK-024) | List left spread | `AssertRuleResult`, exact output | adequate |
| `OutputOfTheFormatterIsNotUnsupported` | FMT-UNSUP-005: output is not refused and is stable | Second pass refuses or changes | Two `FormatSyntaxTree` passes, LF/CRLF | adequate (FC-017: two passes, not one) |
| `FormatDocumentAsyncRefusesTheShape`, `NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | Every entry point refuses with reason and location. The method beside the shape is still formatted. | Any entry point formats the property | Text equality, `AssertReportsComment` | adequate (FC-028) |
| `NodeThatHoldsOnlyTheListOrAnAccessorDoesNotHoldTheShape`, `FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003 both sides, and built nodes | List or accessor refused, or declaration not refused | `FindUnsupportedSyntax`, `FormatNode().Unsupported` | adequate (FC-041/043) |
| Rewritten regression tests (`WrappedDeclarationAccessorListLayoutTests` ×3, `AutoPropertyTrailingCommentTests` ×2, `AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsUnsupported`) | Refusal | Formatted | `AssertUnsupportedFor` | adequate |
| `CommentJoinTests.AutoPropertyWithHeaderTrailingCommentIsRefused` | Refusal before the line-break phase | Formatted | The class's existing `AssertRefusedAsUnsupported`: LF only, reason and text, no location | adequate for its invariant. The location and CRLF are pinned by the gap matrix in `EveryTriviaInTheGapIsUnsupported` ("End-of-line comment"). |
| `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndEveryNamedBraceOrBracket` (member removed) | FMT-BLANK-020 for the nine remaining constructs | — | `AssertRuleResult` | adequate. The removed member is now the row "Comment on a line of its own above a blank line" (decision 5). |
| CLI `CliAccessorListGapEndToEndTests` | Exit 2, exactly one error line with path, line, column, and reason, and the file unchanged; neighbours written as shown, then `--check` exits 0 | Another line, exit code, or written file | `Program.Main`, `[DoNotParallelize]` | adequate |
| Fix tests RH5111, RH7101, RH5404, RH5110, RH5201, RH5112, RH5115, RH5116 (withheld) | No action registered; the diagnostic stays (marked) under LF and CRLF | An action is offered | `VerifyNoCodeFixIsOffered` | adequate |
| RH5115/RH5116 plain-join, RH7101 bodied-list (offered) | The fix stays offered beside the shape | Withheld | `VerifyCodeFixWithEndOfLine` (exact output, LF/CRLF); `GetCodeFixActionsAsync` not empty | adequate. The outputs are today's, and the change doc's section 5 names them unchanged. |

Visible output (check 10): every changed expected value is decided:
- refusals and the CLI line: answer B;
- region reason: decision 1, rare shape, recorded in the change doc's *Decisions*;
- neighbour outputs and offered fixes: unchanged requirements, change doc sections 4 and 5;
- the removed blank-line member: decision 5.

No rule page is changed.

## Failure classes dismissed

- FC-006, FC-018, FC-022, FC-023, FC-025, FC-029, FC-036, FC-045, and the matrices *Tokens that touch*, *Picking the last element*, *Converted type*, *Anchor token*, *Directive in an ordering move*, and *Tab width*: no rewrite is built, nothing is renamed or reordered, and no type, literal, or column decision is involved. The only production rewrite change is removing a condition in front of an existing collapse.
- FC-007, FC-008, FC-009, FC-030, FC-043: no code fix changes. Withholding goes through the shared `FindUnsupportedSyntax`, and the precheck answers the node it is given. The node-level both-sides test covers FC-043's span question.
- FC-010, FC-011, FC-012: the precheck changes nothing. The collapse is unchanged code, now reached only by inputs that reached it before plus none new (the guard-scope table), and the two-pass tests are stable.
- FC-013, FC-014: no rule changes. RH5408 stays silent on the shape (RH5408-003), and the formatter refuses it, so there is no permanent diagnostic.
- FC-024, FC-027, FC-039: partial, explicit interface, static abstract, interface, record, struct, and nested types are tested. No property or indexer can stand inside an expression or statement, so no nested occurrence lies below the precheck's `DescendantNodesAndSelf`.
- FC-031, FC-037: `Apply`'s remarks, the new partial's summary, the `AddLastCandidates` summary, and the order comment describe the new code. `CollapseAutoAccessorList`'s parameter doc and `LineBreakDetection`'s remarks stay true. There is no text-only claim.
- FC-032, FC-033, FC-034, FC-035: the analyzer results were gathered after the production change (05: full analyzer project green on 55cf9ca). The tests reproduce the issue's shapes themselves, under both line endings, and the expected outputs come from `main`, not from a patched copy.
- FC-044: no computed result is modelled. The check is syntactic on two trivia lists and two shared predicates.
- FC-046: per property, one walk of its accessor list's span, and only when every accessor has no body. The cost is linear and there is no recursion.

## Architecture findings
_None._

## Hints

- The deferred entry `squad/deferred/doc-comment-between-property-name-and-accessors.md` is not touched by the diff. Its property and indexer auto-list cases (`int P3 /** d3 */ { get; set; }`) are now refused. Updating its *Output today*, and recording the event and bodied-list sighting, is on the lead's worklist in `00-lead.md`.

## Follow-up candidates

- **Cleanup (deferred register, not the tracker):** the condition for a list the line-break phase joins, `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective && !HasAttributedAccessor`, is now composed in three places:
  - `AccessorListLayout.Apply`, through `ShouldNormalizeAccessorListBraces` and the attribute branch;
  - `PrecheckPhase.FindTriviaInFrontOfAccessorList`;
  - `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer`.

  Structural cause: one rule stated in more than one place. The three parts are the same shared predicates, so no copy behaves differently today, and there is no defect. A single Core predicate would make the precheck-to-layout parity structural. Damage: none. Corpus: not applicable (cleanup).
