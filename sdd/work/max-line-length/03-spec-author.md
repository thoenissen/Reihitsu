Role: spec author
Commit: 0f991eea
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's batch 1 answers (1 → B2, 2 → A, 3 → A) and the lead's decisions 4–6 come from `00-lead.md`. I left that file uncommitted for the lead. The rows of B2 come from the skeptic's amendment in `02-skeptic.md`, because the lead's chat message is not in a file.

## Merge

I concluded the merge of `origin/main` as `9a25bf72` (`Merge origin/main into claude/happy-hawking-4rbffp [skip ci]`). There were three conflicts, not one:
- `sdd/specs/shared/code-fixes.md`: the `Uses` row.
- `sdd/specs/formatter/pipeline.md`: the `Code owners` and `Uses` rows.
- `sdd/specs/requirement-ids.txt`: main added FMT-PIPE-038 and FMT-PIPE-039.

Each conflict was resolved as the union of both sides.

**ID collision found after the merge.** `main` also added a requirement FMT-PIPE-037 ("The layout-only mode keeps the lines above a part with the part"). This run's FMT-PIPE-037 is renumbered **FMT-PIPE-040** in every spec, in the change doc, and in `requirement-ids.txt`. The references to main's FMT-PIPE-037 in `pipeline.md` and `code-fixes.md` (layout-only mode) stay as they are. `01-spec-author.md`, `02-skeptic.md`, and `00-lead.md` still say FMT-PIPE-037 for this run's requirement; read it as FMT-PIPE-040.

## Changed requirements

- FMT-PIPE-040 — The formatting entry points take a maximum line length that does not change the output — added; renumbered from FMT-PIPE-037. It is now worded by the formatting context, per decision 6: `FormattingContext` and every copy the run makes of it, including the copy for the parts of the layout-only mode, carry the value.
- CLI-026 — Without `--max-line-length`, each file takes the maximum line length of the nearest `reihitsu.json` — changed against handover 01:
  - It now takes the value by SHARED-LIMIT-001 and SHARED-LIMIT-003, the same value as SHARED-FIX-014 (decision 5).
  - It probes the exact name `reihitsu.json` (decision 4).
  - It reads the file through CLI-009's decoding. A file with bytes that are invalid for its encoding cannot be read, so the length is 150 (decision 7).
  - The question of how the CLI reports a problem goes to CLI-027.
- CLI-027 — A nearest `reihitsu.json` that RH0001 reports for the maximum line length is named in a warning — added (answer B2).
- CLI-022 — Files are processed in parallel… — changed: the list of a file's lines now includes the `Warning:` lines of a configuration file that the file is the first to use.
- SHARED-LIMIT-001 — A setting without a valid value keeps its default — changed: the subject now includes `reihitsu-format` (CLI-026). The maximum-line-length example was wrongly placed under SHARED-LIMIT-002 and now sits under SHARED-LIMIT-001, naming the CLI too.
- SHARED-FIX-014 — reference renumbered to FMT-PIPE-040; no change in substance.
- CLI non-goal reworded: the CLI does not report problems in other sections, and CLI-027 names the problems it does report. The CLI `Uses` row is updated.
- Change doc `/home/user/Reihitsu/sdd/changes/2026-12/max-line-length.md`:
  - `Status: Accepted`.
  - `Decisions` gains maintainer answers 1 (B2), 2 (A), and 3 (A), plus the exact-name probe, the CLI taking the value by SHARED-LIMIT-001/-003, and the context wording of FMT-PIPE-040.
  - Visible output change 3 now carries the full B2 table.
  - `Alternatives` gains case-insensitive matching.
- `/home/user/Reihitsu/src/Reihitsu.Cli/README.MD`: one sentence on the warning and on the exact file name.

Files: `/home/user/Reihitsu/sdd/specs/cli/reihitsu-format.md`, `/home/user/Reihitsu/sdd/specs/formatter/pipeline.md`, `/home/user/Reihitsu/sdd/specs/shared/code-fixes.md`, `/home/user/Reihitsu/sdd/specs/shared/configured-limits.md`, `/home/user/Reihitsu/sdd/specs/requirement-ids.txt`, `/home/user/Reihitsu/sdd/changes/2026-12/max-line-length.md`, `/home/user/Reihitsu/src/Reihitsu.Cli/README.MD`.

## Examples for the tests

RH0001-011, SHARED-LIMIT-001 (the maximum-line-length example), SHARED-LIMIT-003, FMT-PIPE-040, SHARED-FIX-014, CLI-002 (the two `--max-line-length` bullets), CLI-025, CLI-026 (the exact-name and duplicate/surrogate paragraphs included), CLI-027 (every table row, plus the bullets on skipped-only use, confirmation, `--max-line-length`, and parallelism).

The stale existing tests listed in handover 01 are unchanged.

## Examples checked

- FMT-PIPE-040: the example is unchanged from handover 01, where it was checked with `scripts/format.sh` twice and `scripts/compile-fixture.sh`. Only the requirement text changed.
- CLI-026 and CLI-027: the examples are JSON, shell, and stderr text, not C#. I checked them by hand against RH0001's texts and rules:
  - RH0001-003 gives the empty-file and invalid-JSON texts.
  - RH0001-004 gives the non-object section text.
  - RH0001-008 and RH0001-009 give the duplicate texts. They also show that `0, 120` yields both the invalid-value problem and the duplicate problem.
  - RH0001-010 decides the surrogate row.
  - RH0001-011 gives the unknown-setting and invalid-value texts.
- I checked in `FormatCommandHandler.ProcessFileAsync` that generated, syntax-error, and hidden-code files are skipped before `FormatSyntaxTree` is called, and so are files that cannot be decoded (in the read). Unsupported files go through the formatter. CLI-027's "uses the configuration file" follows that cause.
- `scripts/test.sh --project architecture`: 310 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH0001-011, CLI-025, CLI-026, CLI-027, FMT-PIPE-040, SHARED-FIX-014, and SHARED-LIMIT-003. This is expected until the test implementer tags tests for them. All `Uses` and ID-registry checks pass.

## Output questions

_None._

## Internal choices

- Under B2, a file with several problems that concern the length gets one warning line per problem, in the order of their positions in the file, each ending `Using the maximum line length <n>.`. This is my reading of "a warning for every problem" in B2, and the `0, 120` row of CLI-027 shows it. Alternative: one combined line per file.
- "Concerns the maximum line length" is stated by cause:
  - the file as a whole gives no sections (RH0001-003, RH0001-010, a non-object root under RH0001-004);
  - or the problem lies on a root property named exactly `formatting`, on its name or in its value.

  A non-object root (`[ ]`) was not a row the maintainer saw. It follows from B ("cannot give the limit"), with the same message shape.
- `<problem>` is RH0001's text without the "The reihitsu.json configuration is invalid: " prefix and with its own period. This matches every row the maintainer saw.
- "Uses the configuration file" means "is passed to the formatter with its length". Files the formatter refuses as unsupported therefore get the warning. Files skipped under CLI-007/008/009/021 do not. Alternative: count unsupported files as not using the file.
- The renumbering to FMT-PIPE-040. Alternative: renumber main's requirement, which is impossible because IDs are never renumbered.

## Follow-up candidates

_None._ The candidates from 02-skeptic stand. They refer to this run's requirement as FMT-PIPE-037, which is now FMT-PIPE-040.
