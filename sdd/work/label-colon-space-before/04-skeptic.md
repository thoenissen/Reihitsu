Role: skeptic
Commit: 1d1551ed
Verdict: proceed

## Premise

Real. Whole-document formatting (the CLI) and code fixes that lay out new code reach the gap, and it keeps the author's space.

- **Code:** `LabelColonSpacingRule` decides only the gap behind the colon (`LabelColonSpacingUtilities.IsGapBehindLabelColon`). No other rule in `SpacingPolicy` decides the pair, so the rewriter only collapses the whitespace.
- **Formatter, run** (`scripts/format.sh`): `case 3 :`, `case string s :`, `default :`, `K :M(o, x);`, `J : I :;` give `case 3 :`, `case string s :`, `default :`, `K : M(o, x);`, `J : I : ;`. All *Before* blocks of the change doc hold.
- **Code fixes, run** (`scripts/apply-fix.sh`): RH3202 on `void M() => Run(() => { goto L; L :M(); });` writes `L : M();`. RH5417 on `void M(int x) { goto L; L :M(x); }` keeps `L :M(x);`.
- **Spec diff:** it gives the maintainer's answers in `00-lead.md` and contradicts no unchanged requirement and no accepted change doc. `label-colon-spacing.md` (2026-12) decides only the gap behind the colon.

## Mechanism and candidates

_N/A_ (behavior change). Dispatch types: the three types below `SwitchLabelSyntax`, and `LabeledStatementSyntax`. Each has one `ColonToken`. FMT-SPACE-047 names all four.

## Breaking inputs

No input breaks the requirement. Classes checked: FC-003, FC-004, FC-005, FC-010, FC-012, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-023, FC-027, FC-030, FC-031.

**How "holds" was checked.** The output under the spec was written by hand, and `scripts/format.sh` leaves it unchanged, so no later phase and no other rule works against it. All 28 rules RH6001 to RH6028 (`scripts/apply-fix.sh --diagnostics-only`, LF and CRLF) report nothing on it, so there is no FC-013 conflict.

**The token in front of the colon.** Every row below keeps its space today and holds without it:

```csharp
case (1, 2) :
case { } p when p! != null :
case int[] and [1, ..] :
case System.Collections.Generic.List<int> :
case string { Length: > 3 } :
case 'a' :
case "s" :
case -4 :
case (int)5 :
case nameof(M) :
case @int :
case not null :
case int n2 when (n2 > 0 ? true : false) :
@goto : { M(o, x, a); }
```

Also a `case` label whose last line is the closing `"""` of a raw string, and one whose condition continues on a second line (`and < 9 :`).

**Trivia in a gap** (the matrix applies; a cell is the gap in front of the colon):

| Cell | Input | Output under the spec | Existing test |
|---|---|---|---|
| none | `L: M(x);`, `L : M(x);`, `L<tab>: M(x);` | `L: M(x);` | none found |
| `/* */` on the line | `case 10 /* c */<tab>/* d */<tab>:`, `case 11 /**/ :` | `case 10 /* c */ /* d */:`, `case 11 /**/:` | `SwitchSectionBlockBehindCommentTests` pins today's output for one pattern label; its value changes |
| `/** */` on the line | `case 8  /** d */  :`, `S  /** d */  : M(a);` | `case 8 /** d */:`, `S /** d */: M(a);` | none found |
| `/* */` and `/** */` together (trailing and leading trivia) | `T /* c */  /** d */  : M(a);` | `T /* c */ /** d */: M(a);` | none found |
| comment on the colon's own line | `L` ⏎ `/* c */: M(a);`; `K` ⏎ `/** c */ : M(a);` | both kept, as today | none found |
| `//` that ends the line, touching the label | `case 3// three` ⏎ `:` | `case 3 // three` ⏎ `:`, as today | none found |
| `#pragma` in the gap | `X` ⏎ `#pragma warning disable` ⏎ `: M(a);` | kept, as today | none found |
| `#if` with disabled text | `#if FOO` ⏎ `W : M(a);` ⏎ `#endif` | disabled text kept, as today | none found |

**Further candidates for tests:**

- **A label inside an interpolation's lambda:** `$"{F(() => { goto R; R : return 1; })}"`. Under C# 10, the lambda stays on one line and the space is kept today as well.
- **Lines aligned behind the colon:** `U : _s = _s.Trim()` ⏎ `.Trim();`, and a lambda block (`V : Action f = () =>` ⏎ `{`). Both move one column to the left and are then stable.
- **A top-level statement's label:** `L : System.Console.WriteLine(1);`.
- **The maximum line length:** a label of 151 columns that ends in `) :` is wrapped today. The same label without the space has 150 columns and stays on one line. This is the change doc's claim about FMT-BREAK-077.
- **RH6025 stays as on `main`:** `case 1 /* c */:`, `case 3 /* c */ :`, and `L /* c */: M(x);` are not reported. `case 2/* c */:` and `K/* c */: M(x);` are, and the fix writes the space in front of the comment only. Pinned by `RH6025CommentsMustNotTouchCodeTokenTests.CommentNextToAColonOfALabelMayTouchIt` (touching forms), so no new test.
- **The other side:** the `:` of a conditional expression inside a label, and `{x :N2}`. The latter with a comment is pinned by `CommentTouchesCodeSpacingTests`.

**Not reached:** a label without its value (`case :`) is a syntax error; the CLI skips the file.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `HorizontalSpacingPhase` | must change: the gap in front of a label's colon |
| `Reihitsu.Core`, label and comment helpers | `CommentTouchUtilities.IsUsuallyTightInFront` names the label's colon for SHARED-TOUCH-003. The changed spec puts it under SHARED-TOUCH-002, whose owner in code is `TightTokenUtilities`. The results of `NeedsSpaceInFront` must stay |
| Comments in code that go stale (FC-031) | must change: the summaries of `LabelColonSpacingRule`, `LabelColonSpacingUtilities`, and `CommentTouchUtilities.IsUsuallyTightInFront` where they describe only the gap behind the colon or name the label's colon |
| Analyzers, RH6025 and RH6021 included | must stay |
| Code fixes and Fix All | no code changes; RH3202's output changes through the formatter, RH5417's and RH3208's stay |
| Rule pages | not involved: none describes the gap |
| Tests | one expected value changes (`SwitchSectionBlockBehindCommentTests`, the label `case int y when y > 5 /* g h */ :`). A search of the formatter, analyzer, Core, and CLI tests found no other formatted label with a space in front of its colon. `CommentNextToAColonOfALabelMayTouchIt` keeps its values, but its tag SHARED-TOUCH-003 and its summary ("the author decides") go stale |

## Refuse option

Keep the gap as written. It costs nothing, but the maintainer rejected it. The class is common code, not a rare one. The change itself is one more token pair for an existing rule, without a new mechanism. Declaring a shape unsupported is no option: it would delete no special case. No simpler option found.

## Output questions

_None._ Every output of the spec diff is a row of the answered batch or follows its reason.

One effect follows an unchanged requirement and is not listed in the change doc: a comment behind the colon that the author aligned by hand moves one column with the colon. `case 1 :    // one` becomes `case 1:    // one`, because the whitespace behind the colon is kept (FMT-SPACE-001). The sibling does the same today: `M(a );    // one` gives `M(a);    // one`.

## Question tables

_N/A._

## Internal choices

Mine:

- **FMT-SPACE-047, *Written on one line*:** it says that the other whitespace of a gap with a line break is kept, but does not say that a touching comment still gets its space there (`case 3// three` ⏎ `:` becomes `case 3 // three` ⏎ `:`). FMT-SPACE-001 and FMT-SPACE-046 decide it, and FMT-SPACE-042 states it in the same place. Recommendation: add a pointer to FMT-SPACE-046. Question 14: `no`, the output is the same either way.
- **The moving hand-aligned comment:** recommendation: one sentence under *Code that moves with the colon* in the change doc. Question 14: `no`, FMT-SPACE-001 decides the output.

The spec author's, question 14:

- **A new requirement instead of a clause in FMT-SPACE-042:** `no`. Same gaps, same outputs.
- **The label's colon from SHARED-TOUCH-003 to SHARED-TOUCH-002:** `no`. Both let the comment touch the colon, so RH6025 and FMT-SPACE-046 decide alike.
- **Place in the rule order:** `no`. No other rule decides a pair with a label's colon on the right today; if one did, the space would not be kept in the rows above.
- **`Code owners` unchanged:** `no`. Documentation only.
- **No rule page, no new non-goal:** `no`. No diagnostic changes, and RH6021's non-goal already leaves the label's colon out.

Question 12: FMT-SPACE-047 states its cause (the colon token that ends a label, on one line, whatever token is in front of it). The label kinds explain it and are complete. No list misses a member.

## Issue goals

_None to drop or change._ "The formatter then decides both gaps around the colon" holds for gaps on one line; a line break in front of the colon is kept, as the maintainer's answer covers.

## Architecture findings

_None._

## Follow-up candidates

- **New-rule candidate: a space in front of a label's colon is not reported.** `case 3 :` is clean under RH6001 to RH6028, and the formatter will change it. That is no conflict: the formatter may do more than the analyzers, and RH6021's non-goal leaves the construct out. Facts for the filter: it damages no user code; no corpus hit (`src/` and `thoenissen/Scruffy` searched); the maintainer did not ask for it. Recommendation: do not file it.
