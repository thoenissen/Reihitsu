Role: auditor
Commit: 33efca2e869fe7ecf4bbad53d8486dd906516975
Verdict: findings

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

Full audit. Head `33efca2e869fe7ecf4bbad53d8486dd906516975` (checked out, clean tree). Base `origin/main` = `f487f27d9a2684c3c4de9d737c994c40810cfc2e`, the SHA in the prompt; it is an ancestor of head. The diff matches the handovers: 3 production files (`AttributeTargetUtilities.cs`, `AttributeListShapeUtilities.cs`, `TargetAttributeListShapeCodeFixProviderBase.cs`), 4 test files, the SHARED-ATTR-017 clarification, and `sdd/work/`. `scripts/lane-check.sh bug-fix --base f487f27 --head 33efca2`: `confirmed — claimed bug-fix, diff needs bug-fix`. No test was removed (method names compared between base and head for all 4 test files).

How I checked: static tracing of the new construction against the deleted `CreateSplitAttributeList` and the deleted text replacement, plus probe tests in throw-away worktrees of head and base (removed afterwards; nothing written to the repository but this handover). The probes were:
- Fix All in one iteration for `[First, Second][Third, Fourth]` (two lists with nothing between them), and for three lists plus a lambda list in one document, LF and CRLF.
- `TryApplyCodeFixAsync` on lists that hold a syntax error, run on head and on base.
- `scripts/compile-fixture.sh` on the inputs and on the outputs of those runs.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Core/AttributeTargetUtilities.cs` `CreateSplitAttributeLists` (the last list keeps the original `]`, and with `keepsTriviaAroundTheAttributes: false` the last attribute loses its trailing trivia); `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` `TryGetFixableAttributeList` / `ApplySplitCodeFixAsync` (no guard for a missing token) | FC-006 (matrix *Tokens that touch once elastic trivia is removed*: one token built, one from the source), FC-001 | – | PR-introduced | The split fix is offered for a reported list whose `]` is missing; RH5514 reports the list and SHARED-FIX-011 keeps a fix that does not use the formatter on offer in a file with a syntax error. The new construction reuses the missing, zero-width `]` and drops the space behind the last attribute, so that attribute touches the next token. For `    [A, B void M()` (RH5514, method; `A` and `B` are attribute classes), head writes `    [A]` ⏎ `    [Bvoid M()`: `B` and `void` merge into one identifier. The input has 1 error (CS1003 `]` expected). The head output has 4: CS1003 ×3 and CS1022, because the method is swallowed into the attribute. Base wrote `[A]` ⏎ `[B]void M()`, which compiles. This breaks SHARED-FIX-003 (a compile error the code did not have, and the code's meaning changes). **Members of the class** (axes: missing token × what follows it on its line × specifier). **Fail, PR-introduced:** `]` missing with a word on the same line behind an identifier-ending attribute, both without a specifier (`[Bvoid`) and with one (`[method: A, B void M()` → `[method: Bvoid M()`, 4 errors). The same path serves every split-mode rule (RH5502 … RH5531), for example RH5506 with `[A, B class D`. **Changed on head without a new error:** `]` missing with a word behind `)` (`[A, B(1) void M()` → `[B(1)void M()`; base wrote `[B(1)]void`). **Fail the same way on base and head (pre-existing):** `]` missing with a line break behind it; the fix joins the line (base `[B]    void M()`, head `[B    void M()`), against SHARED-ATTR-017 "change nothing else". Also a missing attribute name in `[A,, B]`, which writes an empty `[]` list on both. **Hold:** `[A, B, ]` gives `[A]` ⏎ `[B]` on both; `[A, B // c` ⏎ `void M()` gets no fix (interior comment); a lambda list with a missing `]` is not reported. The formatter path cannot reach the class: FMT-PIPE-005 refuses a tree with a syntax error. | Refuse the class by its cause. Withhold the split fix when the reported list holds a syntax error, using a cheap check in `TryGetFixableAttributeList` such as `attributeList.ContainsDiagnostics` or a missing token in the list. A diagnostic without a fix is a supported end state (`sdd/policy.md`, *Code-fix coverage*), and this one check also covers the pre-existing members (the line join and `[]`). Add a reproduction test: `[A, B void M()` gets no fix offered, LF and CRLF. Record the withheld case in SHARED-ATTR next to SHARED-ATTR-019/023. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Code fix: which trivia inside the reported list no created list keeps (`keepsTriviaAroundTheAttributes: false`) | `[` trailing trivia; every attribute's leading and trailing trivia; the target's leading trivia; the last `]`'s leading trivia | `TryGetFixableAttributeList`: `InteriorContainsCommentOrDirective` (SHARED-ATTR-019) and `HoldsLineBreakTheSplitCannotWrite` (SHARED-ATTR-023) | Comments and directives: they agree (every gap is covered by the new withholding rows). A line break in front of a specifier's attribute or the target is withheld, so the old `ToFullString()` target and the new trimmed target write the same text. Missing tokens: they disagree. The construction assumes the original `]` is present, and no guard checks for it | Finding #1 |
| Formatter: the same decision with `keepsTriviaAroundTheAttributes: true` and an empty separator | Same spans | The deleted `CreateSplitAttributeList`; `CanSplit` unchanged | Traced line by line: leading trivia is dropped if `index > 0 \|\| target == null`; trailing trivia is dropped if `index < lastIndex`; the first `[` keeps its leading trivia; the last `]` is kept whole; created brackets carry no trivia (an empty separator gives an empty `Take`/`Skip`). Same construction, byte for byte | holds |
| Where the separator goes (first line break and earlier behind each created `]`, the rest in front of each created `[`) | The `separator` argument | Old text replacement: `eol + lineIndentation` between `]` and `[` | Same text. The trivia placement matches what parsing gives, so the fixed tree and a reparse of its text agree | holds |
| Which lists split | Unchanged in both callers (decision 2) | — | — | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a list created by a split holds | `rg -n "SingletonSeparatedList\(\|SyntaxFactory\.AttributeList\(" src` and `rg -n "CreateSplitAttributeLists\|BuildSplitAttributeLists\|CreateSplitAttributeList\b" src sdd`: one construction, `AttributeTargetUtilities.CreateSplitAttributeLists` (Core). Callers: `AttributeListShapeUtilities.BuildSplitAttributeLists` (both formatter paths, through `SplitAttributeLists`) and `TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync`. The code fix's `$"[{target}{attribute}]"` and the formatter's `CreateSplitAttributeList` are gone. `rg "Attributes\.Select"` in code fixes, the formatter, and Core: no other copy | one owner; the issue's FC-015 is closed |
| Interior comment/directive check | `SyntaxNodeUtilities.InteriorContainsCommentOrDirective`, used by both callers | one owner |
| Indentation copied in front of a further list | `FormattingTextAnalysisUtilities.GetLeadingWhitespace`, unchanged | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5514 `SplitFixSettlesInOnePass…` (4), `SplitFixExampleOfWhatEachListHoldsBetweenItsBrackets`, `SplitFixDrops…` (3), `SplitFixCopiesASpecifierWithoutWhitespaceBehindItsColon`, `SplitFixGivesEachOfThreeAttributes…`, `SplitFixKeepsTheOrderOfTheSameAttributeWrittenThreeTimes`, `SplitFixSplitsTheListsOfAMethodAndOfALocalFunctionInsideIt` | Exact code-fix output under SHARED-ATTR-017, LF and CRLF | Any trivia kept inside a list (`[B ]`, `[ A]`, `[B⏎    ]`), or a second pass needed | `VerifySplitFix`: the verifier with Fix All and iteration checks, then one raw `ApplyCodeFixAsync` per diagnostic, compared byte for byte | adequate |
| `SplitFixOfOneOfTwoListsOfAMethod…` (2) | A single fix changes only its own list | The other list is split or altered | `VerifySingleSplitFixOfEachList`: exact raw text for each list fixed alone | adequate |
| `SplitFixKeepsABlockDocumentationCommentInFrontOfTheFirstList`, `SplitFixKeepsADocumentationCommentBehindAnotherList…` | The doc comment stays with the first list, in None, Parse, and Diagnose | The comment moves or is lost | `VerifySplitFixInDocumentationMode`: the verifier plus raw text | adequate |
| `SplitFixIsWithheldForACommentOrDirectiveInAGapNoNewListKeeps` (9 rows) | SHARED-ATTR-019 in every gap | A fix is offered | `VerifyNoCodeFixIsOffered` | adequate |
| RH5506 `SplitFixSplitsTheListsOfAClassAndOfANestedClass` | Nested owners, single fix and Fix All | One list is left unsplit, or a conflict | `VerifyEachCodeFixWithEndOfLine` | adequate |
| `GetFixAllScenario` (existing) plus my probe `[First, Second][Third, Fourth]` | Fix All in one iteration now that the fix is a tree edit | A conflicting text change drops one fix | `NumberOfFixAllIterations = 1` | holds (probe passed on head, LF and CRLF) |
| Formatter `WhitespaceInFrontOfTheClosingBracketKeepsItsOutput`, `AccessorTriviaInFrontOfTheClosingBracketKeepsItsOutput`, `ListWithACommentOrDirectiveNextToABracketIsNotSplit`, `SameAttributeWrittenThreeTimesIsSplitInItsOrder`, RH5514 `VerifyFormatterSplitsAListWithALineBreak…` | Formatter output unchanged | Any byte differs, or a second pass changes it | `AssertRuleResult` (exact, LF and CRLF, second pass, per-phase stability) / `VerifyFormatter` | adequate |
| Missing: a list with a syntax error in the split fix | — | `[A, B void M()` → `[Bvoid M()` | — | missing (finding #1) |

Visible output (check 10): every expected value the diff adds is today's output. `04-test-implementer.md` ran them green before `89dfb95`, on base production code. Each is decided by the maintainer's answer C to escalation 4 (`00-lead.md`, *Maintainer answers*: code-fix output per SHARED-ATTR-017 and formatter output unchanged). The three untagged formatter characterization tests pin output that FMT-STRUCT-028 leaves open, under that same answer (decision 5). No rule page changed.

## Failure classes dismissed
- FC-002, FC-003: no qualifier or boundary condition is added to a selection predicate (decision 2). The new conditions are covered on both sides: with and without a specifier, and first, middle, and last attribute.
- FC-004, FC-005, FC-019, FC-020, FC-021: every gap holding a comment or directive is withheld (new 9-row test plus existing tests); trivia outside the list (`[` leading, `]` trailing) is reused unchanged.
- FC-007: one pass, checked by `VerifySplitFix`.
- FC-008: nested owners, two lists on one line, and two lists with nothing between them all pass Fix All in one iteration.
- FC-009: unchanged withholdings.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028: the formatter construction is traced as byte-identical.
- FC-015, FC-016: one owner (above).
- FC-017: helpers assert exact text.
- FC-018, FC-036: no rename.
- FC-022, FC-023: attribute and specifier text are reused tokens.
- FC-024, FC-025, FC-029: not reached.
- FC-026: the same attribute written three times is covered.
- FC-027: owners are the compilation unit, member, nested member, local function, lambda, and accessor (existing tests plus new nested ones).
- FC-030: `ReplaceNode` replaces only the list.
- FC-031: all three changed summaries describe the new code.
- FC-032: the cleaner and the implementer built after the compiled change.
- FC-033, FC-034, FC-035: the issue's own shape is tested, and the expected values come from base output.
- FC-037: not a text-only change.
- FC-038 to FC-043: no unsupported shape (escalation 10, answer C1).
- FC-040: documentation modes are covered.
- FC-044: no model of a computed result.
- FC-045: no type reading.
- FC-046: `CreateSplitAttributeLists` is linear in the attribute count, with one `ReplaceNode` per fix and no recursion per node.

## Architecture findings
_None._ Finding #1 is a missing local guard, not two owners of one decision.

## Hints
- `SplitFixExampleOfWhatEachListHoldsBetweenItsBrackets` writes `A(3)` / `B(4)` in the second list, where the SHARED-ATTR-017 example writes `A` / `B`. The trivia under test is the same, so the test still checks the example's claim. A single declaration such as `A(int x = 0)` would let the test use the example verbatim.
- The class summary of `AttributeListShapeUtilities` still says "The one split and the one merge of the formatter's attribute lists". Both constructions now live in Core, and the formatter owns only the selection. The sentence is still true of the selection.

## Follow-up candidates
_None_ beyond those in `00-lead.md`. The pre-existing members of finding #1 (the line join behind a missing `]`, and `[]` from `[A,, B]`) are covered by the suggested refusal. If the lead does not take that refusal, they become a follow-up: the split code fix on a reported list that holds a syntax error.
