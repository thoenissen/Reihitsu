Role: skeptic
Commit: 510eee5
Verdict: proceed

My prompt held no intended fix, suspected cause, or hoped-for verdict. The issue has a coordinator comment that predicts the result ("pins today's output and closes the issue"). That comment is agent text (`sdd/policy.md`, *Issue intake*). I set it aside and checked every claim below by running the formatter at 510eee5. The spec diff is 3506251.

## Premise

The issue is a spec gap, not a defect. `main` already writes the issue's option A, and every repository caller reaches the case.

- **Callers.** The CLI and whole-document formatting reach the case on any such call. `scripts/format.sh` was the entry point for every fixture below. RH5111's code fix reaches it for `=` too. RH5111 does not report compound operators (its non-goals).
- **Code that decides it.** `LineBreakPhase.CreateRewriters` runs each rewriter over the whole tree in order, through `SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations`, one `Visit` per rewriter.
  - `LineBreakAssignmentRewriter` (4th) joins both gaps of every `AssignmentExpressionSyntax`: `NormalizeAssignmentOperatorPlacement` and `NormalizeAssignmentValuePlacement`.
  - `LineBreakListRewriter` (9th) decides the argument list afterwards (`VisitArgumentList` → `EnsureArgumentsOnSeparateLines` → `EnsureSeparatorsHaveEndOfLine` / `HasElementSplitSignal`), so it sees the argument already joined.
  - `VisitBracketedArgumentList` → `CanSafelyCollapseInteriorList` also reads its "written" elements after the assignment rewriter has run.
- **Spec examples.** Both FMT-BREAK-047 examples were extracted from `sdd/specs/formatter/line-breaks.md` at 3506251 and formatted with `scripts/format.sh`. Pass 1 equals the stated outputs; the only difference is the missing final newline, which is the cleanup phase's. Pass 2 printed `Formatted 0 of 2 file(s).`
- **The issue's "Before (`main`)" statement is wrong.** It says the wrap stays, but `M(x⏎+= 1, y)` already becomes `M(x += 1, y);` (fixtures below).

Fixtures were made in a scratch directory with `scripts/compile-fixture.sh` (all compile). The run was `scripts/format.sh <dir>`, then `scripts/format.sh` again on a copy (pass 2: `Formatted 0 of 15 file(s).`). A CRLF copy of every input gave the same output modulo `\r`, and its pass 2 changed nothing. The quotes below show the statement lines only, inside a `class C` with `void M(int a, int b) { }` or the declarations named.

| # | Input | Output (pass 1 = pass 2, LF = CRLF) |
|---|---|---|
| 1 | `M(x⏎-= 1, y);` · `M(x <<=⏎1, y);` · `P(s⏎??= "a", y);` | `M(x -= 1, y);` · `M(x <<= 1, y);` · `P(s ??= "a", y);` |
| 2 | `var d = new D(x⏎+= 1, y);` · `D e = new(x⏎+= 1, y);` | `new D(x += 1, y)` · `new(x += 1, y)` |
| 3 | `: base(x⏎+= 1, y)` · `: this(x⏎*= 2, x)` | `: base(x += 1, y)` · `: this(x *= 2, x)` |
| 4 | `class D(int x, int y) : B(x⏎+= 1, y);` (primary-constructor base type) | `class D(int x, int y) : B(x += 1, y);` |
| 5 | `this[x⏎+= 1, y]` · `this[x⏎+= 1,⏎y]` (element access, FMT-BREAK-014) | `this[x += 1, y]` · `this[x += 1, y]` |
| 6 | `M(⏎x⏎+= 1, y);` · `M(x⏎+= 1, y⏎);` | `M(x += 1, y);` · `M(x += 1, y⏎  );` (closing parenthesis stays, FMT-BREAK-012 non-goal) |
| 7 | `M(x /* c */⏎+= 1, y);` · `M(x⏎/* c */ += 1, y);` · `M(x /** c */⏎+= 1, y);` | wrap kept, list one per line: `M(x /* c */⏎  += 1,⏎  y);` · `M(x⏎  /* c */ += 1,⏎  y);` · `M(x /** c */⏎  += 1,⏎  y);` |
| 8 | `M(x⏎#if DEBUG⏎#endif⏎+= 1, y);` · `M(x⏎#pragma warning disable CS0168⏎+= 1, y);` | wrap kept, list one per line: `M(x⏎#if DEBUG⏎#endif⏎  += 1,⏎  y);` · `M(x⏎#pragma …⏎  += 1,⏎  y);` |
| 9 | `M((x⏎+= 1), y);` · `L(v => v⏎+= 1, y);` · `M(c ? x⏎+= 1 : 0, y);` · `M(y, $"{x⏎+= 1}".Length);` | `M((x += 1), y);` · `L(v => v += 1, y);` · `M(c ? x += 1 : 0, y);` · `M(y, $"{x += 1}".Length);` |
| 10 | `M(c switch { true => x⏎+= 1, _ => 0 }, y);` | `M(c switch⏎  {⏎      true => x += 1, _ => 0⏎  },⏎  y);`. The one-line form of the same call gives the same output, because FMT-BREAK-008 puts a switch expression's braces on their own lines either way |
| 11 | `M(l =⏎[1, 2], y);` · `M(l⏎= [1, 2], y);` (collection-expression value) | `M(l = [1, 2], y);` (both) |
| 12 | `M(b: y, a: x⏎+= 1);` · `R(ref x, y⏎+= 1);` | `M(b: y, a: x += 1);` · `R(ref x, y += 1);` |
| 13 | `M(y, x⏎+= 1, y);` (3 arguments, middle) · `M(x⏎+= 1, y⏎+= 2, x);` (two joins in one list) | `M(y, x += 1, y);` · `M(x += 1, y += 2, x);` |
| 14 | `M([x⏎+= 1, y], y);` (assignment inside a collection-expression element) | `M([⏎      x += 1,⏎      y⏎  ],⏎  y);` (see *Internal choices* 2 and *Follow-up candidates* 2) |

RH5111's code fix gives the same output as the formatter. `scripts/apply-fix.sh RH5111 <dir>` on `M(x⏎= 1, y);` and `M(y, x =⏎2);` printed `M(x = 1, y);` and `M(y, x = 2);` for LF and CRLF, with `2 fixed, 0 not-converged`.

## Mechanism and candidates

_N/A._ This is existing behavior. The order of the rewriters in `LineBreakPhase.CreateRewriters`, described under *Premise*, decides it.

## Breaking inputs

**Failure classes that reach this decision:**
- FC-003: the two sides of each condition in FMT-BREAK-047's bullets.
- FC-019, FC-020, FC-021: trivia in the gap in front of the operator.
- FC-027 and the *Parents of the handled node* matrix: which list holds the assignment, and where it stands in the argument.
- FC-010 and FC-017: a second pass, and LF and CRLF. `FormatterTestsBase.AssertRuleResult` already runs both line endings and a second pass, so "the idempotency check" the issue asks for comes with the standard helper.
- FC-034: test the issue's own shape `M(x⏎+= 1, y)`, not only the single-argument shape already pinned.

**Matrix for the run's decision.** Every cell was checked as above, and every cell holds:

| Axis | Members |
|---|---|
| Side of the join | in front of the operator; behind it; two joins in one list (13) |
| Operator | `=`, compound (`+=`, `-=`, `*=`, `<<=`), `??=`. One code path (`VisitAssignmentExpression`) handles all of them; `CompoundAssignmentLayoutTests` pins the per-operator join outside lists |
| List owner (`ArgumentListSyntax` parents and siblings) | invocation (1); object creation and implicit object creation (2); `base`/`this` constructor initializer (3); primary-constructor base type (4); element access, a `BracketedArgumentListSyntax` decided by FMT-BREAK-014 (5) |
| Position in the argument | the argument's expression as first, middle, or last argument (1, 13); parenthesized; lambda expression body; conditional branch; interpolation hole (9); nested call (spec example 1); named argument (12); the value of the assignment a collection expression (11); inside a construct that lays out its own lines, a collection expression (14) or a switch expression (10) |
| Line break left after the join | none (1–5, 9, 11–13); between arguments (spec example 2); behind `(` (6); in front of `)` (6, stays); a multi-line value (spec example 2) |
| Trivia in front of the operator | `//` at the end of the line (spec example 2); `/* */` on the target's line; `/* */` on the operator's line; `/** */` (7); `#if`/`#endif`; `#pragma` (8). Behind the operator, FMT-UNSUP-020 refuses any comment, directive, or disabled text, so that gap is not this run's |
| Line ending, pass | LF and CRLF, pass 2 (covered by `AssertRuleResult`) |

**Candidate inputs the test implementer must cover.** Coverage check: I searched `tests/` for multi-argument inputs with an assignment wrap and for FMT-BREAK-016 tests. The only related test is `Reihitsu.Formatter.Test.Regression.LineBreaks.CompoundAssignmentLayoutTests.CompoundAssignmentInsideArgumentIsJoined`. It is a single-argument call (`System.Math.Abs(x⏎+= 1)`), so it does not pin the list layout. None of the cells below has an existing test:

1. The issue's shape `M(x⏎+= 1, y)` and the wrap behind the operator `M(x +=⏎1, y)`. Spec example 1 holds both; none found.
2. `=` in the last argument and `??=` in a nested call's argument list (spec example 1); none found.
3. A line break between arguments, a `//` comment in front of the operator, and a multi-line value (spec example 2); none found.
4. Object creation, implicit object creation, `base`/`this` constructor initializers, and a primary-constructor base type (rows 2–4); none found.
5. Parenthesized, lambda expression body, conditional branch (row 9); none found.
6. A block comment in front of the operator on either line, and a directive in front of the operator (rows 7–8). These are the FC-019/FC-020 cells. Outside a list, `CompoundAssignmentWrappedAroundDirectiveKeepsItsWrap` and `CompoundAssignmentBehindEndOfLineCommentKeepsItsWrap` pin them; inside a multi-argument list, none found.
7. Two joins in one list and a middle argument (row 13); none found.
8. Boundary cell: a line break behind `(` joins, and one in front of `)` stays (row 6); none found.
9. If the lead takes *Internal choices* 3: element access `this[x⏎+= 1,⏎y]` (row 5); none found.

The cells of rows 10 and 14 are boundaries owned by FMT-BREAK-008 and FMT-BREAK-022, not FMT-BREAK-047. Do not tag them FMT-BREAK-047 until *Internal choices* 2 is settled.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakAssignmentRewriter`, `LineBreakListRewriter`, rewriter order in `LineBreakPhase` | must stay |
| Other formatter phases, `ReihitsuFormatter` entry points | not involved |
| `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-047, FMT-BREAK-012 pointer) | must change (done; amend per *Internal choices*) |
| Formatter regression tests (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/`) | must change: new tests tagged FMT-BREAK-047. `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered` fails until they exist |
| RH5111 analyzer and code fix | not involved. The fix's output already agrees (see *Premise*) |
| RH5101, RH5102, RH5109 (list rules) | not involved. The formatter's output for the run's cells is a one-line list, or one argument per line where a break is left |
| Rule pages, `Reihitsu.Core`, CLI | not involved |

## Refuse option

- **Refuse.** Leave the case unspecified: no requirement, no test. The requested change costs no production lines, no new types, and no mechanism, only one requirement and its tests. The input class is rare (few people wrap an assignment inside an argument), but pinning it costs nothing, and FMT-BREAK-012 is ambiguous without it. Refusing saves nothing.
- **Declare a shape unsupported.** This is an option only for a shape the issue is not about: a comment, a directive, or disabled text in front of an assignment operator. Its span is the trivia between the last token of an `AssignmentExpressionSyntax`'s left operand and its operator token. It could be extended to the `=` of a variable declarator, a property initializer, and an enum member, which share `NormalizeOperatorPlacement`. No exceptions.
  - It would delete one call of the Core helper `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in `LineBreakAssignmentRewriter.NormalizeOperatorPlacement`; the helper stays for its other callers. It would also delete FMT-BREAK-016's sentence that keeps FMT-BREAK-001's refusal in front of the operator, and FMT-BREAK-047's comment bullet.
  - It would refuse files with `target // why⏎= value;`, which is uncommon.
  - **Recommendation: do not declare it.** It deletes one call, and this run adds no guard. If the lead escalates it (escalation 10), this is the shape to show.
- **Simpler options.** Fold the rule into FMT-BREAK-012 as one sentence instead of a requirement of its own (*Internal choices* 4).

## Output questions

_None._

- **The issue's own A/B question is not in question** (`maintainer.md`, *What reaches the maintainer*):
  - Today's output is A.
  - Nothing changes.
  - The output does not look wrong.
  - It follows FMT-BREAK-015's Why ("Joining runs before the list layout") and FMT-BREAK-016's parameter-list example.
  - RH5111's fix writes the same.

  The lead may still show it to the maintainer as information, but it does not block the test implementer.
- **The shape question** is whether "a list is judged after the joins inside its elements" is a principle for every join or one case. It decides only cases outside the run's issue (member access, collection expressions), so it goes with the follow-up candidates below, not into this run's batch.

## Internal choices

1. **FMT-BREAK-012's pointer names the wrong owner.** It says "the wraps inside it that FMT-BREAK-015 and FMT-BREAK-047 join", but FMT-BREAK-047 joins nothing; FMT-BREAK-016 makes the join. Recommend: "…that FMT-BREAK-015 joins, and the line breaks around an assignment operator that FMT-BREAK-016 joins (FMT-BREAK-047)." This is wording only.
2. **FMT-BREAK-047 overclaims "wherever the assignment stands inside the argument".** In `M([x⏎+= 1, y], y)` (row 14), the assignment stands inside the argument and the join removes the only line break. Today's list is still one argument per line, because FMT-BREAK-022 judges the collection expression as written and lays it out one element per line. FMT-BREAK-013 then splits the list. A test derived from the "wherever" sentence would assert `M([x += 1, y], y);` and fail. FMT-BREAK-022 ("written on one line MUST stay on one line") demands today's output, so the draft must yield. Recommend: state that a nested construct that lays out its own lines decides its own lines, and that FMT-BREAK-013 then applies. Name the collection expression (FMT-BREAK-022) and the switch expression (FMT-BREAK-008, row 10). This states today's output, so nothing visible is in question. Whether FMT-BREAK-022 should judge after the joins is *Follow-up candidates* 2.
3. **Scope of list owners.** "a call, an object creation, and a constructor initializer" leaves out the primary-constructor base type (row 4), which behaves alike. It is an `ArgumentListSyntax` that `VisitArgumentList` decides like the others. Recommend "every argument list", or name it.
   - Element access (row 5) is the same decision in FMT-BREAK-014, whose "unless an element itself spans several lines" is today also judged after the join (`this[x⏎+= 1,⏎y]` → `this[x += 1, y]`).
   - Recommend adding FMT-BREAK-014 to the pointer sentence (or to FMT-BREAK-047's scope), with one example and one test. The alternative is to leave FMT-BREAK-014 silent, which leaves the same ambiguity there.
4. **New requirement vs. a sentence in FMT-BREAK-012.** The pointer sentence in FMT-BREAK-012 already states the rule. FMT-BREAK-047's second and third bullets restate FMT-BREAK-012 (a break between elements) and FMT-BREAK-013 (a spanning element). Keeping FMT-BREAK-047 gives tests their own tag, which the spec author chose for that reason. Recommend keeping it, but having the two bullets refer to FMT-BREAK-012 and FMT-BREAK-013 by name rather than restating their conditions. That keeps one statement of each rule.
5. **The comment bullet leaves out directives.** It names only a comment. FMT-BREAK-001 refuses directives and disabled text alike, and row 8 shows the wrap kept for `#if`/`#endif` and `#pragma`. Recommend "a comment, a directive, or disabled text in front of the operator (FMT-BREAK-001)". This is wording only; the output is today's.

## Issue goals

thoenissen/Reihitsu#1652 is `agent-filed`.

- **Drop** "Before (`main`): the wrap stays; the continuation sits in the statement column." It is a stale or wrong statement about today's code: `main` already gives A (row 1). No visible change.
- **Reduce the output question A/B to pinning A.** Today's output is A, which the issue recommended, so there is no behavior change. "A change doc is needed if the answer is B" is moot. No visible change.
- **Keep** "Each input gets a regression test with the idempotency check." `AssertRuleResult` already checks a second pass under LF and CRLF, so this needs no extra mechanism.
- **Result:** the PR can `Close` the issue. Its purpose, deciding the layout, is met by a spec requirement and tests, with no production change.

## Architecture findings

_None._ The run changes no code, and the issue's case has no defect.

The sibling cases below share a structural cause outside the run, which is noted there. Within `LineBreakPhase`, a rewriter decides whether a container is one line or one element per line before a later rewriter of the same phase joins a wrap inside one of its elements. `LineBreakListRewriter` already predicts one later rewriter: `IsMultiLineAfterAttributeFormatting` runs `AttributeTargetFormattingRewriter` ahead of time. It does not predict `ChainLineBreakRewriter`.

## Follow-up candidates

These are outside the run's issue. The two candidates share the structural cause named above, so the lead may file them as one issue or two.

**1. Formatter: a member access or member binding joined inside an argument keeps its argument list one argument per line.** This extends the spec author's candidate in `01-spec-author.md`.

Further members I checked, with the same output shape. Same command as *Premise*; pass 2 stable:

```csharp
M(e
    ?.B, y);        // → M(e?.B,
                    //     y);
M(x = e.
    B, y);          // → M(x = e.B,
                    //     y);
M(x =
    e
    .B, y);         // → M(x = e.B,
                    //     y);
```

Other joins inside an argument leave their list on one line: `M(-⏎x, y)`, `M(o is⏎int, y)`, `M(new⏎E(), y)`, `M(arr⏎[0], y)`, `M((object)⏎x, y)` each become one line.

Real output: `M(e.B,⏎  y);`.

- Reading A (recommended, as for FMT-BREAK-015, FMT-BREAK-041, and FMT-BREAK-047 joins): `M(e.B, y);`
- Reading B (today): `M(e.B,⏎  y);`

Requirements: FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-020, SHARED-CHAIN-003. Mechanism: `ChainLineBreakRewriter` runs after `LineBreakListRewriter`. Shape question to carry with it: whether "a list is judged after every join inside its elements" is a principle or decided case by case.

**2. Formatter: a collection expression wrapped only inside an element is laid out one element per line, while an array initializer is joined.**

Input (compiles; same command; pass 2 stable):

```csharp
int[] a = [x
    += 1, y];
int[] c = [Id(out
    var z), y];
object[] o = [new
    E(), y];
int[] d = [x.
    GetHashCode(), y];
var b = new[] { x
    += 1, y };
M([x
    += 1, y], y);
```

Real output:

```csharp
int[] a = [
              x += 1,
              y
          ];
int[] c = [
              Id(out var z),
              y
          ];
object[] o = [
                 new E(),
                 y
             ];
int[] d = [
              x.GetHashCode(),
              y
          ];
var b = new[] { x += 1, y };
M([
      x += 1,
      y
  ],
  y);
```

- Reading A (recommended, consistent with FMT-BREAK-046, which judges an array initializer "on the lines the other line-break rules leave", and with FMT-BREAK-015 and FMT-BREAK-047): `int[] a = [x += 1, y];`, `int[] c = [Id(out var z), y];`, `M([x += 1, y], y);`
- Reading B (today, FMT-BREAK-022 "written on one line"): the output above.

Requirements: FMT-BREAK-022 (also list, property, and positional patterns), FMT-BREAK-046, FMT-BREAK-015, FMT-BREAK-016, FMT-BREAK-041. Mechanism: `LineBreakInitializerRewriter` runs before `LineBreakAssignmentRewriter`, `ContinuationJoinRewriter`, `ListElementInteriorJoinRewriter`, and `ChainLineBreakRewriter`.

Both candidates are reachable through the CLI and whole-document formatting.
