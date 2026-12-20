# Lead — max-line-length

- Issue: thoenissen/Reihitsu#2227 (`agent-filed`: goals are proposals; visible outputs stay the maintainer's).
- Slug: `max-line-length`. Branch: `claude/happy-hawking-4rbffp` (session-designated). Draft PR: thoenissen/Reihitsu#2308.
- Base at claim: `94398a0`.

## Intake check

Text goals (specs `shared/configured-limits.md`, `analyzer/RH0001.md`, `cli/reihitsu-format.md`) read on `main`: no file names `maximumLineLength`, `--max-line-length`, or a `formatting` section; the CLI spec lists reading `reihitsu.json` as a non-goal. The goal does not hold yet; the run goes on.

## Lane

**Behavior change** — a new configuration setting, a new CLI option, and the CLI reading `reihitsu.json` are requested new behavior across analyzer (RH0001), CLI, formatter options, and code fixes, with a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. No role skipped.

## Maintainer answers

- 1.9.0 question round (2026-12-11, recorded on the `coordinator` branch, `sdd/work/coordinator/state.md` and `inventory/survey-1.9.0.md`), question 2, answer **A**: `reihitsu.json` gets a section `formatting` with the setting `maximumLineLength`, default 150; the CLI reads the nearest `reihitsu.json` above each file and takes `--max-line-length <n>` to override it; the code fixes read the same file the analyzers already read. The issue text restates this answer and adds: RH0001 reports an invalid value as it reports other invalid settings; no analyzer reports an over-long line; this run wraps nothing and formatted output does not change.
- Batch 1 (2026-12-20), maintainer answered "1 as recommended, 2 as recommended, 3 as recommended":
  - **1 → B2**: for a nearest `reihitsu.json` that cannot give the limit, the CLI writes one `Warning: <path>: <RH0001 problem text>. Using the maximum line length <n>.` per configuration file on standard error (before the output of the first file that uses it, stable across `--max-parallelism`, after the confirmation prompt, not when only skipped files use it), and also warns for every RH0001 problem inside the `formatting` section or about the section itself even when a limit is taken; unreadable / non-UTF-8 file: `Warning: <path>: the file could not be read (<system message>). Using the maximum line length 150.`; exit code unchanged. `--max-line-length` skips reading. Exact-name `reihitsu.json` only; `Formatting` section is not the section. Rows as asked in the batch (lead's chat message).
  - **2 → A**: RH0001 texts for the `formatting` section as in change doc visible output change 1.
  - **3 → A**: `--max-line-length` texts and parsing as in change doc visible output change 2 (as `--max-parallelism`, last wins, usage lines).
  - The maintainer also asked to merge `main` again (done in the spec-author amendment stage; conflict in `sdd/specs/shared/code-fixes.md`).
- Batch 2 (2026-12-20), reply to the unsupported-file question: the maintainer states a rule of their own instead of picking an option: when the configuration is not right, the CLI should abort at once, since in the worst case everything could be formatted wrong. That way the unsupported report never comes up. This supersedes answer 1 (B2) for the CLI. Being confirmed (batch 3) with concrete rows before anything is built on it; test implementer told to hold CLI tests for invalid configuration files.
- Batch 3 (2026-12-20), confirming the abort rule: **1A** an invalid configuration stops the run before any file is read, formatted, or written: one `Error: <path>: <RH0001 problem text>` line per problem of every bad configuration file, in path order, on standard error; exit code 2; no summary line, no confirmation question; same in `--check` / `--dry-run`. **2A** every problem RH0001 reports in the file stops the run (also `Formatting`, problems only in other sections, unreadable / non-UTF-8, empty, `[ ]`). **3A** every nearest `reihitsu.json` of every selected `.cs` file is checked up front, skipped files included. **4A** with `--max-line-length` the file is not read and nothing stops the run — "for now; this would change once there are more settings". **5**: instead of an option, the maintainer proposes that code fixes do not wrap at all, i.e. pass int.MaxValue — a new rule, confirmed in batch 4 before anything is built on it. Test implementer told to hold code-fix limit tests too.
- Batch 4 (2026-12-20), confirming question 5: **1A — code fixes never wrap**: "no new line breaks through a code fix". A code fix passes no limit (int.MaxValue) whatever `reihitsu.json` says (120, absent, or invalid); RH0001 and the CLI stay as answered. This replaces the code-fix part of the 1.9.0 answer 2A (code fixes reading the limit from `reihitsu.json`).
- Batch 5 (2026-12-20): `Error:` lines for configuration paths that differ only in case — **A**, ordinal (byte) order: `/work/src/B/…` before `/work/src/a/…`. Matches the code and `ProblemsOfSeveralConfigurationFilesAreWrittenInOrdinalPathOrder`; decision row 14 now rests on this answer.
- Was open per the issue: how the CLI reports an unreadable or invalid `reihitsu.json` where the CLI spec's existing error handling does not decide it — an output question if the spec author finds it undecided.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Who decides the value a `reihitsu.json` gives for the CLI | The CLI references `Reihitsu.Analyzer` and uses `ConfigurationManager` (internals visible to the CLI, `AdditionalText` adapter); no private parser, no move to Core | One owner of RH0001's rules and texts with the smallest change; a private parser copies the rules (FC-015) | Internal structure | — |
| 2 | skeptic | Where the default 150 lives | One constant, the formatter's; the reader and CLI lookup return "no value" | One statement of the default | Same value everywhere | — |
| 3 | skeptic | How SHARED-FIX-014 holds at every code-fix call site | Architecture test over `Reihitsu.Analyzer.CodeFixes` calls of the node-level entry points, plus a unit test of the code-fix reader; optional parameter on the entry points | Required parameter would touch ~553 test calls; unenforced optional parameter hides misses | Tests and API are internal | — |
| 4 | skeptic | File-name matching for the CLI lookup | Probe the exact name `reihitsu.json` per directory; CLI-026 worded to match. Shown as a boundary row in output question 1 | Case-insensitive matching on Linux needs ancestor listings and adds an undecided unlistable-directory case | The one visible boundary (a `Reihitsu.json` on a case-sensitive file system) is shown to the maintainer in question 1 | — |
| 5 | skeptic | CLI-026 restates SHARED-LIMIT-001 | CLI-026 references SHARED-LIMIT-001/-003 (subject widened to the CLI) so CLI and code fixes agree by construction | One statement of the rule | Spec wording | — |
| 6 | skeptic | FMT-PIPE-037 untestable wording; tests that cannot fail on `main` | Word it as "the formatting context of the run, and every copy of it, carries the value"; tests check the context per entry point and `WithKeptParts`; `ISourceFormatter.FormatSyntaxTree` takes the length so CLI tests see the value per file | Requirements need tests that fail on `main` | Internal seams | — |
| 7 | skeptic | The CLI reads `reihitsu.json` through its decoding path (CLI-009) | Yes | A BOM/UTF-16 file reads as the analyzer reads it | Agrees with the analyzers | — |
| 8 | skeptic | Issue goals: RH0001 rule page; "code-fix test shows the limit reaching the formatter" | Rule page unchanged (stays true); replaced by decision 3's tests | `agent-filed` goals; no visible output shows the value yet | Nothing visible changes | — |
| 9 | spec author 03 | Several problems in one file under B2 | One warning line per problem, in file order (e.g. a repeated setting with an invalid first value gives two lines, both ending "Using the maximum line length 150.") | Answered pattern: answer 1 B2 warns "for every problem" inside the section | Covered by answer 1 (B2) | 0f991eea |
| 10 | spec author 03 | Root that is not an object (`[ ]`) | Warning, as for invalid JSON | Answered pattern: answer 1 B/B2's reason (a configured limit that is not in effect is named) gives one output | Covered by answer 1 (B2) | 0f991eea |
| 11 | spec author 03 | Requirement-ID collision after the merge: main added its own FMT-PIPE-037 | This run's requirement is FMT-PIPE-040 everywhere; handovers 01/02 and rows above that say FMT-PIPE-037 for this run mean FMT-PIPE-040 | IDs are unique | Internal | 0f991eea |
| 12 | batch 3/4 | Owner of the code-fix no-wrap value and its enforcement | Revises rows 2 and 3: code fixes do not read `formatting.maximumLineLength` (no code-fix reader for it; SHARED-LIMIT-001 is not widened to code fixes for this setting); every code-fix call of a formatting entry point passes the one "no limit" value (int.MaxValue), enforced by the call-site architecture test of row 3; the default 150 stays the formatter's one constant for callers that pass nothing | Answer batch 4 1A; one statement of "fixes don't wrap" | Decided by the maintainer's answer | — |
| 13 | batch 3 | How the CLI's up-front check relates to RH0001 | Row 1 stands: the CLI uses `ConfigurationManager`'s problems (RH0001's own texts) for the abort lines | One owner of the rules and texts | Texts are RH0001's, answered in batch 3 | — |
| 14 | spec author 05 | Error-line text and "path order" of batch 3 answer 1A | `<problem>` is RH0001's description without the "The reihitsu.json configuration is invalid: " prefix (as shown in the batch-3 rows); unreadable file: `the file could not be read (<message>).`; several files ordered by full path, ordinal | Matches the rows the maintainer answered | Shown in batch 3 | 0643186a |
| 15 | test implementer 06 | Code-fix calls of `OrganizeUsingDirectivesInDocumentAsync` / `FormatDocumentationElementInDocumentAsync` outside SHARED-FIX-014 | Follow-up into #2228, not this run | No output changes until wrapping exists; the wrap engine is where the limit is first read | Nothing wraps in this run | — |
| 16 | implementer 07 | Four CLI tests disputed: mocks read the token as `ArgAt<CancellationToken>(1)`, now the `int?` length | The tests are wrong (mock argument index after the signature change); routed to the test implementer; assertions unchanged | Internal test seam | Asserted outputs unchanged | a428ee7b |
| 17 | implementer 07 | `maximumLineLength` after `cancellationToken` on public entry points; `ConfigurationManager` loops merged into one `ParseSettingsSection` to stay under RH2111 | Accepted | Avoids touching ~400 positional test calls; refactor keeps texts, spans, order (RH0001 tests pass) | Internal API and structure | 081b86e3 |

## Follow-up candidates

From 02-skeptic (to extend thoenissen/Reihitsu#2228):
- Replace the CLI README sentence "does not wrap long lines yet" and FMT-PIPE-037 once wrapping lands.
- `PipelineTraceCommand` builds its own formatting context and traces with 150 regardless of `reihitsu.json` / `--max-line-length`.
- The repository's root `reihitsu.json` can gain a `formatting` section only after `binaries/` is rebuilt with this RH0001.
- Package users have no documentation of the setting (package README / docs).

From 06-test-implementer (to extend thoenissen/Reihitsu#2228): code fixes also call `OrganizeUsingDirectivesInDocumentAsync` (context with default 150) and `FormatDocumentationElementInDocumentAsync`; SHARED-FIX-014 does not name them. No output change today; once wrapping lands, these must honor the maintainer's "no new line breaks through a code fix" too.

All candidates above are marked `issue` (extend thoenissen/Reihitsu#2228), per `sdd/policy.md`, *Follow-up filter*: the README/FMT-PIPE-040 text and package documentation are documentation work of the wrap engine; `PipelineTraceCommand` (Reihitsu.Tooling) and the root `reihitsu.json` / `binaries/` rebuild are tooling and build, which the filter does not filter; the two other code-fix entry points carry the maintainer's own rule (batch 4: no new line breaks through a code fix), so the maintainer asked for it.

## Worklist / next step

- Spec author done (`61668ffa`, handover 01): change doc `sdd/changes/2026-12/max-line-length.md` Draft; one open output question (CLI on a nearest `reihitsu.json` that cannot give the limit: A silent 150 / B warning on stderr + 150 (rec.) / C error, exit 2). Lane check confirmed behavior-change.
- Skeptic done (`51fa33db`, handover 02): output question (amendment B2 + rows), internal choices decided as rows 1–8.
- Output-question batch 1 asked and answered (see Maintainer answers).
- Merge of `origin/main` started; conflict in `sdd/specs/shared/code-fixes.md` routed to the spec author.
- Merge concluded `9a25bf72` (three conflicts resolved by the spec author). Spec amendment `0f991eea`, handover 03 (`746e66b8`): change doc Accepted; new CLI-027 (B2 warnings).
- Batch 2 asked at once (2026-12-20): unsupported-syntax file and the configuration warning (spec 03 reads: it uses the file, gets the warning). Test implementer started meanwhile, leaving that one case untested until the answer.
- Batches 2–4 answered (abort rule; code fixes never wrap). Test implementer (running) told to hold CLI invalid-configuration tests and code-fix limit tests.
- Test implementer done (handover 04, `04731820`): tests for RH0001, CLI option/lookup (valid/absent files), formatter context; pending: CLI-027 / invalid-configuration CLI rows, `--max-line-length` not reading the file, SHARED-FIX-014 and the call-site architecture test. CLI and formatter test projects do not compile until the implementer adds the members 04 lists.
- Spec author 05 done (`0643186a`, `e65d7866`): CLI-027 stop rule, SHARED-FIX-014 = 2147483647, no new IDs.
- Test implementer 06 done (`c2786a5b`, `445d5eda`): held tests written; member list for the implementer in 06.
- Implementer 07 done (`081b86e3`, `7d64c42a`): all tests pass except 4 disputed CLI tests (row 16).
- Test implementer 08 done (`a428ee7b`): CLI 639 passed.
- Cleaner 09 done (`3dc08d5c`): Release build 0 warnings. (Its note on the four CLI mocks is stale: fixed in `a428ee7b`.)
- Spec checker 10 done (`49a10ecc`): consistent, no findings.
- Merged origin/main again (tooling-only change); Release build green.
- Audit 1 (`d8525113`, handover 11) on audited SHA `0950c33a`: findings. Repair round 1 worklist:
  1. Finding #1 (same requirement FMT-PIPE-040, test-only): observe the split-field path (`FormatSplitFieldInContext`, both `FormatContext` runs) and the `targetNode == contextNode` delegation of `FormatNodeInDocumentWithContextAsync`, with and without a passed length → test implementer.
  2. Hint 2 (same requirement SHARED-FIX-014, test strength): the call-site architecture test asserts the scanned compilation has no errors and finds all the call sites → test implementer.
  - Hint 1 (order of `Error:` lines for configuration paths that differ only in case): asked the maintainer as batch 5; ordinal kept meanwhile.
  - Hint 3: recorded only.
- Repair 1 tests done (`71d19abc`, `8db0239f`, handover 12): both items covered, shown able to fail.
- Cleaner 13 clean (`ce9f5522`).
- Spec checker 14 consistent (`26ec9aa4`).
- Batch 5 answered A (no change needed).
- Audit 2 (repair only, `5ef3da84`, handover 15) on head `5336323a`: passes, no findings. Audited SHA: `5336323a44fe020bd3c39c0e74b9ba0f6ac7f8de`.
- Validator 16 pass (`8cc7ef55`) on `f4034719`.
- Next: issue manager (extend #2228), note, delete sdd/work, trigger, PR.
- Old: output-question batch 1 asked (question 1 CLI fallback A/B/B2/C; question 2 RH0001 texts; question 3 CLI option texts). Waiting for answers; then spec-author amendment (decisions 4–6 + answers + Status Accepted), then test implementer.
