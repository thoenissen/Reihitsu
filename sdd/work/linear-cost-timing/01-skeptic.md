Role: skeptic
Commit: 5ba00fb
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The second issue comment's proposal to cover the whole `AssertCostGrowsLinearly` helper is agent text (footer), so I treated it as a proposal and checked it like the issue's goals.

## Premise

The issue is real: it is a spurious failure under machine load. It is not a super-linear cost of the size the issue's numbers suggest. The case is reached by the default run of `scripts/test.sh`, which the validator runs. `sdd/policy.md`, *Supported inputs*, is about product inputs and does not apply to a test flake.

Evidence:

- **The work is the same under load and on a quiet machine.** The allocation ratio is exact and does not depend on load. For the failing case it is 9.4 in the issue's failing run, in my quiet run, and in my loaded runs. Only the time ratios move.
- **Quiet run.** I ran this on the sandbox: 4 cores, load average 0.16.
  - Command: `scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests" --logger "console;verbosity=detailed"`. All 17 tests passed.
  - Failing case, CRLF arm: `allocated 3.9 MB and 36.6 MB (ratio 9.4), processor time 11.5 ms and 159.5 ms (ratio 13.9), wall-clock time 10.1 ms and 107.4 ms (ratio 10.6)`. The issue reports a processor ratio of 29.9 and a wall-clock ratio of 17.0.
- **Every recorded failure happened under concurrent load and passed on re-run.** The squad notes in `squad/notes/` record six spurious failures:
  - `2026-12-09-rh7103-instance-operators.md`: 17.2.
  - `2026-12-10-unused-codefix-resources.md`: 17.0.
  - `2026-12-10-rh3201-safe-fix-inputs.md`: 16.9, while the issue manager ran at the same time.
  - `2026-12-11-rh5113-fix-guards.md`: 16.6 and 18.1, two cases, with a `VBCSCompiler` at about 170% of 4 cores.
  - `2026-12-11-node-in-document-writeback.md`: one failure while the issue manager ran in parallel.
  - In every case the smaller of the two ratios was between 16.6 and 18.1, against a bound of 16.
- **Synthetic CPU load did not reproduce a failure.** I ran the 12 linear-growth tests (filter `Name~Linearly`, `--no-build`) next to 2, 4, and 6 busy shell loops on the 4 cores. All passed.
  - Single measures did go over 16. With 6 loops:
    - `a chain of parenthesized conditionals, CRLF`: wall-clock ratio 23.3, processor ratio 13.7.
    - `a chain of conditionals in a field initializer, LF`: wall-clock ratio 20.4.
    - `... one branch per line, LF`: processor ratio 20.6, wall-clock ratio 14.3.
  - The largest smaller-of-the-two ratio was 14.3.
  - So pure CPU load raises each measure by up to about 2x, but the test still passes. Busy loops do not reproduce the recorded load, which came from a memory-heavy compiler server or another agent. The test implementer cannot reproduce the flake on demand with busy loops.

There is a real but mild super-linear cost at the test's sizes, and it is limited to the conditional-chain cases. It does not reach the issue's 27–30.

- In the conditional-chain cases, nesting depth grows with the input length. Their allocation ratio is 9.3–9.4 in every run, against 7.8–8.0 for the list and member cases. This is exact, so the formatter's work on nested conditionals grows about 17% faster than the length, while lists grow linearly.
- Quiet min(processor, wall) ratios:
  - conditional-chain cases: 10.6–13.2;
  - list and member cases: 7.3–9.6.
- This is far from a quadratic cost, which would give about 64. It explains why only conditional-chain cases have failed: their headroom below the bound is 1.2–1.5x, while the list cases have about 2x.

## Mechanism and candidates

Mechanism: a time-ratio assertion fails spuriously when the load-induced growth of the smaller of its two time ratios is bigger than the gap between the case's quiet ratio and its bound.

The candidates are every timing assertion of the two helpers in `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`, under LF and CRLF. The quiet run above gives:

**`AssertCostGrowsLinearly` (bound `MaximumCostRatio` = 16), min(processor, wall) ratio for LF / CRLF:**

| Case | LF | CRLF | Allocation |
|---|---|---|---|
| `ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` | 10.9 | 10.6 | 9.4 |
| `ConditionalChainInFalseBranchOnOneLineGrowsLinearly` | 11.3 | 12.5 | 9.3 |
| `ConditionalChainInTrueBranchGrowsLinearly` | 5.0 | 11.2 | 9.3 |
| `ConditionalChainInFieldInitializerGrowsLinearly` | 12.2 | 11.1 | 9.3 |
| `ParenthesizedConditionalChainGrowsLinearly` | 13.2 | 12.7 | 9.3 |
| `ArrayInitializerOnOneLineGrowsLinearly` | 8.1 | 7.5 | 7.8 |
| `ArrayInitializerWithSeveralElementsPerLineGrowsLinearly` | 7.6 | 7.4 | 7.8 |
| `CollectionExpressionGrowsLinearly` | 7.3 | 7.6 | 7.8 |
| `ArgumentListGrowsLinearly` | 7.1 | 8.0 | 7.9 |
| `EnumMembersGrowLinearly` | 7.6 | 7.3 | 7.9 |
| `ClassMembersGrowLinearly` | 9.3 | 8.7 | 8.0 |
| `BlockStatementsGrowLinearly` | 8.1 | 7.8 | 7.9 |

**`AssertCostComparableToControl` (bound `MaximumControlCostRatio` = 4):**

| Case | LF | CRLF | Allocation |
|---|---|---|---|
| `ArgumentListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter` | 1.4 | 2.3 | 2.4 |
| `TypeParameterListWithSplitAttributeArgumentChainsCostsAboutAsMuchAsWithJoinedChains` | 1.1 | 1.1 | 1.1 |
| `IndexListWithSplitChainElementsCostsAboutAsMuchAsWithJoinedChains` | 1.1 | 1.1 | 1.1 |
| `NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` | 1.9 | 1.8 | 1.9 |
| `IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter` | 3.2 | 3.1 | 3.3 |

`IndexListsNested…` has the same small headroom as the conditional chains: 4 / 3.2 = 1.25x. No failure of it is recorded.

## Breaking inputs

Failure classes that reach the change:

- **FC-016.** The comment's second failing case shows that fixing only the reported case leaves its siblings exposed. The member set is the two tables above. Members recorded failing: `ConditionalChainInFalseBranchOneBranchPerLine…` (CRLF) and `ConditionalChainInFalseBranchOnOneLine…`. Members within 1.5x of their bound: the other three conditional-chain cases and `IndexListsNested…`. The list and member cases have about 2x headroom, and no failure is recorded for them.
- **FC-046, its sizing sentence.** "A time-bounded test is sized so the regression it guards exceeds the bound by a wide margin, also on a loaded or instrumented machine". The reverse must hold too: a linear cost must stay below the bound by a margin that covers the observed load inflation. Recorded loaded min ratios reach 18.1. Single loaded measures reach 29.9 (processor, in the issue) and 23.3 (wall, in my 6-loop run).
- **FC-017.** The allocation assertion alone is weaker than the time guard. It cannot see a super-linear cost that allocates nothing, such as a repeated walk over syntax nodes that already exist. The issue's "Done when" requires the cost guard to stay in place.
- **FC-031.** The class summary says "a loaded machine slows both sizes alike and does not move the ratio far". The `AssertCostGrowsLinearly` summary makes the same claim. The evidence above contradicts it, so any change of the measurement or the bound has to bring these comments and the constant summaries in line.

No matrix of *Matrices for every change* applies. The run changes no rule, no code fix, no helper on the analyzer path, and no formatter phase. *Cost on the analyzer path* requires a production change.

Candidate inputs the test implementer must cover:

1. **Every arm in the two tables above, under LF and CRLF.** They must pass on a quiet machine and under load. Pinned by the existing tests themselves. The flake cannot be reproduced with busy loops, as shown above.
2. **A quadratic cost (ratio about 64) must still fail** in both helpers, by a wide margin, also under load. No test pins that the guard fails (none found). Today's margin is 64 / 16 = 4x.
3. **A super-linear time cost without super-linear allocation must still fail.** This holds only as long as a time assertion stays. None found.
4. **A super-linear allocation must still fail.** Pinned by the allocation assertions, which give the same value in every run.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Formatter` production code | must stay. The flake is load, and the mild conditional-chain cost is a follow-up candidate, not this run |
| `LongExpressionCostTests` (both helpers, constants, doc comments) | must change |
| Analyzer cost tests (6 classes, see follow-ups) | not involved in this run |
| `LongListPrecheckCostTests` (absolute 3 s budget) | not involved. No recorded failure, and it is a different design (absolute budget) |
| Specs under `sdd/specs/` | not involved. No spec states a cost requirement (`rg` for "quadratic", "in proportion to the length" over `sdd/specs`: no hit) |
| Analyzer, code fixes, Fix All, `Reihitsu.Core`, rule docs, CLI | not involved |

## Refuse option

**Refuse: no change.** The cost is recurring false failures: six recorded in three days in `squad/notes/`. Each one costs a full default re-run, which the notes put at 12–16 minutes. Each one also hid the projects after `Reihitsu.Formatter.Test`, because the default run stops at the first failing project ("stopped before five test projects"). The requested change touches only test code and adds no production line, so refusing costs more than changing. The input class is not rare: any concurrent agent or a lingering compiler server triggers it. Declaring a shape unsupported does not apply, since there is no formatter or code-fix shape.

**Simpler options:**

- **Process only.** Run the validator alone, or shut down build servers first; the notes propose both. This removes the recorded load sources in the squad sandbox. It does not cover CI, developer machines, or other concurrent work, and the small headroom of the conditional-chain cases stays.
- **Narrower.** Change only the five conditional-chain cases and `IndexListsNested…`, the members with 1.25–1.5x headroom. This risks FC-016 drift inside the file, because both helpers share one measurement design.

## Output questions

_None._ The run changes only tests, and no visible output is involved.

## Internal choices

1. **Scope inside the file.** Options: `AssertCostGrowsLinearly` only (the comment's proposal), or both helpers. `AssertCostComparableToControl` uses the same rounds and smaller-of-two-ratios design, and one of its cases has 1.25x headroom. Recommendation: both helpers.
2. **Keep a time-based guard, or rely on allocation alone.**
   - Dropping the time assertion removes the flake for certain. It also stops catching a super-linear cost that does not allocate (FC-017), which weakens the "cost guard stays in place" item of the issue.
   - Keeping it means the margin must cover the observed inflation. Recorded loaded min ratios reach 18.1, and a quadratic cost must still fail by a wide margin (64 against the bound).
   - Recommendation: keep a time-based guard, because the time assertion catches a class the allocation assertion cannot.
3. **Whether the conditional-chain super-linearity is the issue's "real super-linear cost".** Recommendation: no, at the issue's sizes. The ratios are 10.6–13.2 for time and 9.3–9.4 for allocation, against about 64 for quadratic. The lane stays tests. The deeper behavior is a follow-up candidate (below).

## Issue goals

- **Issue's example remedy "more rounds".** I would not carry this over as stated. The cheapest sample of up to 9 rounds already counts, and rounds stop early only when the case is within the bound. Under load that lasts the whole test, which is what the notes record, extra rounds sample the same load. No visible output.
- **Issue's example remedy "dropping the time assertion … in favor of the allocation assertion".** This conflicts with the issue's own "Done when: the cost guard for this case stays in place", unless the lead accepts the weaker guard on purpose (Internal choice 2). No visible output.
- **"Done when: the test no longer fails from timing noise under load".** Keep the goal, but it cannot be proven by reproduction: busy loops do not trip the assertion. Checkable evidence instead:
  - the margin of the new acceptance over the recorded loaded values (min ratio up to 18.1);
  - a quadratic cost still failing by a wide margin.
  No visible output.
- **"…or the super-linear processor-time cost is shown to be real and tracked as a formatter issue".** At the issue's sizes this does not hold, so this branch of the goal falls away. The milder depth-related cost I found is a follow-up candidate. No visible output.
- **Comment's "cover the whole `AssertCostGrowsLinearly` helper".** Keep, and widen to `AssertCostComparableToControl`. No visible output.

## Architecture findings

**The decision:** how a cost ratio is sampled (rounds, repetitions, cheapest sample) and judged (the smaller of the processor-time and wall-clock ratios against a bound).

**In the run's file.** `AssertCostGrowsLinearly` and `AssertCostComparableToControl` in `LongExpressionCostTests.cs` each make this decision with their own copy of the loop, at lines 519–540 and 582–603. A change to the measurement or acceptance in one copy leaves the other with the old hazard (FC-016).

**Outside the run.** The same decision is copied again into six analyzer test classes, and the copies have already drifted:

- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`: bound 20, 7 rounds.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxCodeFixCostTests.cs`: bound 20, 7 rounds.
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests.cs`: bound 20, 7 rounds.
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests.cs`: bound 20, 7 rounds.
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests.cs`: bound 20, 7 rounds.
- `tests/Reihitsu.Analyzer.Test/Base/TargetAttributePlacementCodeFixProviderBaseCostTests.cs`: bound 16, 9 rounds.

No failure of these is recorded, and I did not measure them. This part is a follow-up candidate with its structural cause, not a finding of the run.

## Follow-up candidates

1. **Whole-document formatting of a deeply nested conditional chain grows faster than its depth. Lists grow linearly.**
   - Measured with `scripts/format.sh --check --max-parallelism 1 <dir>`, timed with `date`, three runs each. The times include about 2.3–2.5 s of CLI start-up; an empty-class fixture took 2.3–2.5 s.

     | Fixture directory | Total time |
     |---|---|
     | two files of depth 3200 | 5.9 / 6.7 / 6.1 s |
     | one file of depth 6400 | 9.8 / 9.3 / 9.7 s |
     | four files of depth 800 | 4.1 / 4.2 / 4.0 s |
     | one file of depth 3200 | 4.6 / 4.7 / 4.7 s |
     | eight files of depth 100 | 2.9 / 2.7 / 2.6 s |
     | one file of depth 800 | 3.0 / 2.8 / 2.9 s |
     | control: two lists of 25600 elements (16 per line) | 5.6 / 5.3 / 5.0 s |
     | control: one list of 51200 elements | 5.6 / 5.1 / 5.1 s |

   - The list file is about 400 KB; the depth-6400 file is about 215 KB.
   - The CLI time includes parsing, and I did not establish whether the parse or the formatter carries the extra cost. The test's own allocation ratio (9.3–9.4 against 7.8–8.0 for lists) excludes parsing, which shows that the formatter's share grows faster than the length.
   - Depth-N fixture, the test's `CreateFalseBranchChainOnePerLine` written out, generated with Python:

     ```python
     branches = "".join(f"\n               : k == {i} ? {i}" for i in range(1, depth))
     expr = f"k == 0 ? 0{branches}\n               : -1"
     text = f"namespace N;\n\ninternal class C\n{{\n    internal int M(int k)\n    {{\n        return {expr};\n    }}\n}}\n"
     ```

   - A chain thousands of conditionals deep is a shape people seldom write, so this is low severity. No spec states a cost requirement.
2. **Six analyzer cost-test classes each carry a private copy of the cost-ratio measurement**, with drifted bounds and round counts (see *Architecture findings*). This is a candidate for one shared test helper, or for aligning them with whatever this run decides. None of them has a recorded failure.
3. **The default run of `scripts/test.sh` stops at the first failing project** (`set -e`). Per the notes, one timing flake hid five projects twice. The issue manager should check for an existing issue. This may be intended behavior of the script, which `scripts/README.md` does not state.
