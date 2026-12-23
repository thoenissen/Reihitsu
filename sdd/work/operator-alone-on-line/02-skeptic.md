Role: skeptic
Commit: 2626cd1
Verdict: proceed

The background text the coordinator session passed along and the spec author's "Why" lines were read as claims, not as answers. Nothing in the prompt named an intended fix.

## Premise

Real, and reachable. Both rules run in every build and IDE that references the package; the formatter that disagrees with them is reached by the CLI and by whole-document formatting.

- RH5302: `CheckBinaryExpression` reports an operator below its left operand only when its column is wrong; the line of the right operand decides nothing there. RH5308: `GetMisalignment` never looks at the branch.
- Observed: none of these operators is reported by `scripts/apply-fix.sh --diagnostics-only RH5302|RH5308 <dir>` (LF and CRLF), and `scripts/format.sh` joins all of them:

```csharp
class C
{
    void M(bool a, bool b)
    {
        for (var i = 0; a
                        &&
                        b; i++)
        {
        }

        for (var i = a
                         ?
                         1
                         : 2; b; i++)
        {
        }

        var t = (a
                 ||
                 b, 1);
    }
}
```

  Formatted: `a && b`, `a ? 1 : 2`, `(a || b, 1)`. Outside a header and a tuple the output is `&& b`, `? 1`, `: 2` on the operator's line, without a blank line (the condition the issue takes from #1243).
- **What decides the report.** P11, recorded as a principle in the accepted change doc `introduce-sdd.md` (*Principles*) and in `sdd/README.md`: the construct is the one the rule names, the rule skips a form of it, so the gap is the rule's own and closing it is a behavior change of the rule. The per-rule statements (#1212 Q2, #1218 Q3) exist only as issue comments with the agent footer, which `sdd/policy.md`, *Issue intake*, does not accept as a maintainer clarification. The change doc's decision "The maintainer decided for both rules …" should therefore name P11 as its source, not a decision per rule. The base case needs no question.
- **Severity.** Low. No operator stands alone on its line in the corpus: `rg '^\s*(&&|\|\||\?|:)\s*($|/[/*])' -g '*.cs'` finds 0 lines in `src/` and 0 in `thoenissen/Scruffy` (6ec38e3). The change is still worth making because it is small (*Refuse option*).

## Mechanism and candidates

Not a bug lane; the cause in one sentence, for the boundary: both rules compare the operator only with the code in front of it, so an operator below that code whose following operand starts on a later line passes as soon as its column is right.

Dispatch: `SyntaxKind.LogicalAndExpression`, `LogicalOrExpression` (RH5302, with recursion into `Left` and `Right`) and `ConditionalExpression` (RH5308, with recursion into `WhenTrue` and `WhenFalse`). No other kind reaches either check.

**Is a boundary stated as a list? (question 12)**

- RH5302-006, RH5308-008: stated by the cause ("the first token behind the operator starts on a later line"). Holds for every member below.
- FMT-BREAK-017, "The right operand MUST follow its operator": no counterexample found. Right operands checked with `format.sh`, twice, second pass unchanged: parenthesized, `is` with a property pattern, call chain, switch expression, `await`, `!`, raw string, object creation, collection expression, `throw`, and the operators `&& || ?? + as`.
- Change doc, *What*: "they stay withheld where they were withheld, for a comment … and for a conditional in parentheses …" is a **list that misses a member**. SHARED-FIX-013 also withholds the RH5308 fix when a branch that spans several lines has a tab in front of one of its lines, its first line included when the branch starts that line — which a branch behind a lone operator always does. Observed with `apply-fix.sh RH5308`: `no-fix-offered` for this code indented with tabs, `fixed` with spaces:

```csharp
        var x = a
                ?
                M(b,
                  2)
                : 2;
```

  Nothing visible is in question, because SHARED-FIX-013 is unchanged and decides it. The sentence should state the cause: the fix is withheld wherever an unchanged requirement withholds it, with the comment, the parenthesized branch, and the tab as examples.
- Change doc, *Visible output changes*: the entries show the join only as "operator plus operand on one line". In a `for` header and in a tuple the fix writes the whole expression on one line (the fixture above). That is decided by RH5302-004/RH5308-004 with FMT-BREAK-099 and FMT-BREAK-100, but it is an output the doc does not show.

## Breaking inputs

Classes that reach the change: FC-003, FC-004/FC-019/FC-020/FC-021 (the gap the fix joins), FC-007, FC-008, FC-013, FC-026, FC-027, FC-031 (the summaries of `FindFirstMisalignment` and `GetMisalignment` name only position and column), FC-034. FC-046 applies only if the check walks to the branch's first token per conditional; no walk is needed to know where a node starts.

How the fix was checked without the report: with the operator one column off, both rules report the same shape today, so `apply-fix.sh` already shows what the fix writes for a lone operator. Every "fixed" below is such a run, LF and CRLF, converged.

**Trivia in the gap between operator and operand** (matrix *Trivia in a gap*). Fixture per row: `var x = a⏎<16 spaces>&&<gap>b;` and the same with `?`. All ten compile; all ten give `no-fix-offered` for both rules (the misaligned form).

| Gap | RH5049 on `&&` today | Existing test for the lone operator in its column |
|---|---|---|
| none (line break; line break and blank line) | – | none found; fix `fixed` |
| `// n⏎` | reported | none found |
| `/* n */⏎` | reported | none found |
| `/* n⏎ n */ b` (operand behind a comment that starts on the operator's line, but on a later line) | reported | none found |
| `⏎/* n */⏎` | reported | none found |
| `⏎/* n */ b` | reported | none found |
| `⏎/** n */⏎`, `⏎/// n⏎` | reported | none found |
| `⏎#pragma …⏎`, `⏎#region⏎` | not reported | none found |
| `⏎#if X⏎…⏎#else⏎` (disabled text) | not reported | none found |
| `/* n */ b` on the operator's line (other side, not reported) | reported | RH5302 `VerifyCommentBehindAnAlignedLeadingOperatorOfTheChainWithholdsFix` holds one; RH5308 none found |

Under answer A of question 1 every row but the last is reported without a fix. RH5049 has no counterpart for `?` and `:`.

**In front of the operator.** `/* n */ &&⏎b`, `/* n */ ?⏎b`, `/* n */ :⏎b`: not reported today; `format.sh` joins, comment kept. `// n` behind the left operand, a comment line above the operator, a `#pragma` above it: joined, the comment line keeps or gets its one blank line above (FMT-BLANK-011). None found for the analyzers; `LoneOperatorJoinBlankLineTests` pins the formatter side.

**Operator and position**

- RH5302: `&&`; `||`; every operator of one chain alone; only the last one; a tighter-binding one (`|| b⏎&&⏎c`); lone in its column and lone off its column (one diagnostic, not two). None found.
- RH5308: lone `?`; lone `:`; both (one diagnostic, on `?`); only the nested conditional's operator in the `true` and in the `false` branch; a lone outer `:` together with a misplaced nested operator (the outer one is reported). None found.
- Boundary, not reported: operand starts on the operator's line and spans lines — `&& (b⏎|| c)`, `? [⏎1⏎]`, a raw string, a switch expression, an object initializer, a lambda. The formatter writes exactly these, so they are the FC-013 cells. Observed: in the output of `format.sh` for each, the operand's first token is on the operator's line.

**Parents** (matrix *Parents of the handled node*). Fix checked in: local initializer, argument, attribute argument, expression body, interpolation hole (regular and verbatim), `for` header, tuple, parenthesized operand and branch, `return`/`while`/`case … when` (formatter only). All `fixed` or joined. A parenthesized branch in a `for` header or a tuple gives `no-fix-offered`, as RH5308-007 says; the same branch outside them is `fixed`. Test the lone form at least for RH5308-007, whose tests hold no lone operator.

**Fix All.** Overlapping constructs both reported: `a⏎&&⏎(b⏎||⏎c)` and `a⏎?⏎1⏎: (b⏎?⏎2⏎: 3)`. Single application converges in one iteration for the first. No Fix All test with a lone operator found.

**Not to cover.** A missing operand (`&&⏎;`) is a syntax error.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5302, RH5308 | must change (one condition each) |
| Code fixes RH5302, RH5308, Fix All | must stay; they already write the asked layout |
| Formatter phases, node-level entry points | must stay; no entry point predicts anything new |
| `Reihitsu.Core` | not involved |
| Rule pages | change proposed; output question 3 |
| Titles, messages, severity | must stay |
| Tests | must change: analyzer tests of both rules |
| Specs | see *Internal choices* |

## Refuse option

- **Keep both rules silent** (P11 lets the formatter do more): costs nothing, but P11 calls this gap the rules' own. The requested change costs a few lines in each analyzer, no new type, helper, or special case, and no change to a fix. Refusing saves almost nothing although the class is rare.
- **Report without a fix**: worth nothing, the existing fixes are right for the shape.
- **Declare the shape unsupported**: not an option for the plain lone operator, since no phase holds a special case for it. The gap with a comment, a directive, or disabled text is already declared (FMT-UNSUP-008, FMT-UNSUP-011).

## Output questions

No new question. The spec author's three are open and correctly asked; none is decided by an unchanged requirement: SHARED-DIAG-010 lets a rule report a shape the formatter refuses, but leaves whether it does to the rule. Before they are sent, the following should be added so that no answer can be read two ways (`sdd/asking-the-maintainer.md`, *Both sides of a boundary*). I agree with recommendation A in all three.

1. **Question 1 (comment behind the operator).** It says in prose that directives and disabled text "follow the answer"; that is a second shape and should be shown:

```csharp
var w = a
        ||
#if X
        b;
#else
        c;
#endif
```

   Before: not reported. A: `||` reported, no fix. B: not reported. Worth one line in the question: written as `a || // note` or with the `#if` behind a trailing `||`, both are reported without a fix today, and a comment behind `&&` or `||` is reported by RH5049 as well, so under A a user sees two diagnostics there, as today at the end of a line.
2. **Question 2 (comment in front of the operator).** Add the neighbour that is not reported under either option, `/* note */ && b`, and show the `?` in code instead of naming it. The maintainer's earlier principle exempts a token behind a leading comment for its *position* (SHARED-COMMENT-011); the question is whether a missing operand is position. It is not: the layout changes under formatting, comment or not.
3. **Question 3 (rule pages).** It refers to the change doc for its texts. The question must hold the four text pairs itself, since it has to be answerable without opening a file.

## Internal choices

- **Restatement in FMT-BREAK-017's `Why`.** The draft extends a sentence that lists what RH5302 reports ("It also reports … and one that stands on a line of its own …"). That is RH5302's rule stated a second time; it is already inexact for `/* note */ &&`, which does not stand on a line of its own, and an answer B to question 1 or 2 would make it wrong again. FMT-BREAK-018 points at RH5308-001 and RH5308-008 instead. Recommendation: replace the list by such a pointer to RH5302-001, RH5302-002, and RH5302-006, and add them to `Uses`.
- **A new requirement per rule or a wider existing one.** For RH5302, RH5302-001 and RH5302-006 have one cause, "the right operand starts on a later line than its operator"; dropping "that is on the line its left operand ends on" from RH5302-001 would cover both. For RH5308 this is not so, because RH5308-001 also reports `? 1` behind the condition. Recommendation: keep the two new requirements; they are disjoint, give the tests an ID, and keep the two rules parallel.
- **Change doc wording**: name P11 as the decision's source, state the withheld fixes by their cause, and show the one-line result in a `for` header or a tuple (all under *Premise* and *Mechanism*).

## Issue goals

- "Requirements: RH5302-002, RH5308-002": a prescribed place; the draft puts the report into requirements of their own. No visible effect. Agree.
- "FMT-BREAK-017, FMT-BREAK-018": the formatter needs no change; only clarified. No visible effect.
- "Both rules report the inputs and each input has a regression test": keep. "With a fix" holds for the plain shape only; behind a comment, a directive, or disabled text there is none (question 1).

## Architecture findings

_None._ The restated rule in FMT-BREAK-017's `Why` is wording and is handled as an internal choice.

## Follow-up candidates

- **RH5302 and RH5308 offer a fix that changes nothing behind a comment that spans lines.** Pre-existing, not caused or widened by this run.

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var y = a
                    /* x
                       y */ ? b
                    : a;

        return y;
    }
}
```

  `apply-fix.sh RH5308`: `no-progress`, LF and CRLF; the same for RH5302 with `/* x⏎ y */ && b`. SHARED-COMMENT-012 asks for the report; SHARED-FIX-005 forbids offering a fix that changes nothing. `format.sh` keeps the shape. Damages no user code; no corpus hit. By the follow-up filter this goes to the deferred register, next to `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`.
