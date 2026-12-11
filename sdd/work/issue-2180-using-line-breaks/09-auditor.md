Role: auditor
Commit: 2e322a10d86770a166d8e1ab4bb2c6fbf5a46efb
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

## Scope

- Head: `2e322a1` on `claude/hopeful-mayer-z9a2rh`; the checkout is that SHA, and the working tree is clean.
- Base: `origin/main` at `268afcfff042a68f619c226a8e05464e40d7a881`. It matches the prompt and is an ancestor of HEAD.
- Type: full audit, the run's first.
- The diff matches the handovers:
  - production: `MemberLineStartRewriter.cs`, plus a summary-only edit in `LineBreakPhase.cs`;
  - specs: `line-breaks.md` (FMT-BREAK-064 and the scope paragraph), `using-directives.md` (FMT-USING-003), and `requirement-ids.txt`;
  - the change doc `sdd/changes/2026-12/header-element-line-starts.md` and the `LineBreakPhase` row in `sdd/formatter-architecture.md`;
  - tests: `HeaderElementLineStartTests` (new), two `ReihitsuFormatterUsingDirectivesTests` methods, and one RH7203 test.
- `scripts/lane-check.sh behavior-change` confirmed the lane.

Evidence beyond reading the code: I wrote 15 fixtures and a CRLF copy of each (`/tmp/aud2180/in`, originals in `/tmp/aud2180/orig`) and ran `scripts/format.sh` twice. Pass 1 formatted 28 of 28 files and pass 2 formatted 0 of 28. Every CRLF output equals its LF output once `\r` is removed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/HeaderElementLineStartTests.cs`, `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` | FC-017, FC-004 | – | PR-introduced | This is the only test of the `/** */` cell (FC-040, skeptic's t03). It asserts only three things: the line that holds `using System;` is exactly that text, the list comes on a later line, and a second pass is stable. Nothing asserts that `/** c */` is still in the output. None of the helpers it uses (`FormatWithPipeline`, `AssertSecondPassIsStable`, `FormatterPass`, `PhaseStabilityCheck`) checks that comments are kept. So output with the doc comment dropped, such as `using System;` ⏎ `[assembly: CLSCompliant(true)]`, passes the test. Today's real output, `using System;` ⏎ ⏎ `/** c */[assembly: CLSCompliant(true)]` (fixture d11), keeps the comment, but the test cannot tell. | Keep the open placement, and also assert under both line endings that `/** c */` occurs exactly once and stands in front of the attribute list, either on its line or on the line directly above. |
| 2 | low | `sdd/specs/formatter/using-directives.md` FMT-USING-003, the paragraph "This requirement decides only the gap between two using directives…"; `sdd/specs/formatter/line-breaks.md` FMT-BREAK-064, the paragraph "This requirement belongs to this phase…" | FC-031 (spec text) | – | same requirement | Both paragraphs say the FMT-PIPE-030 output keeps "such a gap" as written, and both cite FMT-USING-007 for it. But "such a gap" includes the block's leading edge: the first directive behind an extern alias or behind a file-scoped namespace head. FMT-USING-007 decides only the block's ending. The leading-edge gap is kept because FMT-PIPE-030 runs only the using phase on the block and changes nothing outside it, and because FMT-USING-009 and FMT-USING-012 keep the first directive's leading trivia at the top. The behavior holds: `UsingDirectiveSharingTheExternAliasesLineStaysThere` pins `extern alias X;using System;`. Only the citation is wrong for that half. | Cite FMT-USING-007 for the gap behind the block, and FMT-PIPE-030 for the gap in front of it, or cite both. |

#2 alone would be `pass, text cleanup`, because it touches only spec text and cannot reach compiled behavior. #1 changes a test assertion, so the verdict is `findings`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which header gap the line-break phase splits (`FollowsHeaderSemicolon`) | The previous token's kind (`;`) and its parent's kind (`ExternAliasDirectiveSyntax`, `FileScopedNamespaceDeclarationSyntax`, `UsingDirectiveSyntax` unless the element is a using) | `UsingDirectiveOrderingPhase` / `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` (using → using, FMT-USING-003); `AttributeTargetFormattingRewriter` (`]` → next token, FMT-BREAK-027); `BracePlacer` (`{` → first element, FMT-BREAK-002); the member loop (any token → member, FMT-BREAK-007) | The spans are disjoint. Together they cover every gap in front of a header element in all three scopes: compilation unit, block namespace, and file-scoped namespace. A `;` of a directive from another scope cannot be the previous token, because a file-scoped namespace head or `{` always stands between. I traced this and checked it with d05, d08, d12, d14. | holds |
| Whether the gap already holds a line break (`TokenGapUtilities.HasLineBreakBetween` in `EnsureElementsStartOnSeparateLines`) | The previous token's trailing trivia and the element's first-token leading trivia, including a line break inside a multi-line comment | `TokenGapNormalizer.PlaceTokenOnOwnLine`: the doc-comment branch, then the same `HasLineBreakBetween`; the old member loop (same check) | These agree. A gap that crosses a multi-line `/* */` is left as written, as it is for members (d02: `b */[assembly: …]` stays on the comment's last line and does not share a line with the `;`). A `/** */` on the `;` line is moved off by `DocumentationCommentFormattingPhase` before this phase runs (d01, d11), so the outer guard skips it. | holds |
| Empty-global-statement exclusion after the refactor to `EnsureElementsStartOnSeparateLines` | `elements[index]` and `elements[index - 1]`, by kind only | The base's member loop | It is the same predicate. Reading `elements[index - 1]` after an earlier replacement is safe because the replacement keeps the node kind. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Line start of a header element that shares a line with the token in front of it | `rg -n "\.Externs\|\.WithExterns\|CompilationUnit\|AssemblyKeyword\|UsingDirective\|ExternAlias" src/Reihitsu.Formatter/Pipeline` finds only `MemberLineStartRewriter` (new) deciding a header gap. `LineBreakAssignmentRewriter.VisitUsingDirective` touches only the alias `=` inside a directive. `ContinuationLineContributor.IsScopePart` decides indentation, not line starts. The using phase owns only using → using. | one owner per gap |
| The gap-placement primitive | `rg -n "NormalizeGapBeforeToken\("` finds `BracePlacer`, `LineBreakBlockRewriter`, `LineBreakInitializerRewriter`, `MemberLineStartRewriter`. The new code reuses the member path; there is no private copy. | single owner |
| Which code fixes reach the gap (FC-030) | `rg -ln "NamespaceDeclarationSyntax\|CompilationUnitSyntax" src/Reihitsu.Analyzer.CodeFixes \| xargs rg -ln "ReihitsuFormatter\|FormatNodeInDocument\|FormatMemberOnLinesOfItsOwn\|FormatAroundParts"` finds nothing. RH5404 formats only `BaseTypeDeclarationSyntax`. The RH7201–RH7207 fixes go through `OrganizeUsingDirectivesInDocumentAsync` (using phase only). | no code fix output changes |
| Analyzer counterparts (FC-013) | RH5114 (using → using only), RH5501 and RH5503 (token behind the list). None reports the formatter's new output or its old output. | P11; not a conflict. The skeptic's follow-ups 2 and 3 already carry the rules' own gaps. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HeaderElementLineStartTests`: the 15 methods with an expected output (the six spec examples, three/two-identical reorder, the 9-row DataRow, `]` cause, multi-line list, top-level statements, file-scoped namespace and block/nested namespace, `/* */` behind using and behind extern) | Exact output after one pass | Any differing character, LF or CRLF; a second pass that changes it; a phase run alone that changes it | `AssertRuleResult` | adequate |
| `HeaderElementLineStartTests`: unchanged-input methods (each element on its own line, `//` end-of-line comment, comment line, `#pragma`, `#if DEBUG` and `#if false`) | Already-formatted input is a fixed point | Any change | `AssertRuleResult(input)` | adequate |
| `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` | The directive's line ends behind `;`, the list follows, the output is stable, and nothing is lost | A dropped `/** c */` is not observed | `FormatWithPipeline` + `AssertSecondPassIsStable` | weaker than the guarantee — #1 |
| `ReihitsuFormatterUsingDirectivesTests.AttributeListSharingTheLastDirectivesLineStaysBehindTheBlock` and `UsingDirectiveSharingTheExternAliasesLineStaysThere` | Exact output of the using entry point; the gaps at the block's edges are kept | Any differing character, LF or CRLF | `AssertOrganizes` | adequate |
| `RH7203…CodeFixKeepsAttributeListBehindTheBlocksEnding` | Exact fix output; the fix leaves no RH7203 diagnostic | Different fix output, or the diagnostic remains | `Verify` | adequate. The fix's Fix All path is covered by the class's existing `GetFixAllScenario`. |

## Visible output is decided (check 10)

Every new expected value is decided by one of these:

- **Maintainer answer 1 (option A) and the neighbours shown with it**, as recorded in `00-lead.md` and in the change doc's `Decisions`. This covers every split row: extern alias, using, `assembly:`/`module:` list, global/alias/static using, top-level statements, and every scope. It also covers both comment rows and the code-fix rows (RH7201–RH7207 fix output unchanged).
- **An unchanged requirement** for the parts the split does not touch. The multi-line list joined onto one line already happens on `main` (skeptic n1). `;/* c */` with no space is existing spacing.
- **No changed expected value at all** for the unchanged-input rows.

The `/** */` row deliberately leaves its placement open. No rule page changed.

## Failure classes dismissed
- **FC-001, FC-002, FC-003:** see *Guard scope*. The qualifiers in FMT-BREAK-064 are all explicit conditions:
  - "the `;` of an extern alias, a using, or a file-scoped namespace head" is the parent switch;
  - "already starts its line" is `HasLineBreakBetween`;
  - "using behind using is FMT-USING-003's" is the `element is not UsingDirectiveSyntax` arm.

  Both sides of each boundary are tested or pinned: split versus already-on-own-line rows; `/* */` on the line versus on its own line.
- **FC-005, FC-020:** a directive must start its line, so a directive in the gap always means the gap holds a line break. The `#pragma`, `#if DEBUG`, `#if false`, and `#region` cases (d07, d15) are unchanged or decided by existing requirements.
- **FC-006, FC-022–FC-025, FC-029, FC-036, FC-045:** the change inserts only one line break into a header gap. It rewrites no expression, literal, name, member, or type.
- **FC-007–FC-009, FC-018, FC-043:** no code fix changed. `OrganizeUsingDirectivesInDocumentAsync` does not run the line-break phase.
- **FC-010, FC-011, FC-012:** `AssertRuleResult` covers the second pass and phase-alone stability under LF and CRLF. My fixture run was stable on pass 2. The rewriter has no loop-until-stable. The using phase runs before the split and the blank-line phase after it, and neither undoes it (d06, d14, d15).
- **FC-013, FC-014:** see *Policy ownership*. Formatter output is analyzer-clean before and after the change.
- **FC-015, FC-016:** one owner per gap. The skeptic's full class matrix (g01–g26, n1–n5) is covered by tests or by existing pinned tests.
- **FC-019, FC-021:**
  - `/* */` on the line is tested behind a using and behind an extern alias. I also traced it behind a file-scoped namespace head (d04), two comments (d03), and a comment behind an extern alias in a file-scoped namespace (d13); all hold.
  - An end-of-line `//` and a comment line are tested.
  - A multi-line `/* */` crossing the gap (d02) is left as written, like the member path.
- **FC-026:** two identical directives in front of the list are tested.
- **FC-027:** compilation unit, block namespace, nested namespace, file-scoped namespace, top-level statements, and a multi-line list are all tested.
- **FC-028, FC-041:** no code fix formats a namespace or a compilation unit through a node-level entry point (rg above), so no caller reaches the node-level cells (`sdd/policy.md`, *Supported inputs*).
- **FC-030:** the RH72xx output is unchanged and pinned by the RFU and RH7203 tests.
- **FC-031:** the class summary, the generic method's remarks, the member method's remarks, and the `LineBreakPhase` summary all describe the new code. The spec-text citation is #2.
- **FC-032:** not relevant; no project result is reused across a compiled change, and the validator runs after this audit.
- **FC-033, FC-034:** the tests use the reported shape g06 itself, the issue's one-line header, and CRLF via the helper.
- **FC-035:** the test implementer's expected values were written before the implementation and checked against today's fixed point.
- **FC-037:** the cleaner's comment-only commit was proven with `verify-text-only.sh`.
- **FC-038–FC-042:** no shape is declared, and the split moves no comment into a span that FMT-UNSUP covers (the comment stays behind the `;`).
- **FC-040:** the only caller that reaches the gap is whole-document formatting through the CLI (`CSharpParseOptions.Default`, documentation mode Parse). Documentation mode None is not reached.
- **FC-044:** the guard reads syntax kinds only and models nothing.
- **FC-046:** formatter path, not analyzer path. One `GetPreviousToken` per element, so the cost is linear.
- **Matrix *Documentation-comment ownership*:** a file attribute list, a using, and an extern alias are not documentable. A `/** */` in front of them documents nothing before or after the change (d01, d11).
- **Matrix *Picking the last element*:** the three-directive reorder and the two-identical-directives cases are tested.
- **Matrices for tab width, anchor tokens, converted types, ordering-move directives, and elastic trivia:** they do not apply, because no column, type, ordering fix, or `SyntaxFactory`-built node is involved.

## Architecture findings
_None._

## Hints
- `MemberLineStartRewriter` now also decides header-element line starts, which are not members. The class summary and the architecture row say so, so this is only a naming observation, not a finding.
- The `LineBreakPhase` class summary says "using directives … each starting on their own line" without noting that the using-to-using gap belongs to the using phase. The architecture row states that boundary precisely.
- On the *Trivia in a gap* axis, the comment cells are tested on the using `;` and extern alias `;` gaps only. The file-scoped-namespace-head `;` gap has no comment test. It goes through the same code path and holds (d04, d13), so I am not reporting it as a missing test.

## Follow-up candidates
_None_ beyond the three in `00-lead.md`.
