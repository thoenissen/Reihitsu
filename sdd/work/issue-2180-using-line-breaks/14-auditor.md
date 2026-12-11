Role: auditor
Commit: 8c50ca27a9062e935226607a92b92270ba9314aa
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

## Scope

- Head: `8c50ca2` on `claude/hopeful-mayer-z9a2rh`. The checkout is that SHA, and the working tree is clean.
- Base: `origin/main` at `268afcfff042a68f619c226a8e05464e40d7a881`. It matches the prompt (fetched again) and is an ancestor of HEAD.
- Type: repair delta against `2e322a1` (audit `09-auditor.md`), repair round 1.
- The diff since `2e322a1`, outside `sdd/work/`, is exactly what `10-test-implementer.md` and `11-spec-author.md` describe:
  - `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/HeaderElementLineStartTests.cs`: one test strengthened, its summary updated, and the `FMT-PIPE-002` tag added;
  - `sdd/specs/formatter/using-directives.md`: the FMT-USING-003 boundary paragraph;
  - `sdd/specs/formatter/line-breaks.md`: the FMT-BREAK-064 paragraph "This requirement belongs to this phase…", and FMT-USING-007 dropped from `Uses`;
  - `sdd/changes/2026-12/header-element-line-starts.md`: one sentence of *What*.
- No production file changed since `2e322a1`. The production evidence of `09-auditor.md` (fixtures d01–d15, LF and CRLF, two passes) is therefore byte-identical and reused.
- Scope did not grow. The spec edits change only the reasons that are cited. No normative (MUST) sentence, no example, and no requirement ID changed. I compared the diff line by line. So this is not a spec change that calls for a full audit.
- `scripts/lane-check.sh behavior-change`: confirmed.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` now asserts, under LF and CRLF, five things: `/** c */` occurs, it occurs exactly once, it stands at or behind the end of `using System;`, it stands before `[assembly: CLSCompliant(true)]`, and only whitespace separates it from the list. The repair is analysed under *Assertion adequacy*. |
| 2 | closed | FMT-USING-003 now gives a reason for each gap. For the gap in front of the block it cites FMT-PIPE-030 (nothing outside the block changes) and FMT-USING-009 / FMT-USING-012 (the original first directive's leading trivia stays at the top). For the gap behind the block it cites FMT-USING-007 (the block's ending). FMT-BREAK-064 defers to FMT-USING-003, so the reason has one owner, and the change doc says the same. I checked the cited requirements' text. FMT-PIPE-030 says the entry point "MUST change nothing else of the document". FMT-USING-009 is "The header above the first directive stays at the top". FMT-USING-012 extends this to a leading trivia that holds a directive. On the pinned input `extern alias X;using System.Text;` the reordered first directive takes the original's empty leading trivia, so the directive stays on the alias's line; `UsingDirectiveSharingTheExternAliasesLineStaysThere` pins this. FMT-USING-007 no longer occurs in `line-breaks.md` (`grep -c` is 0). FMT-USING-009 and FMT-USING-012 are in `using-directives.md` itself, so no `Uses` row needs them. `using-directives.md` already lists FMT-PIPE-030 and FMT-BREAK-064. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — the repair delta has no confirmed finding._

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption; no production file changed since `2e322a1`. The guard-scope table of `09-auditor.md` stands unchanged._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Why the FMT-PIPE-030 output keeps the gaps at the block's edges (spec text) | I ran `rg -n "FMT-USING-007\|keeps (such a\|both\|the) gap" sdd/specs/formatter/line-breaks.md sdd/specs/formatter/using-directives.md sdd/changes/2026-12/header-element-line-starts.md`. The reason is stated in FMT-USING-003. FMT-BREAK-064 refers to it ("for the reasons FMT-USING-003 states"). The change doc's *What* repeats it, but a change doc records the decision, so this is not a second owner of the spec. | single owner |
| Production policies | unchanged since `2e322a1`; see `09-auditor.md` | holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HeaderElementLineStartTests.DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` (strengthened) | Under LF and CRLF, after one pass: the directive's line is exactly `using System;`, the list comes on a later line, `/** c */` survives once with its text unchanged (FMT-PIPE-002, FMT-DOC-012), and it stays between the directive and the list with only whitespace between it and `[`. A second pass is stable. | Each of these would fail the test: a dropped comment or changed comment text (`IndexOf` is −1); a duplicated comment (a second `IndexOf` hit); the comment moved in front of the directive (index below `usingEnd`); the comment moved behind the list (the order check); a token between the comment and the list (the whitespace check); the comment left on the directive's line (the existing exact-line check). In MSTest 4.5.3 the argument order is `IsGreaterThan(lowerBound, value)`, which matches the existing calls in the file. The slice `output[(commentIndex + comment.Length)..listIndex]` runs only after the order check has passed, so it cannot throw on a reversed range. The test implementer confirmed by mutation that the new assertions can fail (`10-test-implementer.md`). | `FormatWithPipeline` per line ending, `AssertSecondPassIsStable` | adequate. The comment's line and the blank lines around it stay unasserted on purpose, because no requirement decides them. |

## Visible output is decided (check 10)
The repair adds no expected output value. The new assertions are invariants, not an exact output, and each comes from an existing requirement. FMT-PIPE-002 says comment text survives. FMT-DOC-012 says the text of a `/** */` comment is not rewritten. The comment's position between the directive and the list follows from both, because the comment is leading trivia of the list's `[`. Today's output, `using System;` ⏎ ⏎ `/** c */[assembly: CLSCompliant(true)]` (fixture d11 of `09-auditor.md`), satisfies all of them. No rule page changed.

## Failure classes dismissed
- **FC-017:** this was finding #1, and it is closed (see *Assertion adequacy*).
- **FC-031:** the summary of the strengthened test describes its new assertions. The spec paragraphs and the change-doc sentence now cite the right reasons.
- **FC-004, FC-019, FC-021, FC-040:** the repair changed no code. The `/** */` cell now has a test that checks the comment is kept.
- **FC-035:** the new assertions are invariants derived from FMT-PIPE-002 and FMT-DOC-012, not values copied from the output.
- **FC-037:** the repair changes no `.cs` file under `src/`. The test edit is a real assertion change, not a comment-only claim.
- **Every other class:** dismissed as in `09-auditor.md`. No production code, guard, phase, code fix, or analyzer changed since `2e322a1`, so the reasons there still hold.

## Architecture findings
_None._

## Hints
- The `09-auditor.md` hint is unchanged: the `;` gap behind a file-scoped namespace's head has no comment test. The test implementer declined it because the gap takes the same `FollowsHeaderSemicolon` / `NormalizeGapBeforeToken` path as the tested using and extern-alias gaps. The audit-1 fixtures d04 and d13 hold. This is still not a finding.

## Follow-up candidates
_None_ beyond the three in `00-lead.md`.
