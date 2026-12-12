Role: test implementer
Commit: 9214e75
Verdict: tests written

Repair round 1. I worked from `00-lead.md` (decisions 15 to 17), `13-auditor.md` (finding 1 and its fixtures), `14-spec-author.md`, my handovers 05 and 08, and the spec and change-doc diff of 89bfc8c. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the restated FMT-STRUCT-031 and its examples, the FMT-STRUCT-018 example, and the change doc's *Visible output changes*. None comes from patched code. Where an output's unchanged layout is not written in an example (the removal side, the comment row), it follows requirements this run does not touch (FMT-BLANK-011, the removal rows already pinned), and the head produces it today.

Every new keep-side test fails on 9214e75, and I read every failure diff. The formatter tests differ only by the removed semicolon; `SpecificationExampleOfAConditionalGroupBetweenTheAttributeListsKeepsTheBraces` differs only by the conversion to `class E;`. Each code-fix test differs only by the removed `;` (`-    ;` or `-};`/`+}`), and the RH5412 test fails because a code action is offered. Every removal-side test passes today, as it must.

## Tests

Path prefixes: `F/` = `tests/Reihitsu.Formatter.Test/`, `A/` = `tests/Reihitsu.Analyzer.Test/Formatting/`. AssertRuleResult checks the whole pipeline under LF and CRLF, that a second pass changes nothing, and that each phase run alone changes nothing. "Unchanged" means the expected output equals the input.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `F/Regression/Structural/DeclarationClosingBraceSemicolonDirectiveInsideTests.SpecificationExampleOfConditionalDirectiveInsideTheDeclarationKeepsTheSemicolon` (the spec keep example, `A` to `E`, unchanged) | FMT-STRUCT-031; FC-001, FC-044 | AssertRuleResult | fail |
| `…DirectiveInsideTests.SpecificationExampleOfDirectiveInFrontOfTheFirstTokenOrOfNoGroupLosesTheSemicolon` (the spec removal example: an `#if` in front of the first token, and `#pragma` inside) | FMT-STRUCT-031; FC-003 | AssertRuleResult | pass |
| `…DirectiveInsideTests.ConditionalDirectiveInsideTheDeclarationKeepsTheSemicolon`, 12 rows, all unchanged: the auditor's `a1` (closing brace's trivia), `c1` (member's trivia), `c3` (opening brace's trivia), `a2` (empty type); a balanced group with and without disabled text; a group with `#else`; a group with `#elif`; a group between attribute lists (with members); a group in a member's body; `};` on the brace's line (rare `A`); an empty type with a balanced group without disabled text (rare `E`) | FMT-STRUCT-031; FC-001, FC-002, FC-020, FC-027, FC-044 | AssertRuleResult | fail (all rows) |
| `…DirectiveInsideTests.ConditionalDirectiveInsideEveryDeclarationKindKeepsTheSemicolon`, rows: struct, record, interface, enum, block-scoped namespace, extension block | FMT-STRUCT-031; FC-016 | AssertRuleResult | fail (all rows) |
| `…DirectiveInsideTests.DirectiveInFrontOfTheFirstTokenOrOfNoGroupLosesTheSemicolon`, rows: `#if` in the `class` keyword's trivia (no attribute list), `#region`, `#nullable` | FMT-STRUCT-031; FC-003, FC-020 | AssertRuleResult | pass (all rows) |
| `…DirectiveInsideTests.ConditionalDirectiveInsideANestedClassKeepsItsSemicolonAndTheContainingClasssSemicolon` (one directive inside both the nested and the containing class; both `;` stay) | FMT-STRUCT-031; FC-027 | AssertRuleResult | fail |
| `…DirectiveInsideTests.ConditionalGroupAroundANestedClassAndItsSemicolonLosesTheSemicolon` (the other side, nested: `#if` in front of the nested class's first token, `#endif` behind its `;`) | FMT-STRUCT-031; FC-003, FC-027 | AssertRuleResult | pass |
| `…DirectiveInsideTests.ConditionalGroupWithoutDisabledTextThatOpensAnInitializerKeepsTheSemicolonOfANestedClass` (the change doc's nested example, the auditor's `c2` class; expected = the doc's "After", the initializer laid out as on `main`) | FMT-STRUCT-031; FC-044 | AssertRuleResult | fail |
| `…DirectiveInsideTests.CommentInFrontOfASemicolonKeptByADirectiveInsideTheDeclarationStays` (`// c` on its own line in the gap; comment, blank line above it (FMT-BLANK-011), and `;` stay) | FMT-STRUCT-031; FC-019, FC-021 | AssertRuleResult | fail |
| `F/Regression/Structural/EmptyTypeDeclarationAnotherBuildTests.SpecificationExampleOfAConditionalGroupBetweenTheAttributeListsKeepsTheBraces` (the FMT-STRUCT-018 example, unchanged; also the change doc's rare `F`) | FMT-STRUCT-018 | AssertRuleResult | fail |
| `F/Regression/Indentation/KeptDeclarationSemicolonColumnTests.SemicolonKeptByADirectiveInsideTheDeclarationWrittenDeeperMovesToTheBracesColumn` | FMT-INDENT-040 | AssertRuleResult | fail |
| `F/Unit/ReihitsuFormatterNodeClosingBraceSemicolonTests.SemicolonKeptByADirectiveInsideANestedClassInsideTheTargetStays` (target is the enclosing class; the `;` is written deeper and moves to the nested brace's column) | FMT-STRUCT-031; FC-028 | `AssertFormatsTarget` (two passes) and `AssertFormatsNode`, LF and CRLF | fail |
| `…NodeClosingBraceSemicolonTests.NestedClassTargetWithADirectiveInsideKeepsItsOwnSemicolon` (target's own `;` is its last token, only a line break in the gap; *Inside the formatted node* says the requirement decides it) | FMT-STRUCT-031; FC-028 | `AssertFormatsTarget` (two passes), LF and CRLF | fail |
| `A/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests.VerifySemicolonOfANestedClassWithADirectiveInsideStaysInTheFix` (change doc: RH5110 nested `C<T>`/`A`, `    ;` kept), LF and CRLF | FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5110…AnotherBuildTests.VerifyOwnSemicolonOfAClassWithADirectiveInsideStaysInTheFix` (change doc: RH5110 own `};` kept), LF and CRLF | FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `A/RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyOwnSemicolonOfAClassWithADirectiveInsideStaysInTheFix` (change doc: RH5404 own `};` kept), LF and CRLF | FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `A/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyConditionalGroupBetweenTheAttributeListsInFrontOfASemicolonIsReportedWithoutCodeFix` (change doc: RH5412 withheld on `F`, still reported) | SHARED-EMPTY-004 | `VerifyNoCodeFixIsOffered` | fail (a fix is offered) |

### Existing tests whose output the restated requirement changes

None. I searched every string literal in `tests/` (raw strings and `\n`-escaped strings, `DataRow`s included) with a script (`/tmp/ti15/scan2.py`, outside the repository). It finds each `}` followed by `;` across optional whitespace, line breaks, or a block comment; matches the brace back to its opening brace; keeps the matches whose header holds a type, enum, namespace, extension, or union keyword; and reports those with an `#if`, `#elif`, `#else`, or `#endif` behind the declaration's first line. It found one match, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs:2381`. That is a false positive: the braces are the `{|RH3202:…|}` markup of a method, not a type declaration. The test projects hold no fixture files besides `.cs` files. So every test from 05 and 08 keeps its expectation. The changed outputs are on shapes no existing test held:
- In the 05 tests, each directive stands in the gap or in front of the declaration's first token, for example the `#else` in front of `class E` or `#if !X` in front of `class A`.
- The spec's restatement says those gap cases decide as before.

## Not covered, and why

- **A group between the header and the base list or constraint clause** (for example `class A⏎#if X⏎    : I⏎#endif`). Not tested. The spec names attribute lists, the opening brace, members, and the closing brace as the places. 14-spec-author.md also found that the CLI refuses a directive behind a modifier as unsupported, and I did not test whether other header gaps are refused. The attribute-list row and the opening-brace row (`c3`) cover a directive in the header in front of the body.
- **FC-016 rows for union and record struct.** Not tested. 05's static proof still holds for the removal path: every `BaseTypeDeclarationSyntax` kind reaches it through one arm of `IsSemicolonBehindClosingBrace`. The new declaration condition is not built yet, so I cannot prove it has one call site. I added rows for six kinds instead (struct, record, interface, enum, namespace, extension block), covering both arms.
- **The FormatNode leg of a target whose own kept `;` is its last token.** Not tested. That target is the RH5110 and RH5404 path, which formats through `FormatNodeInDocumentAsync`, and the two own-`};` code-fix tests and `NestedClassTargetWithADirectiveInsideKeepsItsOwnSemicolon` cover it. 05 recorded that how `FormatNode` writes a node's final trailing trivia is a convention, not a spec statement. I did not want to pin that convention here.
- **The auditor's FC-041 hint** (condition 3 read in a detached root). Not tested. It is about the gap condition, not the repair's declaration condition. The auditor marks it uncertain and contrived, and the lead's worklist did not include it.
- **Fix All.** The inherited `FixAllCorrectsEveryDiagnostic` of the RH5110 and RH5404 classes already covers co-occurring diagnostics. A second scenario with directive-inside shapes would exercise the same Fix All machinery.
- **FC-040 (documentation mode).** Not reached: the condition reads directive trivia kinds, which do not depend on the documentation mode.
- **FC-004, FC-005, FC-019, FC-020, FC-021.**
  - `#pragma`, `#region`, and `#nullable` are tested on the removal side.
  - `#if`, `#elif`, and `#else` are tested on the keep side, with disabled text and without.
  - A comment in the gap is tested. A comment inside the declaration is irrelevant to the condition, which reads directives only.
- **FC-010, FC-017.** Covered by the helpers: AssertRuleResult and `AssertFormatsTarget` run two passes, under LF and CRLF.
- **FC-007, FC-008.** `VerifyCodeFixWithEndOfLine` checks convergence. Fix All is covered as above.
- **FC-013.** The auditor ran RH5113 and RH5204 on kept-semicolon outputs, and the shape `};` is the input as written. No layout rule is newly in question.
- **FC-006, FC-011, FC-012, FC-015, FC-018, FC-022 to FC-026, FC-029, FC-030, FC-036, FC-045, FC-046.** Not reached. A kept semicolon is the input as written: no rewrite, rename, literal, member kind, or loop is involved, and the check is a trivia-kind check. FC-015 and FC-046 are for the implementer and the auditor.
- **FC-038 to FC-043.** Nothing is declared unsupported (answer 3B, decision 15).

## Commands

```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonDirectiveInsideTests|FullyQualifiedName~EmptyTypeDeclarationAnotherBuildTests|FullyQualifiedName~KeptDeclarationSemicolonColumnTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnotherBuildTests|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests"
scripts/test.sh --configuration Debug --project architecture
```

Results on 9214e75:
- Formatter filter: Failed 26, Passed 32. The 26 are the new keep-side tests and rows listed above.
- Analyzer filter: Failed 7, Passed 247. The 7 are the three new fix tests under LF and CRLF, plus the RH5412 test.
- Architecture: Passed 295, Failed 0.

`scripts/format.sh` reformatted only the new test class.

## Follow-up candidates

_None_ new.
