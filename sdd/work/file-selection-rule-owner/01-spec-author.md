Role: spec author
Commit: 25d78da
Verdict: change doc written

The change doc is `sdd/changes/2026-12/file-selection-rule-owner.md` (`Status: Draft`). It says that intended behavior does not change and lists no visible output change. The spec diff is empty: CLI-006 and CLI-007 already state the whole rule, including the platform path case sensitivity for `bin`/`obj` and the case-insensitive generated-name suffixes. `scripts/README.md` (*The trivia-free measurement*) already says the corpus files are "the ones `reihitsu-format` formats from a directory argument", so it needs no change either. No rule page is affected.

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the issue's own candidate owners, which I judged on the evidence (below).

## Changed requirements

_None._ CLI-006 and CLI-007 are unchanged. The `Code owners` row of `sdd/specs/cli/reihitsu-format.md` and its index row in `sdd/specs/README.md` change only if the owner type gets a new name (see Internal choices).

## Examples for the tests

CLI-006, CLI-007. Both are unchanged, and their existing tagged CLI tests must pass without edits. This is the issue's "Done when", and it is the behavior-preservation proof.

## Examples checked

No example was added or changed, so none was run. `scripts/test.sh --project architecture` passed with the new change doc: 331 of 331 passed, including the work-folder pointer and Markdown link checks.

## Output questions

_None._ The rule stays the same for every input of `reihitsu-format` (CLI-006, CLI-007). The trivia-free measurement and the architecture tests are tooling and tests, not visible surfaces (`squad/maintainer.md`).

## Internal choices

1. **Owner in `Reihitsu.Cli`, not `Reihitsu.Core`.** The CLI gets `InternalsVisibleTo("Reihitsu.Tooling")` and `InternalsVisibleTo("Reihitsu.ArchitectureTests")`, and `Reihitsu.Tooling` gets a `ProjectReference` to `Reihitsu.Cli`. The architecture tests already reference it.
   - Alternative: a public helper in `Reihitsu.Core`. Rejected because Core targets `netstandard2.0`. That target has neither `Path.GetRelativePath` nor `OperatingSystem.IsWindows`, which both current checks use. Core also ships in the analyzer package, holds Roslyn syntax utilities, and `PathComparison` would have to move with it.
   - The issue says a Tooling→Cli reference (Cli is `OutputType` Exe with `PackAsTool`) was built and tested once. I have not verified that; the implementer's build does.
2. **One owner type for both checks, with the comparer taken from `PathComparison.Comparer`.** It should answer three questions:
   - whether a single directory name is `bin`/`obj` (`MarkdownLinkTests` prunes its walk by name);
   - whether a file lies in a build-output directory below a selection root (the root itself never counts, per CLI-006);
   - whether a file name is a generated-file name.

   I suggest replacing `GeneratedFileUtilities` with one internal static class whose name says "file selection". The name is the implementer's to choose.

   When the type is renamed or added, the same commit must replace `GeneratedFileUtilities` with the new name in the `Code owners` row of `sdd/specs/cli/reihitsu-format.md` and in its row in `sdd/specs/README.md`. I did not write that now because `SpecConsistencyTests` fails on a code owner that does not exist yet. The lead decides whether the implementer makes that two-cell edit or continues me after the type exists.

   Alternative: keep `GeneratedFileUtilities` and add the build-output checks to it. Its name and summary then no longer fit `bin`/`obj`.
3. **The architecture tests take the CLI's platform case sensitivity.** Today `BuildOutputDirectories` compares case-insensitively everywhere. I checked that no directory named `Bin`/`Obj`/`BIN`/`OBJ` exists in the repository outside `.git`. The only test rows that depend on case-insensitivity are in `tests/Reihitsu.ArchitectureTests/Helpers/BuildOutputDirectoriesTests.cs`:
   - `BuildOutputDirectoryInOtherCasingIsBuildOutput` with `Bin`, `BIN`, `Obj`, `OBJ`;
   - `IsBuildOutputDirectoryNameDecidesSingleNames` with `Bin` and `OBJ` → true.

   Those rows change or move to the owner's tests. Platform behavior is already pinned by `CliEndToEndTests` (data rows `BIN`/`OBJ` around line 853).

   Alternative: keep a case-insensitive variant for the tests. Rejected because it is a second statement of the rule, the drift the issue is about. The change doc records this decision.
4. **The change doc exists although nothing visible changes.** The lane check admits a production path next to `src/Reihitsu.Tooling/**` only with one, as the lead's lane note says. `Affected requirements` reads "none — CLI-006 and CLI-007 stay as they are".

## Follow-up candidates

_None._ thoenissen/Reihitsu#2015 (one owner for `--lang-version` parsing across CLI and Tooling) would reuse the Tooling→Cli reference this run adds. It is already filed and is not part of this run.
