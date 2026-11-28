Role: test implementer
Commit: a3f2d4a
Verdict: #2005: tests written; #2007: tests written; #2008: no scenario

No intended fix, suspected cause, or hoped-for verdict was carried in my prompt; the tests below follow the issues' "Done when" items.

## thoenissen/Reihitsu#2005

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PhaseOwnershipDocumentationTests.OwnershipMapMatchesRuntimePhaseOrder` (changed: reads `sdd/formatter-architecture.md`) | — (tooling) | `RepositoryRoot.Find`, `ExtractOwnershipMap` | Red: `Missing ownership map file .../sdd/formatter-architecture.md.` Green once the table moves there |
| `PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` (changed: same path) | — | `FindUnresolvedGuardNames` | Red, same message; green after the move |
| `PhaseOwnershipDocumentationTests.OwnershipMapHasOneHome` (new) | — | `FindOwnershipMapHomes` | Red: lists `AGENTS.md` as the only home. Green when `sdd/formatter-architecture.md` is the one Markdown file holding `<!-- formatter-phase-ownership:start -->` |
| `PhaseOwnershipDocumentationTests.OwnershipMapHomeSearchReportsEveryCopy` (new, checks the search) | — | `CreateGuardFixture`, `FindOwnershipMapHomes` | Green: reports both copies, skips `sdd/work/`, `squad/notes/`, `obj/`, non-Markdown |
| The 18 `GuardCheck*` fixture tests (changed: the fixture writes the map to `sdd/formatter-architecture.md`) | — | `CreateGuardFixture` | Green |
| `MarkdownLinkTests.EveryRelativeMarkdownLinkResolves` (new) | — | `ScanForBrokenLinks` | Green on head (about 1100 relative links, none broken). It has to stay green after the move |
| `MarkdownLinkTests.ScanReportsLinkToMissingFile`, `ScanAcceptsLinksToExistingFileAndDirectory`, `ScanReportsAnchorWithoutHeading`, `ScanAcceptsAnchorsDerivedFromHeadings`, `ScanNumbersAnchorsOfRepeatedHeadings`, `ScanChecksAnchorsIntoTheSameFile`, `ScanSkipsExternalLinksCodeAndAnchorsIntoOtherFiles`, `ScanTakesNoAnchorFromFencedHeading`, `ScanSkipsTemporaryFoldersAndBuildOutput` (new, check the scanner, both sides of each condition) | — | `FixtureDirectory` | Green |

**Path choice for the implementer.** The tests fix the new home of the phase-ownership table as `sdd/formatter-architecture.md` (constant `OwnershipMapFile`). The issue names `sdd/specs/formatter/architecture.md` only as an example. That place does not work: `SpecCatalog.EnumerateSpecFiles` treats every `*.md` under `sdd/specs/` as a spec, so a non-spec architecture doc there fails the spec-structure and index checks. If the lead wants another path, only the constant changes. The table keeps its two markers.

**Mutation check.** I renamed `## Supported inputs` in `AGENTS.md` in the working tree and reverted it afterwards. `EveryRelativeMarkdownLinkResolves` failed and named `AGENTS.md:78`, `squad/README.md:72`, and `squad/README.md:84`. So the link test catches a moved section whose links were not updated.

### Not covered, and why

- **"`AGENTS.md` at or below about 12k characters."** No test. "About" is an estimate, not a threshold, and a size test would become a permanent rule that the issue does not ask for. The lead or auditor measures it with `wc -c AGENTS.md`. Whether to add a size budget is a lead decision; see Follow-up candidates.
- **Links written as prose** (`` `AGENTS.md`, *Supported inputs* ``). These are not Markdown links, so no scanner can resolve them. The spec checker or auditor has to `rg` for the moved section names across `squad/`, `sdd/`, `.claude/`, `documentation/`, and `src/`. At a3f2d4a no source file under `src/` or `tests/` names `AGENTS.md` sections (`git grep "AGENTS\|Supported inputs\|Code-fix coverage\|Special cases do not grow" -- src tests` finds only the test files above and the Tooling lane tests).
- **"Role files name the reads they require."** This is about wording, and no test decides it. It goes to the spec checker and auditor.
- **`LaneClassifierTests` / `LaneCheckCommandTests`.** They pin lane categories of `AGENTS.md`, `CLAUDE.md`, and `squad/**`, and those categories do not change. The new docs under `sdd/` fall under the existing `sdd/` category. Left unchanged.
- **Failure classes.** The catalog's classes concern analyzer, code-fix, and formatter behavior, and this run changes none of it. No class reaches documentation moves.

## thoenissen/Reihitsu#2007

### Tests

The "every link resolves" item is covered by `MarkdownLinkTests.EveryRelativeMarkdownLinkResolves` and its scanner tests (see #2005). It applies to the parts split out of `squad/README.md` and to every `#anchor` into them.

### Not covered, and why

- **"Core at or below about a third of today's `squad/README.md`."** No test, for the same reason as the 12k target. Today the file is 31.8k characters by the issue's count, and `wc -c squad/README.md` measures it.
- **"Each role file names the parts it reads and when."** This is about wording; it goes to the spec checker and auditor.
- **The scanner skips `squad/notes/` and `sdd/work/`.** Both folders are temporary, so their links to moved sections need no update. `SquadNoteReferenceTests` uses the same exclusion argument.

## thoenissen/Reihitsu#2008

No test applies. The issue adds failure-class matrices and role-file steps under `squad/`, and no test in the repository reads `squad/failure-classes.md` or the role files' steps (`rg` over `tests/` for `failure-classes`, `FC-`, `squad/roles` finds none). Any `#anchor` links the new text adds are covered by `MarkdownLinkTests.EveryRelativeMarkdownLinkResolves`.

## Whole run

### Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~PhaseOwnershipDocumentationTests|FullyQualifiedName~SquadNoteReferenceTests"
```

The full architecture project on this commit has 259 tests, of which 3 fail: the three expected-red `PhaseOwnershipDocumentationTests` named above. All others pass.

### Follow-up candidates

- Whether to pin the size targets of `AGENTS.md` and the `squad/README.md` core with a test, so later edits cannot regrow them. This is a process rule, and the lead decides it; the run does not need it.
