Role: spec author
Commit: d07f37f
Verdict: spec written

The prompt contained an intended fix: replace the coverage sentence of SHARED-DEBUG-003 with a statement. I did not take it from the prompt. I took it from the maintainer's option B answer in `00-lead.md`, which is binding.

## Option-A work dropped

These paths match `origin/main` again: `documentation/rules/RH2006.md`, `documentation/rules/RH2007.md`, `sdd/specs/analyzer/RH2006.md`, `sdd/specs/analyzer/RH2007.md`, `sdd/specs/requirement-ids.txt` (the SHARED-DEBUG-004 and SHARED-DEBUG-005 lines are gone; no ID was ever on `main`), and `sdd/specs/shared/debug-message-text.md` apart from the edit below. `sdd/changes/2026-12/debug-message-empty-parts.md` is deleted. None of these paths changed on `main` since the merge base `85ac016`.

## Changed requirements

- SHARED-DEBUG-003 — A conditional without text on every path is no message — clarified:
  - The coverage sentence ("leaves every other message … unspecified") is replaced. The new sentence says that a `??` expression, a concatenation the compiler does not fold, and an interpolated string with a non-constant hole count as having text under SHARED-DEBUG-001, including as a branch or an arm, and are deliberately not reported. It names `null ?? ""`, `"" + string.Empty`, and `$"{string.Empty}"`.
  - One sentence is added to its `Why:`.
  - The normative sentence, the example, and the ID are unchanged.

No requirement ID, no ledger line, no `Uses` row, and no code owner changed.

## Decisions on the rulebook (for the lead's table)

- **No new requirement ID.** On `main`, SHARED-DEBUG-001 already states "a message whose value is not known at compile time MUST be treated as having text, except the forms SHARED-DEBUG-002 and SHARED-DEBUG-003 name". That sentence already decides all three forms as having text. The removed coverage sentence contradicted it. The fix is to state the boundary where the contradiction was, not to add a decision. Alternative: a new SHARED-DEBUG-004 that restates SHARED-DEBUG-001 for these forms. It would need a covering test, which takes the run out of the docs lane.
- **No change doc.** Intended behavior does not change, and no diagnostic changes. This is a clarification under `sdd/README.md`, *When a change doc is required*: it writes down behavior that exists and that SHARED-DEBUG-001 already demands.
- **No new test needed.** No requirement is added. SHARED-DEBUG-003 is already covered by the RH2006 and RH2007 tests tagged with it, so `RequirementCoverageTests` is unaffected. No existing test pins any of the three forms. The closest one is `RH2006DebugAssertMustProvideMessageTextAnalyzerTests.VerifyConditionalWithOnePathWithTextIsNotReported` (`[Requirement("SHARED-DEBUG-003")]`). It asserts that `flag ? "" : message ?? ""` is not reported, but its `??` has a part with text (`message`), so it does not pin a form built only from empty parts. Pinning the three forms would be an optional characterization test in the tests lane. The rules do not require it.
- **No example lines added.** The three forms are named inline in the sentence. Lines added to the example block would be test seeds with no covering test.
- **No rule page change.** Nothing that is reported changes.

## Examples for the tests

_None._ No requirement is added and no example changed.

## Examples checked

- The forms named in the new sentence: I did not rerun the analyzer, because `src/` has no diff since the merge base. The skeptic built a scratch project against the analyzer DLL (`02-skeptic.md`, *Premise*). It found `"" + string.Empty`, `$"{string.Empty}"`, and `null ?? ""` not reported, while `"" + null` (folded to the constant `""`) was reported. That matches "the compiler does not fold".
- "Also as a branch or an arm": the first spec author's scratch build (`01-spec-author.md`, *Examples checked*) found `flag ? "" + string.Empty : null ?? ""` not reported today. That matches.
- The existing example block of SHARED-DEBUG-003 is unchanged.

## Lane check

`scripts/lane-check.sh docs --head worktree` printed:

```
TEXT-ONLY PROOF: PASS — base=85ac016 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none
LANE CHECK: confirmed — claimed docs, diff needs docs
```

Compared with the base, the only changed path outside `sdd/work/` is `sdd/specs/shared/debug-message-text.md`. The ledger is identical to `main`, so the CI check against removed ledger lines does not apply to the PR diff.

## Output questions

_None._ The maintainer's option B answer settles the three forms.

## Internal choices

- The boundary is worded by its cause: "the compiler does not fold to a constant", "combines values without text". The three forms are given as examples, not as a closed list. Alternative: list only the issue's three forms, which would leave chains and nesting open again.
- The added `Why:` sentence gives the reason as rarity plus not following each operator's parts. `00-lead.md` records no reason from the maintainer. Alternative: no `Why:` addition, which leaves "deliberately" without a reason.

## Follow-up candidates

_None._ One fact the lead may want in the PR's review notes: the skeptic found that RH3003's fix rewrites `"" + " "` (reported by RH2006) to `string.Empty + " "`, which this spec now states is deliberately not reported. Under option B that outcome is intended, not a defect.
