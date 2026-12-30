Role: auditor
Commit: 906f4738b416cd7d36207ce23f36b54e73c32e69
Verdict: pass, text cleanup

## Scope
Full audit of `523b28bce671c693ba4e07ba59cb2527f9a6574d..906f4738b416cd7d36207ce23f36b54e73c32e69`. The checkout was that head; `git ls-remote` gave the same `main`, which is merged. `cfcda45` (12-spec-checker.md only) landed during the audit. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix or hoped-for verdict.

Run: the formatter and the code fixes over temporary fixtures (LF and CRLF for the fixes), and the RH5517 cost test. Not run: the full suite, which is the validator's, and the focused analyzer and formatter tests, for which the cleaner's result is taken over. The fixtures were not compiled. The analyzer test diff was read in parts, so the adequacy verdicts on it rest on the test names, helpers, and the tests read.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/shared/attribute-targets.md`, SHARED-ATTR-032, paragraph "A comment that SHARED-FIX-017 counts withholds the fix …" | – (spec text) | – | PR-introduced | The paragraph lists the lines on which a comment withholds the fix: that of the list's `[`, of its `]`, and of the member's first list. It leaves out the line of the member's last token, which the same fix splits when another member stands behind it (SHARED-ATTR-026). SHARED-ATTR-026 does not name it either. Input: `int _a; [A]⏎int M() => 0; /* z */ int _q;`. RH5513 reports the list and offers no fix (LF and CRLF); without the comment it is fixed. The behavior is right: SHARED-FIX-017 asks for it, and, by reading, `main` withholds the fix on such a line too. On `main` the list was complete, because the paragraph covered only lists of the file. | Name the line of the member's last token where SHARED-ATTR-026 breaks behind it, or drop the list and point to SHARED-FIX-017 alone. |

Finding 1 is confined to spec text: the code, the diagnostics, and the rule metadata stay as they are.

Members of the class (lines the fix splits) checked: line of `[`, of `]`, of the member's first list — named; line of the member's last token — missing.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A list is reported for the code in front (`HasViolationInFrontOfList`) | Line of the previous token with text and line of `[`; first list of a member, accessor, or local function; not behind another list's `]` or a labeled statement's colon | Formatter: FMT-BREAK-027 and the line starts of members, statements, and enum members | Agree: no diagnostic left in the 16 fixtures formatted twice (RH5103 and the twelve rules; RH5501 and RH5503 on 14 of them), nor in a 17th, formatted once and checked for RH5103 and seven of the rules. One more fixture was refused by the formatter (comment inside a declaration), so its diagnostics stay and say nothing here | ok |
| The same, for RH5501 and RH5503 | Lists of the compilation unit behind a directive's `;` (`Target`, `EndsHeaderElement`) | `EnsureFileAttributeListsStartOnSeparateLines` | Same helper | ok |
| One-line auto-property and single-line interpolation | `IsAttributeListInScope`; `IsInsideSingleLineInterpolation` | `HasViolationBehindList` uses both | Same exemptions on both sides | ok |
| Which gap in front the fix breaks (`TryGetGapInFrontToBreak`) | The reported gap; for a later list, only the gap to a sibling member | The guard in `TryGetFixableAttributeList` calls the same method | Same span | ok |
| Skipped text | Trailing and leading trivia of exactly the gap broken in front | `HoldsOnlyWhitespace` for the gap behind the list | As SHARED-ATTR-008 and SHARED-ATTR-032 state | ok |
| Unknown column (`HasUnknownDeclarationColumn`) | First token of the declaration, any initializer or anonymous object around it | `GetDeclarationIndentation` reads that token's column under the same `HasAnchorScopeAncestor` | Agree | ok |
| Empty statement keeps its line | The statement itself only, in `LineBreakBlockRewriter` and `MemberLineStartRewriter` | `EnsureLabelsAndFirstStatementStartOnSeparateLines`; `BlankLineSpacingPolicy` | Agree; 16 inputs, two of them CRLF copies, formatted twice: second run changes nothing, CRLF output equals LF output | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| List behind code on its line | `TargetAttributePlacementAnalyzerBase.HasViolationInFrontOfList`; the fix asks it | one owner |
| Gap in front of a declaration's first list | `TryGetGapInFrontToBreak` for the attribute fixes; `BlankLineCodeFixUtilities.BreakGaps` for the fixes that lay out a member (another decision) | one owner per decision |
| Side of a comment at a line break | `CreateLineEndTrailingTrivia` and `CreateLineStartLeadingTrivia`, read by `BreakGap` and `BreakGaps` | one owner |
| Sibling member on the line | `BlankLineCodeFixUtilities.SharesLineWithSiblingMember` | one owner |
| Empty statement | The two line-break rewriters, one per list kind, as before; stated once in FMT-BREAK-006 | justified, parity checked |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample…IsReported` and `ListBehind…IsReported` of all twelve rules | The list is reported at its span | A missing or extra diagnostic | `Verify`, exact markup, LF and CRLF | adequate |
| `SpecExampleFix…`, `Fix…`, `FixAll…` | Exact fixed text, one fix at a time and with Fix All in one iteration | Any other text or a further iteration | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `…WithholdsTheFix`, `NoFixIn…` | Reported, no action registered | An action or a missing diagnostic | `VerifyNoCodeFixIsOffered` | adequate |
| `FormatterStartsAList…` (RH5505, RH5513, RH5517, RH5530) and the RH5103 test | Formatter output is exact and clean | A diagnostic left, or other text | `VerifyFormatter` | adequate |
| `CodeBehindEmptyStatementTests` | Exact output, stable second run | Code left behind `;` | `AssertRuleResult`; `AssertLineBreakIsKept` checks two lines and the second pass | adequate; the exact layout is pinned by the spec examples |
| `LineBreakPhaseSwitchSectionTests`, `LineBreakPhaseEmptyStatementTests` | The line starts of the phase alone | `break;` not on the next line | own assert on trimmed lines | adequate for one phase; columns are later phases' |
| `ManyAttributedFieldsAreAnalyzedInLinearTime` | Linear cost of the lookup in front | Quadratic lookup | `AssertNodeAnalysisGrowsLinearlyAsync` | adequate: in a clone with `token.GetPreviousToken()` it fails with ratio 42 against the limit 20; on the branch it passed three times |

The changed expected values are decided by the maintainer's answers in 00-lead.md, by an unchanged requirement (FMT-BLANK-001, FMT-BLANK-021, FMT-SWITCH-003), or are withheld fixes for a rare class. The twelve rule pages carry the text of answer 1A of the second batch.

## Failure classes dismissed
Traced or run without a defect: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-010, FC-012, FC-013, FC-014, FC-015, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-028, FC-030, FC-031, FC-032, FC-033, FC-034, FC-037, FC-046. For these, the matrices *Trivia in a gap*, *Parents of the handled node*, *Documentation-comment ownership*, *Picking the last element*, and *Cost* were walked.

- FC-006, FC-024, FC-025 — the fix and the formatter change only trivia; no result of the fix runs was invalid.
- FC-009 — each offered fix breaks a line, so it changes the document.
- FC-011 — no loop added.
- FC-018, FC-036 — no rename.
- FC-023, FC-029, FC-045 — no identifier, key/value layout, or type is read.
- FC-035 — the expected values equal the spec examples.
- FC-038 to FC-043 — no unsupported shape declared or guarded; FC-040 is retired.
- FC-044 — the unknown column inside an initializer is refused, not modeled.
- Matrices not reached: *Both sides of a removed token*, *Tokens that touch*, *Converted type*, *Anchor token*, *Ordering fix*, *Tab width* (no token removed or built, no type or column rule changed).

## Architecture findings
_None._ Decision 5 is carried out: the gap in front of the list and the gap behind the member each have one place in the code and one requirement.

## Hints
- `MemberLineStartRewriter.EnsureElementsStartOnSeparateLines`: every `isMoved` caller now reads only `elements[index]`, so the array and the index could be one element parameter.
- Skipped text in the gap behind the member (`[A] int M() => 0; ) int _y;`) does not withhold the fix, unlike the gap in front (SHARED-ATTR-032). Read, not run. The text is kept, as on `main`, and SHARED-ATTR-026 does not speak of it.
- The reflowed XML summaries in `LineBreakBlockRewriter.EnsureStatementsStartOnSeparateLines` and the remark of `MemberLineStartRewriter.EnsureMembersStartOnSeparateLines` hold one very long and one very short line; the content is right.

## Follow-up candidates
_None._
