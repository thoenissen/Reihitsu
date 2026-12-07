Role: skeptic
Commit: 2f3ca54
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#2134, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the change doc `sdd/changes/2026-12/case-keyword-spacing.md`, and the spec diff of 2f3ca54. Fixtures were in `/tmp/sk` and have been deleted.

## Premise

- **The issue is real, and callers reach it.** Whole-document formatting and the CLI reach the gap whenever the author writes it. A code fix reaches it when the node it formats holds a `case` label. The change doc's RH5205 example shows this, and the spec author ran it with `apply-fix.sh`. No code fix builds a `case` label or a `goto case` statement: `rg "CaseSwitchLabel\(|CasePatternSwitchLabel\(|GotoCaseStatement|SyntaxKind.CaseKeyword" src` finds no fix that does.
- **No spacing rule decides the gap today.** `rg CaseKeyword src` finds no spacing rule. Of the 23 rules in `SpacingPolicy._rules`, only `SingleSpaceSpacingRule` (`case { }`) and `VerbatimIdentifierKeywordSpacingRule` (`case @N`) decide a pair with `case` on the left. `KeywordSpacingRule.IsSpacedKeyword` does not list `case`.
- **I checked the token forms the spec author did not.** Input `/tmp/sk/a/E.cs` compiled with `compile-fixture.sh` (0 errors). `scripts/format.sh` on `main`, run twice and stable, left these unchanged:
  - literals: `case+10:`, `case(int)11L:`, `case!true:`, `case'\'':`, `case$@"a":`, `case@$"b":`, `case$"""c""":`, `case@"x":`
  - patterns: `case(1, 2):`, `case[]:`, `case[_, ..]:`
  - `goto case`: `goto case(@"a");`, `goto case@"x";`

  It changed these: `case<5:` → `case< 5:`, `case<=6:` → `case<= 6:`, `case>=7 and<9:` → `case>= 7 and < 9:`, `case{ }:` → `case { }:`, `case not"d":` → `case not "d":`. So `<`, `<=`, and `>=` are spaced on one side only, like the `case>9:` that 01 reported. FMT-SPACE-033 as written covers every one of these, because it is stated by the left token.
- **No join and no unsupported shape gets in the way.** I wrote `/tmp/sk/t/T.cs` with `case // e⏎"y":`, `case/*f*/⏎"z":`, `case⏎/*g*/"w":`, a `#pragma` in the gap, and an `#if DEBUG … #else … #endif` with disabled text in the gap. `format.sh` kept every line break and left the gaps unchanged; a second run was stable. The change doc's comment example (`class D`) is formatted, not refused: the CLI reported `Formatted 1 of 1 file(s)`, and the only change was the fixture's final newline. A comment behind `is` (`o is/*a*/"z"`) is refused under FMT-UNSUP-017 (`unsupported syntax: a comment or directive between is and its pattern`). The gap behind `case` is not one of FMT-UNSUP-017's joined gaps, so a comment there is formatted. That agrees with the spec.
- **No analyzer conflicts (FC-013).** I put the formatted output of the change doc's main example and the spaced form of `E.cs` in `/tmp/sk/after`. I ran `scripts/apply-fix.sh <id> /tmp/sk/after` for RH6001 to RH6024, RH5001 to RH5010, RH5019 to RH5021, RH5029, RH5030, RH5103, RH5204, and RH5306. Every run reported `4 no-diagnostic`. RH5001 to RH5010 also report nothing on today's tight output in `/tmp/sk/before`. No rule reports the tight form, and none reports the spaced form.
- **The issue's reasoning was wrong, but its purpose holds.** 01 already showed that "`case` is spaced in front of every other operand" is false. The maintainer's answer 1A widens the change beyond the issue's literals. The issue's purpose, a space between `case` and a literal, is met, so `Closes #2134` fits.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

The dispatch is the token pair `(left, right)` passed to `SpacingPolicy.GetDesiredSpacesAfter`. The left token is `SyntaxKind.CaseKeyword`. Its parent is a `CaseSwitchLabelSyntax`, a `CasePatternSwitchLabelSyntax`, or a `GotoStatementSyntax` of kind `GotoCaseStatement`. The `union` syntax in the tree (`union U(int, string)`, RH5107 tests) has no `case` keyword. The right token is the first token of an expression or a pattern:
- literal start tokens: `StringLiteralToken`, `CharacterLiteralToken`, `InterpolatedStringStartToken`, `InterpolatedVerbatimStringStartToken`, the raw-string start and literal kinds, numeric literals
- `OpenParenToken` (a parenthesized expression or pattern, a cast, or a positional pattern)
- prefix operators `-`, `+`, `~`, `!`
- relational operators `<`, `<=`, `>`, `>=`
- `OpenBracketToken` (a list pattern)
- `OpenBraceToken` (FMT-SPACE-009 decides it)
- identifiers and keywords (`null`, `not`, `var`, type keywords; FMT-SPACE-031 decides a verbatim identifier)

## Breaking inputs

**Failure classes that reach the change:**
- FC-003 — both sides of each condition: one line vs line break, comment vs none, `case` vs `default`.
- FC-010 — CRLF.
- FC-013 — checked above; it holds.
- FC-016 — the sibling `goto case`.
- FC-017 — one pass plus a second pass.
- FC-019 and FC-021 — trivia in the gap.
- FC-022 — every literal form, including multi-line raw strings.
- FC-027 — the multi-line forms.
- FC-028 — detached vs document-scoped formatting.
- FC-031 — stale comments: the `SpacingPolicy._rules` summary lists the rule order, and the summary of `OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel` says "the gap behind `case` keeps what it has".
- FC-035 — expected values must come from the spec, not from a patched build.

**Matrices that apply:**
- *Trivia in a gap*: the change writes into a gap.
- *Parents of the handled node*: the rule handles `case` labels and `goto case`.

The other four matrices do not apply. No token is removed, no fix builds nodes with `SyntaxFactory`, no declaration is moved, and no element is picked by position.

**Candidate inputs**, each with the existing test that pins it (`coverage-first.md`):

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | The spec's main example (every literal form, `(`, `-`, `>`, `~`, `[`, `goto case"x"`, `goto case-2`) | per the spec | none found |
| 2 | `case<5:`, `case<=6:`, `case>=7 and<9:` | `case < 5:`, `case <= 6:`, `case >= 7 and < 9:` | none found |
| 3 | `case+10:`, `case!true:`, `case(int)11L:`, `case(1, 2):`, `case[]:`, `case[_, ..]:` | one space behind `case` | none found |
| 4 | `case'\'':`, `case$@"a":`, `case@$"b":`, `case$"""c""":` (FC-022) | one space behind `case` | none found |
| 5 | `goto case(@"a");`, `goto case@"x";`, `goto case'c';` | one space behind `case` | none found |
| 6 | `case@"y":` | `case @"y":` | **`VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap` pins `case@"y":` unchanged. It must change** (see *Internal choices*). |
| 7 | `case(1)or(2):` | `case (1) or (2):` | **`HorizontalSpacingRequirementTests.OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel` pins `case(1) or (2):`. Its expected value and its summary must change.** |
| 8 | `case@N.K.V:`, `goto case@K.V;`, `case var@t:` (earlier rule FMT-SPACE-031) | one space | already pinned by `VerbatimIdentifierKeywordSpacingTests` (spec example, the `goto` test near line 291, and the designation test near line 118); no new test |
| 9 | `case{ }:` (earlier rule FMT-SPACE-009) | `case { }:` | none found; `WhenSpacingTests` uses `case { }`, already spaced, as its input |
| 10 | `case  null:`, `case  int n:` (a word, double space) | one space | none found |
| 11 | Other side: `default:` and `goto default;` next to a spaced `case`; the gap in front of `case` | not changed by the rule | none found |
| 12 | Trivia, one line: `case/*a*/"x":`, `case /*b*/"y":`, `goto case/*d*/"x";` | the spec's comment example | none found |
| 13 | Trivia, line break kept: `case // e⏎"y":`, `case/*f*/⏎"z":`, `case⏎/*g*/"w":`, `case⏎#pragma warning disable CS0162⏎"v":`, `case⏎#if DEBUG⏎"u"⏎#else⏎"t"⏎#endif⏎:` | unchanged, as today | none found |
| 14 | `/** */` in the gap: `case/** d */"x":` | see below | do not test in this run |
| 15 | Multi-line, FC-022 and FC-027 (see below) | see below | none found |
| 16 | Parents: a switch statement in a statement lambda (the RH5205 code-fix example), in a local function, and nested in a section of another switch, under LF and CRLF | one space behind `case` | none found |
| 17 | Detached `FormatNode` of a switch statement holding `case"x":` vs whole-document output (FC-028) | the same | none found |

Notes on rows 14 and 15:

- **Row 14.** Today `case/** d */"x":` becomes `case⏎⏎                /** d */"x":`. The documentation-comment handling moves the comment onto a line of its own behind a blank line, so FMT-SPACE-033 never sees the comment on one line. This is a member of the open thoenissen/Reihitsu#1077 class ("a `/** */` comment that documents nothing is an ordinary block comment"). Do not assert it in this run; it is a follow-up candidate below.
- **Row 15.** When the space is written, the first token of the label's pattern or value moves one column right, and every line aligned to it follows. The indentation phase runs after horizontal spacing and reads that column (FMT-INDENT-019; the pattern anchor of the multi-line pattern requirement, where for `case > 5 and ( … )` the anchor is the `>`; FMT-RAW). Input `/tmp/sk/b/R.cs` compiled (0 errors):

  ```csharp
              case"""
                  r
                  """:
                  return 1;
              case$"""
                  t
                  """:
                  goto case"""
                      r
                      """;
  ...
              case>9 and
                   <20:
                  return 2;
              case(1 or
                   2):
                  return 3;
  ```

  Today's output, stable on a second pass: `case"""` with `r` and `"""` at column 16; `$"""` content at column 17; `goto case"""` content at column 29; `case> 9⏎` with `and < 20:` at column 16; `case(⏎` with `1` and `or 2` at column 20 and `):` at column 16.

  I also formatted the same input with the space already written behind every `case` (`/tmp/sk/s/S.cs`). The output was stable on a second pass, and it is what the change has to produce in one pass:

  ```csharp
              case """
                   r
                   """:
                  {
                      return 1;
                  }
              case $"""
                    t
                    """:
                  {
                      goto case """
                                r
                                """;
                  }
  ...
              case > 9
                   and < 20:
                  {
                      return 2;
                  }
              case (
                       1
                       or 2
                   ):
                  {
                      return 3;
                  }
  ```

  The braces come from the switch-case brace phase: `R.cs` has a multi-line section. Each raw string's value is unchanged, because its content and closing quotes move together. The test implementer must derive these expected values from the requirements, not from this run (FC-035), and must assert one pass and a second pass (FC-017).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` (`SpacingPolicy._rules`, a new rule last, the `_rules` summary) | Must change |
| `LineBreakPhase`, `IndentationPhase` (raw-string alignment included), `DocumentationCommentFormattingPhase`, other phases | Must stay. The indentation phase already reads the final column (row 15). |
| Precheck / unsupported syntax | Must stay. The gap behind `case` is no declared shape, and nothing in this change needs one. |
| Analyzers | Not involved. No rule reports the tight or the spaced form (see *Premise*). |
| Code fixes | Not involved in code. A fix that formats a node holding a tight `case` writes the space (the change doc's RH5205 row). |
| Fix All | Not involved |
| `Reihitsu.Core` | Not involved. No helper decides the gap behind `case`. |
| Rule pages | Not involved |
| CLI | Not involved beyond the formatter's output |
| Tests | Two existing tests must change (rows 6 and 7); new FMT-SPACE-033 tests |
| Spec | FMT-SPACE-033 as drafted. Code owners are added when the rule type exists (02 already notes this). |

## Refuse option

- **Leave the construct as written** (option D): no production lines. The maintainer rejected it in answer 1A. The input class is rare: people seldom write `case"x":` or `case(1):`.
- **The requested change:** one spacing rule keyed on the `case` keyword token, about 20 lines of production code with documentation comments, plus one entry in `_rules`. It needs no guard: comments are handled by the shared FMT-SPACE-013 and FMT-SPACE-014 path, and a gap with a line break is excluded by FMT-SPACE-001. The new type implements the issue's own fix, so it is not a structural change in the sense of escalation 9.
- **Declaring a shape unsupported:** not an option here. The gap behind `case` costs no special case or refusal, so a declared shape would delete nothing. `sdd/policy.md` says a shape that deletes nothing is not declared.
- **A narrower option:** add `SyntaxKind.CaseKeyword` to `KeywordSpacingRule.IsSpacedKeyword`, one line. It gives the same output. Its `return`/`throw` semicolon and `new` exceptions never meet `case`, and no rule between FMT-SPACE-012 and the end of FMT-SPACE-002's order decides a pair with `case` on the left. The only exceptions are FMT-SPACE-031 and FMT-SPACE-009, and both also give one space. The spec author rejected this at the spec level for ownership reasons. Whether it is worth reconsidering is the lead's call; either way the output is identical.

## Output questions

_None._ Every output this change produces follows from answer 1A and unchanged requirements. That includes:
- the column shifts of row 15 (FMT-INDENT-019, the multi-line pattern anchor, FMT-RAW);
- the two existing tests whose expected values change;
- the code-fix row.

## Internal choices

- **`VerbatimStringLiteralBehindAKeywordKeepsItsGap` (FMT-SPACE-031)** uses `case@"y":` as the boundary "a verbatim string literal is not an identifier". After this change, FMT-SPACE-033 spaces that pair, so the test no longer shows FMT-SPACE-031's boundary.
  - Recommended: move the boundary to a keyword whose gap no rule decides, so the test still shows that FMT-SPACE-031 does not fire. For example, the `when` of a case guard: `case string t when@"y" == t:` stays tight today. Cover `case @"y":` under FMT-SPACE-033.
  - Alternative: keep the input and change the expected value to `case @"y":`, tagged FMT-SPACE-033. The test would then no longer test FMT-SPACE-031's boundary.
- **`OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel` (FMT-SPACE-010):** the expected value becomes `case (1) or (2):`, and its summary loses "the gap behind `case` keeps what it has" (FC-031).
- **Change doc completeness (text only):**
  - Recommended: add one sentence under *Visible output changes*: wrapped combinators, multi-line parenthesized and property patterns, and multi-line raw strings behind a tight `case` or `goto case` shift one column right with the token behind `case` (row 15).
  - Recommended: note that the change reverses the statement in `sdd/changes/2026-11/continuation-join.md` that "the gap behind `case` keeps what it has, as on `main`".
- **Rule placement:** the spec puts FMT-SPACE-033 last in FMT-SPACE-002's order. I confirmed this changes no output, because no earlier rule decides a `case`-left pair as anything but one space. Recommended: keep the spec as drafted.

## Issue goals

- **Goal A ("one space between `case` and the literal", for `"x"`, `@"y"`, `'c'`):** kept, and widened by maintainer answer 1A to every token behind `case` and to `goto case`. Nothing further is in question.
- **The issue's reason ("`case` is spaced in front of every other operand"):** stale or wrong. Drop it as a reason; 01 and the change doc already record the correction. This changes no output.
- **"Other keywords in front of a literal are not part of it":** honored. The `when` sibling is a follow-up candidate below.

## Architecture findings

_None._ The gap behind `case` has one owner, the new spacing rule. FMT-SPACE-009 and FMT-SPACE-031 decide disjoint pairs that also give one space, so they write no conflicting decision.

## Follow-up candidates

- **Extend thoenissen/Reihitsu#1077 with an instance.** Today `case/** d */"x":` becomes `case⏎⏎                /** d */"x":`. Its `/* */` twin `case/*a*/"x":` stays on one line and, after this run, becomes `case/*a*/ "x":`. This is the class #1077 already decides: a `/** */` comment that documents nothing is handled like a `/* */` comment. It is not a new issue.
- **New-rule candidate (P11):** no analyzer reports a `case` keyword glued to the token behind it (`case(1):`, `case"x":`). RH6001 names statement keywords followed by `(`, and `case` is not one of them, so this is a different construct, not RH6001's gap. I recommend not filing it, because the shape is rare. If the lead files it, it is a new rule (escalation 5 territory for that run, not this one).
- **The `when` keyword in front of a non-identifier is the same gap on a sibling keyword.** It is listed as a non-goal of `horizontal-spacing.md`. I checked it with `format.sh` on `main`; the input compiled:

  **Formatter · the gap behind `when` when no space is written**

  Input:
  ```csharp
  class W
  {
      int M(int i, bool b)
      {
          switch (i)
          {
              case 2 when!b:
                  return 8;
              case 3 when-i > 0:
                  return 9;
          }

          try
          {
          }
          catch (System.Exception) when(b)
          {
          }

          return i switch
                 {
                     int when(b) => 10,
                     _ => 0,
                 };
      }
  }
  ```

  Before (`main`): unchanged.

  After, A: one space behind every `when` (`when !b`, `when -i > 0`, `when (b)`).

  After, B: unchanged.

  Why A: it matches `case`, `is`, and `not`. `when(b)` reads like a call, and RH3002's fix already writes `when b` for a parenthesized guard.

  This is low priority: the shape is rare, and RH3002 reports the parenthesized form anyway (its fix turns `case 1 when(b):` into `case 1 when b:`).
