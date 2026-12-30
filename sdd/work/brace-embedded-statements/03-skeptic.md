Role: skeptic
Commit: 9560b44 (spec diff and change doc of c128423)
Verdict: output question

The change is real and its shape holds. One output question remains (item 7, already collected for batch 2), plus three corrections of the draft that put nothing visible in question: item 8 of the change doc is wrong for six code fixes, two requirements and the change doc state the conditional-group boundary too narrowly, and one consequence is not named.

## Premise

Real. `scripts/format.sh` (the CLI, whole-document formatting) reaches it: `while (x)x = false;` becomes an unbraced body on its own line today, while `if` and `else` bodies are braced. `ControlFlowBraceTransform` overrides only `VisitIfStatement`, so no other owner is visited. Code fixes that hand a lambda or a member to the formatter reach it as well (item 8 below). The motivation is the maintainer's (accepted change doc `embedded-statement-lines.md`), and answers 1A to 4A cover the issue's three open points.

`src/` holds one such body (`src/Reihitsu.Cli/Abstractions/DefaultFileSystem.cs`, a nested `using`), as the spec author says.

No conflict with a rule that lays code out as the formatter does. The expected output, written by hand with braces and unchanged by a second format run, was checked with `apply-fix.sh --diagnostics-only`:

- RH5027, RH5402, RH5403, RH5405: no diagnostic, also for `}` ⏎ blank line ⏎ `// footer` ⏎ `while (a);`.
- RH5037 (comment above the `while` of a `do`), RH5104, RH3102 (the `;`): the same diagnostics as for today's unbraced output, so nothing new.
- RH5036: one diagnostic fewer. `// above` between `while (a)` and its unbraced body is reported today and is not once it stands inside the block.

RH3102's fix is withheld for `while (b) ;` and offered for `while (b) { ; }` (`apply-fix.sh RH3102`: the `;` goes, `while (a)` ⏎ `{` ⏎ `}` stays). After formatting, the fix is therefore offered on empty loop bodies where it was not before. This is what `if (b) ;` does today, follows from RH3102-003 unchanged, and conflicts with nothing; the change doc may name it in one sentence.

## Mechanism and candidates

_N/A_ (behavior change). Dispatch, for the candidates below: every Roslyn node with an embedded statement — `WhileStatementSyntax`, `DoStatementSyntax`, `ForStatementSyntax`, `ForEachStatementSyntax`, `ForEachVariableStatementSyntax` (a node type and a visitor method of its own), `UsingStatementSyntax`, `LockStatementSyntax`, `FixedStatementSyntax`, `IfStatementSyntax`, `ElseClauseSyntax`, `LabeledStatementSyntax`, `GlobalStatementSyntax`. `SyntaxIndentationUtilities.GetEmbeddedStatement` lists the same owners. FMT-STRUCT-001 names all of them correctly; a label and a top-level statement hold no body.

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-004, FC-005, FC-010, FC-012, FC-013, FC-016, FC-020, FC-021, FC-027, FC-028, FC-031, FC-032, FC-046. Matrices that apply: *Trivia in a gap* and *Parents of the handled node*. No token is removed, so *Both sides of a removed token* does not apply; *Cost on the analyzer path* applies because code fixes run the transform.

Existing tests: `EmbeddedStatementLineBreakTests` (21 methods; names below) pins today's unbraced output for most cells, so these tests change their expected value and need no twin. For `if`, `ControlFlowBraceTransformTests`, `ControlFlowBraceCommentTests`, `ControlFlowBraceElsePlacementTests`, and `StructuralTransformRequirementTests`.

**Parents and nesting**

| Input | Existing test |
|---|---|
| each owner, `foreach` with a deconstruction, `await foreach`, `await using` | `EmbeddedStatementOfEveryOwnerKindAndOfNestedOwnersStartsItsOwnLine` (check that all three special forms are in it) |
| a body that is an `if` with `else if`, a loop, `;`, a `try`, a `switch`, a statement on several lines | `EmbeddedIfLoopEmptyStatement…`, `EmbeddedStatementThatTakesABlock…`, `EmbeddedStatementThatSpansLines…` |
| inserted braces that touch across kinds: loop in `if` in loop in `else`, followed by a comment, a directive, `else`, the `while` of a `do`, or the end of the file (FMT-STRUCT-026) | none found for loops |
| behind one and several labels; in a lambda and an anonymous method; top level; in a switch section | the tests of these names |
| 1000 nested `while (a)` on one line | none found. Today: formatted in 2.2 s; 1000 nested `if (a)`, which are braced, 3.5 s; both include about 1.7 s start-up |

**Trivia in the gaps** — header to body, body to the next token, body to the `while` of a `do`:

| Trivia | Expected | Evidence, existing test |
|---|---|---|
| `/* */`, `//`, `///`, `/** */` behind the header or `do` | stays there; `{` below | observed with hand-written loop braces; `DocumentationCommentInTheGap…WhenParsed`/`WhenNotParsed` |
| `/** d */` or `///` behind the body, in front of `while`, `else`, or the next statement | inside the block, behind the statement | observed for `if` (below); `DocumentationCommentInFrontOfTheWhileOfADo…` pins `do a = false; /** d */ while (a);`, whose spec example the draft deletes without a braced successor |
| a comment on its own line above the body; two of them with a blank line between | inside the block, the blank line between them kept | observed for `if`; none found for loops |
| `/* c */ while (a);` on a line below the body, and `// footer` above `while` | outside the block | observed with hand-written braces: `}` ⏎ `/* c */ while (a);` |
| `#pragma`, or a whole `#if`/`#endif` group, in front of the body; `#endif` between header and body with the `#if` in front of the owner | unbraced | observed for `if`; `EmbeddedStatementBehindALineCommentOrADirectiveKeepsItsLine` |
| the inner of two nested bodies is behind a `#pragma`: outer braced, inner not, and the inserted `}` stands in front of `#pragma warning restore` | as stated | observed for `if`; none found for loops |
| a conditional group: wholly inside the body; starting in it and ending behind it; **starting in front of it and ending inside it**; around `do`…`while` | see *Internal choices* 1 | the third: none found |
| directive behind the body | braced | `WhileOfADoBehindALineCommentOrADirectiveKeepsItsLine` |
| a comment that spans several lines with code behind its last line | file refused (FMT-UNSUP-026) before and after | not needed |

Run for `if` and for hand-written loop braces — `scripts/format.sh`, then `--check` reports nothing:

```csharp
        if (a) X(); /** d */ else X();
        if (c > 2) X(); /// g
        X();
```
gives `{` ⏎ `X(); /** d */` ⏎ `}` ⏎ `else`, and `{` ⏎ `X(); /// g` ⏎ `}`, blank line, `X();`.

**Interpolation, C# 10** (`--lang-version 10`; all compile, second run unchanged). Item 7's `{return 1; }return 2;` is derived in the draft; its spacing is confirmed by these outputs for `if` and for hand-written loop braces:

- `{ if (b) if (c) return 1; return 2; }` → `{ if (b) {if (c) {return 1; } }return 2; }`
- `{ do {b = false; }while (b); while (b) {while (c) {return 1; } }return 2; }` stays as written.
- `{ while (true) {return 1; }}` → `{ while (true) {return 1; } }`

`NonVerbatimInterpolationLineBreakTests` covers `if` only; the nested loop and the `do` are not covered.

**Code fixes** — the fixtures under *Internal choices* 2, each with an unbraced loop next to an unbraced `if`; none found for loops.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, structural transforms | must change |
| Formatter, line breaks, switch-case braces, blank lines, indentation | must stay; the unbraced layout is still reached |
| Analyzers RH5405 to RH5407 and every other rule | must stay (4A) |
| Code fixes | no change of their own code; their output changes through the formatter (item 8) |
| Fix All | follows the single fix; no change of its own |
| `Reihitsu.Core` | not involved |
| Rule pages | not involved: no rule page shows formatted loop bodies |
| `sdd/formatter-architecture.md` | stays correct: its `LineBreakPhase` row speaks of an embedded statement "that is not a block" |
| Tests | the tests that pin unbraced loop layout change |

Other specs were searched for output examples with an unbraced loop body; the draft leaves none in the formatter specs. Those in RH5011, RH5027, RH5036, RH5039, `statement-blank-lines.md`, and `statement-braces.md` are analyzer inputs and stay.

## Refuse option

- **Not making the change** costs nothing and leaves the asymmetry the maintainer asked to remove. Unbraced loop bodies are common code, so refusing them as a class is no option under `sdd/policy.md`. The bracing decision already exists for `if` and `else` and needs no new mechanism.
- **Declare a directive between header and body unsupported** — declined (3C).
- **Declare a documentation comment in an interpolation before C# 11 unsupported** (escalation 10), option B of the output question. Span: from the `{` through the `}` of an interpolation of a non-verbatim interpolated string, under C# 10 or earlier, with a `///` or `/** */` comment anywhere between them; ordinary comments, verbatim strings, and C# 11 and later are excepted. It would delete the check `IsInSingleLineInterpolationWithDocumentationComment` in the brace transform, the interpolation exception in `KeptDocumentationComments.Settle`, and the matching part of FMT-BREAK-044 (the refused bodies and the three rules on spaces next to such a comment). Limits: it would be the first shape that depends on the language version, and a code fix that formats only a lambda inside the interpolation passes an input without the `{`, so it has to be checked which guard survives (FMT-UNSUP-003). It refuses nothing people commonly write.
- **Declare a conditional group that starts in front of a body and ends inside it unsupported**: not proposed; the existing check on conditional directives serves every other group too, so nothing would be deleted.

## Output questions

**1 · Formatter · C# 10 and earlier: the body of a loop, `using`, `lock`, `fixed`, or `do` in a `$"…"` interpolation that holds a documentation comment** (item 7; requirement for the lead only: FMT-BREAK-044)

Input:
```csharp
class C
{
    string M(bool b)
    {
        var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
        var t = $"a {F(() => { while (b) /* d */ return 1; return 2; })} b";

        return y + t;
    }

    int F(System.Func<int> f)
    {
        return f();
    }
}
```

Before (`main`): unchanged from the input.

After, A (recommended) — the same as for `if` and `else` today: the body in `y` stays without braces, because the braces would need a line break that C# 10 does not allow there; the body in `t`, next to an ordinary comment, gets them on the line. With the two cases of answer 3A, the list of bodies that stay without braces is then complete:
```csharp
class C
{
    string M(bool b)
    {
        var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
        var t = $"a {F(() => { while (b) /* d */ {return 1; }return 2; })} b";

        return y + t;
    }

    int F(System.Func<int> f)
    {
        return f();
    }
}
```

After, B — a documentation comment in such an interpolation is declared unsupported, whatever code the interpolation holds. The input is left unchanged, and the CLI reports for it:

`error: <path>(5,42): unsupported syntax: a documentation comment in an interpolation that cannot hold a line break. The file was left unchanged.`

Every code fix that formats code holding such an interpolation is then no longer offered there, for example RH3202 and RH5401 (examples, not a complete list). It would be declared in a change of its own; this work would do A until then.

Why A: loops behave exactly like `if` and `else`. B would delete two special cases: the check that leaves such bodies unbraced, and the separate rules for the spaces next to such a comment.

(`t` was observed with `if` in place of `while`: `if (b) /* x */ return 1;` becomes `if (b) /* x */ {return 1; }`.)

## Internal choices

1. **The conditional-group boundary is stated too narrowly.** Answer 3A, the change doc (*What* and *A body stays unbraced exactly where …*), and the conditions of FMT-BREAK-073 ("the statement this requirement moves is one that holds a conditional group ending behind it") and FMT-BREAK-074 ("holds a conditional group that ends behind it") name only a group that starts inside the body and ends behind it. The cause, as FMT-STRUCT-003 and `CanWrap` state it, is *a conditional directive stands inside the body and its group does not lie wholly inside the body*. The member left out is a group that starts in the header and ends inside the body:

   ```csharp
   class C
   {
       void M(bool a, int b)
       {
           while (b > (1
   #if !X
               + 1)) M(a,
   #else
               + 2)) M(!a,
   #endif
               b);
       }
   }
   ```

   It compiles in both builds. Today `while` gives `+ 1))` ⏎ `M(a,` on a line of its own (FMT-BREAK-073), and an `if` of the same shape stays unbraced. Braces written by hand (`+ 1)) { M(a,` … `b); }`) fail in the other build with CS1022 (`compile-fixture.sh`), so no second output exists. Recommendation: restate the four places by the cause, add this input as the other side of the example, and record it as covered by 3A, whose reason ("the same as for `if` and `else` today") gives exactly this output. Because 3A was put as a complete list, the lead may show it next to question 1.

2. **Item 8 of the change doc is a list and is wrong.** It says that fixes which keep each part of the construct with its own code, among them RH5102 and RH5404, do not brace such a body, and it leaves RH5401 and RH5419 undecided. Observed with `scripts/apply-fix.sh`, on fixtures that hold `if (b) b = false;` and `while (b) b = false;`, or their `return 1;` forms; each fix braced the `if` body today, so it braces the loop body after the change:

   | Fix | Input |
   |---|---|
   | RH5102 | `return d.GetOrAdd(key, k =>` ⏎ `{ … });` with the lambda's braces under `return` — a common shape |
   | RH5303 | `new List<Action> { () => { }, () =>` ⏎ `{ … } };` with the braces under `var` |
   | RH5305 | `[ () => { }, () =>` ⏎ `{ … } ];`, likewise |
   | RH5404 | `class E { void M(bool b) { if (b) b = false;` ⏎ `while (b) b = false; string s = """ … """; } int _y; }`, the raw string's lines two columns in |
   | RH5401, RH5419 | `static string P =>` ⏎ `$"a {F(() => { if (_b) return 1; while (_b) return 1; return 2; })} b";` and the same indexer, `--lang-version 10` |

   RH5401 and RH5419 offered no fix for a member with a multi-line lambda, since the fix needs the member to end on one line. RH5101 and RH5308 kept both bodies as written on comparable fixtures.

   The cause: a fix braces the body wherever it lays out the code that holds the body as formatting lays it out. That is always so for the fixes without parts, and for a fix with parts where FMT-PIPE-035 lays a part out "as in the other mode", such as a lambda whose brace would otherwise start left of the statement. Recommendation: state item 8 by this cause, with the IDs as examples, add the RH5102 case as a second example, and drop the sentence that RH5102 and RH5404 do not brace. Nothing is in question: FMT-PIPE-035 is unchanged and demands the output, and the bodies follow 1A to 3A.

3. **FMT-BREAK-074 loses its `/** */` example.** `do a = false; /** d */ while (a);` was a spec example and is still pinned by a test. Its new output is `{` ⏎ `a = false; /** d */` ⏎ `}` ⏎ `while (a);`. Recommendation: add it to FMT-STRUCT-002, whose text covers it but shows only ordinary comments.

Checked and in order: every owner is named; the layout of FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 is still reached, so narrowing instead of retiring is right; item 5's blank line; item 6.

## Issue goals

The purpose and the target behavior hold; the three open points are answered. Nothing to drop. "Where a body is left unbraced, the layout of #2250 stays" is met by the narrowed FMT-BREAK-073 and FMT-BREAK-074.

## Architecture findings

_None._ FMT-STRUCT-001 to FMT-STRUCT-003 stay the one statement for every body, and no entry point predicts a phase's decision.

## Follow-up candidates

_None._ Option B of the output question becomes a follow-up only if the maintainer chooses it.
