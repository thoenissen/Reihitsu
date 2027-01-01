Role: auditor
Commit: 5643fb7bccea99bfef55fb0b3b4073869adb1161
Verdict: pass, text cleanup

## Scope
Full audit, the run's first. Head 5643fb7bccea99bfef55fb0b3b4073869adb1161, base 80f77a3d0fcd70ba68e05ba8872eccee87d7112f (`git ls-remote` agrees; merged). The diff is what the handovers describe: one condition and its comment in the code fix, RH7004-009 with its ID line, one test class, `sdd/work/`. The worktree was clean.

thoenissen/Reihitsu#2576 is addressed: its input keeps the diagnostic and gets neither the fix nor Fix All, tested under LF and CRLF.

No intended fix, suspected cause, or hoped-for verdict came with the prompt.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs`, summary of `TryCreateChanges` ("which would end up between the parentheses of the header or in front of the embedded statement, where the parser reads it again"); the same reason in `sdd/specs/analyzer/RH7004.md`, RH7004-009, first sentence of `Why:` | FC-031 | – | PR-introduced | Both give one of two places for every withheld text. It is not true for a declaration that is the last statement and whose block closes on the line of the text (`using var o = a;` / `#pragma foo` / `) }`). There, `TryCreateChanges` takes the empty-block path and writes `)`, `{`, `}` in place of the `;`, so the text would end up behind the new block. The same summary says so a few lines above ("the text behind the semicolon stays behind the block"), and `01-skeptic.md` lists the cell as harmless. The refusal itself is right and is tested (`SkippedTextOnTheLineOfTheClosingBraceWithholdsTheFix`). | Limit the reason in both places, for example "which would in most cases end up …"; or drop the places from the comment and leave the reason to RH7004-009 |

Why it is text only: a documentation comment of a private method and a `Why:` paragraph. Neither reaches compiled behavior, diagnostics, or rule metadata, and the condition, the normative text, and the examples stay.

Members of the class, the place of the withheld text in the result: in front of the `;`, in front of a `,`, and inside the initializer hold (between the parentheses); behind the `;` with a statement below, or as the last statement with the `}` on its own line, hold (in front of the `{`); behind the `;` with the `}` on the line of the text fails.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Skipped text withholds the fix | `usingDeclaration.DescendantTrivia()`: leading and trailing trivia of every token from the first through the `;`, lambda blocks and interpolation holes included, without descending into documentation comments or directives | RH7004-009; `PrecheckPhase.FindSkippedText`, the same look for FMT-UNSUP-027 | Same span and boundaries as RH7004-009, same kind test as the precheck | ok |
| The same decision at registration and at application | one call of `TryCreateChanges` in each of `RegisterCodeFixesCoreAsync` and `ApplyCodeFixAsync`; Fix All asks registration per diagnostic | each other | one method | ok |
| The edits: `(` at the declaration, `)` at the `;`, braces around the moved span | the moved span starts at `usingDeclaration.FullSpan.End`, so skipped text behind the `;` lies in the guard's span and text behind a later statement in the moved span | the guard above | no gap between the two spans | ok |
| Refusal for a diagnostic next to skipped text (SHARED-FIX-021) | the one trivia list at the diagnostic's position | the new condition | disjoint: the RH7004 position is on a token | ok |

Run to check the boundary (`scripts/apply-fix.sh RH7004`, LF and CRLF, 129 fixtures; 29 tokens in front of the declaration, directly behind it, between moved statements, and behind the last one; further shapes): no `invalid-result` and no fix that needs a second iteration. 80 runs `fixed`, 26 `no-fix-offered`, 152 `parse-error` (the input itself). Every skipped token that parses behind the declaration (`)`, `]`, `,`, `:`, `=>`, `.`, `in`, `catch`, `finally`, `?`) withholds the fix; the same tokens in the three other places keep it, with a result that compiles. Also held: text in front of a declaration behind an `if` block or on the declaration's own line, behind the enclosing block, between two sections of a moved `switch`, in a moved initializer.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What counts as text the parser skips (a trivia of the kind `SkippedTokensTrivia`) | FMT-UNSUP-027; `PrecheckPhase.FindSkippedText`; `HeaderElementGapUtilities.HoldsSkippedText`; `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`; `ReihitsuCodeFixProviderBase.StandsNextToSkippedText`; the RH3001 code fix; `UsingDirectiveOrderingSafety`; now the RH7004 code fix | The copies agree and differ only in the span they look at. The cleanup is in `squad/deferred/skipped-text-look-copies.md`, and the new place is a candidate in `00-lead.md`. No finding |
| When the RH7004 fix is withheld for it | RH7004-009 and `TryCreateChanges` only | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The nine tests `SkippedText…WithholdsTheFix` outside a lambda | no single fix, diagnostic kept | a registered action, or another set of diagnostics | `SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync`: LF, CRLF, `Diagnose`, `Parse`; checks that the source holds skipped text and compiles in `Diagnose` unless `compiles: false` | adequate |
| `SkippedTextInsideALambdaOfTheInitializerWithholdsTheFix`, `SkippedTextBehindAMovedStatementOfANestedDeclarationWithholdsOnlyTheFixOfTheOuterOne` | every token of the declaration counts, and each declaration is decided on its own | the outer fix offered, or the inner one missing or not compiling | same | adequate |
| `FixAllLeavesADeclarationWithSkippedTextBehindItAsWritten` | Fix All changes nothing | any text change in the document, project, or solution scope | `VerifyFixAllAsync` | adequate |
| `FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText` | the first declaration is kept, the second corrected | another text, a fix for the first declaration, a changed line ending, a fix offered on the result | `Verify` with the kept diagnostic marked, plus raw-text checks | adequate; covers what `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` checks |
| `FixAllCorrectsOnlyTheDeclarationInFrontOfTheOneWithTheSkippedText` | the first corrected, the second kept inside the new block | as above | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | adequate |
| The five tests `SkippedText…KeepsTheFix` and `…MovesWithItsLine` | the other side of the condition, exact text | no fix, or another text | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |
| `DirectiveWordsAndAMalformedReferenceInFrontOfTheDeclarationKeepTheFix`, `…InsideTheInitializerKeepTheFix` | structured trivia does not count | no fix in a documentation mode, as `ContainsSkippedText` would give | `VerifyCodeFixInEveryDocumentationMode` | adequate |
| `GetFixAllScenario` | Fix All over two declarations behind skipped text | another text, or more than one iteration | `BatchCodeFixTestsBase` | adequate |

Visible output (check 10): every withheld case is demanded by the unchanged SHARED-FIX-003, or is a harmless cell of the refused rare class (`sdd/policy.md`, *Code-fix coverage*; decision 1). Every kept fix gives the text it gave before the run. No rule page changed.

## Failure classes dismissed
- FC-001, FC-002, FC-003: traced in *Guard scope*; both sides are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: the diff only adds a refusal. The comment and directive cells next to the `;` are decided by conditions it does not touch and pinned by the tests `01-skeptic.md` names.
- FC-006: the sweep above found no result that does not compile.
- FC-007, FC-008, FC-009: one iteration in every fixed run; withheld declarations stay withheld on the result.
- FC-010 to FC-014, FC-028, FC-029, FC-032: no formatter change, and the fix does not run the formatter.
- FC-015, FC-044: *Policy ownership*; the guard is a look at trivia kinds and models no parser result.
- FC-016: RH3202 and RH3208 run here over skipped text behind and in front of a `;`: the inputs that parse give `no-fix-offered` or no diagnostic. The skeptic ran thirteen other fixes.
- FC-017, FC-033, FC-034, FC-035: *Assertion adequacy*; the issue's input is the reproduction unchanged, and the implementer changed no expected text.
- FC-018, FC-024, FC-025, FC-036, FC-045: no rename, member kind, or type decision.
- FC-022, FC-023: the condition reads trivia kinds, never text.
- FC-026: `IndexOf` and the node decide, unchanged.
- FC-027: nested declarations and lambda blocks are tested; `await using` and several declarators too.
- FC-030: no edit is widened.
- FC-037: not claimed as a text-only change.
- FC-038 to FC-043: no shape is declared, no precheck changed, and the guard serves a fix that does not go through the formatter.
- FC-046: `DescendantTrivia` is one linear, iterative walk of the declaration; `SplitsDirectivePair` already walks the whole root for the same diagnostic.

## Architecture findings
_None._

## Hints
- The skeptic's siblings RH3002, RH3205, RH3206, RH3207, RH3209, and RH3210 stay without a statement: my member-level fixtures with skipped text behind or in front of a `;` are all `parse-error`, so nothing is shown for or against them.

## Follow-up candidates
_None new._ The two in `00-lead.md` stand.
