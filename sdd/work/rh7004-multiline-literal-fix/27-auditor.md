Role: auditor
Commit: f8e0736c819a5a26d92f1051f4e74d0668d88dcf
Verdict: pass, text cleanup

## Scope

This audits the repair delta of round 3: head `f8e0736` against `2bea75b`, the commit `22-auditor.md` audited. The base is `origin/main` `962b685`. It matches the prompt and `git rev-parse origin/main` after a fetch, and it is an ancestor of the head, so it is merged. The checkout is the head, and the working tree is clean.

My prompt named the head as `4f9e43e`, an object that does not exist in the repository. The coordinator corrected it to `f8e0736` during the run. That commit equals `git rev-parse HEAD` and `git log -1`, so the state matches. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The delta is what handovers 23–26 describe:
- RH3004-008 has a new `Why:` sentence and a new shift-0 negative example. The normative text of condition 3 is unchanged.
- The change doc's *Visible output changes* entry is corrected, and its *Decisions* section gains a decision-23 paragraph.
- Three `VerifyNoCodeFixIsOffered` tests were added: `$"`, `$@"`, and `$"""`, each at shift 0, each LF and CRLF.
- The XML summary of `WithholdsFixForLines` in the RH3004 provider was re-wrapped.
- The rest is `00-lead.md` and the handovers.

The repair did not grow into an unrelated surface and did not change normative spec text, so this is a delta audit.

Evidence:
- `scripts/verify-text-only.sh --base 2bea75b --head HEAD` proves the provider change is text-only ("3008 tokens identical, … changed trivia: documentation"). The only file with compiled behavior is the test class, which is expected because it adds three tests.
- `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed`.
- The Release build is green (prompt).

### Previous findings

- **#3 — closed** under decision 23, option (a). The refusal stays. RH3004-008's `Why:` and the change doc no longer say that `main` changed nothing for this class. Both now name the shift-0 case, in which `main`'s fix was correct and is withdrawn. A no-fix test pins every member #3 listed as failing (`$"`, `$@"`, `$"""` at shift 0). I checked the fixture columns by script, with markup removed:

  | Fixture | `delegate` column | `{` / `}` column |
  |---|---|---|
  | `$"` test | 23 | 23 |
  | `$@"` test | 24 | 24 |
  | `$"""` test | 18 | 18 |
  | RH3004-008 spec example | 23 | 23 |
  | Change doc example | 23 | 23 |

  The statements are at +4 in every fixture, so they are the shift-0 cells. Spec author 23 and test implementer 24 each confirmed on a worktree of `962b685` that `main` gives `fixed` for these fixtures, changing only `delegate ()` → `() =>`, which is the change doc's "before" output. That evidence is byte-identical to what the change doc shows, so I reused it. The nonzero-shift members and RH7004 hold, as `22-auditor.md` recorded.
- **#4 — open.** The re-wrap moved the overlong line instead of removing it. Before, lines 436–438 of the summary were 120, 154, and 117 columns. Now line 437 is 111 columns and line 438 is 160, which is longer than the 154 that #4 reported. See the table.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low (open) | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`, `WithholdsFixForLines` summary, line 438 (160 columns; its neighbours are 111–126) | FC-031 (form only) | – | PR-introduced | The cleaner's re-wrap broke line 437 after "moving line" and joined the rest onto line 438, so the summary is still ragged and its longest line grew from 154 to 160 columns. It is confined to an XML doc comment and cannot reach compiled behavior, diagnostics, or rule metadata (`verify-text-only.sh`: changed trivia `documentation` only). | Break line 438 before "keep", with the words unchanged: `/// (RH3004-006) and a line break in the block other than the document's line ending, which the moved lines would` (117 columns), then `/// keep (SHARED-FIX-008), withhold it as well`. Prove it with `scripts/verify-text-only.sh`. |

`pass, text cleanup`: #4 is the only finding, and it lies entirely within a `///` summary. `verify-text-only.sh` proves the file's tokens, directives, and disabled text identical to the version this round started from.

## Guard scope

_N/A — the round changed no predicate, guard, or exemption. RH3004-008 condition 3 and the round-1 first-statement guard are byte-identical to `2bea75b`, outside the re-wrapped summary. Their guard-scope rows in `22-auditor.md` stand. The shift-0 disagreement row is now a decided refusal (decision 23), stated in the spec's `Why:` and the change doc._

## Policy ownership

_N/A — no policy moved this round. The owners recorded in `22-auditor.md` (`StringInterpolationUtilities.IsInsideInterpolation`, `SyntaxIndentationUtilities.TryAppendShiftedLine`, `MovesWithWrappedCode` / `KeptPartLayout`) are unchanged._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleBlockOverSeveralLinesInAHoleWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$"`) | The block-body fix is withheld for a block over several lines in a hole whose braces stand in the lambda's column (RH3004-008 cond. 3, shift 0), and the diagnostic is reported; LF and CRLF | A fix is offered, or the diagnostic is missing | `VerifyNoCodeFixIsOffered` | Adequate. The fixture is the spec example verbatim, and the columns are checked. |
| `BlockOverSeveralLinesInAHoleOfADollarAtStringWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$@"`) | As above, for a verbatim interpolated hole | As above | `VerifyNoCodeFixIsOffered` | Adequate. It covers the `InterpolatedVerbatimStringStartToken` path, which `@$"` shares. |
| `BlockOverSeveralLinesInAHoleOfAnInterpolatedRawStringWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$"""`) | As above, for a raw interpolated hole. This is the cell condition 3 introduced in round 2. | As above | `VerifyNoCodeFixIsOffered` | Adequate |

All three carry `[Requirement("RH3004-008")]`.

## Visible output (check 10)

The three tests assert "reported, no fix offered", and the change doc lists the withdrawn `main` fix. Per `squad/maintainer.md`, *What reaches the maintainer*, withholding a fix for a rare input class puts nothing in question. Decision 23 records it, and the change doc names it. The PR names the class under `Review notes`. Escalation 10 for the same class (declaring a block inside an interpolation hole unsupported) stays open for the pre-publish batch, as `00-lead.md` records. No expected value is undecided.

## Failure classes dismissed

This round's delta only. The dismissals in `16-auditor.md` and `22-auditor.md` hold for everything the round did not move.

- FC-001 to FC-003, FC-015, FC-016, FC-044: no guard or predicate changed. Only spec prose and a summary did.
- FC-004 to FC-008, FC-018 to FC-030, FC-036, FC-045, FC-046: no compiled production change (`verify-text-only.sh`).
- FC-009: the round withdraws a fix that `main` made correctly, which is the inverse of FC-009. The lead decided it (decision 23), and it is pinned. No fix is offered that changes nothing.
- FC-010 to FC-014, FC-028, FC-038 to FC-043: the formatter, diagnostics, and unsupported shapes are untouched. No shape is declared.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. The tests run LF and CRLF, use the spec example itself, and were checked against `main` (where the fix is offered) and the head (where it is not), not against a patched copy.
- FC-031: the RH3004-008 `Why:`, the change doc, and the provider summary describe the current code. Condition 3's summary clause ("whose later lines start inside the string around the anonymous method") is true at shift 0 as well. The form defect is #4.
- FC-032: the build result postdates the last compiled change (`49486ba`, comment only). The Release build of the head is green.
- FC-037: the text-only claim is proven by `verify-text-only.sh`, not by `grep`.

## Architecture findings

_None._

## Hints

- Decision 23 chose to keep the refusal (option a) over narrowing it to a nonzero shift. `sdd/policy.md` says an imprecise guard is worth narrowing while the check stays cheap. `findings.md` prefers refusing by the cause over excepting cells. The lead weighed both, and the change doc records the rejected narrowing. I note this for the maintainer's review only; it is not a finding.
- Carried from `22-auditor.md`, unchanged: the `IsInsideInterpolation` summary phrase "after the interpolation's first" leaves "line" implied (cosmetic).

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
