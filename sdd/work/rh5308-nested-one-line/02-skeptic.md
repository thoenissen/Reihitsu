Role: skeptic
Commit: baf769dc584dc1dc7b91069b46ce26d9a34d77dd
Verdict: output question (one; recommendation A keeps today's output), and proceed with one wording correction to the new RH5308-001 text

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs were thoenissen/Reihitsu#2129 (`agent-filed`), `00-lead.md`, `01-spec-author.md`, and `git diff 47eb0e4 HEAD -- sdd/specs` (spec unchanged between 050683e and baf769d).

## Premise

Real and reachable: the analyzer runs on any user source, so the case reaches users through the IDE and build diagnostics. Whole-document formatting (`reihitsu-format`) reaches the same input and spreads it out (FMT-BREAK-018).

The code decides the case in `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.OnConditionalExpression` (src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs):

- Lines 130–133 skip a conditional whose `Parent` is a `ConditionalExpressionSyntax`. This is the code's meaning of "outermost": the conditional itself is a branch, with no parentheses, argument, or lambda between it and the outer conditional.
- Lines 136–139 skip an outermost conditional whose `Span` is on one line (`SyntaxNodeUtilities.IsSingleLine`).
- `FindFirstMisalignment` recurses only into `WhenTrue`/`WhenFalse` nodes that are themselves `ConditionalExpressionSyntax`.

So an outermost one-line conditional is never reported, whatever its branches hold.

Observed with `scripts/apply-fix.sh RH5308 /tmp/rh5308sk` (fixtures quoted under *Breaking inputs*). 10 fixtures × LF/CRLF gave 4 fixed and 16 no-diagnostic, with no other outcome. `scripts/compile-fixture.sh /tmp/rh5308sk`: 10 compiled, 0 with errors.

The issue's premise holds. Its proposed sentence ("a conditional on one line is not reported, whether or not it contains a nested conditional") is too wide, as the spec author found: `u` below is on one line inside a wrapped conditional and is reported. The spec author's "outermost" qualifier is the correct scope.

The history matters for the output question below:
- The RH5308-001 text imported in 786e398 deliberately limited the "MUST NOT be reported" sentence to "a conditional expression on one line that contains no nested conditional expression".
- FMT-BREAK-018's `Why:` at the same import said "RH5308 reports the same shapes", which included one-line nested conditionals. That was false against the code.
- #2126 (47eb0e4) changed that `Why:` to "RH5308 … does not report a conditional expression written on one line, also when one of its branches is a nested conditional … (P11)". Its run note records this as a lead decision ("narrowing the FMT-BREAK-018 `Why:`"), not as a maintainer answer.
- The only issue comment is agent text (a triage note).

No maintainer answer and no unchanged requirement has decided whether RH5308 reports this shape.

## Mechanism and candidates

_N/A._ This is not a bug. The run writes down existing behavior.

## Breaking inputs

Failure classes that reach the decision: FC-002 (the qualifier "outermost" / "nested in a branch" must match the predicate `Parent is ConditionalExpressionSyntax`) and FC-027 (one nesting level only; another enclosing scope inside a branch). The matrix *Parents of the handled node* applies on its Nesting and Form axes. The Parent axis does not reach the decision: the analyzer looks only at whether the parent is a conditional, and the existing tests already cover statement, argument, and attribute parents for RH5308-004.

**One wording defect in the spec diff (FC-002).** The new fourth sentence of RH5308-001 reads: "A conditional expression on one line that is nested in a branch of a conditional expression that spans several lines is not outermost and is checked with it". That is false for a one-line conditional that sits *inside* a branch without *being* the branch. The code treats such a conditional as outermost (its parent is a parenthesized expression, an argument, or a lambda) and does not report it. RH5308-003 defines "outermost" the same way ("one that is not itself a branch of a conditional expression"). Existing tests already pin this:

- `VerifyFixAllCorrectsAReportedConditionalInsideABranchOfAReportedConditionalInOneApplication` (line 979): a conditional in an argument inside a branch gets its own diagnostic.
- `NoFixIsOfferedWhenTheConditionalHoldsAConditionalWithACommentBehindItsOperatorInABranch` (line 953): a parenthesized one-line conditional in the `true` branch of a wrapped conditional carries no diagnostic.

Class matrix for the nested one-line conditional. Every member has the outer conditional's operators correctly placed. Each fixture is a method `int M(bool a, bool b)` (with `bool c` where used) whose body is `var t = <expr>; return t;`:

| Outer form | How the inner conditional sits | Fixture expression | Observed | Spec diff says |
|---|---|---|---|---|
| one line | is the `false` branch | `a ? 1 : b ? 2 : 3` (`w.cs`) | no-diagnostic | not reported (holds) |
| one line | is the `true` branch | `a ? b ? 1 : 2 : 3` (`v.cs`) | no-diagnostic | not reported (holds) |
| one line | is both branches | `a ? b ? 1 : 2 : c ? 3 : 4` (`both.cs`) | no-diagnostic | not reported (holds) |
| one line | two levels deep | `a ? 1 : b ? 2 : c ? 3 : 4` (`deep.cs`) | no-diagnostic | not reported (holds) |
| one line | parenthesized in a branch | `a ? 1 : (b ? 2 : 3)` (`paren1.cs`) | no-diagnostic | not reported (holds) |
| several lines | is the `false` branch | `u.cs`, below | fixed (reported) | reported (holds) |
| several lines | is the `true` branch | `utrue.cs`, below | fixed (reported) | reported (holds) |
| several lines | parenthesized in a branch | `parenwrapped.cs`, below | no-diagnostic | sentence 4: "not outermost, checked with it" (**contradicts**) |
| several lines | in an argument in a branch | `argwrapped.cs`, below | no-diagnostic | sentence 4 (**contradicts**) |
| several lines | lambda body in a branch | `lambdawrapped.cs`, below | no-diagnostic | sentence 4 (**contradicts**) |

All three contradicting members fail on one cause: sentence 4 says "nested in a branch" where the code, RH5308-003, and the second sentence of the `u` explanation ("it is a branch of a conditional") mean "is itself a branch". The pre-existing second sentence of RH5308-001 ("A conditional expression nested in the `true` or the `false` branch of such a conditional MUST be checked in the same way") and RH5308-002's "a conditional nested in the `true` or the `false` branch" carry the same ambiguity. Sentence 4 is new, though, and states the wrong reading outright ("is not outermost"). See *Internal choices*.

Fixtures for the multi-line rows (each inside `class C { int M(bool a, bool b) { … return u; } }`, the method body indented 8 spaces; `argwrapped` adds `int N(int v) { return v; }`; `lambdawrapped` uses `using System;`, returns `Func<int>`, and declares `Func<int> u = a` with the operators at 26 spaces):

```csharp
        var u = a
                    ? 1
                    : b ? 2 : 3;          // u.cs
        var u = a
                    ? b ? 1 : 2
                    : 3;                  // utrue.cs
        var u = a
                    ? 1
                    : (b ? 2 : 3);        // parenwrapped.cs
        var u = a
                    ? 1
                    : N(b ? 2 : 3);       // argwrapped.cs
        Func<int> u = a
                          ? () => 1
                          : () => b ? 2 : 3;   // lambdawrapped.cs
```

`utrue.cs` was fixed to `? b` / `? 1` / `: 2` one level deeper (diff observed). By the code (`FindFirstMisalignment`), the diagnostic of `u` and `utrue` is on the nested `?`; `apply-fix.sh` prints no locations, so the test confirms this.

Formatter side (SHARED-DIAG-010 / FC-013): I copied the fixtures to `/tmp/rh5308skf` and ran `scripts/format.sh` twice. The first pass formatted 10 of 10 files, the second 0 of 10. `apply-fix.sh RH5308` on the output gave 20 no-diagnostic. The formatter spreads `w`, `v`, `both`, `deep`, `u`, and `utrue`. It keeps the parenthesized, argument, and lambda-body one-line conditionals on one line, so no formatter output is flagged. Example output for `w`:

```csharp
        var w = a
                    ? 1
                    : b
                        ? 2
                        : 3;
```

Candidate inputs for the test implementer, with existing coverage (`coverage-first.md`):

- The RH5308-001 spec example as changed (`x`, `y`, `z`, `w`, `v`, `u`, signature `int M(bool a, bool b)`). `VerifyOperatorThatDoesNotStartItsLineIsReported` (tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs, line 298, tagged RH5308-001/-003) is the old example verbatim. The run changes that example, so updating this test to the new example pins `w`, `v`, and `u` and carries the tag the issue's "Done when" asks for. A separate test is then not needed for them.
- `w` alone, no diagnostic: none found (only via the updated example).
- `utrue` (nested one-line in the `true` branch of a wrapped conditional, reported on the nested `?`): none found.
- `parenwrapped` without a comment, no diagnostic: none found. Line 953 pins a cousin that has a `/* c */` inside, for RH5308-005.
- `argwrapped` (one-line), no diagnostic: none found. Line 979 pins the multi-line form, which is reported on its own.
- `both`, `deep`, `paren1`, `lambdawrapped`: none found. They are optional: each repeats a decided member (outermost one-line, or a conditional inside a branch that is not a branch).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH5308…Analyzer` | must stay (already does what the corrected spec states) |
| Code fix `RH5308…CodeFixProvider` | not involved (no one-line outermost conditional is reported, so no fix is offered for it) |
| Fix All | not involved |
| Formatter (FMT-BREAK-018 phase) | not involved; its `Why:` restates RH5308's behavior (see *Internal choices*) |
| `Reihitsu.Core` (`SyntaxNodeUtilities.IsSingleLine`) | must stay |
| Rule page `documentation/rules/RH5308.md` | must stay; "A conditional that fits on a single line is never reported" already states option A |
| Spec `sdd/specs/analyzer/RH5308.md` | must change (the run's diff, with the sentence-4 wording correction) |
| Tests | must change: update the RH5308-001 example test; add only the cells above that no test pins |

## Refuse option

Refusing means leaving RH5308-001 as it was. The nested one-line case then stays undecided in the rule's spec, and the issue is closed with `Refs`. That costs nothing in code, but it leaves FMT-BREAK-018's `Why:` stating RH5308 behavior that no RH5308 requirement backs. The requested change costs no production lines either: one spec sentence, an example, and a test update. The input class (`a ? 1 : b ? 2 : 3`) is common code, not rare.

Declaring a shape unsupported is not an option: the case is analyzer-only, and no formatter or code-fix special case would be deleted. No simpler option exists beyond the wording correction.

## Output questions

**1 · RH5308 · Conditional expressions should be formatted correctly — a conditional on one line with a nested conditional**

Input:
```csharp
var w = a ? 1 : b ? 2 : 3;
var v = a ? b ? 1 : 2 : 3;
```

Before (`main`): not reported. (`reihitsu-format` spreads both out one branch per line.)

After, A (recommended): not reported, as today.

After, B: reported, and the code fix lays it out as the formatter does:
```csharp
var w = a
            ? 1
            : b
                ? 2
                : 3;
```

The neighbouring shapes on each side, the same under A and B: `var z = a ? 1 : 2;` is not reported. A one-line nested conditional that is a branch of a conditional already spread over several lines is reported:
```csharp
var u = a
            ? 1
            : b {|RH5308:?|} 2 : 3;
```

Why A: the rule page already promises that a conditional on one line is never reported, chained `a ? 1 : b ? 2 : 3` is common code, and the formatter already spreads it for anyone who runs it.

Why this is asked: the rule's spec never decided the shape. Its original text explicitly left the nested case out of "not reported", and the formatter spec originally claimed RH5308 reports it. The current FMT-BREAK-018 `Why:` saying it does not was an internal decision of #2126, not a maintainer answer. P11 classifies a form of the rule's own construct that the formatter rewrites but the rule skips as the rule's gap, that is, a behavior change of the rule (B). It does not classify it as intended silence. A shows that the run's sentence is correct. B would make this run state today's behavior with a follow-up behavior change of RH5308 carrying B (change doc, new diagnostics), or let the spec author drop the "MUST NOT" for nested one-line conditionals.

## Internal choices

1. **Correct sentence 4 of RH5308-001 (recommended, no visible change).** Replace "that is nested in a branch of a conditional expression that spans several lines" with "that is itself the `true` or the `false` branch of a conditional expression that spans several lines". Optionally tighten the second sentence ("A conditional expression that is the `true` or the `false` branch of such a conditional MUST be checked in the same way") so that the run's new sentence does not rest on the ambiguous one. RH5308-002's "nested in the `true` or the `false` branch" has the same ambiguity; tightening it there too is cheap. Consequence: the spec then decides `parenwrapped`, `argwrapped`, and `lambdawrapped` as "not reported" through the outermost-one-line sentence, matching code and RH5308-003. The spec author's handover called the parenthesized case "left unspecified", but under the corrected wording it is specified. Alternative: keep the wording; the spec then contradicts two existing tests and the code.
2. **The RH5308-001 `Why:` cites P11 as the reason the rule may stay silent** ("is more than the rule asks for (P11)"). P11 makes the formatter's rewrite intended. It classifies the rule's silence on its own construct as the rule's gap, not as intended. Under answer A, the reason for the silence is the rule's own concern ("not partly wrapped", already the first new sentence). I recommend keeping the P11 link only for the formatter's side. Wording only.
3. **FMT-BREAK-018's `Why:` restates RH5308's reporting behavior** ("RH5308 reports … it does not report … also when one of its branches is a nested conditional or is laid out over several lines by this phase"). This restatement already drifted once (786e398 vs. the code). Once RH5308-001 owns the statement, the `Why:` could reference RH5308-001 instead of restating it. This is a small adjacent spec edit, with no visible change; the lead decides scope.
4. Updating `VerifyOperatorThatDoesNotStartItsLineIsReported` to the new example, rather than adding a new test for `w`: recommended (`coverage-first.md`).

## Issue goals

- "RH5308-001 states that a conditional on one line is not reported, whether or not it contains a nested conditional": change it to "an outermost conditional on one line". Taken literally, the goal contradicts today's output for `u` (reported). The change keeps today's output, so nothing visible changes.
- "Lane: docs": already changed to tests by the lead (decision 1), because the tag is a compiled attribute.
- "Covering test … check first whether an existing test already pins it": none pins `w`. The existing RH5308-001 example test is the one to update (*Internal choices* 4). No visible change.

## Architecture findings

_None._ The restatement in FMT-BREAK-018's `Why:` (*Internal choices* 3) is one rule stated in two places. It is in a `Why:`, not a requirement, and it is fixable by a reference within this run's spec scope, so I report it as an internal choice rather than as a structural defect.

## Follow-up candidates

- Only under answer B to output question 1: a behavior change of RH5308 to report an outermost one-line conditional that has a nested conditional as a branch (P11, the rule's own gap), with a change doc. Under A: _None._
