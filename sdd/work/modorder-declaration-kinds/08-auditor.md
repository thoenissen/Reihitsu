Role: auditor
Commit: cecac95b9202e78fccddad572279b8b11baaf6c4
Verdict: pass

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

Full audit of thoenissen/Reihitsu#1338 at head cecac95 on `claude/brave-hamilton-8aq2eb`. Base: `origin/main` 2857c2008c8e34ed450bd5358e9509e772325873. `git ls-remote origin refs/heads/main` returns that SHA, and `git merge-base --is-ancestor` confirms the branch contains it. The checkout is at cecac95 and the tree is clean.

The diff against the base matches the handovers. It changes six production files, which are the ones `05-implementer.md` lists, two test files, three specs, two rule pages, the change doc, and `sdd/work/`. `scripts/lane-check.sh behavior-change` reports: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

What I checked against the specs (check 1):
- **SHARED-MODORDER-001 kind list.** `ModifierOrderingUtilities.CheckedDeclarationKinds` holds exactly the kinds the requirement names: the 18 type and member kinds (enum and destructor included), `LocalFunctionStatement`, and every accessor kind (get, set, init, add, remove). Both analyzers register that array.
- **Accessors judged apart.** An accessor node yields only itself through `GetDeclarationsJudgedWith`, and a property node yields only the property, so a list is never reported twice. The fix's `TryGetCheckedDeclaration` resolves a reported modifier to its own parent, which is the accessor or local function itself, so each fix changes only its own list.
- **RH7105-001/003/004, RH7106-001/004.** The rank and swap code works on any token list and is unchanged.
- **SHARED-MODORDER-002/003.** The guard `ReorderingWouldDropCommentOrDirective` and `TryWriteModifiersInOrder` are unchanged and do not depend on the declaration kind. For the new kinds, the "token after the last modifier" is the accessor keyword, the first token of the return type, `~`, or `enum`.
- **SHARED-DIAG-004 / SHARED-DIAG-008.** Partial-property accessors and the `#if NEVER` excluded modifier are covered by tests.
- **Issue requirements.** Every "Done when" item of #1338 as amended by `00-lead.md` decisions 2, 3, and 5 is addressed: four kinds reported and fixed, tests, spec, rule pages, and change doc. The non-goals for lambdas and parameters are pinned by `ParameterAndAnonymousFunctionModifiersAreNotReported`.

Self-hosting: `rg` over `src`/`scripts` finds none of the newly reported shapes.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations are judged | `context.Node` of the kinds in `CheckedDeclarationKinds` (`ModifierOrderingUtilities.cs:32`), plus defining partial-constructor parts via `GetDeclarationsJudgedWith` | Fix target lookup `TryGetCheckedDeclaration`: nearest ancestor-or-self of the reported token's parent whose kind is in the same array | Same array. The reported token is always a modifier whose parent is the judged declaration, so the lookup stops at that parent, including for the partial-constructor path (a `ConstructorDeclaration`) | holds |
| Which node types carry the modifier list | `DeclarationModifierUtilities.GetModifiers`/`WithModifiers` switch: `MemberDeclarationSyntax`, `LocalFunctionStatementSyntax`, `AccessorDeclarationSyntax`, otherwise empty or unchanged | `CheckedDeclarationKinds` | Every kind in the array maps to one of the three types, and no kind falls to the default arm | holds |
| Fix withheld for comments and directives | Trailing trivia of every modifier, leading trivia of modifiers 2..n, and leading trivia of the token after the last modifier (comment, directive, disabled text) | `TryWriteModifiersInOrder`, which keeps only the first modifier's leading trivia and writes single spaces | Unchanged. For accessors and local functions the next token is `get`/`set`/`init` or the return type's first token, and the cells are pinned by `TriviaBetween...` (19 rows in RH7105 + 9 rows in RH7106, each with and without `X`) | holds |
| Containing member lookup (`OrderingDeclarationUtilities.TryGetMemberDeclaration`) | `MemberDeclarationSyntax` ancestors filtered by `IsCheckedDeclaration` | Former private type list | Equal except `ExtensionBlockDeclarationSyntax`, which carries no modifiers. No production caller remains (see Hints) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Declarations the modifier ordering rules check | `rg "SyntaxKind.ConversionOperatorDeclaration\b\|or ConversionOperatorDeclarationSyntax" src`: the only owner for RH7105/RH7106 is `ModifierOrderingUtilities.CheckedDeclarationKinds`. `OrderingDeclarationUtilities.TryGetMemberDeclaration` now delegates to it. The private lists in `RH2004AccessModifierMustBeDeclaredCodeFixProvider.TryGetMemberDeclaration` and `RH7107PropertyAccessorsMustFollowOrderCodeFixProvider.TryGetMemberDeclaration` decide other things (which declaration takes an accessibility; the property whose accessors are reordered) | one owner, ok |
| Reading and writing a declaration's modifiers | `DeclarationModifierUtilities.GetModifiers`/`WithModifiers`, extended in place. Other callers (`OrderingDeclarationUtilities.cs:40,183`, `RH2004AccessModifierMustBeDeclaredAnalyzer.cs:128`) pass `MemberDeclarationSyntax` and keep their behavior | one owner, ok |
| RH7105 order / RH7106 swap | `ModifierOrderingUtilities` only (unchanged). RH2001's fix reuses `OrderModifiersForRh7105` for fields | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7105 `EnumDestructorLocalFunctionAndAccessorAreReported` / `...AreFixed`; RH7106 `EnumAndAccessorsAreReported` / `...AreFixed` | Spec examples: exact diagnostic locations and exact fixed text, iterative and Fix All | A missing or extra diagnostic, or a differing fixed byte | `Verify` (exact markup and fixed state) | adequate |
| `...InTheCanonicalOrderAreNotReported` (both rules) | The in-order boundary side (FC-003) | Any diagnostic | `Verify(source)` | adequate |
| `MisorderedPropertyAndItsMisorderedAccessor...`, `MisorderedMethodAndItsMisorderedLocalFunction...`, `NestedLocalFunctions...`, RH7106 `FixOfEachDiagnosticOfAPropertyAndItsAccessor...` | The single fix on each diagnostic changes only its own list (FC-009); container plus contained in one Fix All (FC-008) | The accessor's fix rewrites the property, or the reverse | `TryApplyCodeFixAtAsync` with exact `Assert.AreEqual` on the whole text, plus `Verify` | adequate |
| `AccessorAndPropertyAreJudgedApart` (both), `MisorderedPropertyWithAnAccessorInOrder...`, `AccessorAndPropertyAreFixedApart` | Judged-apart cells 1–3 of SHARED-MODORDER-001 | A report on the in-order list, or a missing one | `Verify` | adequate |
| `LocalFunctionsInEveryEnclosingScope...`, `LocalFunctionInTopLevelStatements...`, `AccessorsInEveryEnclosingDeclaration...` (both) | Parents of the handled node (FC-016/FC-027): constructor, getter, lambda body, switch section, global statement; record struct, indexer, interface, abstract, record, `init`, multi-line accessor list | A parent kind whose local function or accessor goes unreported or unfixed | `Verify` | adequate |
| `TriviaBetween...` (RH7105 local function 10 rows, accessor 9 rows; RH7106 9 rows) | SHARED-MODORDER-003 on the new node types, under both `#if` outcomes | A fix offered for any reported diagnostic, or no report | `VerifyNoCodeFixIsOffered`, which registers for every analyzer diagnostic on the plain source and asserts an empty action list | adequate |
| `CommentOrAttributeInFrontOfTheFirstModifier...` (both) | The leading trivia, `///` and `/** */`, and attributes stay with the same declaration (FC-040, Diagnose and None) | A comment relocated or dropped | `Verify` exact text | adequate |
| `FixOf...KeepsTheLineEndings` | LF and CRLF (FC-033) | A changed line ending | `VerifyCodeFixWithEndOfLine` | adequate |
| `AccessorOfEachPartOfAPartial...`, `AccessorOfTheDefiningPart...InAnotherFile` (both) | SHARED-DIAG-004 for accessors, including a defining part whose implementing part is in another file | The defining part's accessor goes unreported | `Verify` with a second source | adequate |
| `EnumWithACompoundAccessibility...` (RH7105), `EnumWithNewIsSwappedInPlace` (RH7106) | The two fixes converge on one list in either order (FC-007) | An accessibility order changed by RH7105, or `new` moved by RH7106 | `Verify` | adequate |
| `ParameterAndAnonymousFunctionModifiersAreNotReported` | The two non-goals | Any diagnostic | `Verify(source)` | adequate |

## Visible output (check 10)

Every new expected value is covered by one of these:
- **Maintainer answer A** (`00-lead.md`, *Maintainer answers*; change doc *Decisions*) covers which declarations are reported: the four kinds, accessors judged apart from their property, and lambdas not reported. It also covers the two rule-page sentences.
- **Unchanged requirements** cover the rest:
  - RH7105-001/003 (order and location) and RH7106-001/003/004 (swap) decide what the fixes write and where the diagnostics sit.
  - SHARED-MODORDER-002 (single spaces, leading trivia) and SHARED-MODORDER-003 (withheld fix) decide the layout of the fixed lists and when no fix is offered.

No expected value is left uncovered.

## Failure classes dismissed
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028, FC-029: the formatter is not involved. The fix calls no formatter, and the formatter does not reorder modifiers. An order rule may report what the formatter keeps (SHARED-DIAG-010), so FC-013/FC-014 do not apply.
- FC-018, FC-036: no rename.
- FC-022, FC-023: no literal or identifier handling. The fix rewrites only keyword tokens.
- FC-025: no expression-body change. Expression-bodied accessors and local functions appear in fixtures (`get => index`) and stay unchanged.
- FC-026: the fix resolves its target by the diagnostic's span, not by token text. Repeated `async` tokens across nested local functions are pinned by `NestedLocalFunctions...` at index 0 and 1.
- FC-030: the rewrite replaces only the target declaration's modifier tokens. The single-fix tests show the surrounding text byte-identical.
- FC-032: production results were gathered at 85b8504, before the merge of `origin/main` (7bc73b5). The merge brought production changes only to RH2001, RH3004, and the unnecessary-parentheses rule, plus `RewriteParseUtilities`, and none of them touches the changed components. The lead re-ran the Release build and the RH7105/RH7106 tests (179/179) after the merge, and the validator runs the default set on the head.
- FC-035: the expected values come from the spec examples and the normative text (`04-test-implementer.md`). The tests failed 61/65 before the production change.
- FC-037: no text-only claim.
- FC-038 to FC-043: the run declares no unsupported shape. The fix withholds itself locally (SHARED-MODORDER-003) and never consults `FindUnsupportedSyntax`.
- FC-044: no guard models a computed result. The lookup reads the syntax parent.
- Matrices: *Both sides of a removed token*, *Picking the last element*, and *Tokens that touch* do not apply, because no token is removed, nothing is picked by position, and the fix writes explicit spaces. *Trivia in a gap*, *Parents of the handled node*, and *Documentation-comment ownership* were walked through the tests listed above.
- FC-006 (modifier order): every canonical output of the new kinds compiles. The fixed states in `Verify` are compiled by the verifier (`public new enum`, `extern unsafe ~C()`, `static async`/`static extern` local functions, `private readonly get`, `internal readonly get`, `protected internal set`, `private protected set`).
- FC-024: partial property and indexer accessors are covered (above).
- FC-031: every changed summary describes the new code. This includes `ModifierOrderingCodeFixProviderBase.TryCreateUpdatedDeclaration` and `RegisterCodeFixesCoreAsync`, and `DeclarationModifierUtilities.GetModifiers`/`WithModifiers`/`GetDeclarationsJudgedWith`. The diff adds no `TODO` and no tracker number.

## Architecture findings

_None._ The skeptic's finding (three statements of the checked-declaration set) is resolved: the set is stated once in `ModifierOrderingUtilities.CheckedDeclarationKinds`, which both analyzers register and the fix's lookup reads. The production diff adds no new type and about 29 net lines, which is below escalation 9.

## Hints
- `OrderingDeclarationUtilities.TryGetMemberDeclaration` (`src/Reihitsu.Core/OrderingDeclarationUtilities.cs:251`) has no production caller after this run. Only `OrderingDeclarationUtilities.DiagnosticLookupHelpersFindContainingDeclarations` in `tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs` calls it. Its new summary ties it to the modifier-ordering rules' list, which no consumer uses. It also says that a diagnostic on a local function "resolves to the member that holds it", which does not hold for a local function among top-level statements: there it returns `false`, because a `GlobalStatement` is not checked. The lead already kept the method under decision 8. This is noted, not re-raised, because the method is unreachable from every caller.
- `FindToken(root, kind, index)` is duplicated as a private helper in the RH7105 and RH7106 test classes. It is four lines, and other test classes inline the same lookup, so it is not worth a shared helper.

## Follow-up candidates
_None_ beyond the lambda/anonymous-method candidate already in `00-lead.md`.
