Role: auditor
Commit: 7ac4d4dfacbe22a8b3d4676a9d1c42f6a85d6b99
Verdict: findings

One finding, medium, about cost only. No output was found that differs from the specs. My prompt carried no intended fix, suspected cause, or hoped-for verdict; it named one thing two roles had not measured, which is measured below.

## Scope
Full audit. Head `7ac4d4dfacbe22a8b3d4676a9d1c42f6a85d6b99`; base `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, which `git ls-remote origin refs/heads/main` still gives and which is the merge base. The working tree was clean and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

How the outputs were checked, all outside the repository, with the branch CLI (`scripts/format.sh --force`) against a model I wrote from the text of FMT-BLANK-026, not from the code or the tests:

| Input | Files | Result |
|---|---|---|
| Every sequence of up to 4 (between members: up to 5, with fewer kinds) of: switching, restoring, `//`, `///`, `#if` that stays open, `#endif`, whole disabled group, group with inactive directives; in all four gaps, without authored blank lines | 25,728 | 24,921 as the model; the other 807 differ only by the blank line FMT-BLANK-011 writes above a comment directly behind the using block |
| Random sequences of up to 9 lines, half of them with authored blank lines, half CRLF, with 14 forms of switching and 7 of restoring directives and `/* */` comments | 10,000 | as the model, apart from the FMT-BLANK-011 line above and the authored blank lines below a documentation comment, which FMT-BLANK-010 removes; no mixed line endings |
| Random sequences with region directives and `#else`, in the three gaps where a region is supported | 4,484 | every separation point has its blank line, no other line has one except next to a region directive |

A second pass changed no file of the three sets. `scripts/format.sh --check src tests`: 0 of 2595 files need formatting.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs`, `InsertBlankLinesAtSeparationPoints`; `tests/Reihitsu.Formatter.Test/Unit/BlankLines/BlankLinePhaseDirectiveGapCostTests.cs` | FC-046, FC-017 | – | PR-introduced | Each blank line is one `SyntaxTriviaList.Insert`, which copies the whole list. The loop is older than the change, but a gap of alternating restoring and switching directives had no separation point on `main` and now has one per pair, so the blank-line phase goes from linear to quadratic there (numbers below). The output is right. The new cost test measures only the shape where nothing is inserted, so it stays green. | Build the new trivia list once, in one forward pass over the missing lines, instead of one insertion each; add the same gap without the comment to the cost test. No special case is needed. |

Measurements for #1: the blank-line phase alone, called by a throwaway program on the Debug builds of both commits after a warm-up, one run per size, on an idle machine. Pairs of `#pragma warning restore` and `#pragma warning disable` between two members:

| Pairs | `main` | head |
|---|---|---|
| 100 / 500 | not run | 5 ms / 81 ms (Release) |
| 2,000 | 27 ms | 789 ms |
| 4,000 | 48 ms | 3,211 ms |
| 8,000 | 93 ms | 13,502 ms |
| 16,000 | 98 ms | 64,587 ms |

The class, at 2,000 and 4,000 repetitions (head on the Release build for this table):

| Member | `main` | head | Verdict |
|---|---|---|---|
| the pairs behind the using block | 26 / 47 ms | 757 / 2,773 ms | fails, new |
| the pairs behind the namespace head | 24 / 51 ms | 627 / 2,697 ms | fails, new |
| the pairs in front of a switch section | 40 / 57 ms | 655 / 2,444 ms | fails, new; a code fix reaches this gap |
| switching directive, whole group | 1,365 / 6,245 ms | 2,739 / 12,354 ms | quadratic before; twice the insertions now |
| restoring directive, comment | 1,410 / 5,284 ms | 968 / 4,172 ms | quadratic before, not worse |
| whole groups; group, restoring directive | 886 / 3,790; 1,438 / 6,066 ms | 808 / 3,677; 1,240 / 5,264 ms | quadratic before, not worse |
| switching directive, comment | 1,449 / 5,478 ms | 1,175 / 5,190 ms | quadratic before, not worse |
| the pairs below one comment; the pairs with the blank lines already there | 12 / 13; 7 / 17 ms | 16 / 19; 12 / 25 ms | holds |

For weighing it: the whole CLI is already quadratic on this gap on `main` because of other phases. `--dry-run`, one run each, `main` against head: 5.8 against 6.2 s at 2,000 pairs, 17.0 against 22.1 s at 4,000, 79.2 against 86.0 s at 8,000. No corpus file is near that size, and the deferred register holds the neighboring shape (`many-separate-comments-in-one-gap-cost.md`). It is a finding because the matrix *Cost on the analyzer path* asks for growth no faster than in the replaced code and never quadratic, and the phase fails both on a shape the change itself starts to edit.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Restoring or switching (`IsRestoringDirective`) | the directive's own keyword, only behind `IsNonConditionalDirective` (active, not conditional, not region) | none; `OrderingMoveSafety` in `Reihitsu.Core` decides whether two directives pair up | the three forms of the spec's list; a `#line` span, `#pragma checksum`, and unknown pragmas are switching | ok |
| A line ends what stands above it (`EndsWhatStandsAbove`) | the line, the one directly below it, and whether a comment stands above | FMT-BLANK-026, *ends* and *Below a comment* | agree | ok |
| Below a comment (`isBelowComment`) | from the last active `#endif`, or the start of the gap, to the line | same | agree; region directives, `#if`, `#else`, and inactive directives change nothing | ok |
| Points behind the using block | lines behind the last active `#endif` | "no `#endif` of the gap below it" | agree, also for an `#endif` whose `#if` stands above the using directive | ok |
| Points behind the head | lines down to the `#if` of the first whole group | "no `#if` of a whole conditional group above it" | agree, also for nested groups and an `#if` that stays open | ok |
| Whether the gap asks for a blank line at all | unchanged callers in `BlankLineMemberSpacingRewriter` and `BlankLineBreakSpacingRewriter` | FMT-BLANK-021 to FMT-BLANK-025 | agree; field groups with a directive never reach the editor | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Where the blank line goes next to a directive in the four gaps | `BlankLineEditor`; called by `BlankLineMemberSpacingRewriter` and `BlankLineBreakSpacingRewriter` | one owner |
| Which directive restores | `BlankLineEditor.IsRestoringDirective`; `OrderingMoveSafety` asks another question | one owner |
| Active, conditional, region, comment | `SyntaxTriviaUtilities`, reused; `IsActiveDirective` only combines two of its checks | one owner |
| The stated rule | FMT-BLANK-026; the other requirements point to it | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SwitchingAndRestoringDirectiveBlankLineTests`, `DirectiveBelowCommentBlankLineTests`, `HeaderGapDirectiveBlankLineTests`, the new tests of `SwitchSectionDirectiveBlankLineTests` | placement by kind, comment, group, and gap | one missing or extra blank line | `AssertRuleResult`: exact text, LF and CRLF, second pass, each phase alone | as strong as the guarantee |
| The changed tests of `MemberGapDirectiveBlankLineTests`, `HeaderElementLineStartTests`, and `DeclarationClosingBraceSemicolonRemovalTests` | the same, on inputs that pinned the output of `main` | the output of `main` | `AssertRuleResult` | as strong as the guarantee |
| The new tests of RH5205 and RH5404 | the fix result carries the blank lines | the result without them | `VerifyCodeFixWithEndOfLine`, LF and CRLF | as strong as the guarantee |
| `BlankLinePhaseDirectiveGapCostTests.ManyDirectivesBelowOneCommentArePlacedAtLinearCost` | reading the gap is linear | a search back per line | ratio of one large to 100 small files, bound 7 | holds for what it names; blind to the insertion cost, #1 |

Visible output (check 10): every changed or new expected value follows answers 1B to 9A, a case the change doc lists under *Cases that follow from these answers*, or an unchanged requirement. No undecided output. No rule page changes.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-010, FC-012, FC-019, FC-020 — reach the change and hold: the three sets above cover both sides of every boundary and a second pass.
- FC-004, FC-005, FC-021 — only line breaks are inserted; the region set was compared line by line apart from blank lines, and the other two in full.
- FC-011 — no loop until stable is added. FC-013, FC-014 — no rule reports these gaps, and P11 allows the formatter to do more.
- FC-015, FC-016, FC-031 — owners and siblings read; the changed summaries and comments describe the new code.
- FC-028 — the entry points and the parts they write back do not change. FC-030, FC-032 — the RH5205 and RH5404 tests pin the results; the validator's full run follows this audit.
- FC-033, FC-034, FC-035 — the issue's input is a test; the expected values come from the spec, and the independent model agrees with them.
- FC-006 to FC-009, FC-018, FC-022 to FC-027, FC-029, FC-036, FC-045 — no token, name, type, or fix is rewritten. FC-044 — nothing computed elsewhere is modelled; inactive directives are recognized from the tree.
- FC-037 — no text-only claim. FC-038 to FC-043 — no shape is declared unsupported (FC-040 is retired).
- Matrices other than *Trivia in a gap* (holds, covered above) and *Cost on the analyzer path* (#1) do not apply.

## Architecture findings
_None._

## Hints
- Not caused by the change: with a comment directly behind the using block and a whole group below it, the blank line above the comment is FMT-BLANK-011's, as on `main`. The using-block rule of FMT-BLANK-026 says everything in front of the group stays with the block and does not name this exception.
- Three kept test names in `MemberGapDirectiveBlankLineTests` still say "DirectiveRun", a term the spec no longer has; their summaries are right.

## Follow-up candidates
_None._ The other phases that are quadratic on such a gap are the deferred entry named under #1; the measurement can be added to it as a sighting (no damage, no corpus hit).
