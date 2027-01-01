Role: skeptic
Commit: 3140730
Verdict: proceed

Two things have to enter the draft before the tests are written: the Fix All of RH5301 (*Mechanism and candidates*, finding 1) and diagnostics that move, which the change doc does not list (finding 2). Neither is an output question. Question 9 of `00-lead.md` has new evidence under *Output questions*.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

**How it was checked.** Behavior of `main` comes from `scripts/apply-fix.sh` and `scripts/format.sh` on this branch, whose production code equals `origin/main`. "Trial" means a throwaway implementation of the draft (about 70 lines in RH5301, RH5304, the RH5301 fix, and `InitializerLayoutAnalysisUtilities`) in a clone outside the repository, now deleted, because no script runs one Fix All and no script runs a rule that is not built. It shows that the draft is consistent and converges. It is no source for expected values: take those from the specs (FC-035).

- All 80 class-level `csharp` blocks of RH5301, RH5303, RH5304, SHARED-INIT, and the change doc: the trial reports exactly the marked spans, apart from the first SHARED-INIT-003 block, which needs C# 10.
- The 278 existing tests of RH5301, RH5303, and RH5304 pass with the trial, so no existing expected value changes.

## thoenissen/Reihitsu#1271

### Premise

Real. The CLI user reaches it through the analyzer package, and each fix through `FormatNodeInDocumentAsync`. The cause is in the code: `OnObjectInitializerExpression` of RH5301 and of RH5304 switches on `ObjectCreationExpressionSyntax` and `ImplicitObjectCreationExpressionSyntax` only, so an initializer whose parent is an `AssignmentExpressionSyntax` is never looked at. Instance 2 has a second cause: `InitializerLayoutAnalysisUtilities.IsAlignedAt` compares columns and never looks at what stands in front of the token.

The link to #1244 is wrong, as the spec author says: the recursion needs a shape the parser refuses.

### Mechanism and candidates

Mechanism: the rules dispatch on the parent of an object initializer and accept one parent kind, and they judge a token by its column alone. Dispatch type: the parent of `SyntaxKind.ObjectInitializerExpression`.

| Parent | Judged by the draft |
|---|---|
| `new T { }`, `new T(…) { }`, `new() { }` | yes, as today |
| an assignment to a member or to an index, in an object initializer, at any depth | yes, new |
| `with { … }` | not this kind (`WithInitializerExpression`); a non-goal |

Complete: the parser gives `ObjectInitializerExpression` no other parent.

**Finding 1 — One Fix All of RH5301 does not correct everything (FC-008, SHARED-FIX-002).** The RH5301 provider uses `WellKnownFixAllProviders.BatchFixer`. It applies the fixes by start position and drops a fix that overlaps an earlier one. A misplaced member's fix lays out the whole container, so a diagnostic inside an earlier member makes the batch drop it, and the misplaced member stays reported. This fails on `main` today, and the change makes it common, because every `Inner = {` block becomes such an earlier diagnostic.

Fails on `main` (run as one Fix All in a test: `Expected '1' iterations but found '2' iterations`):

```csharp
var a = new C
        {
            Inner = {|RH5301:new C
            {
                P = 1
            }|},
          {|RH5301:Q = 2|}
        };
```

The class: one diagnostic's fix target holds the other diagnostic.

| Member | Batch fixer | `DocumentOrderFixAllProvider` |
|---|---|---|
| `Inner = new C` with wrong braces, then a misplaced `Q` (above, `main`) | fails | holds |
| `Inner = {` with a wrong closing brace, then a misplaced `Q` | fails | holds |
| the same, with `Q = 2` behind `},` on the closing brace's line | fails | holds |
| outer creation wrong, inner assignment wrong, every indentation tried, also two levels | holds | holds |
| outer creation wrong, inner block already in its final columns | holds | holds |
| outer assignment wrong, inner assignment wrong | holds | holds |
| misplaced assignment holding a misplaced member | holds | holds |
| two misplaced members of one initializer | holds | holds |
| a creation with two wrapped assignments that share a line | holds | holds |

SHARED-FIX-002 decides the output, so nothing is asked. RH5303, RH5304, and RH5111 already use `DocumentOrderFixAllProvider`, which hands the diagnostic's properties on. The implementer has to use it for RH5301. Its cost for thousands of diagnostics in one construct is known and in the deferred register.

**Finding 2 — Some diagnostics move, and the change doc does not say so.** Entries 3 and 4 list only code that no rule reports today. Where a brace stands in its column behind an element left of it, `main` reports the element, and the draft reports the construct, because the closing brace is now out of place:

```csharp
var a = new C
        {
  P = 1 };
var b = new List<int>
        {
            1,
  2     };
var c = new Dictionary<int, int>
        {
            {
      3,4   }
        };
```

| | `main` | Draft |
|---|---|---|
| `a` | RH5301 on `P = 1` | RH5301 on `new C { … }` |
| `b` | RH5303 on `2` | RH5303 on `new List<int> { … }` |
| `c` | RH5303 on `3` | RH5303 on `{ 3,4 }` |

(`a` and `c` need their closing brace exactly in the column of the opening one; `P` and `3` may stand anywhere left of their own column.) Answers 5A and 6A ("a closing brace behind such code is reported too, on the whole creation or assignment") and the unchanged RH5303-004 give exactly one output each, so this is no question. `sdd/README.md` asks that the change doc list it: one entry with these three inputs.

Otherwise the removed line conditions of RH5303-002, RH5304-002, and SHARED-INIT-002 are fully covered by SHARED-INIT-001: an element on the line of a brace or of an earlier element always has a token in front of it or makes the closing brace stand behind it.

### Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-008, FC-013, FC-015, FC-020, FC-021, FC-022, FC-027, FC-030, FC-043, FC-046.

**Formatter output is not reported (FC-013, and the matrix for the anchor token).** The output of `scripts/format.sh` for 34 fixtures, two passes, stable, was checked for the four rules on `main` and with the trial: no diagnostic on a formatted file. Contexts: argument, chained call, `return`, arrow, field, property, lambda, `for` header (all three parts), `if`/`while`/`lock`/`foreach`, non-verbatim, verbatim, and raw interpolation, conditional, array, collection expression, anonymous object, switch arm, query, constructor initializer, complex element, index keys that span lines, nine levels, raw and verbatim strings, comments, `#if`, `#pragma`. The one file the formatter refuses (`#region` inside a member) is reported, which is right.

Candidates for the test implementer. "Existing" names a test that already pins the value.

| # | Input | Expected by | Existing |
|---|---|---|---|
| 1 | The three Fix All members that fail in finding 1; each as one Fix All | SHARED-FIX-002 | `GetFixAllScenario` of the RH5301 tests pins only outer-then-inner |
| 2 | `a`, `b`, `c` of finding 2 | RH5301-003, RH5303-004 | none found |
| 3 | A closing brace, and a member, in their columns behind the last line of a verbatim string (below) | SHARED-INIT-001 | none found |
| 4 | A member behind only the end of a comment (`P = 1, /* one⏎two */ Q = 2`) in its column, and out of it | SHARED-INIT-001, second example | `VerifyMemberBehindFurtherComment…` are about leading trivia, not this |
| 5 | Kind of initializer (empty, members, index entries) x target (member, index) x wrong part (closing brace, member) | RH5301-001, RH5301-002 | none found |
| 6 | Opening brace: on the `=` line; below the `=`; behind `/* c */`; below a `#pragma` or an `#if` group | RH5301-001 | none found |
| 7 | One line: on the `=` line, below the `=`, and `{` and `}` on two lines with all members on the first | RH5301-005 | none found |
| 8 | A misplaced assignment: one-line initializer; correct braces; wrong braces; wrong braces while the outer braces are wrong too | RH5301-003 | none found |
| 9 | Two, three levels, where only the innermost is wrong, and where only the middle one is | RH5301-001 | none found |
| 10 | RH5304 inside `Inner = {`, inside `[1] = {`, and the target an index at depth 2 (`[0] = { [0] = {⏎1⏎} }`) | RH5304-001, RH5304-002 | first level only |
| 11 | Trivia in each gap the fix lays out (between `=` and `{`, behind `{`, above and in front of a member, in front of and behind a comma, in front of and behind `}`): `//`, `/* */`, `/** */`, `///`, `#pragma`, `#if`, `#region`, LF and CRLF | RH5301-004, SHARED-FIX-010, SHARED-FIX-017 | for an object creation only |
| 12 | Member values that span lines: lambda block, raw string, verbatim string, wrapped call, nested creation | RH5301-004 | none found |
| 13 | C# 10 and earlier inside `$"{…}"`: a one-line assigned initializer is not reported | RH5301-005, SHARED-INIT-003 | `NestedAndIndexerInitializersInsideANonVerbatimInterpolationAreNotReportedBeforeCSharp11` |
| 14 | Deep nesting (250 levels, all misaligned) as the deep end of the cost matrix | FC-046 | none found |

Row 3, not reported on `main`; the creation in `a` and `P = 1` in `b` are reported afterwards:

```csharp
class C
{
    string S { get; set; }
    int P { get; set; }

    void M()
    {
        var a = new C
                {
                    S = @"a
  b"            };
        var b = new C
                {
                    S = @"a
  b",               P = 1
                };
    }
}
```

Observed with the trial, LF and CRLF, 39 fixtures for rows 6 to 12: every offered fix ends the diagnostic, no result fails to compile, and no comment, directive, or literal is lost. The fix is withheld for a line that has to be split and carries a comment (`Inner = { P = 1, // one`, `Inner = { /* x */ P = 1,`), for `/* x */ Inner = { P = 1,⏎Q = 2⏎}`, for a comment or an `#if` group between `=` and `{`, for `#region` inside the block, for a comma-first line below `// one`, and for a tab in the indentation. All of these are what the same code gets behind `new`. It is offered for ordinary comments: `Inner = { // why`, `P = 1, // one`, own-line comments, and a comment behind `}`. Row 14: reporting both endings took 5 s in all, tool start included, and the fix converged.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5301 analyzer | must change |
| RH5303 analyzer | changes through the shared check; its own line conditions go |
| RH5304 analyzer | must change |
| `InitializerLayoutAnalysisUtilities` | must change (first code on the line) |
| RH5301 code fix | must change: the target can be an assignment |
| RH5301 Fix All | must change (finding 1) |
| RH5303, RH5304 code fixes and their Fix All | must stay; the RH5304 fix already takes any assignment inside an initializer |
| RH5111 | must stay |
| Formatter, CLI | must stay |
| `Reihitsu.Core` | not involved |
| Rule pages | RH5301 changed; RH5303 and RH5304 stay |

### Refuse option

Leaving the nested initializers unreported costs nothing and contradicts answers 1A to 6A and #1211 and #1214, so it is out. Reporting without a fix would save about 15 lines in the code fix and lose the fix for common code. The class is not rare. No shape is worth declaring unsupported: the change needs no special case for one. No narrower change gives the answered output.

### Output questions

None new. Evidence on the open ones:

- **Question 9 (comma-first).** `main` already reports the two usual comma-first layouts. Only the third one, with the comma hanging two columns left, is silent today, and it is the only one question 9 decides. Reporting it removes an exception rather than adding a burden on the style, which supports following 5A and 6A. The question should show all three:

```csharp
var a = new C
        {
            P = 1
            , Q = 2
        };
var b = new C
        {
              P = 1
            , Q = 2
        };
var c = new C
        {
            P = 1
          , Q = 2
        };
```

| | `main` | 5A as drafted | `c` left as today |
|---|---|---|---|
| `a` | RH5301 on `Q = 2` | the same | the same |
| `b` | RH5301 on `P = 1` and on `Q = 2` | the same | the same |
| `c` | not reported | RH5301 on `Q = 2` | not reported |

  RH5303 treats `1⏎, 2` the same way: reported on `main` with the comma in the element column, silent with the element in it. Where a `//` comment ends the line above the comma (`P = 1 // one⏎, Q = 2`), the diagnostic has no fix, today and afterwards.
- **Question 7.** The recommended A is consistent; nothing found against it. Its neighbour, `Inner = new C { … }` misplaced with misplaced braces, gets two diagnostics on two different spans today and keeps them.
- **Question 8.** Under A, the fix also joins a wrapped call inside a member (`P = int.Parse(⏎"1")` becomes `P = int.Parse("1")`), as it does behind `new` today. The question's example shows only the spacing of `1+2`.

### Internal choices

- **Which helper decides "first code on the line".** Neither ready-made helper fits. `SyntaxTokenPositionUtilities.IsFirstOnLine` does not count a line break inside a comment, so it would report `Q = 2` in the second example of the new SHARED-INIT-001 text. `SharesLineWithTokenInFront` compares the start line of the token in front, so it misses the verbatim string of row 3. The requirement says where the token in front *ends*. Recommended: one check in `IsAlignedAt`, which all three rules already use; no second copy in a rule.
- **How the fix knows its target.** A misplaced assignment and an assignment with a misplaced brace are reported on the same span, and RH5301-004 gives them different targets. Recommended: the analyzer passes the reason with the diagnostic (a property). Alternative: the fix computes the analyzer's decision again, a second owner of it (FC-015).
- **RH5301-001 wording.** "An object creation whose braces both start at the column of `new` MUST NOT be reported" can be read against the new point of SHARED-INIT-001. RH5303-001 got the clause "and so is a brace behind other code on its line"; RH5301-001 should get it too.
- **Boundaries stated as lists (question 12).** None to restate. The assigned initializer, "other code", and the two line conditions are stated by their cause; the lists beside them are illustrations. The list of `new` forms is complete.

### Issue goals

- "#1244 … can close with this issue": drop the reason, keep the cleanup (decision 3). Nothing visible.
- "Done when … each input has a regression test": keep.
- "a fix where the fix is safe": keep; SHARED-FIX-010 and SHARED-FIX-017 already say so.

### Architecture findings

None today. The fix target above becomes one if the code fix recomputes the analyzer's decision.

### Follow-up candidates

_None._ The Fix All defect on `main` (finding 1) is in a component the run changes, and the change depends on it, so it belongs to the run.

## thoenissen/Reihitsu#2052

### Premise

Real, and in mechanism the same defect as #1271: all three shapes are `ObjectInitializerExpression` with an assignment as parent. `main` reports none of them, the dictionary shape included, which the issue only derived.

### Mechanism and candidates

See #1271. The three shapes are complete: an object initializer holds members, index entries, or nothing.

### Breaking inputs

Row 5 of the table above is this issue's set. The empty initializer has two cells of its own: `Items = {⏎}` under its brace (not reported) and with a comment as its only content (`// none`, `/* nothing */`).

### Surfaces

As for #1271; RH5304 is not the rule for these shapes.

### Refuse option

As for #1271. A new rule would be larger and would split one construct between two rules.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

- "a new rule, or RH5304 widened": drop. RH5301 names the construct and reports it behind `new`; answer 1A covers it.
- The *Preferred Compliant Example*: drop, as decision 4 says. FMT-INDENT-023 demands another layout, and `scripts/format.sh` rewrites the example.
- "withheld next to a comment or directive": change. Withheld only where SHARED-FIX-010 or SHARED-FIX-017 withholds it. A fix withheld next to every comment would be missing on common code such as `P = 1, // one`. The maintainer was told this with batch 1.

### Architecture findings

_None._

### Follow-up candidates

_None._
