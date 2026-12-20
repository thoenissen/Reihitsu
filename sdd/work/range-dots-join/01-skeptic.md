Role: skeptic
Commit: 501ce49db01482b89a873569ae51edb2c5c01cf9
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue text does: it says the fix belongs in the shared predicate and names a cleanup. I treated both as proposals (see *Issue goals*).

All fixtures were run from `/tmp/rdj/...`, outside the repository, and deleted afterwards. Commands were run from the repository root with `SQUAD_ROLE=skeptic REIHITSU_TIMING_LOG=...`.

## Premise

**The issue is real, and a caller reaches it. The issue also understates its reach.**

### 1. Formatter, through the CLI (the reported case)

The issue's input parses: it has no syntax error, only CS0029 (`Range` to `Index`). So `reihitsu-format` formats it.

```csharp
class C
{
    void M(int[] a)
    {
        var q = a[1 ..
            ..2];
        var r = a[..
            ..];
    }
}
```

- `scripts/compile-fixture.sh` reports `Issue.cs(6,13): error CS0029` and `Issue.cs(8,13): error CS0029`, and no parse error.
- The first `scripts/format.sh` run writes `var q = a[1....2];` and `var r = a[....];`.
- The second run reports `Formatted 0 of 2 file(s). Skipped 1 file(s) with syntax errors.`
- `scripts/trace.sh --passes 1` shows that `LineBreakPhase` writes `a[1 ....2]`. `HorizontalSpacingPhase` then tightens this to `a[1....2]`.

This breaks two requirements:
- **FMT-PIPE-021:** every phase returns a tree whose text parses back with no syntax error.
- **FMT-SPACE-040:** its Why already states that range-in-range inputs do not compile but still reach the formatter, because the formatter refuses only syntax errors.

### 2. RH3002 code fix, on code that compiles (not named by the issue)

`RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement` asks the same predicate for the gap in front of the removed `(`. The input below compiles: `scripts/compile-fixture.sh` gives `compiles`. The extension `GetEnumerator` on `Range` is the known "foreach over a range" idiom.

```csharp
using System;
using System.Collections.Generic;

static class RangeExtensions
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C3
{
    int[] A()
    {
        int[] a = [1, ..(..5)];
        return a;
    }
}
```

`scripts/apply-fix.sh RH3002 <dir>` gives `invalid-result` under LF and CRLF, with `-        int[] a = [1, ..(..5)];` / `+        int[] a = [1, ....5];`. These fail the same way:
- `return [..(..5)];` becomes `return [....5];`
- `int[] b = [..(..)];` becomes `int[] b = [....];`

The diagnostic itself is correct, because the parentheses are unnecessary. `--diagnostics-only` reports `(..5)`.

This breaks SHARED-FIX-003: the result has a compile error the code did not have.

### Lexer evidence

`scripts/compile-fixture.sh` on `var q = a[1....2];` reports `CS8635: Unexpected character sequence '...'` at (5,20), and `CS0029` at (5,22). So the parser still builds `1..(..2)`: the lexer produces the same two `..` tokens and attaches CS8635.

For `..` + `.5`, the predicate already answers "merge":
- The join gives `a[1.. .5]`.
- The RH3002 fix gives `[.. .5]` for `[..(.5)]`.

### No regression claimed

`git log` shows the predicate came in with e1ce263.

## Mechanism and candidates

**Mechanism.** `TokenSeparationUtilities.WouldMergeIntoOneToken(string, string)` compares only the kinds and texts that `SyntaxFactory.ParseTokens` yields for each part and for the concatenation. Concatenating `..` and `..` yields the same two tokens, but the lexer reports CS8635 on them. So any pair whose concatenation lexes to the same tokens plus a lexer error is answered "no merge", and the caller writes the tokens adjacent.

**Dispatch.** These are the callers of the predicate (found with `rg WouldMergeIntoOneToken src`):

| Caller | Pair it asks about | Reaches the defect? |
|---|---|---|
| `LineBreakTriviaUtilities.CreateJoinSeparator`, used by every join of `LineBreakPhase` (FMT-BREAK-031) | any joined pair | yes |
| `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement`, left side | previous token + replacement's first token | yes |
| `RH3002...CreateReplacement`, right side | replacement's last token + next token | no reached member found (see below) |
| `ExpressionBodyToBlockConverter` | `return` + the first token of the expression | no: the left token is always `return`, never `..` |

**Token pairs.** Which pairs can lex to the same two tokens with CS8635? The left token must end in `.` and the right token must start with `.`:
- Left token ending in `.` in parse-valid code: `DotDotToken` only, as a range operator, a spread element, or a slice pattern.
- Right token starting with `.`: `DotDotToken` of a range without a left operand, or a real literal such as `.5`.
- `..` + `.5` already answers "merge" (observed). So the failing pair is `..` + `..`.

### Breaking cells

Axes: caller, the left `..`'s parent, the right token, and the parent of the joined range.

| # | Cell | Today | Holds? |
|---|---|---|---|
| 1 | Join: range `..` + inner prefix range `..`, element-access argument. `a[1 ..⏎..2]`, `a[..⏎..]`, `a[1 ..⏎..]` | `a[1....2]`, `a[....]`, `a[1....]` | **fails** |
| 2 | Same, conditional element access `a?[1 ..⏎..2]` | `a?[1....2]` | **fails** |
| 3 | Same, invocation argument `N(1 ..⏎..2)` | `N(1....2)` | **fails** |
| 4 | Same pair outside a list element: `var e = 1 ..⏎..2;` and `return ..⏎..;` | break kept, no join | holds; separator not reached |
| 5 | Join: range `..` + `.5`. `a[1 ..⏎.5]` | `a[1.. .5]` | holds (FC-003 neighbour) |
| 6 | Join, comment in the gap: `a[1 .. /* c */⏎..2]`, `a[1 .. // c⏎..2]`, `a[1 ..⏎/* c */ ..2]` | break kept | holds; separator not reached |
| 7 | Spread `..` + range `..` across a line break: `[..⏎..5]` in a declaration, an argument, a return, and after another element | element laid out on its own lines, break kept (compiles) | holds; no join |
| 8 | Spread `..` + `.5`, slice `s is [..⏎.5]` and `s is [1, ..⏎.5]` (custom `Slice` returning `double`, compiles) | break kept | holds; no join |
| 9 | RH3002, spread `..` + `(..5)`. `[..(..5)]`, `[1, ..(..5)]`, `return [..(..5)];`, `[..(..)]` | `[....5]` etc., `invalid-result` | **fails** (compiles before the fix) |
| 10 | RH3002, spread `..` + `(.5)`, with an extension `GetEnumerator(this double)` | `[.. .5]`, `fixed` | holds |
| 11 | RH3002, range `..` + `(..2)`: `a[1..(..2)]`; and `a[(1..)..2]` for the right side | `no-diagnostic` | not reached |
| 12 | RH3002, slice `s is [..(.5)]` | `no-diagnostic` (a parenthesized pattern, not an expression) | not reached |

Cells 1–4 were run with `scripts/format.sh` (the issue file, `/tmp/rdj/members/M.cs`, and `/tmp/rdj/par/P.cs`). Cell 6 was run with `scripts/trace.sh`. Cells 7–8 were run with `scripts/format.sh` on a fixture that compiles. Cells 9–12 were run with `scripts/apply-fix.sh RH3002`, under LF and CRLF.

## Breaking inputs

### Failure classes

- **FC-016:** a sibling caller. The RH3002 fix shares the defect and is not named by the issue.
- **FC-027:** parents. Element access, conditional element access, and argument all fail. Equals-value and return do not join.
- **FC-003:** both sides of the boundary. `..` + `..` fails, `..` + `.5` holds.
- **FC-015:** private copies. See *Architecture findings*.
- **FC-019 / FC-004:** a comment in the gap. Cell 6 keeps the break, so the separator is never asked.
- **FC-017:** LF and CRLF, and a second pass.
- **FC-034:** the reported shape itself must be the reproduction.
- **FC-007 / FC-008:** an RH3002 Fix All over two such pairs.
- **FC-032:** RH3002's analyzer re-parses `CreateReplacement`'s result before it reports. The diagnostic on `(..5)` must stay reported once the replacement carries a space.

### Matrices

- *Trivia in a gap:* applies to the joined gap. Its comment cells keep the break today (cell 6), so the predicate is consulted only in the no-trivia cell.
- *Both sides of a removed token:* applies to RH3002's removed parentheses. The predicate is consulted only when the `(` has no leading trivia and the previous token has no trailing trivia (`CreateReplacement`). Every trivia cell is decided by code the run does not change, and the existing RH3002 tests pin it.
- *Parents of the handled node:* rows 1–4 above.

### Inputs to cover, with expected values from unchanged requirements

**1. Formatter, the issue's own input (cell 1):**
- `a[1 ..⏎..2]` → `a[1.. ..2]`
- `a[..⏎..]` → `a[.. ..]`
- `a[1 ..⏎..]` → `a[1.. ..]`

These hold under LF and CRLF, and a second pass leaves them unchanged. The values follow from:
- FMT-BREAK-015: the wrap inside an argument-list element is joined.
- FMT-BREAK-031: the join writes one space where the pair would not read back.
- FMT-SPACE-040's own examples: `a[1 .. ..2]` becomes `a[1.. ..2]`, `arr[.. ..]` stays, and `arr[i .. ..]` becomes `arr[i.. ..]`.

Existing tests: none found with a line break. `RangeOperatorSpacingTests` (lines 239–276) pins only the one-line forms.

**2. Formatter, cells 2–3:** `a?[1 ..⏎..2]` → `a?[1.. ..2]`, and `N(1 ..⏎..2)` → `N(1.. ..2)`. Existing tests: none found.

**3. Join separator, the unit at the shared level:** `..` + `..` needs a space, and `..` + `.5` needs one too (FC-003 neighbour). Existing tests: none found. `LineBreakTriviaUtilitiesTests.JoinGapsWritesSpaceWhereTokensWouldMerge` covers only `int`+`x`. No test file for `TokenSeparationUtilities` exists in `tests/Reihitsu.Core.Test`.

**4. RH3002 code fix (cell 9):**
- `[..(..5)]` → `[.. ..5]`
- `[1, ..(..5)]` → `[1, .. ..5]`
- `[..(..)]` → `[.. ..]`

The test source needs the `Range` `GetEnumerator` extension shown above so that it compiles. Add a Fix All scenario with two such pairs in one document. The diagnostic stays at `(..5)`. Existing tests: none found (`rg '\.\.\(\.\.' tests` finds nothing).

**5. RH3002 neighbour (cell 10):** `[..(.5)]` → `[.. .5]`. Existing tests: none found. It holds today; add it only as the boundary of item 4.

**Not needed:** cells 4, 6, 7, 8, 11, 12. They do not reach the separator, or RH3002 does not report them. I list them so the auditor does not re-derive them. The one-line spacing cases are already pinned by `RangeOperatorSpacingTests`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` `TokenSeparationUtilities` | must change. It is the shared decision that both reached callers ask. Its XML summary describes `..` as composed by the parser; FC-031 applies to it. |
| Formatter `LineBreakPhase` (`LineBreakTriviaUtilities.CreateJoinSeparator`) | must stay as code; its output changes through the shared predicate |
| Formatter `HorizontalSpacingPhase` (`RangeOperatorSpacingRule`) | must stay. It already keeps the dot gap (FMT-SPACE-040). See *Architecture findings*. |
| Formatter `StructuralTransformPhase` (`ExpressionBodyToBlockConverter`) | must stay (not reached: left token is `return`) |
| RH3002 analyzer | must stay: the diagnostic on `(..5)` is still reported |
| RH3002 code fix and Fix All | output changes through the shared predicate (`CreateReplacement` lives in the analyzer class); no code of their own changes |
| Rule doc `documentation/rules/RH3002.md` | not involved |
| CLI | not involved (it reaches the formatter unchanged) |
| Specs | see *Internal choices* (wording) |
| `Reihitsu.Tooling` `TriviaFreeMinifier` | not in the issue; same defect (see *Architecture findings*) |
| Tests | must change: Core unit tests, a formatter regression test, an RH3002 code-fix test |

## Refuse option

**Formatter: leave the construct as written.** Keep the line break where the pair would glue into a lexer error. This needs a guard in the join path that knows the same fact the predicate should know: either a second copy of the decision (FC-015), or a call to the same corrected predicate plus a new branch. It costs more than the requested change. It would also contradict FMT-BREAK-015 and FMT-BREAK-031, which join this gap and write a space. The class is rare: it only exists in code that does not compile.

**RH3002: withhold the fix** for a spread whose operand is a parenthesized prefix range. That is again a guard of its own on top of the same fact, and it is rare: it needs an extension `GetEnumerator` on `Range`.

**The requested change** corrects one shared predicate of a few lines, with no new type and no new mechanism. That one correction fixes both callers. Every other refusal costs more.

**Declaring the shape unsupported** (a `..` token directly followed by a `..` token) is not an option under `sdd/policy.md`, *Special cases do not grow the source*:
- the change adds no special case to replace;
- declaring would delete nothing. `RangeOperatorSpacingRule`'s dot check is still needed for the one-line spread `[.. ..5]`, which compiles, and RH3002's fix does not go through the formatter's precheck;
- "a shape that deletes nothing is not declared."

**Other simpler option:** _None._ No helper in `src/Reihitsu.Core` already makes this decision correctly. `RangeOperatorSpacingRule.TouchesWithADot` is formatter-internal and limited to range operators.

## Output questions

_None._ Unchanged requirements decide every visible output of the failing cells:
- the formatter output, by FMT-BREAK-015 and FMT-BREAK-031 together with FMT-SPACE-040's examples, and FMT-PIPE-021;
- the RH3002 fix result `[.. ..5]`, by RH3002-008's purpose (a space where nothing separates the content from a token it would run into) together with SHARED-FIX-003.

RH3002 has one alternative, withholding the fix. That is a local refusal of a rare class, which `maintainer.md` says is not an output question. I recommend the space: it needs no RH3002-specific code.

## Internal choices

1. **Spec wording.** Two statements list the merge outcomes instead of stating their cause (question 12):
   - FMT-BREAK-031: "would read as one token, as another pair of tokens, or as the start of a comment".
   - RH3002-008: "would otherwise be read as one token".

   `....` fits neither literally: it lexes to the same two tokens plus CS8635. FMT-PIPE-021 already demands the space for the formatter, and SHARED-FIX-003 demands it, or a withheld fix, for RH3002. So neither is a spec bug. I recommend that the spec author add the cause, "or the lexer reports an error for the pair written together", with the `..` `..` example to FMT-BREAK-031, and the same cause to RH3002-008. Then the requirement names the cell the tests pin. The alternative is no spec change, relying on FMT-PIPE-021 and SHARED-FIX-003. That is cheaper, but the tests would then tag a requirement whose statement does not show the case.

2. **Scope of the changed answer.** If the predicate's answer changes for every pair whose concatenation carries a lexer error, then for any such pair the current output already has a syntax error. So a changed answer can only change output that is broken today (FMT-PIPE-021). This is reasoning, not an enumeration of every such pair. The auditor should confirm that no existing test's expected value changes.

## Issue goals

The issue is `agent-filed`. Its goals:

- **"Expected `a[1 .. ..2]` and `a[.. ..]`":** change the first example to `a[1.. ..2]`. The whole pipeline applies FMT-SPACE-040 after the join, and that requirement's own example gives `a[1.. ..2]`. This puts no visible output in question, because an unchanged requirement decides it.
- **"or leaves the line break":** drop it. FMT-BREAK-015 joins the gap and FMT-BREAK-031 writes the space. Keeping the break would be a different visible output that no requirement asks for.
- **"The fix is in the shared predicate":** a prescribed solution. I neither endorse nor reject it as an implementation. The facts are that both reached callers share the decision there, and that the RH3002 fix is a second failing caller the issue does not list as failing.
- **"`RangeOperatorSpacingRule`'s own dot check is a cleanup candidate":** not a goal of this bug. It is a cleanup, handled under `findings.md` (see below), and does not belong in the issue's done state.
- **Severity:**
  - For the formatter, the issue is right that only non-compiling input reaches it.
  - It is incomplete for RH3002, where code that compiles is damaged: the fix result does not parse.
  - Both cells damage user code, so the run's scope does not depend on a corpus hit. `rg` over `src/` finds none; Scruffy was not checked.

## Architecture findings

**Components:** the `Reihitsu.Core` predicate `TokenSeparationUtilities.WouldMergeIntoOneToken`, and two private copies:
- `RangeOperatorSpacingRule.TouchesWithADot` (formatter). It is correct today. It differs in form: it leaves the gap undecided, while the predicate gives a minimal separator. I found no parse-valid input where their visible outputs differ, because an author's 0-space `....` is already a syntax error.
- `TriviaFreeMinifier.IsLexedApart` (`Reihitsu.Tooling`). It has the same blind spot: it compares only the token count, the texts, and trivia.

**Shared decision:** whether two tokens written together read back as exactly those two tokens without a lexer error.

**Input that shows it:** the cells under *Breaking inputs*. For the tooling copy, `scripts/trivia-free.sh` on a fixture holding `int[] b = [.. ..5];` (with the `Range` extension) reports `invalid output: 1` and `Double.cs (written file: the output does not parse to the same tokens)`. The fixture formats unchanged, so the minifier's `[....5]` is the likely source. I did not trace it further.

## Follow-up candidates

1. **Tooling defect (process, tooling, and script follow-ups are not filtered).** `TriviaFreeMinifier.IsLexedApart` treats `..` + `..` as lexed apart, so the trivia-free measurement reports a file holding `[.. ..5]` as invalid output.
   - It damages user code: no, it is a measurement tool.
   - Corpus file: no corpus hit in `src/`; Scruffy was not checked.
   - The lead decides whether it is an adjacent fix of this run or a follow-up. It is the same decision, as a private copy (FC-015).
2. **Cleanup, for the deferred register under `findings.md`, *Cleanups are not follow-up issues*:** `RangeOperatorSpacingRule.TouchesWithADot` restates the merge decision for range operators. Once the shared predicate is correct, it can ask the predicate. It damages no user code today.
