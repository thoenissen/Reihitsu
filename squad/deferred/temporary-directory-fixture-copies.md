# Two test projects hold their own copy of `TemporaryDirectoryFixture`

| | |
|---|---|
| Kind | cleanup |
| Component | CLI and tooling test projects, test helpers |

## Input

The type `TemporaryDirectoryFixture`, which creates a uniquely named directory below the test directory, writes an `.editorconfig` and a `reihitsu.json` above it that end the search for configuration files, and deletes everything when it is disposed:

- `tests/Reihitsu.Cli.Test/Helpers/TemporaryDirectoryFixture.cs`
- `tests/Reihitsu.Tooling.Test/Helpers/TemporaryDirectoryFixture.cs`

## Output today

Checked by comparing the two files. The constructor, the two configuration files, and the disposal agree, apart from the name of the parent directory. The copy of the CLI tests also creates files with a given encoding or from raw bytes, which the other copy does not.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | test-temp-directory | #2568 |
