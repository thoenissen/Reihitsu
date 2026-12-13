Role: skeptic
Commit: ac5082b7
Verdict: output question — proceed once question 1 of the spec author, amended below, is answered

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Premise

Real, and reachable by the callers the maintainer's answer names (1.9.0 round, question 2, answer A): the CLI (`reihitsu-format`, `DefaultSourceFormatter` → `ReihitsuFormatter.FormatSyntaxTree`), the code fixes that format through `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync`, and RH0001 on `reihitsu.json`. Evidence on `ac5082b7` (production code equals `main` `94398a0c`):

- RH0001 rejects the section today. `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests.UnknownSectionIsReportedWhenOnlyWhiteSpaceFollowsRootObject"`: passed. It asserts `Unknown configuration section 'formatting'.` for `{ "formatting": 1 }` (test file line 710). `ConfigurationManager.ParseSection` knows only `copyright`, `design`, and `naming`.
- The CLI rejects the option today. Fixture `/tmp/skfx/src/A.cs` holding `class C` / `{` / `}`. `scripts/format.sh --check --max-line-length 120 /tmp/skfx/src` printed `Unknown option: --max-line-length` and the usage text, exit 2.
- The CLI does not read `reihitsu.json` today. With `/tmp/skfx/src/reihitsu.json` holding `{ "formatting": { "maximumLineLength": 0 } }`, `scripts/format.sh --check /tmp/skfx/src` printed only `Not formatted: /tmp/skfx/src/A.cs` and `1 of 1 file(s) need formatting.`, exit 1, which comes from `A.cs`. No message names the configuration file. This is the `Before` column of question 1.

The issue asks for a feature whose effect lands in the three sibling issues: thoenissen/Reihitsu#2228, thoenissen/Reihitsu#2229, and thoenissen/Reihitsu#2230, all in milestone 1.9.0. In this run nothing visible changes except RH0001, the CLI's argument handling, and whatever question 1 decides. If 1.9.0 shipped without #2228, users would get an option that does nothing. The CLI README says so.

**The core weakness: most new requirements cannot fail.** FMT-PIPE-037 ("the value MUST reach every phase") and SHARED-FIX-014 ("a fix MUST pass the configured length") have examples that assert only unchanged output. The spec author ran them on `main`, and they pass there. A test built only from these examples covers nothing (FC-017, FC-035). Each requirement needs a test that fails on `main`. *Breaking inputs* names one per requirement.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug. Below are the candidate sets, taken from the dispatch code.

- **Formatter entry points** (`src/Reihitsu.Formatter/ReihitsuFormatter.cs`):
  - The ones that build a `FormattingContext`: `FormatDocumentAsync` (l. 51), `FormatSyntaxTree` (l. 88), `FormatNode` (l. 135), both `FormatNodeInDocumentAsync` overloads (l. 181, l. 211), and `FormatNodeInDocumentWithContextAsync` (l. 320).
  - The copy `FormattingContext.WithKeptParts` (l. 234), which the kept-parts path uses (`ReihitsuFormatter.cs` l. 566). A new context property that this copy drops is lost on the FMT-PIPE-035 path.
  - Not taking the length: `OrganizeUsingDirectivesInDocumentAsync` (l. 414) and `FormatDocumentationElementInDocumentAsync` (l. 452).
  - Outside the shipped surfaces: `PipelineTraceCommand` (CLI, l. 171) builds its own context.
- **Code-fix call sites** (`src/Reihitsu.Analyzer.CodeFixes`):
  - 16 files call the three node-level entry points directly: `BlankLineCodeFixUtilities`, `ConstructPartsCodeFixUtilities`, `FluentChainCodeFixHelper` (both entry points), RH3004, RH3208 (both), RH5110, RH5111 (both), RH5205, RH5206, RH5301, RH5302, RH5401 (`FormatNode`), RH5419 (`FormatNode`), and RH7101.
  - Through helpers:
    - `ConstructPartsCodeFixUtilities.Format`: RH3005, RH5101, RH5102, RH5105–RH5109, RH5303–RH5308, RH5403, RH5404, and RH5417.
    - `FluentChainCodeFixHelper.FormatChainAsync`: `AttachedPartLineBreakCodeFixProviderBase`, RH5112, and RH5201.
    - `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync`: `GetOnlyMemberExpressionBodyCodeFixProviderBase` and `ExpressionBodyCodeFixUtilities` (RH3202).
  - Not involved: `UsingDirectiveCodeFixUtilities` (organize usings) and `DocumentationCommentCodeFixUtilities` (documentation element).
- **Configuration reading**: `ConfigurationManager.GetConfiguration` in `Reihitsu.Analyzer` is the only owner of what a `reihitsu.json` means: RH0001-001 matching, RH0001-003/-010 invalid files, RH0001-009 first occurrence, and `ParseLimit` for the whole-number form. `Reihitsu.Cli` does not reference `Reihitsu.Analyzer` (see `src/Reihitsu.Cli/Reihitsu.Cli.csproj`).
- **CLI**: `Program.ApplyOptionValue` and `TryParseMaxParallelism` (l. 191–215, l. 375). `IFileSystem` has `FileExists`, `DirectoryExists`, `ReadFileAsync`, `EnumerateFiles`, and `GetFullPath`, and no single-directory lookup yet.

## Breaking inputs

**Failure classes that reach the change:**
- **FC-015**: one decision with more than one owner. Three decisions are at risk: the value a `reihitsu.json` gives (CLI against `ConfigurationManager`), the default 150 (formatter, code-fix reader, CLI, usage text), and the file-name match (RH0001-001 against CLI-026).
- **FC-016**: the code-fix call sites listed above. Every site is a member, and a forgotten one silently passes the default.
- **FC-028**: detached `FormatNode` (RH5401, RH5419) against document-scoped calls.
- **FC-003**: range boundaries 1/0 and 2147483647/2147483648.
- **FC-017 and FC-035**: output-only tests that pass on `main` (*Premise*).
- **FC-033**: the CLI unit tests use a substitute `IFileSystem`. That normalizes away case sensitivity, encodings, and directories named `reihitsu.json`, so the lookup also needs an end-to-end test on the real file system.
- **FC-031**: the doc comments that name the option set, for example `ApplyOptionValue`'s "of `--lang-version` or `--max-parallelism`", and `ISourceFormatter.FormatSyntaxTree`.

**Matrices for every change: none applies.**
- No token is removed or replaced.
- No gap is joined or inspected.
- No Roslyn node type is handled.
- No declaration or documentation comment moves.
- No `SyntaxFactory` node is built.
- No element is picked by position.
- No converted or declared type is read.
- No anchor column is computed.
- No ordering move is made.
- *Cost on the analyzer path* does not apply: a code fix reads one configuration file per action and walks no nodes.

**Candidate inputs** (existing test that pins it, or "none found"):

RH0001-011 (analyzer):
- `{ "formatting": { "maximumLineLength": 120 } }`, `… 1 }`, `… 2147483647 }`, and `{ "formatting": { } }` are valid. None found. The design-section analog is `LimitAtTheBoundsOfTheRangeIsValid` and `EmptyDesignSectionIsValid`.
- Value `0`, `-1`, `"120"`, `null`, `120.0`, `1.2e2`, `1E2`, `2147483648`, `true`, `[]`, `{}`: one message, on the value. None found for `formatting`. The analog is `InvalidValueIsReportedForEverySetting`, `NonWholeNumberValueIsReported`, and `StringValueIsReported`. `ParseLimit` hard-codes `design` in its message (`ConfigurationManager.cs` l. 591), so the new section must not get a copy with its own text.
- `maximumLineWidth` and `MaximumLineLength` (case): unknown setting. None found.
- `{ "formatting": 150 }`, `[ ]`, `"x"`, `null`: the section must be an object. None found. The analog is `DesignSectionMustBeObject`.
- Repeated setting with the first valid, with the first invalid and a later one valid, a repeated section, and a later section that is not validated. None found. The analogs are `DesignSettingWrittenTwiceIsReportedOnSecondName`, `InvalidValueOfFirstSettingIsValidatedNextToLaterValidValue`, and `UnknownSettingInLaterDesignSectionIsNotReported`.
- Escaped names: `"maximumLineLength"` is the setting, so writing it twice is a repeat; `"formatting"` is the section. None found. The analog is `SettingNameWrittenWithJsonEscapeIsRepeatedSetting`.
- `{ "Formatting": { } }`: unknown section (row 1 of change doc output change 1). None found.
- Existing tests the change breaks or empties:
  - `RH0001…Tests.cs` l. 710 fails, because it now gets "section must be a JSON object".
  - l. 699, 1646, and 1783 still pass but no longer test an unknown section. Switch them to the spec's `"layout"` inputs.
  - `RH2008…Tests.cs` l. 482, `RH2009…Tests.cs` l. 364, and `RH2111…Tests.cs` l. 212 still pass. Switch them to `"layout"`.

SHARED-LIMIT-001 / SHARED-LIMIT-003 / SHARED-FIX-014 (code fixes):
- The value a fix reads, for each SHARED-LIMIT-001 example file: no file; `{ }`; `{ "formatting": { } }`; `{ "formatting": 120 }`; value 0; an empty file; `{ } junk`; `120, 0` → 120; `0, 120` → 150; `"naming": 1` next to 120 → 120; an unpaired surrogate escape anywhere else in the file → 150 (`ParseConfiguration` returns `null`); an unreadable file → 150. None found for `formatting`. The loader cases are pinned for RH0001 (`UppercaseConfigurationFileNameIsLoaded`, `ExactConfigurationFileBeforeLookalikeIsLoaded`). The harness can pass additional files to a code-fix test: see `RH8402…AnalyzerTests`, `TestState.AdditionalFiles`.
- Every call site in the code-fix candidate list passes the read value, not the default (FC-016). None found. An output-based test cannot see this (FMT-PIPE-037). Only a test that inspects the calls can, such as an architecture test over `Reihitsu.Analyzer.CodeFixes`.
- A Fix All whose documents lie in two projects with different files: each document reads its own project's file. None found.

FMT-PIPE-037 (formatter):
- The five entry points with the value 40, 150, and none give the spec example's output. None found. This passes on `main` too, so it covers only the output half.
- Each entry point's context carries the passed value; with none passed, it carries 150; `WithKeptParts` keeps it. None found. `Reihitsu.Formatter.Test` has internals access (`src/Reihitsu.Formatter/Properties/AssemblyInfo.cs`).
- The Playground passes none (`PlaygroundFormatter`). None needed beyond the default case.

CLI-025:
- `120`, `0120`, `2147483647` are accepted. `0`, `-1`, `+120`, ` 120`, `wide`, `120.5`, `2147483648` are invalid. Missing value. `100` then `120` → 120. None found for this option. The analogs are `ParseArgumentsMaxParallelismInvalidValueReturnsArgumentError`, `…WithoutValueReturnsArgumentError`, `ParseArgumentsRepeatedMaxParallelismUsesLastValue`, and `ParseArgumentsMaxParallelismAcceptsDecimalCount`.
- `--max-line-length --check src/` takes `--check` as the value and fails as invalid. The analog is `ParseArgumentsMaxParallelismConsumesFollowingOptionAsValue`.
- `-- --max-line-length` is a path. The analog is `ParseArgumentsMaxParallelismAfterSeparatorIsPath`.
- `0` followed by `120` is still an error. The analog is `ParseArgumentsInvalidMaxParallelismFollowedByValidCountReturnsArgumentError`.
- An invalid value together with `--help` fails (CLI-002 precedence).
- The help text: the analog is `HelpListsMaxParallelismWithItsDescription`.
- The value reaches the formatter for every file, whatever `reihitsu.json` holds. None found. It is observable only if `ISourceFormatter.FormatSyntaxTree` carries the length.

CLI-026:
- No file anywhere → 150.
- A file in the file's own directory, and a file in an ancestor directory.
- The nearest file without the setting while a file further up has it → 150, no fall-through.
- The nearest file with a problem in another section → its value.
- A directory named `reihitsu.json` is passed over.
- The spec example's four files in one run.
- A file given explicitly, and one reached through a directory.
- A relative path argument.
- With `--max-line-length`, the file is not read.
- `--max-parallelism 1` and `4` give every file the same value (CLI-022).
- A `reihitsu.json` saved as UTF-8 with a byte order mark gives its value. `Utf8JsonReader` fails on a BOM unless the text is decoded first, as `AdditionalText.GetText` does for the analyzer.
- A UTF-16 `reihitsu.json` gives its value.
- `Reihitsu.json` (another case) on a case-sensitive file system, as the lead decides under *Internal choices* 4.

None found for any of these. Run the file-system cells end to end on the real file system (FC-033).

Question 1's rows, once answered, including the amendment below.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH0001 analyzer (`ConfigurationManager`, `Configuration`, a new section model) | Must change |
| RH0001 rule page | Must stay. It names no section, and "only supported sections" stays true |
| Rule pages and package README of other rules | Not involved |
| Other configuration rules (RH2008, RH2009, RH2111, RH4009, RH8402) | Must stay: their limits and their reports are unchanged |
| Formatter: `FormattingContext`, the five entry points, `WithKeptParts` | Must change; output must stay |
| Formatter phases | Not involved |
| Code fixes: the call sites listed under *Mechanism and candidates*, and one reader of the value | Must change; every result must stay |
| Fix All | Not involved beyond each document reading its project's file |
| `Reihitsu.Core` | Not involved, unless the lead puts the configuration loader there (*Internal choices* 1) |
| CLI: `Program`, `ParseResult`, usage text, `FormatCommandHandler`, `ISourceFormatter`/`DefaultSourceFormatter`, `IFileSystem` | Must change |
| CLI README | Must change (done by the spec author) |
| Playground | Not involved: it passes none |
| Trace (`PipelineTraceCommand`, `scripts/trace.sh`) | Not involved now; see *Follow-up candidates* |
| Tests | Analyzer, formatter, CLI unit and end-to-end, and architecture (the call-site check) |

## Refuse option

**Refusing.** The limit is not carried in this run, and #2228 carries it together with its first visible effect.
- Cost: the same production code, only moved, about 250 to 350 lines here by the candidate lists above. That covers RH0001's section, the context property and the parameters of five entry points, one code-fix reader and the 16 call-site files, the CLI option, the CLI lookup, and the question-1 warnings if chosen.
- Gain: in #2228, the plumbing would be falsifiable by output.
- Loss: #2228, already the largest of the four, grows, and the maintainer's split is undone.
- The input class is not a rare one: every user of the CLI or a formatting code fix passes through it. Refusing is not worth it once the tests named above make each requirement falsifiable at its seam.

**Declaring a shape unsupported** is not an option. No syntax shape costs a special case here.

**Narrower option.** Defer FMT-PIPE-037's "reaches every phase" and SHARED-FIX-014 to #2228, and ship only RH0001-011, SHARED-LIMIT-003, and CLI-025/026. Nothing visible changes. But the CLI would then read a value it cannot pass, so this is not simpler than the requested change.

**Existing helpers to reuse instead of new code:**
- `ConfigurationManager.GetConfiguration`: the one loader.
- `ConfiguredLimitUtilities`: the pattern for a valid value or else the default.
- `ParseLimit`: the whole-number check, made section-neutral.
- `Program.TryParseMaxParallelism`: the digits-only parse.
- `IFileSystem.ReadFileAsync`: decoding by byte order mark (CLI-009).

## Output questions

**Amendment to question 1 of the spec author (CLI · a nearest `reihitsu.json` that cannot give the maximum line length).** The lead should merge these rows into the question before asking. As drafted, its rows are complete for the file states it lists but leave two kinds of case open:
- files whose problem lies at the edge of its options' boundary;
- the files that use the configuration file.

It also has one wrong message: for `{ "formatting": 150 }`, RH0001's text is `The 'formatting' section must be a JSON object.`, not the setting's message the row shows under B and C.

I add option **B2**: B, plus a warning for every problem RH0001 reports inside the `formatting` section, or about that section itself, also when the limit is taken. Everything else stays as in B.

Same input as question 1: `reihitsu-format --check src/`, where `/work/src/A.cs` needs no formatting and `/work/src/reihitsu.json` is the nearest file. `Before (main)` is the same in every row: the file is not read, no message, exit code 0. The *Premise* fixture shows this.

| `/work/src/reihitsu.json` | After, A | After, B | After, B2 (recommended) | After, C |
|---|---|---|---|---|
| `{ "formatting": { "maximumLineWidth": 120 } }` (misspelled setting) | no message; 150 | no message; 150 | `Warning: /work/src/reihitsu.json: Unknown configuration setting 'formatting.maximumLineWidth'. Using the maximum line length 150.` | no message; 150 |
| `{ "Formatting": { "maximumLineLength": 120 } }` (misspelled section) | no message; 150 | no message; 150 | no message; 150 (not the `formatting` section) | no message; 150 |
| `{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 0 } }` | no message; 120 | no message; 120 | `Warning: …: The 'formatting.maximumLineLength' setting appears more than once. Using the maximum line length 120.` | no message; 120 |
| `{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }` | no message; 150 | the setting's warning; 150 | the setting's warning; 150 | `Error processing /work/src/A.cs: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.`; exit code 2 |
| `{ "formatting": { }, "formatting": { "maximumLineLength": 120 } }` | no message; 150 | no message; 150 | `Warning: …: The 'formatting' section appears more than once. Using the maximum line length 150.` | no message; 150 |
| `{ "formatting": { "maximumLineLength": 120 }, "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` (RH0001 reports only invalid JSON syntax for the whole file, RH0001-010; the code fixes use 150) | no message; 150 | invalid-JSON warning; 150 | invalid-JSON warning; 150 | invalid-JSON error; exit code 2 |
| `{ "formatting": { "maximumLineLength": 120 } }` saved as UTF-8 with a byte order mark | no message; 120 | the same | the same | the same |
| a file whose bytes are not valid UTF-8 | no message; 150 | a warning, text to decide | a warning, text to decide | an error, text to decide |

The second, third, and fifth rows show both sides of B2's boundary.

Rows about which files use the configuration file, under B, B2, and C, where a message exists:
- **Only skipped files use it.** Every file below `/work/src/reihitsu.json` (invalid, value `0`) is skipped: `A.g.cs` by name, or a file with syntax errors. Recommended: no message, because no file was formatted with it.
- **Parallel processing.** `--max-parallelism 1` and `--max-parallelism 4` give the same output. The message comes before the lines of the first file, in selection order, that is formatted with the configuration file (CLI-022).
- **A write run that needs confirmation (CLI-018).** The message comes after the prompt. Nothing is written when the user aborts.

The rows above, with the spec author's rows, are complete for the content of the nearest file. One case is open only if the lead keeps the case-insensitive search (*Internal choices* 4): a directory above the file that cannot be listed. It is undecided between being passed over and failing with `Error processing …`, and it should then be added as a row.

**Why B2:** B's own reason covers a misspelled setting just as well. CI often runs without the analyzers, so a `formatting` section the user wrote that does not take effect should be named.

**Note for the lead:** the issue's "Done when" says the CLI's reporting "follows the CLI spec's existing error handling". The only existing rule that fits is CLI-016, "processing a file fails for any other reason", and it reads as option C for an unreadable file. Present C as the issue's own reading and B/B2 as the departures.

## Internal choices

1. **One owner for the value a `reihitsu.json` gives.** CLI-026 relies on RH0001-001, RH0001-009, RH0001-010, and RH0001-011, and so do the code fixes through SHARED-LIMIT-001. Today only `ConfigurationManager` (`Reihitsu.Analyzer`) decides them, and the CLI cannot reach it.
   - Options:
     - (a) The CLI references `Reihitsu.Analyzer`, with `InternalsVisibleTo("Reihitsu.Cli")` and an `AdditionalText` adapter for the file.
     - (b) Move the loader and its configuration model into `Reihitsu.Core`. Core then takes the `System.Text.Json` reference.
     - (c) A private parser in the CLI.
   - Recommendation: (a), or (b) if the lead prefers not to ship the analyzer assembly in the tool. Reject (c): it is FC-015 from the start. It would have to copy the escape-decoded name comparison, the surrogate scan, the first-occurrence rule, and the whole-number form, and question 1's B texts are RH0001's own messages.
   - None of these changes a visible output. The adapter is the issue's own code, not escalation 9.
2. **One owner for the default 150.** Recommendation: the formatter's default is the only constant. The code-fix reader and the CLI lookup return "no value", and the caller passes none. Otherwise "150" sits in four places. The usage text and the README state the number as text.
3. **Making SHARED-FIX-014 hold at every call site.**
   - Options:
     - (a) An architecture test: every call of the three node-level entry points in `Reihitsu.Analyzer.CodeFixes` passes the reader's value.
     - (b) A required parameter on those entry points.
     - (c) An optional parameter with nothing enforcing it.
   - Recommendation: (a). Option (b) touches 553 test calls of the entry points (`rg` over `tests/`), and (c) lets a forgotten call site pass 150 unnoticed until #2228.
4. **Matching the file name in CLI-026.**
   - Case-insensitive, as the spec states: on Linux this needs a listing of every ancestor directory for every file. That calls for a per-directory cache, and it adds the case of a directory that cannot be listed, which no requirement decides.
   - Probing the exact name `reihitsu.json` with `File.Exists` in each directory: costs nothing, passes over a directory of that name by itself, and differs from RH0001-001 only for a misspelled case of the name on a case-sensitive file system.
   - Neither changes output in this run. The difference becomes visible with #2228.
   - Recommendation: the exact-name probe, with CLI-026's text changed to match. If the lead keeps case-insensitive matching, add the unlistable directory to question 1.
5. **CLI-026 restates SHARED-LIMIT-001 instead of referencing it.** Its second bullet, "a valid `formatting.maximumLineLength` (RH0001-011) … also when RH0001 reports problems in other sections", can be read as 120 for the surrogate row above, while the code fixes give 150. Recommendation: CLI-026 says the CLI passes the value SHARED-LIMIT-001 and SHARED-LIMIT-003 give for the nearest file, the one a code fix would pass with that file. That widens SHARED-LIMIT-001's subject to the CLI. The CLI and the code fixes then agree on every file content by construction.
6. **FMT-PIPE-037's "MUST reach every phase"** can only be tested through the context. Recommendation: word it as "the formatting context of the run, and every copy of it, carries the value". The test then checks each entry point's context and `WithKeptParts`.
7. **`ISourceFormatter.FormatSyntaxTree` takes the length.** That is the CLI's existing test seam, so the CLI-025/026 tests can see the value passed per file. Recommended.
8. **The CLI reads `reihitsu.json` through its decoding path** (CLI-009), not as raw bytes, so a byte-order-mark or UTF-16 file reads as the analyzer reads it. Recommended.

## Issue goals

- **"Done when": "`sdd/specs/analyzer/RH0001.md` and its rule page".** Drop the rule-page part, as the spec author did. The page stays true. No visible change.
- **"Done when": "a code-fix test shows the configured limit reaching the formatter options".** No visible output can show this (FMT-PIPE-037). Replace it with a unit test of the code-fix reader for the SHARED-LIMIT-001 file cases, plus the call-site architecture test (*Internal choices* 3). No visible change.
- **"How the CLI reports an unreadable or invalid `reihitsu.json` follows the CLI spec's existing error handling".** CLI-016 reads as option C for the unreadable case, and the spec author recommends B. Keep it as question 1, with the note above. It is visible, so it is the maintainer's.
- The remaining goals stand: the setting and its default, RH0001 accepts and rejects it, CLI parsing and the per-file lookup, no analyzer for long lines, and no output change.

## Architecture findings

_None._ No defect exists yet. The structural hazard (one decision, two hosts) is *Internal choices* 1 and should be decided before the implementer starts.

## Follow-up candidates

For the issue manager to add to thoenissen/Reihitsu#2228, which removes these sentences or needs these values once wrapping lands. None of them is in this run's scope:
- `src/Reihitsu.Cli/README.MD`'s sentence "The formatter does not wrap long lines yet, …" and FMT-PIPE-037 as a whole must be replaced.
- `PipelineTraceCommand` builds its own `FormattingContext`. It will trace with 150 whatever `reihitsu.json` or `--max-line-length` says, unless it takes the CLI's value.
- The repository's root `reihitsu.json` reaches the Release build's analyzers from `binaries/` (`Directory.Build.props`, `scripts/README.md`). It can gain a `formatting` section only after `binaries/` is rebuilt with this RH0001. Otherwise the build reports the unknown section.
- Users of the analyzer package find the setting documented nowhere: only the CLI README names it. That is right while it changes nothing, but it needs a place once it does.
