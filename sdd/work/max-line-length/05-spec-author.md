Role: spec author
Commit: 0643186a
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The inputs were the maintainer's answers of batches 2, 3, and 4 and decision rows 12 and 13 in `00-lead.md`. The rows the lead showed the maintainer in batch 3 are not in a file, so the exact error-line shape below comes from the summary in `00-lead.md`. The lead should compare it with the rows that were asked (see *Internal choices*).

## Changed requirements

- CLI-027 — changed (this run's requirement, not shipped). New title: "A `reihitsu.json` in which RH0001 reports a problem stops the run before any file is read". The B2 warnings are gone.
  - Without `--max-line-length`, the CLI reads the nearest configuration file of every selected file before any file is read and before the confirmation question. Files that are later skipped count too: generated, syntax errors, not decodable, hidden code.
  - If RH0001 reports any problem in such a file, or the file cannot be read, the run stops:
    - one `Error: <path>: <problem>` line per problem on standard error;
    - no file is read, formatted, or written;
    - no line for any file, no summary, and no confirmation question;
    - exit code 2, in write mode, `--check`, and `--dry-run` alike.
  - The lines are ordered by the files' full paths, compared ordinally, and within a file by the position of each problem.
  - Every problem RH0001 reports counts, in any section: `Formatting`, `[ ]`, empty, invalid JSON, surrogate, duplicates, and other sections. A problem RH0001-009 does not report (inside an ignored occurrence) does not count.
  - With `--max-line-length`, no file is read and nothing stops the run.
- CLI-026 — changed:
  - It takes the value by SHARED-LIMIT-003 only: the setting, or 150 without the section or the setting. It no longer refers to SHARED-LIMIT-001 or SHARED-FIX-014.
  - A file with a problem gives no length (CLI-027).
  - A file whose bytes are not decodable "cannot be read" (CLI-027).
  - In the example, `/work/tools/reihitsu.json` is now valid (`{ "formatting": { "maximumLineLength": 100 } }`). The old `"naming": 1` would now stop the run.
  - The example's last paragraph now shows the byte order mark case instead of the duplicate and surrogate cases. Those moved to CLI-027.
- CLI-017 — changed: exit code 2 also covers "a configuration file in which RH0001 reports a problem or that cannot be read (CLI-027)".
- CLI-022 — reverted to `main`'s text: the mention of `Warning:` lines is removed.
- CLI non-goal reworded: no setting other than the maximum line length is taken, although the whole file is checked (CLI-027). The CLI `Uses` row is now RH0001-002 … RH0001-011 (each listed), SHARED-LIMIT-003, and the FMT IDs. SHARED-LIMIT-001 and SHARED-FIX-014 are dropped.
- SHARED-FIX-014 — changed. New title: "A fix formats without a maximum line length". A code fix that formats through `FormatNode`, `FormatNodeInDocumentAsync`, or `FormatNodeInDocumentWithContextAsync` passes 2147483647 whatever `reihitsu.json` holds, and does not read the setting.
- SHARED-LIMIT-001 — its widening is reverted to `main`'s statement and `Why`: the subject is "A rule" again, and the maximum-line-length example is removed. The only change against `main` left is the `"layout": 1` example from the earlier pass.
- SHARED-LIMIT-003 — clarified: the CLI reads the setting (CLI-026) and stops on a problem (CLI-027); the code fixes do not read it (SHARED-FIX-014).
- FMT-PIPE-040 — the `Why` is reworded: the code fixes pass the largest length. The requirement itself is unchanged.
- RH0001 intro and a non-goal: the code fixes no longer read the setting; the CLI's reporting is CLI-026/CLI-027.
- Change doc `/home/user/Reihitsu/sdd/changes/2026-12/max-line-length.md`:
  - `Status: Accepted` is kept.
  - `What` and `Why` are updated.
  - Visible output change 3 is replaced by the abort table, and change 4 now names the code fixes' 2147483647.
  - `Decisions`: B2 is replaced by "A configuration file with a problem stops the CLI — batches 2 and 3" (answers 1A to 4A, with B2 and the unsupported-file question marked superseded). A new section, "Code fixes never wrap — batches 3 and 4", is added. The 1.9.0 section notes that its code-fix part is replaced. "The CLI takes the value by the rules the code fixes follow" is replaced by "The CLI's length and its check rest on RH0001".
  - `Alternatives` gains B2 and "code fixes take the configured length".
  - `Affected requirements`: CLI-022 is removed and CLI-017 is added.
- `/home/user/Reihitsu/src/Reihitsu.Cli/README.MD`: the configuration paragraph now describes the abort, and says that the code fixes do not read the setting.

No requirement ID was added, so `requirement-ids.txt` is unchanged. The RH0001 rule page is unchanged: what RH0001 reports does not change.

## Examples for the tests

Requirements whose tests change, for the test implementer:

- **CLI-027** — every test written for the B2 warnings is obsolete. The new tests come from:
  - every row of the CLI-027 table: the error line(s), exit code 2, empty standard output, no file written;
  - the "same in write mode, `--check`, `--dry-run`, `--force`" sentence;
  - skipped files: `A.g.cs`, or a file with syntax errors, still trigger the stop;
  - the large write run without the confirmation question;
  - `--max-line-length 100` makes every row pass with exit code 0;
  - the two-file example with `/work/a` and `/work/b`, for ordinal path order. The arguments are given as `/work/b /work/a`, so selection order and path order differ.
- **CLI-026** — two changes:
  - The example with `/work/tools/reihitsu.json` now holds a valid file. A test that used `{ "formatting": { "maximumLineLength": 100 }, "naming": 1 }` and expected 100 must now expect the stop instead (CLI-027), or use the valid file.
  - Tests that expected 150 for an invalid, duplicate (`0, 120`), surrogate, or undecodable file under CLI-026 now belong to CLI-027 as stops. The duplicate `120, 0` case, which used to give 120, is now a stop too.
  - Unchanged: nearest file, exact name, directory passed over, byte order mark, "further up not read", and the example of four files with `--max-line-length 80`.
- **CLI-017** — exit code 2 for a configuration file with a problem.
- **CLI-022** — any test that checked the position of `Warning:` lines across parallelism degrees is obsolete. The degree-independence test of lengths under CLI-026 stands.
- **SHARED-FIX-014** — every code fix calling the three node-level entry points passes 2147483647, whatever `reihitsu.json` says: 120, absent, or `0`. There is no code-fix reader of `formatting.maximumLineLength`; a test of such a reader (decision row 3) is obsolete. Decision row 12 keeps the call-site architecture test, now asserting the "no limit" value. The RH3202 example stays the same for each file.
- **SHARED-LIMIT-001** — a test tagged SHARED-LIMIT-001 for the maximum line length (code-fix reader or CLI, the 120 / 150 example) is obsolete. The `design` tests stand.
- **SHARED-LIMIT-003** — its statement is unchanged: setting, or 150 without the section or the setting. Tests that go through the CLI stand.
- Unchanged: RH0001-011, CLI-002, CLI-025, FMT-PIPE-040.

## Examples checked

- SHARED-FIX-014 (RH3202 example, unchanged): I ran `scripts/apply-fix.sh RH3202` on the input in a clean worktree at 0643186a. It gave the shown result, fixed in both line endings, and `scripts/compile-fixture.sh` reports that it compiles.
- CLI-026 and CLI-027: the examples are JSON, shell, and stderr text, not C#. I checked them by hand against RH0001's texts:
  - RH0001-003: empty file, invalid JSON.
  - RH0001-004: root, unknown section, section not an object.
  - RH0001-008 and RH0001-009: duplicates. The second occurrence's `0` in `120, 0` is not reported, so that row has one line; `0, 120` has two.
  - RH0001-010: surrogate.
  - RH0001-011: unknown setting, invalid value.
- `scripts/test.sh --project architecture` in a clean worktree at 0643186a: 310 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for CLI-027, SHARED-FIX-014, and SHARED-LIMIT-003: no committed test is tagged for them yet, which is expected. Every `Uses` and ID check passes.
  - In the shared tree, the build fails on the test implementer's uncommitted tests, which reference APIs that are not built yet. That is why the run used a separate worktree; it has since been removed.

## Output questions

_None._

## Internal choices

- **Line shape.** I used `Error: <path>: <problem>`, where `<problem>` is RH0001's description without the "The reihitsu.json configuration is invalid: " prefix and with its period, as in B2. An unreadable file gives `the file could not be read (<message>).`. `00-lead.md` records only `Error: <path>: <RH0001 problem text>`, so the lead should check that the batch-3 rows showed this shape. If they showed the full RH0001 message with the prefix, CLI-027, the change doc table, and the README need the prefix.
- **"Path order".** I read it as the configuration files' full paths, compared ordinally, rather than the order the CLI selects files. If the batch-3 rows showed a different order, CLI-027's ordering sentence and its two-file example change.
- **SHARED-LIMIT-001.** It is reverted to rules only instead of keeping the CLI and the code fixes in its subject. Under the abort rule the CLI never formats with a file RH0001 reports, and the code fixes do not read the setting, so the widened statement would be vacuous for both. Alternative: keep the widened text for the CLI.
- **Why the abort rule checks the whole file.** CLI-027's `Why` states the reasons: the run must not depend on the content of the C# files, and a reported file is not the configuration the user meant. These are my reading of answers 2A and 3A.

## Follow-up candidates

_None._ The candidates from 02-skeptic stand. The README sentence "the formatter does not wrap long lines yet" is kept.
