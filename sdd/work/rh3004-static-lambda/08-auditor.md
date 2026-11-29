Role: auditor
Commit: 0bdbe9ddc4665e7ce6beb993275323cb7a32049b
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head 0bdbe9d against base `origin/main` 9be4ad2b9c65d558c1822536c309e10a1c84c310. The checkout is 0bdbe9d, `git fetch` shows `origin/main` at 9be4ad2, and 9be4ad2 is an ancestor of the head. The diff matches the handovers: one production file (`RH3004UseLambdaSyntaxCodeFixProvider.cs`, +12/-5, `CreateLambdaExpression` only), one changed test (`FixOfStaticAnonymousMethodKeepsTheStaticModifier`), one new test class (`RH3004UseLambdaSyntaxModifierTests`, 37 tests plus the Fix All scenario), the spec `RH3004.md`, the change doc `rh3004-keeps-static.md`, and `sdd/work/`. `scripts/lane-check.sh behavior-change --base 9be4ad2`: confirmed, the diff needs behavior-change.

Evidence of my own, beyond reading: `scripts/apply-fix.sh RH3004` on 7 fixtures that no test pins, under LF and CRLF: 14 of 14 fixed, 0 invalid-result, 0 line-ending drift, each in 1 iteration (2 for the fixture with two diagnostics). The fixtures were: a line break between `static` and `delegate` on the block path; a block body in a switch-expression arm; `async static` with the block on lines of its own in an argument; `/* lead */ static` on the block path; `static delegate` in the hole of a multi-line raw interpolated string; a tab between `=` and `static` with a second block-body diagnostic on the next line; and a line break between `async` and `static` on the block path. Every block landed under `async` when present, otherwise under `(` behind `static` (FMT-INDENT-028), and every expression body stayed on the line of `=>`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH3004.md:105`; `sdd/changes/2026-11/rh3004-keeps-static.md:53` | – (documentation) | – | same requirement | The sentence that introduces the new RH3004-003 example says "the block of a `static` lambda aligns under its parameter list (RH3004-006)". The same example's `c` (`static async () =>`) aligns its block under `async`, as RH3004-006 and FMT-INDENT-028 require, so the sentence is false for one of its own examples. Change-doc entry 2 says the same thing in "as for every `static` lambda (FMT-INDENT-028)", and entry 3, directly below it, shows the opposite for `static async`. The normative text (RH3004-006) and the code and tests are right. Only the explanatory sentences overgeneralize. | Spec: "…the block aligns under `async` where the lambda has it, otherwise under its parameter list (RH3004-006)". Change doc: "as for every `static` lambda without `async`". This is text cleanup only: Markdown under `sdd/`, it cannot reach compiled behavior, diagnostics, or rule metadata, and no test or tag quotes it. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which modifiers the lambda keeps (`CreateLambdaExpression`, changed) | `AnonymousMethodExpressionSyntax.Modifiers`, every token, in source order, text only | Registration's `FindUnsupportedSyntax(CreateLambdaExpression(...))` and `ApplyCodeFixAsync` call the same method, so the precheck sees the lambda as built, `static` included (FC-043) | Same node, same text | ok |
| Trivia between the modifiers that the text rebuild discards (`ContainsDiscardedTrivia`, unchanged) | `anonymousMethodExpression.Span.Start` (the first modifier) through `ParameterList.Span.Start`, which covers every gap between `static`, `async`, and `delegate` | The rebuild drops all trivia in exactly that span. Only leading trivia of the first token (outside `Span`) survives, through `WithTriviaFrom` | Spans agree. Whitespace and line breaks are dropped and rejoined with one space, which RH3004-006 asks for. Comments and directives withhold the fix (pinned by 8 tests, `/* */`, `/** */`, `//`, `#if`/disabled text, `#pragma`, in all three modifier gaps) | ok |
| RH3004-008/-009 span "from its first token" (unchanged code, wording widened) | `anonymousMethodExpression.Span`, which starts at `static` when present | Spec wording now names `static`, `async`, or `delegate` | Agree | ok |
| Block anchor | Formatter `LambdaAlignmentContributor` (`async`, otherwise `(`) through `FormatNodeInDocumentAsync`; `MoveStatementsAsync` reads the formatted close-brace column, so it predicts nothing | RH5205 takes the same anchor | Agree. The fix holds no anchor logic of its own | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Modifiers a code fix carries from an anonymous method to a lambda | `rg "AnonymousMethodExpression" src` and `rg "ParenthesizedLambdaExpression\(\|SimpleLambdaExpression\(\|ParseExpression\(\$\"" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Formatter src/Reihitsu.Core` find no lambda builder other than `RH3004UseLambdaSyntaxCodeFixProvider.CreateLambdaExpression`. RH3106 keeps the node and its modifiers (`WithParameterList`) | one owner |
| Lambda block anchor (`async`, otherwise `(`) | `LambdaAlignmentContributor.GetAnchorToken` (formatter) and `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer` (analyzer); the run reuses both unchanged | the analyzer/formatter pair that SHARED-DIAG-010 defines, not changed |
| Rules that judge a lambda's modifiers | `rg` over `src/Reihitsu.Analyzer/Rules` for lambda rules that read `StaticKeyword` or `Modifiers`: only RH2002 (async void), which reads `async` and is unaffected by `static` or by order. RH7105 covers declarations only | no rule reorders or flags the kept modifiers (FC-007) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixOfStaticAnonymousMethodKeepsTheStaticModifier`, `FixOfAStaticAnonymousMethodInAnArgumentKeepsStatic`, `SpecExampleStaticAndAsyncAreKeptInTheOrderWritten`, the parent tests (return, `yield return`, arrow, assignment, conditional both branches, switch arm, array, collection, object initializer, parenthesized cast) | `static` and `async` kept in written order, with exact output text | Missing or reordered modifier, or wrong layout | `Verify`: exact text, the fixed state compiles, incremental and Fix All paths | adequate |
| Block-body tests (`…AlignsTheBlockUnderTheParameterList`, `…UnderAsync`, `…FormatterLaidOutKeepsItsColumn`, `…OnLinesOfItsOwnInAnArgument…`), each LF and CRLF where listed | Exact columns of the braces under the anchor, and the formatter's own output | Block in another column, or a second formatter pass that moves it | `VerifyCodeFixWithEndOfLine` (exact text, also the CRLF bytes) plus `AssertFormattingChangesNothing` (whole-document formatter no-op) | adequate. The formatter check is stronger than SHARED-FIX-007 needs |
| `FixAllKeepsStaticOnAnAnonymousMethodNestedInTheBlockOfAnother`, `FixKeepsStaticOnAnAnonymousMethodNestedInTheExpressionBodyOfAnother`, `FixAllCorrectsEveryDiagnostic` | Nested and repeated `static delegate` on one line both fixed, Fix All converges (FC-008, FC-026) | An inner fix lands on a stale span, or iterations exceed the stated counts | `Verify` with `NumberOfIncrementalIterations = 2`, `NumberOfFixAllIterations = 1`; `BatchCodeFixTestsBase` | adequate |
| `FixKeepsStaticWhenCompiledWithCSharp9` | Output compiles at the first language version that has static anonymous functions | Compile error in the fixed state under C# 9 | `Verify` plus a language-version transform | adequate |
| `FixJoinsALineBreakBetween…`, `FixWritesOneSpaceBetweenStaticAndTheParameterList`, `FixKeepsACommentInFrontOfStatic` | Gap whitespace joined to one space; leading comment kept with its space | Two tokens joined, a space doubled, or the comment lost or moved | Exact text (+ formatter no-op for the joins) | adequate |
| Eight `…WithholdsTheFix` tests | No action for a comment or directive in any modifier gap; diagnostic kept | An action registered | `VerifyNoCodeFixIsOffered` (also with `DocumentationMode.Parse`) | adequate |
| RH3004-011 tests (spec example LF and CRLF, `static async`, `async static`, `)` on a later line, comma cell with `MarkupMode.Allow`) | Later comment line keeps its column; parameter list behind the last modifier; the comma cell is withheld through the precheck on the built lambda | Later line moved, or the comma cell offered or withheld wrongly | Exact text; fixed state with markup for the withheld diagnostic | adequate |

## Visible output is decided

Every expected value the diff adds or changes is covered. Keeping `static` in any parent: answer 1A. Block under `(` behind `static`: answer 2A, together with RH3004-006 and FMT-INDENT-028, which are unchanged in substance. Modifier order: answer 3A. Comment over several lines: answer 4A, together with RH3004-011 and FMT-UNSUP-009. Withheld fixes: RH3004-004 and RH3004-009, which are unchanged. Joined line breaks and one space: RH3004-006 ("as the formatter lays it out"). All are recorded in `00-lead.md` *Maintainer answers* and in the change doc's *Decisions*. The rule page is unchanged. No `undecided output`.

## Failure classes dismissed

- FC-001, FC-002, FC-003: no guard or predicate was added or changed. Both sides of "the anonymous method was `static`" are pinned: none and `async` only by the existing tests, `static` and both orders by the new ones.
- FC-004, FC-005, FC-019, FC-020, FC-021 (matrices *Trivia in a gap* and *Both sides of a removed token*): `delegate` is the removed token, and every gap around it and between the modifiers is inspected by `ContainsDiscardedTrivia`. Tests withhold the fix for `/* */`, `/** */`, `//`, `#if` with disabled text, and `#pragma`. Leading trivia of `static` is kept (test plus my a4 fixture). Line breaks and whitespace are joined (tests plus my a1 and a7 fixtures).
- FC-006 and the *Tokens that touch* matrix: the text is built with explicit spaces and reparsed, so no elastic trivia is involved. Order is kept as written. C# 9 is pinned. Every fixed state compiles under the verifier and `apply-fix.sh`.
- FC-007: one iteration per diagnostic. No rule judges lambda modifiers (Policy ownership above). RH5205 on the static block outputs was checked by the skeptic, and the formatter is a no-op on them in the tests.
- FC-008, FC-026: covered by the nested and Fix All tests.
- FC-009, FC-043: registration and application share `CreateLambdaExpression`; the comma cell pins that the precheck runs on the built lambda.
- FC-010, FC-011, FC-012, FC-028, the tab matrix, and FC-038 to FC-042: no formatter phase changed and no shape was declared. In front of the target, a tab keeps its place as FMT-PIPE-017 says (my a6 fixture). A tab in front of a moving line is withheld as before (RH3004-006).
- FC-013, FC-014: no layout rule is new. The anchor agrees between `LambdaAlignmentContributor` and RH5205.
- FC-015, FC-016: one owner (Policy ownership). No sibling lambda builder exists.
- FC-017: see Assertion adequacy.
- FC-018, FC-036: no rename. FC-022, FC-023: the change only adds keyword text in front of the parameter list. Literals are untouched (my a5 fixture inside a raw interpolated string). FC-024, FC-025, FC-029: not declarations, members, or key/value layout.
- FC-027 (matrix *Parents of the handled node*): 13 parents are tested, plus the multi-line form and both nesting levels. A switch-arm block body and a multi-line interpolation hole were checked by my fixtures a2 and a5. A direct cast or binary operand stays withheld (RH3004-005).
- FC-030: the fix formats the annotated lambda only. `/* lead */ static` keeps its space, where whole-document formatting would glue it (see Hints).
- FC-031: the `CreateLambdaExpression` summary describes the new behavior. The `ContainsDiscardedTrivia` summary ("leading keywords") still holds.
- FC-032: the cleaner's Release build and the implementer's full analyzer run (12798/12798) postdate the production commit 5efa80a.
- FC-033, FC-034: the issue's exact argument input is a test. LF and CRLF are both run.
- FC-035: the test implementer recorded 30 failures on unchanged code, each only the missing `static` and the column that follows from it, before the implementation existed.
- FC-037: not a text-only claim.
- FC-044: the fix models no compiler result. Layout is read back from the formatter.
- Matrices *Documentation-comment ownership* and *Picking the last element*: an anonymous method is not a declaration, and no element is picked by position.
- Check 11 (cost of special cases): the production change adds no guard, condition, or special case.

## Architecture findings

_None._

## Hints

- Whole-document formatting removes the space between a block comment and the next token at the start of an argument: `N(/* lead */ static (int x) => x + 1)` becomes `N(/* lead */static (int x) => x + 1)`. It does the same for `/* lead */ async (` and `/* lead */ (int x)` and for `/* lead */ static delegate`, so the behavior is pre-existing and does not depend on this run. The code fix keeps the space because it formats only its node (FC-030). A comment inside an argument list is already a rare shape (RH5038). I did not check whether a spec decides this spacing, so it is recorded as an observation and not filed.

## Follow-up candidates

_None._
