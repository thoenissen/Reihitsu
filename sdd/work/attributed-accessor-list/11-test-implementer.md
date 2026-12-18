Role: test implementer
Commit: 8e52131
Verdict: #1552: tests written (none needed); #2059: tests written

Repair round 1, for decision 12 of `00-lead.md` (finding #1 of `09-auditor.md`). My prompt said the code is expected to already pass these tests. I treated that as a forecast, not as an expected value. Every expected value comes from the change doc's subsection *Formatter — a line break the phase joins inside the list* and FMT-BREAK-024's reworded bullets (10-spec-author.md *Examples for the tests*). No value was taken from a patched build (FC-035).

## thoenissen/Reihitsu#1552

### Tests
_None._ The repair does not touch the initializer bullet or #1552's cells (10-spec-author.md).

### Not covered, and why
Nothing new to cover. `Q` in the #2059 table also has an initializer, and it passes.

### Commands
_None new._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributedAccessorListInsideJoinTests.cs`, short form `AALIJ`. It holds one test per member of the change doc's example, all on `AssertRuleResult`, which checks LF and CRLF, a second pass, and phase stability. "Main" means a temporary worktree of 42be213, with the new test file copied in and run. It confirmed that the changed cells pin the change and the unchanged cells hold on both sides.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AALIJ.PropertyWithMemberAccessWrappedBehindTheDotInAnAccessorAttributeArgumentKeepsTheListOnItsLine` (`P`; also the bullet's second example) | FMT-BREAK-024 | AssertRuleResult | passes (fails on main: laid out) |
| `AALIJ.SecondAccessorWithMemberAccessWrappedInFrontOfTheDotKeepsTheListOnThePropertyLineBehindAnInitializer` (`Q`, leading-dot join, `= 1`) | FMT-BREAK-024 | AssertRuleResult | passes (fails on main) |
| `AALIJ.IndexerWithMemberAccessWrappedInAnAccessorAttributeArgumentKeepsTheListOnItsLine` (indexer) | FMT-BREAK-024 | AssertRuleResult | passes (fails on main) |
| `AALIJ.QualifiedNameWrappedInAnAccessorAttributeArgumentBeforeTheLayoutKeepsTheListOnItsLine` (`R`, joined before the layout) | FMT-BREAK-024 | AssertRuleResult | passes (passes on main) |
| `AALIJ.LineBreakBetweenTheAccessorAttributeListAndItsAccessorLaysTheListOut` (`S`, kept side, FC-003) | FMT-BREAK-024 | AssertRuleResult | passes (passes on main) |
| `AALIJ.KeptBinaryOperatorWrapInAnAccessorAttributeArgumentLaysTheListOut` (`T`, kept side, FC-003) | FMT-BREAK-024 | AssertRuleResult | passes (passes on main) |
| `RH5530…AnalyzerTests.VerifyDiagnosticForAccessorAttributeWithMemberAccessWrappedInItsArgument` (`P` judged as written; spec author's check: RH5530 reports it) | RH5530-001, SHARED-ATTR-006 | Verify | passes |
| `RH5530…FormatterTests.VerifyFormatterJoinsMemberAccessWrappedInAccessorAttributeArgumentAndKeepsTheListOnItsLine` (`P`; the formatter's output is analyzer-clean, LF and CRLF; FC-013) | — | VerifyFormatter(source, fixed) | passes |

No test fails on 8e52131.

Existing tests whose output the change doc changes: `rg -U` over `tests/` for an accessor attribute argument wrapped behind or in front of a dot (`\[A\(int\.\s*\n`), for `{ [X]⏎get;`, and for `{ [A(1⏎`. It found only `AAJD.IndexerWithWrappedMemberAccessInAParameterAttributeArgument…`, which is a parameter's attribute and lies outside the list, so it is unchanged. `ContinuationJoinTests:692` (`private⏎set;`) has no accessor attribute. No existing test pinned the laid-out output of the changed cells.

### Not covered, and why
- **The other inside-list joins the auditor listed** (`nameof(C.⏎Q9)`, the `return:` target, `R4` with `init` and CRLF; `private⏎set;`, `[A⏎(1)]`, `[A(⏎1)]`, `[A(nameof⏎(P3))]`): decision 12 asks for chain-joined property and indexer cells plus one before-layout cell. No code change is asked, so these cells add no condition. `Q` (second accessor, initializer) and `R` (before-layout join) are the representatives. Every test runs under CRLF through `AssertRuleResult`.
- **Comment or directive in the joined gap** (`[A(int. // c⏎MaxValue)]`): the comment keeps the line break. That is the kept side already pinned by `AAJD.BlockCommentKeepingTheParameterAttributeListWrapped…` and `S`/`T`, and the repair adds no condition there.
- **RH5530 code fix on `P`**: the spec author recorded that it converges by moving `get` down, as for the other 2A joins (SHARED-ATTR-006), and decision 12 keeps it. No new condition.
- **Node-level targets, analyzers other than RH5530**: no code change, and RH5531 reports nothing on the output (10-spec-author.md).

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributedAccessorListInsideJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyDiagnosticForAccessorAttributeWithMemberAccessWrappedInItsArgument|FullyQualifiedName~VerifyFormatterJoinsMemberAccessWrappedInAccessorAttributeArgumentAndKeepsTheListOnItsLine"
```

### Follow-up candidates
_None._

## Whole run
- Runs on 8e52131 (timing log): the formatter filter passed 6 of 6, and the analyzer filter passed 2 of 2. The log's fourth `test-implementer` line (`result=failure`, 3 of 6) is the run on the temporary main worktree described above, not a run of this branch. That worktree is removed.
- Formatting: I ran `scripts/format.sh` over the three changed test files. It rewrote only the new formatter file.
- No production code touched.
