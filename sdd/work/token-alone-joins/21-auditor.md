Role: auditor
Commit: 83da0e367fb25f4bd95a2437fc1f3b1c2c85e4e5
Verdict: #2103: pass; #2104: pass; #2108: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## Scope

Repair delta, audit of repair round 1 only: `388453a..83da0e3` (the commits after the first audit's handover; the first audit was of `cffd441`, `15-auditor.md`). State verified: the checkout is `83da0e3`; `git ls-remote origin refs/heads/main` and `origin/main` are `9d2887a4c4f863071ac494aba78564f4571a0fbb`, an ancestor of HEAD (merged). The diff is what 16–20 describe: production `PatternLineStartUtilities.cs` (new `StartsSlicePattern`, read by `KeepsOpeningDelimiterOnItsLine`), `ContinuationJoinRewriter.cs` (`JoinedGap.SpreadOrSlice` reads `StartsOwnLine`), comment-only edits in `LineBreakInitializerRewriter.cs`, `JoinedGap.cs`, `JoinedGapUtilities.cs`; spec FMT-BREAK-022 and FMT-BREAK-072 (reach of the slice exception, new example); the change doc's Decisions; 9 tests in `SpreadAndSliceJoinTests`, 3 in `DeclarationSemicolonJoinTests`. The repair stays inside the surface of findings #1–#4 and adds no requirement ID; scope did not grow, so no full audit. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

Fixtures under `/tmp/aud21/` (outside the repository), run with `scripts/format.sh` (twice), `scripts/trace.sh`, `scripts/apply-fix.sh --diagnostics-only`, and `scripts/compile-fixture.sh`. No `scripts/build.sh` or `scripts/test.sh` run: the implementer's focused results (19/19, 398/398, architecture 331/331) and the cleaner's Release build stand, and the cleaner's later change is proven text-only (`TEXT-ONLY PROOF: PASS — base=4a01b89`).

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every failing member the finding listed (`.. {…} or null`, `.. {…} and not null`, `.. {…} or {…}`, each behind `is`, in a `case` label's list pattern, and in a switch-expression arm) is now pinned with `AssertRuleResult`, whose per-phase check is FMT-PIPE-027; the holding members it named (direct pattern, parenthesized left operand, `.. not⏎{`) are pinned beside them. Probed further members below; all hold. |
| 2 | closed | `DeclarationSemicolonJoinTests` covers the kept method expression body's `;` on both sides (FMT-STRUCT-025 and FMT-STRUCT-007 kept bodies; a directive in front of the `;`). Statically, nothing else joins that `;`: `ContinuationJoinRewriter.IsJoinedGap` maps `ExpressionBodySemicolon` to `false`, so removing the branch of `DeclarationSemicolonLineBreakRewriter` line 77 fails the first two tests, as the test implementer's mutation run reported. |
| 3 | closed | `JoinedGapUtilities` class summary now says the expression-body `;` gap is the one "the formatter keeps (FMT-BREAK-009), which the precheck refuses as well". |
| 4 | closed | `JoinedGap.DirectiveHeadKeyword` summary writes `<c>global using</c>` on one line. |

## thoenissen/Reihitsu#2103

Nothing in the repair reaches it beyond finding #4's comment, which is closed (table above).

### Findings
_None._

### Guard scope
_N/A — no guard of #2103 changed in the repair._

### Policy ownership
_N/A — no policy of #2103 changed in the repair._

### Assertion adequacy
_N/A — no test of #2103 added or changed in the repair._

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2104

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a brace or parenthesis is the first token of a slice's pattern (`StartsSlicePattern`: up through `BinaryPatternSyntax` parents while the node is their `Left`, then `Parent is SlicePatternSyntax`) | the pattern's ancestors up to the slice | `ContinuationJoinRewriter.IsJoinedGap` for `SpreadOrSlice` now reads `StartsOwnLine` → `KeepsOpeningDelimiterOnItsLine` → `StartsSlicePattern`; `LineBreakInitializerRewriter.VisitRecursivePattern`/`VisitParenthesizedPattern` read `KeepsOpeningDelimiterOnItsLine` before the rewrite | One predicate for both rewriters. Completeness against "first token": among Roslyn's pattern nodes only a binary pattern's left operand shares its parent's first token (unary starts with `not`, parenthesized with `(`, recursive with a type, `(` or `{`, list with `[`, relational with its operator, type/declaration/var/constant/discard with their own token), so the walk reaches exactly the patterns whose first token is the slice's first token, and the spec's reach (FMT-BREAK-022, FMT-BREAK-072) states the same | holds |
| The same predicate where a right operand's first token is asked (`BinaryOperatorLineBreakRewriter.NormalizePatternChain`, line 222, possibly on a rebuilt chain without a parent) | right operand's first token | the walk stops at once on a `Right` operand, and on a parentless rebuilt chain it ends at the chain; both answer `false`, as before the repair | Agree; `null or {…} and not []` (`{` is the left of an `and` that is the `or`'s right) answers `false` | holds |
| `StartsSlicePattern` vs `IsIntroducedByCaseLabel` | left operands only vs every operand of `and`/`or`/`not` | the reaches differ as FMT-BREAK-022 now states both; a slice is inside a list pattern, so no pattern is both | Agree with the spec | holds |
| Node-level root (decision 19) | `StartsSlicePattern` reads no `RootConstruct` | `rg` of the code fixes: only RH5306 formats a pattern-holding node, and its target is the list pattern, which holds the slice and its parent; RH3006 and RH3001 do not call the formatter | not reached (`sdd/policy.md`, *Supported inputs*) | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which pattern delimiter keeps the slice's `..` line (FMT-BREAK-022's slice exception) | `rg -n SlicePattern src`: `PatternLineStartUtilities.StartsSlicePattern` (the reach) and `JoinedGapUtilities.GetGap` line 293 (which gap is `SpreadOrSlice`, a different decision). Readers of the predicate: `ContinuationJoinRewriter` (`IsPattern`, `PatternCombinator`, `SpreadOrSlice`), `LineBreakInitializerRewriter` (two visits), `BinaryOperatorLineBreakRewriter` line 222 | one owner; audit 1's architecture finding (two deciders of one brace) is removed |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleBraceOfTheLeftOperandOfASlicesOrPatternJoinsAndTheBraceBehindNotKeepsItsLine`, `BraceOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator`, `…OfANestedLeftOperandJoins…`, `…InACaseLabel`, `…InASwitchExpressionArm`, `BraceOfTheRightOperandOfASlicesOrPatternStartsItsOwnLine` | exact output; no phase alone changes it | `..{` written by the line-break phase alone (audit 1's counterexample), another text, LF/CRLF difference, a second pass changing it | `AssertRuleResult` (exact, LF and CRLF, second pass, each phase alone) | adequate; the per-phase check is the observation finding #1 needed |
| `BraceOfTheRightOperandBehindNullOrStartsItsOwnLine`, `BraceInsideASlicesParenthesizedPatternStartsItsOwnLine`, `ParenthesisOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator` | the walk's stops (right operand, parenthesized pattern) and the `(` left operand | a brace joined where the walk must stop, or `..(` not tight | `AssertRuleResult` | adequate; both sides of the boundary (FC-003) |

Spec example of FMT-BREAK-072 compiled (`scripts/compile-fixture.sh /tmp/aud21/cx`: `1 compiled, 0 with errors`), which 16-spec-author.md left open.

### Further members probed (`/tmp/aud21/a.orig` → `a.cs`, CRLF copy `b.cs`)

Slice's `or` pattern inside a property pattern's list subpattern (`p is { Q: [1, ..⏎{…} or null] }`); a designated left operand (`.. {…} x and not null`); a mixed chain whose left operand is an `and` (`.. {…} and not null or []`); a parenthesized left operand of `or` followed by another element (`..(⏎not null) or [], 2`); a brace as the last right operand of a chain (`.. null or [] or⏎{`). Formatted once, a second run changes nothing (`Formatted 0 of 2`), the CRLF output equals the LF output, `scripts/trace.sh` on both outputs: `Stable after pass 1 (0 phase changes observed)`. `scripts/apply-fix.sh --diagnostics-only` for RH5306, RH5305, RH5303, RH6003 on the output: 0 diagnostics under LF and CRLF. Every left-operand brace stays `.. {`, every right-operand and in-parentheses brace starts its own line, as FMT-BREAK-022 states.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ Decision 16's structure is carried out: one predicate, read by both rewriters.

### Hints
- The new `SpreadOrSlice => StartsOwnLine(…) == false` condition evaluates `false` on no tree today (the token behind a slice's `..` is always its pattern's first token, which `StartsSlicePattern` accepts); 18-implementer.md says so. It is decision 16's single reading, so a later change of the reach keeps the two rewriters consistent; not a dead branch to remove.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2108

### Findings
_None._

### Guard scope
_N/A — no guard changed in the repair; `DeclarationSemicolonLineBreakRewriter`'s `ExpressionBodySemicolon` branch is unchanged and now tested (finding #2)._

### Policy ownership
_N/A — no policy of #2108 changed in the repair._

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SemicolonBehindTheKeptExpressionBodyOfAnAsyncMethodOfAnUnknownTaskTypeJoins` (aliases, blank line, multi-line expression, custom task type, arrow under a constraint clause) | the `;` behind a FMT-STRUCT-025 kept body joins | the `;` kept on its own line (the branch removed), another text | `AssertRuleResult` | adequate |
| `SemicolonBehindAnExpressionBodyKeptForAConditionalGroupJoins` (method, constructor, finalizer, operator, conversion operator) | the `;` behind a FMT-STRUCT-007 kept body joins in the compiled branch; the disabled `;` untouched | as above; a disabled-text change | `AssertRuleResult` | adequate; covers the member kinds FC-025 lists that the formatter can keep |
| `DirectiveInFrontOfTheSemicolonOfAKeptExpressionBodyKeepsItBelow` | no join across a directive and disabled text (answer 8A) | the `;` moved above `#endif` | `AssertRuleResult` (unchanged) | adequate; the other side of the boundary (FC-003) |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
- The two documentation lines the cleaner rewrote are 215 characters (`JoinedGapUtilities.cs`, class summary) and 208 characters (`JoinedGap.cs`, `DirectiveHeadKeyword`), while the rest of each block wraps near 128. No rule or build check enforces a width, and `rg` finds 172 documentation lines over 150 characters elsewhere in `src`; style only.

### Follow-up candidates
_None._

## Whole run

### Visible output is decided (check 10)

Every expected value the repair adds follows a recorded decision or an unchanged requirement: the left-operand cells (`.. {`, `..(`) follow decision 16 (answered pattern of 12B, recorded in `00-lead.md` and the change doc's Decisions); the right-operand, `not`, and in-parentheses cells (brace on its own line) follow FMT-BREAK-022's unchanged main statement and FMT-BREAK-017/FMT-BREAK-041; the kept-body `;` joins follow answer 7A (FMT-BREAK-009), and the `;` below a directive follows answer 8A. No rule page changed. No undecided output.

### Other checks

- Check 1: FMT-BREAK-022 and FMT-BREAK-072 as amended hold in the code for every listed cell and the probed members; finding #2's FMT-BREAK-009 bullet is tested.
- Check 8: the changed summaries and inline comments (`PatternLineStartUtilities` class and methods, `ContinuationJoinRewriter` remarks and `IsJoinedGap`, the two `LineBreakInitializerRewriter` comments, `JoinedGap`, `JoinedGapUtilities`) describe the new code; no `TODO`, no commented-out code, no tracker number.
- Check 9: lane check above; no edit outside findings #1–#4.
- Check 11: `StartsSlicePattern` is about 10 lines on ordinary pattern code (decision 16) and replaces a narrower test; no special case added.

### Failure classes dismissed

- FC-001, FC-002 — the predicate's span is exactly "first token of the slice's pattern", which the spec now states; see the guard-scope table.
- FC-003 — both sides of the walk's stops and of the kept-body `;` are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021, FC-040 — the repair changes no trivia handling; the gap behind `..` stays refused for comments and directives (FMT-UNSUP-017), and the directive boundary at the kept body's `;` is tested.
- FC-006, FC-022, FC-023, FC-026 — no new separator or token re-resolution; the join writes the same separator as before.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — no code fix changed.
- FC-010, FC-012 — closed by the repair (finding #1); trace clean on every probed member, LF and CRLF.
- FC-011 — no loop added; the walk climbs parents and ends at the root.
- FC-013, FC-014 — diagnostics-only runs above, 0 diagnostics; no new rule.
- FC-015, FC-016 — one owner; the sibling members (and/or, nested, case label, switch arm, property subpattern, designation, mixed chain) all hold.
- FC-017 — every new test uses `AssertRuleResult`.
- FC-024, FC-025, FC-027 — kept-body member kinds covered; nested list pattern inside a property pattern probed.
- FC-028, FC-041 — decision 19: no caller formats a pattern inside a slice as its root (RH5306's target is the list pattern).
- FC-029, FC-036, FC-044, FC-045 — not involved.
- FC-031 — findings #3 and #4 closed; the changed comments hold (check 8).
- FC-032 — the cleaner's change after the implementer's test run is proven text-only.
- FC-033, FC-034, FC-035 — the cells' expected values come from audit 1's runs on the pre-repair code and the spec example, so they could falsify the repair; the tests failed before the implementer's change (6 of 19, per 17/18).
- FC-037 — repair delta audit, not a reduced audit; the text-only proof the cleaner quotes comes from the script.
- FC-038, FC-039, FC-042 — no unsupported shape declared or changed in the repair.
- FC-046 — formatter path; the walk is linear in the chain depth, and only a leftmost operand walks the whole chain.

### Runs

- `scripts/format.sh /tmp/aud21/a.cs /tmp/aud21/b.cs` twice: `Formatted 2 of 2`, then `Formatted 0 of 2`; CRLF output equals LF output.
- `scripts/trace.sh /tmp/aud21/a.cs --passes 2` and `b.cs`: `Stable after pass 1 (0 phase changes observed)`.
- `scripts/apply-fix.sh --diagnostics-only` RH5306, RH5305, RH5303, RH6003 on `/tmp/aud21/fx`: `0 diagnostic(s)` each.
- `scripts/compile-fixture.sh /tmp/aud21/cx` (FMT-BREAK-072's new example output): `1 compiled, 0 with errors`.
- No `scripts/build.sh` or `scripts/test.sh` run.

### Memory

Nothing new worth remembering.
