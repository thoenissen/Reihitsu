Role: skeptic
Commit: a69307e6
Verdict: output question (#2145: proceed after question 11; #2144: proceed after questions 10, 11, 12)

How the rules were checked: they do not exist, so I put stand-ins into a throwaway copy of the repository outside it (deleted) and ran the copy's `scripts/apply-fix.sh`, `scripts/format.sh`, and `scripts/compile-fixture.sh`. The stand-ins are one analyzer per rule written from RH5117-001/-002 and RH5118-001, and one fix per rule that calls the existing `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the parts the spec names, with option 10A's guard for RH5118. "Stand-in" below means a result of those; it shows what the existing formatter writes under the specified construct and parts, not shipped code. Every fixture ran under LF and CRLF with the same status; the Fix All results come from a small program that calls the provider's `GetFixAllProvider()`, under LF only.

## thoenissen/Reihitsu#2145

### Premise

Real. A user's analyzer run and the CLI's formatter disagree in the direction P11 allows: the formatter splits the arms (FMT-BREAK-060), and no rule reports them; RH5206 names it as a non-goal. The construct is a different one from the braces RH5206 names, so a rule of its own is what P11 asks for.

- Stand-in, diagnostics only: `src/` (1,094 fixtures) 0, `tests/` (1,637) 0, `thoenissen/Scruffy` (1,062) 0. All three are formatted code, so this shows no conflict (FC-013) and no corpus evidence of the unformatted layout.
- After `scripts/format.sh` over 16 mixed fixtures, the stand-in reports only in the file the formatter refuses (FMT-UNSUP-021). A second format run changes nothing.

### Mechanism and candidates

_N/A_ (new rule).

### Breaking inputs

Classes that reach the change: FC-004, FC-005, FC-007, FC-008, FC-013, FC-020, FC-021, FC-022, FC-027, FC-046. No existing test covers RH5117; the formatter side is pinned by `SwitchExpressionArmLineStartTests`, and the interpolation boundary by the three `SwitchExpressionInside…Interpolation…` tests of RH5206.

| Input | Result (stand-in) |
|---|---|
| An arm whose later lines would land left of the statement: `return x switch { 1 => () =>⏎{ … }, _ => null };` | The arm is **formatted**, contrary to "keeps its own code": question 11 |
| Arms inside `#if`/`#else`/`#endif`, `#pragma` between arms, a `#pragma` between `switch` and `{` and in front of `}` | Fixed; directives and disabled text stay, disabled arms stay on one line. RH5117-004 has no example with a directive |
| Comment line above an arm behind a split line | Fixed; the formatter puts a blank line above the comment, as for RH5305 |
| `x switch // head⏎{ … }`, and `1 => 10, // one` on another line | Fixed, comment lines unchanged |
| `1 => 10 /* c */, 2 => 20`; `2 => 20, 3 => 30, // three`; `x /* g */ switch { … }` | Reported, no fix (SHARED-FIX-017) |
| `2 => // u⏎20` in a reported arm | Reported, no fix (SHARED-FIX-010, FMT-UNSUP-021) |
| `/* c */` between two arms in a hole of a multi-line raw string, which RH5104 does not report | Fix offered; the comment stays behind the comma of the first arm, as FMT-BREAK-060 has it |
| `1 => 2⏎, 3 => 4, _ => 5` | Only the third arm is reported; the fix also moves the comma |
| Governing expression over lines (`x⏎.ToString()⏎.Length switch { … }`; `P(a,⏎y) switch { … }`) | Fixed; the braces stand under the expression's first token |
| Two switch expressions on one line, `… && y switch { … }`; a chain `o switch { … } switch { … }` | Both fixed, also by one Fix All. The RH5206 fix fails on the chain (deferred entry `rh5206-two-switch-expressions-on-one-line.md`), so the fix must be found from the arm, and a test must pin it |
| `var x = o switch { 1 => $"{y switch { 1 => 2, _ => 3 }}", _ => "o" };` | See below |
| C# 10: `$@"{x switch { 1 => $"{x switch { … }}", _ => … }}"` | Outer reported and fixed, inner neither |
| Parents: expression body, `return`, declarator, argument, binary operand, `if` condition, hole | Fixed; the code around stays as written |

The nested-hole case: the inner diagnostic stands first in the document, so a Fix All fixes the inner one and then moves the outer arm. The inner braces start inside a string that spans lines and keep their column (FMT-PIPE-035, *The later lines of a part*), so they end 7 columns right of `{x`. RH5117 is silent afterwards, RH5206 reports the inner one (it reported it before as well), and formatting corrects it. No code is damaged; unchanged requirements give this output, so it is not a question. The implementation cannot be asked for aligned inner braces there.

Matrices: *Trivia in a gap* (gaps between arms, in front of `{` and `}`), *Parents of the handled node*, *Picking the last element* (one, two, three arms, with and without a trailing comma), *Cost on the analyzer path*. Cost: one Fix All over N arms on one line took 0.4 s for 83 arms (the largest in the corpus), 4 s for 800, 15 s for 1,600, 70 s for 3,200 (Debug, stand-in) — quadratic, because every arm has a diagnostic and each registers and formats the whole construct again. RH5303 has the same (deferred entry `fix-all-uncached-construct-guard-cost.md`, 12 s for 3,200 in Release); that entry's list of affected rules gains RH5117.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: new rule. RH5206 must stay |
| Code fix, Fix All | Must change: new. RH5206's fix must stay |
| Formatter phase | Must stay; it already gives the layout. No prediction: the fix reads the layout-only mode |
| `Reihitsu.Core` | Must stay. `StringInterpolationUtilities.IsInsideSingleLineInterpolation` already decides RH5117-002 |
| Specs, rule page, package README | Drafted; amendment A below |
| Tests | New; `FormatterTestsBase` test for the formatter side as for the neighbours |

### Refuse option

Not adding the rule leaves the gap P11 describes and costs nothing; adding it is one analyzer and one fix provider on existing helpers, no new mechanism. Withholding the fix for a class: only question 11's class is a candidate. Unsupported shape: a comment between two arms on one line needs no guard of its own (SHARED-FIX-017 withholds the fix), so declaring it would delete nothing. The class of arms sharing a line is not rare in unformatted code, but the corpus holds none.

### Output questions

Question 11 (below, under thoenissen/Reihitsu#2144) covers this rule too.

### Internal choices

- **Requested amendment A (RH5117-004).** The requirement and the change doc say that each arm keeps its code apart from joins; FMT-PIPE-035 states a further exception (*A part that cannot keep its lines*), and the `return` in question 11 shows it on ordinary code. Name the exception by reference, not by restating its trigger — the deferred entry `parameter-list-fixes-restate-kept-part-fallback.md` records that a restatement drifted —, with one example, as RH5102-003 has. The rule page's "the code inside each arm stays as written" needs the same care. Its content waits for question 11.
- **Requested amendment B (RH5117-004).** Add an example with a directive between arms; every other gap has one.
- A file with a syntax error: RH5117 reports, RH5118 does not. RH5206 and RH5114 set the precedent for RH5117; I recommend leaving it.
- The spec author's internal choices (governing expression as a part, comment above an arm): agreed; both give what the unchanged SHARED-FIX-006 and SHARED-FIX-013 give.

### Issue goals

- "Preferred Compliant Example": change. It puts the braces in the column of `return`; RH5206 reports exactly that code (run: 1 diagnostic, 5,16-10,10). The result aligns them under the governing expression (FMT-BREAK-008). Decided by unchanged requirements, so nothing visible is in question; the PR should name the difference.
- "a code fix that puts the arm on its own line": narrowed by answer 4A to the whole switch expression.

### Architecture findings

_None._

### Follow-up candidates

_None._ The cost above is a sighting for the existing deferred entry.

## thoenissen/Reihitsu#2144

### Premise

Real, on the same reasoning: FMT-BREAK-059 joins the parenthesis, RH5101, RH5102, RH5203, and RH5106 leave it out. The same three sweeps gave 0 diagnostics, and formatted fixtures give none outside the files the formatter refuses. Every parenthesized argument list has one of two node types; reflection over the Roslyn assembly in use finds as owners exactly those RH5118-001 names, so its list is complete and has a cause ("a parenthesized argument list, or that of an attribute").

### Mechanism and candidates

_N/A_ (new rule).

### Breaking inputs

Classes: FC-003, FC-004, FC-005, FC-007, FC-019, FC-020, FC-021, FC-022, FC-027, FC-046. No existing test covers RH5118; the formatter side is pinned by `ArgumentListClosingParenthesisJoinTests`.

| Input | Result (stand-in) |
|---|---|
| `f(1, x =>⏎{ … }⏎);` with the lambda's brace in the column of `f` | The lambda is **formatted**: question 11 |
| The same with one argument, `f(x =>⏎{ … }⏎);` | Code kept, only `)` moves |
| A comment, `#if`, `#pragma`, `/* */` over lines inside a lambda argument | Fixed, nothing lost, disabled text in its column — also where the lambda is formatted |
| The same with `var  z = options; // done` in a lambda that is formatted | No fix (SHARED-FIX-017: the comment's line changes) |
| `M(a +⏎// why⏎b⏎)`; `#region` inside a lambda argument | Reported, **no fix** (SHARED-FIX-010, FMT-UNSUP-011, FMT-UNSUP-023): contradicts RH5118-004, amendment C |
| Comment or directive in each gap: behind `(`, behind an argument, behind a comma, `#if` around an argument, around `, 3` | Reported and no fix, or not reported when it is in the gap in front of `)` |
| `M /* c */ (1,⏎2⏎);` | Fixed, the first line stays |
| `⏎) /* c */;` and `⏎); // sum` | No fix (SHARED-FIX-017) |
| Leading commas, blank lines between arguments, partly wrapped list | Laid out one argument per line; the blank line stays |
| Verbatim string, raw string, `$@"…{N(⏎)}"` as arguments; lists in holes of `$"`, `$@"`, `$"""` | Fixed; literals keep their value |
| `[A⏎(1,⏎2⏎)]`, attribute with a named argument | Fixed; `(` stays on its line |
| `nameof(M⏎)` | Reported: it is an invocation; `typeof(int⏎)` is not |
| Nested lists, both reported, inner one still multi-line | Fixed by single fixes and by one Fix All with the same result |
| `M(1⏎) > 2 && M(3,⏎4⏎)`; `x.A(1⏎).B(…)` | The list behind the moved `)` moves with it and is laid out by its own fix; where that list is not reported, its later lines stay (SHARED-FIX-006) and RH5203 can then report them. As for RH5101 and RH5106 today |

After the fixes, RH5101, RH5102, RH5203, and RH5205 report nothing in a list a fix laid out.

Matrices: *Trivia in a gap* (every gap of the list), *Parents of the handled node* (every owner above), *Picking the last element* (no, one, two, three arguments), *Cost on the analyzer path* (long list; deeply nested lists; the guard of 10A must not compare every trivia with every argument).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: new rule; RH5106's texts. RH5101, RH5102, RH5203 must stay |
| Code fix, Fix All | Must change: new. RH5106's fix must stay |
| Formatter phase | Must stay (question 12 A excepted). `FormatNodeInDocumentAsync` gets the attribute argument list as a new target; it works today |
| `Reihitsu.Core` | Must stay. `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` already decides the gap in front of `)`, and `ContainsUnjoinableTrivia` a single gap |
| Specs, rule page, package README, resources | Drafted; amendments A and C |
| Tests | New; RH5106's message is read from the resource, so no test text changes |

### Refuse option

- Not adding the rule: as for the other issue.
- Withhold the fix for every list with a comment or directive anywhere (10B): one call of the existing `LeadingAndInteriorContainsCommentOrDirective`, against a check of the gaps only (a loop over the list's own tokens, no new mechanism) for 10A. The class is not rare: a lambda with a comment in its body.
- Declare a shape unsupported: question 12, for the gap in front of `)`. The wider shape — a comment in any gap of a wrapped argument list — is no better option: it would refuse `M(1, // first⏎  2);`, which is common code, and the formatter guards for the other gaps serve parameter lists too, so they would stay.

### Output questions

**10** is the spec author's, on RH5118-004. I recommend A as well, with its sentence corrected before it is asked: "the comment moves with its argument unchanged" does not hold where question 11's class applies, and with A two kinds of comment inside an argument still withhold the fix, because the formatter refuses them. Show both sides:

```csharp
M(a +
  // why
  b
  {|RH5118:)|};
M(1,
  () =>
  {
      #region r
      Run();
      #endregion
  }
  {|RH5118:)|};
```

Reported, no fix, with A and with B. With A, the RH5101 and RH5102 fixes stay withheld for a list with a comment inside an argument, so such a list can have the RH5118 fix and not those.

**11 · RH5118 (new) · Closing parenthesis must be on line of last argument, and RH5117 (new) · Switch expression arms must be placed on separate lines — an argument or arm that cannot move as one piece**

Input:
```csharp
class C
{
    Func<int> N(Action<int, Action<int>> f, int a)
    {
        f(1, x =>
        {
            int  y = x;
            Run(y);
        }
        {|RH5118:)|};
        f(1,
            x =>
            {
                int  y = x;
                Run(y);
            }
            {|RH5118:)|};

        return a switch { 1 => () =>
        {
            int  y = a;
            return y;
        }, {|RH5117:_ => null|} };
    }
}
```

Before (`main`): neither rule exists. The fix of RH5102 (*Arguments should either all be on one line or each on its own line*) is offered for the first call and gives the first call of A.

After, A (recommended) — moved as one piece, the lambda of the first call and that of the arm would end up left of their statement, so their code is formatted; the lambda of the second call has room and keeps its code (`int  y`, no blank line):
```csharp
class C
{
    Func<int> N(Action<int, Action<int>> f, int a)
    {
        f(1,
          x =>
          {
              int y = x;

              Run(y);
          });
        f(1,
          x =>
          {
              int  y = x;
              Run(y);
          });

        return a switch
               {
                   1 => () =>
                        {
                            int y = a;

                            return y;
                        },
                   _ => null
               };
    }
}
```

After, B — no fix is offered for the first call and for the switch expression; the second call as in A.

Why A: this layout of a lambda is common, the other layout fixes already do the same, and without the fix the user gets a diagnostic on ordinary code to correct by hand.

For the lead: the fixture that was run also holds `using System;` and `void Run(int x) { }`, and compiles. Answers 4A and 7A say that the code of an arm and of an argument stays as written, and their questions did not show this input, while the unchanged FMT-PIPE-035 (*A part that cannot keep its lines*) and SHARED-FIX-013 give A. That is why I would not treat it as decided. The output of A was run (stand-in; for the first call also with the shipped RH5102 fix). B needs the column the formatter gives the arm or argument before the fix runs, a prediction (FC-044). With 10A, a comment in such a lambda is formatted with it: its text stays, a blank line can be inserted above it. RH5117-004, RH5118-003, both rule pages, and the change doc depend on the answer.

**12 · Formatter · a comment in front of the closing parenthesis of an argument list, on the line above it** (escalation 10; declaring a shape unsupported)

Input:
```csharp
M(1, // first
  2 // second
  );
M( // none
  );
```

Before (`main`): `reihitsu-format` keeps the code as it is.

After, A — the shape is declared unsupported: the input is unchanged, and the CLI reports, for example, `error: A.cs(6,13): unsupported syntax: a comment or directive in front of the closing parenthesis of an argument list. The file was left unchanged.`
No code fix that formats code holding such a call is offered any more, for example that of RH5403 or RH5404 around it.
It would be declared in a change of its own.

After, B (recommended) — not declared: as before.

The other side, with both options: `M(1, 2 /* second */);` on one line is formatted.

Why B: a comment behind the last argument is common where people put the parenthesis on its own line, and a whole file would be refused for it.
Special cases the shape would delete: the formatter's check that keeps such a parenthesis on its line, and the exception for it in the new rule.

For the lead: the shape is a comment, directive, or disabled text between the last token of the last argument, or the `(` of an empty list, and a `)` on a later line, for argument lists and attribute argument lists. It would delete the close-parenthesis condition in `AttachedPartLineStartRewriter.CanJoin`, the third paragraph of FMT-BREAK-059, and the SHARED-JOIN-001 clause of RH5118-001; SHARED-JOIN-001 itself stays for other rules. A would also touch answer 6A, which leaves the held parenthesis unreported. No hit in `src/` (1,068 files) or `thoenissen/Scruffy` (1,062). The policy's default for a rare shape is to declare; I depart from it because one condition is all it buys.

### Internal choices

- **Requested amendment C (RH5118-004).** "A comment, a directive, or disabled text inside an argument … MUST NOT withhold the fix" is false where the argument holds a shape the formatter refuses; the text excepts only SHARED-FIX-017. Its cause is that the list is the node the fix formats: state that the comment does not withhold the fix *under this requirement*, and that the conditions the shared code-fix spec states for every fix (SHARED-FIX-010 and SHARED-FIX-017 among them) apply in addition. Add SHARED-FIX-010 to `Uses` and one example, such as the `#region` above. No visible output changes: SHARED-FIX-010 is unchanged.
- **Amendment A applies to RH5118-003 as well**, with its rule page's last sentence and the change doc's *The fixes lay out the construct and keep the code of its parts*.
- "A comment behind the closing parenthesis … MUST NOT withhold the fix either": the reported `)` always changes its line, so for a comment RH5104 reports, SHARED-FIX-017 always withholds it. The sentence is not wrong but promises little; I recommend dropping that half.
- No report in a file with a syntax error: agreed, as RH5106.

### Issue goals

- "RH5106's title": its open question is answered (8A).
- "a Fix All code fix that moves it behind the last argument": widened by answer 7A to the list's layout. No goal to drop.

### Architecture findings

- RH5101 and RH5102 each hold a private copy of "the parts of an argument list" and of the fix guard (deferred entry `argument-list-parts-and-guard-copies.md`); the RH5118 fix needs the same parts and would be a third copy. The place that has one owner for parameter lists is `ConstructPartsCodeFixUtilities`. With 10A, the guards differ on purpose, the parts do not. An adjacent cleanup by `findings.md`, *Scope*, whose entry the run would then delete or reduce.

### Follow-up candidates

- **RH5101 and RH5102 withhold their fix for a comment inside an argument** (RH5101-004, RH5102-004). If 10A is chosen, its reason — a comment in a lambda's body is common code and moves with the lambda — fits them too. Input `f(1, x =>⏎{⏎// note⏎Run(x);⏎});`: RH5102 reports, no fix; the other reading offers the fix. It damages no user code; no corpus hit. A question about two unchanged rules, not part of this run.

## Whole run

- No intended fix, suspected cause, or hoped-for verdict was in the prompt.
- Not run: the spec author's own examples again, beyond those the fixtures above repeat.
