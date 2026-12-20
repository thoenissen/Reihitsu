Role: auditor
Commit: 78d4d15686741813363b07f757dea73b666747aa
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Scope

Full audit. Head 78d4d15 (checked out; `git rev-parse HEAD`), base `origin/main` af8657e9c75e060df6daa734b9b9993e4442cfc9 (fetched, equal to the prompt's SHA, an ancestor of HEAD). The diff against the base is what the handovers describe: `scripts/proof/verify-text-only.cs` (`.claude/` moved from `_nonCompiledPrefixes` to `_behavioralPrefixes`, one summary), `scripts/README.md` (one paragraph), `tests/Reihitsu.Tooling.Test/Helpers/TextOnlyProofFixture.cs` and `tests/Reihitsu.Tooling.Test/Unit/TextOnlyProofPathClassTests.cs` (new), and this run's `sdd/work/` files. Nothing was built or run by the auditor; the roles' build and focused test results are taken as reported. Counterparts opened: `Proof.Verify` and `Proof.IsNonCompiledPath`, `src/Reihitsu.Tooling/LaneClassifier.cs`, `scripts/lane-check.sh`, `scripts/README.md` (*The text-only proof*, *The lane check*), `squad/roles/auditor.md` (*Reduced audit*), `squad/lead.md` (sections 6 and the text cleanup), `squad/roles/cleaner.md`, and every tracked file under `.claude/`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `scripts/proof/verify-text-only.cs` `IsNonCompiledPath` (Markdown check first, line 618) with `_behavioralPrefixes` `.claude/`; `scripts/README.md:229` ("Markdown is text wherever it lives, … `.claude/**` included, because nothing in it executes, even where it … defines an agent or a command") | FC-001, FC-016 | – | same requirement (the issue's stated reason), PR-introduced (the README's justification) | The issue's decision is "a `.claude` change that alters what executes is behavior"; the predicate approximates it by the file extension. The class, by member: `.claude/settings.json` (permissions) — behavioral, holds; `.claude/launch.json` — behavioral, holds; a non-Markdown hook script — behavioral, holds; `.claude/agents/*.md` — **text, fails**: all ten role files carry YAML frontmatter `tools:`, `model:`, `effort:` that Claude Code reads to decide which tools and model a subagent runs with (`CLAUDE.md`: "re-tuning a role stays a one-line frontmatter change"). Counterexample: a head commit that changes `.claude/agents/auditor.md` from `tools: Bash, Read, Write, Glob, Grep` to `tools: Bash, Read, Edit, Write, Glob, Grep` gives `text-only  .claude/agents/auditor.md  —  non-compiled text file` and `TEXT-ONLY PROOF: PASS`, exit 0 — the same path as the run's own row `.claude/agents/sample.md`, since non-C# content is never read. That grants the auditor an edit tool, the same kind of change as a permission in `settings.json`, and it can take the routes the issue names: a reduced audit (the diff is Markdown only and proven text-only, `squad/roles/auditor.md`, *Reduced audit*) and a text cleanup after a passing audit with no second audit (`squad/lead.md`). `.claude/commands/*.md` can carry the same frontmatter (`allowed-tools`, `model`) and inline shell lines, though none does on the current tree. The README sentence the run added asserts the opposite of the frontmatter fact for agent definitions. The issue is `agent-filed`, so its "Markdown stays text" goal is a proposal the lead can adjust; nothing visible is in question. | Decide the Markdown exemption for `.claude/**` by the cause, not the extension: either make every file under `.claude/agents/**` (and, if the lead wants the hypothetical members closed, `.claude/commands/**`) behavioral, Markdown included — the Markdown check in `IsNonCompiledPath` then runs after a check for those prefixes — with a test row for `.claude/agents/<name>.md` and a remaining text row (for example `.claude/agents/README.md` only if it stays text); or keep the classification and correct the README and the inline comment to say that frontmatter configuration in agent and command definitions is deliberately accepted as text, and why. The first matches the issue's own reasoning. |
| 2 | low | `scripts/README.md:229`, last-but-one sentence | – | – | PR-introduced | The rewritten paragraph now puts `.claude/**` Markdown in the same position as `scripts/**` Markdown (text for the proof), but the sentence that warns about the lane check still says only "the lane check still classifies every path under `scripts/**`, Markdown included, as tooling". The lane check classifies every path under `.claude/**` as tooling too (`scripts/README.md:251`, `LaneClassifier._toolingPrefixes`), so a reader can take `.claude/**/*.md` to be docs-lane text. Confined to documentation; cannot reach compiled behavior. | Name both: "every path under `scripts/**` and `.claude/**`, Markdown included". |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a changed non-C# file text for the proof (`IsNonCompiledPath`) | the path only: `.md` extension (case-insensitive) first, then the prefixes `scripts/`, `.github/workflows/`, `.claude/` (behavioral), then `.github/ISSUE_TEMPLATE/`, `documentation/`, `plans/` (text); `\` normalized, prefixes compared case-insensitively | the issue's decision "does the change alter what executes"; `squad/roles/auditor.md` *Reduced audit* and `squad/lead.md` section 6 use the same extension proxy ("every changed path Markdown or C#") | The extension proxy is narrower than the decision for `.claude/agents/*.md` frontmatter; agrees for every non-Markdown member | finding #1 |
| Lane check category of `.claude/**` (`LaneClassifier._toolingPrefixes`) | path prefix `.claude/` | the proof's verdict only decides whether C# under `src/` and `tests/` counts as text | Independent decisions; unchanged. A diff with a non-Markdown `.claude` file next to a comment-only C# change under `src/` now gets "no lane" instead of `tooling`, exactly as a `scripts/**` file already does | holds (see Hints) |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which non-C# paths the text-only proof treats as text | `rg -n "_nonCompiledPrefixes\|_behavioralPrefixes\|IsNonCompiledPath" scripts src tests`: one owner, `Proof.IsNonCompiledPath` with its two arrays in `scripts/proof/verify-text-only.cs`; documented once, `scripts/README.md:229`. `src/Reihitsu.Tooling/LaneClassifier.cs:27` `_toolingPrefixes` is the lane classification, a different decision. `squad/roles/auditor.md:34` and `squad/lead.md:143` state the reduced-audit shape by extension, a different decision that reads the proof's verdict | one owner; holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NonMarkdownFileUnderClaudeCarriesBehavior` (3 rows) | a modified non-Markdown file under `.claude/` fails the proof | exit 0, a `text-only` line, or a PASS verdict | `TextOnlyProofFixture` runs the real proof (`dotnet run`) over a real two-commit git repository with an isolated git configuration; no normalization | adequate; the detail text is deliberately unpinned |
| `MarkdownUnderClaudeAndFilesUnderOtherNonCompiledPathsAreText` (6 rows) | Markdown under `.claude/` (also `.MD`) and non-Markdown under the remaining text prefixes stay text | exit 1, a `BEHAVIORAL` line, or another detail | same | adequate; covers the other side of the moved prefix (FC-003) |
| `NonMarkdownFileUnderClaudeFailsADiffWithMarkdownNextToIt` | per-file verdicts in a mixed diff, and the summary count | wrong class for either file, exit 0, or a count other than `1 of 2` | same | adequate |

## Failure classes dismissed
- FC-001, FC-016 — reported as finding #1. FC-002 — the requirement's qualifier "non-Markdown" is an explicit condition (the Markdown check); the gap is the proxy, not a missing qualifier.
- FC-003 — both sides of the moved prefix and of the Markdown check are tested (rows above).
- FC-015 — one owner (*Policy ownership*).
- FC-017 — assertions match the guarantee (*Assertion adequacy*).
- FC-031 — the `_behavioralPrefixes` summary was updated and describes the array; the `_nonCompiledPrefixes` and `IsNonCompiledPath` summaries still hold; the inline Markdown comment is unchanged and is the claim finding #1 questions.
- FC-032 — no project result is carried across a compiled change; the change is a standalone script.
- FC-033 — the tests run the real proof over a real repository, by revision, without line-ending or path normalization.
- FC-034 — the rows include the issue's own paths (`.claude/settings.json`, `.claude/launch.json`).
- FC-035 — the tests were red at 5ad9259 (4 failed, the issue's reason) and written before the fix.
- FC-037 — no comment-only claim is made for this diff.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046 and every class matrix — they concern analyzers, code fixes, formatter phases, the precheck, or the analyzer path; the diff changes none of them, only a standalone file-based tool, its documentation, and tooling tests.

## Architecture findings
_None._ Finding #1 is a proxy narrower than its decision in one owner, not two owners of one decision.

## Hints
- `.claude/settings.json` holds `permissions` only today; the README's "permissions and hooks in `.claude/settings.json`" reads as what the file configures, which is true of the file's role, not of its current content.
- Lane-check consequence, intended by the issue and parallel to `scripts/**`: a diff that changes `.claude/settings.json` together with a comment-only C# file under `src/` now fails the proof, so the C# file counts as production, and production next to tooling without a change doc gets no lane (exit 3) where it got `tooling` before.
- These are the repository's first tests that launch a file-based app build (`dotnet run scripts/proof/verify-text-only.cs`) from inside a test; under the SonarCloud workflow that child build runs inside `dotnet-coverage collect` and between `sonarscanner begin` and `end`. The PR's CI is the evidence; nothing here suggests it fails.
- `TextOnlyProofFixture.RunAsync` repeats the process-launch code of `RepositoryScriptRunner.RunAsync` with a different executable; a test helper, and the Bash route would not run on Windows.

## Follow-up candidates
- Tooling cleanup (not filtered, `sdd/policy.md` *Follow-up filter*): `_nonCompiledPrefixes` lists `plans/`, which no tracked path uses and which `scripts/README.md:229` does not name among the known non-compiled text paths; the code and its one documentation statement differ by a dead prefix. Pre-existing on af8657e; no defect.
