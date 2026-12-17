Role: auditor
Commit: 5e4ebdba33c070c3c7c3b77f2413d8510d9b2a0d
Verdict: #2117: findings; #2118: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: thoenissen/Reihitsu#2117 and #2118 (both `agent-filed`), `00-lead.md`, handovers `01` to `15`, the change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, the spec diff, and `git diff origin/main...HEAD`.

## Scope

- Head `5e4ebdba33c070c3c7c3b77f2413d8510d9b2a0d` is checked out. `git ls-remote origin refs/heads/main` and `origin/main` are `9e8e84586580f6a1ace4d6c725a1df057da6a543`, and that commit is an ancestor of the head (merged in 56f6151).
- The diff matches the handovers: five production files (`JoinedGap.cs`, `JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, `PrecheckPhase.cs`, `PrecheckPhase.JoinedGap.cs`), the tests that `05`, `07`, and `15` list, and the specs and change doc of `02`, `04`, `09`, `12`, and `14`. Decision 18's guard removal is in the head.
- `scripts/lane-check.sh behavior-change`: confirmed.
- This is a full audit, the first of the run.
- How it was measured: fixtures under `/tmp/aud/` (outside the repository); `scripts/format.sh --force` on the branch; `scripts/compile-fixture.sh` for which inputs have only compiler errors; and, for the comparison with `main`, the same fixtures formatted with `scripts/format.sh` from a temporary worktree of `origin/main` (since removed).

## thoenissen/Reihitsu#2117

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, `IsJoinedGap`, the unconditional `JoinedGap.RefTypeKeyword` arm. It is reached through `JoinedGapUtilities.GetKeywordGapBehind`, `(RefKeyword or ReadOnlyKeyword, RefTypeSyntax)`. Related text: FMT-BREAK-066, "so the join never meets one" | FC-001, FC-004, FC-005, FC-020, FC-021 | – | PR-introduced | The join behind a `ref` type's `ref` or `readonly` applies wherever a `RefTypeSyntax` stands. The precheck refuses trivia in that gap only inside FMT-UNSUP-024's owners: a declaration's type, a parameter, a lambda's return type, or a conversion operator. `GetJoinedGapReason` gives `RefTypeKeyword` no FMT-UNSUP-017 reason. Roslyn parses a `ref` type with no syntax error in more places than those owners: a using alias (CS9130), a type argument, `typeof`, `default`, `sizeof`, a cast, `as`, `stackalloc`, a tuple element of an array creation, a `catch` without a name, a base type, a constraint, and an attribute's `typeof`. These report only CS1073 or CS9130, which are compiler errors, not parser errors. So the CLI formats such a file, and the join crosses the comment or directive. Counterexamples, from whole-document `scripts/format.sh`:<br>• `using R = ref // c⏎    int;` becomes `using R = ref // c int;`. The type and the `;` disappear into the comment.<br>• `return typeof(ref readonly // c⏎int);` becomes `return typeof(ref readonly // c int);`.<br>• `M<ref // c⏎int>();` becomes `M<ref // c int>();`.<br>• `typeof(ref⏎#if X⏎ bogus⏎#endif⏎int)` becomes `typeof(ref #if X⏎ bogus⏎#endif …)`. The `#if` is no longer a directive, and the disabled text `bogus` becomes code.<br>• `M<ref⏎#pragma warning disable CS0168⏎int>()` becomes `M<ref #pragma warning disable CS0168⏎int>()`.<br>`main`'s CLI keeps each of these inputs as written: `ref // c` and `int` stay on separate lines, and the directives keep their lines. For the type argument, `ListElementInteriorJoinRewriter` used to own the gap and its guard refused the join across the comment. Its `IsOwnedGap` now hands every non-`None` gap to `ContinuationJoinRewriter`, which has no guard for this gap.<br>Failing members, as trivia × position: an end-of-line `//`, `#if`…`#endif` with or without disabled text, or `#pragma`, behind `ref` or behind `readonly`, in each non-owner position listed above (measured: using alias, `global using` alias, type argument, `typeof`, `default`, `sizeof`, cast, `as`, `stackalloc`, array-creation tuple element, nameless `catch`, base type, constraint, attribute `typeof`). The same cause reaches a code fix whose formatted node holds such a type (for example RH5302 over `typeof(ref // c⏎int) == null && …`). That path was traced, not run.<br>Members that hold:<br>• every FMT-UNSUP-024 owner. Field, local, `foreach`, lambda return type, parameter, and function pointer were measured; each is refused.<br>• `scoped`: no non-owner position parses a `ScopedTypeSyntax`. `typeof(scoped …)` and `using S = scoped …` read `scoped` as an identifier or give a syntax error.<br>• a one-line `/* */`: no line break, so no join.<br>• an own-line `/* */`: the comment and the code are kept, and the output is the same as on `main`.<br>• a `#region` inside a member: FMT-UNSUP-023 refuses it.<br>• the positions with a syntax error (`is ref int`, a recursive pattern's type, a switch arm): skipped as syntax errors.<br>Decision 18's premise does not hold. It removed the guard on the claim that every reachable owner is refused by FMT-UNSUP-024, and the skeptic's claim that CS1073 is a parse error the formatter leaves alone (`03-skeptic.md`, *Mechanism and candidates*). That second claim is false: the formatter formats these files. The rarity is real (the code does not compile, and there is no corpus hit), but the damage is caused by this PR. | Refuse the class by its cause (`findings.md`, *Refuse the class first*): leave a `ref`-type gap as written when it holds a comment, a directive, or disabled text. Do this by joining `RefTypeKeyword` only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token)` is false, the cheap guard that the `StatementSemicolon` arm and 91282cd already used. That covers every position at once, and inside the owners the precheck still refuses first. Add a regression test that keeps, for example, `typeof(ref // c⏎int)`, `using R = ref⏎#if X⏎#endif⏎int;`, and `M<ref // c⏎int>()` as written, and that is stable on a second pass. Correct FMT-BREAK-066's "so the join never meets one" for a `ref` type outside a declaration's type (FMT-BREAK-001). Also correct the `ContinuationJoinRewriter` remarks ("No gap it joins holds a comment …") and the `JoinedGapUtilities` summary, which say the precheck refuses the gaps inside a `ref` type. The alternative is to narrow `RefTypeKeyword` to a type whose owner FMT-UNSUP-024 checks, which returns the type-argument gap to the list-element join. That is the lead's call. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Join behind a type declaration's keyword, and a record's `class`/`struct` (`TypeDeclarationKeyword`) | `GetKeywordGapBehind` → `IsTypeDeclarationKeyword`: token equals `TypeDeclarationSyntax.Keyword`, the record's `Keyword` or `ClassOrStructKeyword`, or `EnumKeyword`; the extension block is excluded | Precheck `FindTriviaInJoinedGap` through the same `JoinedGapUtilities.GetGap` and `GetJoinedGapReason` → `TypeDeclarationKeywordCommentReason`, over the trailing trivia of the keyword and the leading trivia of the next token | Same predicate, same two trivia lists, and it refuses on one line as well | ok |
| Join behind `namespace` (`NamespaceKeyword`) | `(NamespaceKeyword, BaseNamespaceDeclarationSyntax)` | Same `GetGap`, row reason | Same | ok |
| Join behind a using declaration's `using` (`UsingDeclarationKeyword`) | `(UsingKeyword, LocalDeclarationStatementSyntax)` | FMT-UNSUP-004 for a comment (listed first, so its reason is given), and the same `GetGap` row for every comment, directive, and disabled text | Same span; the reason order is pinned by `OtherShapesKeepTheirReason` | ok |
| Join behind a `ref` type's `ref`/`readonly` (`RefTypeKeyword`) | Any `RefTypeSyntax` | FMT-UNSUP-024 `FindTriviaInsideDeclarationType`, which looks only inside the types of its owners; no FMT-UNSUP-017 reason | The join is wider than the refusal: every non-owner `RefTypeSyntax` that parses without a syntax error | finding #1 |
| Join behind `scoped` (`RefTypeKeyword`) | Any `ScopedTypeSyntax` | FMT-UNSUP-024 / FMT-UNSUP-004 | `ScopedTypeSyntax` parses only inside owners (measured: `typeof(scoped …)` and a `scoped` alias do not produce it) | ok |
| Ownership hand-over in a list element | `ListElementInteriorJoinRewriter.IsOwnedGap`: every `GetGap` result other than `None`/`ParameterModifier` | `ContinuationJoinRewriter.IsJoinedGap` | For the four declared gaps the hand-over is safe. For `RefTypeKeyword` in a type argument list, the guarded join of FMT-BREAK-015 is handed to an unguarded one | part of finding #1 |
| FMT-BREAK-028 `when` guard behind a joined designation | `SwitchCaseWhenLineBreakRewriter` runs after `ContinuationJoinRewriter` | FMT-BREAK-063's "does not count" list | Agree; pinned by the two `when` tests | ok |
| RH5110 header with `keepsLineBreaksInParts` | FMT-PIPE-038 keeps the line breaks of a part | The new joins | The part keeps `class⏎C`; pinned by `VerifyFixKeepsTheLineBreakBehindTheClassKeyword` | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gaps the line-break phase joins (FMT-BREAK-066) | `JoinedGapUtilities.GetGap` / `GetKeywordGapBehind` (one statement); consumers `ContinuationJoinRewriter.IsJoinedGap`, `ListElementInteriorJoinRewriter.IsOwnedGap`, `GenericConstraintLineBreakRewriter` (NameSeparator only), `PrecheckPhase.FindTriviaInJoinedGap`. `rg '\.Keyword\.(Trailing|Leading)Trivia|NamespaceKeyword\.|UsingKeyword\.|ClassOrStructKeyword\.|EnumKeyword\.'` over the formatter, code fixes, and Core: only accessor keywords in `GetOnlyMemberExpressionBodyRewriteUtilities`, a different decision | one owner |
| Where trivia inside a `ref`/`scoped` type is refused | `PrecheckPhase.FindTriviaInsideDeclarationType` with `JoinedGapUtilities.GetDeclaredType` | one owner; its scope is narrower than the join's (finding #1) |
| Reasons of the new rows | `PrecheckPhase` constants, mapped only in `GetJoinedGapReason` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationKeywordJoinTests.*` (join cases) | Exact output after one pass, unchanged by a second pass, LF and CRLF, and no phase run alone changes it | Any different output, a second-pass change, or a CRLF difference | `AssertRuleResult` (exact, two passes, both endings, `PhaseStabilityCheck`) | adequate |
| `DeclarationKeywordJoinTests.FinalizerTildeKeepsItsLineBreak`, `ExtensionKeywordInFrontOfATypeParameterListKeepsItsLineBreak`, `RefExpressionIsNotARefType` | The break stays between the named tokens | Those tokens joined | `AssertLineBreakIsKept` plus `AssertSecondPassIsStable` | adequate for a kept-gap boundary |
| `UnsupportedDeclarationKeywordAndDesignationCommentTests` (type, namespace, using rows) | Reason and location of the refusal | Another reason, location, or no refusal | `AssertUnsupportedFor`, `AssertStartsAt` | adequate |
| `…OtherShapesKeepTheirReason` (`ref`/`scoped` rows) | FMT-UNSUP-024 / FMT-UNSUP-004 refuse inside owners | Formatted | `AssertUnsupportedFor` | adequate for owners. **Missing**: no test covers a `ref` type outside an owner, which is the cell that fails (finding #1) |
| `…OutputOfTheFormatterIsNotUnsupported` | Formatter output is not refused and is stable (FC-038) | Refused or changed on the second pass | Two `FormatSyntaxTree` passes, both endings | adequate |
| `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape`, `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape`, `…FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003 locality across entry points | A partial node refused, or a whole node not refused | Entry points, `FindUnsupportedSyntax` | adequate |
| Code-fix tests RH5412, RH5417, RH7101, RH5401, RH5419, RH5111, RH5110 | Exact fix result, LF and CRLF, convergence by iteration count; RH5412 withheld | Different result or offering | `VerifyCodeFixWithEndOfLine`, `VerifyNoCodeFixIsOffered` | adequate |
| `CliDeclarationKeywordAndDesignationCommentEndToEndTests` | Exit code, reason line, file unchanged | Different exit code or message, or file changed | `Program.Main` | adequate |

### Failure classes dismissed

- FC-002: the qualifiers "a using declaration, not a using statement", "a declaration with a name behind its keyword", and "a `ref` type, not a modifier" are explicit conditions. They are `LocalDeclarationStatementSyntax`, the excluded `ExtensionBlockDeclarationSyntax`, and `RefTypeSyntax` as parent, each pinned by a boundary test (`using⏎(`, `extension⏎<TA>`, `return ref⏎s_f`, parameter `ref⏎int`).
- FC-003: both sides of each new gap are tested, joined and kept. The open side of finding #1 is reported there.
- FC-006 and FC-024: `ref(int, int)` compiles and was decided (decision 6). `ref struct`, `partial`, and `readonly` stay modifiers. A primary constructor and a positional record are tested.
- FC-007, FC-008, and FC-009: the fixes only receive a different formatter result. Convergence is pinned by the verifiers, and the existing Fix All scenarios are unchanged.
- FC-010 and FC-011: `AssertRuleResult` runs two passes under LF and CRLF. The new joins are gap removals with no loop.
- FC-012: no line-break rewriter inserts a break behind these keywords or in front of a designation. The type keyword, namespace, using, and designation joins give the same output as code written on one line (spec examples, two passes).
- FC-013 and FC-014: no rule reports these gaps, so the joins are formatter-only under P11.
- FC-015 and FC-016: one owner (see *Policy ownership*). Sibling shapes were enumerated: every type keyword, `union`, records, namespaces, `await using`, `scoped`, and the patterns of every parent.
- FC-017: see *Assertion adequacy*.
- FC-018, FC-036, FC-045: no rename, and no type read.
- FC-019 to FC-021: each new declared gap is tested with an end-of-line `//`, own-line `//` and `/* */`, `/** */`, `#if` with disabled text, `#pragma`, and `#region`. The `ref` gap outside owners is finding #1.
- FC-022, FC-023: no literal is touched. A verbatim name reaches the same gap.
- FC-025, FC-029: no expression body is converted, and no key/value layout is involved.
- FC-026: no token re-resolution; gaps are selected in one walk.
- FC-027: parents of the pattern and nesting are covered by `DesignationJoinsInEveryParentAndEnclosingPatternsKeepTheirLayout` and the precheck rows. Parents of the `ref` type are finding #1.
- FC-028: detached (`FormatNode`, RH5401, RH5419) and document-scoped entry points are tested.
- FC-030: RH5111 keeps `using⏎var`, which is outside its node.
- FC-031: see *Comments* under *Whole run*. The stale sentences are part of finding #1.
- FC-032: the cleaner's Release build and the merge build are on the compiled change. No later compiled change.
- FC-033, FC-034, FC-035: the tests use the issues' shapes, under both line endings and through the CLI. The expected values come from spec examples and the measured `main` *before* with only the gap joined.
- FC-037: not a text-only change.
- FC-038: I looked for a phase that moves a comment into a declared gap. `DocumentationCommentFormattingPhase` relocates into the leading trivia of a declaration's first token, which is in front of the keyword, not behind it. FMT-STRUCT-017 and trailing-comma insertion touch other gaps. Pinned by `OutputOfTheFormatterIsNotUnsupported`, the skeptic's P3 cell included.
- FC-039: nested type and namespace, and a pattern inside a lambda in a field initializer, are tested.
- FC-040: three documentation modes are tested.
- FC-041: partial nodes are tested.
- FC-042: the formatter has no guard for the new declared gaps (the `rg` above). The RH7109 conditional-group guard (SHARED-ORDER-008) also serves directives in a base list and in front of the body, so it stays.
- FC-043: RH5412 asks `FindUnsupportedSyntax` about the node it formats. The withheld case is tested.
- FC-044: no computed result is modelled.
- FC-046: each new check is O(1) per token.

### Architecture findings

_None._ The precheck refusing and the phases joining is the designed split. Finding #1 is a scope gap of one refusal, not a second owner.

### Hints

- An own-line `/* */` inside a `ref` type outside a declaration's type (`typeof(ref⏎/* c */⏎int)`) formats to `ref⏎⏎/* c */⏎int`, with a blank line added. `main` gives the same output, so this run did not cause it. It loses no code, and only non-compiling code holds it.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

### Findings

_None._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Join in front of a pattern's designation (`PatternDesignation`) | `GetGapInFrontOf` → `GetPatternDesignationGap`: an identifier or `_` whose parent is a `SingleVariableDesignationSyntax` or `DiscardDesignationSyntax` whose parent is a `RecursivePatternSyntax` or `ListPatternSyntax` | Precheck through the same `GetGap` → `PatternDesignationCommentReason` | Same predicate. `GetGapBehind` returns `None` for every possible token in front (a clause's `}`/`)`, or a list's `]`: no keyword, cast, or declared type ends there), so the in-front arm decides. A recursive pattern parses only a single or discard designation | ok |
| The declaration pattern's side (`o is int[]⏎x`) | FMT-BREAK-056 `DeclarationTypeName` from `GetGapBehind`, which is asked first | – | Pinned by `DesignationBehindAnArrayTypeOfADeclarationPatternJoinsTheType` | ok |
| An enclosing pattern that holds the removed break | FMT-BREAK-063 "it counts" for FMT-BREAK-022 constructs | FMT-BREAK-067's third condition (only the declaring pattern) | Agree; pinned by the nested rows of `DesignationJoinsInEveryParentAndEnclosingPatternsKeepTheirLayout` | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The gap in front of a pattern's designation | `JoinedGapUtilities.GetPatternDesignationGap`. `rg '\.Designation'` in the formatter: otherwise only `DeclaredNameSpacingRule` (spacing, reads no trivia), as the change doc's *Checked and kept* states | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `PatternDesignationJoinTests.*` | Exact output, two passes, LF and CRLF, phase stability | Any difference | `AssertRuleResult` | adequate |
| `…EveryTriviaInFrontOfADesignationIsUnsupported`, `…GapInFrontOfTheDesignationOfEveryPatternIsUnsupported` | Reason for every trivia kind and every pattern parent | Formatted, or another reason | `AssertUnsupportedFor` | adequate |
| RH5302, RH5306 code-fix tests | Exact fix result, LF and CRLF | Different result | `VerifyCodeFixWithEndOfLine` | adequate |
| `DeclarationTypeNameJoinTests.DesignationBehindAListPatternJoinsThePattern` (changed) | List pattern's designation joined | Kept | `AssertRuleResult` | adequate |

### Failure classes dismissed

As for #2117, with these differences:
- FC-027 and FC-039: discard, nested property, list, parenthesized, and slice patterns, a combinator, an argument, a `case` label with `when`, and a switch arm with `when` are all covered.
- FC-038: trailing-comma insertion and the layout of a multi-line pattern under FMT-BREAK-022 leave a comment behind the last element, not behind the closing token. Pinned by the P3 row and the multi-line row of `OutputOfTheFormatterIsNotUnsupported`.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

### Visible output is decided (check 10)

Every expected value of a visible surface that the diff adds or changes is decided:
- formatter outputs: FMT-BREAK-066 and 067 examples, decisions 1–3, 6, 8, 10, 12;
- refusals and CLI lines: maintainer answers 1a, 2a, and a; decision 7 for the namespace reason;
- code-fix results: the change doc's *Code-fix results*, under RH5401-003/RH5419-003 and RH5110-003;
- the RH5412 fix withheld: answer 1a with SHARED-FIX-010.

The diff changes no rule page.

### Cost of special cases (check 11)

No production code serves only a rare class. The run adds no guard: decision 18 removed the only one. Finding #1's suggested change puts back an existing cheap check and adds no machinery.

### Scope (check 9)

No edit outside the run's issues and the spec text they need. The merge resolution (`14`, `15`) kept both sides.

### Comments (check 8)

- No `TODO` and no tracker number in the added source or test lines (`git diff … | grep`).
- The changed summaries describe the new code, except the two sentences that finding #1 names. They are the `ContinuationJoinRewriter` remarks ("No gap it joins holds a comment, a directive, or disabled text, except …") and the `JoinedGapUtilities` type summary ("which the precheck refuses as well, the gaps inside a `ref` or `scoped` type as the inside of a declaration's type"). Both are false for a `ref` type outside a declaration's type.

### Commands

```shell
scripts/compile-fixture.sh /tmp/aud/c
scripts/format.sh --force /tmp/aud/c            # branch
scripts/format.sh --force /tmp/aud/d            # branch, directive and own-line cells
<origin/main worktree>/scripts/format.sh --force /tmp/aud/m   # main, same fixtures
scripts/lane-check.sh behavior-change
```
