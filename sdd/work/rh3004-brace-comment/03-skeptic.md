Role: skeptic
Commit: 638aacb
Verdict: proceed

I checked the spec diff (`721c0ef`: RH3004-003, RH3004-012, the new non-goal, and the change doc `sdd/changes/2026-12/rh3004-brace-comment-behind-lambda.md`) against the maintainer's answer A recorded in `00-lead.md`. My prompt carried no intended fix or verdict. All fixtures are under `/tmp/rh3004sk` and are deleted after this handover. Every `apply-fix.sh` result below holds under LF and CRLF alike.

## Premise

The issue is real, and a caller reaches it: the RH3004 code fix, which formats the lambda node it builds through `FormatNodeInDocumentAsync`. The intake check in `00-lead.md` reproduced it on `main`, and my parent sweep below reproduces it in eleven more positions.

The issue's reading of the code is right. `GetExpressionBody` in `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` checks `block.WithoutTrailingTrivia()` only when `IsWrittenInParentheses` holds, so a cast, binary, or `!` parent. Everywhere else it checks the whole `block`, and that includes the `}`'s trailing trivia. Because `}` is the anonymous method's last token, that trivia is also the anonymous method's trailing trivia. `CreateLambdaExpression` already puts that trivia on the lambda (`WithTriviaFrom`) wherever no parentheses are added. So the only thing that is position-dependent today is which body the fix chooses.

Severity is low, and the class is rare by policy. In an argument, the input is already an RH5038 violation (a comment inside an argument list). In an assignment, initializer, or `return` statement, both the input and the output hold FMT-UNSUP-017's shape (a comment in front of the `;` of a statement), so the CLI refuses those files whatever the fix writes. The maintainer has answered, so this only sets how much weight the run gives the class.

**Correction to the evidence in `02-spec-author.md`.** That handover says `scripts/format.sh`, run twice on the RH3004-003 positive output, leaves it byte-identical, "including the `);` line behind `// g`". It does not show that, because the formatter refuses that file. Command: `scripts/format.sh --dry-run --verbose /tmp/rh3004sk/fmt`. `Out.cs` is the spec's expected output, byte for byte:

```
error: /tmp/rh3004sk/fmt/Out.cs(12,21): unsupported syntax: a comment in front of the ; of a statement. The file was left unchanged.
```

When the `//` case is formatted on its own (`LineArg.cs`), the formatter moves the `)` one level in:

```diff
         N(() => 5 // g
-        );
+          );
```

The argument case (`Arg.cs`, `N(() => 1 /* c */);`) and the conditional case (`Cond.cs`) keep their line content. That matches `01-spec-author.md`, which saw the `)` moved to column 10. The `)` is outside the node the fix formats, today's block-body output leaves it in the same place, and the new non-goal states that, so the spec is not wrong. But nobody should rely on the "byte-identical" claim: the change doc's "No formatter output changes" is true for another reason, which is that no formatter code changes.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug. The decision lives in one place, the trivia span `GetExpressionBody` checks. The candidate set comes from the anonymous method's possible parents (Roslyn syntax hierarchy) and from the gate of each path. It is listed under *Breaking inputs*.

## Breaking inputs

**Failure classes that reach the change:** FC-001, FC-002, FC-003, FC-004, FC-016, FC-019, FC-021, FC-027, FC-008, FC-031, FC-033.

- FC-031: the XML summaries of `GetExpressionBody` and `CreateLambdaExpression` describe the trivia rule as holding only where the lambda is written in parentheses.

**Matrices that apply:** *Parents of the handled node*, *Both sides of a removed token* (the `}` is removed), and *Trivia in a gap*, limited to what the `}`'s trailing trivia can hold.

- Trailing trivia ends at the first line break, so the possible members are a `/* */`, a `/** */`, or a `//` comment, whitespace, and a line break. It can never hold a directive, so the directive cells are unreachable.

**Today's output in every non-operand parent.** Command: `scripts/apply-fix.sh RH3004 /tmp/rh3004sk/par`. Result: 52 fixed and 2 `no-fix-offered`, the two being the nested fixture. Every one of these positions compiles and today keeps a block body with the comment behind `}`:

- arrow expression clause: `Func<int> P => delegate () { return 1; } /* c */;`
- field initializer and property initializer
- compound assignment `E += …` and `p ??= …`
- `yield return`
- false branch of a conditional
- array initializer element and collection initializer element
- tuple element (argument)
- lambda expression body: `() => delegate () { return 1; } /* c */`
- switch expression arm: `k switch { 0 => delegate () { return 1; } /* c */, _ => null }`

These are in addition to the six positions in the spec's example. Each of them takes the expression body under A.

### Candidate inputs the test implementer must cover

1. **One test per position named in the spec**: argument, assignment value, conditional branch, initializer over several lines, `//` comment in an argument, inside parentheses, `return`. The spec's RH3004-003 positive example covers these. Existing test: none found. `rg '\} /\*|\} //' tests/Reihitsu.Analyzer.Test/Clarity/RH3004*.cs` finds only operand-position tests.
2. **Parents the spec example leaves out**, from the matrix:
   - arrow expression clause
   - compound assignment `+=`
   - `yield return`
   - initializer element
   - lambda body
   - switch expression arm
   - false branch of a conditional

   Each is the cell `Parents × one line`; the example already has the initializer over several lines. Existing test: none found. They are cheap, they all follow from RH3004-003's "every position", and none needs a new requirement.
3. **Withheld today, offered under A.** These are visible changes the change doc does not list. Each input below is withheld today only by a gate of the block-body path. The same input without the trailing comment takes the expression path and is fixed today. Under A, the comment no longer selects the block body, so the fix becomes available. Command: `scripts/apply-fix.sh RH3004 /tmp/rh3004sk/flip` and `/tmp/rh3004sk/interp`.
   - **Tab in front of a moving line** (RH3004-006). `TabC.cs`, tabs shown as `^I`:
     ```
             p = delegate ()
     ^I{
     ^I    return 1;
     ^I} /* c */;
     ```
     Today: `no-fix-offered`. The same input without ` /* c */` (`TabNo.cs`) is fixed to `p = () => 1;`.
   - **Spanning carrier in the parameter list** (RH3004-008, second condition). `ParamC.cs`:
     ```csharp
     p = delegate (int a /* x
                                  y */) { return a; } /* c */;
     ```
     Today: `no-fix-offered`. Without ` /* c */` (`ParamNo.cs`) the result is `p = (int a /* x` / `y */) => a;`, with the comment's later line kept in its column.
   - **Block over several lines in an interpolation hole** (RH3004-008, third condition). `InterpC.cs`:
     ```csharp
     return $"{N(delegate () {
         return 1; } /* c */)}";
     ```
     Today: `no-fix-offered`. Without ` /* c */` (`InterpNo.cs`) the result is `return $"{N(() => 1)}";`.

   Under A, each of these should give the expression-body result of its no-comment sibling with the comment behind the lambda, such as `p = () => 1 /* c */;`. That follows from the maintainer's answer and the unchanged RH3004-006 and RH3004-008, whose gates are tied to the path. So it is an answered-pattern case, not an open question. Existing test: none found for the commented variants.
4. **Gap in front of the comment.** Three fixtures: four spaces (`p = delegate () { return 1; }    /* c */;`), a tab (`}\t/* c */`), and no space (`}/* c */`). Today both carriers keep the gap as written:
   - block path: `}    /* c */;`, `}\t/* c */;`, `}/* c */;`
   - operand path: `(() => 1)    /* c */`, `(() => 1)\t/* c */`, `(() => 1)/* c */`

   Under A, the trivia lands on the expression's last token, which is inside the node the formatter receives. Expected: `p = () => 1    /* c */;`, `p = () => 1\t/* c */;`, `p = () => 1/* c */;`. Existing test: none found.
5. **`/* */` comment over several lines behind `}`** in a non-operand position (`MultiLineComment.cs`: `p = delegate () { return 1; } /* c` followed by `           d */;`). Today the comment's later line keeps its column on the block path, and also on the operand path (`p = p ?? (() => 1) /* c`). Under A: `p = () => 1 /* c` with the later line unchanged. RH3004-008's span stops at `}`, so a `#` line in this comment does not withhold. That is consistent, because the fix edits nothing behind the comment. Existing test: none found.
6. **Two comments behind `}`** (`/* c */ /* d */`) and a **`/** */` comment behind `}`**, for the *Trivia in a gap* axis.
   - The operand path keeps both comments today: `(() => 1) /* c */ /* d */`.
   - The operand test at `RH3004UseLambdaSyntaxOperandTests.cs:1569` pins `/** c */` only for an empty block.

   Existing test: none found for the non-operand cells.
7. **Boundary on the other side (FC-003).** A comment on the line after `}`, which is the leading trivia of the next token: `N(delegate () { return 1; }` followed by `          /* c */);`. Today it already gives `N(() => 1` with the comment line unchanged, and it must stay that way. Also, a comment in front of `}` keeps the block body; the spec's negative example covers that. Existing test: the RH3004-003 negative example will be new; the next-line case is none found.
8. **Fix All (FC-008).** `N2(delegate () { return 1; } /* a */, delegate () { return 2; } /* b */);`. Today it is fixed in 2 iterations to two block bodies. Under A: `N2(() => 1 /* a */, () => 2 /* b */);`. Existing test: the class's `GetFixAllScenario` has no comment; none found.
9. **Nesting.**
   - `Func<Func<int>> g = delegate () { return delegate () { return 1; } /* c */; };` gives `no-fix-offered` today (`/tmp/rh3004sk/nest`).
   - The outer lambda holds `return …/* c */;`, which is FMT-UNSUP-017's shape. So SHARED-FIX-010 withholds the outer fix, and that does not change under A: the comment is between the outer braces.
   - The same inner anonymous method inside a lambda block (`() => { return delegate () { return 1; } /* c */; }`) is fixed today with a block body. Under A it becomes `return () => 1 /* c */;`.
   - Existing test: none found.
10. **Operand positions.** Cast, binary (`+`, `??`), and `!`, each with a comment behind `}`, must stay unchanged. Existing tests already pin them: `RH3004UseLambdaSyntaxOperandTests.cs` around lines 2024–2163, the `/* c */ + p`, `(Func<int>)… /* d */`, `p + … /* c */`, `/* d */!`, and `// c` cases. No new test.

**Defects found:** none. Nothing above fails against the requirements as written. Cells 3 to 9 are visible values that no test pins yet.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3004 analyzer | Not involved: the diagnostic and its location are unchanged |
| RH3004 code fix | Must change: the trivia span that decides the expression body. The XML summaries of `GetExpressionBody` and `CreateLambdaExpression` must stop restricting the rule to parenthesized positions (FC-031). The trivia placement, the parentheses, and the registration guards must stay |
| Fix All (`DocumentOrderFixAllProvider`) | Must stay; covered by cell 8 |
| RH3004-013 binding check | Must stay. It binds the lambda that `CreateLambdaExpression` actually writes, so the switch from a block body to an expression body is checked by the binder and not predicted. Probes in `/tmp/rh3004sk/bind` and `bind2`: `M(Func<int>)` plus `M(Action)` is fixed with either body; `M(Func<int>)` plus `M(Expression<Func<int>>)` gives `no-fix-offered` for no comment, a comment in front of `}`, and a comment behind `}` alike. No input turned up that flips from offered to withheld |
| `Reihitsu.Formatter` | Not involved: no phase changes. The fix keeps going through `FormatNodeInDocumentAsync` |
| `Reihitsu.Core` | Not involved |
| Rule page `documentation/rules/RH3004.md` | Not involved: it states nothing about comments beyond the general notes |
| Spec RH3004 and the change doc | Already changed. Amend the change doc as described under *Internal choices* |
| Tests | Must change: new tests for cells 1–9. The operand tests stay as they are |

## Refuse option

**Withhold the fix** for a single-return anonymous method that has a comment behind `}` in a non-operand position.

- Cost: a new guard.
- Visible effect: the fix would be withdrawn where it is offered today, which contradicts the maintainer's answer A.
- The requested change costs less: it removes the position condition from one check, a net deletion of production lines, with no new type or mechanism.
- The class is rare (see *Premise*), but refusing costs more than doing the change, so I do not recommend it.

**Leave as written** (the formatter): not applicable, because the formatter does not write this node.

**Declare the shape unsupported.**

- Candidate shape: a comment in the trailing trivia of an anonymous method's closing brace, from the `}` through the end of its line, except where no comment stands there.
- What it would delete: only the position-dependent check in `GetExpressionBody`, which this change removes anyway. So the declaration would delete nothing the change leaves behind, and a shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*).
- Common code it would refuse: `Run(delegate () { … } // explain` with the `);` on the next line, a common habit in older code.

I do not recommend it, and nothing here needs escalation 10.

The neighbouring statement-terminator shape is already declared as FMT-UNSUP-017.

**Simpler option:** _None._ The change is already the smallest one.

## Output questions

_None._ The answer A covers the positions and the neighbours. Cell 3 (withheld today, offered under A) and cell 4 (the gap kept as written) follow from that answer together with unchanged requirements: RH3004-006 and RH3004-008 for cell 3, and the trivia statement of RH3004-003 for cell 4. They are answered-pattern cases for the lead to record. They are not open.

## Internal choices

- **Change doc completeness.** Its *Visible output changes* section lists only body-shape changes. I recommend it also list cell 3: "the fix is now offered for a single-return anonymous method with a comment behind its closing brace that only the block-body path withheld: a tab in front of a moving line (RH3004-006), a comment over several lines in the parameter list, or a block over several lines inside an interpolation (RH3004-008, second and third conditions)". It should give one before/after pair, such as `TabC.cs`, today `no-fix-offered`, after `p = () => 1 /* c */;`. This changes no output beyond what A already decides; it only makes the record complete.
- **Gap wording.** RH3004-003's new paragraph says the trailing trivia is written behind the lambda. Read literally, that includes the whitespace in front of the comment, which is what both carriers do today. I recommend adding "as written, with the whitespace in front of the comment", so that nobody reads "a comment behind the brace" as the comment alone with its spacing normalized. This is wording only. If the implementation turns out to normalize the gap, that is a test result to report, not a reading to choose.
- **Non-goal list.** "a `)`, `,`, or `;` on the next line" reads as a complete list. The `//` case can also leave a `:` (conditional), a `}` (initializer), or a `,`/`}` (switch arm) on the next line. I recommend "the code on the next line, such as `)`, `,`, `;`, `:`, or `}`". This is wording only.

## Issue goals

- Goal "the maintainer has chosen A or B": met (A).
- Goal "RH3004-003 states the choice for every position": met by the token-ownership wording. The spec author was right to reject a list of positions.
- Goal "a test per position pins it": keep it, and widen it to the parent cells in cell 2 and the flip cells in cell 3. Because the rule is drawn by token ownership and not by parent, one test per parent is only a regression net, but it is cheap and it matches the *Parents* matrix. Widening changes no visible output.

## Architecture findings

_None._ Before this change, the rule "the `}`'s trailing trivia is behind the anonymous method" was stated in RH3004-012 for operand positions only and was decided in code by a position test. The change brings it to one statement (RH3004-003, which RH3004-012 points to) and one decision.

## Follow-up candidates

_None._ The `//` case's `)` on the next line, which the formatter indents one level and the fix leaves in place, is pre-existing and identical on `main`'s block-body path. It is outside the node the fix formats, and the new non-goal states it, so it is no follow-up.
