# Deferred register review — 1.8.0 process review

Rule applied: `squad/deferred/README.md`, *Reviewed with the notes*. An entry passes when (a) a corpus file (`src/` of this repository or `thoenissen/Scruffy`, `sdd/policy.md` *Follow-up filter*) holds its shape, (b) a run of another issue sighted it again, or (c) the maintainer asks for it.

- **(a)** No entry passes. Every rare shape that records corpus evidence records `no corpus hit` or a corpus maximum far below the measured shape (cost entries: 83 switch arms, 68 parameter lists, 29 initializer elements, lambda nesting 4, binary chain 17 operators). No entry records a corpus file that holds its shape.
- **(b)** 11 entries have two or more sightings from different runs. All 11 were written by the migration commit `035a71b` (2026-12-13) or later; 6 of them have only sightings from before the register existed (the migration moved closed issues into the register with their history). Those 6 pass by the rule's letter; the maintainer may want to read (b) as "sighted again after the entry was written". The column *post-register* marks which kind of second sighting each has.
- **(c)** None known to this review.

Duplicate search: `gh api search/issues` over open issues, keywords per passing entry. No duplicate found; one related issue noted.

## All entries

| Entry | Kind | Component | Sightings (PRs) | Passes? |
|---|---|---|---|---|
| `accessor-attribute-on-property-with-wrapped-initializer` | rare shape | RH5527 and RH5530 analyzers and code fixes (shared single-line check IsSingleLi | 2 (#2053,#2323) | **yes (b)** |
| `anonymous-function-modifier-order` | rare shape | a new organization rule beside RH7105/RH7106; the formatter does not reorder mod | 1 (#2034) | no |
| `anonymous-member-and-let-equals-on-own-line` | rare shape | RH5111 (widening) or a new layout rule; the formatter's line-break phase already | 1 (#1920) | no |
| `argument-list-parts-and-guard-copies` | cleanup | RH5101 and RH5102 code fixes; ConstructPartsCodeFixUtilities | 1 (#2296) | no |
| `attribute-list-in-scope-check-three-copies` | cleanup | AttributeTargetRuleAnalyzerBase.IsAttributeListInScope and the scope checks of | 1 (#2325) | no |
| `attribute-list-with-interior-comment-not-split` | rare shape | formatter attribute-list split (FMT-STRUCT-028), the one-attribute-per-list rule | 1 (#2337) | no |
| `blank-line-before-comment-in-front-of-initializer-equals` | rare shape | Formatter, blank-line and line-break handling of the gap between a property's ac | 1 (#2323) | no |
| `blank-line-before-doc-comment-behind-lambda-attribute-list` | rare shape | Documentation-comment phase (FMT-DOC-001) and blank-line phase | 1 (#2325) | no |
| `blank-line-phase-line-end-write` | cleanup | formatter blank-line phase (BlankLineEditor.InsertBlankLineBeforeToken), FMT-P | 1 (#1570) | no |
| `blank-lines-inside-interpolation-hole` | rare shape | RH5023 analyzer and code fix; FormattingTextAnalysisUtilities.GetNonFormattable | 1 (#1618) | no |
| `block-brace-on-statement-line-rh5002-rh5103` | rare shape | RH5002 code fix, RH5103 code fix (SHARED-STMT-007) | 1 (#2279) | no |
| `block-comment-behind-attribute-list-open-bracket` | rare shape | formatter horizontal spacing phase, the gap behind [ of an attribute list | 2 (#2168,#2337) | **yes (b)** |
| `break-with-trailing-comment-before-directive` | rare shape | RH5011 analyzer and code fix (its own fix code, not the statement blank-line bas | 1 (#2165) | no |
| `chain-first-link-behind-multiline-comment-tail` | rare shape | RH5201 analyzer (RH5201MethodChainsShouldBeAlignedAnalyzer, the first link's l | 1 (#1907) | no |
| `comment-before-initializer-closing-brace` | rare shape | formatter line-break phase (LineBreakInitializerRewriter), FMT-BREAK-021 | 1 (#2045) | no |
| `comment-between-case-label-and-first-statement` | rare shape | formatter SwitchCaseBracePhase (SwitchCaseBraceRewriter), FMT-SWITCH-007, FM | 1 (#1535) | no |
| `comment-line-between-constraint-clause-and-type-brace` | rare shape | RH5110 code fix (RH5110-003, the gap behind the last clause) and whole-document  | 1 (#2316) | no |
| `comment-then-directive-behind-closing-brace` | rare shape | RH5030 code fix (and RH3208's fix if it shares the placement); SHARED-AFTERBRACE | 1 (#2165) | no |
| `core-indentation-inline-comment-kind-test` | cleanup | Reihitsu.Core: SyntaxIndentationUtilities, SyntaxTriviaUtilities.IsCommentTri | 1 (#2200) | no |
| `deep-lambda-argument-list-nesting-cost` | rare shape | formatter line-break phase, the list-layout rewriters that judge each element pe | 1 (#2167) | no |
| `directive-in-unbraced-body-or-switch-section-trivia` | rare shape | formatter StructuralTransformPhase (ControlFlowBraceTransform.CanWrap, FMT-S | 1 (#1535) | no |
| `directive-inside-wrapped-list-alignment` | rare shape | formatter (wrapped bracket and argument lists that hold a directive; disabled te | 1 (#2081) | no |
| `doc-comment-between-property-name-and-accessors` | rare shape | formatter documentation-comment phase (DocumentationCommentFormattingPhase) | 2 (#2278,#2318) | **yes (b)** |
| `doc-comment-region-gap-two-rewriters` | cleanup | formatter blank-line phase: BlankLineTokenCleanupRewriter, BlankLineRegionDir | 1 (#1700) | no |
| `doc-comment-source-character-test-copy` | cleanup | formatter documentation-comment phase, DocumentationCommentUtilities.IsWrittenB | 1 (#1456) | no |
| `empty-type-fix-respaces-header-modifiers` | rare shape | empty-type code fixes RH5412–RH5416 and RH5418 (SHARED-EMPTY-003) | 1 (#2316) | no |
| `enum-members-sharing-a-line-rule` | rare shape | new Layout rule candidate (next to RH5404, RH5517, RH5110); formatter FMT-BREAK- | 1 (#2281) | no |
| `extension-block-type-parameter-list-line-break` | rare shape | formatter line breaks, the head joins (FMT-BREAK-057, FMT-BREAK-066) | 1 (#2319) | no |
| `finalizer-tilde-line-break` | rare shape | formatter line breaks, the head joins (FMT-BREAK-066) | 1 (#2319) | no |
| `fix-all-cost-many-constructs-per-document` | rare shape | DocumentOrderFixAllProvider, ReihitsuCodeFixProviderBase.MayOfferFixesAsync; | 1 (#2296) | no |
| `fix-all-uncached-construct-guard-cost` | rare shape | code fixes registered with DocumentOrderFixAllProvider.Create whose analyzer r | 1 (#2255) | no |
| `foreign-line-break-inside-delimited-doc-comment` | rare shape | RH5604 analyzer (RH5604CodeMustNotContainMixedLineEndingsAnalyzer, plain Regi | 1 (#1894) | no |
| `formatter-cost-long-wrapped-lists-and-deep-nesting` | rare shape | formatter, whole-document formatting (line-break phase and the phases around it) | 1 (#2226) | no |
| `formatter-insufficient-stack-very-long-binary-chain` | rare shape | formatter, whole-document formatting (the phase that runs out of stack was not t | 1 (#2314) | no |
| `horizontal-whitespace-skip-copies` | cleanup | Reihitsu.Core FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart, S | 1 (#2199) | no |
| `joined-accessor-list-condition-three-copies` | cleanup | AccessorListLayout.Apply (line-break phase), PrecheckPhase.FindTriviaInFrontO | 2 (#2318,#2323) | **yes (b)** |
| `lambda-first-token-wording-with-attribute-list` | cleanup | FMT-BREAK-011 in sdd/specs/formatter/line-breaks-lists-expressions.md | 1 (#2325) | no |
| `line-break-before-type-parameter-list` | rare shape | formatter line-break phase | 1 (#2278) | no |
| `line-break-phase-batch-replacetokens-cost` | rare shape | formatter line-break phase: LineBreakTriviaUtilities.JoinGaps, LineBreakListR | 1 (#2255) | no |
| `line-breaks-kept-inside-laid-out-accessor-entries` | rare shape | Formatter, line-break phase: accessor-list layout and accessor attribute placeme | 1 (#2323) | no |
| `line-start-and-line-terminator-copies` | cleanup | AttributeTargetUtilities (RH5530, RH5531, their fixes, the formatter's attribu | 2 (#1510,#1686) | **yes (b)** |
| `member-line-break-rule-three-owners` | cleanup | BlankLineCodeFixUtilities (SHARED-FIX-007; RH2001, RH3202, RH3203, RH5110, RH5 | 1 (#2182) | no |
| `multi-line-comment-later-lines-layout-or-text` | cleanup | spec text: SHARED-FIX-003 (sdd/specs/shared/code-fixes.md), FMT-INDENT-007 (s | 1 (#1688) | no |
| `non-formatting-fix-misaligns-later-lines` | rare shape | RH3105, RH3001, RH3002 code fixes (SHARED-FIX-007); possibly RH3101, RH3104, RH3 | 1 (#2282) | no |
| `ordering-fix-shifted-member-with-multiline-string` | rare shape | RH7102, RH7103, RH7107, RH7108, RH7109 code fixes (SHARED-ORDER-010) | 1 (#2223) | no |
| `param-name-matching-copies` | cleanup | RH8032, RH8033, RH8101, RH8108 (SHARED-DOC-012 has no shared code owner) | 1 (#1101) | no |
| `param-typevar-list-sharing-a-declaration-line-unreported` | rare shape | RH5513, RH5530 and the other owner placement rules (SHARED-ATTR-028 exempts thes | 1 (#2329) | no |
| `parameter-list-fixes-restate-kept-part-fallback` | cleanup | RH5107 and RH5109 code fixes (FMT-PIPE-035) | 1 (#2322) | no |
| `per-line-findtrivia-without-shared-helper` | cleanup | SyntaxTriviaUtilities.FindTrivia (Reihitsu.Core) and its bypassing callers | 1 (#2223) | no |
| `postfix-increment-on-its-own-line` | rare shape | a new layout rule (counterpart of RH5116, the null-forgiving ! on its expressi | 1 (#2100) | no |
| `preceding-token-facts-indirection` | cleanup | formatter Data/PrecedingTokenFacts, Data/TriviaFact; the code-owners row of  | 1 (#1760) | no |
| `precheck-cost-deep-lambda-nesting` | rare shape | formatter precheck, ReihitsuFormatter.FindUnsupportedSyntax (PrecheckPhase) | 1 (#2278) | no |
| `precheck-cost-nested-ref-types` | rare shape | formatter precheck, PrecheckPhase.FindTriviaInsideDeclarationType (FMT-UNSUP-0 | 1 (#2319) | no |
| `precheck-declaration-type-check-constant-factor` | rare shape | formatter precheck, the FMT-UNSUP-024 check (PrecheckPhase.DeclarationType.cs, | 1 (#2278) | no |
| `region-blank-line-below-two-owners` | cleanup | RegionDirectiveBlankLineUtilities (RH5032 analyzer and fix, RH5024–RH5027),  | 2 (#1573,#1683) | **yes (b)** |
| `rh3002-cast-prepass-left-nested-pairs-cost` | rare shape | RH3002 analyzer, GetPairsThatWouldLeaveCast and RH3002TypeArgumentListUtiliti | 1 (#2190) | no |
| `rh3004-multiline-string-with-hash-line` | rare shape | RH3004 code fix (RH3004-008) | 1 (#2223) | no |
| `rh5011-label-behind-break-on-one-line` | rare shape | RH5011 code fix (RH5011-005, SHARED-STMT-007) | 1 (#2279) | no |
| `rh5110-declaration-behind-comment-ending-sibling-member` | rare shape | RH5110 analyzer (RH5110-006) and its code fix | 1 (#2182) | no |
| `rh5203-argument-behind-multiline-comment-tail-in-alignment-column` | rare shape | RH5203 analyzer (RH5203-001, SHARED-COMMENT-012) | 1 (#2314) | no |
| `rh5205-fix-withheld-for-attributed-lambda` | rare shape | RH5205 code fix (RH5205-004) | 1 (#2325) | no |
| `rh5303-private-new-head-part` | cleanup | RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider, Constru | 1 (#2316) | no |
| `rh5403-doc-comment-between-header-and-brace` | rare shape | RH5403 code fix (RH5403-003); the gap in front of the block is laid out by the f | 1 (#2316) | no |
| `rh5404-delimited-doc-comment-behind-member` | rare shape | RH5404 code fix (RH5404-003) | 1 (#2281) | no |
| `rh5404-rh5110-trivia-between-type-brace-and-semicolon` | rare shape | RH5404 code fix (RH5404-004); RH5110 code fix until RH5110-005 was retired | 2 (#2225,#2316) | **yes (b)** |
| `rh5517-attributed-enum-member-behind-another` | rare shape | RH5517 code fix (SHARED-ATTR-008) | 1 (#2281) | no |
| `rh5603-file-ending-in-unicode-line-separator` | rare shape | RH5603 analyzer (RH5603-001; IsLineBreakCharacter against LineEndingUtilities | 1 (#2314) | no |
| `rh6003-semicolon-behind-line-starting-comment` | rare shape | RH6003 analyzer, formatter horizontal-spacing phase (FMT-SPACE-001) | 1 (#2262) | no |
| `rh7101-combined-field-sharing-member-line` | rare shape | RH7101 code fix, ReihitsuFormatter.FormatSplitFieldInContext (FMT-PIPE-029, FM | 1 (#2324) | no |
| `rh8307-misaligned-element-predicate-copy` | cleanup | RH8307 analyzer, formatter documentation-comment phase (DocCommentElementNormal | 1 (#1679) | no |
| `statement-semicolon-on-its-own-line` | rare shape | a new layout rule (counterpart of RH5113, which covers a member's ;); the form | 1 (#2100) | no |
| `switch-expression-arm-placement-cost` | rare shape | formatter line-break phase, LineBreakInitializerRewriter.VisitSwitchExpression | 1 (#2281) | no |
| `switch-section-brace-layout-two-owners` | cleanup | formatter switch-case brace phase (SwitchCaseBraceRewriter.AddBraces), line-br | 3 (#1513,#1558,#1570) | **yes (b)** |
| `trailing-whitespace-trim-copies` | cleanup | TriviaListUtilities.RemoveTrailingWhitespace and its copies in Reihitsu.Forma | 2 (#1581,#1868) | **yes (b)** |
| `typevar-list-on-a-parameter-joined-unreported` | rare shape | formatter FMT-BREAK-027 (parameter lists stay inline); RH5523, RH5529 | 1 (#2329) | no |
| `unicode-escape-name-value-stated-repeatedly` | cleanup | spec text: SHARED-DIAG-002 (sdd/specs/shared/diagnostics.md), RH4001, RH4009,  | 2 (#1692,#1735) | **yes (b)** |
| `whitespace-between-hash-and-directive-keyword` | rare shape | formatter; RegionFormattingPhase removes the gap on paired region lines only,  | 1 (#1657) | no |
| `whitespace-only-line-in-raw-string-hole` | rare shape | RH5202 code fix (RH5202RawStringLiteralsShouldBeFormattedCorrectlyCodeFixProvid | 1 (#1610) | no |
| `wrapped-line-move-classifier-copies` | cleanup | Reihitsu.Core SyntaxIndentationUtilities; formatter KeptPartLayout (FMT-PI | 2 (#2223,#2282) | **yes (b)** |
| `xml-comment-behind-closing-tag-in-documentation` | rare shape | RH8308 analyzer | 1 (—) | no |

Totals: 80 entries (57 rare shapes, 23 cleanups); 11 pass by (b) (5 rare shapes, 6 cleanups); 69 stay.

## Passing entries

| Entry | Kind | Second sighting | Post-register? | Origin issue | Open duplicate |
|---|---|---|---|---|---|
| `accessor-attribute-on-property-with-wrapped-initializer` | rare shape | #2323 (issues #1552, #2059) | yes (12-18) | #2062 closed | none |
| `block-comment-behind-attribute-list-open-bracket` | rare shape | #2337 (issue #2063) | yes (12-19) | #2173 closed | none |
| `doc-comment-between-property-name-and-accessors` | rare shape | #2318 (issue #2136) | yes (12-17) | #2303 closed | none |
| `rh5404-rh5110-trivia-between-type-brace-and-semicolon` | rare shape | #2316 (fix-scope-p9, issue #1140) | yes (12-13) | #2238 closed | none; related #2064 (new rule for the `;` behind a type's `}`) |
| `joined-accessor-list-condition-three-copies` | cleanup | #2323 (issues #1552, #2059) | yes (12-18) | — (written 12-17 by #2318) | none |
| `line-start-and-line-terminator-copies` | cleanup | #1686 | no (11-13) | #1512 closed | none |
| `region-blank-line-below-two-owners` | cleanup | #1683 | no (11-12) | #1574 closed | none |
| `switch-section-brace-layout-two-owners` | cleanup | #1558, #1570 | no (11-02) | #1518 closed | none |
| `trailing-whitespace-trim-copies` | cleanup | #1868 | no (11-19) | #1583 closed | none |
| `unicode-escape-name-value-stated-repeatedly` | cleanup (spec text) | #1735 | no (11-15) | #1694 closed | none |
| `wrapped-line-move-classifier-copies` | cleanup | #2282 (issue #2294) | no (12-12) | #2294 closed | none |

Cleanup status (checked by grep on `process-review`): none is done. `AttributeTargetUtilities.StartsLine` and RH5603 `IsLineBreakCharacter` still exist; both private `TrimTrailingWhitespace` copies (BlankLineCodeFixUtilities, DeclarationModifierUtilities) still exist; `BlankLineRegionDirectiveRewriter.EnsureBlankLineAfterRegionDirectives` keeps its own decision; `SwitchCaseBraceRewriter.IsLastLineEndedByFollowingToken` still exists; `KeptPartLayout.GetEnclosingInterpolatedString` still exists; `AccessorListLayout`, `PrecheckPhase.AccessorListGap` and RH5408 still combine the two predicates each; SHARED-DIAG-002 still does not state Unicode escapes.

## Proposed issues

1. **RH5527, RH5530: decide whether an accessor attribute on a property whose initializer value wraps is reported (output question)** — label `analyzer`. Since #2323 the rules no longer report `{ [return: Obsolete] get; set; } =⏎1;` and formatting joins the value, so option B of the entry's question now holds without a decision; the maintainer confirms B or restores A (report on the source lines).
2. **FMT-SPACE: keep one space between a block comment behind an attribute list's `[` and the first attribute (output question)** — label `formatter`. `[/* c */ A, B]` formats to `[/* c */A, B]`; recommended: keep the space, as elsewhere beside a kept comment.
3. **FMT-DOC: a `/** */` comment between a property, indexer, or event name and its accessor list gets no blank lines (output question)** — label `formatter`. Plain auto-accessor lists are now refused (FMT-UNSUP-025), but lists with accessor bodies and event lists still get `name⏎/** d */ {` with a blank line; `/* */` in the same place gets none.
4. **RH5404: decide the fix when a comment lies between a type's closing brace and its semicolon (output question)** — label `analyzer`. RH5404 reports `class C { int _x; } // note⏎;` and offers no fix; without the comment it drops the `;`, as the formatter does. The RH5110 half is settled (RH5110-003). Related: #2064.
5. **Formatter, Core: one predicate for "an accessor list the line-break phase joins"** — labels `formatter`, `maintenance`. `AccessorListLayout.Apply`, `PrecheckPhase.FindTriviaInFrontOfAccessorList`, and the RH5408 analyzer each combine `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` and `HasAttributedAccessor`; one Core predicate makes the precheck refusal and the layout collapse agree by construction. Copies agree today.
6. **Analyzers: route the remaining "starts its line" and "is a line terminator" copies to the shared facts** — labels `analyzer`, `maintenance`. Copies in `AttributeTargetUtilities.StartsLine`, RH5603, the RH8402 fix, `CopyrightHeaderTemplateResolver`, `ConfigurationManager`; RH5603's set lacks U+0085/U+2028/U+2029 (see the rare-shape entry `rh5603-file-ending-in-unicode-line-separator`). Reopens the scope of closed #1512.
7. **SHARED-BLANK-006: decide the blank line below a region directive once, in Core** — labels `formatter`, `maintenance`. `BlankLineRegionDirectiveRewriter` repeats `RegionDirectiveBlankLineUtilities`' decision with its own exemption; the copies agree on every probe. Reopens closed #1574.
8. **FMT-SWITCH: inserted switch-section braces leave their layout to the brace placement** — labels `formatter`, `maintenance`. `SwitchCaseBraceRewriter.AddBraces` writes its own line breaks (with `IsLastLineEndedByFollowingToken`) beside `BracePlacer` (FMT-BREAK-008); needs a phase-order change or a FMT-SWITCH requirement. Agree today. Reopens closed #1518.
9. **Reihitsu.Core: one trailing-whitespace trim for trivia lists** — label `maintenance`. Five copies (formatter `TriviaListUtilities` + forwarder, `BlankLineCodeFixUtilities`, `DeclarationModifierUtilities`, `GetOnlyMemberExpressionBodyRewriteUtilities`); the owner moves to Core. Agree today. Reopens closed #1583.
10. **SHARED-DIAG-002: state that Unicode escapes do not change a name's value** — label `documentation`. Stated separately in RH4001, RH4009, SHARED-DOC-012, SHARED-USING-004; state once and reference. Spec text only. Reopens closed #1694 (minus its audit part).
11. **Core, formatter: one classifier for which later lines of moved code move** — labels `formatter`, `maintenance`. `SyntaxIndentationUtilities.MovesWithWrappedCode` and `KeptPartLayout`'s own string walk classify the same lines with different boundaries; agree on the cells tried. Closed #2294 (layout-only mode takes the original column) offers the route that removes the Core copy.

All issues get `agent-filed`; each filing deletes its entry file in the same change.
