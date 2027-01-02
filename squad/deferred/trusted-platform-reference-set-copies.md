# The host reference set read from `TRUSTED_PLATFORM_ASSEMBLIES` in three places

| | |
|---|---|
| Kind | cleanup |
| Component | `HostMetadataReferences` (`Reihitsu.Formatter.Test` helpers) |

## Input

- `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs`, `Create()` — the shared, once-per-test-host reference set.
- `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs` — one test builds its own reference set from `TRUSTED_PLATFORM_ASSEMBLIES`; reusing the helper needs a project reference from `Reihitsu.Core.Test` to `Reihitsu.Formatter.Test`, or the helper moving to a shared place.
- `src/Reihitsu.Tooling/FixtureRunner.cs` — `CreateHostReferences()` — the fixture runner reads the same list, once per process, for its compilations.

## Output today

The copies agree: each reads every non-empty path of `TRUSTED_PLATFORM_ASSEMBLIES` into file references. Checked by reading the three places. `HostMetadataReferences` and `FixtureRunner` each create the set once per process and share it; the test in `RewriteBindingUtilitiesTests` builds it on its own.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | test-duration | #2351 |
| 2026-12-30 | apply-fix-memory | #2547 |
