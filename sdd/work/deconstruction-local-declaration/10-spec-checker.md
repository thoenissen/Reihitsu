Role: spec checker
Commit: 062faad
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore. Checked `git diff origin/main` on `claude/lucid-bohr-fns4ou` (head 062faad).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/blank-lines.md` FMT-BLANK-002 (normative sentence, second sentence); `sdd/specs/analyzer/RH5021.md` RH5021-001 (first sentence) and RH5021-002 (the sentence "A deconstruction declaration directly after a local declaration ... is a local declaration and is not reported"); `sdd/specs/analyzer/RH5029.md` RH5029-001 (the list "a local declaration statement ... or a deconstruction declaration") | `sdd/README.md` (*Specs*): "A rule that a shared policy already states is referenced by its ID, never restated", and a spec "states only what is its own". SHARED-BLANK-009 defines what a local declaration is, including that `(a, f) = t;` is not one. FMT-BLANK-002 repeats that definition and the `(a, f) = t;` case in its normative text; RH5021-001 and RH5029-001 list the two kinds again. RH5021-002 repeats the RH5021-001 consequence for a deconstruction declaration after a declaration. This is the skeptic's note left to this check (`00-lead.md`, row 8): it is a finding. Examples that show the behavior are fine and stay; the restated definitions go, leaving the reference to SHARED-BLANK-009 and what is the spec's own (RH5021-002: the deconstructing assignment without a declaration is an assignment and exempt). Low severity, wording only; no ID or example changes | spec author |
| 2 | 2 | `sdd/changes/2026-12/deconstruction-local-declaration.md` header, `Affected requirements` | The diff changes the expected output of one example each in FMT-SPACE-024 (`horizontal-spacing.md`) and FMT-BREAK-056 (`line-breaks-joins.md`) because of the new blank lines; the change doc names neither and lists no such output change. The behavior is the one the doc states, so this is only the record: add both to `Affected requirements` (as `(example)`, like FMT-BREAK-006) | spec author |

## Checked
1. Change doc exactly when required: ok. It exists (behavior change), has no task list or plan, has `Visible output changes`, is `Accepted`, and every visible change has a `Decisions` entry with the maintainer's answer (batch 1 Q1 B, Q2 B; batch 2 Q1 A, Q2 A, Q3 A). It names no path or handover of the run's folder. Finding 2 concerns its header only.
2. Specs match the diff: findings 1 and 2. Otherwise every changed behavior (RH5029-001/002, RH5021-001/002, FMT-BLANK-002, FMT-BREAK-006, SHARED-BLANK-009) is stated, the requirement format holds (normative sentence first, `Why:`, examples, `{|RH####:…|}` markup), and the code matches the spec as read (`BlankLineSpacingPolicy`, both analyzers, `BlankLineStatementSpacingRewriter`).
3. IDs: ok. SHARED-BLANK-009 is the next free number, inserted after SHARED-BLANK-008 in `sdd/specs/requirement-ids.txt`; nothing reused, renumbered, or deleted.
4. Code owners: ok. No owner type added, renamed, or removed; `BlankLineSpacingPolicy` already owns SHARED-BLANK; `Uses` of the touched specs lists SHARED-BLANK-009 (RH5021, RH5029, FMT-BLANK, FMT-BREAK statements) and FMT-BLANK-002, FMT-BREAK-006 (blank-line-spacing); `sdd/specs/README.md` needs no change.
5. User documentation: ok. RH5021 and RH5029 pages gain the one sentence the change doc quotes; no formatter mention, no note about an exception or withheld fix; the `### Correction` of each page is unchanged and still equals the fix's output; no ID range or `helpLinkUri` change.
6. Open questions: ok. Every output question of the spec author's and the skeptic's handovers is answered (`00-lead.md`, *Maintainer answers*) or decided by an answered pattern (rows 1, 2, 6); none is written into a spec; follow-up candidates: none.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331`. SHARED-BLANK-009 and the other touched requirements have covering `[Requirement]` tests in the diff.
8. Test tags: ok. I compared the `[Requirement]` tags of the new RH5029, RH5021, formatter, parity, and Core tests with `05-test-implementer.md`'s `Tests` table: they match row by row; the existing tests whose expected output changed keep their tags (FMT-BREAK-056, FMT-SPACE-024); every spec example (RH5029-001, RH5021-001, RH5021-002, FMT-BLANK-002, FMT-BREAK-006, SHARED-BLANK-009 twice) is tagged on a `SpecExample…` test.
9. Nothing left behind: ok. `sdd/work/` holds only `deconstruction-local-declaration/`, which the lead deletes before publishing.

## Follow-up candidates
_None._
