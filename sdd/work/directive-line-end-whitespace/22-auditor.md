Role: auditor
Commit: 2f65bc5629249e9b4a8841b136bf013f4ef648eb
Verdict: pass

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Both issues share one mechanism and one diff, so the tables are written once under *Whole run*. `<FEFF>` stands for the invisible character U+FEFF.

## thoenissen/Reihitsu#960

The requirement holds, also for the lines finding 5 broke (`#define`, `#if`, `#pragma warning`). No finding.

## thoenissen/Reihitsu#1579

The requirement holds. No finding.

## Whole run

### Scope

Repair delta `dc91cfe5..2f65bc56` outside `sdd/work/`: the change doc, `cleanup.md`, `CleanupPhase.cs`, and two test files. `HEAD` is `2f65bc56`; `origin/main` is `1787428759e21d75d77a30710c2475bdc3072d56`, equal to `git ls-remote origin refs/heads/main`, and merged. The delta is what 17 to 21 describe. `scripts/lane-check.sh behavior-change`: confirmed. The spec changed only by the class decision 11 refuses, so the scope did not grow.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 to 4 | closed | As 16-auditor records; the repair touches none of them |
| 5 | closed | `RemoveWhitespaceAtLineEnd` picks no `IdentifierToken`. Every member the finding listed formats now, active, inactive, in a condition, and at the end of the file, and the RH5404 fix converges in one iteration. The two summaries name the identifier |
| 6 | closed | Each character now stands directly behind the directive too, with rows that end in an identifier, and the RH5404 fix has the case under LF and CRLF |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which token is shortened: its text reaches behind the content, and its kind is not `IdentifierToken` | every token of the directive, skipped text included | `TrimEnd(SyntaxToken)`, whose factory call rejects identifiers, character literals, and numbers | No character literal or number ends in whitespace: open and closed `'`, `0x`, `1.`, and `0169` were run and nothing throws | holds |
| Whitespace trivia behind a kept identifier | trivia that ends behind the content, unchanged | the token filter | The content end lies in front of the kept `<FEFF>`, so all trivia behind the identifier is still dropped | holds |
| A line whose `<FEFF>` stays | FMT-CLEAN-011, third condition | RH5602 (`char.IsWhiteSpace`) | RH5602 reports the three spaces behind the `<FEFF>` and never the `<FEFF>`; formatted lines are clean | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| An identifier's characters stay | FMT-CLEAN-011; `CleanupPhase.RemoveWhitespaceAtLineEnd` | one owner |
| Specs that refer to the rule: FMT-CLEAN-004, FMT-CLEAN-009, FMT-TAB-002, FMT-TAB-003, FMT-PIPE-002, FMT-PIPE-037, SHARED-FIX-003, SHARED-DIAG-003, RH5602-001 | – | none contradicts it |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` | every character, behind a space and directly behind a text that is no identifier | a kept character, or a filter that also skips string literals | `AssertRuleResult` | adequate |
| `WhitespaceCharacterDirectlyBehindAnIdentifierIsRemoved` | only `<FEFF>` belongs to the identifier | trivia kept behind an identifier | `AssertRuleResult` | adequate |
| `ByteOrderMarkDirectlyBehindAnIdentifierStays`, `...StaysInConditionsAndInactiveDirectives`, `...ThatEndsTheFileStays` | the identifier as written, whitespace behind it removed | an exception (all failed with one before the repair), a lost `<FEFF>`, a kept space | `AssertRuleResult` | adequate |
| `FixKeepsTheByteOrderMarkOfAnIdentifierAtTheEndOfAPragmaLine` | the fix's exact result | an exception or any other text | `VerifyCodeFixWithEndOfLine` | adequate |

`AssertRuleResult` runs LF and CRLF, a second pass, and every phase alone on the output. The kept `<FEFF>` leaves a rare class as written, which `squad/maintainer.md` does not count as an open output; decision 11 and the change doc record it. The removed characters follow the change doc's maintainer decisions 1 and 5.

### Runs

- `scripts/format.sh --force`, twice, over 5,160 fixtures: 64 forms of directive lines and 8 conditions, with 15 endings (none, one or two `<FEFF>`, `<FEFF>` in front of and behind other whitespace, U+001A, U+00A0, U+2003, U+3000), active, inactive, and at the end of the file, LF and CRLF. No file throws, and the second pass changes nothing. 466 files are skipped for syntax errors. In every other file the only character left at the end of a directive line is a `<FEFF>` directly behind an identifier, and nothing in front of the line ends changes.
- `scripts/apply-fix.sh RH5404` on a class with `@a<FEFF><FEFF>`, `"a<FEFF>`, `#if NEVER<FEFF>`, and an inactive `#define X<FEFF><FEFF>` and `#:package x<FEFF>`: fixed in one iteration under both line endings, as FMT-CLEAN-011 states.
- `scripts/apply-fix.sh --diagnostics-only RH5602`: as in *Guard scope*.

### Failure classes dismissed

- FC-001 to FC-003, FC-015 to FC-017, FC-044 — see the tables; the filter reads the token's kind and models nothing.
- FC-004, FC-005, FC-019 to FC-021, and the gap and removed-token matrices — the repair only keeps more text; no token, comment, or directive moves.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045 — no identifier and no closed literal changes; verbatim, escaped, and non-ASCII identifiers were run.
- FC-007 to FC-009, FC-030 — no code fix changes; the RH5404 fix converges.
- FC-010 to FC-014 — the second pass is a no-op, there is no loop, and RH5602 stays silent on the output.
- FC-027, FC-028 — active and inactive branches, conditions, the end of the file, and the code-fix entry point were run.
- FC-031 — both changed summaries describe the code.
- FC-032 to FC-035, FC-037 — the results of 19 and 20 are newer than the last C# change, the expected values come from the spec, and there is no text-only claim.
- FC-038 to FC-043 — no shape is declared unsupported. The remaining matrices do not apply.
- FC-046 — one more kind check per token.

Check 11: the special case is one kind check that leaves the class as written, the refusal `sdd/policy.md` asks for.

### Architecture findings

_None._

### Hints

- Decision 11 promises the class under the PR's `Review notes`; the lead adds it when publishing.

### Follow-up candidates

_None._
