Role: auditor
Commit: 6aeca3a468b6337001c52574e9e36e6d7b5884e0
Verdict: findings

My prompt gave no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `6aeca3a468b6337001c52574e9e36e6d7b5884e0`, checked out with a clean tree.
- `origin/main` is `5b674b595f7ec09cf16f9014c274c255901e931e`, as the prompt says, and it is an ancestor of the head (merged).
- This is a full audit of `5b674b5...6aeca3a` for thoenissen/Reihitsu#1446 and thoenissen/Reihitsu#1959.
- The diff matches the handovers:
  - production: `RH5404ElementMustNotBeOnSingleLineAnalyzer.cs` only;
  - tests: the two RH5404 test classes;
  - docs: spec, ledger, change doc, and rule page.
- `scripts/lane-check.sh behavior-change`: confirmed.

Evidence I built myself. Fixtures are under `/tmp/au/` (`in`, `f1`, `f2`, `fmt`, `semi`, `nest`, `ml2`, `ml2f`, `ml3`, `ml4`):
- `scripts/compile-fixture.sh /tmp/au/in`: 13 of 13 compile.
- `scripts/apply-fix.sh RH5404` results, LF and CRLF:
  - `/tmp/au/in`: 26 fixed, all in 1 iteration. The fixtures cover a comment tail behind `{`, an EOL comment, an enum with a comment in front of `}`, `#region`, an `#if/#else` group, a nested `};`, a raw string, `///` behind `{`, a sibling behind `}`, `#if` in a reported body, `#endregion` behind the type, an extension block with `};` on the closing side, and a method on the `{` line.
  - `/tmp/au/semi`: 8 fixed.
  - `/tmp/au/nest` (three nesting levels): fixed in 1 iteration.
  - `/tmp/au/ml3`: 6 fixed.
- `scripts/format.sh` on a copy of `/tmp/au/in` (`f1`), then on a copy of `f1` (`f2`): 13 files, then 0. `diff -r` was empty. `scripts/apply-fix.sh RH5404 /tmp/au/f1`: 26 no-diagnostic (FC-013 holds on this sample).
- `/tmp/au/ml2`: the formatter keeps `class K⏎{⏎    int _y; /* a⏎    b */ }` as written, and RH5404 does not report it (see finding #1).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5404ElementMustNotBeOnSingleLineFormatterTests.cs`, `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` | FC-003, FC-013, FC-017 | – | same requirement (RH5404-005, SHARED-DIAG-010) | **The closing side of the RH5404-005 trivia boundary is tested only on its reported side.** The formatter keeps `}` behind the closing line of a multi-line comment, a placement the maintainer accepted (FMT-BREAK-006 rationale in `line-breaks.md`). `scripts/format.sh` leaves `class K⏎{⏎    int _y; /* a⏎    b */ }` unchanged. It writes `class K { /* a⏎   b */ int _a; /* c⏎   d */ }` as `class K⏎{ /* a⏎   b */⏎    int _a; /* c⏎   d */ }`. RH5404 must not report either output. Today it does not, because the last token `;` ends on an earlier line (`/tmp/au/ml2`, `/tmp/au/ml2f`: no-diagnostic). No test pins this. A closing-side check that reads "anything but whitespace in front of `}` on its line" would report the formatter's own output, and every current test would stay green.<br>**Cells, side × comment form × line.** Opening side, all held and tested: `/* */` on the line; `/** */` on the line; `//`; a multi-line `/* */` with the token on a later line (analyzer test and formatter test). Closing side: `/* */` on the line is held and tested (`VerifyBlockCommentBehindALastMemberOnTheClosingBraceLineIsReportedAndFixed`); a multi-line `/* */` whose tail is on `}`'s line is held and **untested**; `/** */` on the line (`class K⏎{⏎    int _y; /** a */ }`, reported and fixed in 1 iteration, `/tmp/au/ml2/c.cs`) is held and **untested**; `//` cannot stand in front of `}` on its line. | Add the closing-side formatter outputs to the formatter class with `VerifyFormatter(source)`, which asserts unreported, unchanged, and stable under LF and CRLF: `class K⏎{⏎    int _y; /* a⏎    b */ }` and `class K⏎{ /* a⏎   b */⏎    int _a; /* c⏎   d */ }`. For example, widen `VerifyFormatterOutputWithACommentBehindTheOpeningBraceIsNotReported` and its name to cover both braces. Optionally add the `/** */` closing-side cell as a reported-and-fixed analyzer test. |
| 2 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs:33` | FC-031 | – | PR-introduced | `ApplyCodeFixAsync` documents its parameter as `<param name="declaration">Single-line type declaration</param>`. Since RH5404-005, the fix also receives multi-line declarations (big `K`, `class K⏎{⏎    int _y; }`), so the comment describes the earlier input domain. Comment only: it cannot reach compiled behavior. | Reword it to "Reported type declaration or extension block". |
| 3 | low | `sdd/changes/2026-12/rh5404-brace-line-and-trailing-semicolon.md`, *Visible output changes* §8 | – | – | PR-introduced | §8 says the old rule page "said only that the body must not be written on one line". The old Description also said each brace must be on its own line and each member of a non-enum type on its own line. So the page change also removes those claims (shapes `N` and `M`, which stay unreported under answer 1A). The change doc misstates the rule-page change the maintainer reviews. Documentation only. | State the before-state correctly: the page claimed braces and members on lines of their own, and those claims are dropped to match answer 1A. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| "Has a brace body" (early return, RH5404-006) | `OpenBraceToken` kind and `IsMissing`, `CloseBraceToken.IsMissing` | `EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport` lines 56–58 (the same three conditions); `IsSemicolonBehindClosingBrace` in the provider's RH5404-004 guard (requires a present `}`) | Same expression, same boundary. `class C;`, `class C<T> where T : class;`, `record struct P(int X);`, and `union U(int, string);` are excluded; `{ };` is included | ok |
| RH5404-005, opening side | `OpenBraceToken.GetNextToken()` (skips trivia, skipped tokens, and zero-width tokens), its span start line against `{`'s start line | FMT-BREAK-002/-007 in the line-break phase: it breaks a token behind `{` and keeps a comment behind `{` | Formatter outputs `{ /* c */`, `{ /* a⏎ b */`, and `{ // c` are unreported (formatter test, `/tmp/au/f1`); `///` behind `{` is turned into the member's doc comment by the formatter, in the CLI too | ok |
| RH5404-005, closing side | `CloseBraceToken.GetPreviousToken()`, its span end line against `}`'s line | The same formatter phase: it breaks `}` off a token and keeps `}` behind a multi-line comment's closing line | Agree (`/tmp/au/ml2`) | ok in code; untested (#1) |
| RH5404-005, empty body | `firstToken == CloseBraceToken` | FMT-STRUCT-017 (empty type → `class D;`), and the formatter keeps empty enum and extension-block braces on two lines | Agree: `class Q⏎{⏎}`, `class Q { // c⏎}`, `enum E { /* c */⏎}` are unreported | ok |
| RH5404-004 fix guard (unchanged code, now reached for every kind) | `}` trailing trivia plus `;` leading trivia | FMT-STRUCT-031 carries that trivia behind `}` | Pinned per kind for class and extension block (block, EOL, own-line, `/** */`, `#if` with disabled text, `#pragma`); the Core test pins the trivia members | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A type has a brace body | `rg "OpenBraceToken.IsKind\(SyntaxKind.OpenBraceToken\)" src` finds: `EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport` (Core, :56); `RH5404ElementMustNotBeOnSingleLineAnalyzer.OnDeclaration` (:84); `RH2111TypesShouldNotExceedTheLineLimitAnalyzer` (:64, kind only, line-limit purpose); `OrderingDeclarationUtilities` (:631, picks an end token). `rg "SemicolonToken.IsKind\(SyntaxKind.SemicolonToken\)" src` finds no reader left that treats the token as "no body" | Two owners of the same three-condition check, Core and RH5404. Lead decision 2 accepted the narrow copy after the skeptic's architecture finding, and the identical expression proves parity. Not a finding |
| A token shares a type body's brace line | `rg "GetNextToken\(\)\|GetPreviousToken\(\)" src/Reihitsu.Analyzer/Rules/Layout` and a Core scan for line and brace helpers: only `RH5404...Analyzer.IsBraceSharingItsLine`. RH5402, RH5205, and RH5417 judge other constructs | Single owner |
| Trivia between `}` and the declaration's own `;` | `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon`, called by the provider | Single owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleOfBracesThatShareTheirLineWithTheBodyIsReported` / `...ShareNoLineWithTheBodyIsNotReported` | The exact diagnostic set on the RH5404-005 examples | A missing or extra diagnostic | `Verify(source)`, exact set | adequate |
| `VerifySpecificationExampleOfBracesOnDifferentLinesIsFixed`, `VerifyEveryKind...`, `VerifyFirstOrLastOfThreeMembers...` | Exact fix output, one fix per diagnostic, under LF and CRLF | A different text, or another line ending | `VerifyEachCodeFixWithEndOfLine` (exact compare, line-ending check per fix, plus `Verify` with Fix All) | adequate |
| `VerifySpecificationExampleOfAMultiLineTypeIsFormattedAsAWhole` | The whole type is formatted (answer 3A), under LF and CRLF | Members left unformatted | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed`, `VerifyNestedEmptyType...`, `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers`, `VerifyClassWhoseOpeningBraceShares...` | Two overlapping diagnostics: Fix All and the outer fix both give the exact output | A diagnostic left behind, or a conflict | `VerifyCodeFixOfTypeWithEndOfLine` (`Verify` plus an exact single fix at the named type) | adequate |
| `VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass` (changed) | The block's fix silences the block, and only `X` stays at (1,14) | The block still reported, or `X` lost | Exact `Verify` with an explicit span and message | adequate |
| `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` (changed) | `H` is fixed, and `I` gets no action | An action offered at `I` | `VerifyCodeFixOfTypeWithEndOfLine` plus `GetCodeFixActionsAsync` is empty | adequate |
| RH5404-004 no-fix tests (class and extension block; block, EOL, own-line, `/** */`, `#if`, `#pragma`) | Reported, and no action for any diagnostic | An action registered | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyCommentBehindTheSemicolonOfAClassIsFixed` (repaired) | The fix keeps the document's line ending | An LF result in a CRLF document | `VerifyCodeFixWithEndOfLine`; the namespace line gives the document a line break | adequate |
| `VerifyEmptyClassWithASemicolonBehindItsBracesIsFixedBelowCSharp12` | C# 11 output `class D⏎{⏎}` is not reported again | A diagnostic after the fix, or `class D;` | `Verify(source, fixed, langversion)`; LF only, on a one-line input with no line ending to keep | adequate |
| `VerifyFormatterFixesBracesThatShareTheirLineWithTheBody`, `VerifyFormatterFixesDeclarationsWithASemicolonBehindTheirBraces` | Formatter output is exact, unreported, idempotent, and stable per phase, under LF and CRLF | A diagnostic on the output, or a second pass that changes it | `VerifyFormatter(source, fixed)` | adequate |
| `VerifyFormatterOutputWithACommentBehindTheOpeningBraceIsNotReported` | Kept formatter output with a comment behind `{` is unreported | A diagnostic | `VerifyFormatter(source)` | adequate for the opening side; the closing-side cells are missing (#1) |

## Failure classes dismissed
- FC-001: the narrowed early return still covers every bodiless declaration. Its counterpart, the RH5404-004 provider guard, now covers every kind and is pinned per kind.
- FC-002: every qualifier of RH5404-005 is an explicit condition: "first token … starts", "last token … ends", "comment is trivia" (`GetNextToken`/`GetPreviousToken`), and "empty body".
- FC-004, FC-019, FC-020, FC-021: traced and run. Comments, `#if/#else` with disabled text, `#region`, a raw string, and an EOL comment inside reported multi-line bodies are all kept by the fix (`/tmp/au/in`). The `}`/`;` gap is pinned by the RH5404-004 tests.
- FC-005: the provider guard uses one "not whitespace or EOL" check, which covers comments, directives, and disabled text alike.
- FC-006: the C# 11 cell is tested. Every fix result compiles (apply-fix: 0 invalid-result).
- FC-007, FC-008: every fixture converged in 1 iteration, three nesting levels included. Fix All on overlapping pairs is tested.
- FC-009: the formatter lays out every reported shape I tried. Unsupported shapes, syntax errors, and hiding carriers withhold the fix through the existing guards.
- FC-010, FC-011, FC-012, FC-014: no formatter phase changed, and no new rule.
- FC-015, FC-016: see *Policy ownership*. No other analyzer reads a type's `SemicolonToken` as "no body".
- FC-018, FC-023, FC-025, FC-029, FC-036: no rename, identifier, expression body, or key/value layout is involved.
- FC-022: the raw-string fixture keeps its value. Content and closing quotes move together.
- FC-024: each partial part is judged on its own layout, and RH5404 does not use SHARED-DIAG-004.
- FC-026: the predicate compares line numbers and re-resolves no token.
- FC-027: nesting (opening side, closing side, both, three levels) and multi-line forms are covered.
- FC-028: the fix uses only the document-scoped entry point, which is unchanged.
- FC-030: the maintainer decided it (Q3 A), and the big `K` test pins it.
- FC-032: no production change after the implementer's and cleaner's runs. The repair touched one test only.
- FC-033, FC-034: CRLF rows use `ConvertEndOfLine`. The issues' own examples are tested: `class J { int _y; int _z;⏎}` and `class C { int _x; };` under LF and CRLF.
- FC-035: expected values come from spec examples and the formatter on `main`, not from patched code.
- FC-037: no text-only claim.
- FC-038 to FC-043: no shape is declared (Q4 A), and the precheck and its call sites are unchanged.
- FC-044: the guard reads syntax-tree facts only.

## Architecture findings
_None._ The skeptic's finding ("has a brace body" read from two tokens) is closed by lead decision 2. The copies now agree.

## Hints
- The diagnostic message and title "Element must not be on a single line", and the code-fix title "Split single-line element", now also show on multi-line declarations (`class K⏎{⏎    int _y; }`). The texts are unchanged. Q1 was asked as "RH5404 · Element must not be on a single line", so the answer covers reporting under this rule's texts. The lead may name it in the PR's review notes.
- The diff copies the three-condition brace-body check of `EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport` into RH5404. This is accepted by decision 2. If a third copy appears, extracting a Core helper would end the duplication.

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
