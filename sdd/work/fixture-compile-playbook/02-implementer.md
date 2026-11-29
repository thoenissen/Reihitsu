Role: implementer
Commit: c6b6a6e (round 1); lead decisions 3–5 in the section *Lead decisions 3–5* below
Verdict: #2011: tests pass; #2013: tests pass (no tests; the existing link and note-reference tests pass)

The prompt carried no intended fix or suspected cause to ignore.

## thoenissen/Reihitsu#2011

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/CompileFixtureCommand.cs` (new) | `CompileFixtureCommand.ExecuteAsync`: argument parsing (`--lang-version`, `--help`/`-h`, `--`, one path), file or directory selection, per-fixture report, summary, exit codes | — (tool; no spec) |
| `src/Reihitsu.Tooling/ExitCodes.cs` | New `CompileErrors = 1`; `Success` summary names the compile | — |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | New public `GetLibraryCompileErrorsAsync` (error diagnostics in source order, compiled as a library); the private `GetCompileErrorsAsync` of `apply-fix` now delegates to a shared private `GetErrorDiagnosticsAsync` with a `null` output kind, so its behavior is unchanged | — |
| `scripts/compile-fixture.sh` (new, mode 100755) | Wrapper, copied from `apply-fix.sh`: `--no-install` and `--` handling, transport code 11 → exit 1, everything else but 0 → 2 | — |
| `scripts/compile-fixture/compile-fixture.cs`, `scripts/compile-fixture/Directory.Build.props` (new) | File-based shim and its isolation props, as for `apply-fix` | — |
| `scripts/README.md` | Table row, an example line, and a new section *The fixture compiler* (arguments, selection, library compilation, output form, exit codes) | — |
| `squad/roles/spec-author.md` | Step 8: an example of an unbuilt change must compile too; the second bullet names `scripts/compile-fixture.sh <fixture-dir> [--lang-version <version>]`; "parsed only" is kept only for an example that does not compile as written (a fragment), with the errors printed; the `Examples checked` template line follows | — |

Established facts:

- `FixtureRunner`'s ad-hoc project uses the workspace's default output kind, which is a console application: before the change, a fixture of type declarations compiled through it reports CS5001 (seen by running the command against the shared project before adding the output kind). `apply-fix`'s compile check is unaffected by this because it compares error-ID sets of fixture and result. The new command therefore compiles with `OutputKind.DynamicallyLinkedLibrary`, which the test implementer's handover assumes; `apply-fix` keeps the default.
- Error lines are `Diagnostic.ToString()`; the document's file path is the display path, so the line reads `nested/B.cs(3,13): error CS0246: …`. Ordering is by span start, then ID.

### Policy owners
- Ad-hoc fixture project (references, parse options, generated-code override): `rg -n "AdhocWorkspace|TRUSTED_PLATFORM_ASSEMBLIES" src/Reihitsu.Tooling` → only `FixtureRunner.CreateDocument` and its callers. The new command reuses it through `FixtureRunner.GetLibraryCompileErrorsAsync`; no second project setup.
- Language-version resolution: `rg -n "LanguageVersionResolver" src/Reihitsu.Tooling src/Reihitsu.Formatter/Utilities` → `LanguageVersionResolver` (owner) used by `CodeFixRunCommand` and now `CompileFixtureCommand`.
- `--lang-version` parsing: `CodeFixRunCommand.TryParseLanguageVersion` is private; `CompileFixtureCommand` carries its own copy of the same ~25 lines (same messages). Sharing it would mean a new internal helper used by both commands; see *Disputed tests or scope*.

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 379 insertions(+), 7 deletions(-). New type: `CompileFixtureCommand` (public static, in the non-packable `Reihitsu.Tooling`). New public member: `FixtureRunner.GetLibraryCompileErrorsAsync`.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.CompileFixtureCommand"` — first run against an exe compilation: 12 failed, 15 passed (CS5001); after the library output kind: `Passed! - Failed: 0, Passed: 27`.
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~CompileFixtureWrapperExitCodeTests"` — `Passed! - Failed: 0, Passed: 3`.
- Manual: `scripts/compile-fixture.sh <dir>` on `D.cs` (compiles) and `E.cs` (unknown type) printed `== D.cs == compiles`, `== E.cs == 1 error(s)`, `E.cs(3,13): error CS0246: The type or namespace name 'Missing' could not be found (…)`, `COMPILE-FIXTURE: 2 fixture(s) — 1 compiled, 1 with errors`, exit 1.

### Disputed tests or scope
- The `--lang-version` parser is a copy of `CodeFixRunCommand.TryParseLanguageVersion` (same messages, same resolver calls); `trace` has a third one in its own app. Extracting a shared internal parser for the two `Reihitsu.Tooling` commands is a small adjacent refactor (about 30 lines moved, one new internal helper); not done, the lead decides.
- Adjacent-fix candidate, one sentence: `squad/roles/skeptic.md`, *Must not*, says "Compile the input (`scripts/apply-fix.sh`, a focused test)"; `apply-fix.sh` does not compile an input, `scripts/compile-fixture.sh` does. Not changed, because #2011 names only the spec author's role file.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2013

### Changes
| Item | File | What changed |
|---|---|---|
| 1 | `sdd/policy.md`, *Issue intake* | The one statement: a comment under the maintainer's account with the agent footer is agent text, a proposal, never a maintainer clarification |
| 1 | `squad/lead.md`, section 1 step 2 | Points to *Issue intake* for which comments count as clarifications; does not restate the rule |
| 2 | `sdd/asking-the-maintainer.md`, *Output questions* | Three checks: complete lists, both sides of a boundary in the same batch, a new rule in an answer confirmed at once with inputs and outputs |
| 3 | `squad/lead.md`, section 3 | An issue's `Lane:` line is a proposal; only-tooling paths are claimed as tooling; a "Done when" that allows a characterization test is claimed as tests, not docs |
| 3 | `squad/roles/issue-manager.md`, step 3 | The follow-up's `Lane:` line is written from the lane-check categories of the paths it will touch |
| 4 | `squad/roles/test-implementer.md`, *Helpers* | Markup for a remaining diagnostic in a fixed source needs `test.FixedState.MarkupHandling = MarkupMode.Allow` |
| 5 | `squad/lanes.md` | Tooling row's cleaner cell `✓ unless no C# or build file changed`, and one sentence below the table naming the build files |
| 5 | `squad/roles/cleaner.md`, *When you run* | Points to `lanes.md` for the tooling-lane skip, so the role file no longer contradicts it (not named by the issue; needed so item 5 is stated once without a contradicting statement) |
| 6 | `squad/roles/spec-author.md`, step 2 | Two bullets: verify a claim about an external tool before a `Why:`; `rg` every spec example that shows a construct whose layout or report changes |
| 7 | `squad/roles/skeptic.md`, question 7 | Before recommending a new guard, `rg` `src/Reihitsu.Core` for a helper that makes the same decision |

No item turned out not to make sense, and none was already stated. Overlaps checked: item 2's boundary check is related to `squad/lead.md` section 5, *Neighbours in the same batch* (sibling constructs when an answer reads as a principle), but that rule is about other constructs, not the two sides of one option's boundary, so both stand. Item 7 refines the existing "an existing helper" option of question 7 rather than restating it. No section heading changed, so no anchor moved; no note path was written into a process file.

### Policy owners
_N/A_ (process files only).

### Production diff size
None.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project architecture` (includes `MarkdownLinkTests` and `SquadNoteReferenceTests`) — `Passed! - Failed: 0, Passed: 281`.

### Disputed tests or scope
- `squad/roles/cleaner.md` was edited although the issue does not name it (see the item 5 row).

### Architecture findings
_None._

### Follow-up candidates
_None._

## Lead decisions 3–5

Applies to both issues (decisions 3–5 in `00-lead.md`).

- **3** (`squad/roles/cleaner.md` line): kept unchanged.
- **4** (shared `--lang-version` parser): `CodeFixRunCommand.TryParseLanguageVersion` is now `internal static` with the signature `(string[] args, ref int argumentIndex, ref bool specified, out LanguageVersion languageVersion, out string exceedingLanguageVersion, out string error)`. It is the only parser of the option in `Reihitsu.Tooling`. `CodeFixRunCommand.TryParseArgument` and `CompileFixtureCommand.TryParseArgument` both call it, and the private copy in `CompileFixtureCommand` is deleted. The parser returns its messages without a prefix, and each command adds its own (`apply-fix:` or `compile-fixture:`), so every message stays the same. RH7110 required moving the method ahead of the private members, so it now follows `ExecuteAsync`. No new type was added. Its XML summary now says it is the one parser and that each caller adds its own prefix (FC-031). `rg -n "LanguageVersionFacts.TryParse" src/Reihitsu.Tooling` finds only `CodeFixRunCommand.cs`.
- **5** (`squad/roles/skeptic.md`, *Must not*): "Compile the input (`scripts/apply-fix.sh`, a focused test)" now reads "(`scripts/compile-fixture.sh`, a focused test)".

Round delta: `git diff --shortstat` over `src` gives 2 files changed, 71 insertions(+), 100 deletions(-).

Tests run:
- `scripts/build.sh --configuration Debug`: exit 0, no warnings.
- `scripts/test.sh --configuration Debug --project tooling`: `Passed! - Failed: 0, Passed: 287`.
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~CompileFixtureWrapperExitCodeTests|FullyQualifiedName~ApplyFixWrapper|FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~SquadNoteReferenceTests"`: `Passed! - Failed: 0, Passed: 25`. A full architecture run before the move gave 281 passed, and the move does not touch any file the architecture tests read apart from C#.

## Whole run

- `scripts/build.sh --configuration Debug` — exit 0, no warnings or errors in the log.
- `scripts/test.sh --configuration Debug --project tooling` — `Passed! - Failed: 0, Passed: 287`.
- `scripts/test.sh --configuration Debug --project architecture` — `Passed! - Failed: 0, Passed: 281`.
- `scripts/format.sh` on the changed C# files: the shim `compile-fixture.cs` is skipped as a syntax error (its `#:` directives), like `apply-fix.cs`.
- `scripts/lane-check.sh tooling` — `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Commits: 81fabb7 (#2011), c6b6a6e (#2013), and this handover.
