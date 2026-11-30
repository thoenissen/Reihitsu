Role: auditor
Commit: ae2e819143083d7a112ac689af1b0b9cffd2cf44
Verdict: pass, text cleanup (#1816: pass, text cleanup; #1723: pass)

Repair round 1 audit. My prompt held no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## thoenissen/Reihitsu#1816

### Scope

This audits the repair delta against `1f67c78262e77683b4ef82a7497803e7681f2546`.

- Head: `ae2e819143083d7a112ac689af1b0b9cffd2cf44`. `git rev-parse HEAD` confirms the checkout is the head.
- Base: `origin/main` `2857c2008c8e34ed450bd5358e9509e772325873`. It matches `git ls-remote origin refs/heads/main`, and `git merge-base --is-ancestor origin/main HEAD` holds.
- The repair diff matches `11-implementer.md` and `12-test-implementer.md`. Outside `sdd/work/`, it changes three production files (`FormatCommandHandler.cs`, `PipelineTraceCommand.cs`, `PlaygroundFormatter.cs`) and adds one test file (`DocumentSkipReasonMembersTests.cs`). No spec, change doc, or other surface changed. Scope did not grow.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | All three members the finding named now list every member of `DocumentSkipReason`. Each also throws `UnreachableException` with the value in `default`. The three members are `FormatCommandHandler.GetSkipResult`, `PipelineTraceCommand.GetInvalidTraceExitCode`, and `PlaygroundFormatter.Format`, which lists `None` and `Generated` together as its formatting path. I re-ran `rg -n "DocumentSkipReason" src tests` and found no fourth switch. `FormatSyntaxTree` and `FormatDocumentAsync` still compare against `None`, and that comparison holds for any new value. In the CLI, the throw happens inside `ProcessFileAsync`'s `try`, so its `catch (Exception)` reports the file as `Error processing …` with `FileProcessResult.Error`. It is no longer reported as unchanged. In the trace, the throw escapes `TracePasses` before `ExecuteFormattingPass` runs. In the Playground, the throw escapes `Format`. Output for the four existing values is unchanged: each value maps to the same statement as before. |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `tests/Reihitsu.ArchitectureTests/Formatter/DocumentSkipReasonMembersTests.cs` (whole file; line 21) | – | – | PR-introduced | There are two form deviations in the new test file. (a) The file has no UTF-8 BOM. `.editorconfig` sets `charset = utf-8-bom` for `[*.cs]`, and the run's other two new C# files (`DocumentSkipReason.cs`, `CliGeneratedSkipEndToEndTests.cs`) have the BOM. Its first bytes are `75 73 69` (`usi`). (b) The method summary ends with a period (`… names them.`). 971 of the 973 summaries in `Reihitsu.ArchitectureTests` end without one. Neither changes a token, a test outcome, a diagnostic, or rule metadata. No CI check or architecture test enforces either, and 21 tracked test files already lack the BOM. | Save the file with a BOM and drop the trailing period of the method summary. |

Why finding #2 counts as text cleanup: (b) is a documentation comment. (a) is a file encoding, not a comment. A BOM is outside the token stream, so adding it changes no token and no compiled behavior.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| CLI: which reason names a file as skipped, and which formats it | The value of `ReihitsuFormatter.GetDocumentSkipReason(syntaxTree, ct)`, every member listed | `FormatSyntaxTree` (`!= None` skips) | `None` returns `null`, so the file goes to `FormatSyntaxTree`, which formats it. The three other members return a skip result before `FormatSyntaxTree` is called. An unlisted value throws and the file is reported as an error | holds |
| Trace: which reason stops tracing | The same query, every member listed | `FormatSyntaxTree` / `FormatDocumentAsync` (`!= None`) | Only `None` reaches `ExecuteFormattingPass`. This is the parity that `3319715` restored, and it now also holds for a future value | holds |
| Playground: which reason shows a message, and which goes through the formatter | The same query, every member listed | PLAY-006 and PLAY-009 (Q1 = A). `FormatSyntaxTree` returns generated input unchanged | `SyntaxErrors` shows the list, and `HiddenCode` shows the message. `None` and `Generated` go through `FormatSyntaxTree`, as before the repair, when `Generated` fell through. The inline comment says that generated input comes back unchanged with nothing reported, and FMT-PIPE-006 and FMT-UNSUP-002 confirm it | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Ordered whole-document skip reasons | Unchanged by the repair. `ReihitsuFormatterHelpers.GetDocumentSkipReason` owns the order, and `rg -n "DocumentSkipReason" src --glob '*.cs'` finds no new owner | one owner |
| Reason → caller text or exit | The three switches, each with its own text, as the issue requires. The repair adds no shared text | intended, per caller |
| The member set of `DocumentSkipReason` | The enum, plus the expected list in `DocumentSkipReasonMembersTests`. The test exists to pin the member set, and its message names the callers to update. A second statement of it is the purpose of the test (decision 11), not drift | intended |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentSkipReasonMembersTests.DocumentSkipReasonMembersAreTheOnesEveryCallerLists` (new) | The members of `DocumentSkipReason` are exactly `None = 0`, `SyntaxErrors = 1`, `Generated = 2`, and `HiddenCode = 3`, in declaration order | A member added, removed, renamed, or renumbered. `12-test-implementer.md` records the test failing with a probe member | `Enum.GetValues<T>` + `Assert.AreSequenceEqual` over `"name = value"` strings. This pins names and values together, not only the count | adequate. The test cannot show that a caller handles a new member, and no test can (decision 5). The throwing defaults make each caller fail on the first test that reaches the new reason. The message names all three callers, the owner, and the specs |

The repair changes no expected value of any other test. `11-implementer.md` records the CLI 482/1-skipped and Playground 113 results with the repair in place, and `13-cleaner.md` records the build.

### Failure classes dismissed

- FC-001, FC-002, FC-003: The repair narrows no guard. Each switch is the same decision as before, with every member listed explicitly.
- FC-004, FC-005, FC-019 to FC-027, FC-029, FC-036: No token, trivia, literal, or declaration is edited.
- FC-006, FC-007 to FC-009, FC-018, FC-030, FC-043: No code fix changes.
- FC-010 to FC-014, FC-028: No formatter phase or entry point changes.
- FC-015, FC-016: Walked under *Policy ownership* and *Previous findings*. Finding #1's sibling hazard is gone in all three callers.
- FC-017: Walked under *Assertion adequacy*.
- FC-031: The summaries of `GetSkipResult`, `GetInvalidTraceExitCode`, and `PlaygroundFormatter.Format` describe the new listing and throw. The trace summary says a new reason "throws here … instead of being traced as if it were formatted", which matches the code. The CLI summary says "instead of being reported as an unchanged file", which also matches: the error path reports the file through `catch (Exception)`. The inline comment in the Playground's formatting case is accurate. The inline comment in `GetSkipResult` still holds.
- FC-032 to FC-035: No reproduction is involved, and no output changes.
- FC-037: The prompt makes no text-only claim.
- FC-038 to FC-042: Nothing is declared, and the precheck is unchanged.
- FC-044: Nothing computed elsewhere is modelled.
- Matrices: none applies. No token is removed, no gap is touched, no node type is handled, no `SyntaxFactory` node is built, and no element is picked by position.

### Other checks

- Check 7: `UnreachableException` fits a query result that should not occur. It exists in net11.0, the target of the CLI and the Playground. The Playground's switch-section braces come from `scripts/format.sh`. Each existing value runs the same statement as before. Moving `var result` into the formatting case adds no allocation and no extra call.
- Check 8: The added lines hold no `TODO`, no commented-out code, and no tracker number. The test message cites spec IDs and source paths only.
- Check 9: `scripts/lane-check.sh behavior-change` returned "confirmed — claimed behavior-change, diff needs behavior-change". Every repair path is one the handovers name.
- Check 10: The repair adds or changes no expected value of a visible surface. The new test pins an internal enum's members, which an end user never sees.
- Check 11: The repair adds no special case.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1723

The repair does not touch this issue's change. In the Playground, the switch still reads both the skip and the PLAY-006 list from `ReihitsuFormatterHelpers.GetSyntaxErrors`, through `GetDocumentSkipReason` and `GetSyntaxErrors`. The first audit's pass stands. Findings, guard scope, policy ownership, assertion adequacy, architecture findings, hints, and follow-up candidates: _N/A — no change in this round._

## Whole run

- State: HEAD is `ae2e819143083d7a112ac689af1b0b9cffd2cf44`. `origin/main` is `2857c2008c8e34ed450bd5358e9509e772325873`, which matches `ls-remote` and is an ancestor of HEAD.
- `scripts/lane-check.sh behavior-change`: confirmed.
- I re-ran no tests. Finding #1's closure rests on static tracing, on the focused results in `11-implementer.md` and `12-test-implementer.md`, and on the cleaner's build. Finding #2 rests on the file's bytes (`od`) and on `rg` over the summaries.
- Repository changes: this handover only.
