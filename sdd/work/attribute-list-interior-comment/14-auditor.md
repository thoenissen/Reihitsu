Role: auditor
Commit: 682d6d8d5192b5f8fbbc5015b3d9204fbf3e8f01
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Repair delta against c34f51a, the commit of the previous audit (`10-auditor.md`, which audited e04dba8). Head is 682d6d8. Base is `origin/main` 17c411a928221f8671cfaf880009af6f83cd2f82.
- State checks:
  - `git rev-parse HEAD` gives 682d6d8. The working tree is clean.
  - `git ls-remote origin refs/heads/main` gives 17c411a, and `git merge-base --is-ancestor 17c411a HEAD` holds.
  - `git diff c34f51a..HEAD --name-only` lists one test file, `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributeListInteriorTriviaPlacementTests.cs`, plus the run notes and handovers 11, 12, and 13. That matches `11-test-implementer.md`.
  - `git diff c34f51a..HEAD -- src sdd/specs sdd/changes` is empty. So the production code, the specs, and the change doc are byte-identical to the first audit, and its evidence on them is reused.
  - `scripts/lane-check.sh behavior-change` says: `confirmed — claimed behavior-change, diff needs behavior-change`.
- Scope did not grow. The repair rewrites one test method and its summary.
- I made no `scripts/build.sh` or `scripts/test.sh` run, so the timing log has no entry of mine.
  - The cleaner's Release build (0 warnings) and the focused runs of 11 and 12 (25 of 25 passed) are trusted.
  - The new expected value is byte-identical to the `format.sh` output I recorded in `10-auditor.md` for the same input (`/tmp/au2063/orig/Par.cs`, `M3`): `    void M3([A⏎#if DEBUG⏎        , B⏎#endif⏎             ] int a)`.
  - 11 reports that the test is red on the base `src/` only on the join (`]⏎            int a)`), so the test can fail on the change it covers.

### Previous findings

| # | Status | Why |
|---|---|---|
| 1 | closed | `AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` now asserts the exact output with `AssertRuleResult`. That covers LF and CRLF, the exact output after the first pass, the same output after a second pass, and `PhaseStabilityCheck`. The test now fails if the join drops or moves `#if DEBUG`, the disabled text `, B`, or `#endif`, if it re-indents them, or if `]` lands in any other column. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. The production code is byte-identical to the first audit, and its guard-scope table in `10-auditor.md` stands._

## Policy ownership
_N/A — the repair changes no policy. It touches no `src/` file. The ownership table in `10-auditor.md` stands._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributeListInteriorTriviaPlacementTests.AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` (rewritten) | **FMT-BREAK-069, joining direction:** `int a` is joined onto the line of the `]`. `#if DEBUG`, the disabled text `        , B`, and `#endif` stay between the same two tokens, as written. `]` stands one column right of the `[`. | **Fails on any of these:** a changed byte under LF or CRLF; the parameter left on its own line, as on the base `src/`; a directive or the disabled text dropped, moved, or re-indented; a second pass that differs; a phase that is not a fixed point. | `AssertRuleResult(input, expected)` | adequate |

**Where the expected value comes from:**
- The `]` column follows the spec's own examples. In `P`, `]` is at column 12 under `[` at column 11. In `O`, `]` is at column 5 under `[` at column 4.
- The directive and disabled-text lines are kept as written, as `O` keeps `    , Obsolete`.
- The value was not taken from a patched copy (FC-035). 11 derived it from the spec, and it agrees with the head's output that I recorded independently in the first audit.

## Visible output is decided (check 10)

- **New expected value:** formatter output for a parameter list with a directive between its brackets. Maintainer answer A (`00-lead.md`, *Maintainer answers*) and FMT-BREAK-069, both direction and trivia, decide it.
- **The `]` column:** the column pattern FMT-BREAK-069's examples `O` and `P` already pin.
- Nothing is undecided. No rule page changed.

## Failure classes dismissed

- **FC-017:** addressed by the repair (finding 1 closed). The helper is now as strong as the guarantee: exact output, both line endings, a second pass, and phase stability.
- **FC-019, FC-020, FC-004:** the joining-direction directive cell (`#if`/`#endif` with disabled text between the brackets) is now pinned exactly. The other cells of *Trivia in a gap* are unchanged from the first audit.
- **FC-031:** the rewritten test summary describes what the test now asserts. No `TODO`, no tracker number.
- **FC-035:** see *Assertion adequacy*.
- **FC-032:** no result gathered before a compiled change is relied on, because `src/` did not change since c34f51a.
- **Every other class:** the repair touches no production code, no spec, and no other test. The dismissals in `10-auditor.md` stand on byte-identical code.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None new._ The two candidates in `00-lead.md` stand.
