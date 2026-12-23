Role: skeptic
Commit: 22a68cbf (production code equals `main` at dedcf313; spec diff and change doc from 89ea186d)
Verdict: #1158: proceed; #1843: proceed. The spec author's output questions 1, 2, 4, 5, and 6 stay open; no new one.

The `scripts/apply-fix.sh` runs covered LF and CRLF with the same result; the `scripts/format.sh` runs covered LF only. RH5108 does not check the new lists yet, so its fix could not be run on them. Fix results below come from the RH5106 fix, with the closing parenthesis on a line of its own. That fix calls the same helper with the same parts (`ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, `GetParameterParts`, `keepsLinesAboveParts: true`) and has the same guard (`MayLayOutParameterList`).

The prompt and the handovers carried no intended fix or hoped-for verdict. "Why A" in the spec author's questions was not used as evidence.

## thoenissen/Reihitsu#1158

### Premise

Real. The analyzer registers eight handlers, one per owner kind; none covers a lambda, an anonymous method, an extension block, a class, or a struct. The analyzer in a build or an IDE reaches the shapes, and so do the CLI and whole-document formatting, which join them.

- `scripts/format.sh` joined the first parameter in all tested positions (list under *Breaking inputs*), and its second run changed nothing. After it, no first parameter stood below its `(`, so the formatter's output will not be flagged by the widened rule (FC-013).
- The claim that no rule reports a lambda's or an anonymous method's list that is wrapped only behind `(` holds.
- No hit in `src/` or in `thoenissen/Scruffy` (multi-line search for each new kind). The shape is rare in the corpus.
- The "maintainer decision" the issue cites is a comment with the agent footer, so it is a proposal, as `00-lead.md` records.

Challenge to the premise "the rule's own gap" (P11): the rule's title says *declaration*, and a lambda is none, so P11 alone does not decide the lambda. Question 2 already offers B and C for it. In favour of A: RH5106, RH5107, and RH5109 already treat a lambda's list as their construct.

### Mechanism and candidates

RH5108 is silent on a parameter list exactly when the kind of the list's owner has no registration; nothing about the list itself matters.

Dispatch type: `ParameterListSyntax`. Its owners were read by reflection from Roslyn 5.13, as every public type with a property of a parameter-list type: method, constructor, destructor, operator, conversion operator, local function, delegate, class, struct, record, union, interface, extension block, anonymous method, parenthesized lambda. The indexer is the one further type; its list is `BracketedParameterListSyntax`.

| Owner | Today | Under the draft |
|---|---|---|
| method, constructor, local function, operator, conversion operator, delegate, record, record struct, union | reported | reported |
| parenthesized lambda, anonymous method, extension block, class, struct, interface | not reported | reported |
| finalizer | not reported | not reported: in `~C(⏎ int a)` the parser skips the parameter, and the list has 0 parameters |

So the draft's list of owners is complete, and the finalizer needs no entry.

### Breaking inputs

Classes that reach the change: FC-003, FC-005, FC-007, FC-008, FC-013, FC-016, FC-019, FC-020, FC-021, FC-027. FC-046 does not apply: the check is constant work per list, with no walk or recursion. FC-044 and the unsupported-shape classes do not apply. No defect was found.

**Parents of the handled node.** The lambda is the one kind with many parents. All of these were run through the RH5106 fix and `scripts/format.sh`; every one was fixed, converged, and gave the list the formatter gives:

- an argument on its own line and on the opening line; a field initializer; a property's arrow; `return`; a local; `??=` and `+=`; a conditional's branch; a cast; an element of a collection expression, a collection initializer, and an object initializer; a switch expression's arm; `: base(...)`; a `for`, an `if`, and a `catch ... when` header; a `where` clause of a query; a lambda as the body of a lambda; the hole of a `$"`, a `$@"`, and a `$"""` string;
- modifiers `static` and `async`, an explicit return type, an attribute list;
- first parameters `x`, `_`, `int p = 1`, and `(int, int) p` (the first token is a `(`).

No existing RH5108 test covers any new kind. Cells for the test implementer, beside the spec examples:

| Candidate input | Expected from | Existing test |
|---|---|---|
| `Func<int, Func<int, int>> n = (⏎int a) => (⏎int c) => a + c;`, two reports on one resulting line, also by Fix All (FC-008) | RH5108-003: `(int a) => (int c) => a + c` | none found for RH5108; `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` covers RH5106 |
| lambda whose `(` starts a line, as an argument: `Run(n,⏎    (⏎int x) => x)` | the `(` keeps its line and column | method only: `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` |
| lambda in an interpolation hole, `$"{Run((⏎int x) => x)}"` | `$"{Run((int x) => x)}"` | none found |
| lambda with modifier, return type, or attribute list in front of `(` | list joined | none found |
| anonymous method with two parameters on two lines; `static` or `async delegate` | second parameter aligned under the first | none found |
| extension block: generic with a constraint, `extension(⏎string)` without a name, `[A]` in front of the parameter | list joined, one line | none found for RH5108 |
| class with a base list and a constraint, `partial class D<T>(⏎T t, int a) : B(a)`; a nested class | list joined, rest unchanged | none found |
| all new kinds with the first parameter on the opening line; `delegate { }` without a list; simple lambda | not reported | `VerifyNoDiagnosticsWhenCodeIsClean` covers methods |
| interface (CS9122) | question 5 | none found |
| a lambda's list in a document with a syntax error elsewhere | reported, no fix (RH5108-005) | method only: `SpecExampleNoFixIsOfferedInADocumentWithASyntaxError` |

**Trivia in a gap.** The gap check and the fix's guard do not look at the owner, and existing RH5108 tests pin the matrix for methods (`VerifyNoDiagnosticWhenDirectivesArePresent`, `VerifyNoDiagnosticWhenCommentSitsInParameterGap`, `VerifyNoDiagnosticWhenCommentPrecedesTheFirstParameter`, `VerifyNoDiagnosticWhenDisabledTextIsInGap`, `CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix`). The spec examples add `//` and `#pragma` for the new kinds, which is enough on the reporting side. On a lambda, the RH5106 fix was withheld for `(⏎int a // d⏎)`, and offered for `/* before */ (⏎int a⏎) /* behind */ => a`, keeping both comments.

One cell is new in practice, because only a lambda's `(` often starts a line. A comment on its own line in front of it withholds the fix, while one behind the comma does not. Observed:

```csharp
Run(1,
    // own line in front of the parenthesis
    (
        int a) => a);   // reported, no fix (RH5108-004)
Run(2, // behind the comma
    (
        int b) => b);   // reported, fixed to (int b) => b
```

RH5108-004 decides both, unchanged. The refused shape is rare, so nothing is in question; no test for a lambda exists.

**FC-007.** The fix raises no diagnostic inside the list. It can expose one behind it. This code draws neither RH5201 nor RH5203 before the fix:

```csharp
Func<int, List<int>> g = (
    int x) => list.Select(y => y + x)
                  .ToList();
Func<int, int> h = (
    int x) => Math.Max(x,
                       1);
```

With the first parameter joined and the lines behind kept, RH5201 reports `.ToList()` and RH5203 reports `1`. The RH5108 fix does the same today to `int H(⏎int x) => Math.Max(x,⏎1);`. RH5108-003 restricts the fix to the list, so this is decided and no defect.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH5108 | must change (which lists are checked); location and message stay |
| Code fix RH5108 | must stay: it finds the list from the reported token and never looks at the owner |
| Fix All | must stay; new inputs to test (two lists on one line) |
| Formatter, `Reihitsu.Core` | not involved |
| RH5105, RH5106, RH5107, RH5109 | must stay |
| Spec RH5108, change doc, rule page | changed in 89ea186d; follow the answers |
| Message and titles, package README | must stay |
| Tests | must change: new cases for RH5108; no existing test asserts that a new kind is not reported |

### Refuse option

- **Leave the lists unreported** (option B or C of questions 1, 2, 4, 5): costs nothing; the CLI goes on joining what no layout rule names. The requested change needs no new type and no new mechanism, and can remove production lines (*Internal choices*), so refusing saves nothing.
- **Leave out the lambda (2 B) or the interface (5 B) only:** each needs an exception in the analyzer that the draft does not have.
- **Declare a shape unsupported:** not an option here; no special case exists that it would delete.

### Output questions

No new one. On the spec author's:

- 1, 2, 4, 5, 6: open, no unchanged requirement or answer decides them, and the observed outputs match. Question 5 needs no second list the compiler rejects: the finalizer has no parameters.
- 3 is not an output question and should not take a number in the batch. RH5108-003, unchanged, gives exactly one output, and the fix does the same for an expression-bodied method today.
- 6 depends on 2 and 4: an answer B or C there shortens the list of kinds.

### Internal choices

- **How the analyzer picks the lists.** Either check every `ParameterListSyntax`, as RH5107 and RH5109 do, or keep a list of owner kinds (more handlers, or `ParameterListParentPolicy`, which RH5105 and RH5106 use). Both give the same diagnostics for every owner above. Recommended if the maintainer picks A throughout: no owner list, because RH5108-001 says the parentheses decide, and a second list can drift from it (FC-015).
- **RH5108-001 keeps the owners as explanation.** The requirement is stated by its cause, and the enumeration is complete today. Recommended: keep it.
- **Change doc entry 2** says the code behind the list keeps its column, but not that RH5201 or RH5203 can then report it. Recommended: one added sentence; no output changes.

### Issue goals

- "RH5108-001 names the four parameter-list kinds": met, and widened by the draft to every list in parentheses. The extra kind is the interface, question 5.
- "Each input is reported and fixed in one application": keep.
- No goal needs to be dropped.

### Architecture findings

_None._ RH5108's analyzer and fix do not share the decision that changes.

### Follow-up candidates

- Cleanup, not an issue: `ParameterListParentPolicy.IsClosingParenthesisCovered` names every owner of a `ParameterListSyntax` that Roslyn 5.13 has, so it never returns `false`. No defect follows, no user code is affected. A run that changes RH5105 or RH5106 can remove it.

## thoenissen/Reihitsu#1843

### Premise

Real; same mechanism as thoenissen/Reihitsu#1158. `class P(⏎    int a)` and `struct S(⏎    int a)` are not reported by RH5108, and the formatter joins them.

One statement needs a qualifier. "No rule reports it" is true for the layout only: RH2102 reports every such class and RH2103 every such struct for having the parameters at all (observed on `P` and `S`). By `sdd/policy.md`, *Code-fix coverage*, the input is therefore rare. That limits fix or formatter machinery, and the change needs none, so it does not argue against reporting.

### Mechanism and candidates

As for thoenissen/Reihitsu#1158.

### Breaking inputs

The class rows of the table above, and the same for a struct. Also run: `readonly ref struct S(⏎ref int r⏎)`, `class Semi(⏎(int, int) p⏎);`, and a parameter over two lines:

```csharp
class D(
    int a = 1 +
            2)
```

gives `class D(int a = 1 +` with `2` still under `1`. None found among the RH5108 tests.

### Surfaces

As for thoenissen/Reihitsu#1158.

### Refuse option

Question 1, option B: costs nothing, and RH5108 goes on reporting a record's list but not a class's or a struct's.

### Output questions

No new one; question 1 of the spec author stays open.

### Internal choices

_None._

### Issue goals

No goal to drop. thoenissen/Reihitsu#1844 (RH5110), which its triage comment wants in the same run, is a different rule and shares no code with this change; leaving it out costs nothing.

### Architecture findings

_None._

### Follow-up candidates

_None._
