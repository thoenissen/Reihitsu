Role: auditor
Commit: a6c9b1d0ebd8bfb572e4c4929cdc0c9e31858014
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head `a6c9b1d` against `origin/main` `82ad10a` (`git ls-remote origin refs/heads/main` gives the same SHA; it is an ancestor of the head). The checkout is the head, and the tree is clean. The diff matches the handovers:
- three production files: `SwitchCaseBraceRewriter.cs`, plus `SwitchCaseBracePhase.cs` and `SwitchExpressionContributor.cs`, which are text-only;
- two test files;
- the non-goal in `sdd/specs/formatter/switch-case-braces.md`;
- the `SwitchCaseBracePhase` row in `sdd/formatter-architecture.md`;
- the change doc;
- the run folder.

Evidence:
- `scripts/verify-text-only.sh --base 82ad10a… --head a6c9b1d…` gives `TEXT-ONLY PROOF: FAIL — base=82ad10a head=a6c9b1d — 3 of 15 changed file(s) carry compiled behavior`. The behavioral files are the rewriter and the two test files. `SwitchCaseBracePhase.cs` and `SwitchExpressionContributor.cs` are text-only (documentation trivia), which settles FC-037 for them.
- `scripts/lane-check.sh behavior-change` gives `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

I ran no build and no tests. I used the cleaner's Release build (0 warnings) and the roles' focused results, because no finding depends on a test run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs`, `BuildSection` summary (new text); `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/SwitchCaseBracePhase.cs`, summary line 2 (kept as it was in a summary the diff rewrites) | FC-031 | – | PR-introduced | **`BuildSection`.** The new summary says "a fall-through or `break`-only section stays as written, every other section gets braces". `BuildSection` hands every other section to `AddBraces`, which returns some of them unchanged: a section that already starts with a block (FMT-SWITCH-009), and a section that `SectionCarriesDirectives` matches. Example: in a switch with a multi-line section, `case 1:` / `#if DEBUG` / `A();` / `#endif` / `B();` / `break;` stays unbraced. **Phase summary.** The second line, "If any section in a switch statement is multi-line, all sections get braces", is false in the same way. It is also false for fall-through and `break`-only sections, and for a switch that `HasCrossSectionGotoTarget` or `HasCrossSectionLocalUse` keeps as written. Members that hold: the rewriter class summary, which says "when any section is multi-line" and does not claim "all"; the `BuildSections` summary; the inline comment in `VisitSwitchStatement`; and the phase summary's lines 1 and 3. This finding is text-only. Both places are documentation trivia (the proof above classes `SwitchCaseBracePhase.cs` as text-only), so it cannot reach compiled behavior, diagnostics, or rule metadata. | Reword both summaries so they do not claim "every"/"all": for example, "every other section is braced by `AddBraces`, which keeps an existing block and a directive-bearing section as written". For the phase, name the exceptions or say "sections get braces, except where a guard keeps the switch or a section as written". |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Leave the switch as written when no section is multi-line (`VisitSwitchStatement`, early return moved ahead of the cross-section checks) | `HasAnyMultiLineSection(sections)` over the visited switch's sections. This predicate is unchanged. Before the change, the cross-section checks ran only under `anyMultiLine`, so moving the return in front of them is equivalent. | Before the change, the same predicate sent the switch to `RemoveBraces`. That only changed a section whose first statement is a block with `{` and `}` on one line. | Equivalent on every input except a single-line section block. That input is now kept instead of unbraced. | holds |
| A single-line section block never reaches the phase (the premise behind the removal) | `LineBreakBlockRewriter.VisitSwitchSection` → `BracePlacer.NormalizeContainedBlock`, which places a break before `{`, after `{` (`EnsureFirstContentOnNewLine`), and before `}`. `FormattingPipeline.CreatePhases` runs `LineBreakPhase` immediately before `SwitchCaseBracePhase`, and no other caller of the rewriter exists (`rg SwitchCaseBrace(Phase\|Rewriter) src`). | The pre-C# 11 interpolation skip: `SingleLineInterpolationUtilities.Annotate` (line-break phase) and `SwitchCaseBraceRewriter.VisitSwitchStatement` both call `StringInterpolationUtilities.IsInsideSingleLineInterpolation`. Kept parts: `KeptParts.IsKeptNode` on the outermost nodes of a part, through `KeptPartSkippingRewriter.Visit`. | The interpolation predicate is the same one in both phases. For kept parts I traced every code fix that builds parts, including those the skeptic did not list: RH5403 and RH5417 statement parts, and the RH5403/RH5110 token runs that start behind a token. The only token run a section's block can lie in is the run behind an own block's `}`, as in `if (a) { … } else switch …`, and that run covers the whole `else` clause, which is annotated as kept. Any other part that holds a section's block either holds its whole switch or is that switch's own section block (RH5403 statement parts). A part that holds the whole switch is kept, so the rewriter skips it. RH5403 does not report a section's block, because `StatementBlockParentPolicy.IsCovered` excludes a `SwitchSection` parent. | holds; no caller reaches a single-line section block |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a switch has a multi-line section | `SwitchCaseBraceRewriter.HasAnyMultiLineSection` (one declaration, one call) | one owner |
| The comment and directive guard on brace tokens | Removed: `rg "RemoveBraces\|BraceTokensCarryCommentsOrDirectives\|BraceTriviaCarriesCommentOrDirective"` outside `sdd/work` and `sdd/changes` finds nothing, including in `sdd/formatter-architecture.md` | no owner left; none needed |
| Brace removal as a non-goal | `sdd/specs/formatter/switch-case-braces.md` non-goal; `SwitchCaseBracePhase` summary ("braces are never removed"); the inline comment in `VisitSwitchStatement`; the change doc. Searching `rg -i "unbrace\|remov\w* braces\|braces are removed"` over the specs, `sdd/formatter-architecture.md`, `documentation`, `squad/deferred`, and `src/Reihitsu.Formatter` finds no statement that contradicts it. | consistent |
| Which anchor switch-expression braces align to | FMT-INDENT-027; the `SwitchExpressionContributor` summary (now "first token of the governing expression"; the code uses `GoverningExpression.GetFirstToken()`) | consistent |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SwitchCaseBraceRewriterTests.LeavesSingleLineBlockUnchangedWhenNoSectionIsMultiLine` | The phase never removes braces: a switch without a multi-line section comes back byte-identical, with a single-line section block in it | Any change of the text, for example braces stripped to `DoWork();` (the old path) | `ApplyPhase` (phase in isolation); `Assert.AreEqual(input, actual)`, an exact match | adequate. It is untagged by design, because the input is unreachable through every caller; `sdd/policy.md`, *Supported inputs*, allows a direct call. |
| `SwitchCaseBraceRewriterTests.PreservesMultiLineBlocksOfSingleStatementSections` (rename only; body unchanged) | Multi-line section blocks are kept | A block removed, which lowers the `{` count below 5 | `CountOccurrences(actual, "{") == 5` | adequate for the claim in its name (preservation). The count assertion was there before this change and is unchanged; see *Hints*. |
| `IndentationTests.SwitchExpressionArmsRemainAlignedWithGoverningExpression` (rename and summary only; tags, input, and expected unchanged) | FMT-INDENT-027 and FMT-INDENT-019 | A column differs from the expected text | `AssertRuleResult`, exact output | adequate |

## Failure classes dismissed
- FC-001, FC-002, FC-003: the only changed guard is the early return, which is equivalent (see *Guard scope*). The removed branch has no boundary left. The new test pins the no-multi-line side, and the existing FMT-SWITCH tests pin the multi-line side.
- FC-004, FC-005, FC-019, FC-020, FC-021: the change removes a rewrite that dropped brace tokens and adds no edit. No gap is joined, collapsed, or moved, and the trivia matrices have no edit to apply to.
- FC-006, FC-022 to FC-026, FC-029, FC-036, FC-045: no rewrite of syntax is added or changed. FC-036: the only renames are private test methods, so no rename reaches `nameof`, reflection, or public API.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix or analyzer is touched. Code fixes reach this phase only through the pipeline, where the removed path was unreachable (*Guard scope*).
- FC-010, FC-011, FC-012: the phase now returns its input in more cases and never in fewer, so it adds no non-idempotent edit and no loop, and no neighboring phase is affected.
- FC-013, FC-014: no rule and no formatter-owned concern is added or changed.
- FC-015, FC-016: see *Policy ownership*; nothing has a second owner.
- FC-027, FC-028: the entry points `FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, and whole-document formatting all run `LineBreakPhase` before `SwitchCaseBracePhase`. A target root that is a section's block or a switch section is never visited by `VisitSwitchStatement`, so the root-first-token exception of `TokenGapNormalizer` cannot produce the shape.
- FC-017: see *Assertion adequacy*.
- FC-031: reported as #1. Every other changed summary and comment holds against its code: the rewriter class summary, `BuildSections`, the `VisitSwitchStatement` inline comment, phase summary lines 1 and 3, `SwitchExpressionContributor`, and the renamed tests' summaries.
- FC-032: no result was taken over across a compiled change for a verdict. The skeptic's probe ran on the old tree, and the validator's default run on this head is still to come.
- FC-033, FC-034, FC-035: there is no bug reproduction. The new test's expected value is its own input, which no patched code produced.
- FC-037: the text-only claims rest on `scripts/verify-text-only.sh` (*Scope*), not on `grep`.
- FC-038 to FC-042: no shape is declared unsupported, and the precheck is untouched. The deleted guard belonged to the dead path, not to a declared shape.
- FC-044: nothing new is modelled. The change removes code.
- FC-046: no walk, recursion, or per-node Roslyn call is added. The early return only shortens work.

## Architecture findings
_None._ The removed path handled a state that the earlier line-break phase rules out. Removing it takes a decision away from the brace phase and duplicates nothing. The phase-ownership row is a pinned index, which `PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` enforces, not a second statement of a rule.

Checks 9 to 11:
- **9 (scope):** every edit lies within thoenissen/Reihitsu#950. The issue requirements are addressed: the path, the guard, and the stale summaries are removed; the three isolated tests are replaced; the non-goal is kept and reworded; the `SwitchExpressionContributor` summary is corrected and the regression test renamed; FMT-SWITCH-008 and FMT-INDENT-027 are unchanged.
- **10 (visible output):** no test of a visible surface changes an expected value. The new test asserts an isolated phase on an input no caller produces, and the renamed regression test keeps its input and expected text. No rule page is touched.
- **11 (cost of special cases):** the diff deletes a special case and adds none.

## Hints
- The local `switchColumn` in `SwitchExpressionContributor.Contribute` holds the column of the governing expression's first token. The implementer kept the name so the file stays text-only. A rename such as `anchorColumn` would match the corrected summary. It is naming only and not a finding.
- `PreservesMultiLineBlocksOfSingleStatementSections` asserts a `{` count rather than exact output. The assertion predates this change and is unchanged, and it is strong enough for the "preserved" claim in the name.
- The phase-level test `LeavesSingleLineBlockUnchangedWhenNoSectionIsMultiLine` pins an input no caller produces. That is legitimate (`sdd/policy.md`, *Supported inputs*, last bullet), and it guards against a path like the old one coming back.

## Follow-up candidates
_None._
