Role: auditor
Commit: dd58b0ffd60c863191b6f7b4697302ecbba960f2
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers `01` to `10`, the specs, the two change docs, and the diff.

## Scope

- Full audit of the whole diff. Head `dd58b0ffd60c863191b6f7b4697302ecbba960f2`, base `origin/main` `82ad10a2c30e1a1603e41304ae30065b9e929774`.
- State check: the checkout is the head, and the working tree is clean. `origin/main` is the SHA in the prompt, and `git merge-base --is-ancestor` confirms it is merged.
- The diff matches the handovers. The source changes are `LabelColonSpacingUtilities`, `LabelColonSpacingRule`, `SpacingPolicy`, `HorizontalSpacingRewriter`, `PrefixKeywordSpacingRule`, and the RH6003 analyzer. The tests are the ones listed in `05`, `08`, and `09`. The spec and change-doc files are the ones listed in `01`, `02`, `04`, and `07`.
- `scripts/lane-check.sh behavior-change` gives `LANE CHECK: confirmed`.
- Fixtures are under `/tmp/aud/` (outside the repository). Each one was run through `scripts/format.sh` twice, and every one is stable on the second pass. Where named, `scripts/apply-fix.sh --diagnostics-only` was run too, under LF and CRLF.
- I ran no `build.sh` or `test.sh`. No finding depends on a test result.

## thoenissen/Reihitsu#1559

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/LabelColonSpacingRule.cs` (whole type); its registration in `SpacingPolicy._rules` (`SpacingPolicy.cs:30`); `HorizontalSpacingRewriter.cs:118` and `:185` | dead branch; FC-015 (one decision stated twice); FC-031 (the rule's summary) | – | PR-introduced | **`LabelColonSpacingRule` can never decide anything.** `SpacingPolicy.GetDesiredSpacesAfter` has two production callers, and both are in `HorizontalSpacingRewriter`. Each one checks `LabelColonSpacingUtilities.IsGapBehindLabelColon` first and returns before reaching the policy. In `VisitToken`, the check at line 185 runs right after the line-break check, so a label gap on one line always takes that branch. In `NormalizeGapBehindLeadingComment`, the check at line 118 runs before the `GetDesiredSpacesAfter` call at line 123. `rg` finds no `SpacingPolicyTests` case for a label pair either. So the "one space" decision is written twice: once as the rule's `return 1`, which nothing reads, and once as the space written by `BuildTrailingTriviaBehindLabelColon` and `BuildLeadingTriviaBehindLabelColon`, which is what takes effect. Changing the rule's value would change no output, and no test would fail. The rule's summary also says "It decides before the no-space rule, so the `;` of an empty statement … gets the space", but the rule never makes that decision. Output is correct today. | Keep one statement of the decision. One option: delete `LabelColonSpacingRule` and its registration, and remove it from the *Code owners* of `horizontal-spacing.md` and from the `sdd/specs/README.md` row. FMT-SPACE-002's order would stay true, because the rewriter decides the label gap before every rule, and the attribute-close-bracket rule never sees a colon. The other option: keep the rule as the only decision, let the rewriter's label branches take the space count from `SpacingPolicy`, and make the rule reachable with a `SpacingPolicyTests` case. |
| 2 | low | `HorizontalSpacingRewriter.cs:9-12` (class summary); `HorizontalSpacingRewriter.cs:80-86` (`NormalizeGapBehindLeadingComment` summary) | FC-031 | – | PR-introduced | **Two summaries describe the code as it was before the change.** The class summary says the rewriter "delegates the spacing decision to `SpacingPolicy` and the trivia edit to `TrailingWhitespaceWriter`". For the label gap, the rewriter now decides the gap and edits it itself, through its two new builders. The method summary says the method applies the decision only to "the whitespace … between the last comment in its own leading trivia and the token itself". Its label branch now rebuilds the whole leading trivia, including the whitespace in front of each comment and between comments. Its remarks mention that branch, but the summary does not. This is text only. | Make both summaries cover the label gap. The class summary can name the label gap as the one gap the rewriter decides and writes itself. The method summary can say that behind a label's colon, the whole leading trivia is rebuilt (FMT-SPACE-042). |

Finding 2 alone would be `pass, text cleanup`, because it is confined to comments. Finding 1 is not: it concerns a compiled type and its registration.

### Class enumeration

Finding 1 is a structural redundancy, not a failing input, so no member fails. I checked every way the label pair can reach the policy:

| Path | Label check first? |
|---|---|
| `VisitToken`, no comment in the gap | yes, line 185 |
| `VisitToken`, a comment the next token carries | yes, line 185 runs before the comment exemption |
| `NormalizeGapBehindLeadingComment` | yes, line 118 |
| `SpacingPolicy.GetDesiredSpacesAfter` from any other production code | no such caller (`rg`) |

### Checks against the spec (check 1)

Each item below is a FMT-SPACE-042 condition, the RH6003-005 rule, or a decision in `00-lead.md`. Each one is met by the existing tests, by my fixtures, or by both:

- **Label kinds:** `case`, pattern `case` with and without `when`, `default`, a goto label, stacked labels (`D: C: ;`), and a label inside a switch section.
- **Where the labeled statement stands:**
  - in a block;
  - in a lambda;
  - in an anonymous method and in a local function (`/tmp/aud/f1`: `P: ;`, `Q: return 1;`, `R: Z();`);
  - at top level;
  - in an iterator (`/tmp/aud/f1`: `A: yield return 1;`, `B: yield break;`).
- **Statement kinds behind a goto label:** the kinds in the tests, plus `using`, `checked`, `unchecked`, `foreach`, `try`, and `throw` (`/tmp/aud/f1`). Each one gets one space, and the braces are FMT-STRUCT-001's.
- **Gap with a line break:** `H:⏎`, `//`, `#if`, and `#pragma` are kept (test).
- **Comments in the gap:**
  - `/* */` and `/** */`, before and between statements, multi-line, and two comments: one space on each side, as the maintainer's confirmed rule and decision 8 require.
  - `K:/* c *//** d */M` (`/tmp/aud/f1`): the doc-comment phase moves the `/** d */` to its own line. This is the register candidate already in `00-lead.md`, and FMT-SPACE-042's "another phase puts the comment on a line of its own" covers it.
- **The switch-case brace boundary:** a braced section leaves no one-line gap (`/tmp/aud/f2`).
- **Anchors and alignment behind a label:** `K: var y = Combine(1,⏎2)` re-aligns the wrapped argument to the moved `(`. `L: void Local<T>(T t)⏎where T : class` stays as it is. Both are stable, and RH5110, RH6001, and RH6003 report nothing under LF or CRLF (`/tmp/aud/f4`).
- **RH6003-005:** not reported behind every label kind, with a space, several spaces, a tab, or a comment in the gap. `L: M(x) ;`, `M(x); ;`, and `while (x > 0) ;` are still reported (tests).
- **Code fixes:** decisions 9 and 10 are carried out. RH5417 keeps the gap inside a part as written (SHARED-FIX-013), and RH3202 lays out the block it builds (SHARED-FIX-007). Both are tested under LF and CRLF.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the gap behind a label's colon? (`LabelColonSpacingUtilities.IsGapBehindLabelColon`) | The left token: a `ColonToken` whose parent is a `LabeledStatementSyntax` or a `SwitchLabelSyntax`, and which is that node's `ColonToken`. The right token: the first token of the labeled statement's `Statement`, or of the section's `Statements[0]` | RH6003-005: `IsEmptyStatementBehindLabelColon`, which needs the `;` of an `EmptyStatementSyntax` whose previous token passes the same predicate | Same predicate. An empty statement right behind a switch label's colon is always the section's first statement, because labels come before statements. An earlier stacked label's colon is followed by the next label's keyword, so neither side matches it | agree |
| Is the gap on one line? | Formatter: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`, which reads the colon's trailing trivia and the next token's leading trivia, and does not count a line break inside a multi-line `/* */` comment | RH6003-001/002: `SameLinePrecedingWhitespaceAnalysis` on the text | RH6003-005 drops the `;` whatever the line situation, so it is the wider of the two. A `;` that starts its line is already not reported (RH6003-002). `case 1: /* a⏎b */ ;` is written with one space and is not reported | agree |
| The label gap takes precedence over the comment exemption (FMT-SPACE-013/014) | `VisitToken` checks the label before `nextToken.LeadingTrivia.Any(IsCommentTrivia)`. `NormalizeGapBehindLeadingComment` checks it before the policy | The precheck: no FMT-UNSUP shape covers the label gap | Both builders run under the same condition. The colon's trailing trivia always ends in one space, and the leading-trivia builder adds no space in front of its first comment, so the result is ` /* c */ /** d */ ;` with no doubled space | agree |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which colon is a label's colon in front of its statement | `src/Reihitsu.Core/LabelColonSpacingUtilities.cs`, used by `LabelColonSpacingRule`, `HorizontalSpacingRewriter` (two sites), and `RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer`. `rg LabeledStatementSyntax\|SwitchLabelSyntax` also finds `PrecedingTokenFacts.cs:132` (whether the previous token is a switch label's colon, for line breaks and indentation), `SwitchCaseBraceRewriter`, `LineBreakContainedBlockRewriter`, `ContinuationLineContributor`, RH5204, RH5110, and RH3208. Each of these makes a different decision, none about spacing | one owner |
| How many spaces go behind a label's colon | `LabelColonSpacingRule.DesiredSpacesAfter` (`return 1`, never read) and `HorizontalSpacingRewriter.BuildTrailingTriviaBehindLabelColon` / `BuildLeadingTriviaBehindLabelColon` (in effect) | two statements: finding 1 |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LabelColonSpacingTests` (18 tests) | The exact FMT-SPACE-042 output for every label kind, statement kind, comment shape, and line-break boundary | Any differing character after one pass, a second pass that changes the output, a phase that is not stable alone, or a CRLF difference | `AssertRuleResult`: exact text, LF and CRLF, two passes, `PhaseStabilityCheck` | adequate |
| `SwitchSectionLineStartTests.EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine` (expected value changed) | `case 3: ;` stays on the last label's line | `case 3:;` | `AssertRuleResult` | adequate |
| RH6003 analyzer tests (8 new) | No diagnostic behind a label's colon, for each label kind and whitespace shape. A diagnostic and its fix on the other side of each condition | Any diagnostic in the not-reported tests, a missing diagnostic or a different fix result in the reported tests | `Verify` (exact diagnostics, fix, Fix All) | adequate |
| RH6003 formatter parity tests (2 new) | The formatter output of the label gaps raises no RH6003. `L:Method(x) ;` is fixed to `L: Method(x);` | A diagnostic on the formatter output, or different output | `VerifyFormatter` (LF and CRLF) | adequate |
| `RH5417…VerifyFixKeepsTheGapBehindALabelsColonInTheBodyAsWritten` (LF, CRLF) | A part keeps `L:M(x);` (SHARED-FIX-013) | `L: M(x);` in the fixed body | `Verify(source, fixed, diagnostics)` | adequate |
| `RH3202…VerifyFixWritesTheSpaceBehindALabelsColonInTheBuiltBody` (LF, CRLF) | Code the fix builds gets `L: M();` (SHARED-FIX-007) | `L:M();` (`08` checked that this observation makes the test fail) | `Verify(source, fixed, diagnostics)` | adequate |

### Visible output (check 10)

Every expected value that was added or changed is decided:

- Label gaps: by the maintainer's answers 1B and 2A, the confirmed goto-label rule, and the confirmed comment rule (`00-lead.md`).
- Two comments in the gap: by decision 8.
- Code-fix outputs: by decisions 9 and 10, which follow from SHARED-FIX-007, SHARED-FIX-013, and SHARED-BODY-003, all unchanged.
- `DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` pins `main`'s output (green before the change, according to `05`).
- No rule page changed. `create-rule-doc` keeps exceptions off rule pages, so `documentation/rules/RH6003.md` correctly stays as it is.

### Cost of special cases (check 11)

The two trivia builders serve a comment in the label gap, which is a rare shape (RH5104 reports each such comment). I did not report them, for three reasons:

- They write the output the maintainer explicitly chose and confirmed on concrete inputs. The skeptic had told the maintainer that this option needs an exception to FMT-SPACE-013/014.
- They are a cheap trivia rebuild: no new type, no prediction, no parser-like rule.
- "Leave as written" would contradict the maintainer's decision.

### Comments, TODOs, issue numbers (check 8)

- FC-031: findings 1 and 2.
- `PrefixKeywordSpacingRule`, `LabelColonSpacingUtilities`, the RH6003 inline comment, and the rewriter remarks describe the new code correctly.
- `git diff` over `src` and `tests` has no `TODO` and no tracker numbers.

### Failure classes dismissed

- **FC-001, FC-002, FC-003:** traced in *Guard scope*. Both sides of each FMT-SPACE-042 and RH6003-005 condition are tested.
- **FC-004, FC-019, FC-020, FC-021:** nothing is joined, removed, or moved. The builders keep every non-whitespace trivia in order. A directive or `//` comment needs a line break, which takes the kept branch (tested).
- **FC-005:** no guard of this change covers comments only.
- **FC-006:** a spacing-only change. The `/tmp/aud` outputs were not compiled. Every input sits inside a statement, and the change adds only spaces in a one-line gap and keeps every token, so meaning cannot change.
- **FC-007, FC-008, FC-009:** RH6003's fix is not offered for the excluded `;`. Its Fix All scenario is unchanged.
- **FC-010:** `AssertRuleResult` runs two passes under LF and CRLF, and my fixtures were stable on a second pass.
- **FC-011:** no loop.
- **FC-012:** no other phase writes the label gap. The line-break phase does not join it, and the switch-case brace phase only puts a line break behind the colon (`/tmp/aud/f2`).
- **FC-013:** formatter output in `/tmp/aud/f4` is clean for RH5110, RH6001, and RH6003. The skeptic swept RH5 and RH6.
- **FC-014:** no new rule.
- **FC-016:** every label kind and parent kind was tried.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-022, FC-023, FC-024, FC-025:** none touches the label gap.
- **FC-026:** decisions compare token identity, not text.
- **FC-027:** parents are block, switch section, lambda, anonymous method, local function, top level, and iterator. An embedded statement cannot be labeled (CS1023).
- **FC-028:** the predicate reads only parent links inside the node, so it works the same on a detached node. A target whose first token stands behind a label keeps its leading trivia (FMT-PIPE-017).
- **FC-029, FC-045:** no key/value layout, no type read.
- **FC-030:** the fix paths are unchanged.
- **FC-032, FC-033, FC-034, FC-035:**
  - The disputed-test round was rerun on the built head (`08`).
  - The tests use the shapes from the maintainer's answers.
  - The expected values come from the spec, not from a patched copy.
- **FC-037:** not a text-only claim.
- **FC-038 to FC-043:** no unsupported shape was declared or produced, and no precheck change.
- **FC-040:**
  - In Parse mode, a `/** */` in the gap is leading trivia of the next token, handled by the leading builder.
  - In None mode, it is a plain comment in the colon's trailing trivia, handled by the trailing builder.
  - Both give ` /** d */ `.
- **FC-044:** no model of a computed result.
- **FC-046:** `IsGapBehindLabelColon` returns early on `IsKind(ColonToken)`, and RH6003 checks `Parent is EmptyStatementSyntax` before any navigation. Both run in constant time per token.

### Architecture findings

_None._ Finding 1 is a redundant statement of one decision inside a single phase. The two statements cannot disagree, because only one of them is ever read, so it falls outside `findings.md`, *Architecture findings*.

### Hints

_None._

### Follow-up candidates

- **Formatter / RH6003: a `/** */` comment at the start of a line in front of a `;` keeps a double space, and RH6003 reports it.** `{⏎/** d */  ;⏎}` is kept as written. RH6003 reports the two spaces at `(6,21)-(6,23)` under LF and CRLF, and its fix is withheld (`/tmp/aud/f5`).
  - The cause: `NormalizeGapBehindLeadingComment` returns early when the previous token is on another line, so no rule decides the gap between that comment and its token.
  - The code path is unchanged by the run and is not the label gap; `main` reaches it alike. In the run's fixture `/tmp/aud/f1`, the switch-case brace phase produces the shape from `case 2:  /** d */  ;`.
  - Damage: none.
  - Corpus: no hit (`rg '^\s*/\*\*.*\*/\s+;'` over `src/` and the Scruffy clone).
  - It goes to the deferred register.

## thoenissen/Reihitsu#1550

### Findings

_None._

### Checks against the spec (check 1)

FMT-SPACE-024's new bullet and its third example hold. Tests cover:

- a field, a property, an indexer, a method, a local, a `scoped` local, a `foreach` variable, a local function, and a delegate;
- interface members and explicit implementations;
- a `for` initializer, a switch-section local, and top-level locals;
- `[]` and `?`;
- the joined field and `foreach`.

My fixture `/tmp/aud/f3` adds:

- an interface indexer;
- `ref (int, int)?`;
- a joined `ref readonly⏎(int, int)[]` field;
- a lambda's `ref readonly` return type and a `for` initializer;
- `delegate*<ref readonly (int, int)>`, where the keywords are function-pointer parameter modifiers and were already spaced.

All are spaced, and stable on the second pass.

The issue's goals:

- The join goal was already met on `main` (decision 7). The PR should say so.
- The `scoped(int, int)` note was dropped, because it does not compile (decision 7).
- Code-fix outputs follow decisions 9 and 10: RH3202 keeps the signature and spaces the local in the block it builds (tested).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsKeywordOfARefType`: the `ref` or `readonly` of any `RefTypeSyntax` (the lambda-parent condition is removed) | The left token's identity within its `RefTypeSyntax` | FMT-UNSUP-024: the precheck refuses trivia inside a `ref` type wherever it stands, so the gap holds no trivia. `ModifierTupleTypeSpacingRule`: its left token is a declaration modifier, so the two sets do not overlap. FMT-BREAK-066's join writes the minimal separator, which this rule then widens | The precheck span and the rule span are the same node kind with no parent condition | agree |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The space behind the `ref`/`readonly` of a `ref` type | `PrefixKeywordSpacingRule` (the only `RefTypeSyntax` match under `HorizontalSpacing`). No analyzer reports the gap (skeptic sweep) | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HorizontalSpacingRequirementTests.RefTypeOfADeclarationGetsOneSpaceInFrontOfATupleType` and the changed `ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` | The exact output of FMT-SPACE-024 examples 2 and 3 | `ref(` anywhere in the output | `AssertRuleResult` | adequate |
| `PrefixKeywordSpacingTests` (one renamed and rewritten, four new) | Every parent kind is spaced. `ref int k` and `ref List<(int, int)> l` keep their gap | Tight `ref(` or `readonly(`, or a changed boundary line | `AssertRuleResult` | adequate |
| `ModifierTupleTypeSpacingTests.TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap` (now has an expected value) | `public ref (int, int) M()` and `public ref readonly (int, int) N()`. `List<(int, int)>` and `delegate(int, int)` are kept | The old tight form, or a space added in a kept gap | `AssertRuleResult` | adequate |
| `DeclarationKeywordJoinTests` (two changed, one renamed) | A joined `ref` / `ref readonly` gets one space in front of `(` | `ref(` after the join | `AssertRuleResult` | adequate |
| `RH3202…VerifyFixKeepsTheRefReturnTypeGapAsWrittenAndWritesTheSpaceBehindTheRefOfATupleTypeInTheBuiltBody` (LF, CRLF) | The signature is kept as written (SHARED-BODY-003). The built body is spaced (SHARED-FIX-007) | `ref (int, int) M()`, or `ref(int, int) r` in the body | `Verify(source, fixed, diagnostics)` | adequate |

### Failure classes dismissed

- **FC-004, FC-019, FC-020, FC-021:** FMT-UNSUP-024 refuses any trivia inside a `ref` type, so the gap is always free of trivia.
- **FC-003:** both sides are tested (a word versus `(`, a declaration modifier versus `ref`).
- **FC-006:** spacing only.
- **FC-010:** two passes under LF and CRLF.
- **FC-013:** no analyzer reports either form.
- **FC-016, FC-027:** every `RefTypeSyntax` parent that compiling code reaches is covered (`03`, plus `/tmp/aud/f3`).
- **FC-028:** the token check has no parent condition.
- **FC-031:** both summaries of `PrefixKeywordSpacingRule` and the changed test summaries describe the new behavior.
- **FC-038 to FC-043:** no precheck change.
- **FC-046:** constant time per token.
- The rest have no surface here (no fix logic, rename, type read, ordering, or column).

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- The two decisions use disjoint left tokens (a label's colon; the `ref`/`readonly` of a `ref` type), so no pair falls under both.
- No pre-existing behavior the change depends on was found to be defective. The one pre-existing defect I found is under #1559's *Follow-up candidates*, and the change neither depends on it nor exposes it.
- Memory: I used no user memory. The memory snapshot held no notes.
