Role: auditor
Commit: 6388908aa4cef013cf56e7ddf2665bbc02e3f2cf
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 09, the change doc `sdd/changes/2026-12/rh5113-fix-guards.md`, `sdd/specs/analyzer/RH5113.md`, SHARED-ATTR-025, SHARED-FIX-010/011, SHARED-JOIN-001, and the diff.

## Scope

- Head `6388908aa4cef013cf56e7ddf2665bbc02e3f2cf`; the checkout is that commit.
- Base `origin/main` = `962b68507a97ccf02a999346765886985fb5e46e`, as in the prompt; it is an ancestor of the head, so it is merged.
- Full audit. The diff is what the handovers describe:
  - three production files: the RH5113 code fix, `SyntaxNodeUtilities`, and `TargetAttributeListShapeCodeFixProviderBase`;
  - three test files;
  - the RH5113 spec, the ledger, and the change doc;
  - `sdd/work/`.
- `scripts/lane-check.sh behavior-change`: confirmed.

Evidence beyond reading the code comes from a file-based app in `/tmp/audit-rh5113/app/run.cs`, outside the repository. It does the following:
- runs the real RH5113 analyzer on every fixture;
- calls the provider's real `RegisterCodeFixesAsync`, including the base class's guards;
- applies the registered action;
- compares the lexed token stream and non-whitespace trivia of the input and the output;
- evaluates `SyntaxNodeUtilities.InteriorContainsSyntaxError` against two oracles: the tree's errors located in the declaration's span, and the declaration's own errors outside its outer trivia.

I ran 88 fixtures (`/tmp/audit-rh5113/fx*`), each under LF and CRLF:
- 38 had a reported semicolon whose declaration holds a syntax error. The predicate withheld the fix for every one of them, including node-level errors on the first-token spine (CS8124 tuple type, CS0650 C-style array).
- Wherever the fix was offered in a broken file, the token stream and trivia were kept. That covers a skipped token in front of the first token, a skipped token behind the `;`, a broken sibling on the `;`'s line, a broken sibling in front on the first token's line, and `int _a, int _b`.
- The predicate never disagreed with the ownership oracle. The span oracle differed only where a sibling's missing `;` is located at the declaration's first token (`int _x int _a`, `int _a, int _b`). There the error belongs to the sibling, and the edit was safe.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Analyzer.Test/Formatting/RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs` (the RH5113-006 tests) | FC-003, FC-001 | – | same requirement | RH5113-006 checks the span from the declaration's first token through its `;` and leaves out the trivia in front and behind. The rule's tests pin one edge of that span from both sides: a conflict marker or malformed doc comment above the declaration gets the fix offered, and a conflict marker in the gap gets it withheld. They pin neither of the other edges. **(a) Far end inside the span:** every withheld test puts the error at or next to the gap (`"abc`, `'a`, `$"abc`, `"""abc`, `$"""abc`, `M(1` / `]`, `)`, `=`, conflict marker in the gap). A guard that only checks errors from the token in front of the gap through the `;` passes every RH5113 test. Yet it offers the fix for `[A int _a` ⏎ `;` (CS1003, missing `]`) or `(int) _a` ⏎ `;` (CS8124), which RH5113-006 withholds. HEAD withholds both, measured LF and CRLF. **(b) Trailing trivia of the `;`:** no RH5113 test has an error there. The `; void M(` test has a sibling member behind the `;`, not trivia. If RH5113 called the predicate on the declaration with only its leading trivia stripped, the whole RH5113 class would still pass, but the fix would be withheld for `int _a` ⏎ `; )`. RH5113-006 offers the fix there, and HEAD offers it with output `int _a; )`. The Core test `InteriorContainsSyntaxErrorIgnoresErrorInTrailingTrivia` pins (b) only for the shared predicate on an attribute list, not for RH5113's use of it. Members that hold: the leading-trivia edge, on both sides. | Add two RH5113-006 tests under LF and CRLF. (1) Withheld: an error at the declaration's start, far from the gap, such as `[A int _a` ⏎ `;` or `(int) _a` ⏎ `;`, with the existing `VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError`. (2) Offered: a skipped token behind the `;`, `int _a` ⏎ `; )` giving `int _a; )`, with `VerifyCodeFixInAFileWithASyntaxError`. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5113 fix withheld in a broken file (RH5113-006), `CanApplyCodeFix` → `InteriorContainsSyntaxError(declarationNode)` | The declaration from its first token through its `;`, interior trivia included, outer leading and trailing trivia excluded; errors only | The edit `TextSpan.FromBounds(prev.Span.End, ;.SpanStart)` lies wholly inside the inspected span. `BreakGaps` (shared-line separation, SHARED-FIX-007) also edits outside the span: the trailing trivia of the token in front of the first token, the first token's leading whitespace, the `;`'s trailing whitespace, and the next token's leading whitespace. It replaces only whitespace and keeps every non-whitespace trivia, which I measured with a skipped `)` in front of the first token (`int _x; ) int _a`), behind the `;` (`; )`), a broken sibling in front (`int _x int _a`, `int _a, int _b`), and a broken sibling behind (`; void M(`). A mid-line `#` cannot reach a sibling: the lexer swallows the rest of its line (measured, `; #region int _b;` gives `int _a; #region int _b;`, nothing split). | Agree: no edit reaches code outside the inspected span other than whitespace | holds |
| Attribute split fix withheld (SHARED-ATTR-025) | `[` through `]`, outer trivia excluded; now errors only (was every diagnostic) | The split edits only inside the list. The one new member is a list holding only a parser warning (CS8848), now offered as SHARED-ATTR-017 demands (lead decision 7, tested by 07). A warning from a comment or directive is still withheld first by SHARED-ATTR-019 (`InteriorContainsCommentOrDirective`). | Agree | holds |
| RH5113 report (analyzer) vs. the fix's gap check | Analyzer: `WouldJoinAcrossUnjoinableTrivia(prev, ;)`. Fix: `GapContainsComment(prev, ;)` | The fix's check is a subset of the analyzer's, so it cannot fire for a reported diagnostic. Unchanged, kept by lead decision 4. | Agree | holds (dead branch, pre-existing; see Hints) |
| Base `MayOfferFixesAsync` | Hiding carrier (SHARED-FIX-012); tree-wide syntax error only when `FormatsThroughFormatter` | RH5113 no longer overrides `FormatsThroughFormatter`. Its `formatAsync` is `MoveSemicolonAsync`, which calls no formatter entry point, so SHARED-FIX-011 does not apply. The hiding-carrier check ran before the override on `main` too, so it is unchanged. | Agree | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A node holds a syntax error between its first and its last token (`rg -n "ContainsDiagnostics\|HoldsSyntaxError\|InteriorContainsSyntaxError" src`) | `SyntaxNodeUtilities.InteriorContainsSyntaxError` (`src/Reihitsu.Core/SyntaxNodeUtilities.cs:134`). Callers: `RH5113…CodeFixProvider.CanApplyCodeFix` and `TargetAttributeListShapeCodeFixProviderBase.TryGetFixableAttributeList`. The private `HoldsSyntaxError` is deleted. | One owner |
| Tree-wide syntax error (`rg -n "DiagnosticSeverity\.Error" src`) | `ReihitsuFormatterHelpers.HasSyntaxErrors` (cached in `ReihitsuCodeFixProviderBase`), `SyntaxTreeErrorVerdictCache` (analyzer), tooling `FixtureRunner` / `TriviaFreeMeasurement` / `TriviaFreeMinifier` | A different policy (SHARED-FIX-011, SHARED-JOIN-002); unchanged |
| Errors in a gap or in a rewrite result | `RH5114…CodeFixProvider:101` (gap), `CasingRenameSafetyUtilities:775` (rename result), `StringInterpolationUtilities:99` (replacement node) | Different decisions; unchanged |
| Text-only fix withheld "as a decision" | `rg "override bool FormatsThroughFormatter"`: 32 overrides. None outside RH5113 carried a remark withholding a text-only fix as a decision, and no fix that says it formats nothing calls `FindUnsupportedSyntax`. | No sibling copy left |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration`, `…ForACombinedFieldWithADirectiveBetweenItsDeclarators`, `…ForAPropertyWithACommentBehindTheEqualsOfItsInitializer` | RH5113-005: offered, only the `;` joined | No fix offered, or any other byte changed | `VerifyCodeFixWithEndOfLine`: exact text, LF and CRLF, re-analysis of the fixed state | adequate |
| `FixIsOfferedForADeclarationWithADocumentationStyleCommentInsideItsVariableDeclaration` | RH5113-005 in all three documentation modes (FC-040) | Withheld or different text in one mode | `VerifyCodeFixInDocumentationMode` (verifier plus raw apply in that mode, exact) | adequate |
| `SpecExampleFixIsOfferedInAFileWithASyntaxErrorOutsideTheDeclaration`, `…BelowAMergeConflictMarker`, `FixIsOfferedForEveryDeclarationKindInAFileWithASyntaxErrorOutsideIt`, `FixIsOfferedForADeclarationWhoseSemicolonSharesItsLineWithABrokenMember` | RH5113-006, offered side | Withheld, or the broken code changed | `VerifyCodeFixInAFileWithASyntaxError`: asserts a parse error, verifier with compiler diagnostics off, then raw apply N times, exact | adequate |
| `SpecExampleNoFixIsOfferedFor…` (unterminated literal rows, `M(1`/`]`, `)`, `=`), `NoFixIsOfferedForAPropertyWhose…`, `NoFixIsOfferedForADeclarationWhoseGapHoldsAMergeConflictMarker` | RH5113-006, withheld side | An action is registered | `VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError`: asserts an error in the declaration span, then `VerifyNoCodeFixIsOffered` (no action registered for any diagnostic, not merely "no change", so FC-009 is covered) | adequate per case. As a set, the far end of the span is not pinned: finding #1 (a) |
| `FixAllInAFileWithASyntaxErrorFixesOnlyTheDeclarationsWithoutOne` | Fix All in a broken file fixes only the safe declaration, in one iteration | The withheld `;` changed, more than one iteration, or the withheld diagnostic gone | Verifier with the fixed-state markup kept (the withheld diagnostic must still be reported), 1 incremental and 1 Fix All iteration, then a raw single fix and `TryApplyCodeFixAsync` returning null | adequate |
| `FixIsOfferedBelowAMalformedDocumentationCommentInAFile{With,Without}ASyntaxError`, `FixIsOfferedForADeclarationThatHoldsAWarningInAFileWithASyntaxError` | Only errors count; the leading trivia is excluded | Withheld because of a warning | `VerifyCodeFixInDocumentationMode`, which asserts where the warning lies and that the declaration holds no error | adequate. The trailing edge is missing: finding #1 (b) |
| `FixIsOfferedForTheDeclarationWithoutTheComment` | RH5113-003 (tag moved off the retired ID) | — | unchanged assertion | adequate |
| `RH5514…SplitFixIsOfferedForAListThatHoldsAParserWarningButNoSyntaxError` | SHARED-ATTR-025: a warning does not withhold | No fix offered | Asserts CS8848 is on the list and no error is, then the verifier and a raw apply, exact | adequate |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxError*` (7) | Predicate: missing, skipped, and nested errors are reported; errors in the leading and trailing trivia and warnings are ignored | A wrong boolean | Direct call; each fixture asserts its own premise (missing token, trivia kind, severity) | adequate |

## Failure classes dismissed
- FC-002: the qualifiers "from its first token through its semicolon", "trivia … not part", and "only … error" are each explicit conditions of the predicate (`WithoutLeadingTrivia`, `WithoutTrailingTrivia`, `Severity == Error`).
- FC-004, FC-005, FC-019, FC-020, FC-021 (*Trivia in a gap*, *Both sides of a removed token*):
  - The fix removes no token.
  - A gap holding a comment, a directive, or disabled text is not reported (SHARED-JOIN-001). That is unchanged and pinned by the existing `VerifyNoDiagnosticWhen…SitsInSemicolonGap` tests.
  - In a broken file, every non-whitespace trivia in or around the edited gaps was kept (Guard scope, row 1).
- FC-006, FC-022: unterminated literals in front of the gap are withheld (tested). Terminated literals end before the gap. The rewrite builds no node.
- FC-007, FC-008, FC-011: Fix All in a broken file is tested in one iteration, with the withheld diagnostic still reported, and it terminates.
- FC-009: the withheld tests assert that no action is registered.
- FC-010, FC-012, FC-013, FC-014, FC-028, FC-030: no formatter code or formatter output changes; the fix formats nothing.
- FC-015, FC-016: one owner (Policy ownership). The sibling text-only fixes were checked, and none withholds as a decision.
- FC-018, FC-036: no rename.
- FC-023, FC-024, FC-025, FC-026, FC-029: the edit is positional on the declaration's own `;`, independent of identifiers, partial types, expression bodies, and repeated tokens. Member kinds are dispatched as before, and all four kinds are tested offered in a broken file.
- FC-027 (*Parents of the handled node*): the handled nodes are member declarations under a type or a namespace. The dispatch is unchanged, and the field, property, event field, and delegate kinds are covered.
- FC-038 to FC-043: the run declares no shape and deletes the `FindUnsupportedSyntax` call. No guard serving a declared shape remains in RH5113 (FC-042), and no `FindUnsupportedSyntax` node mismatch is possible (FC-043).
- FC-040: covered by the three documentation-mode tests.
- FC-044: the guard reads the parser's own diagnostics, not a model.
- FC-045: no type reading.
- FC-046: one `ContainsDiagnostics` short-circuit, plus one spine rebuild and a diagnostics walk of one declaration per registration. That is linear and only paid in a broken declaration.
- FC-031: the summaries of `CanApplyCodeFix`, `MoveSemicolonAsync`, and `InteriorContainsSyntaxError` and the attribute guard's inline comment describe the new code. The removed override's remarks and the removed registration comment are gone. No stale reference to RH5113-004 remains in `src` or `tests`.
- FC-032: no project result is reused across the compiled change; the validator runs after this audit.
- FC-033, FC-034, FC-035: the tests use the spec's own shapes, run under LF and CRLF, and compare exactly. My measurements on HEAD reproduce every spec output.
- FC-037: no text-only claim is made.
- FC-001, FC-003 on production: hold (Guard scope). Only test coverage is affected (#1).

## Architecture findings
_None._ The run removes a second owner (the private `HoldsSyntaxError`) instead of adding one.

## Hints
- RH5113-006's `Why:` says the trivia in front of the first token is left out "because the edit never reaches it". The shared-line separation (`BreakGaps`, SHARED-FIX-007) does rewrite the whitespace in front of that trivia, though never the trivia itself. This was measured with a skipped `)` in front of the first token on a shared line: it was kept, with only the whitespace changed. The claim holds for the semicolon edit, which is what the sentence is about. No behavior is affected.
- `GapContainsComment` in `CanApplyCodeFix` cannot fire for a reported diagnostic. This is pre-existing and was kept by lead decision 4.

## Follow-up candidates
_None._
