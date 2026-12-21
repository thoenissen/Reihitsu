# More parallel runs — planning inventory (2026-12-21)

Base: `origin/main` 68909056. Read-only survey; Before outputs observed in a detached scratch worktree of `main` (built, then removed).

Runs in progress / reserved that the plan avoids: claim PR #2383 (#2250 #2232; its 50 files), R9 now claimed as PR #2402 (#2105 #2106 only — #2097 is closed), #2399 (PR #2400), #2398 (PR #2401), and next after #2383: #2370 (`documentation/rules/`, `sdd/specs/analyzer/`), `#2357 #2358` (horizontal spacing). PRs #2400–#2402 carry only `sdd/work/` files so far.

## Task B — candidates and rejects

| Issue | Milestone | Lane | Files | Conflicts | Needs decision? | Obsolete? |
|---|---|---|---|---|---|---|
| #1460 RH8309 fix comment | 1.11.0 | docs | `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` (comment in `CreateReorderChanges`, line ~111) | none | no | no — the comment still calls `<inheritdoc>`, `<seealso>`, `<include>` "unknown or custom" although all three are in `XmlDocumentationElementOrderingUtilities.CanonicalElementOrder` |
| #1477 RH5304 fix on statement and expression-body targets | 1.12.0 | tests | `tests/Reihitsu.Analyzer.Test/Formatting/RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests.cs` (the issue's `src/` path is stale) | none; the fix delegates to the formatter, but no running formatter run touches object/collection initializers (R9 = orderby / type gaps; #2383 = embedded statements, `if` braces) | no | no — RH5303 has the assignment-statement and expression-body cells, RH5304 has none |
| #1562 RH5020 vs formatter, comment above a section's `break` | 1.10.0 | tests (behavior already on `main`, maintainer comments 2026-11-05 / 11-16: only the regression test is missing) | a formatter regression test under `tests/Reihitsu.Formatter.Test/Regression/BlankLines/` (new file or a new method), optionally an RH5020 analyzer test on the formatted output | none (#2383's formatter tests are under `Regression/LineBreaks/`) | no | partly — behavior done; no test with the issue's input found on `main` |
| #1819 FMT-BLANK-019 `[⏎⏎]` | 1.10.0 | tests | `tests/Reihitsu.Formatter.Test/Regression/BlankLines/ClosingBracketBlankLineTests.cs` (one cell) | none | no | mostly — FMT-BLANK-019 on `main` already states "`P(⏎⏎)` or `[⏎⏎]`, where it is removed", and `PositionalPatternClosingParenthesisBlankLineTests.SpecExampleRemovesBlankLineInConstructWithNoElement` pins the list-pattern and positional cells; only the collection-expression `int[] F = [⏎⏎];` cell is untested. The lead may instead ask to close (escalation 4) |
| #1615 SHARED-DIAG-004 wording | 1.11.0 | docs | `sdd/specs/shared/diagnostics.md` (SHARED-DIAG-004), possibly `sdd/specs/shared/nested-types.md` | none (shared specs, not `sdd/specs/analyzer/`) | no (wording only, existing tests pin behavior) | no — the exclusion list still names only RH7104–RH7106 (+ RH8201/RH8203), no SHARED-NESTED-002, no RH8306 |
| #1394 item 12: disabled text keeps its line ending in a fix | 1.12.0 | docs (tests if the lead adds a characterization test) | `sdd/specs/shared/code-fixes.md` (SHARED-FIX-008), possibly an RH4106 CRLF/disabled-text test | none now; #2290, #2291, #2254 (not running) also touch `code-fixes.md` later | no (decided in round 9, option (a)) | partly — items 8 and 10 done; SHARED-FIX-003 already counts disabled text's line breaks as content, but SHARED-FIX-008 still names only literals and comments |
| #1641 `TokenGapUtilities.HasLineBreakBetween` summary | 1.10.0 | docs (text-only, `verify-text-only.sh`) | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/TokenGapUtilities.cs` | logical link with #2383: the summary is to say which line-break constructs decide on which line-start predicate, and #2383 changes line-break-phase line-start decisions (`SyntaxTokenPositionUtilities.cs`, `LineBreakContainedBlockRewriter.cs`) → **after #2383** | no | no — summary unchanged since #1671 |
| #2397 ArchitectureTests: public Core member without production caller | Backlog | tests (bug-fix if `FluentChain.AttachedParts` is removed) | `tests/Reihitsu.ArchitectureTests/` new test; possibly Core removals, `sdd/specs/shared/fluent-chain-layout.md`, `sdd/specs/README.md` (spec index — registry) | logical link with every run that adds or drops a public `Reihitsu.Core` member: #2383 (`SyntaxTokenPositionUtilities.cs`), #2015 (may move the parser to Core), #2209 (`RewriteParseUtilities`); the issue says a first run may find further dead members, so the removal set is open → **after #2383, not beside #2015/#2209** | no | no |
| #2164 apply-fix RH8402 / `--config` | 1.11.0 | tooling (or docs if only the README sentence) | `scripts/README.md`; with `--config`: `scripts/apply-fix.sh`, `src/Reihitsu.Tooling/CodeFixRunCommand.cs`, tests in `tests/Reihitsu.Tooling.Test` | `CodeFixRunCommand*` tests with #2398 (PR #2401, may share `SplitLines`), `CodeFixRunCommand.cs` with #2015 → **after #2398 merges, not beside #2015** | no (internal choice; lead decides) | no — only the diagnostics-only section names RH8402 |
| #2254 code fixes carry no elastic trivia | Backlog | bug-fix | `sdd/specs/shared/code-fixes.md`, code-fix test bases (every code-fix test), attribute-merge fixes, RH3005 fix | triage: after #2253 (closed) **and after the `code-fixes.md` runs** (#2290, #2291 open); a new check over all fixes may fail other fixes → file set open | no | no |
| #2216 Playground AOT | Backlog | tooling | `.github/workflows/deploy-pages.yml`, `src/Reihitsu.Playground/Reihitsu.Playground.csproj` | none | **yes** — triage reserved the download-size/load-time trade-off for the maintainer; also needs the `wasm-tools` workload | no |
| #1661 SHARED-COMMENT-001 `/***` | 1.10.0 | docs per label | `sdd/specs/shared/comment-placement.md`, FMT-STRUCT-030 and others | — | **yes** — issue asks to choose the compiler's or the text's reading; the text test still admits `/***`; choosing may change diagnostics under `DocumentationMode.None` | no |
| #1572 SHARED-COMMENT-012 for every construct | 1.10.0 | tests | `sdd/specs/shared/comments.md` + every construct spec incl. `line-breaks.md` | R9 (`line-breaks.md`), #2383; tied to #1864's decision | possibly (construct whose output would change) | no |
| #1563 FMT-BREAK-008 comment before a section block | 1.10.0 | tests | `sdd/specs/formatter/line-breaks.md` | R9 (`line-breaks.md`); switch sections near #2383 | possibly (issue names an open question) | no |
| #1564 FMT-BREAK-033 documentation mode | 1.10.0 | tests | `sdd/specs/formatter/line-breaks.md` | R9 (`line-breaks.md`) | no | no — after R9 |
| #2130 FMT-BREAK/FMT-STRUCT Why sentences | 1.12.0 | docs | `sdd/specs/formatter/line-breaks.md`, `structural-transforms.md` | R9 (`line-breaks.md`) | no | no — after R9 |
| #1053 rule pages RH8001–RH8018 | 1.11.0 | docs | `documentation/rules/RH8001.md`–`RH8018.md` | reserved for #2370; open questions in #1037 | yes (report goal asks to decide) | no |
| #2074, #1864 SHARED-COMMENT-012 line starts | Backlog | bug-fix | formatter line-break rewriters, `line-breaks.md`, `comments.md` | R9, #2383 | yes (output) | no |
| All other open issues of 1.10.0, 1.11.0, 1.12.0 | — | behavior-change / new rule | — | — | yes (output questions or behavior changes) | not checked |

## Proposed `/squad` lines

Start now (no shared file with each other or with #2383, #2400–#2402; only `sdd/specs/requirement-ids.txt` may be shared):

```
/squad #1460
/squad #1477
/squad #1562
/squad #1819
/squad #1615
/squad #1394
```

After-merge list:

| Run | Predecessors |
|---|---|
| `/squad #1641` | #2383 |
| `/squad #2397` | #2383; not beside #2015 or #2209 |
| `/squad #2164` | #2398 (PR #2401); not beside #2015 |
| `/squad #2015` | maintainer answer 1; #2398 (PR #2401) unless its final diff leaves `CodeFixRunCommandLanguageVersionTests.cs` alone; not beside #2164 or #2397 |
| `/squad #2209` | maintainer answer 2; not beside #2397; serialize with #2370 only if #2370's sweep reaches `sdd/specs/analyzer/RH3002.md` |
| `/squad #1564`, `/squad #2130` | R9 (PR #2402) |

## Task A — maintainer questions (verbatim)

**1 · CLI and repository tools · the message for an invalid `--lang-version` value (#2015)**

Input: each command below, given the value `99`, which is no C# language version.

| Command | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| `reihitsu-format --check --lang-version 99 src` | `Invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.` | unchanged | unchanged | `invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.` |
| `scripts/trace.sh src/A.cs --lang-version 99` | `trace: invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.` | unchanged | `trace: Invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.` | unchanged |
| `scripts/apply-fix.sh RH3002 fixtures --lang-version 99` | `apply-fix: invalid value for --lang-version: '99'. Expected …` (same sentence) | unchanged | `apply-fix: Invalid value for --lang-version: '99'. Expected …` | unchanged |
| `scripts/compile-fixture.sh fixtures --lang-version 99` | `compile-fixture: invalid value for --lang-version: '99'. Expected …` (same sentence) | unchanged | `compile-fixture: Invalid value for --lang-version: '99'. Expected …` | unchanged |

The rows are complete: these are all commands that take `--lang-version`. In every row and under every option the usage text follows on standard error and the exit code is 2. The message for a missing value (`Missing value for --lang-version.` in the CLI, `<tool>: missing value for --lang-version.` in the tools) and the handling of a repeated option (the CLI takes the last value, the tools refuse a second one) are not part of this question and stay as they are.

- **A** — every command keeps today's text; the sentence is written in one place and each command keeps the capitalization its other argument errors use.
- **B** — one text with a capital `I` everywhere; the tools' message then starts differently from their other argument errors.
- **C** — one text with a lower-case `i` everywhere; the CLI's message then differs from its own `Invalid value for --max-line-length: …` and `Invalid value for --max-parallelism: …`, and its documented error list changes.

Why A: nobody sees a change, and each command's errors keep reading alike; the tools' lower-case start was decided together with their `--lang-version` option.

**2 · RH3002 · Statement must not use unnecessary parentheses — pairs in very long lists (#2209)**

Input — once in a method of a few statements, and once in a method whose block holds more statements than the size bound of option A (for example more than 1 000 statements, each with a reported pair such as `s = (a);`):

```csharp
public async Task M(Task task)
{
    for (await (task); ; )
    {
        break;
    }
}
```

Before (`main`): `(task)` is not reported, at any size — without the pair the parser would read `await task` as the declaration of a variable `task` of type `await`. The analysis time grows with the square of the reported pairs in one list: eight times the pairs took 38 to 93 times as long, and one call `M((a), (a), …)` with 8 001 reported arguments took 472 s.

After, A — bound the check by size:
- below the bound: `(task)` not reported, as today;
- above the bound: `(task)` reported, and the fix writes `for (await task; ; )`, which no longer compiles as written.
Analysis time becomes linear.

After, B — check all removals of a Fix All together, falling back to the single-pair check where they differ: `(task)` not reported, as today. A pair whose own removal misreads but whose removal together with the others does not would be reported, and its single fix would then break the code; no such input was found, the difference is derived from reading. Analysis time becomes linear where the combined check passes.

After, C (recommended) — unchanged: `(task)` not reported at any size; the rule's spec states that analysis time is quadratic in the number of reported pairs of one list, and the analyzer's stale claim that its cost does not grow with the document is corrected.

Why C: the cost appears only from about a thousand reported pairs in one list, a size of generated code, which the analyzers skip, while A and B buy speed there with diagnostics whose fix can break the code; hand-written code reaching such sizes would change the pick.

### File sets and start

- **#2015** — `src/Reihitsu.Cli/Program.cs`, `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs`, `src/Reihitsu.Tooling/CodeFixRunCommand.cs` (also serves `CompileFixtureCommand.cs`), the one shared owner (a new file in `Reihitsu.Core`, or beside `src/Reihitsu.Formatter/Utilities/LanguageVersionResolver.cs`), tests `tests/Reihitsu.Cli.Test/Unit/ProgramTests.cs`, `PipelineTraceCommandLanguageVersionTests.cs`, `tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandLanguageVersionTests.cs` (and the compile-fixture language-version tests); with B or C also `sdd/specs/cli/reihitsu-format.md` (CLI-002) or the tooling change doc's texts, and a change doc. The earlier pairing with #2187 is void (#2187 merged as #2392). Start: after answer 1 **and** after #2398 (PR #2401) merges, because #2398 may touch `CodeFixRunCommandLanguageVersionTests.cs` (its own `SplitLines`); not beside #2164 (`CodeFixRunCommand.cs`) or #2397 (Core). No overlap with #2383, R9, #2399.
- **#2209** — `src/Reihitsu.Core/RewriteParseUtilities.cs` (doc comment; code with A or B), `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `RH3002TypeArgumentListUtilities.cs` (A/B), `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`, `sdd/specs/analyzer/RH3002.md`, a change doc with A or B. Its triage predecessor #2210 is closed. Start: right after answer 2, beside the running runs (no shared file); `sdd/specs/analyzer/RH3002.md` lies in #2370's area, whose examples do not include RH3002 — serialize only if #2370 reaches it; not beside #2397 (public Core member).

### Before verification

- 1: observed on `main` with the built CLI: `reihitsu-format --check --lang-version 99 <dir>` → the `Invalid value …` line, the usage text, exit code 2; `--lang-version` last → `Missing value for --lang-version.` Tool texts read from `PipelineTraceCommand.cs:616`, `CodeFixRunCommand.cs:154`, and pinned by `PipelineTraceCommandLanguageVersionTests.cs:254` and `CodeFixRunCommandLanguageVersionTests.cs:330`; the lower-case start of tool errors is decided in `sdd/changes/2026-11/tooling-lang-version.md:115`.
- 2: `scripts/apply-fix.sh --diagnostics-only RH3002` on `main`: `for (await (task); ; )` not reported, `for (await ((task)); ; )` reports the inner pair only. With the parse check disabled in the scratch copy, `(task)` and the outer pair of `((task))` are reported — so the parse check alone keeps the pair that option A would report beyond the bound. Timing figures are the issue's and the maintainer's 2026-12-12 comment, not re-measured.
