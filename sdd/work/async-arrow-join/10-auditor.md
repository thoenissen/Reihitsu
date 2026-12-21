Role: auditor
Commit: 99517201babe5d21b6beb9f9dc3e7df4cb05521f
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the maintainer's answers, which I read from `00-lead.md` and the change doc, not from the prompt.

## Scope

- Head: `99517201babe5d21b6beb9f9dc3e7df4cb05521f`. The checkout is the head, and the working tree is clean.
- Base: `origin/main` and `git ls-remote origin refs/heads/main` are both `82ad10a2c30e1a1603e41304ae30065b9e929774`. `git merge-base --is-ancestor` confirms it is merged.
- **Full audit** of the whole diff against the base: 4 production files, 2 test files, 4 specs, the change doc, and the run folder. The diff is the one that `05`–`09` describe.
- **Fixtures and how they were run.** All fixtures are under `/tmp/aud/`, outside the repository.
  - `scripts/format.sh` on head: LF and CRLF, plus a second pass.
  - `scripts/apply-fix.sh RH5110` on head, and on a temporary detached worktree of the base, used to compare with `main`. I removed that worktree afterwards.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.GetParts` (the part now starts behind the `=>`), together with `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (the first line is checked only where the part starts it) | FC-001; matrix *Tab width across formatter phases*; FC-003 | – | PR-introduced (r10, r2); same requirement (r11, already on `main`) | See *Finding 1* below | Refuse the class by its cause. In RH5110's offer check, withhold the fix when a part that spans lines has a tab in the whitespace in front of the line its first token stands on, also where a token of the declaration starts that line. For example, measure each multi-line part's first line from its start for RH5110. The narrower alternative is to give the tab check `main`'s part, with the arrow included. That brings back `main`'s availability for r2 and r10, but leaves r11 failing. Add tests for r10, for r2 and its r1 boundary, and for r11 if it is refused. Then list in the change doc any change in when the fix is offered that remains. Whether the shared helper and SHARED-FIX-013 change for every fix is the lead's call; see *Follow-up candidates*. |
| 2 | low | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-014, the sentence of choices | – | – | PR-introduced | The new enumeration "a property's name, an accessor's keyword, or the `)` of a parameter list" leaves out an indexer's `]`. Before, the text said "property or indexer", and FMT-BREAK-026 names the `]`. This is text only and cannot reach compiled behavior. | Add "the `]` of an indexer's parameter list". |
| 3 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs`, class summary | FC-031 | – | PR-introduced | The summary still lists "expression-bodied property collapse". The phase now lays out the arrow of every expression-bodied member, and starts the arrow on its own line behind a constraint clause or a constructor initializer. This is a comment only. | Reword it to the arrow of every expression-bodied member. |

### Finding 1

The fix's tab withholding, SHARED-FIX-013, still inspects the parts. The part behind the last clause now starts behind the `=>`. So a tab in front of the line the arrow starts is no longer checked, yet the later lines of the expression are anchored to the expression's first token behind that tab.

`KeptParts` records that token's column with `ComputeDocumentColumn`, which counts the tab as one column. The preparation phase turns a tab inside the target into four spaces (FMT-TAB-001, FMT-PIPE-018). So the later line lands 3 columns away from the offset that RH5110-003 keeps under the target's own tab model.

FMT-PIPE-035 says that no caller passes a multi-line part with a tab in front of one of its lines, "because the fix is withheld for it (SHARED-FIX-013, RH5110-003)". SHARED-FIX-013, however, counts the first line only "where the part starts that line". The fix now passes such a part, so its output is decided by no requirement.

Each member, as LF and CRLF results of `apply-fix.sh`:

- **r10 — fails, new in this PR.** Input:
  ```
  int M<T>() where T : class⏎→=> Foo(1,⏎               2);
  ```
  (`→` is a tab.) On `main` the fix is withheld (`no-fix-offered`). On head it is offered and gives:
  ```
  where T : class⏎        => Foo(1,⏎                      2);
  ```
  `2);` is in column 22, which is an offset of 11 to `Foo`, counting the tab as one column. With the tab counted as four, as the target's tab replacement counts it, the offset is 8 and `2);` belongs in column 19.
- **r11 — fails, already on `main`.** Input:
  ```
  int M<T>()⏎→where T : class => Foo(1,⏎                              2);
  ```
  The fix is offered on `main` and on head, and both count the tab as one column. `main` puts `2);` in column 37 where tab-as-four gives 34. Head puts it in column 21 where tab-as-four gives 18.
- **r2 — offered now, output correct, not listed and not tested.** Input:
  ```
  int M<T>() where T : class =>⏎→1+2;
  ```
  On `main` the fix is withheld. On head it is offered with:
  ```
  where T : class⏎        => 1+2;
  ```
  No column here depends on the tab. But whether a fix is offered is a visible output, and the change doc's *Visible output changes* does not list this change. No test pins it.
- **Members that hold:**
  - r1, a tab in front of a lone `=> 1+2;` line: offered on `main` and on head, with a correct result.
  - r3, a tab in front of a later line of the expression: withheld on `main` and on head.
  - r9, a tab in front of the first line of a multi-line expression behind a lone `=>`: withheld on both.
  - r12, tabs in front of the arrow line and a later line: withheld on both.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The `=>` starts a line (method, local function) | `node.ConstraintClauses.Count > 0` | FMT-BREAK-026: the token in front of the `=>` ends a `TypeParameterConstraintClauseSyntax`. RH5110 `GetParts`: the arrow is a construct token for a method or local function with an expression body. | By the grammar, the clauses always stand directly in front of the arrow clause. A type or a delegate has no expression body. | agrees |
| The `=>` starts a line (constructor) | `node.Initializer != null` | FMT-BREAK-026: `ConstructorInitializerSyntax` | The initializer always stands directly in front of the arrow clause | agrees |
| Number of line breaks in front of the arrow (0, 1, or ≥2) | `EndOfLineTrivia` in the previous token's trailing trivia plus in the arrow's leading trivia | `LineBreakTriviaUtilities.CollapseTokenToSameLine`, which joins the same two lists. Its reach-back over tokens without text (omitted type arguments) cannot occur in front of `=>`. | Same gap. Comments, directives, and disabled text are refused by the precheck (FMT-UNSUP-013). | agrees |
| A kept expression body | `KeptParts.IsKeptNode(expressionBody)` or `IsKeptNode(expressionBody.Expression)` | RH5110 `GetParts`: the part starts at the expression's first token, so its outermost nodes are the expression and the `;` token. Every other caller's parts are statements, parameters, signatures, bodies, or elements, and none starts at an expression behind an arrow. | Same boundary | agrees |
| Tab withholding (SHARED-FIX-013) | The part's lines; the first line only where the part starts it | The decision it protects: the offset of the part's later lines to the part's first token, which any tab in front of that token on its line decides | The guarded span is narrower than the decision since the part boundary moved behind the arrow | mismatch, finding #1 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Line breaks at a member's `=>` | `rg "ArrowExpressionClause\|ExpressionBody" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/Indentation src/Reihitsu.Core` finds only `PropertyLayoutLineBreakRewriter` deciding them. The `=>` of a lambda or a switch arm is `JoinedGapUtilities`' (FMT-BREAK-041), a different construct. | one owner |
| Keeping an expression body | `rg RequiresExpressionBodyPreservation src` finds the one owner, `ExpressionBodiedTransformUtilities`, called by the six `ExpressionBodied*Transform` rewriters | one owner |
| Tab withholding of layout-only fixes | `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`, with `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine*` | one owner. Its span is the defect (#1), not a second copy. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `MemberArrowJoinTests` (29 tests with an expected value) | The exact output of FMT-BREAK-026 for each member kind, enclosing scope, and head kind | Any column, line, or join differing from the expected text; output unstable on a second pass or per phase; a CRLF difference | `AssertRuleResult`: LF and CRLF, a second pass, per-phase stability | adequate |
| `LaidOutArrowsOfKeptMembersStay`, `ArrowBehindAConstraintClauseInANonVerbatimInterpolationKeepsItsLineInCSharp10` | Output that is already laid out stays; no line break is written into a C# 10 interpolation | Any change to the input. The C# 10 input really holds an arrow on a clause's line, which the new code would move. | `AssertRuleResult` with no expected value, meaning unchanged | adequate |
| `JoinAppliesInANodeLevelRoot` | `FormatNode` joins the arrow | The joined line is missing, LF or CRLF | `Assert.Contains` over trimmed lines, one pass | adequate for its claim. It checks neither columns nor a second pass, but its claim is only the join. |
| RH5110 changed and new tests (`VerifyFixPlacesAnArrowAtTheEndOfTheClausesLineBelowTheClause`, `…LoneArrow`, `VerifyFixRemovesABlankLineInFrontOfTheArrow`, the spec examples, `GetFixAllScenario`) | The exact fix result of RH5110-003 | Any different text; a second fix iteration needed; a CRLF difference | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine`, Batch Fix All | adequate. The tab cells of the moved part boundary are untested (#1). |

## Failure classes dismissed

- **FC-002.** The qualifier "last token of a clause or initializer" follows from the grammar (Guard scope).
- **FC-004, FC-005, FC-019, FC-020, FC-021.** The precheck refuses every comment, directive, and disabled text at either arrow gap, for every arrow owner (FMT-UNSUP-012/013, unchanged). The existing tests per member kind are listed in `05`. A disabled branch stays as written: fixture `f4_cond.cs` and the spec example.
- **FC-006.** No token is created or removed; only whitespace and line breaks change.
- **FC-007, FC-008, FC-009.** Every RH5110 fixture converged in 1 iteration, and Fix All is covered. The offered fixes change the document.
- **FC-010, FC-012.** `format.sh` was run twice over `f1`–`f4` and `f2`; the second pass gave `Formatted 0`. CRLF output equals LF output, and every line ends in CRLF. The later rewriters `GenericConstraintLineBreakRewriter` and `DeclarationBraceLineBreakRewriter` do not touch the arrow gap.
- **FC-011.** No loop.
- **FC-013, FC-014.** No analyzer reads a member's `=>` line (`rg EqualsGreaterThanToken src/Reihitsu.Analyzer`). RH5110 reads the `where` column, which does not move. The skeptic ran 12 layout rules over the After blocks.
- **FC-015.** One owner (Policy ownership).
- **FC-016, FC-025, FC-027.** These were exercised:
  - all nine arrow owners;
  - an interface default method, `allows ref struct`, an attribute line, and a wrapped parameter list with an attribute;
  - a lambda block, a switch expression, and a raw string behind an arrow that starts a line;
  - a local function in a lambda that is kept for a conditional group;
  - `: this(a⏎+ b)`.
  The output was correct and stable in each case.
- **FC-017.** See Assertion adequacy.
- **FC-018, FC-036.** No rename.
- **FC-022.** A raw string behind a moved arrow aligns under its quotes and is stable (`f3_raw.cs`).
- **FC-023.** Identifiers are not inspected.
- **FC-024.** An extension block, an interface default member, and an operator were exercised.
- **FC-026.** The tokens are taken from the node by `getExpressionBody`, never re-resolved by text.
- **FC-028.** Covered by `JoinAppliesInANodeLevelRoot`. No code fix passes such a member to `FormatNode`.
- **FC-029.** No key/value layout.
- **FC-030.** RH5110's target is its declaration. When RH5110 reports a type's clause, the member arrows inside the type's body are restored as part code: `r7_class.cs` keeps `=>` / `await` as written.
- **FC-031.** The changed members' summaries are accurate apart from #3.
- **FC-032.** The merge commit `77d7e85` holds only tooling. The lead reports the build green after it.
- **FC-033, FC-034.** The tests use the issue's own shapes, under LF and CRLF.
- **FC-035.** The expected values were written from the spec before the implementation (`05`, all of them failing on the unchanged code).
- **FC-037.** Not a text-only claim.
- **FC-038 to FC-043.** Nothing is declared unsupported (answer 5A). The joins carry only whitespace, so no phase produces a declared shape. `FindUnsupportedSyntax(declaration)` is unchanged.
- **FC-040.** The precheck is unchanged.
- **FC-044.** The member-kind predicate reads syntax. #1's mismatch is a measurement of a tab, which a cheap refusal ends.
- **FC-045.** No types are read.
- **FC-046.** At most three `ReplaceToken` calls per member visit, on the member alone. This is linear per member and matches the existing property and accessor visits.
- **Matrices *What stands in front of an anchor token*, *Documentation-comment ownership*, ordering, converted type, and *Picking the last element*.** The change moves no `where`, first token, attribute, or declaration, and picks no element.

## Architecture findings

_None._ #1 is a span mismatch between the fix's part boundary and the shared tab check. Its cell r11 already exists on `main` and comes from two components counting one tab differently: `KeptParts` original columns count it as one, while the preparation phase replaces a tab inside the target with four spaces. That is pre-existing and is named under *Follow-up candidates*. It repeats no earlier audit finding of the run.

## Hints

- **Fixes that format a whole member through the formatter now also join a kept nested arrow.** This applies to fixes that format the member without parts, for example the RH3202, RH3203, and RH3208 conversion through `ExpressionBodyCodeFixUtilities.ConvertBodyAsync`. A wrapped arrow of an `async`-alias local function nested in that member, inside a lambda block of the converted expression, is now joined by FMT-BREAK-026. That is the formatter's layout, which those fixes delegate to. I did not run it. The shape is rare, and no requirement says otherwise.
- **The `PropertyLayoutLineBreakRewriter` name** is already registered as a cleanup (decision 9).

## Follow-up candidates

- **Tab withholding misses parts that start mid-line behind a tab inside the target.**
  - SHARED-FIX-013 counts a multi-line part's first line only where the part starts that line. A part that starts mid-line, behind a target token on a line indented with a tab, therefore gets its later lines' offset computed with the tab as one column, while the preparation phase counts it as four.
  - Structural cause: `KeptParts.Mark` takes original columns from `ComputeDocumentColumn`, which counts a tab as one, and `TabReplacement` replaces a tab inside the target with four spaces. Two components count the same tab differently. This is the *Tab width across formatter phases* class.
  - Fixes other than RH5110 that have such a part (layout-only fixes whose construct token precedes a multi-line part on the same line) were not traced. For RH5110 the member is #1's r11, which the lead may take into #1's refusal.
  - Damage: none to code. Only the column of a continuation line changes, and the result compiles.
  - Corpus: no corpus hit. `rg -l $'^\t' --glob '*.cs' src` finds no tab-indented line, and RH5601 reports tabs.
