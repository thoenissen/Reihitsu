Role: spec checker
Commit: 1188f993b1b5b75b39e9ecd737ffa6c1c7035b22
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5601UseTabsCorrectlyFormatterTests.cs:417` and `:448` (their `[Requirement]` lists); row 12 of *Examples for the tests* in `04-spec-author.md` | The spec author named FMT-CLEAN-011 and FMT-TAB-003 for row 12. No test the diff adds or newly tags carries either ID. The two row tables assert that the preparation phase keeps a tab at the end of a comment, a message, and skipped text, but are tagged only RH5601-001, RH5601-002, and FMT-TAB-002. `05-test-implementer.md` says the removal is pinned by the existing `DirectiveLineEndWhitespaceTests`; those are tagged FMT-CLEAN-011, but the diff does not add or newly tag them. Both requirements are covered by older tagged tests, so the coverage test passes. | test implementer |

## Checked
1. ok. Change doc present and `Accepted`, no plan, six visible output changes, each with the maintainer's answer or the answered pattern under `Decisions`.
2. ok. The diff's behavior is stated by RH5601-001/002, FMT-TAB-002/003, and SHARED-FIX-015; no contradiction found. The `csharp` blocks of the change doc were run through `scripts/format.sh`: the outputs that the doc attributes to the formatter match. Its code-fix claims were not run again; the tagged tests assert them on the spec examples.
3. ok. No ID added, retired, or renumbered; the ledger is unchanged.
4. ok. No type added, renamed, or removed; `sdd/specs/README.md` needs no change.
5. ok. `general-notes.md` carries the sentence of change-doc section 6; `documentation/rules/RH5601.md` is unchanged and nothing this change does makes it wrong.
6. ok. Both batches are answered; the one follow-up candidate is in `00-lead.md`; no open question is in a spec.
7. ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 55 s - Reihitsu.ArchitectureTests.dll (net11.0)`. No new requirement.
8. finding 1. Otherwise the tags of the added and newly tagged tests agree with the two test handovers.
9. ok. Only `sdd/work/region-name-tabs/`.

`scripts/lane-check.sh behavior-change`: confirmed.

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It relayed a wish for shorter waits, which changed no check.
