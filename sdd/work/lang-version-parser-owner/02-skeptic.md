Role: skeptic
Commit: 837b951
Verdict: proceed

The change is right in kind and size. One reason in the change doc is wrong and must be corrected before the tests are written (*Internal choices*, 1).

## Premise

Real, as a duplicated rule, not as a wrong output. `LanguageVersionFacts.TryParse` on the option's value has exactly three call sites in `src/`: `Program.ApplyOptionValue`, `PipelineTraceCommand.TryParseLanguageVersion`, and `CodeFixRunCommand.TryParseLanguageVersion` (also called by `CompileFixtureCommand`). Each is followed by its own copy of the error sentence and of the pair `LanguageVersionResolver.Resolve` / `ExceedsMaximum`. The caller is the command line of each command.

The copies have not drifted. On the unchanged code, all four commands agree on every value below (`scripts/format.sh <file> --check`, `scripts/trace.sh <file>`, `scripts/apply-fix.sh RH3202 <dir>`, `scripts/compile-fixture.sh <dir>`, each with `--lang-version <value>`, on a fixture `class C { }`):

| Value | All four commands |
|---|---|
| `{0}`, ` 12`, `12 `, `--check`, `csharp12`, `15.1`, `012` | exit 2, the command's sentence with the value quoted verbatim, then the usage text |
| `iso-1`, `LatestMajor` | accepted, no warning |
| `PREVIEW` | accepted, one warning that quotes `'PREVIEW'` as written |

`reihitsu-format` with two values: `foo` then `10` exits 2 and reports `'foo'`; `10` then `preview` warns for `preview`. `--max-parallelism 0 --lang-version 99` reports only the parallelism error.

The issue is wrong that unifying the copies must change what an end user sees. The difference in wording is a prefix and one letter, and CLI-002 states the CLI's text verbatim.

Change doc claims checked and correct: `Reihitsu.Tooling` references `Reihitsu.Cli` and sees its internals and the formatter's; `Reihitsu.Core.dll` and the formatter are packed under `analyzers/dotnet/cs`; the formatter references `Reihitsu.Core`; FMT-PIPE-008 owns the newest version and the clamp.

## Mechanism and candidates

_N/A._ Not a bug.

## Breaking inputs

Classes that reach the change: FC-015 and FC-016 (a copy survives, see *Architecture findings*), FC-017 (assertions weaker than CLI-002), FC-031 (stale comments, listed under *Surfaces*). None of the *Matrices for every change* applies: no token, trivia, node, or analyzer path is touched.

The outcomes of the dispatch (`LanguageVersionFacts.TryParse`, then `Resolve` and `ExceedsMaximum`) and the ways the surrounding form can fail:

| Candidate | `reihitsu-format` | `trace` / `apply-fix` / `compile-fixture` |
|---|---|---|
| Invalid value, whole sentence | **none found**: `ProgramTests` and `CliEndToEndTests` check only fragments (`--lang-version`, `'foo'`, `'99'`), so a lower-case or prefixed message would pass | pinned: `PipelineTraceCommandLanguageVersionTests`, `CodeFixRunCommandLanguageVersionTests`, `CompileFixtureCommandArgumentTests` |
| Empty value (given, invalid) | none found | pinned for `trace` and `apply-fix`; `compile-fixture` shares the code of `apply-fix` |
| Option-like value (`--check`) | none found for this option | pinned for `trace` and `apply-fix` |
| Missing value: must not reach the parser, which accepts null as the default version | pinned (`ParseArgumentsLangVersionWithoutValueReturnsArgumentError`, `MainLangVersionWithoutValueReturnsError`) | pinned for all three |
| Invalid value followed by a valid one: the first error stays | none found for this option; pinned for `--max-parallelism` | does not apply, a repetition is an error |
| Valid value followed by another: the last one wins, and the too-new mark is reset | pinned (`ParseArgumentsRepeatedLangVersionUsesLastValue`) | repetition error pinned for all three |
| Too-new value in another letter case (`PREVIEW`): the warning quotes it as written | none found | none found |
| Value holding format characters (`{0}`) | none found | none found |
| Turkish culture (below) | none found | none found |
| `default`, `latest`, concrete versions, `preview` | pinned (`ProgramTests`) | pinned |

The Turkish culture is the one input that can make two forms of one sentence go wrong for a real user. The two forms differ in the letter `I`/`i`, and .NET takes the culture from the environment: with `LC_ALL=tr_TR.UTF-8`, a one-line program printed `İ` for `char.ToUpper('i')` and `ı` for `char.ToLower('I')`. Today both forms are literals, and `reihitsu-format` and `trace` print the correct text under that environment. A culture-sensitive case change would break CLI-002 there, and no test under the default culture would notice.

What the test implementer must cover:

1. CLI-002, `reihitsu-format`: the whole message by equality for `99`, an empty value, and `--check`, and `foo` followed by `10` reports `foo`.
2. The whole message by equality with the current culture set to `tr-TR`: `reihitsu-format` and one tool.
3. CLI-004: `PREVIEW` is lowered, and the exceeding value is kept as written.
4. `{0}` as one more data row of 1. It is worth a row, not a test of its own.

These pass on the unchanged code: they are characterization tests, and none of them can be red first. No test needs to compare the commands with each other.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| CLI argument parsing (`Program`) | code changes, every output stays |
| `trace`, `apply-fix`, `compile-fixture` | code changes, every output stays |
| Comments | must change where they claim ownership: the class summary of `CodeFixRunCommand` ("owns ... the `--lang-version` parser") and the summary of its `TryParseLanguageVersion` ("the one parser of the option for every command in this assembly") |
| CLI spec | requirements stay; `Code owners`, and the CLI row of `sdd/specs/README.md`, change when a type is added |
| `scripts/README.md`, CLI README | must stay; their promise that the tools take the values of `reihitsu-format` stays true |
| `LanguageVersionResolver`, formatter, analyzers, code fixes, `Reihitsu.Core`, rule pages | not involved |

## Refuse option

Leave the three copies. Cost: none today, because they agree on every value checked. The requested change costs about one small type and removes about as many lines as it adds, with no new mechanism, so refusing saves almost nothing and leaves a rule to change in three places. Not recommended. Declaring a shape unsupported does not apply: no syntax is involved.

Existing helpers: `Reihitsu.Core` has none for this decision. `LanguageVersionResolver` owns the resolution already and is called, not copied.

## Output questions

_None._ CLI-002 and CLI-004 decide every output of `reihitsu-format`, and the tools are no visible surface.

## Internal choices

1. **The repeated option and the missing value of the three tools.** The change doc keeps them per command "because the commands differ there on purpose or in their own conventions". That holds between `reihitsu-format` and the tools, but not among the tools: `trace` and `Reihitsu.Tooling` have the same check order and the same two messages (`--lang-version may only be specified once.`, `missing value for --lang-version.`).
   - a) Share the tools' option handling too, in `Reihitsu.Cli`: one method for the three tools, which asks the value's owner, while `Program` asks the owner directly. No output changes, existing tests pin both messages for all three tools, and both methods are rewritten anyway. It fits *Scope* in `squad/findings.md`.
   - b) Share only the value, as drafted, and leave the second copy.
   - Recommendation: a). The issue's comment puts the missing-value message and the handling of a repeated option out of scope; a) changes neither, it only removes the copy. With b), the change doc still has to state the true reason, which is scope and not a difference between the tools.
2. **Change doc wording.** "The tools start each of theirs with their name and a lower-case letter" is not true for each: some start with the option name, such as `apply-fix: --lang-version may only be specified once.` The point it supports holds: none starts with a capital letter. Recommendation: say that.
3. **The change doc itself.** `sdd/README.md` does not require one for a refactoring that keeps every output; only the lane check does, for production next to tooling. Splitting the run to avoid it would leave a copy behind. Recommendation: keep it.

## Issue goals

- "Pass against the one text": drop. It would change the CLI's text against CLI-002, or the tools' against their conventions. Dropping it changes no visible output (decision 1 in `00-lead.md`).
- "Exactly one method parses the value and produces its error text": keep the purpose, one owner, but do not bind the number of methods. No visible effect.
- "For example `Reihitsu.Core`" as the location: drop. The reasons in the change doc hold.
- A change of the CLI spec's `--lang-version` requirement: drop. CLI-002 and CLI-004 already state the behavior.

## Architecture findings

- The tools' handling of a repeated option and of a missing value is stated twice, in `PipelineTraceCommand.TryParseLanguageVersion` and `CodeFixRunCommand.TryParseLanguageVersion`, and stays so under the drafted change doc. See *Internal choices*, 1.

## Follow-up candidates

_None._ If the lead takes option b) of *Internal choices*, 1, the remaining copy is a cleanup for the deferred register.
