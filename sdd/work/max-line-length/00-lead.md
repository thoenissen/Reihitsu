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
- Open per the issue: how the CLI reports an unreadable or invalid `reihitsu.json` where the CLI spec's existing error handling does not decide it — an output question if the spec author finds it undecided.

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

## Follow-up candidates

From 02-skeptic (to extend thoenissen/Reihitsu#2228):
- Replace the CLI README sentence "does not wrap long lines yet" and FMT-PIPE-037 once wrapping lands.
- `PipelineTraceCommand` builds its own formatting context and traces with 150 regardless of `reihitsu.json` / `--max-line-length`.
- The repository's root `reihitsu.json` can gain a `formatting` section only after `binaries/` is rebuilt with this RH0001.
- Package users have no documentation of the setting (package README / docs).

## Worklist / next step

- Spec author done (`61668ffa`, handover 01): change doc `sdd/changes/2026-12/max-line-length.md` Draft; one open output question (CLI on a nearest `reihitsu.json` that cannot give the limit: A silent 150 / B warning on stderr + 150 (rec.) / C error, exit 2). Lane check confirmed behavior-change.
- Skeptic done (`51fa33db`, handover 02): output question (amendment B2 + rows), internal choices decided as rows 1–8.
- Next: output-question batch 1 asked (question 1 CLI fallback A/B/B2/C; question 2 RH0001 texts; question 3 CLI option texts). Waiting for answers; then spec-author amendment (decisions 4–6 + answers + Status Accepted), then test implementer.
