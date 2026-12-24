Role: skeptic
Commit: cf06ccd (production code equal to `main` 9d4b0ff)
Verdict: output question

The change itself can proceed. One output question is open, the rule page's text, and it blocks no test. The spec diff and the change doc need the corrections under *Internal choices* first. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Premise

Real. `scripts/apply-fix.sh --diagnostics-only RH5308` on `a⏎? (b ? 1 : 2)⏎: 3`, under LF and CRLF, reports nothing on this branch; without the parentheses it reports the inner `?` (`FindFirstMisalignment` descends only into a branch that is itself a `ConditionalExpressionSyntax`). The IDE, `dotnet build`, and `dotnet format` reach it through ordinary source. The formatter spreads the form (FMT-BREAK-018), so this is the rule's own gap (P11), and a behavior change, because RH5308-001 stated the non-report.

No corpus file holds the shape: a throwaway build with the change reports nothing in the 77 files of `src/` and a clone of `thoenissen/Scruffy` that hold a line starting with `? (` or `: (` or ending with `?`. So the change adds no diagnostic to this repository's own code. The shape is rare; the maintainer decided it nonetheless (answers 1A, 2A).

"Throwaway build" below is a clone outside the repository, at 9d4b0ff, in which the rule and its fix take the nested conditional through its parentheses. It is evidence for outputs, not a proposal, and is deleted.

## Mechanism and candidates

_N/A_ (behavior change).

## Breaking inputs

**Failure classes that can reach the change:** FC-003, FC-004, FC-013, FC-015, FC-019, FC-020, FC-021, FC-026, FC-027, FC-031, FC-043, FC-046.

**FC-013 holds.** All shapes of the fixtures below, formatted by `scripts/format.sh`, are stable on a second pass and not reported by the throwaway build: branches in parentheses in an interpolation hole (verbatim and not), in an index, in an expression body, with a comment behind `(`, in front of the inner `?`, in front of `)`, above the outer operators, with a condition over two lines, and both forms nested in each other. The fix converges on all of them under LF and CRLF, and with `--lang-version 10` for a verbatim interpolated string.

**The class "the outer conditional is now part of the fix", which the change doc covers only partly.** A diagnostic on an operator inside the parentheses used to format only the inner conditional; now it formats the outermost one. Members, all run on `main` and on the throwaway build:

| What the outer conditional holds outside the parentheses | `main` | After | In the change doc |
|---|---|---|---|
| a comment behind its `?` or `:` | fixed | no fix | yes, change 6 |
| another shape the formatter refuses, such as `i + // n⏎1` in its condition or `i + /* n */ i` in a branch | fixed | no fix | **no** |
| a line break a join removes, `s⏎.Length` in a branch | kept | joined | **no** (change 5 shows it only with the diagnostic on the outer `?`) |
| a comment line above its `?` | kept | a blank line is written above the comment | **no** |
| a comment the formatter accepts, `N(i, /* n */ i)`, or `#if` inside an argument list | fixed | fixed | holds |

Each "after" is what the same input without parentheses gives on `main` today, so all of them follow the answered pattern of 2A.

Input for the two *no fix* rows (`main`: reported at the inner `?` and fixed; after: reported there, no fix offered):

```csharp
class C
{
    void M(bool a, bool b, int i)
    {
        var x = (i + // n
                 1) > 0
                    ? 1
                    : (b ? 2
                         : 3);
        var y = a
                    ? i + /* n */ i
                    : (b ? 2
                         : 3);
    }
}
```

Input for the join and the blank line:

```csharp
class C
{
    void M(bool a, bool b, string s)
    {
        var x = a
                    ? s
                    .Length
                    : (b ? 1
                         : 2);
        var y = a
                    // n
                    ? 3
                    : (b ? 1
                         : 2);
    }
}
```

`scripts/apply-fix.sh RH5308` on `main` spreads only the parts in parentheses. After:

```csharp
        var x = a
                    ? s.Length
                    : (b
                           ? 1
                           : 2);
        var y = a

                    // n
                    ? 3
                    : (b
                           ? 1
                           : 2);
```

**Candidates for the test implementer.** "None found" means that no existing test pins the value.

| Input | Expected | Existing test |
|---|---|---|
| the spec examples of RH5308-001, -002, -003, -004, -005, and -008 | as the spec shows | see the tests to update below |
| the two fixtures above | as above | none found |
| the outer `:` misplaced: `a⏎? (b ? 1 : 2) : 3` | one diagnostic, on the outer `:` although the inner `?` stands first in the text; one fix spreads both | none found |
| in the condition: `((a ? b : c))⏎? ((b ? 1 : 2))⏎: 3` | reported at the `?` of the branch only | none found with parentheses in both places |
| pieces: `checked(b ? 1 : 2)`, `(b ? s : null)!`, `ref (b ? ref x : ref y)` as a branch | not reported; the formatter keeps them too | none found; one of them is enough |
| both forms nested: `? b ? (c ? 1 : 2) : 3⏎: (b ? c ? 1 : 2 : 3)` | columns as RH5308-002; converges | none found |
| a reported piece inside the parentheses: `a ?⏎1 :⏎(b ? N(c ?⏎2 : 3) : 4)` | two diagnostics, the outer `?` and the `?` behind `c`; Fix All corrects both | none found |
| trivia in the gaps of the parentheses: `( // n⏎b ? 1 : 2)`, `(/* m */ b ? 2 : 3)`, `(b // n⏎? 1 : 2)`, `(b ? 1 : 2 /* n */)` | fixed, comment kept in place | none found for the fix of the outer conditional |
| `/* m */` between the outer `:` and `(`; `#if` behind the inner `?` | reported, no fix | none found; FMT-UNSUP-008 itself is pinned in `UnsupportedConditionalOperatorCommentTests` |
| `#pragma` above the outer `:` | fixed, the directive kept in column 0 | none found |
| parents: tuple, `for` header, index, argument, lambda body, array initializer, expression body, interpolation hole | reported and fixed | the first six in `…JoinedConstructTests`, with the old outcome |
| Fix All with several wrapped conditionals in one document | one application corrects all | `FixAllLeavesTheBranchesInParenthesesReported`, with the old outcome |
| cost: conditionals nested in parentheses, 100 levels and the deep end | linear | `ConditionalsNestedInParenthesesAreCheckedInLinearTime`; its summary ("each of which is checked on its own") becomes stale (FC-031) |
| cost: one branch in many pairs of parentheses | linear | none found |

**Existing tests that lock the old outcome in.** 31 of 195 `~RH5308` tests fail against the throwaway build. Besides the tests tagged RH5308-007, which the spec author names, these are not named in `02-spec-author.md`: `VerifyOperatorThatDoesNotStartItsLineIsReported` (its line `t`), `VerifyFixKeepsAParenthesizedConditionalInTheBranchOfAReportedConditional`, `FixKeepsAConditionalInParenthesesAndTheCodeOfABranch`, and `FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInParenthesesInABranch`. Their names and summaries state the replaced behavior. The run printed most tests by their row name only, so this list is by reading and may miss one.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH5308 | must change |
| Code fix RH5308, Fix All included | must change; `IsParenthesizedBranchInJoinedConstruct` and its use lose their purpose |
| Formatter | must stay; it already gives the layout (FMT-BREAK-018, FMT-INDENT-020) |
| `Reihitsu.Core` | only if the nested-conditional decision gets one owner (*Architecture findings*) |
| Rule page RH5308 | open, see *Output questions* |
| `documentation/cognitive-complexity.md` | must stay; its examples explain a score, and `Name` there violates RH5308 today as well |
| Resources, package README, `general-notes.md` | not involved |
| Tests | must change, as listed |
| CLI | not involved |

## Refuse option

Leaving the form unreported (issue option B) costs nothing, and the class is rare, but the maintainer rejected it. The requested change is small: a loop through parentheses in the analyzer's descent and in its outermost check, the same two in the fix, and one guard deleted — a few tens of changed lines, no new mechanism. A narrower change, reporting without a fix, saves nothing: the existing fix target only has to climb further.

Declaring a shape unsupported is no option here: the change adds no special case to the formatter or the fix, and refusing a nested conditional in parentheses would refuse ordinary code.

`rg` over `src/Reihitsu.Core` finds no helper that takes parentheses away from an expression or finds a nested conditional.

## Output questions

**1 · RH5308 · Conditional expressions should be formatted correctly — the last sentence of *Description* on the rule page**

This replaces the spec author's question 1. Its option A says that a one-line conditional in a branch is checked, and then that a conditional "that fits on a single line as a whole is never reported"; a reader whose `(b ? 1 : 2)` is reported can read the second sentence as the opposite, because `b ? 1 : 2` does fit on one line as a whole. It also does not say that the outer conditional has to span several lines.

Input: `documentation/rules/RH5308.md`.

```csharp
var x = a
            ? (b ? 1 : 2)
            : 3;
var y = a ? (b ? 1 : 2) : 3;
```

`x` is reported and `y` is not, whatever the text says.

Before (`main`):

```text
A conditional that fits on a single line is never reported.
```

After, A (recommended):

```text
A conditional that fits on a single line is not reported, unless it is a branch of a conditional that spans multiple lines, with or without parentheses around it.
```

After, B (as drafted):

```text
A conditional that is itself a branch, with or without parentheses around it, is checked in the same way, even when it fits on a single line. A conditional that fits on a single line as a whole is never reported.
```

After, C: the page stays as it is.

Why A: one sentence gives the rule and its one exception, and no reader of a reported `(b ? 1 : 2)` finds a sentence that denies the report. Under C the page is wrong for `x`, as it already is on `main` for the form without parentheses.

No test depends on the answer.

## Internal choices

1. **Change 6 and RH5308-005 state a boundary by one of its members.** The change doc says that a comment behind an operator *of the conditional around it* withholds the fix. The cause is wider: the fix asks the formatter about the outermost conditional (SHARED-FIX-010), so every shape the formatter refuses anywhere in it withholds the fix, a comment behind a binary operator (FMT-UNSUP-011) included. Recommendation: state the cause in the change doc's *What* (fourth bullet) and in change 6, with one of the inputs above, and name SHARED-FIX-010 as the reason. RH5308-005 may stay about `?` and `:`; SHARED-FIX-010 already gives the rest. Consequence of leaving it: a visible change that is in no list. Its output follows answer 2A, because the form without parentheses gets no fix for these inputs on `main` (run: `a⏎? i + /* n */ i⏎: b ? 2⏎: 3`), so row 2 of *Decisions taken* only has to be widened to the class.
2. **Changes 2 and 5 do not show that the fix of an inner operator now lays out the outer conditional.** Recommendation: add the join and the blank line of *Breaking inputs* to change 5, whose cause is the same: every line break and gap the fix lays out in the outermost conditional, whichever operator is reported. The output follows answer 2A (without parentheses, `main` gives the same join and the same blank line). Both belong in the lead's *Decisions taken* and in the PR.
3. **"Nested" is stated by its cause.** RH5308-001 decides it by taking the parenthesized expressions away; its list of pieces (operand, argument, cast, lambda) only illustrates that. `checked(…)`, `(…)!`, and `ref (…)` fall on the same side in the rule and in the formatter (run). No change needed.
4. The spec's order of the search (`?`, `:`, true branch, false branch) can put the diagnostic behind an earlier misplaced operator in the text. It is the order the form without parentheses has today, so it stays; one test pins it.
5. The deferred entry `squad/deferred/rh5308-fix-spreads-conditional-around-nested-one-in-kept-part.md` stays: its nested conditional stands in an argument, which remains a kept part.

## Issue goals

- "Report `v` at the inner `?`, and let the code fix spread it": kept (1A, 2A).
- "The existing RH5308 fix, extended to the parenthesized form": kept; by 2A it goes further than the issue, since one diagnostic and one fix cover the whole conditional.
- The second comment (the example `t` of RH5308-001 changes too): correct, and done in the draft.
- None to drop.

## Architecture findings

**What a nested conditional is would be decided in three components.** `TernaryLineBreakRewriter.GetNestedConditional` (formatter) takes the parentheses away from a branch and decides whether it is a conditional. The change makes the analyzer (down into the branches, and up to the outermost conditional) and the code fix (up to its target, and down for its parts) decide the same, so the decision would stand in up to five places, in private copies; the spec already gives it one owner, FMT-BREAK-018, to which RH5308-001 refers (FC-015). No input shows a disagreement today; the previous state, in which the formatter took the parentheses away and the rule did not, is the drift this issue reports. The class is not rare-only code, and all three components can use `Reihitsu.Core`. The decision whether to share it there in this run is the lead's; the cost is one small helper with a downward and an upward query, well below 100 lines, although it may be a new type in `Reihitsu.Core`. If it touches the formatter's rewriter, the formatter's output must not change.

## Follow-up candidates

_None._
