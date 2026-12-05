# Lead — eol-whitespace-owner

- Issue: thoenissen/Reihitsu#2022 — `agent-filed` (goals are proposals)
- Slug: `eol-whitespace-owner`
- Branch: `claude/kind-planck-4jp4qb` (session-designated)
- Draft PR: #2112
- Lane: **bug-fix**. Reason: the issue reports a difference between the code and the specs FMT-CLEAN-001 / FMT-BREAK-029 (the cleanup phase is named the one owner of end-of-line whitespace, yet other formatter components remove it too) and expects no visible output change; the change is in production paths without a change doc. The issue's `Lane:` line (bug-fix) agrees.
- Roles run: skeptic (premise + reachability) → test implementer (reproduction / characterization of each remover) → implementer → cleaner → spec checker → auditor → validator. Spec author only if a clarification of the spec is needed (the issue's "Done when" allows naming a remaining remover in the spec with its reason).
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Issue goal "removed by the cleanup phase alone" vs. `TargetWriteBackUtilities` and `UsingTrailingTriviaBuilder`, which run where no cleanup phase follows (FMT-PIPE-010/029/030) | Narrow the goal to "within the formatting pipeline": the cleanup phase is the sole remover there; the two out-of-pipeline removers stay and are named in the spec with their reason (issue's "Done when" allows this). Spec author runs for this clarification | Skeptic 01: both are required by their specs and reached by code fixes (node-level fixes, RH7101, RH7201) | Keeps every removal; outputs unchanged | |
| 2 | skeptic | `ExpressionBodyToBlockConverter`:140 in scope? | Drop from scope: it removes leading indentation of the `;` line after a directive, not end-of-line whitespace | Skeptic 01 | Not touched | |
| 3 | skeptic | Which test values must stay | Whole-pipeline, entry-point, and code-fix outputs must stay unchanged; phase-level expected values (phase unit tests) may change, as they are internal intermediate states | Skeptic 01; phase outputs are not a visible surface | Only intermediate, non-user-visible values change | |
| 4 | skeptic | Architecture finding: cleanup phase, documentation-comment phase, and expression-body method/constructor transforms all remove the same whitespace inside the pipeline; transforms predict a later line break | Change the structure in this run: remove the removals from the documentation-comment phase and the two transforms, so the cleanup phase is the single owner in the pipeline; that is the issue itself and stays within the formatter components it names | findings.md: narrow fix otherwise keeps the copy/prediction | Final outputs must stay identical (decision 3); any difference becomes an output question | |
| 5 | skeptic | Re-run skeptic after the spec clarification? | No: the clarification only records the skeptic's own recommendation (decision 1) | Avoids a redundant pass | Spec text only | |
| 6 | spec author | Using-directive phase (`UsingTrailingTriviaBuilder`) is inside the pipeline yet keeps removing (FMT-PIPE-030) | Confirmed: FMT-CLEAN-010 reads "cleanup phase is the only remover in the pipeline, except the using-directive phase"; this is the intended reading of decision 1 | Its output must be final when run alone by `OrganizeUsingDirectivesInDocumentAsync` | No removal is dropped there | ae41838 |
| 7 | spec author | New requirement FMT-CLEAN-010 without a change doc? | No change doc: it is a clarification of the one-owner principle already stated in FMT-BREAK-029's `Why:`; intended final behavior does not change | sdd/README *Change docs* records changes of intended behavior; none here | Final outputs unchanged (decision 3) | ae41838 |
| 8 | test implementer | FMT-PIPE-021 example 1 states the structural phase output `int Get(){return 42;}`, contradicting FMT-CLEAN-010 | Route to the spec author: update the example to the FMT-CLEAN-010 value; phase-level tests follow FMT-CLEAN-010 | Spec must not contradict itself | Internal phase output only; final outputs unchanged | a7ec336 |
| 9 | spec author | FMT-STRUCT-026 "MAY drop whitespace with a removed `=>` and its line break" vs. FMT-CLEAN-010 | No conflict, texts unchanged: that whitespace belongs to the removed token and its line break goes with it; FMT-CLEAN-010 covers whitespace that stays in front of a line break in the output | Spec author 04 reading; revisit only if the auditor reads a conflict | Spec reading only | a7ec336 |
| 10 | auditor 08 | Finding #1a: switch-case brace phase (`BlockWrapTriviaUtilities.GetCarriedTrailingTrivia`, `endsLine: true`) removes end-of-line whitespace in the pipeline | Repair round 1, same requirement: make the phase keep the whitespace (the issue's purpose: one owner), not name it as an exception; test implementer adds FMT-CLEAN-010 phase-level and whole-pipeline tests first, implementer repairs | No spec requires that removal; naming it would keep the duplicate owner | Final outputs unchanged: the cleanup phase removes the same whitespace; any final difference becomes an output question | b31d9f5 |
| 11 | auditor 08 | Finding #1b: FMT-STRUCT-031 requires removal of whitespace together with a removed `;` behind `}`, contradicting FMT-CLEAN-010 (revisits decision 9) | Repair round 1, spec author: FMT-CLEAN-010 states it does not cover whitespace a structural requirement removes together with a removed token (FMT-STRUCT-031, FMT-STRUCT-026's `=>`, the field split's comma) | Removes the contradiction; writes decision 9 into the spec | Spec text only; behavior required by FMT-STRUCT-031 unchanged | a46609e |
| 12 | auditor 08 | Finding #2: `EndOfLineWhitespace` remark says "only phase" though the using phase is an exception | Repair round 1, implementer (code comment, it edits code in this round anyway) | Comment must describe the code | Comment only | b31d9f5 |
| 13 | auditor 14 | Finding #3: missing phase-level tests for the switch phase where the next token stands on the same line (`case 1:··· K(2);`, `K(3);··· break;`) | Repair round 2, test implementer: add the tests (same requirement) | Pins the other side of the repaired branch | Tests only; outputs already byte-identical to main per audit 14 | 101f438 |
| 14 | auditor 14 | Finding #4: stale XML summary of `GetBlockStatements` in `SwitchCaseBraceRewriter.cs` | Repair round 2, cleaner (code comment), proven text-only with `scripts/verify-text-only.sh` | Comment must describe the code | Comment only | dd8d82f |
| 15 | auditor 14 | Hint: `RemoveBraces` drops a brace with its trailing trivia, not named in the carve-out | No action: handover 10 shows it unreachable for this shape in the pipeline; not a finding | Supported inputs: no caller reaches it | Nothing changes | |

## Follow-up candidates

(none yet)

## State

- Last step finished: spec author (02-spec-author.md, FMT-CLEAN-010 added, ae41838). Lane check bug-fix confirmed. No output questions open.
- Test implementer done (03, reproduced, 47f668b; 45 phase-level tests fail as expected).
- Spec author 04 done (a7ec336: FMT-PIPE-021 and FMT-STRUCT-026 examples).
- Implementer 05 done (d0b2763 production, a225bbb handover; all suites green).
- Cleaner 06 done (fac5df5, clean).
- Spec checker 07 done (978e93c, consistent). main not behind; Release build green.
- Auditor 08 (66e5de6, audited head 2cd19c3): findings. Repair round 1 started (decisions 10-12).
- Spec author 09 done (a46609e).
- Test implementer 10 done (886e5b6; 9 switch-case tests fail as intended).
- Implementer 11 done (b31d9f5; all suites green).
- Cleaner 12 done (c7d3178, clean).
- Spec checker 13 done (fef8c17, consistent). main not behind; Release build green.
- Auditor 14 (7cb53b6, audited head 5525740): #1a, #1b, #2 closed; new findings #3 (medium, test), #4 (low, comment). Repair round 2 (decisions 13-15).
- Test implementer 15 done (101f438, 6 tests).
- Cleaner 16 done (dd8d82f, text-only proof PASS).
- Spec checker 17 done (a6168c5, consistent).
- Auditor 18 (08e2095): PASS. Audited SHA: 723f6c791b45c3ec373739481c78df8f5aae521e.
- Open worklist: validator 19 -> publish (lane check, usage, note, delete sdd/work, trigger, PR body).
