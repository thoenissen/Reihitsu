# The build-output and generated-file checks of the repository scans are stated in several test projects

| | |
|---|---|
| Kind | cleanup |
| Component | test helpers that decide which repository files a scan reads |

## Input

- `tests/Reihitsu.ArchitectureTests`: `BuildOutputDirectories` (`Contains`, `IsBuildOutputDirectoryName`) and `SelfReferentialTrackerReferenceTests._generatedFileSuffixes`.
- `tests/Reihitsu.ArchitectureTests/Analyzer/CodeFixMaximumLineLengthTests.cs`: `IsBuildOutput`.
- `tests/Reihitsu.Formatter.Test/Unit/Indentation/LayoutContributorOwnershipTests.cs`: `IsBuildOutput`.
- `tests/Reihitsu.SelfHosting.Test/Utilities/RepositoryRoot.cs`: `IsInBuildOutputPath` and `IsGeneratedSourceFile`.
- `tests/Reihitsu.SelfHosting.Test/Formatting/FormatterSelfHostingTests.cs`: an inline `/bin/`, `/obj/` check.

These decide which files of this repository a test scan reads. They are not the CLI's file-selection rule, which `Reihitsu.Cli`'s `FileSelection` owns for the CLI and `Reihitsu.Tooling`; the architecture tests deliberately keep their own helper.

## Output today

The copies do not agree, read from the code: `BuildOutputDirectories` compares with `OrdinalIgnoreCase` on every platform and ignores ancestors of the scan root; the two `IsBuildOutput` copies check only the first segment below a project, case-sensitively; `RepositoryRoot.IsInBuildOutputPath` compares every directory name below the repository root, in any casing, and ignores ancestors of the root, like `BuildOutputDirectories`; the inline check in `FormatterSelfHostingTests` works on root-relative paths. The repository holds no `Bin`/`Obj` directory, and every build-output directory lies directly below a project, so no scan reads a different file set today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | file-selection-rule-owner | #2392 |
| 2026-12-21 | self-hosting-build-output-root | #2400 |
