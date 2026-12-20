Role: implementer
Commit: d9ed638 (round base; this round's commit carries this handover)
Verdict: #2341: tests pass; #2345: tests pass (text only, no tests)

Repair round 1, worklist auditor findings 1–3 of `05-auditor.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore; finding 1's direction follows `00-lead.md` Decisions taken row 4, and each suggested change was re-derived.

## thoenissen/Reihitsu#2341

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/validator.md` | *Run*: the architecture-test sentence now names what those tests check (specs, squad and script documents, source conventions) instead of "the documents". New paragraph: the rule pages under `documentation/rules/` and `src/Reihitsu.Analyzer.Package/README.MD` are read by the Analyzer project's self-hosting tests, not the architecture tests; when `git diff --name-only origin/main...HEAD -- documentation/rules src/Reihitsu.Analyzer.Package/README.MD` prints a path, also run `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`. Intro sentence, *Must not* exception, and a new `Steps` row updated to match. | Finding 1 (decision 4) |
| `squad/lanes.md`, `squad/README.md`, `.claude/agents/validator.md` | The one-clause summaries of the validator's text-only case name the extra tests. | Finding 1 |
| `squad/roles/implementer.md` | Step 6: follow `add-resource-texts` for the resources, not its *Validation* section; in a squad run step 7 says which tests run. Step 7: when the diff touches a rule page or the package README, also the Analyzer self-hosting tests that read them, by the check and command `validator.md#run` gives (a filtered run, not a whole project). | Finding 2; also finding 1 for the implementer's own rule-page/README edits in step 6 |

Finding 1 member check (re-derived, not copied): `rg` for repository Markdown reads in `tests/` outside `Reihitsu.ArchitectureTests` finds only `Reihitsu.Analyzer.Test/SelfHosting` (`RuleDocumentationConventionTests`, `RuleDocumentationExampleDiscovery`, `AnalyzerMetadataDiscovery`/`PackageReadmeRuleMetadata`), reading `documentation/rules/RH*.md`, `documentation/rules/general-notes.md`, and `src/Reihitsu.Analyzer.Package/README.MD`; the `documentation/rules` path in the check covers `general-notes.md` too. `Reihitsu.Tooling.Test` hits are path strings in data rows, not file reads; `Reihitsu.Playground.Test` reads no Markdown. The filter selects the whole `SelfHosting` namespace (16 tests, including the reflection-only `AnalyzerRulePolicyTests` and `CodeFixTestBaseCoverageTests`), which keeps the command simple at small cost.

`add-resource-texts.md` itself is unchanged: it serves users outside the squad, and the role file is the squad's owner of which tests run.

### Policy owners
- Which tests a text-only validator run adds: owner `squad/roles/validator.md` *Run*; `squad/lanes.md`, `squad/README.md`, `.claude/agents/validator.md` summarize, `squad/roles/implementer.md` step 7 links it (`rg -n "text-only|self-hosting tests" squad .claude/agents`).
- Which tests the implementer runs: `squad/roles/implementer.md` step 7; `add-resource-texts` *Validation* now explicitly yields to it inside a squad run.

### Production diff size
No `src` or script change this round: 6 Markdown files, 16 insertions, 9 deletions. No new type.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` (to prove the prescribed filter selects the tests): Passed 16, Failed 0, 1 m 46 s.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Both test runs recorded with `SQUAD_ROLE=implementer` in `timing.log` (not staged).

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._ The docs lane, which skips the validator, has the same gap for rule-page edits; the auditor placed it under finding 1's decision as pre-existing, and decision 4 does not extend to it, so it is left as is.

## thoenissen/Reihitsu#2345

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/lead.md` | Section 4, *Continue or spawn fresh*: a fresh follow-up's prompt also carries "the timing-log prefix above" (the sentence sits in section 4, so it refers to it by position). | Finding 3 |

### Tests run
Markdown only; covered by the architecture run above.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._
