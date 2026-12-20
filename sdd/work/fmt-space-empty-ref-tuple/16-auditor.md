Role: auditor
Commit: 31266fca67d02e0f0301b56f4acf5565a9b2ef52
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the repair's scope (findings #1 and #2 of `11-auditor.md`, decision 11), which I checked against `00-lead.md` and the handovers. I worked from `00-lead.md` (decision 11), `11-auditor.md`, the repair handovers `12` to `15`, and the diff.

## Scope

- Repair delta: `git diff 5d98702..HEAD`. Head `31266fca67d02e0f0301b56f4acf5565a9b2ef52`, base `origin/main` `82ad10a2c30e1a1603e41304ae30065b9e929774`.
- State check:
  - The checkout is the head, and the working tree is clean.
  - `origin/main` is the SHA in the prompt, and `git merge-base --is-ancestor` confirms it is merged.
  - `scripts/lane-check.sh behavior-change` gives `LANE CHECK: confirmed`.
- The diff is what the handovers describe:
  - `HorizontalSpacingRewriter.cs` and the summary of `LabelColonSpacingRule.cs` (`13`).
  - Eight new `SpacingPolicyTests` cases (`12`).
  - Handovers and `00-lead.md`.
- The repair changes no spec, no change doc, and no surface outside the horizontal-spacing phase, so scope did not grow.
- I ran no `build.sh` or `test.sh`. No finding depends on a test result. I trust the implementer's run (785 formatter, 427 + 247 analyzer, 331 architecture) and the cleaner's build.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | **`LabelColonSpacingRule` is now the one decision of the count.** Both label branches read the count from `SpacingPolicy.GetDesiredSpacesAfter` and pass it to the builders through `AddSpaces`: `VisitToken`, and `NormalizeGapBehindLeadingComment` behind the `HasValue` check. No literal space count is left in the label path (`SyntaxFactory.Space` is gone). The implementer's mutation (`return 2`, so 15 of 18 `LabelColonSpacingTests` fail) shows the rule's value now reaches the output. The eight `SpacingPolicyTests` pin the value. |
| 2 | closed | **Both summaries now describe the label gap.** The class summary says the rewriter rebuilds the label gap's trivia itself. The `NormalizeGapBehindLeadingComment` summary says that behind a label's colon, the whole leading trivia is rebuilt. |

**Output unchanged (decision 11).** Both label branches are now gated on `desiredSpaces.HasValue`. For every label gap, that gate is true, and the value is 1:

- `AttributeListCloseBracketSpacingRule` is the only rule ahead of `LabelColonSpacingRule` in `_rules`. It inspects only the left token (`CloseBracketToken` whose parent is an `AttributeListSyntax`), so it never decides a gap whose left token is a colon. This holds also for `L: [A] void F() {}`, where the right token is `[`.
- `LabelColonSpacingRule` returns 1 under the same predicate, `IsGapBehindLabelColon`, that the rewriter checks next.
- So for a label gap, the branch is taken under exactly the same condition as before, with the same count.
- For every other pair:
  - In `VisitToken`, the policy call moved above the comment exemption. The policy is a pure function, so only evaluation order changed.
  - In `NormalizeGapBehindLeadingComment`, the order of the non-label path is unchanged.
- `SyntaxFactory.Whitespace(" ")` and `SyntaxFactory.Space` are the same non-elastic trivia.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rewriter/HorizontalSpacingRewriter.cs`, `VisitToken`: the inline comment in front of the comment exemption ("Spacing is decided from the token pair alone, so a comment the next token carries in its leading trivia is invisible to every rule below") | FC-031 | – | PR-introduced | **An inline comment refers to the policy call as "below", but the repair moved it above.** Before the repair, `SpacingPolicy.GetDesiredSpacesAfter` was called after this comment, so "every rule below" was accurate. The repair moved the call above the label branch, so the rules are now evaluated before this comment. Only their result is applied below it. This is text only: the code is correct, and the rest of the comment (the rules see only the token pair, and the exemption is one-sided) still holds. | Reword the position reference. For example: "…is invisible to the rules that decided `desiredSpaces` above. They answer for the gap in front of that token, …". |

Finding 3 is confined to a source comment. It cannot reach compiled behavior, diagnostics, or rule metadata, which is why the verdict is `pass, text cleanup`.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The space count behind a label's colon (`LabelColonSpacingRule`) | `LabelColonSpacingUtilities.IsGapBehindLabelColon(left, right)` | **Rewriter, `VisitToken`:** `desiredSpaces.HasValue && IsGapBehindLabelColon(originalToken, nextToken)`. **Rewriter, `NormalizeGapBehindLeadingComment`:** `HasValue`, then `IsGapBehindLabelColon(previousToken, token)` | The same shared predicate, on the same token pair in each place. The only rule that precedes it cannot match a colon (see *Previous findings*). So the rewriter's "rebuild the whole gap" scope and the rule's count decision cover the same pairs | agree |
| Whether the rewriter rebuilds the whole gap or applies the comment exemption (FMT-SPACE-013/014) | `VisitToken`: the label branch, now behind the policy call | The comment exemption (`nextToken.LeadingTrivia.Any(IsCommentTrivia)`) | Same precedence as before the repair: the label branch is still checked first | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| How many spaces go behind a label's colon | `rg -n "IsGapBehindLabelColon\|LabelColonSpacingRule\|SyntaxFactory.Space" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` finds: `LabelColonSpacingRule.DesiredSpacesAfter` (`return 1`, the count) and its registration in `SpacingPolicy._rules`. The rewriter's two `IsGapBehindLabelColon` call sites now choose only the trivia scope, and take the count from the policy. No literal count is left in the rewriter's label path | one owner |
| Which colon is a label's colon in front of its statement | `LabelColonSpacingUtilities` (unchanged since `11-auditor.md`) | one owner (evidence reused) |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpacingPolicyTests`: the six label cases (`L:;`, `case 1:;`, `case int n when n>9:;`, `default:;`, `J:M();`, `D:C:;`) | `SpacingPolicy` returns exactly 1 behind each label kind, in front of an empty and a non-empty statement. For the `;` cases, this pins the label rule's precedence over the no-space rule (FMT-SPACE-002) | Any other value, or `null`. Removing the rule, reordering it behind `NoSpaceSpacingRule`, or changing its count all give such a value (the test implementer showed that `NoSpaceSpacingRule` alone returns 0 on the four `;` pairs) | `AssertDesiredSpaces`: `Assert.AreEqual` on the policy result for the exact pair `FindPair` picks. I traced each input: the first `ColonToken` is the label's colon, and its next token is the statement's first token (`C` for `D:C:;`) | adequate |
| `SpacingPolicyTests`: `while(b);` and `M();;` | The no-space rule still decides a `;` that stands behind no label's colon (FMT-SPACE-004) | Any value other than 0 | Same helper. `secondOccurrence` selects the `while` statement's `)` | adequate |
| Output regression for the repair | No output change. Covered by the unchanged `LabelColonSpacingTests` (exact text, LF and CRLF, two passes, phase stability); the implementer reran them green after the mutation check | A changed character in any label-gap output | `AssertRuleResult` | adequate (evidence from `11-auditor.md`, tests unchanged) |

## Failure classes dismissed

Evidence for the unchanged parts of the run is byte-identical to `11-auditor.md` and is reused. The repair moved the following:

- **FC-001, FC-002, FC-003:** see *Guard scope*. The new gate (`HasValue`) is always true on the label side, so the boundary is unchanged.
- **FC-015:** closed. See *Policy ownership*.
- **FC-017:** see *Assertion adequacy*.
- **FC-031:** finding 3. The other changed summaries hold: the class summary, `AddSpaces`, both builders, the `NormalizeGapBehindLeadingComment` summary and remarks, and the `LabelColonSpacingRule` summary.
- **FC-046:** the policy is now evaluated also for same-line pairs whose next token carries a leading comment, which used to return before the call. That is a rare pair, and the work is a constant-time rule list per pair. In exchange, `IsGapBehindLabelColon` now runs only when the policy has decided. No hot-path cost.
- **FC-004, FC-019, FC-020, FC-021:** the builders keep every non-whitespace trivia in order, as before. Only the space trivia now comes from `AddSpaces`.
- **FC-010:** output unchanged, so idempotency is unchanged.
- **All other classes (FC-005 to FC-009, FC-011 to FC-014, FC-016, FC-018, FC-022 to FC-030, FC-032 to FC-045):** they have no surface in a structural repair. The repair changes no output, no analyzer, no code fix, no precheck, no rename, no ordering, and no type read. They were dismissed in `11-auditor.md` on evidence the repair does not touch.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._ The one pre-existing candidate from `11-auditor.md` is already in `00-lead.md`.

Memory: I used no user memory. The snapshot held no notes.
