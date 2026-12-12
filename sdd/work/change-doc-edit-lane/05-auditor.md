Role: auditor
Commit: 9ef1b15e365a98fb135fc2f33be66fc4b897c359
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#2218 (read through `gh api`, body and one triage comment, which is agent text), `00-lead.md` through `04-spec-checker.md`, and the diff.

## Scope
Full audit. Head 9ef1b15 (checked out, clean tree); `origin/main` is dbf08c71f75c8418acc686c137f6ae847965a19b (`git ls-remote`), an ancestor of HEAD. `git diff origin/main...HEAD` holds exactly what the handovers describe: `src/Reihitsu.Tooling/LaneClassifier.cs`, `src/Reihitsu.Tooling/LaneCheckCommand.cs`, `tests/Reihitsu.Tooling.Test/Unit/LaneCheckCommandTests.cs`, `scripts/README.md`, `squad/lanes.md`, and `sdd/work/change-doc-edit-lane/`. The merge of `origin/main` after the cleaner (bdfb5d5..9ef1b15) touches nothing under `src/Reihitsu.Tooling`, `tests/Reihitsu.Tooling.Test`, or `scripts`, so the cleaner's build and the implementer's tooling run stand.

Issue requirement ("Done when"): the lane-check table and `squad/lanes.md` state one rule — a modified change doc is text and fits `docs`, an added or deleted one keeps the change-doc category — and `LaneClassifier.ClassifyChange` plus the new `LaneCheckCommandTests` agree with it. The issue's scenario (`M` of `sdd/changes/2026-10/doc-comment-move-owner.md`, `docs` claim) is pinned by `ExecuteConfirmsTheDocsLaneForAModifiedChangeDoc`. Rules 2–5 and the claim check read the category through `TryGetRequiredLane` and `Decide`; traced for a modified change doc in each: rule 2 → `bug-fix` / no lane next to tooling, rule 3 → `tooling` / no lane with wording, rule 4 → `tests` / `wording`, rule 5 → `docs` / `tests`; each is pinned by a test row. Real `git diff --name-status --no-renames` output was checked to write `M\t<path>` with no score, as the tests feed it.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Tooling/LaneCheckCommand.cs:102`, the claim-check verdict line | – (code quality: message correctness) | – | PR-introduced | The verdict now prints a false statement when the diff modifies a change doc. Input: `M\tsdd/changes/2026-10/doc-comment-move-owner.md` and `M\tsrc/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs`, `--lane behavior-change --text-only fail`. Output: `Text       sdd/changes/2026-10/doc-comment-move-owner.md` and then `LANE CHECK: mismatch — claimed behavior-change, but the diff contains no change doc under sdd/changes/; it needs bug-fix`. The diff does contain a change doc under `sdd/changes/`. Before the change, every path there was a change doc, so the message was true. This `LANE CHECK:` line is the evidence the run report quotes (`scripts/README.md`), so a lead reading it is misled about why the claim failed. `ExecuteRejectsABehaviorChangeClaimWhoseOnlyChangeDocIsModified` asserts only the prefix and `it needs bug-fix`, so rewording breaks no test. This is a compiled string, so it is not text cleanup. | Name the missing thing as the rule now defines it, e.g. "the diff adds or deletes no change doc under sdd/changes/". Optionally assert the full line in that test. |
| 2 | low | `src/Reihitsu.Tooling/Enumerations/PathCategory.cs` (summaries of `ChangeDoc` and `Text`); `src/Reihitsu.Tooling/LaneClassifier.cs`, summary of `ClassifyPath` | FC-031 | – | PR-introduced | The diff changes what the categories mean, but their documentation still describes the old meaning. `PathCategory.ChangeDoc` says "A change doc under `sdd/changes/`", but it now holds only a change doc the diff adds or deletes. `PathCategory.Text` says "Documentation, specs, templates, or a C# file proven text-only" and does not mention a modified change doc, which is now text. `ClassifyPath` says "Classifies one changed path", but for a change doc it now gives a status-free answer that the table no longer uses: a public caller gets `ChangeDoc` for a modified change doc. Its only production caller (`--wording-paths`) is not affected. These members hold: the `ClassifyChange` summary, the `TryReadChanges` summary, the comment in `Decide`, and the `TryGetRequiredLane` summary, which uses "change doc" in the new sense. This is comment-only and cannot reach compiled behavior (verifiable with `scripts/verify-text-only.sh`). | Update the two enum summaries to the new meaning. Say in `ClassifyPath`'s summary that it ignores the change's status, so a change doc is `ChangeDoc` there, and that `ClassifyChange` decides a modified one. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A change doc counts as text (`ClassifyChange`: `category == ChangeDoc && status is "M" or "T"`) | the exact name-status field (`fields[0]`) of the one line, plus `ClassifyPath`'s `sdd/changes/` prefix (case-insensitive) on the same line's path | (a) the claim check in `Decide` (`categories.Contains(PathCategory.ChangeDoc)`); (b) the rules in `TryGetRequiredLane` (`hasChangeDoc`); (c) `--wording-paths` (`ClassifyPath(..., false) == Wording`); (d) the table rows in `scripts/README.md` and the sentence in `squad/lanes.md` | (a) and (b) read the same per-line categories, so they cannot disagree. (c) is independent of the change-doc decision, because a change doc is never wording. (d) names `M`/`T` as text and `A`/`D` as change doc, matching the code. `is "M" or "T"` binds as `is ("M" or "T")`. A rename is given as `D` + `A` (`--no-renames`), so both halves keep `ChangeDoc`, as the table says. | holds |
| A `behavior-change` claim needs a change doc (comment and condition in `Decide`) | the category list of the whole diff | rule 2–5 `hasChangeDoc` in `LaneClassifier` | same list, same category | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which category a changed path under `sdd/changes/` gets | `rg -n "ClassifyPath\|ClassifyChange\|PathCategory\.ChangeDoc\|sdd/changes"` over `src`, `scripts`, `.github`, and `tests`: `LaneClassifier.ClassifyPath` (prefix) and `LaneClassifier.ClassifyChange` (status, delegates to `ClassifyPath`). `LaneCheckCommand.Execute` only calls them. `scripts/lane-check.sh` and `scripts/lane-check/lane-check.cs` hold no path list, and no CI workflow reads `sdd/changes`. | one owner, holds |
| The statement of the rule in prose | `scripts/README.md` (table, claim paragraph, closing paragraph) and `squad/lanes.md` (category paragraph, which links the table as the one statement). The `lanes.md` bullets use "change doc" in the new sense. | consistent, holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExecuteConfirmsTheDocsLaneForAModifiedChangeDoc` (`pass`, `fail`) | An `M` change doc alone is text and fits `docs`, whatever the proof found | exit ≠ 0, a `ChangeDoc` line, or a verdict other than `confirmed — claimed docs, diff needs docs` | `Run` (exact exit, exact category line, `DoesNotContain("ChangeDoc")`, exact verdict) | adequate |
| `ExecuteConfirmsTheDocsLaneForAModifiedChangeDocWithOtherText` | An `M` change doc next to other text still fits `docs` | exit ≠ 0 or another verdict | `Run`, exit plus full verdict | adequate |
| `ExecuteRejectsADocsClaimForAnAddedOrDeletedChangeDoc` (`A`, `D`) | `A` and `D` keep `ChangeDoc` and need `behavior-change` | a `Text` line, or a verdict other than the mismatch naming `behavior-change`. Kills a mutation that turns `D` into text. | `Run`, exact | adequate |
| `ExecuteRejectsADocsClaimForARenamedChangeDoc` | A rename (`D` + `A`) keeps both halves `ChangeDoc` | either half listed as `Text` | `Run`, exact | adequate |
| `ExecuteRequiresTheBehaviorChangeLaneForAnAddedChangeDocNextToAModifiedOne` | Under one diff, `M` → `Text` and `A` → `ChangeDoc`, and the diff needs `behavior-change` | wrong category on either line, or wrong verdict for either claim | `Run`, both claims | adequate |
| `ExecuteRejectsABehaviorChangeClaimWhoseOnlyChangeDocIsModified` | An `M` change doc does not satisfy the `behavior-change` claim check | exit 0. Only the claim-check branch prints `it needs`, since `Covers(BehaviorChange, BugFix)` is true. | `Run`, prefix plus `it needs bug-fix` | adequate for the decision; the full line is not pinned (see finding 1) |
| `ExecuteTreatsAModifiedChangeDocAsNoChangeDoc` (5 rows) | In rules 2–5, an `M` change doc counts as no change doc | a verdict naming another lane. The `wording` and `tooling` rows also pass on `main`; they are labeled as the stable side. | `Run`, exit plus exact verdict | adequate |
| `ExecuteReportsNoLaneWhenOnlyAModifiedChangeDocStandsNextToTooling` (2 rows) | An `M` change doc does not lift production or wording next to tooling out of "no lane" | exit ≠ 3 | `Run`, exit plus verdict prefix | adequate. Each row has exactly one no-lane reason, so the prefix suffices. |

## Failure classes dismissed
- FC-001, FC-002: traced under *Guard scope*. The guard inspects exactly the status field that decides, and "modified" became an explicit condition (`M` or `T`).
- FC-003: both sides of the status condition are tested (`M` versus `A`/`D`/rename), and both sides of the proof verdict for the `M` cell. The `T` member is untested; it is unreachable (see *Hints*), so it is not a finding (`sdd/policy.md`, *Supported inputs*).
- FC-015, FC-016: one owner (*Policy ownership*). The sibling shapes of the decision are the other rules that read `hasChangeDoc` (rules 2–5 and the claim check), and each is pinned.
- FC-017: see *Assertion adequacy*.
- FC-031: finding 2.
- FC-033: the tests feed name-status lines directly. The real `git diff --name-status --no-renames` writes `M\t<path>` with no similarity score, so nothing is normalized away. `TextReader.ReadLine` splits LF and CRLF alike.
- FC-034: the reproduction uses the issue's own path and command shape.
- FC-035: expected values come from `00-lead.md` decisions 1 and 3, not from a run of the code.
- FC-032, FC-037: no formatter change and no comment-only proof is claimed.
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-046 and every class matrix: they concern C# syntax handling, code fixes, formatter phases, unsupported shapes, or analyzer-path cost. The change is a path-and-status classifier in repository tooling that reads no syntax tree.

## Architecture findings
_None._

## Hints
- `ClassifyChange` treats status `T` (type change) as modified (lead decision 5). No run produces a type change of a Markdown change doc, so the branch serves an unreached input and no test pins it. Dropping `"T"` would change no reachable verdict. This is not a finding: the cost is one pattern alternative.
- With a modified change doc now admitted by the `docs` lane, no role check mechanically separates a record correction from a new decision written into a merged change doc. `sdd/README.md`, *Change docs*, forbids the latter ("Change docs are history"), and only spec-checker check 1 touches it indirectly. The lane check cannot tell the two apart, and that limit is inherent to the issue's choice. This is an observation, not a defect of the diff.
- Naming: `TryReadChanges`'s out parameter and the matching local in `Execute` are still called `paths`, although they now hold `(Status, Path)` changes. The parameter documentation explains it.

## Follow-up candidates
_None._
