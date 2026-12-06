Role: skeptic
Commit: c41eb83
Verdict: proceed — but item 17 needs thoenissen/Reihitsu#2127 fixed in this run or merged first. Otherwise the run ships new non-idempotent output (escalation 2).

My prompt held no intended fix, suspected cause, or hoped-for verdict. There was nothing to ignore.

All fixtures were under `/tmp/sk1442/` and are deleted. "main" means the code at c41eb83: that commit changes only specs and work files, so its code is `main`'s. Every format result below comes from `scripts/format.sh <file>`, run twice. Every fix result comes from `scripts/apply-fix.sh <RH####> <dir>`, which runs LF and CRLF. "Derived" marks an output I did not measure.

## Premise

- **Item 15.** Partly real. `public⏎int B { get; }` already gives `public int B { get; }` on main. `int Q /* q */ { get; set; }` still becomes four lines (`int Q /* q */⏎{⏎get;⏎set;⏎}`). Measured on `/tmp/sk1442/n/n1.cs`. The maintainer's answer 1C moves the rest to a change of its own, so this run has nothing to check there.
- **Item 17.** Real, and reached by the CLI, by whole-document formatting, and by every code fix that formats a node holding such a conditional (RH3202, RH5308, RH5205, and others).
  - `var x = a ? (b ? 1 : 2) : 3;` stays on one line on main.
  - `var r = a ? b ? (c ? 1 : 2) : 3 : 4;` spreads the stair on main but keeps `? (c ? 1 : 2)` on one line.
  - The shape is common, not rare. `scripts/apply-fix.sh RH3002` on `a ? (b ? 1 : 2) : 3` and `a ? 1 : (b ? 2 : 3)` does not report the parentheses; it only fixed `(z)` in the same fixture. So Reihitsu-clean code keeps them.
- **Item 18.** Real, and reached by the CLI and by whole-document formatting. A code fix reaches it too, which the change doc denies (below).
  - Main output for `/tmp/sk1442/d/d1.cs` (all cases compile):
    - `case (5 or⏎6) when b:` gives `case⏎(⏎5⏎or 6⏎)⏎when b:`.
    - `case /* c */ (10 or⏎11):` gives `case /* c */⏎(`.
    - `case > 20 and (< 30 or⏎> 40) and not (25 or⏎26):` gives `and⏎(` and `and not⏎(`.
    - `case ((3 or⏎4)):` gives `case⏎(⏎(⏎3⏎or 4⏎)⏎):`.
    - `case (1 or 2):` stays on one line.
  - RH3006's fix writes parenthesized patterns into `case` labels (`case 1 or (2 and 3)`). So the shape is not rare once such a label is wrapped.
- **A code fix reaches item 18.** The change doc's sentence "no code fix of the repository formats a `case` label, so no fix result changes" is false. RH5205 formats a statement lambda, and the lambda's body can hold a switch statement:

```csharp
// /tmp/sk1442/f/f1.cs — scripts/apply-fix.sh RH5205: fixed, 1 iteration, LF and CRLF
        Func<int, int> projector = obj =>
                                                          {
                                                              switch (obj)
                                                              {
                                                                  case (1 or
                                                                        2):
                                                                      return 1;
                                                              }

                                                              return 0;
                                                          };
```

```csharp
// fix result on main (excerpt)
                                       switch (obj)
                                       {
                                           case
                                               (
                                                   1
                                                   or 2
                                               ):
                                               {
                                                   return 1;
                                               }
                                       }
```

The same class holds for every fix that formats a node that can contain a switch statement: a statement lambda, an anonymous method, a block, or a member. That includes the expression-body fixes (RH3202 and others) whenever the expression holds such a lambda. The FMT-PIPE-024 fact plays no part here: the label lies inside the root, so `IsIntroducedByCaseLabel` reaches it by walking parents.

## Mechanism and candidates

_N/A_ (behavior change). The dispatch that decides each item:

- **Item 17.**
  - `TernaryLineBreakRewriter.HasNestedConditional` and `BreakOperatorsOntoOwnLines` (`WhenTrue`/`WhenFalse is ConditionalExpressionSyntax`) own the spread.
  - `ConditionalExpressionContributor` (`Parent is ConditionalExpressionSyntax`) owns the columns. It stays: a conditional in parentheses is already its own outermost stair, which the FMT-INDENT-020 clarification states.
  - The `RH5308` analyzer uses the same non-transparent test.
- **Item 18.**
  - `LineBreakInitializerRewriter.VisitParenthesizedPattern` moves `(` onto a line of its own unconditionally.
  - `PatternLineStartUtilities.StartsOwnLine`, `OpenParenToken` arm, has no case-label condition. `ContinuationJoinRewriter` (behind `is`/`not`) and `BinaryOperatorLineBreakRewriter` (behind a combinator) read it.
  - The existing `PatternLineStartUtilities.IsIntroducedByCaseLabel` already makes the case-label decision that FMT-BREAK-022 states, and the brace arm uses it.

## Breaking inputs

Failure classes that reach the change: FC-003, FC-010, FC-016, FC-017, FC-019, FC-021, FC-027, FC-028, FC-035.

FC-035 needs a direct warning. Every *after* output in the change doc and in the new spec examples came from the spec author's patched copy (`02-spec-author.md`, *Examples checked*). The test implementer must derive expected values from the requirement text, not copy them. I recomputed every column in the change doc and the new examples from FMT-INDENT-020 and FMT-INDENT-026, and they agree. Examples:
- In `x`, the `?` is at the `a` column + 4 = 20. The inner `?` is at the `b` column + 4 = 27.
- In `case not (`, the content is at the `(` column + 4 = 25, and `)` is under `not` at 17.

### Pre-existing defect the change exposes: one-line nested conditional inside a list (thoenissen/Reihitsu#2127, open, milestone 1.7.0)

**Main fails today for the bare form.** `/tmp/sk1442/c/c1.cs`, first pass then second pass:

```csharp
    [A(true ? false ? 1 : 2 : 3, 4)]
        var n = N(a ? b ? 1 : 2 : 3, 4);
        var m = new Dictionary<string, int> { { "a", a ? b ? 1 : 2 : 3 } };
        int[] e = [a ? b ? 1 : 2 : 3, 4];
```

- **Pass 1:** the conditional is spread, but the list keeps `: 3, 4)]`, `: 3, 4);`, `{ "a", a⏎…⏎: 3 }`, and `[a⏎…⏎: 3, 4];`.
- **Pass 2:** each list gets one element per line. The diff of pass 2 touches exactly these four.
- **Stable after one pass:** the object initializer, the anonymous object, the collection initializer, the tuple, and the array initializer.
- **Also failing, per #2127:** a parameter default value (`int p = T ? 1 : F ? 2 : 3, int q = 0`).

**Why the change exposes it.** Every list that #2127 lists fails the same way once its element is a parenthesized nested conditional. Today `N(a ? (b ? 1 : 2) : 3)` and `[a ? (b ? 1 : 2) : 3, 4]` are stable on one line (`/tmp/sk1442/a/a1.cs`, `n2` and `e2`). After the change they will need two passes. This is derived from the rewriter order: `TernaryLineBreakRewriter` is the 17th of 19 rewriters in `LineBreakPhase.CreateRewriters`, after `LineBreakInitializerRewriter` and `LineBreakListRewriter`. The spec author saw exactly this on the patched copy for `[a ? (b ? 1 : 2) : 3, 4]`.

**Consequence.** The run's change turns stable output into non-idempotent output for common code, which is escalation 2 unless the run repairs it. The new FMT-BREAK-022 bullet also names `[a ? (b ? 1 : 2) : 3, 4]` as an example, so a one-pass test of it fails without the #2127 fix.

**Class matrix (both forms must hold after the run).**
- Container: argument list with two or more arguments; attribute argument list with two or more; parameter list with a default value; complex element initializer; collection expression.
- Element: bare nested conditional; parenthesized nested conditional; either one deeper inside the element (`N(x + (a ? (b ? 1 : 2) : 3), 4)`).
- Line ending: LF and CRLF.

Each cell is checked against FMT-BREAK-013, FMT-BREAK-022, and FMT-PIPE-004 in a single pass. Existing tests pin none of them.

### Item 17 — cells (check against FMT-BREAK-018 and FMT-INDENT-020, one pass, LF and CRLF)

| Axis | Cell | Main today / note | Existing test |
|---|---|---|---|
| Nesting | paren in the `true` branch (`x`), paren in the `false` branch, double parens (`y`) | one line | spec example only |
| Nesting | paren nested inside a bare stair: `a ? b ? (c ? 1 : 2) : 3 : 4` and `a ? 1 : b ? 2 : (c ? 3 : 4)` | main spreads the stair but keeps `? (c ? 1 : 2)` and `: (c ? 3 : 4)` on one line (`/tmp/sk1442/j/j1.cs`). Derived after: inner `?` at the `c` column + 4. **Not in the change doc** | none found |
| Nesting | paren in paren: `a ? (b ? (c ? 1 : 2) : 3) : 4`; paren holding a bare stair: `a ? (b ? 1 : c ? 2 : 3) : 4` | — | none found |
| Form | outer spans several lines, paren branch on one line (`v`) | `? (b ? 1 : 2)` kept on one line | none found |
| Form | inner already spans several lines (`a ? (b ?⏎1 : 2) : 3`) | already spread today, outer included; RH5308's fix converges in 1 iteration (`/tmp/sk1442/m/m1.cs`) | unchanged |
| Spread through the condition | `(a ? (b ? x : y) : z) ? 1 : 2` | stays on one line on main. The bare form `(a ? b ? x : y : z) ? 1 : 2` spreads both the inner and the outer conditional (`/tmp/sk1442/p/p1.cs`, stable). Derived after: both spread, as the bare form does. **Not in the change doc** | none found |
| Boundary, not nested | `s`, `t`, `u`, `f` from the spec example, plus a cast `a ? (int)(b ? 1 : 2) : 3` | one line; must stay | spec example only |
| Parent | local declaration, `return`, arrow body (`int Q => …`), property initializer, constructor initializer argument, single argument, attribute argument (`[A(true ? (false ? 1 : 2) : 3)]`), collection-expression element, `if` condition, `when` clause, switch-expression arm, lambda body (the conditional *is* the body: `() => a ? (b ? 1 : 2) : 3`) | the bare form of each spreads in one pass on main (`/tmp/sk1442/a/a1.cs`, `/tmp/sk1442/l/l1.cs`); the lists are under #2127 above | `ConditionalExpressionFullPipelineTests` covers bare forms |
| Language version | interpolation hole `$"{(a ? (b ? 1 : 2) : 3)}"` under C# 11+ and under `--lang-version 10` | under C# 10 the bare form stays on one line (`SingleLineInterpolationUtilities` wraps every rewriter); under latest it spreads inside the hole | none found for a conditional |
| Trivia, inner `?`/`:` gaps (FC-019, FC-021) | `a ? (b /* c */ ? 1 /* d */ : 2) : 3` | derived from the bare form: `b /* c */⏎? 1 /* d */⏎: 2` | none found |
| Trivia, behind `?`/`:` | `a ? (b ? /* c */ 1 : 2) : 3`, `b ? (c ? 1 : /** d */ 2) : 3` | refused (FMT-UNSUP-008) | `UnsupportedConditionalOperatorCommentTests` ("Nested in the true branch"), `DelimitedDocumentationInExpressionTests`, RH3202 `VerifyNoFixForDelimitedDocumentationBehindColonOfParenthesizedNestedConditional` |
| Trivia, `(`→condition and branch→`)` | `a ? ( /* e */ b ? 1 : 2 /* f */ ) : 3` | the ternary rewriter does not touch these gaps; output not in question | — |

**Existing tests that pin today's one-line output and must be updated, not duplicated:** `ConditionalOperatorSpacingTests.NestedConditionalsAreSpaced` (`var x = b ? (c ? 1 : 2) : 3;`).

### Item 18 — cells (check against FMT-BREAK-022, -017, -041 and FMT-INDENT-026, one pass, LF and CRLF)

**Introduced by the label** (the `(` stays on its line or joins the combinator or `not`):

| Cell | Notes |
|---|---|
| `case (1 or⏎2):` | |
| `case (5 or⏎6) when b:` | |
| `case (7 or⏎8) or 9:` | paren as the left operand |
| `case 5 or (6 or⏎7):` | |
| `case 5 or⏎(6 or⏎7):` | the join |
| `case not (3 or⏎4):` and `case not⏎(3 or⏎4):` | |
| `case > 20 and (< 30 or⏎> 40) and not (25 or⏎26):` | mixed chain |
| `case P { A: > 0 } and (P { A: 2 } or⏎P { A: 3 }):` | the braces inside the parentheses are not introduced |
| `case ((3 or⏎4)):` | outer `(` introduced, inner not |

**Not introduced** (must stay as on main):
- `case⏎(8 or⏎9):`, with `(` written below `case`
- `case > 9 when i is (10 or⏎11):`
- `case P { A: (12 or⏎13) }:`
- a switch-expression arm `(1 or⏎2) => 1`
- `o is (…)` and `o is not⏎(…)`
- a parenthesized pattern in a list-pattern element of a case label

**Boundaries (FC-003):**
- `case (1 or 2):` on one line stays.
- `case (1,⏎2):` is a positional clause and is unchanged. On main its layout is already `case (`, with the content at column 21 and `)` at 17.

**Trivia** (only the `not`/combinator→`(` gap is newly joined):
- `case not /* c */⏎(3 or⏎4):`, `case 5 or // c⏎(6 or⏎7):`, and `case not⏎#if X⏎#endif⏎(3 or⏎4):` are refused today and stay refused (FMT-UNSUP-017, measured on `/tmp/sk1442/e/e1.cs`–`e3.cs`).
- `case /* c */ (10 or⏎11):` gives `case /* c */⏎(` on main. Derived after: `case /* c */ (` with the content at the `(` column + 4 and `)` under `(`. The measured brace analog `case /* c */ { A: 3,⏎B: 4 }:` (`/tmp/sk1442/o/o1.cs`) gives exactly that shape: `{` kept, content at the `{` column + 4, `}` under `{`.
- `case // d⏎(12 or⏎13):`: the `(` stays below (unchanged).
- `case ( // c⏎1 or⏎2):`: a trailing comment behind a `(` that now stays on the label line. None found.
- A directive between `case` and `(` (`/tmp/sk1442/e/e5.cs`): the `(` stays below, unchanged.

**Entry points (FC-028):** whole document versus the RH5205 fix on `/tmp/sk1442/f/f1.cs`. Both must give `case (`. No caller passes a pattern root where the FMT-PIPE-024 fact decides a parenthesis: the only fix with a pattern target, RH5306, formats a list pattern, whose subpatterns a label never introduces. So no test is owed for that part of FMT-PIPE-024 (`sdd/policy.md`, *Supported inputs*).

**Existing tests that pin `case⏎(` / `or⏎(` / `not⏎(` in a label and must be updated:**
- `PatternAnchorBehindWrapperTests`:
  - `SpecExampleTypedAndParenthesizedPatternsBehindAndOrNotStandUnderTheOutermostPatternsFirstToken`
  - `PropertyPatternsWithoutAWrapperKeepTheirAnchors` (`case⏎(⏎P⏎and⏎{`)
  - `ParenthesizedPatternBehindNotInACaseLabelStandsUnderTheNot`
  - `ParenthesizedPatternBehindAndInACaseLabelStandsUnderTheLabelPatternsFirstToken`
  - `ParenthesizedPatternBehindOrInACaseLabelStandsUnderTheLabelPatternsFirstToken`
- The analogs for switch arms, list elements, and slices in that class must stay as they are.
- `PatternChainLayoutTests.CombinatorInFrontOfAMultiLineParenthesizedPatternStartsItsLine` (`is` expression) must stay.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `TernaryLineBreakRewriter` | must change (item 17) |
| `LineBreakInitializerRewriter.VisitParenthesizedPattern`, `PatternLineStartUtilities.StartsOwnLine` | must change (item 18) |
| `ContinuationJoinRewriter`, `BinaryOperatorLineBreakRewriter` | must stay (they read `StartsOwnLine`) |
| Rewriter order and list judgement (thoenissen/Reihitsu#2127) | must change in this run, or #2127 lands first (above) |
| `ConditionalExpressionContributor`, `ParenthesizedPatternContributor`, `PatternAnchor` | must stay (FMT-INDENT-020 clarified to today's behavior; FMT-INDENT-026 unchanged) |
| `PrecheckPhase`, `SwitchCaseBracePhase` (FMT-SWITCH-004 unaffected), `BlankLinePhase` | must stay |
| `ReihitsuFormatterHelpers` case-label fact | must stay (already captured for every `PatternSyntax` target) |
| RH5308 analyzer and fix | must stay in this run; the fix result changes by delegation; analyzer gap → follow-up |
| RH3202, RH5205, and other fixes that format a holding node | code unchanged; fix results change |
| RH3002, RH3006 | not involved |
| Rule pages | not involved (no example shows either shape) |
| `Reihitsu.Core` | not involved. It has no parenthesis-stripping helper. Private copies exist only in `Reihitsu.Analyzer` (`CognitiveComplexityWalker.StripParentheses`, `RH3002…GetUnparenthesizedExpression`), which the formatter cannot reference |
| CLI | not involved |
| Specs | line-breaks, indentation, and pipeline changed; `RH5308.md` stays (wording note under *Internal choices*) |

## Refuse option

- **Item 17.** The refuse option keeps a parenthesized nested conditional on one line, as today. It costs nothing, but the shape is common, and the maintainer decided it twice (round 9 item 17 (c) and batch 1 answer A). The requested change is a few production lines in one rewriter. Its real cost is the dependency on #2127. Declaring a shape unsupported is not an option: plain code with no trivia costs no special case and would delete none.
- **Item 18.** The refuse option keeps `case⏎(`. The requested change is a few lines, and the decision already exists in `PatternLineStartUtilities.IsIntroducedByCaseLabel`, which the brace path uses. Declaring unsupported is not an option, for the same reason.
- **Item 15.** Decided by the maintainer (1C, in a change of its own).
- **Simpler option:** _None._

## Output questions

_None new._

On the spec author's pending question (`02-spec-author.md`, Q1, columns behind `case not (` and `or (`): FMT-INDENT-026 as it stands demands option A. Two measured neighbours would make that question's boundary complete if added:
- the positional `case (1,⏎2):`, already `case (` with the content at column 21 and `)` at 17;
- the brace `case /* c */ { …`, with the content at the `{` column + 4 and `}` under `{` (`/tmp/sk1442/o/o1.cs`).

## Internal choices

- **Change doc, item 18.** Replace "no code fix … formats a `case` label, so no fix result changes" with the RH5205 fix result above, and name the class: fixes that format a node holding a switch statement. Recommended. The visible change follows from the already-decided formatter rule, but the change doc must list it.
- **Change doc, item 17.** Also list:
  - lists that hold a newly spread conditional, which go one element per line (FMT-BREAK-013), with the #2127 dependency;
  - a conditional whose condition holds one (`(a ? (b ? x : y) : z) ? 1 : 2`);
  - the paren-inside-a-stair cells.
  Recommended. Each follows from the stated rules and matches the bare form on main, so nothing is in question; only the change doc's list is incomplete.
- **RH5308-001's "nested".** After this change it no longer means FMT-BREAK-018's "nested". The new FMT-INDENT-020 sentence makes the column meaning explicit, while RH5308-001 says only "a conditional expression nested in the true or false branch". I recommend one clause in RH5308-001 stating that a conditional in parentheses is checked as a conditional of its own. That is today's behavior (RH5308-002 already depends on it), and the change is wording only. The alternative is to leave it to the follow-up below.

## Issue goals

- **Item 15's goal ("left as written") and its desired `int Q /* q */ { get; set; }`.** Superseded by maintainer answer 1C, so it is visible but already answered. `Closes #1442` (decision 4) holds only if the follow-up that carries 1C is filed and linked.
- **The issue's requirement mapping** (item 15 → FMT-BREAK-018, item 17 → FMT-BREAK-024/-025). Wrong; corrected internally (decision 3). Not visible.
- **"Each input gets a regression test with the idempotency check".** Keep it. For item 17 it cannot pass in lists until #2127 is fixed (above).

## Architecture findings

_None._ The #2127 defect is an ordering dependency inside `LineBreakPhase`: the list rewriters judge whether an element spans several lines before `TernaryLineBreakRewriter` writes the line breaks that FMT-BREAK-022 says count. It is not one of the structural causes of `findings.md` as it stands. One risk to note: a repair that makes the list rewriters test "will this conditional be spread" would state FMT-BREAK-018's nested rule a second time (FC-015). The rule would then have two copies that must change together, as this run's item 17 already shows.

## Follow-up candidates

**1. RH5308 · Conditional expressions should be formatted correctly — a parenthesized nested conditional left on one line inside a wrapped conditional (the rule's own gap, P11, behavior change of RH5308).**

Input (`/tmp/sk1442/i/i1.cs`):

```csharp
        var v = a
                    ? (b ? 1 : 2)
                    : 3;
        var w = a
                    ? b ? 1 : 2
                    : 3;
```

Before (`main`, `scripts/apply-fix.sh RH5308`): `w` is reported and fixed to `? b⏎? 1⏎: 2`; `v` is not reported. After this run, the formatter spreads `v` too.

After, A (recommended): `v` is reported at the inner `?`, and the fix gives:

```csharp
        var v = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
```

After, B: `v` stays unreported (the formatter does more than the rule).

Why A: once the formatter treats the branch as nested, the rule's own construct has a form it skips.

**2. Low value, for the lead to file or drop.** A `/** */` comment in front of a conditional's `:` gets a blank line in front of it once the conditional is spread. This happens on main for any conditional (`/tmp/sk1442/k/k2.cs`: `? 1 /** d */ : 2` gives `? 1⏎⏎/** d */ : 2`, stable). The comment stands next to a conditional operator, the position RH5045 is about. I did not confirm that RH5045 reports this exact input: `apply-fix.sh` cannot run a rule without a fix.
