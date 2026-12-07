Role: auditor
Commit: e3ec93fa2138849e4e5132a1b2638dc24a3855b5
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head e3ec93f against base `origin/main` 95c930301dbf93564e4bf15dad67c1f18e991a25. I checked the state first. The checkout is e3ec93f. `git fetch` shows `origin/main` at 95c9303. `git merge-base --is-ancestor` confirms main is merged. The diff against main matches the handovers:
- one production file, `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/KeywordSpacingRule.cs` (+5/−2)
- the spec (FMT-SPACE-002 sentence, FMT-SPACE-033) and `requirement-ids.txt`
- the change doc `sdd/changes/2026-12/case-keyword-spacing.md`
- the new `CaseKeywordSpacingTests.cs`
- two changed formatter tests and one new RH5205 test
- `sdd/work/`

`scripts/lane-check.sh behavior-change` reported `confirmed`. The only uncommitted change in the tree is the lead's `00-lead.md`, which I did not touch.

Issue thoenissen/Reihitsu#2134 (`agent-filed`) asked for one space between `case` and a string or character literal. Maintainer answer 1A widened that to every token behind every `case` keyword, in labels and in `goto case`. FMT-SPACE-033 states it, and the change doc records it under *Decisions*. Everything the issue asked for is addressed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | _None._ | – |

### Check 1: against the specs

I traced how `SpacingPolicy._rules` decides any pair with `CaseKeyword` on the left. The rules ahead of `KeywordSpacingRule` behave like this:
- `AttributeListCloseBracketSpacingRule`: needs `]` on the left.
- `NoSpaceSpacingRule`: its right-token conditions are `)`, `]`, `,`, `;`, a generic `<`/`>`, a nullable `?`, a member-access symbol, or a postfix operator. None of these can follow `case`. Its left-token conditions never match `case`.
- `CommaSpacingRule`: needs a comma.
- `SingleSpaceSpacingRule`: returns 1 or null.
- `OperatorSpacingRule`: returns 1 or null.
- `ForLoopSemicolonSpacingRule`: needs `;`.
- `AttributeTargetColonSpacingRule`: needs `:`.

None of them returns 0. So `KeywordSpacingRule` (or an earlier rule giving 1) decides every same-line gap behind `case` as exactly one space, whatever the right token is. That makes FMT-SPACE-002's "may decide at any place in this order" true. The token kind alone fixes the scope: only `CaseSwitchLabel`, `CasePatternSwitchLabel`, and `GotoCaseStatement` hold a `CaseKeyword`, and the rewriter does not visit structured trivia (`CSharpSyntaxRewriter` default), so a doc-comment cref is never reached.

The line-break side holds through `AreSeparatedByEndOfLine` (FMT-SPACE-001). The comment side holds through the existing trailing-trivia and `NormalizeGapBehindLeadingComment` path (FMT-SPACE-013/014).

Every example in the spec and the change doc is asserted verbatim:
- the main example, the comment example, and the column-shift example in `CaseKeywordSpacingTests`
- the RH5205 row in `VerifyFixWritesTheSpaceBehindCaseInTheLambdaBody`

Every one of the skeptic's candidate rows 1–13 and 15–17 has a test. Row 8 was already pinned by `VerbatimIdentifierKeywordSpacingTests`. Row 14 (`/** */` in the gap) is excluded on purpose as the open thoenissen/Reihitsu#1077 class. Today that gap is turned into a line break before horizontal spacing runs, so this change cannot reach it.

Extra probes I ran with `scripts/format.sh` twice. Fixtures were in `/tmp/aud`, outside the repository:
- **A tight variant of the change doc's column-shift example, plus a multi-line list pattern `case[⏎1,⏎2⏎]:`.** One pass gave exactly the output the formatter gives for the already-spaced input (byte-identical), and a second pass reported `Formatted 0 of 1 file(s)`. The list-pattern cell is not in the tests. It holds: `[` moves to column 17, and its elements and `]` follow.
- **Top-level statements with `case(1):`, `case\t-2: case~3:` (a tab and two labels on one line), `case checked(4):`, and `goto case(1);`, plus a field-initializer lambda with `case>9 and<20 when i is(10):` and a multi-line `case(1 or⏎2) when i > 0:`.** Every gap became one space. The wrapped `when` stayed anchored on `case`, which `CaseWhenClauseContributor` keys on the `case` keyword, so it does not move. The second pass was stable. `compile-fixture.sh`: the only error was CS8805, the top-level-program-must-be-executable error, which is semantic only.

### Check 10: visible output is decided

Every expected value the diff adds or changes is covered:
- **`CaseKeywordSpacingTests` and the RH5205 test:** FMT-SPACE-033 under maintainer answer 1A. The change doc's *Decisions* and `00-lead.md` *Maintainer answers* both record it.
- **The column shifts:** unchanged FMT-INDENT-019 and FMT-RAW, applied to 1A. This is lead decision 3, and the change doc's *Decisions* section "Aligned lines follow the token behind `case`" records it.
- **`case (1) or (2):`:** FMT-SPACE-010 and FMT-SPACE-033.
- **The moved FMT-SPACE-031 boundary, `case string t when@"y" == t:` unchanged:** unchanged FMT-SPACE-002. The *Non-goals* of `horizontal-spacing.md` name the gap behind `when` in front of anything but an `@` identifier.

No rule page changes.

### Check 9: scope

Every changed path is in scope. No `TODO`, no commented-out code, and no tracker reference in source.

### Check 11: cost of special cases

The production change is one `case` line in an existing switch, plus updated summaries. It adds no guard and no special case, so check 11 has nothing to report.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the left token a spaced keyword (`IsSpacedKeyword` gains `CaseKeyword`) | The left token's kind only | FMT-SPACE-033 "the `case` keyword of a `case` label or a `goto case` statement". `CaseKeyword` occurs only in those three node kinds, and `default` is `DefaultKeyword`. | Spans agree. No qualifier ("label", "goto case") is left unchecked, because the token kind implies both (FC-002). Both sides are tested: `case` vs `default`/`goto default` in `SpacedCaseAndDefaultLabelsStayUnchanged` (FC-003). | holds |
| The `return`/`throw` + `;` and `new` exceptions of `GetKeywordSpacing` | Keyed on `ReturnKeyword`/`ThrowKeyword`/`NewKeyword` | None for `case` | `case` can never match an exception | holds |
| Gap with a line break (FMT-SPACE-001), unchanged | `AreSeparatedByEndOfLine(left, right)` in `HorizontalSpacingRewriter` | FMT-SPACE-033 "Written on one line" | Agree. `LineBreakBehindCaseIsKeptWithTheTriviaInTheGap` covers both sides with 5 rows. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The space behind the `case` keyword | `rg -n "CaseKeyword" src`: only `KeywordSpacingRule.cs:92`. `SingleSpaceSpacingRule` (`{`, FMT-SPACE-009) and `VerbatimIdentifierKeywordSpacingRule` (`@` identifier, FMT-SPACE-031) also decide disjoint pairs with `case` on the left. | The overlap is stated in the spec (FMT-SPACE-002, FMT-SPACE-033 "Whatever follows"). All three give 1, so order and owner change no output. Parity is pinned by `BraceOfAPropertyPatternBehindCaseGetsOneSpace` and the existing `VerbatimIdentifierKeywordSpacingTests` (`case@N.K.V`, `goto case@K.V`, `case var@t`). Not an FC-015 finding. |
| Who consumes `SpacingPolicy.GetDesiredSpacesAfter` | `rg -n "SpacingPolicy\." src`: only `HorizontalSpacingRewriter` (lines 76 and 149) | One consumer. No join separator or other phase reads it. |
| The keyword list of RH6001 (`RH6001KeywordsMustBeSpacedCorrectlyAnalyzer`, a list of statement keywords followed by `(`) | Its own list, without `case`, `new`, or `operator` | A different construct under P11. The skeptic weighed a new `case` rule and the lead dropped it (decision 5). FC-013 holds: see *Failure classes dismissed*. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleEveryTokenBehindCaseGetsOneSpace` | The spec's main example, exactly | Any gap behind `case` other than one space; `case> 9` | `AssertRuleResult`: exact text, LF and CRLF, second pass, phase stability | adequate |
| `SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` | The comment keeps its place, the space goes behind it, and the line break is kept | `case /*a*/"x"`, a moved comment, or a joined `case⏎"z"` | `AssertRuleResult` | adequate |
| `RelationalOperatorsBehindCaseGetOneSpaceOnBothSides` | `<`, `<=`, `>=` are spaced on both sides | `case< 5` | `AssertRuleResult` | adequate |
| `PrefixOperatorsCastsAndPatternsBehindCaseGetOneSpace` | `+`, a cast, `!`, a positional pattern, and list patterns each get one space | A tight gap | `AssertRuleResult` | adequate |
| `OtherLiteralFormsBehindCaseGetOneSpace` | Literal forms (FC-022) get one space | A tight gap, or changed literal text | `AssertRuleResult` (exact) | adequate |
| `TokensBehindGotoCaseGetOneSpace` | The `goto case` sibling (FC-016) | `goto case(@"a")` kept | `AssertRuleResult` | adequate |
| `BraceOfAPropertyPatternBehindCaseGetsOneSpace` | Parity with FMT-SPACE-009 | `case{ }` | `AssertRuleResult` | adequate |
| `RunOfWhitespaceBehindCaseBecomesOneSpace` | A run becomes exactly one space | Two spaces kept | `AssertRuleResult` | adequate |
| `SpacedCaseAndDefaultLabelsStayUnchanged` | The stable side, and `default` is not the rule's | Any change | `AssertRuleResult(input)` | adequate |
| `LineBreakBehindCaseIsKeptWithTheTriviaInTheGap` (5 rows) | The line break and the trivia's line placement are kept | The next line does not start with the expected text, or a second pass changes it | `AssertLineBreakIsKept` (LF/CRLF) + `AssertSecondPassIsStable` | adequate. The rule cannot reach a gap that holds a line break, so a line-placement check plus stability matches the guarantee. |
| `LinesAlignedToTheTokenBehindCaseFollowTheSpace` | One-pass columns of the aligned lines (FC-017, FC-035) | Today's "Before" columns, or a shift only on the second pass | `AssertRuleResult` (exact first pass and second pass) | adequate |
| `CaseInsideALambdaALocalFunctionAndANestedSwitchGetsOneSpace` | The *Parents* matrix | A tight gap in any parent | `AssertRuleResult` | adequate |
| `FormatNodeOnADetachedNodeWritesTheSpace` (3 node kinds × LF/CRLF) | FC-028: `FormatNode` writes the space | `case"x":`, `case> 9:`, `goto case"x";` | `Assert.AreEqual` on the trimmed node text | adequate. The trim only drops the node's indentation and line break. `FormatNodeInDocumentAsync` is covered by the RH5205 test, which uses it. |
| `VerifyFixWritesTheSpaceBehindCaseInTheLambdaBody` (LF/CRLF) | The code-fix surface writes the space | The fix writes `case"x":` | `VerifyCodeFixWithEndOfLine` (exact fixed code, iterated) | adequate |
| `HorizontalSpacingRequirementTests.OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel` (changed) | `case (1) or (2):` | `case(1) or (2):` | `AssertRuleResult` | adequate. The summary is updated (FC-031). |
| `VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap` (changed) | FMT-SPACE-031's literal-is-no-identifier boundary, now behind `when` | `when @"y"` | `AssertRuleResult(input)` | adequate. The boundary is still shown, because no rule spaces the gap behind `when`. |

## Failure classes dismissed

**Classes checked and holding**
- **FC-001, FC-002, FC-003:** see *Guard scope*.
- **FC-010:** every new test runs LF and CRLF.
- **FC-013:** the skeptic swept RH6001–RH6024, RH5001–RH5010, RH5019–RH5021, RH5029, RH5030, RH5103, RH5204, and RH5306 on the one-line output. I ran `scripts/apply-fix.sh` for RH5202, RH5204, RH5302, RH5306, RH5308, RH6001, RH6002, and RH6003 on the spaced multi-line output (raw strings behind `case` and `goto case`, a wrapped `and`, and multi-line parenthesized and list patterns). Every run gave `2 no-diagnostic`.
- **FC-015:** see *Policy ownership*.
- **FC-016:** `goto case` and every holder of `CaseKeyword` are covered.
- **FC-017:** exact first pass and second pass.
- **FC-019, FC-020, FC-021:** the *Trivia in a gap* cells are covered on one line and across a line break: an end-of-line `//`, `/* */` before and behind the break, `#pragma`, and `#if`/`#else` with disabled text. The `/** */` cell is the pre-existing thoenissen/Reihitsu#1077 relocation, which runs before this phase. A directive cannot stand on the line of `case`.
- **FC-022:** literal forms, including multi-line raw strings, keep their values. Content and closing quotes move together.
- **FC-026:** two labels on one line were probed, and the decision is local to the token pair.
- **FC-027:** multi-line forms and nesting are covered.
- **FC-028:** `FormatNode` and `FormatNodeInDocumentAsync` (through RH5205) both write the space.
- **FC-031:** the class summary and the `IsSpacedKeyword` summary describe `case`. `GetKeywordSpacing`'s comments still hold.
- **FC-033, FC-034:** the issue's own `case"x"`, `case@"y"`, `case'c'` shapes are asserted directly.
- **FC-035:** the expected values match the spec and change-doc text, which were written before the implementation (02/04 at 2f3ca54/9a718df, implementation at 31259bd).

**Classes that cannot reach the change**
- **FC-004, FC-005:** no token is removed, moved, or joined. Only spaces are written into a gap that is on one line.
- **FC-006, FC-023, FC-024, FC-025, FC-036:** no rewrite of syntax. A space between two tokens that are already separate changes no meaning.
- **FC-007, FC-008, FC-009, FC-018, FC-030:** no code fix changes. RH5205 only inherits formatter output, and its Fix All is unchanged (`GetFixAllScenario`).
- **FC-011, FC-012:** no loop. No later phase edits same-line gaps: indentation places line starts only, and cleanup moves no token.
- **FC-014:** no new rule.
- **FC-029:** no key/value layout.
- **FC-032:** formatter results were taken after the compiled change (06 and 07 at or after 31259bd). The main merge touched only line-breaks spec and tests.
- **FC-037:** no comment-only claim.
- **FC-038 to FC-043:** no unsupported shape is declared or checked, and no comment is produced into a declared span.
- **FC-044:** no modelled computed result. The rule reads one token kind.
- **Matrices that do not apply:** *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element*. No token is removed, no declaration moves, no node is built, and no element is picked.
- **Tab width:** the tab is replaced before spacing (FMT-TAB-001). The `case\t-2` probe gave `case -2`.

## Architecture findings

_None._ The gap behind `case` has one deciding type, and the two other rules that decide disjoint pairs with `case` on the left give the same value under a spec statement that says so.

## Hints

- The change doc's *Decisions* section "Rule scope stated by the keyword token" says "Widening FMT-SPACE-012's list of statement keywords was rejected". The implementation, though, adds `CaseKeyword` to `KeywordSpacingRule.IsSpacedKeyword`, the code owner of FMT-SPACE-012. The two statements are consistent: FMT-SPACE-012's text is unchanged, and the same paragraph leaves the carrying code to the implementation (lead decision 4). Still, a reader of the merged change doc may take the sentence as a statement about the code. This is text in a change doc, cannot reach compiled behavior, and is not a finding.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`: the #1077 instance `case/** d */"x":`, and the `when` gap output question.
