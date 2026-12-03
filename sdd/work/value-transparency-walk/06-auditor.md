Role: auditor
Commit: 45eeef26e41335e360fee7f9f3b1bfb843f65f1f
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `45eeef2` (`claude/sharp-clarke-0y97fz`, clean tree). Base `origin/main` = `2cd52bd`, which matches the prompt, and `git merge-base --is-ancestor` confirms it is merged.
- This is a full audit, the run's first.
- The diff matches handovers 01–05:
  - four production files: the new `Core/ValueTransparencyUtilities.cs`, `Base/EqualityComparerArgumentUtilities.cs`, `Core/DebugMessageTextAnalysisUtilities.cs`, and the RH1001 analyzer;
  - four test classes, with additions only (`git diff … -- tests | grep '^-[^-]'` finds 0 removed lines);
  - `sdd/work/`.
- No `src/` or `tests/` change since the implementer's `921789b`, so the implementer's test runs and the cleaner's build stand.
- `scripts/lane-check.sh bug-fix`: confirmed.
- I checked that the four moved members (`SkipTransparentWrappers`, `GetOutermostTransparentWrapper`, `DoValueBranchesSatisfy`, `GetTransparentOperand`) are byte-identical to their removed originals. I compared the sorted removed and added lines, and the only differences are the call-site prefixes and the class/namespace header.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests.cs`: `VerifyDeclarationWithBranchThatNeverProducesAValueIsReported`, `VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported` | – (requirement tagging, `sdd/README.md` line 77) | – | PR-introduced | Both tests carry `[Requirement("RH1001-003")]`, but RH1001-003 does not decide their inputs. Its coverage sentence leaves "a `switch` expression … whose arms are all `throw` expressions" unspecified, which is exactly cell `a` of the second test. The other cells are the same form chosen by a constant condition (cell `b`), or a conditional or `switch` that has such a form as a branch or arm (all four cells of the first test). Those are in neither list of RH1001-003. The expected values come from maintainer answer B (characterization), not from the requirement. The tag counts them as coverage of RH1001-003. The RH1002 counterparts (`VerifyBranchOrArmThatNeverProducesAValueIsNotReported`, `VerifyArgumentThatNeverProducesAValueIsNotReported`) are correctly untagged for the same reason, so the two classes disagree. RH1001-003 keeps 9 other tagged tests. | Drop the `RH1001-003` tag from both tests, as the RH1002 counterparts do. |
| 2 | low | `sdd/specs/shared/diagnostics.md` header `Code owners`; index row in `sdd/specs/README.md` | – (spec header, `sdd/README.md` line 49) | – | new mechanism | `ValueTransparencyUtilities` is a new type whose only behavior is SHARED-DIAG-005. `sdd/README.md` says "a type that implements shared behavior [belongs] to that shared spec … a type whose behavior a spec specifies belongs to that spec", and that only a type whose behavior no spec specifies is a general-purpose utility. The spec still lists only `DiagnosticAnalyzerBase` and `PartialMemberUtilities`, so the index does not lead from SHARED-DIAG-005 to its one owner in code. `PartialMemberUtilities` is the precedent: a utility that implements a SHARED-DIAG requirement and is listed. `SpecStructureTests` does not catch the omission, because it checks only that listed owners exist and are listed once. The spec checker's check 4 read the requirement and not the spec header. This finding is text only (spec metadata). | Add `ValueTransparencyUtilities` to the `Code owners` of `shared/diagnostics.md` and to its row in `sdd/specs/README.md` (spec author). |

Neither finding reaches compiled product behavior or a diagnostic. Finding 1 changes a test attribute, which is code, so the verdict is `findings` and not `pass, text cleanup`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A branch or arm produces no value (`throw`) | `DoValueBranchesSatisfy`: `getSyntax(branch)` after `SkipTransparentWrappers`, tested for `ThrowExpressionSyntax`. Debug path: `WhenTrue`/`WhenFalse` and `arm.Expression`. RH1001: the same syntax. RH1002 and the comparer walk: `branch.Syntax` of the reachable branch operation | Old Debug `Classify`: `SkipTransparentWrappers` then `is ThrowExpressionSyntax` → `null`, then `Combine` skipped it | Same span (the branch expression after the wrappers) and same test. A wrapped `throw` does not compile (CS8115, `01-skeptic.md`) | holds |
| A conditional or `switch` without any value branch, as a branch or arm | Debug: `IsMessageWithoutText` recursion → `DoValueBranchesSatisfy` → `false` (has text). Comparer walks: `false` (not null-like / not default / not custom-free). RH1001: `false` (no custom comparer) | SHARED-DEBUG-003 (recursive "as if it were the message argument"); answer B | All three walks now give "a value the rule cannot judge" at every depth. I traced the axes the skeptic listed (outer conditional or `switch`; inner all-throw `switch`, both-throw conditional, or two levels deep; no wrapper, parentheses, or `!`; constant or not) and a zero-arm `switch` (`x switch { }` compiles, checked with `scripts/compile-fixture.sh`). Every cell gives `hasValueBranch == false` → `false` | holds |
| Top-level message: a constant decides first | `GetConstantValue` on the expression after its wrappers, before the conditional or `switch` dispatch | Old `Classify`: the `throw` check came before the constant check | A `throw` has no constant value, so swapping the order changes no input. A top-level `throw` message does not compile | holds |
| Constant condition is not followed in the Debug path | Debug conditional branch list is always `[WhenTrue, WhenFalse]` | RH1001 (syntax) and `GetReachableBranches` (operations) follow it, under SHARED-EQUAL-002 and RH1001-003 | Intended difference (SHARED-DEBUG-003, lead decision 2). Pinned by `VerifyConditionalWithConstantConditionAndOneBranchWithTextIsNotReported` | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| SHARED-DIAG-005 wrapper skip (parentheses, `!`) | `rg "SuppressNullableWarningExpression\|ThrowExpressionSyntax" src/Reihitsu.Analyzer src/Reihitsu.Core src/Reihitsu.Analyzer.CodeFixes`: `ValueTransparencyUtilities.GetTransparentOperand` is the only value-judging owner. The other hits are `FluentChain` and `AttachedPartGapUtilities` (layout), RH3002 and its type-argument utilities (parentheses necessity), RH5116 (layout), `FluentChainAnalyzerBase`, and `GetOnlyMemberExpressionBodyRewriteUtilities` (rewrite). The `ParenthesizedExpressionSyntax` hits in RH1003 (concatenation segments), RH3106, and `CognitiveComplexityWalker` judge no value. RH2001 departs on purpose (RH2001 spec) | one owner |
| SHARED-DIAG-005 `throw` branch / no-value result | `DoValueBranchesSatisfy` in `ValueTransparencyUtilities`; callers are `EqualityComparerArgumentUtilities` (3 operation walks), RH1001 (2), and `DebugMessageTextAnalysisUtilities` (2). `Classify`, `Combine`, and `ClassifySwitchExpression` are gone | one owner |
| Constant-condition branch selection (SHARED-EQUAL-002, RH1001-003; not changed) | RH1001 `HasExplicitEqualityComparerInitializer` (syntax); `EqualityComparerArgumentUtilities.GetReachableBranches` (operations) | Two owners, pre-existing and unchanged by the diff. They agree (both pick `WhenTrue`/`WhenFalse` on a constant `bool`). Lead decision 6. See *Hints* |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH2006 `VerifyConditionalWithBranchThatNeverProducesAValueIsNotReported`, `VerifySwitchWithArmThatIsSwitchWithoutValueIsNotReported`, `VerifySwitchWithArmThatIsConditionalWithoutValueIsNotReported`, `VerifyBranchThatNeverProducesAValueBehindNullForgivingOperatorIsNotReported`, `VerifyBranchThatNeverProducesAValueTwoLevelsDeepIsNotReported`, `VerifyBranchThatNeverProducesAValueIsNotReportedInEveryArgumentForm`; RH2007 `VerifyConditionalWithBranchThatNeverProducesAValueIsNotReported` | A nested no-value conditional or `switch` counts as having text (SHARED-DEBUG-003; answer B) | Any RH2006/RH2007 diagnostic. These 7 failed before the fix (02, 03) | `Verify(source)`: the verifier fails on any unexpected diagnostic, compiler errors included | adequate |
| RH2006 / RH2007 `VerifyNestedConditionalWithThrowBranchAndBranchWithoutTextIsReported` | Other side of the boundary: a nested conditional or `switch` with one `throw` and one no-text branch is judged by that branch (FC-003) | A missing diagnostic or one at another location | `Diagnostics(id, MessageFormat, n)` with `{\|#n:…\|}` markup: exact location and message | adequate |
| RH2006 `VerifyConditionalWithConstantConditionAndOneBranchWithTextIsNotReported` | The constant condition stays out of the Debug path | A diagnostic on `true ? "" : message` | `Verify(source)` | adequate |
| RH2006 `VerifyCastOfStringEmptyIsNotReported` | The cast stays out of the Debug path | A diagnostic | `Verify(source)` | adequate (tag: see *Hints*) |
| RH1002 `VerifyBranchOrArmThatNeverProducesAValueIsNotReported`, `VerifyBranchThatNeverProducesAValueBehindNullForgivingOperatorOrTwoLevelsDeepIsNotReported`, `VerifyArgumentThatNeverProducesAValueIsNotReported`; RH1001 `VerifyCreationWithComparerBranchThatNeverProducesAValueIsNotReported` | Comparer walks keep "cannot judge" → custom (answer B; unspecified by SHARED-EQUAL-002) | A diagnostic. The control that RH1002 reports `Distinct(null-like)` is `RH1002…VerifyArgumentThatCanOnlyProduceNullOrThrowIsNotCustom` | `Verify(source)` | adequate |
| RH1001 `VerifyDeclarationWithBranchThatNeverProducesAValueIsReported`, `VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported` | Initial-value walk keeps "cannot judge" → declared type stays reported (answer B) | A missing diagnostic on any `S` marker | `Diagnostics(id, MessageFormat, 4 / 2)` with markup | adequate assertion; wrong tag (finding 1) |

Check 10 (visible output): every expected value the diff adds is decided in one of two ways:

- **Demanded by an unchanged requirement.** SHARED-DEBUG-003 decides the RH2006/RH2007 nested cells, the both-sides cells, and the constant-condition cells. SHARED-DEBUG-001 decides the cast cell: a value not known at compile time that SHARED-DEBUG-002 and -003 do not name has text.
- **Covered by maintainer answer B in `00-lead.md`.** This covers the RH1001/RH1002 nested cells ("stay as today"). It also covers their top-level and constant-condition cells. Those keep today's output, and question 1 presented them as the model of reading B ("as it is today when it is the whole argument … the same way at every depth").

No rule page changes.

## Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020, FC-021 — no edit of tokens or trivia. The change judges values in four analyzers and rewrites nothing.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036 — no rewrite and no rename. `string.Empty` is resolved by symbol, unchanged.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — RH1001, RH1002, RH2006, and RH2007 have no code-fix provider (specs: `Code fix: None`; none under `src/Reihitsu.Analyzer.CodeFixes/Rules`).
- FC-010, FC-011, FC-012, FC-028 — the formatter is not touched.
- FC-013, FC-014 — the rules judge values, not layout or a form a formatter phase rewrites.
- FC-038–FC-042 — no unsupported shape is declared or checked.
- FC-001, FC-002 — the guard spans agree (*Guard scope*). The qualifier "a branch that produces a value" is the explicit `hasValueBranch` condition.
- FC-003 — both sides of the nested boundary are tested (reported / not reported pairs above), as is the top-level side (existing tests named in 01).
- FC-015, FC-016 — checked under *Policy ownership*. SHARED-DIAG-005 has one owner. The constant-condition duplication is a different, unchanged policy.
- FC-027 — the defect class itself. I traced every axis of the skeptic's matrix plus the zero-arm `switch`; all hold (*Guard scope*).
- FC-017 — every new test asserts exact locations, or zero diagnostics through the verifier.
- FC-031 — the three changed summaries (`EqualityComparerArgumentUtilities` class, `IsMessageWithoutText`, the two RH1001 summaries) describe the new code. The comparer-walk method summaries ("throw branch … is skipped") stay accurate. There is no `TODO`, no commented-out code, and no tracker number in the diff.
- FC-032 — no `src`/`tests` change after the implementer's runs at `921789b`.
- FC-033 — the walks read no line endings or layout. Analyzer is the only surface.
- FC-034 — the reproduction tests are the skeptic's probed shapes M1–M4 verbatim in structure.
- FC-035 — the expected values come from SHARED-DEBUG-003 and answer B. 7 tests failed before the fix.
- FC-037 — no text-only claim.
- FC-044 — no modelling. The constant check reads `GetConstantValue`.
- Check 11 does not apply: the production delta is a net deletion (−87 lines) and serves no rare input class.

## Architecture findings
_None._ The run is the structural change the skeptic reported: SHARED-DIAG-005 now has one owner in code (`ValueTransparencyUtilities`). The issue's "three copies" were two at base (`01-skeptic.md`), and both now call that owner.

## Hints
- `VerifyCastOfStringEmptyIsNotReported` (RH2006) carries no tag. 01 and 02 call it unspecified, but I read SHARED-DEBUG-001 as deciding it: "A message whose value is not known at compile time MUST be treated as having text, except the forms SHARED-DEBUG-002 and SHARED-DEBUG-003 name". `(string)string.Empty` is not a constant and is none of the forms SHARED-DEBUG-002 lists (spellings, parentheses, `!`). A `SHARED-DEBUG-001` tag would fit. I am not certain this is the intended reading, so this is not a finding.
- A nested zero-arm `switch` (`flag ? (x switch { }) : ""`, which compiles, with CS8509) moves together with the all-throw cells: it was reported before and is not reported now. That is consistent with SHARED-DEBUG-003 ("every one is a `throw` expression" holds vacuously) and answer B. It is untested; the shape is rare and takes the same code path as the tested cells.
- `IsMessageWithoutText` now allocates a closure (capturing `semanticModel` and `cancellationToken`) on every call, even for a constant message, plus a two-element collection for a conditional. The old code allocated nothing. This is negligible per `Debug.Assert`/`Debug.Fail` call; I note it only for completeness.
- Constant-condition branch selection is stated twice: RH1001 on syntax, `GetReachableBranches` on operations. Parity holds today. Sharing it would need the syntax/operation bridge that lead decision 4 rejected, and lead decision 6 keeps it. I am not proposing it as a follow-up.

## Follow-up candidates
_None._
