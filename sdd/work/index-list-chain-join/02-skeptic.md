Role: skeptic
Commit: 51fa350
Verdict: proceed narrower

## Premise

**The issue's case is reachable, but the bug does not reproduce at 51fa350.** Escalation 4 applies (a bug that does not reproduce).

- Reachability: the CLI's whole-document formatting reaches `m[1,⏎int⏎.MaxValue]`. It is an ordinary statement in a method body.
- At 51fa350, `scripts/trace.sh /tmp/sk2142/a/C.cs --passes 3` formats the issue's input fixture unchanged. Pass 1 yields `var x = m[1, int.MaxValue];`, and the trace then prints "Stable after pass 2 (0 phase changes observed)". Under CRLF, `scripts/format.sh --force` gives the same line, and a second run reports "Formatted 0 of 1 file(s)".
- Before 0bbb05c the issue was real. I ran the same trace in a worktree at 1bdd5c1, the parent of 0bbb05c:
  - Pass 1 gave `m[1,⏎int.MaxValue]`, because only the chain link was joined.
  - Pass 2's `LineBreakPhase` joined the list.
  - The trace reported "Stable after pass 3".
- Order of events: the issue was created on 2026-12-06T21:31Z. thoenissen/Reihitsu#2147, merged as 0bbb05c on 2026-12-07T16:56Z, fixed it. Its PR body names the fix as an adjacent fix ("an element access's bracketed index list with such a wrap … now reaches `e[e.B, y]` in one pass").
- The issue's *Affected* paragraph is stale. It says the index-list join "judges whether an element spans lines using only the attribute prediction". Since 0bbb05c, `LineBreakListRewriter.CanSafelyCollapseBracketedArguments` passes `IsMultiLineAfterLaterJoins` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs`, around lines 360–368 and 467–475). That check runs `AttributeTargetFormattingRewriter` and then `ChainLineBreakRewriter` over each element.
- The old FMT-BREAK-014 text, as it stood at 21c1f49, already decided the issue's input. It lists "the line breaks of a member access inside it that FMT-BREAK-020 and the chain layout join (FMT-BREAK-061)" among the joins that do not count.

**The spec diff in 51fa350 contradicts two existing tests through the words "or writes".** The new sentence says: "every line break inside it that a requirement of this phase joins does not count, and every line break the phase keeps **or writes** inside it does". It also says that an element "is judged on the element as this phase leaves it".

The phase writes a line break behind a lambda's attribute list, and it does so inside an element that was written on one line. Today the index list is still joined in that case, and two tests pin that result. Both use `AssertRuleResult`, which checks one pass, idempotency, and LF and CRLF:

- `ListElementAttributeLayoutSinglePassTests.IndexerLambdaAttributeOpeningLineKeepsCollapsedList`: `this[[A] x => x,⏎1]` → `this[[A]⏎x => x, 1]`
- `ListElementAttributeLayoutSinglePassTests.IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`: `this[N([A] x => x, 1),⏎2]` → `this[N([A]⏎x => x,⏎1), 2]`

Both files are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/`.

In both, the element "as this phase leaves it" spans lines, yet the list is joined. The new wording, and its example's "so that list stays wrapped", demand the opposite. The old wording demanded today's output: it judges the element as written minus the listed joins, and that element is on one line. So the "clarification" changes the demanded output for this class.

A probe of my own shows the same class. In /tmp/sk2142/q/q4.cs, the input `var x = e[(Func<int, int>)([Obsolete] (int z) => z),⏎            2];` became `var x = e[(Func<int, int>)([Obsolete]⏎                  (int z) => z), 2];` in pass 1. The trace shows that the `LineBreakPhase` of pass 1 writes the break and joins the list, and the result is stable in pass 2.

What the code does, according to the tests and my probes:

- An element written on one line counts as one line, whatever the phase writes into it later.
- An element written over several lines is judged as the phase leaves it. Joined line breaks do not count, and line breaks the phase keeps or writes do count.

For example, `e[e⏎.G().H(),⏎2]` → `e[e.G()⏎.H(),⏎2]`: the chain layout writes the break in front of `.H()`, the list stays wrapped, and the second pass reports "Formatted 0 of 1". FMT-BREAK-058's parallel sentence says only "keeps". FMT-BREAK-061 has "once the line breaks this phase writes inside them are written", but only for lists FMT-BREAK-012 lays out.

The rest of the clarification matches the code. I probed 26 index-list elements in /tmp/sk2142/p, each with a gap the phase joins or keeps, all compiled with `scripts/compile-fixture.sh`. I ran `scripts/format.sh --force` over a copy, then again over the result. The second run reported "Formatted 0 of 26 file(s)".

- These were joined in pass 1: `o is⏎string`, `(⏎a)`, `typeof⏎(int)`, `default⏎(int)`, `nameof⏎(a)`, `checked⏎(a + b)`, `E.H<⏎int>()`, `E.H⏎<int>()`, `await⏎t`, `b:⏎2`, `1..⏎2`, `^⏎1..`, `$"{e⏎.B}"`, `new[] { 1 }⏎.Length`, `arr⏎[0]`, `(object)⏎(a)`, `int⏎.MaxValue`.
- These stayed wrapped, because the phase keeps a break inside the element: `o⏎as string`, `c⏎? a⏎: b`, `a⏎+ b`, `o is int⏎or long`, `new[]⏎{ 1 }.Length`, `e.F⏎?.B ?? 0`, `e.F⏎!.B`, `e.G(a)⏎.ToString()`.

No probe needed a second pass.

## Mechanism and candidates

_N/A._ The bug does not reproduce at 51fa350. The mechanism the issue names was removed by 0bbb05c. That mechanism was a list decided before a later rewriter of the same phase joined a line break inside one of its elements, and the later rewriter was the chain layout.

The dispatch type is `BracketedArgumentListSyntax`. Its index-holding parents are `ElementAccessExpressionSyntax`, `ElementBindingExpressionSyntax`, and `ImplicitElementAccessSyntax`. All three join in one pass when the chain wrap is in a later element. In /tmp/sk2142/t/t1.cs:

- `c?[1,⏎int⏎.MaxValue] ?? 0` → `c?[1, int.MaxValue] ?? 0`
- `new E { [1,⏎int⏎.MaxValue] = 1 }` → `[1, int.MaxValue] = 1`
- `e[int⏎.MinValue,⏎int⏎.MaxValue]` → `e[int.MinValue, int.MaxValue]`

The second run reported "Formatted 0 of 1".

## Breaking inputs

No production change is called for, so the *Matrices for every change* do not apply: no code fix or phase changes, and no token is removed. The failure classes that bear on the tests:

- FC-034: the test must use the issue's exact shape. The wrap is in the last element, not the first; the receiver is a predefined type, `int`; and the `]` follows the chain.
- FC-017 and FC-010: assert one pass, under LF and CRLF. `AssertRuleResult` does both.

| Candidate input | Expected (verified at 51fa350) | Existing test that pins it |
|---|---|---|
| `var x = m[1,⏎int⏎.MaxValue];` (issue) | `var x = m[1, int.MaxValue];`, pass 1 | none found for a wrap in a later element; `MemberAccessInsideListElementTests.ChangeExampleIndexListsAreJoinedInOnePass` pins `e[e⏎.B,⏎y]` (wrap in the first element) |
| `var z = m[(int)⏎a,⏎2];` (spec example) | `m[(int)a, 2]` | none found |
| `var w = m[a +⏎b,⏎2];` (spec example) | `m[a⏎+ b,⏎2]` | none found |
| `c?[1,⏎int⏎.MaxValue]`, `new E { [1,⏎int⏎.MaxValue] = 1 }` | one line, pass 1 | parents pinned for a first-element wrap by `ConditionalElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass` and `ImplicitElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass`; later element none found (optional, the judgment is per element) |
| `e[e⏎.G().H(),⏎2]` (chain layout writes a break; list stays wrapped) | `e[e.G()⏎.H(),⏎2]` | none found for an index list |
| `this[[A] x => x,⏎1]`, `this[N([A] x => x, 1),⏎2]` (phase writes into a one-line element; list joined) | as pinned | the two `ListElementAttributeLayoutSinglePassTests` named above, which must stay green |

The spec author's new example, the `x`/`z`/`w` block, gives one spec-example test that covers the first three rows. It passes at once, as a characterization test.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakListRewriter` (formatter, line-break phase) | must stay (already one pass since 0bbb05c) |
| `sdd/specs/formatter/line-breaks.md` FMT-BREAK-014 | must change, narrower than 51fa350 (see *Internal choices*) |
| Formatter tests | a spec-example test for the new example; the two lambda-attribute tests must stay |
| RH5307 analyzer and code fix | not involved. RH5307-001 does not report `m[1,⏎int⏎.MaxValue]`, because an argument spans lines. The formatter joins the list anyway. Under P11 this is not a rule gap, because a different rule reports the split chain link. This matches the spec author's note. |
| Other code fixes, Fix All, `Reihitsu.Core`, rule docs, CLI | not involved |

## Refuse option

There is nothing left to refuse. The issue's input already formats in one pass. The cheapest outcome is to make no production change and to keep the issue's input as a characterization test from the spec example. Following `sdd/policy.md` (*Issue intake*), the PR links the issue with `Refs #2142`, and the maintainer decides whether to close it. Escalation 4 is the lead's call.

The smallest spec option is to change no requirement text at all, because the old text already decides the issue's input, and to add only the `x` and `w` lines as an example. thoenissen/Reihitsu#2149 already owns "state the counted joins once". The generalization in 51fa350 repeats FMT-BREAK-058's sentence in a second requirement, which is the drift #2149 describes. This option is cheaper still, but it leaves FMT-BREAK-014's enumerated list incomplete: the cast join of the `z` example is missing from it.

No unsupported shape is in question.

## Output questions

_None_, provided FMT-BREAK-014 is narrowed so that it keeps today's output for an element written on one line (see *Internal choices*).

If the lead keeps "or writes" and "as this phase leaves it" unqualified, the following becomes an output question, because two pinned tests would then assert the wrong output:

```csharp
// Input
var v = this[[A] x => x,
             1];

// Today (pinned by IndexerLambdaAttributeOpeningLineKeepsCollapsedList; old FMT-BREAK-014 demands it)
var v = this[[A]
             x => x, 1];

// Reading of the 51fa350 wording (the element spans lines as the phase leaves it, so the list stays wrapped)
var v = this[[A]
             x => x,
             1];
```

I recommend today's output. The class is rare: a C# 10 lambda attribute inside an element of a wrapped index list. The issue is not about it, and #2149 is where the shared judgment gets one owner.

## Internal choices

- **FMT-BREAK-014 wording.** This changes no visible output, provided it matches the tests. I recommend keeping the general rule for joins: a line break that any requirement of the phase joins does not count. It matches the code and my 26 probes, and it fixes the incomplete enumeration that #2149 notes. "Keeps or writes", and the judgment "as this phase leaves it", should apply only to an element written on several lines. An element written on one line counts as one line, whatever the phase writes into it. This keeps three things right: the chain case `e[e⏎.G().H(),⏎2]`, which stays wrapped; the two lambda-attribute tests, which stay joined; and the issue's input. The spec author words it. The alternative is to drop the generalization and only add the example (see *Refuse option*).
- **Wording slip.** "a list joined only on a second pass … would not be stable" mixes up idempotency and the one-pass property. The second-pass result is stable; what fails is that the first pass is not a fixed point (FMT-PIPE-004). I recommend rewording it.
- **Spec text.** The requirement now names rewriters and their run order ("whichever rewriter of the phase … before or after the list is decided"), which describes code structure rather than output. I recommend stating only the outcome, judged on the phase's result.

## Issue goals

thoenissen/Reihitsu#2142 is `agent-filed`.

- "The input above is formatted to the required output in one pass": already met at 51fa350, since 0bbb05c. Nothing to implement. Visible output is unchanged.
- "covered by a formatter idempotency/one-pass test": keep it. The exact shape is not pinned; the spec-example test covers it. Visible output is unchanged.
- "FMT-BREAK-014's wording states the one-pass judgment": the premise is stale, because since 0bbb05c the wording already counts the chain joins. Change this goal to the narrowed clarification above, or drop it in favour of #2149. Neither changes visible output, provided the wording keeps the two lambda-attribute tests right.
- The *Affected* paragraph's code claim ("only the attribute prediction") is stale, and so is its proposed fix.

## Architecture findings

_None_ for this run. The run changes no production code.

The structural cause the issue names is that list joins predict the rewriters that run later in the same phase. thoenissen/Reihitsu#2149 tracks it, open and `agent-filed`, and the maintainer's triage defers it there. The lambda-attribute class above is one more input where the index-list prediction and the phase's actual layout differ: the prediction says one line, and the phase writes a break. Today that difference is the pinned, intended output, so it is not a defect of this run.

## Follow-up candidates

- **An output question for #2149, or an issue of its own.** It concerns an element of an index list into which the phase writes a line break behind a lambda's attribute list. Two inputs differ only in that gap, and the phase writes the same break into both, yet the list layout differs:

  ```csharp
  // /tmp/sk2142/q/q4.cs: element written on one line -> list joined (today)
  var x = e[(Func<int, int>)([Obsolete] (int z) => z),
            2];
  // pass 1:
  var x = e[(Func<int, int>)([Obsolete]
                  (int z) => z), 2];

  // /tmp/sk2142/r/r1.cs: same element, break already written -> list stays wrapped (today)
  var x = e[(Func<int, int>)([Obsolete]
            (int z) => z),
            2];
  // pass 1:
  var x = e[(Func<int, int>)([Obsolete]
                  (int z) => z),
                  2];
  ```

  Both are stable in one pass. The question is whether both should give the same list layout and, if so, which one. My recommendation is to fold it into #2149's single judgment as a separate output question, the way #2149 already handles the parameter-attribute case. Today's output stays until the maintainer answers. The class is rare, so the lead may also drop this.
