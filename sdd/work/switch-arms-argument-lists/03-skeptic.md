Role: skeptic
Commit: f423cbc
Verdict: output question

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named only the issue, the slug, the branch, and the files to read.

Every fixture below was written under `/tmp/sk956/` (now deleted). The two quoted in full (question 5 and the last follow-up) were run exactly as quoted, twice, and the second pass changed nothing, compiled with `scripts/compile-fixture.sh` (all compile), and formatted with `scripts/format.sh <dir>` at f423cbc. The formatter code is unchanged from `main` on this branch. Each was formatted twice, and the second pass changed nothing. Wherever a fixture states an "after", it is derived from the requirements named and supported by the behavior today of the existing join it mirrors. It is not built yet.

## Premise

The premise is real for both parts, and every caller reaches it:

- **CLI and whole-document formatting.** `Foo(a, b⏎    );` keeps its `)` on its own line today, and `a switch { 1 => 2, _ => 3 }` keeps both arms on one line once its braces are split. The spec author's *Before* blocks (`01-spec-author.md`, `02-spec-author.md`) show this, and so do my fixtures: `Bar(1⏎).Bar(2).Bar(3)` keeps `)` at the start of its line, and every arm list in `I_switchkinds.cs` stays on one line, for example `1 => Foo(1,⏎2), _ => 3` and `}, _ => null`.
- **Code fixes.** RH5101, RH5102, and RH5206 delegate their layout to the formatter. The spec author ran `scripts/apply-fix.sh` for each and got `M(1, 2⏎)`, `M(1,⏎2,⏎3⏎)`, and `0 => "Idle", _ => "Other"`. Every other fix whose formatted node holds such a list or switch expression changes the same way.
- **Stale parts of the issue text.** The leading-comma half of part 2 already landed (thoenissen/Reihitsu#1635). The status note says "RH5102 reports [`Foo(1, 2, 3⏎)`], its fix makes no progress". That is no longer true: RH5102-001 does not report a list whose arguments all start on one line. Neither point changes the work.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug. The dispatch types the change reaches are listed under *Breaking inputs*. They are:

- `ArgumentListSyntax`, whose parents are the invocation, the object creation, the implicit object creation, the constructor initializer, the primary-constructor base type, and the `with(…)` element. That is the parent set RH5101-001 and FMT-BREAK-039 enumerate.
- `AttributeArgumentListSyntax`.
- `SwitchExpressionSyntax.Arms`, a `SeparatedSyntaxList<SwitchExpressionArmSyntax>`.

## Breaking inputs

**Applicable failure classes:**

- FC-001, FC-003: the join is tested on one side only.
- FC-004, FC-005, FC-019, FC-020, FC-021: trivia in the joined `)` gap and in the split arm gap.
- FC-010, FC-017: CRLF and a second pass.
- FC-013: parity with RH5102, RH5206, and RH5106.
- FC-016, FC-027: parents and nesting.
- FC-022: a raw, verbatim, or interpolated literal as the last argument or as an arm value.
- FC-026: identical last arguments.
- FC-007, FC-008: fix convergence and Fix All on nested lists or switches.
- FC-028: node-level and document formatting.

The *Both sides of a removed token*, *Documentation-comment ownership*, and *Elastic trivia* matrices do not apply, because no token is removed or built and no declaration moves.

### Class A: how the line break the `)` join removes counts for the construct around it

This is the key class, and the draft states only part of it. Every construct that this phase lays out by whether it spans lines can hold an argument list whose `)` FMT-BREAK-059 joins. The unchanged requirements already decide most cells. For the `(` join, FMT-BREAK-039 decides them, and FMT-BREAK-040 and FMT-BREAK-041 defer to it. The output each requirement asks for is visible today on the `(` analog:

| Surrounding construct | Requirement that decides | `(` analog today (fixture) | Required after the change | Existing test |
|---|---|---|---|---|
| FMT-BREAK-012 list, direct element: `Foo(Bar(1⏎), 2)` | **open: question 5** | `Foo(Bar⏎(1), 2)` → `Foo(Bar(1), 2)` | A: `Foo(Bar(1), 2)` | none found |
| FMT-BREAK-012 list, element holds an interpolation hole: `Foo($"{Bar(1⏎)}", 2)` | question 5 (FMT-BREAK-039 covers every nesting depth for `(`) | `D_hole.cs`: `Foo($"{Bar⏎(1)}", 2)` → `Foo($"{Bar(1)}", 2)`; today the `)` form gives `Foo($"{Bar(1⏎)}",⏎2)` | A: `Foo($"{Bar(1)}", 2)` | none found |
| FMT-BREAK-012 list, element holds a collection expression: `Foo([Bar(1⏎)], 2)` | FMT-BREAK-022 (the line break counts) plus FMT-BREAK-013 | `L_boundary.cs`: `Foo([⏎Bar(1)⏎],⏎2);` for both `Bar⏎(1)` and `Bar(1⏎)` | `Foo([⏎        Bar(1)⏎    ],⏎    2);` — the other side of question 5's boundary | none found |
| attribute argument list with `nameof(x⏎)`; parameter list with `[A(1⏎)] int a` | question 5 (the draft's FMT-BREAK-012 sentence) | — | A: one line | none found |
| FMT-BREAK-014 bracketed list: `this[Bar(1⏎),⏎2]` | FMT-BREAK-014 names only FMT-BREAK-016 joins; FMT-PIPE-004 leaves one reading | `C_index.cs`: `this[Bar⏎(1),⏎2]` → `this[Bar(1), 2]`; `this[Bar(1⏎),⏎2]` stays wrapped today | `this[Bar(1), 2]`. If the element were judged as written, one pass would give `this[Bar(1),⏎2]` and the second would join it, which breaks idempotency | none found |
| FMT-BREAK-018 conditional, branch: `c ? Bar(1⏎) : 2` | FMT-BREAK-018, second bullet ("a line break that a join of this phase removes inside a branch does not count") | `A_ternary.cs`: `c ? Bar⏎(1) : 2` → `c ? Bar(1) : 2`; today the `)` form is wrapped with `?` and `:` on their own lines | `c ? Bar(1) : 2` | none found |
| FMT-BREAK-018 conditional, condition: `Bar(1⏎) > 0 ? true : false` | FMT-BREAK-018 ("judged on the lines the other requirements of this phase leave inside it") | `J_doc.cs`: `Bar⏎(1) > 0 ? …` → one line; today the `)` form is wrapped | `Bar(1) > 0 ? true : false` | none found |
| FMT-BREAK-022 collection expression: `[Bar(1⏎), 2]` | FMT-BREAK-022 ("whichever requirement of this phase removes it") | `[Bar⏎(1), 2]` stays one element per line (spec author) | `[⏎Bar(1),⏎2⏎]` | none found |
| FMT-BREAK-046 array initializer: `new[] { Bar(1⏎), 2 }` | FMT-BREAK-046 ("judged on the lines the other requirements leave") | `M_array.cs`: `new[] { Bar⏎(1), 2 }` → `new[] { Bar(1), 2 }`; today the `)` form puts the braces on their own lines | `new[] { Bar(1), 2 }` | none found |
| chain: `Bar(1⏎).Bar(2).Bar(3)` | SHARED-CHAIN (not judged by spanning) | `G_chain.cs`: no wrap today | `Bar(1).Bar(2).Bar(3)` | `PrefixChainAnchorTests` has `get(1,⏎2⏎).Next.Next⏎.Self()`; its expected value changes |
| `case nameof(X⏎) when b:` (FMT-BREAK-028); `[A(1⏎)]` on an accessor (FMT-BREAK-024, whose second sentence explicitly leaves this undecided) | rare | — | do not lock | — |

The rewriter order is the hazard. `TernaryLineBreakRewriter` (first pass) and `LineBreakInitializerRewriter` run before `LineBreakListRewriter`; the chain, ternary (second pass), and array-brace rewriters run after it (`LineBreakPhase.CreateRewriters`). The FMT-BREAK-022 cells and the FMT-BREAK-018 and FMT-BREAK-046 cells require opposite sides of the join, so tests that pin both sides are what pin where the join is placed. This contradicts decision 4 in `00-lead.md`, which leaves the collection-expression and conditional cells unspecified and untested. FMT-BREAK-022 and FMT-BREAK-018 already decide both cells, so they are not open, and tests should lock them.

### Class B: trivia in the `)` gap

This applies the *Trivia in a gap* matrix to the gap from the last token of the last argument (or from `(`) to `)`.

| Cell | Expected | Existing test |
|---|---|---|
| none | joined | none found (new) |
| blank lines only | joined, blanks dropped | none found; spec example |
| `//` behind the last argument | kept | spec example |
| `/* */` behind the last argument, same line | kept | spec example |
| `/* */` on a line of its own | kept | none found |
| `/* */` on the `)` line in front of it (`b⏎    /* c */ )`) | kept | none found |
| `/** */` behind the last argument and on its own line, in both documentation modes (FC-040) | kept | none found |
| `#pragma` on its own line | kept | spec example |
| `#if X … #endif` with disabled text in the gap (`Foo(a⏎#if X⏎, b⏎#endif⏎)`) | kept | none found |
| a comment or a directive *inside* the last argument (block-lambda body) | joined: `});` | none found |
| empty list `Foo(⏎)`, `[A(⏎)]`, and `Foo( // c⏎)` | joined; joined; kept | spec example for the first two |

### Class C: parents and forms of the `)` join

These are the *Parents* and *Picking the last element* matrices. Each is one cell to cover, two passes, LF and CRLF:

- **Parents:** invocation; object creation; implicit `new(a⏎)` (no example in the spec text); `: this(…)` and `: base(…)`; primary-constructor base; `[with(c⏎), "a"]`, which sits inside a collection expression, so FMT-BREAK-022 makes it one element per line; attribute on a type, a member, a parameter, a return value, a lambda, and `assembly:`.
- **Last argument:** one, two, and three or more arguments. A last argument written identically to an earlier one, `Foo(1, 1⏎)` (FC-026). A last argument that is a block lambda (`});`), an anonymous method, an object initializer, a nested multi-line list, a raw string, a multi-line verbatim string, or a switch expression (`v switch {…}⏎)` → `});`).
- **Neighbour joins in one input:**
  - `Foo⏎(a⏎)` → `Foo(a)`
  - `Foo(⏎a, b⏎)` → `Foo(a, b)`
  - `Foo(a⏎, b⏎)` → `Foo(a,⏎    b)`
  - `Foo(a⏎)⏎;` → `Foo(a);` (FMT-BREAK-051)
  - `Foo(a⏎)⏎[0]` and `Foo(a⏎)!` (FMT-BREAK-040)
  - `Make(1⏎)(2)`
  - `Foo(a⏎)⏎.Bar()` (chain stays wrapped)
- **Code fixes:** Fix All of RH5102 on nested reported lists, `M(N(1, 2,⏎3⏎), 4,⏎5)` (FC-008). RH5101 and RH5102 converge in one iteration (FC-007).

### Class D: switch arms

These are the *Parents* and *Trivia in a gap* matrices for the arm split.

- **Arm values that end on a later line:** nested switch, anonymous method, block lambda, object initializer, raw string (`1 => """⏎x⏎""", _ => "y"`, which today gives `""", _ => "y"`), wrapped argument list (`1 => Foo(1,⏎2), _ => 3`), a cast block lambda `(Func<int>)(() => {…}), _ => null`, and an argument with `)` on its own line, `1 => Foo(1⏎), _ => 3` → `1 => Foo(1),⏎_ => 3`, which needs both joins.
- **Shapes:** a single arm with a trailing comma, `{ _ => 1, }`; an empty `{ }`; a nested switch in a `when` clause, `1 when (v switch { 2 => true, _ => false }) => 1, _ => 2`, which splits both levels.
- **Interpolations:** C# 10 non-verbatim, kept on one line (spec example). Verbatim `$@"{x switch {…}}"` under C# 10, and single-line raw `$"""{x switch {…}}"""` (C# 11 and later), both split. Today the braces already split in both, and both outputs compile (`K_verb10.cs` under `--lang-version 10`, and `F_raw.cs`). No test found for the arms.
- **Trivia between arms:**
  - `/* */` behind a comma (spec example).
  - `/* */` in front of a comma (spec example).
  - `/** */` behind a comma: today `DocumentationCommentFormattingPhase` already moves it, so `1 => 2, /** c */ 2 => 3,` becomes `1 => 2,⏎⏎/** c */ 2 => 3,`, exactly as an object initializer does (`J_doc.cs`). That output must stay unchanged.
  - `#if` between arms, active, where the arms inside split.
  - `#if DEBUG` with `DEBUG` undefined, where the arms inside are disabled text and stay as written. `J_doc.cs` keeps `            2 => 3, 3 => 4,` at its written column.
  - A comment or directive between an arm and a comma that starts a line is refused (FMT-UNSUP-009 covers every comma token).
- **Code fixes:** RH5206 Fix All on nested reported switch expressions converges (FC-008). The RH5206 fix in a verbatim interpolation under C# 10 splits the arms, and the result compiles.
- **Blank lines:** none appear between split arms, and the blank line after `});` does not change. `Foo(() =>⏎{⏎}⏎);⏎Foo(1);` and `Foo(() =>⏎{⏎});⏎Foo(2);` get no blank line today (`H_brace.cs`), so the `}⏎);` → `});` change moves no blank line.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (list rewriter for `)`, the switch-expression handling in `LineBreakBlockRewriter` or a sibling for arms, the FMT-BREAK-038 comma move for arms) | must change |
| `IndentationPhase` | must stay: it already places arms (FMT-INDENT-027) and a `)` kept behind a comment |
| `BlankLinePhase` | must stay (FMT-BLANK-019 only states the new fact) |
| Precheck (FMT-UNSUP-009, -021) | must stay: it already refuses trivia at a comma that starts a line and behind an arm's `=>` |
| RH5101, RH5102, RH5206 analyzers | must stay: no reporting change |
| RH5101, RH5102, RH5206 code fixes | no code change, but the fix results change. RH5101-003 still cites only FMT-BREAK-012 and its `Uses` row lacks FMT-BREAK-059, while RH5102-003 was updated. Treat them alike |
| Fix All | must stay; the nested-span cells above |
| `Reihitsu.Core` | not involved. `AttachedPartGapUtilities` owns the `(` gap only |
| Rule pages | RH5206 is in question (question 6); RH5101, RH5102, and RH5106 must stay |
| Tests | new ones for FMT-BREAK-059 and -060. Existing expected values change in RH5206, RH5101, and RH5102 tests, `PrefixChainAnchorTests`, the CLI end-to-end tests with one-line arms, and others the first run will show |

## Refuse option

- **Keep the `)` and the arms as written.** These are option B of questions 1 and 3, which the maintainer rejected (1A, 3A). They cost nothing, but they are no longer open.
- **Declaring a shape unsupported** (escalation 10) is not an option here. The only candidate shape is "a comment, directive, or disabled text between the last argument and `)`", spanning from the last token of the last argument through `)` and excepting nothing. Declaring it would delete no special case: the join's refusal is the generic FMT-BREAK-001 check (`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`) that every join of the phase shares. It would also refuse files that hold `Foo(a,⏎    b // why⏎    );`, which people write. The arm gap has no special case either: FMT-UNSUP-009 and FMT-UNSUP-021 already refuse the trivia that would need one.
- **Simpler option: existing helpers.** `LineBreakListRewriter.CollapseCloseParenToParameterLine` already makes exactly the FMT-BREAK-011 decision for parameter lists (previous token, line-break test, `WouldJoinAcrossUnjoinableTrivia`, joined trivia). `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine` already makes the FMT-BREAK-038 comma move for the other lists. No new guard is needed. Because the visits are bottom-up (`base.VisitArgumentList` first), a nested list's `)` is joined before its outer list is judged.

## Output questions

**5 (re-framed) · Formatter — an argument that spans lines only because of a nested argument list's closing parenthesis**

This is the spec author's question 5, still open. I recommend asking it as a `shape` question with its boundary, per *Both sides of a boundary*. The question is whether the `)` join counts for the list around it as the `(` join already does. Under A it does not count for argument lists and attribute argument lists, at any depth. Under both options a collection expression in between still counts it (FMT-BREAK-022).

Input:
```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1
            ), 2);
        Foo($"{Bar(1
            )}", 2);
        Baz([Bar(1
            )], 2);
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

Before (`main`):
```csharp
        Foo(Bar(1
                ),
            2);
        Foo($"{Bar(1
                   )}",
            2);
        Baz([
                Bar(1
                    )
            ],
            2);
```

After, A (recommended):
```csharp
        Foo(Bar(1), 2);
        Foo($"{Bar(1)}", 2);
        Baz([
                Bar(1)
            ],
            2);
```

After, B:
```csharp
        Foo(Bar(1),
            2);
        Foo($"{Bar(1)}",
            2);
        Baz([
                Bar(1)
            ],
            2);
```

Why A: this is what the formatter already does for the same shape when the line break stands before the `(` instead, as in `Foo(Bar⏎(1), 2)` and `Foo($"{Bar⏎(1)}", 2)`.

The third call's output does not depend on the answer. FMT-BREAK-022 decides it, and the `(` analog gives exactly that output today. It is shown only so the boundary is visible.

**6 · RH5206 · Switch expression braces should be anchored — rule page "How to fix it"**

The page says: "Arms that share a line with a previous arm are not required to align — the rule never asks you to split arms apart. The code fix applies this layout automatically." After the change, the code fix splits arms that share a line (RH5206-003, new example).

Before: the page as quoted, with the fix result unchanged.

After, A (recommended): the last sentence reads "The code fix lays the switch expression out as the formatter does, which also puts each arm on a line of its own."

After, B: the page unchanged.

Why A: a reader who is told the rule never asks to split arms, and then sees the fix split them, takes the fix for a bug.

## Internal choices

- **Spec, FMT-BREAK-059.** Give it the one-sentence form FMT-BREAK-040 uses: where a construct around the argument list is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-039 states for the line break in front of an argument list. Do this instead of only adding FMT-BREAK-059 to the enumeration in FMT-BREAK-012. One sentence then covers every row of Class A, every nesting depth included, the interpolation-hole, query-clause, and array-initializer cases among them. The alternative, today's draft, leaves the nested cells and the conditional to the reader. Recommended: the sentence. It changes nothing visible.
- **Spec, FMT-BREAK-014.** Its element-spans sentence names only FMT-BREAK-016 joins. Name FMT-BREAK-059 joins too, or refer to the FMT-BREAK-039 rule: `this[Bar(1⏎),⏎2]` has only one idempotent output (Class A table).
- **Decision 4 in `00-lead.md`.** Reverse it. The collection-expression cell is decided by FMT-BREAK-022 and the conditional cell by FMT-BREAK-018, both unchanged, so the test implementer should lock them. Those tests are what keep the join on the right side of `LineBreakInitializerRewriter` and of the first `TernaryLineBreakRewriter` pass.
- **RH5101-003 and its `Uses` row.** Name FMT-BREAK-059 as RH5102-003 now does, and list RH5101-003 under the change doc's *Affected requirements*, since the change doc already shows its changed fix result.

## Issue goals

- **"Argument lists are laid out like parameter lists: a leading comma moves …".** That half is already done (thoenissen/Reihitsu#1635). Drop it as stale. Visible output: no change.
- **The status note's "RH5102 reports it, its fix makes no progress".** Stale, since RH5102-001 does not report it. Drop it. Visible output: no change.
- **"The two parts may be split into two PRs".** A proposal. Keeping both in one PR changes nothing visible.
- **"Formatter only; no analyzer rule is added".** Keep. The maintainer confirmed it on the issue (thoenissen/Reihitsu#1739 holds the comma rule). See the new-rule candidates below.
- The other goals are covered by answers 1A–4A.

## Architecture findings

**One rule stated in many places (spec level).** The rule is how a line break that a join of the line-break phase removes counts for a construct that is laid out by whether it spans lines. It is stated separately in:

- FMT-BREAK-022 and FMT-BREAK-018, as general statements;
- FMT-BREAK-039, as bullets that cover every nesting depth;
- FMT-BREAK-040 and FMT-BREAK-041, which refer to or restate FMT-BREAK-039;
- FMT-BREAK-012, as an enumeration of FMT-BREAK-015 and -016, now -059;
- FMT-BREAK-014 and FMT-BREAK-047, which name FMT-BREAK-016 only;
- FMT-BREAK-058, as a general statement.

The statements have already drifted: FMT-BREAK-014's enumeration misses the joins it must honour to stay idempotent. This run depends on the rule for FMT-BREAK-059.

In the code, the rule is carried by rewriter order in `LineBreakPhase.CreateRewriters`, plus `IsMultiLineAfterAttributeFormatting` and `IsMultiLineAfterLaterIndexerParameterJoins`, which run later rewriters to judge an element. The decision is shared between the rewriter order and the spec statements.

Recommendation: fix this run narrowly (the two *Internal choices* above), and file a follow-up to state the rule once.

## Follow-up candidates

- **New-rule candidate (P11, a different construct from RH5106's).** "The closing parenthesis of an argument list must be on the line of its last argument", the argument-list counterpart of RH5106, which covers parameter lists only (RH5106 Non-goals). After this change the formatter owns the layout (FMT-BREAK-059), so the rule would not hit FC-014. The issue's "no analyzer rule is added" makes this a follow-up, not scope. Also: RH5106's title reads "…on line of last argument" while it covers parameters only. A title change is a visible change and belongs to that follow-up's question, if anywhere.
- **New-rule candidate (P11).** "Each switch-expression arm must start its own line": RH5206 lists arms that share a line as a non-goal, and FMT-BREAK-060 now owns the layout.
- **Architecture follow-up.** State once how a removed line break counts for the constructs around it (see *Architecture findings*).
- **Pre-existing, rare, outside the run.** A `/** */` comment behind a comma in an object initializer or a switch expression is moved onto its own line, and a blank line is inserted above it. Whether the blank line belongs there is an output question for that follow-up:

  Input:
  ```csharp
  class D
  {
      public int X { get; set; }

      public int Y { get; set; }
  }

  class C
  {
      void M()
      {
          var d = new D { X = 1, /** c */ Y = 2 };
      }
  }
  ```

  Before (`main`), from `J_doc.cs`:
  ```csharp
          var d = new D
                  {
                      X = 1,

                      /** c */ Y = 2
                  };
  ```

  After, A: unchanged. After, B: the same without the blank line. A documentation comment inside an expression is rare, so the recommendation is A, or no issue at all.
