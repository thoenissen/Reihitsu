Role: auditor
Commit: 2eb2cc0
Verdict: state mismatch

## Scope

Head 2eb2cc0 (checkout verified). The prompt names `origin/main` as daee5b5 (thoenissen/Reihitsu#2133), merged in 756fc8c; daee5b5 is an ancestor of the head. But `git ls-remote origin refs/heads/main` returns **157172e** (thoenissen/Reihitsu#2131, "Formatter: space a keyword before a verbatim identifier and the checked of an operator head"), and 157172e is **not** merged. `git merge-tree --write-tree HEAD 157172e` reports one content conflict: `sdd/specs/formatter/line-breaks.md`, the `Uses` row of the header table (this run adds FMT-INDENT-020, #2131 adds FMT-SPACE-031). No other file conflicts. #2131 changes the FMT-BREAK join paragraph about the `var` pattern and `@` identifiers, plus spacing rules and tests; none of that touches the conditional, `case`-pattern, or list code this run changes. The tree as audited is therefore not the tree that would be merged. Hence the verdict.

The merge audit was done in full anyway, so the lead can reuse it. It is a merge-delta audit of 756fc8c against the passing audit on 510cd65 (`18-auditor.md`). `git diff 510cd65 HEAD -- src/` is empty: no production code changed since that audit. The delta is limited to:
- `sdd/specs/analyzer/RH5308.md`
- `sdd/specs/formatter/line-breaks.md`
- `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` (two wording edits)
- the two RH5308 test files
- #2133's run note

Merge resolution, checked against both parents (`git diff 756fc8c^1 756fc8c` and `git diff 756fc8c^2 756fc8c`):
- **RH5308.md.** The merged file equals main plus this run's additions: the Why sentence pointing at FMT-INDENT-020, the example line `s` (renamed from `w`), and the sentence on `s` below the example. #2133's normative RH5308-001/-002/-003 text is kept verbatim. This run's dropped clause ("a conditional in parentheses is not nested in the branch … checked as a conditional of its own") is implied by #2133's last sentence of RH5308-001 ("one that only lies inside such a branch — in parentheses … — is outermost itself"), so dropping it loses nothing.
- **line-breaks.md.** Union of both sides. The `Uses` row has both FMT-INDENT-020 and RH5308-001. In the FMT-BREAK-018 Why, this run's parentheses sentence is kept and the RH5308 sentence is #2133's.
- **Test file.** Against main, the merge adds only the `s` line, the summary words "in parentheses or not", and this run's `VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional`. Against the branch, the only removals are the old non-parameterized `VerifyOperatorThatDoesNotStartItsLineIsReported` body, which #2133 replaced. All six of #2133's new analyzer tests and its formatter test are present and unchanged.
- **RH5308-001 example vs. test.** The spec example and the test source are byte-identical, columns included, after stripping the raw-string indent of 32 spaces.
- **Change doc.** The two reworded places (the *What* bullet on RH5308, and *RH5308 and a conditional in parentheses*) agree with the merged RH5308-001 ("itself the branch" / "outermost itself"). Line 611 (the FMT-INDENT-020 note) and line 426 (the RH5308 fix result) still hold.

Do both sides agree? I checked a fixture outside the repository (`/tmp/aud25/`, all compiles) holding every #2133 input plus parenthesized variants (`s`, `r`, `q`, `p`, `t`). Results:
- **RH5308 fix on the raw input** (`scripts/apply-fix.sh RH5308`): it reports and fixes exactly the shapes #2133's tests mark (the conditional that is itself a branch of a wrapped conditional: `u`, `x4`). It does not report `t`, `s`, `r`, `q`, `p`, `w`, `v`, `x`, or `x2`. It converges under LF and CRLF.
- **Formatter** (`scripts/format.sh`): spreads every bare nested form (#2133's `VerifyFormatterSpreadsUnreportedOneLineConditionalWithANestedConditional` shape) and every parenthesized branch form (this run's FMT-BREAK-018), but leaves the argument and lambda forms on their line. A second pass changes nothing.
- **RH5308 on the formatter output**: 2 no-diagnostic (LF, CRLF), so no FC-013 parity break.

No input gives different outputs on the two sides. #2133's `t` (`a⏎? 1⏎: (b ? 2 : 3)`) is not reported, as #2133 states, and the formatter spreads it, as this run's FMT-BREAK-018 states. P11 allows that, and the merged FMT-BREAK-018 Why says so. No undecided output.

The prompt carried no intended fix or hoped-for verdict to ignore.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs`, summary of `VerifyOperatorThatDoesNotStartItsLineIsReported` | FC-031 (comment vs. spec term) | – | PR-introduced (merge resolution) | The summary says an outermost conditional on one line is not reported "also where a branch is itself a conditional, in parentheses or not". RH5308-001 uses "itself the branch" strictly: a conditional in parentheses is *not* itself the branch, it lies inside it, and the merged change doc stresses that the terms differ. So the summary uses the rule's term for the case the rule excludes. Comment only: it cannot reach compiled behavior, diagnostics, or rule metadata. | Reword to match the spec's paragraph below the example, e.g. "also where a branch is itself a conditional or holds one in parentheses". |

## Guard scope
_N/A — the merge changes no production code (`git diff 510cd65 HEAD -- src/` is empty); the guard-scope rows of 18-auditor.md stand byte-identical._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a conditional is nested in a branch (formatter, FMT-BREAK-018) vs. whether it is itself the branch (RH5308-001) | `TernaryLineBreakRewriter.GetNestedConditional`/`HasNestedConditional` (unwraps parentheses); `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer` lines 73, 83, 130 (`WhenTrue/WhenFalse is ConditionalExpressionSyntax`, `Parent is ConditionalExpressionSyntax`, no unwrap) | Two decisions that the specs deliberately make different (merged change doc, *RH5308 and a conditional in parentheses*; FMT-BREAK-018 Why points at RH5308-001). Each has one owner and matches its spec. The fixture shows parity holds. Not FC-015. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyOperatorThatDoesNotStartItsLineIsReported` (merged, LF+CRLF) | Exactly the marked operators of RH5308-001's example are reported; `s` is not | Any diagnostic on `s`, or a missing or extra one elsewhere | `Verify` (exact diagnostic set) | adequate; source equals the spec example byte for byte |
| #2133's six analyzer tests and one formatter test (unchanged) | As tagged by #2133 | — | `Verify` / `VerifyFormatter` (exact output) | adequate; none of their inputs has a parenthesized branch, so this run's code does not reach them (the fixture confirms: formatter output and RH5308 results match the tests' expectations) |
| `VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional` (this run, unchanged by the merge) | Covered in 18-auditor.md | — | `VerifyCodeFixWithEndOfLine` | stands |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-005, FC-015, FC-016, FC-044: no predicate or guard changed in the merge.
- FC-004, FC-019, FC-020, FC-021, FC-038: no new or changed edit of trivia.
- FC-006, FC-022–FC-027, FC-029, FC-036: no production or rewrite change.
- FC-028, FC-039–FC-043: no production change.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code-fix change. The RH5308 fix converges on the merged example (apply-fix: fixed, 0 not-converged, LF and CRLF).
- FC-010: formatter output on the merge fixture is idempotent on a second pass.
- FC-011, FC-012: no phase change.
- FC-013: checked by construction. Formatter output of every #2133 input and its parenthesized variants is not reported by RH5308.
- FC-014: no new rule.
- FC-017: covered in *Assertion adequacy*.
- FC-031: finding #6. No other comment changed.
- FC-032: the cleaner built 2eb2cc0's tree after the merge, and 22-test-implementer ran the RH5308 tests on it.
- FC-033, FC-034, FC-035: no new reproduction. The merged expected values come from both sides' specs, not from a patched build.
- FC-037: no text-only claim made.

## Architecture findings
_None._

## Hints
- Merging 157172e needs only the `Uses` row resolved: keep FMT-INDENT-020, FMT-SPACE-031, and RH5308-001. No other file conflicts, and #2131 does not touch conditionals, `case` patterns, or the list rewriters this run changed. I did not audit that merge.
- `scripts/format.sh` refuses `a ? 1 : b ? /* c */ 2 : 3` as unsupported syntax (FMT-UNSUP-008). That is consistent with #2133's comment test, which is analyzer-only.

## Follow-up candidates
_None._
