Role: auditor
Commit: 412c37c91dcfd8c7e1b8fe4bd7a2d36a16019d21
Verdict: #2060: pass, text cleanup; #2061: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named decisions 11 to 14 and the repair handovers, and I worked from those files, the specs, and the diff.

## thoenissen/Reihitsu#2060

### Scope

- Head 412c37c, checked out, clean tree. `origin/main` is 1bdd5c1 (after `git fetch`), and it is merged into the head (`git merge-base --is-ancestor`). This is a repair delta against 941b03a, the commit the first audit (09) audited.
- The diff is what 10 to 13 describe: `RH5109.md` (RH5109-003, `Uses`), `RH5102.md` (RH5102-003, `Uses`), the FMT-BREAK-061 scope paragraph, the change-doc amendment, five tests, and one doc comment in `LineBreakListRewriter.cs`. `scripts/verify-text-only.sh --base 941b03a --head HEAD`, with the three test files excluded, gives `PASS … 1 C# comment/layout-only` for `LineBreakListRewriter.cs`. So the production code is token-identical to the code the first audit audited, and its production evidence (guard scope, policy ownership, failure classes, fixtures p1 to p5) still applies unchanged.
- The repair changed the spec, so I audited every changed spec statement and every new example in full against the code. This covers RH5109-003's new `Why:` paragraph and example, RH5102-003's new sentence, FMT-BREAK-061's indexer sentence, and the change doc's new section, row, paragraph, and decision. Scope did not grow into an unrelated surface: the two analyzer specs are the counterparts named in finding 1.
- Fixtures are under `/tmp/aud14/`, outside the repository. I used `scripts/format.sh` twice (LF and CRLF) and `scripts/apply-fix.sh` for RH5109 and RH5102 (LF and CRLF).

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Decision 11 (narrow fix, structural follow-up) is carried out. RH5109-003 now states that the fix makes no join inside a parameter and differs from the formatter for such a list. RH5102-003 no longer says that the fix always puts every argument on its own line. I checked every member of the class against the new text; all hold (see *Checked statements*). The structural fix is the lead's follow-up candidate. |
| 2 | closed | FMT-BREAK-061 now covers an indexer list that FMT-BREAK-058 does not join, and the change doc lists the shape. `int this[int a = K⏎.V, /* c */ int b = 0]`, `int this[long a = K.⏎V, /* c */ …]`, and the four-parameter variant all format to one line, stable on a second pass, with the same lines from CRLF input. Two tests pin both sides of the condition. |
| Hint (09) | closed | The summary of `IsMultiLineAfterLaterJoins` now names `HasElementSplitSignal`, which calls it at `LineBreakListRewriter.cs:617`. The text-only proof passes. |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `sdd/specs/analyzer/RH5109.md` line 12 (`Uses`), line 124 (RH5109-003 `Why:`), line 207 (the sentence after the new example); `sdd/changes/2026-12/member-access-join-list-layout.md` lines 282 and 306 | – (a spec cross-reference names the wrong requirement) | – | PR-introduced | RH5109-003 credits "the join around the `=` of a default value" to FMT-BREAK-047. The `Q` example `void Q(int a⏎= 1, …)` and the change doc's `void P(int a⏎= 1, …)` do the same. FMT-BREAK-047 covers only "an argument of an argument list" and the operator of an *assignment expression*. A parameter's default `=` belongs to an equals-value clause. FMT-BREAK-015 owns the gap in front of that `=` ("The `=` of a parameter's default value is not such an operator wrap … this rule joins it"), and FMT-BREAK-016 places the value behind it ("Inside a parameter list, this requirement does not decide the gap in front of a parameter's default `=`: FMT-BREAK-015 owns it"). The text has no effect on behavior: every member holds (`Q1 a⏎= 1`, `Q2 a =⏎1`, `Q3 int⏎a`, `Q4 nameof(K⏎)`, `Q5 K.⏎V`). For each, the formatter gives one line, RH5109's fix keeps the wrap with one parameter per line (LF and CRLF), and formatting the fix result gives one parameter per line with the wrap joined. Only the requirement named is wrong. The wrong reference goes back to finding 1's evidence text in 09-auditor.md, and decision 11 and the RH5109 follow-up candidate in `00-lead.md` repeat it | Spec author: credit the join in front of a default `=` to FMT-BREAK-015 and the one behind it to FMT-BREAK-016. In `Uses`, replace FMT-BREAK-047 with FMT-BREAK-016 (FMT-BREAK-015 is already listed). Make the example sentence read "(FMT-BREAK-061, FMT-BREAK-015)". Correct the change doc's two sentences the same way. Text only |

Why `pass, text cleanup`: finding 3 is confined to spec prose, the spec's `Uses` row, and the change doc. Nothing compiled reads the `Uses` row. `SpecConsistencyTests` checks only that each listed ID exists, and FMT-BREAK-016 exists. The finding cannot reach compiled behavior, diagnostics, or rule metadata.

### Checked statements

- RH5109-003 `Why:` paragraph. I read `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider` through `apply-fix.sh`: on Q1 to Q5 it writes `<param 1 as written>,⏎<aligned>int b = 0,⏎<aligned>int c = 0`, so it makes no join inside a parameter. The formatter gives one line for each. Formatting the fix result (fixture `g/fixed.cs`) gives `void Q2(int a = 1,⏎int b = 0,⏎int c = 0)` and the same layout for Q3 and Q4. The indexer variants with a comment get no fix (RH5109-004). Without a comment, FMT-BREAK-058 joins them anyway. So "for a reported list … the fix's result differs" holds for every list the fix rewrites.
- RH5109-003 example: the column of `int b` (11) is one right of `(` in `    void P(`, which matches the MUST sentence. The test's expected fix text matches the spec example byte for byte.
- RH5102-003. `apply-fix.sh RH5102` on `M(e⏎.B, y, y)`, `M(x⏎+= 1, y, y)`, `M(e.⏎B, y, y)`, `M(e⏎?.B ?? 0, y, y)`, and `M(x =⏎1, y, y)` gives one line for each (LF and CRLF), and the fixed document has no remaining diagnostic. The "one of them spans several lines" branch: `M(y, () =>⏎{⏎}, y)` and `M(y.GetHashCode()⏎.GetHashCode().GetHashCode(), y, y)` give one argument per line, as FMT-BREAK-013 states.
- FMT-BREAK-061's indexer sentence agrees with FMT-BREAK-012's first sentence and FMT-BREAK-058 ("laid out as every other parameter list is").
- Change doc: the RH5102 row and the indexer section match the outputs above. Status stays `Accepted`.

### Guard scope

_N/A — no predicate, guard, or exemption changed in the repair (production delta proven comment-only). The first audit's table stands for the unchanged code._

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Layout of a wrapped parameter list (FMT-BREAK-012) | Unchanged since the first audit: the formatter (`LineBreakListRewriter`) and RH5109's fix (`RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider`), which builds the layout itself | Two owners. RH5109-003 now records this as a decision (decision 11), with the structural fix as a follow-up candidate. Not a new finding |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `MemberAccessInsideListElementTests.SpecExampleIndexerParameterListThatACommentKeepsFromBeingJoinedIsOneLine` | FMT-BREAK-061 indexer sentence: one line | `main`'s `/* c */⏎int b = 0`; instability; CRLF divergence | `AssertRuleResult` (exact text, LF and CRLF, second pass, phase stability) | Adequate |
| `MemberAccessInsideListElementTests.LineBreakBetweenIndexerParametersThatACommentKeepsFromBeingJoinedKeepsOneParameterPerLine` | Other side (FC-003): a line break between the parameters keeps one per line, and the member access is still joined | A joined list, or `K⏎.V` kept | `AssertRuleResult` | Adequate. The expected column comes from FMT-BREAK-012/020, unchanged on `main` |
| `RH5102…VerifyFixPutsListWrappedOnlyInFrontOfAnAssignmentOperatorOnOneLine` (`\n`, `\r\n`) | RH5102-003: `M(x⏎+= 1, y, y)` gives one line | A wrapped list; a remaining diagnostic; a changed line ending | `VerifyCodeFixWithEndOfLine`: verifier with re-analysis, then an exact-text single application | Adequate |
| `RH5102…VerifyFixPutsListWrappedOnlyInFrontOfAMemberAccessOnOneLine` (`\n`, `\r\n`) | RH5102-003: `M(e⏎.B, y, y)` gives one line | Same | Same | Adequate |
| `RH5109…VerifyListWrappedOnlyInsideAParameterKeepsTheWrapAndGetsOneParameterPerLine` (`\n`, `\r\n`) | RH5109-003 example and `Why:`: the fix result as written, the formatter's one-line result for the input, and one parameter per line after formatting the fix result | A fix that joins inside a parameter; a formatter that keeps the input wrapped; a formatted fix result that rejoins the list | `VerifyEachCodeFixWithEndOfLine` (diagnostics, the verifier's Fix All, each fix applied in turn, exact text, line-ending check) plus `Format` (`FormatSyntaxTree`) and `Assert.AreEqual` | Adequate. A single formatter pass is enough, because the spec states the formatter's result, not its idempotency, which the formatter tests cover |

### Failure classes dismissed

- All production classes (FC-001 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-044): the repair changed no compiled production code (text-only proof above). The first audit's dismissals apply to token-identical code.
- FC-031, FC-037: the one comment change is accurate (the caller at line 617), and `verify-text-only.sh` proves it, not `grep`.
- FC-017: see *Assertion adequacy*.
- FC-033: every new test runs both LF and CRLF, and the code-fix tests check the result's line endings.
- FC-034: the tests use the spec examples' own shapes.
- FC-035: the expected values come from the spec text, and the test implementer saw them fail on `main` where the change doc records a difference.
- FC-032: no compiled change since the cleaner's Release build at 0a1fb2e.
- FC-013: the formatted RH5109 fix result (`void P(int a = K.V,⏎int b = 0,⏎int c = 0)`) is not reported by RH5109. A fix result that the formatter still changes is finding 1's recorded divergence, not FC-013.

### Architecture findings

_None new._ Finding 1's structure (RH5109's fix owning a copy of the FMT-BREAK-012 layout) is decided (decision 11) and recorded as a follow-up candidate.

### Hints

- In the change doc's code-fix table, the RH5102 row writes its Before as `M(e.B,⏎  y,⏎  y);`, with two spaces of indentation. The other rows write `M(e.B,⏎y)` with none. The real output aligns `y` under `e.B`. This is notation only.

### Follow-up candidates

- The RH5109 follow-up candidate in `00-lead.md` (decision 11) cites FMT-BREAK-047 for `void P(int a⏎= 1, int b = 0, int c = 0)`. When the issue manager files it, the shape belongs to FMT-BREAK-015 (in front of `=`) and FMT-BREAK-016 (behind `=`; `void P(int a =⏎1, …)` diverges the same way). The members verified here can go into the issue: `int⏎a` (FMT-BREAK-015), `a⏎= 1` (FMT-BREAK-015), `a =⏎1` (FMT-BREAK-016), `nameof(K⏎)` (FMT-BREAK-059), and `K.⏎V` and `K⏎.V` (FMT-BREAK-061).

## thoenissen/Reihitsu#2061

Pass. The repair did not touch this issue: no file of its spec or tests changed since 941b03a, and the first audit's pass stands.

## Whole run

- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Check 8: the added lines of the repair carry no `TODO`, no commented-out code, and no tracker number.
- Check 9: no edit outside the run's scope.
- Check 10: each new expected value is covered:
  - The indexer one-line result: answer 2A (decision 12).
  - RH5102 `M(e⏎.B, y, y)`: answer 1A (decision 5).
  - RH5102 `M(x⏎+= 1, y, y)` and the indexer other side: unchanged from `main`, demanded by FMT-BREAK-047 and FMT-BREAK-012.
  - RH5109 fix result: unchanged from `main`, demanded by the unchanged MUST of RH5109-003 (decision 11).
  - RH5109 formatter assertions: 1A/2A, and FMT-BREAK-015 for `Q`, unchanged on `main`.
- Check 11: no special case was added.
- I re-ran no test. No finding depends on a test result.
