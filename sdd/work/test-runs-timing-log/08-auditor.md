Role: auditor
Commit: e7a57e777a6a8a2ec1626f6c4e43c207cc05a453
Verdict: findings (#2341: findings; #2345: pass)

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## Scope

Head e7a57e7 (checkout verified); base `origin/main` 1b07ee5df9d6f281cc1d00f08c5da07fd134469d, fetched, equal to the prompt's SHA, and an ancestor of the head. Repair delta against 4bfe200 (repair round 1). The diff `4bfe200..HEAD` outside `sdd/work/` is six Markdown files — `.claude/agents/validator.md`, `squad/README.md`, `squad/lanes.md`, `squad/lead.md`, `squad/roles/implementer.md`, `squad/roles/validator.md` — exactly what `06-implementer.md` describes. The repair did not grow into another surface and changed no spec, so this is a delta audit. Evidence for the code the repair left alone (`scripts/test.sh`, the Tooling tests) is byte-identical to the first audit and is reused. Check 9: every changed path is tooling or text. The spec checker's lane check (`confirmed — tooling`) still holds, because only `sdd/work/` changed after it. Checks 10 and 11 are N/A: no visible surface, and no code within *Special cases do not grow the source*.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member it listed is now covered. A rule-page or package-README edit on a text-only diff triggers the Analyzer self-hosting filter (`validator.md` *Run*). The git pathspec matches the tracked case `README.MD`, and `documentation/rules` also covers `general-notes.md`, which `RuleDocumentationConventionTests` reads. `FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting` selects all five classes in that namespace and nothing else. The members it listed as holding still hold. The wrong sentence now names what the architecture tests check. Finding #4 below is a member that #1's enumeration did not name. |
| 2 | closed | Implementer step 6 now says to follow `add-resource-texts` for the resources, not for its *Validation* section. No other squad role reaches a command with a test step: `rg add-resource-texts\|create-rule-doc squad/roles` finds only the spec author and the spec checker, and they reach `create-rule-doc`, which has no test command. |
| 3 | closed | `lead.md` section 4: a fresh follow-up's prompt now carries "the timing-log prefix above", which is the prefix defined in the same section's first paragraph. No other place in `lead.md`, `several-issues.md`, or `repairs.md` lists what a spawn prompt contains. |

## thoenissen/Reihitsu#2341

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `squad/roles/validator.md`, *Run* (text-only branch); `squad/lanes.md`, *Order*; the docs lane row of `squad/lanes.md` ("Validator: only if a compiled file changed") | FC-001 | #1 | PR-introduced | The failing decision is the same as in #1: a diff that `verify-text-only.sh` proves text-only is taken to fail no local check of the default run. The components are the same too: the validator's text-only branch against the default run (`scripts/build.sh` plus `test.sh --no-build`). The failing check this time is the Release build, not a test. The proof passes documentation, comment, and layout trivia in any `.cs` file (its header: "a documentation edit … never fails the proof"). The text-only branch then builds only the reference closure of `Reihitsu.ArchitectureTests`, and that closure leaves out `Reihitsu.Playground`, `Reihitsu.Playground.Test`, and `Reihitsu.SelfHosting.Test`. In Release the repository's own analyzers (`binaries/`) run with `TreatWarningsAsErrors`, so trivia can break the build. **Counterexample (constructed and run):** in a worktree of `origin/main`, delete the `<summary>` of the public class `PlaygroundFormatter` in `src/Reihitsu.Playground/PlaygroundFormatter.cs`. The proof prints `TEXT-ONLY PROOF: PASS … 1 C# comment/layout-only; xml-doc impact: 1 file(s)` (exit 0). `dotnet build src/Reihitsu.Playground -c Release` then fails with `error RH8001: Non-private classes must be documented`. The lane check makes such a diff text, so it belongs to the docs lane. That lane has no cleaner, and its validator runs because a compiled file changed. The validator now runs only `--project architecture`, so the failure first shows in CI after publishing. Before this run, the validator built the whole solution here, and running the validator in the docs lane at all exists for this case. **Members:** text-only C# edits under `src/Reihitsu.Playground/`, `tests/Reihitsu.Playground.Test/`, and `tests/Reihitsu.SelfHosting.Test/` fail. Every trivia kind the proof admits can raise an analyzer warning: missing documentation (RH8001 and its siblings), spacing and layout (RH5xxx/RH6xxx), method length counted in lines (RH2008), and a malformed or unresolved XML-doc `cref`. Edits that hold: C# files in the closure (`src/` Analyzer, CodeFixes, Core, Formatter, Cli, Tooling and their test projects), because `test.sh --project architecture` builds them in Release; any C# edit in a lane with a cleaner, because the cleaner runs `scripts/build.sh`; and a tooling-lane C# edit, because the cleaner runs whenever a C# file changed. | Use the cause, not the project list (`findings.md`, *Refuse by the cause*): on a text-only diff that changes any `.cs` file, the validator runs `scripts/build.sh` first and then the architecture tests (and the self-hosting filter) with `--no-build`, the way the line-count step already runs `build.sh` on a text-only diff. Update the *Steps* table and `lanes.md` to match. A diff with no C# change keeps the build-free branch. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Also run the Analyzer self-hosting tests | `git diff --name-only origin/main...HEAD -- documentation/rules src/Reihitsu.Analyzer.Package/README.MD` (merge base, the same as the proof) | the files those tests read: `documentation/rules/RH*.md`, `documentation/rules/general-notes.md`, `src/Reihitsu.Analyzer.Package/README.MD` (`AnalyzerMetadataDiscovery`, `RuleDocumentationExampleDiscovery`, `RuleDocumentationConventionTests`) | Agree. The pathspec is a superset, the case matches the tracked file, and deletions are listed too | ok |
| Which tests run | `FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting` | the namespace of the five classes in `tests/Reihitsu.Analyzer.Test/SelfHosting/` (no other file declares it) | Agree | ok |
| Validator skips the default run | proof verdict: Markdown anywhere, `.claude/`, `.github/ISSUE_TEMPLATE/`, `documentation/`, `plans/`, and C# whose only changes are comment, documentation, or layout trivia | what the default run checks locally: the Release build of all 16 solution projects plus the tests | Disagree for C# outside the architecture reference closure (build) | finding #4 |
| The implementer's extra run (step 7) | "when the diff touches a rule page or the analyzer package README", with the check from `validator.md#run` | the validator's trigger | Agree. It is the same check, linked rather than copied | ok |

Other files the proof calls text, checked against tests outside the architecture tests, and found to hold:
- `src/Reihitsu.Cli/README.MD`: no test reads it.
- `documentation/cognitive-complexity.md`, `.claude/**`, `.github/ISSUE_TEMPLATE/**`, `plans/**`: no reader outside `Reihitsu.ArchitectureTests` (`rg` over `tests/` for repository-root reads).
- Root Markdown: `LaneClassifierTests.ClassifyPathClassifiesEveryRootMarkdownFile` reads it, but `LaneClassifier.IsRootMarkdownText` classifies every root `.md` file, so no Markdown edit can fail that test.
- Playground `wwwroot` and `src/**/*.json`: the proof does not pass these (`src/` is not a non-compiled prefix), so they take the default run.

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tests a text-only validator run adds | `squad/roles/validator.md` *Run* (owner). One-clause summaries in `squad/lanes.md`, `squad/README.md`, and `.claude/agents/validator.md`. `squad/roles/implementer.md` step 7 links it (`rg -n "project architecture\|architecture tests" squad .claude scripts/README.md`) | single owner; summaries agree. The content is finding #4 |
| Which tests the implementer runs | `squad/roles/implementer.md` step 7; `add-resource-texts` *Validation* now explicitly yields to it inside a squad run (step 6); `squad/roles/test-implementer.md` line 60 for the test implementer | consistent; #2 closed |
| What a spawn prompt carries | `squad/lead.md` section 4: the first paragraph, plus the follow-up sentence that refers back to it | consistent; #3 closed |

### Assertion adequacy
_N/A — the repair adds or changes no test. It is Markdown only, and the Tooling tests from the first audit are byte-identical._

### Failure classes dismissed
- FC-001: not dismissed. See finding #4.
- FC-015: the repair adds no second owner. Implementer step 7 links the validator's check instead of copying it.
- FC-031: every sentence the repair changed describes the new rule. The validator intro, the *Must not* exception, the *Steps* row, and the three summaries all name the extra tests.
- FC-002, FC-003, FC-016, FC-017, FC-032–FC-037, FC-044, and all formatter, analyzer, code-fix, trivia, and semantics classes (FC-004–FC-014, FC-018–FC-030, FC-038–FC-043, FC-045, FC-046): the repair changes only process Markdown. No script, compiled file, or test reaches them. The dismissals of the first audit for `scripts/test.sh` and the Tooling tests are unchanged, because that code is unchanged.

### Architecture findings
Finding #4 repeats the class of #1. In both, `scripts/verify-text-only.sh` (whose verdict means "no compiled behavior changed") is used as the predicate for "no local check of the default run can fail", and the two disagree. #1 found the disagreement in tests reading Markdown. #4 finds it in the Release build of projects outside the architecture tests' reference closure. The rule "text-only means skip the default run" is the shared decision. The one place it is stated is `squad/roles/validator.md` *Run*, which is in the run's own scope. Under `findings.md`, a repeated class is decided as an architecture finding, not as another repair round. Refusing by the cause, as the suggested change does (any changed `.cs` file gets the Release build), closes this axis without listing projects.

## thoenissen/Reihitsu#2345

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None. #3 is closed | – |

### Guard scope
_N/A — no predicate; one Markdown sentence._

### Policy ownership
See #2341, *What a spawn prompt carries*.

### Assertion adequacy
_N/A — no test; Markdown only._

### Failure classes dismissed
Every class: the repair changes one sentence in the lead's playbook, and no code, script, or test reaches it.

### Architecture findings
_None._

## Whole run

### Runs
- `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/verify-text-only.sh --base origin/main --head worktree`, in a temporary worktree of `origin/main` with the Playground summary deleted: PASS, exit 0.
- `dotnet build src/Reihitsu.Playground/Reihitsu.Playground.csproj -c Release` in the same worktree: `error RH8001`. This was a hand-written build of one project for the counterexample, so it is not in the timing log. The worktree has been removed.
- No test was run. The implementer's 302/302 architecture tests and 16/16 self-hosting tests and the spec checker's 302/302 are trusted.

### Hints
- `Reihitsu.Formatter.Test` `LayoutContributorOwnershipTests.AtMostOneAlignmentContributorPlacesEachLineOfShippedSources` (in the default run, outside the architecture tests) computes the formatter layout of every shipped `src/**/*.cs` file. A layout-only edit that the proof passes, such as a new line break inside a nested aligned construct, changes its input and could make it fail only in CI. This is uncertain: I did not construct a failing shape, and one would also be a formatter defect. The suggested change for #4 does not cover it, because it adds a build, not this test.

### Follow-up candidates
_None._ The docs-lane gap for rule-page-only edits (no compiled file, so no validator) was already recorded in `00-lead.md` from 05 and 06.

### Memory
No user memory was used; the memory index held no note.
