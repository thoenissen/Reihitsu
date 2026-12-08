Role: skeptic
Commit: 001559c8
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside. Inputs read: thoenissen/Reihitsu#1774 and its one comment (agent text), `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the spec diff f487f27d..3af67046, and the change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`. Every fixture below lives in `/tmp/sk1774/<dir>`. Each was run with `scripts/apply-fix.sh <RH####> /tmp/sk1774/<dir>` or with `--diagnostics-only` on the source of this commit (the same as `main` f487f27d). LF and CRLF agree in every run unless a run says otherwise.

## Premise

Real. The callers are the code fixes of the eleven rules, applied in the IDE through the analyzer package. Each provider hands the whole construct to the formatter: `ReihitsuFormatter.FormatNodeInDocumentAsync` for RH5101–RH5308 and RH5403, and `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` for RH5404 and RH5417. The parts are therefore formatted, which the lead's intake runs and my runs show:

- RH5403, `/tmp/sk1774/r5403/b_header_lambda.cs`: `if (Q(() => { return  1; })) { a++; }` becomes `if (Q(() =>⏎{⏎return 1;⏎}))⏎{⏎a++;⏎}`.
- RH5404, `/tmp/sk1774/r5404/a_multi_declarator.cs`: `class C { int  a, b; int M() => a; }` becomes `int a;⏎int b;⏎int M()⏎{⏎return a;⏎}`. The field is split and the expression body is converted.

This is a behavior change, not a bug: `fix-layout-scope.md` kept the formatting of the parts until the write-back step exists. The severity claim is right. It is cosmetic, it loses no code, and it is a real P9/SHARED-FIX-006 overreach.

One fact from handover 01 is wrong: "RH5403 and RH5417 never meet a multi-line part". Both reach one:

- RH5403, `/tmp/sk1774/r5403/a_else_multiline.cs`: `if (a > 0) { a++; } else {⏎                N(1,⏎                  2);⏎        }` is reported and fixed. The `else` block's statement `N(1,⏎2);` is a part that spans lines.
- RH5417, `/tmp/sk1774/r5417/a.cs`: `int P { get { return _x; } set {⏎                _x = N(1,⏎                    2);⏎            } }` is fixed. On `main`, `2);` ends up in column 19, aligned. Under answer A, `_x` moves from column 16 to 12, so `2);` moves from column 20 to 16.

SHARED-FIX-013 covers both generically, so no spec text is missing for them. They are candidates for tests, and the change doc's "RH5403/RH5417 meet no multi-line part" framing should go.

## Mechanism and candidates

_N/A._ This is a behavior change. The candidate set comes from the providers: the eleven `Rules/Layout/RH5xxx*CodeFixProvider.cs`. Each one's construct and parts are the ones its rule spec names. The parts are `ArgumentSyntax`, `ExpressionSyntax` elements, `PatternSyntax`, `StatementSyntax` directly in a `BlockSyntax`, and `MemberDeclarationSyntax`/`EnumMemberDeclarationSyntax`. The heads and targets are the object creation's `new …` and `AssignmentExpressionSyntax.Left`.

## Breaking inputs

Failure classes that reach the change: FC-007, FC-008, FC-026, FC-027, FC-022, FC-004/FC-019/FC-020/FC-021, FC-003, FC-030, FC-044, FC-046, FC-017, and FC-031. The provider comments and the Fix All scenario comments that describe "the outer fix formats the inner one" become stale.

### Defect 1 — the construct's shape is decided on parts the formatter has already joined (FC-007)

SHARED-FIX-013's shape condition names only FMT-BREAK-012 and FMT-BREAK-013. RH5308 makes the same decision under FMT-BREAK-018, but the spec does not cover it there.

`/tmp/sk1774/r5308/a_join.cs`:
```csharp
        var r = a ? s
            .Length : 2;
```
- This input is reported: `a_join.cs(5,19)-(5,20): RH5308`.
- `main` gives `var r = a ? s.Length : 2;`. The formatter joins `s.Length` and then keeps the conditional on one line.
- Under the draft as written, the formatter's layout stays on one line and the part is written back with its line break and a shift of 0. The result equals the input, so the diagnostic stays reported. That is `no-progress`, which violates SHARED-FIX-001.
- Judged on the part as kept, the result is the output below. `/tmp/sk1774/r5308out/a_option_a.cs` gives `no-diagnostic`:
  ```csharp
          var r = a
                      ? s
                .Length
                      : 2;
  ```

Class matrix: rule × whether the formatter's one-line/wrapped decision depends on a join inside a part.

| Rule | Shape decision depends on a join? | Evidence |
|---|---|---|
| RH5101 | yes, FMT-BREAK-012. Covered by the draft | `F(⏎out⏎var v, 1)`, handover 02 |
| RH5102 | yes, FMT-BREAK-013. Covered by the draft | `M(x⏎+= 1, y, y)`, handover 02 |
| RH5308 | yes, FMT-BREAK-018. **Not covered**: fails | `r5308/a_join.cs` above |
| RH5303 | no. It stays wrapped on `main`: `{⏎s.Length,⏎2⏎}` | `/tmp/sk1774/r5303/a_join.cs` (`new List<int> { s⏎.Length, 2 }`) |
| RH5305 | no. It stays wrapped on `main` | `/tmp/sk1774/r5305/a_join.cs` (`[s⏎.Length, 2]`) |
| RH5306 | not reached. A reported list pattern has every inner pattern on one line (RH5306-001) | `/tmp/sk1774/r5306/a_join.cs`: `no-diagnostic` |
| RH5307 | not reached (RH5307-002) | `/tmp/sk1774/r5307/a_join.cs` (`m[s⏎.Length, 2]`): `no-diagnostic` |
| RH5304, RH5403, RH5404, RH5417 | no. Parts always get their own lines | — |

In every rule, keeping or joining the line break inside the part is the open question 02 Q1. Its option B changes RH5303 and RH5305 too: `s⏎.Length` kept, or `s.Length`. The question must name all of these rules (see *Output questions*, 2).

### Defect 2 — a column anchored behind a kept part on the same line (FC-007, FC-044)

RH5304's construct starts with the assignment target, which is a part. The opening brace stands behind that target on the same line, and FMT-INDENT-023 lays out the elements and the closing brace from the brace's column. When the target is an implicit element access, the kept target is wider or narrower than the formatted one.

`/tmp/sk1774/r5304/a_indexer_target.cs`, which compiles: an object initializer of `new X` holding `[1+2] =⏎{⏎1,⏎2⏎}`. `main` gives:
```csharp
                    [1 + 2] = {
                                  1,
                                  2
                              }
```

Two candidate outputs keep the target as `[1+2]`. I checked both with `scripts/apply-fix.sh --diagnostics-only RH5304 /tmp/sk1774/r5304out`:
- `a_formatter_columns.cs` writes the kept target into the formatter's columns, which were computed for `[1 + 2]`: brace in column 28, elements in column 34. It is reported again: `a_formatter_columns.cs(14,21)-(17,32): RH5304`.
- `b_relative_columns.cs` lays out the elements and the brace from the kept brace's column: elements in column 32, closing brace in column 28. It gives `no-diagnostic`.

SHARED-FIX-013 does not say which of the two it requires. Its "first token placed where the formatter's layout places it" literally gives the first one. Class matrix: something the formatter places behind a part on that part's line.

| Rule | What follows a part on its line | Fails? |
|---|---|---|
| RH5304 | `= {` behind the target, with lines anchored to `{` | yes, for any target whose kept width differs from the formatted one: an indexer `[1+2]`, `[ 0 ]` |
| RH5303 | the brace starts its own line at the column of `new` | no |
| RH5306 | the designation behind `]` | no. The column of `]` is the formatter's |
| RH5307, RH5404 enum members, RH5303 complex element on one line | the next part behind `, ` | no line is anchored. Only the gap text, which the RH5307 example `m[1+2, 2]` shows, and the "first token placed where the formatter's layout places it" wording, which contradicts that example. Spec wording: the position is the formatter's gap behind the kept part |
| RH5101, RH5102, RH5305, RH5308, RH5403, RH5404, RH5417 | parts start their own lines; anchors are the construct's first token or a delimiter | no |

### Defect 3 — Fix All over nested constructs (FC-008)

RH5101, RH5102, RH5403, and RH5404 return `WellKnownFixAllProviders.BatchFixer`. All four `GetFixAllScenario` overrides pin a nested construct of the same rule. The code comments there (RH5101 tests line 1234, RH5102 line 2280, RH5403 line 1139, RH5404 line 3082) state that they rely on the batch fixer discarding the inner change "while the outer rewrite already carries the correctly formatted nested call". Under SHARED-FIX-013 the outer rewrite no longer carries it. The inner fix is computed on the original document, from the inner construct's original column. The expected final texts of these four scenarios do not change, because their parts hold nothing to keep. So the existing scenarios pin the SHARED-FIX-002 cell, and no new test is needed for it. RH5303–RH5308 and RH5417 use `DocumentOrderFixAllProvider`.

### Spec conflict — RH5404-004 still has the outer fix lay out a nested type

RH5404-004's text says: "between the closing brace and the semicolon of a type nested inside the reported declaration … the fix removes that semicolon as RH5404-003 and FMT-STRUCT-031 state". Its last example (`class H { class I { int _x; } /* c */; }`) shows `I` laid out and its `;` removed. Under SHARED-FIX-013 and RH5404-003, `I` is a part: its `;` is its own token, and `/* c */` lies between its tokens. So the fix of `H` keeps `class I { int _x; } /* c */;`. `I`'s own fix is withheld (RH5404-004), which leaves `I` reported with no fix. `main` (`/tmp/sk1774/r5404/b_nested_semicolon.cs`) fixes both in one go. Three existing tests assert the old output and must be updated or retired:
- `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`
- `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers`
- `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`

### Candidate inputs for the test implementer

"Existing" names a test that already pins the cell; otherwise none found, because the behavior is new.

1. **The shape class (Defect 1).** RH5308 `a ? s⏎.Length : 2`; RH5101 `F(⏎out⏎var v, 1)`; RH5102 `M(x⏎+= 1, y, y)` and `M(e⏎.B, y, y)`; RH5303 and RH5305 elements `s⏎.Length`. The outputs depend on the answer to *Output questions* 2.
2. **The anchored column (Defect 2).** RH5304 `[1+2] =⏎{`, plus an identifier target, `L`, as the side that holds.
3. **Nested constructs, one application and Fix All.** RH5101, RH5102, RH5403, RH5404: existing `GetFixAllScenario` of each. RH5303 (object creation in an element), RH5305 (a collection expression in an element), RH5308 (a parenthesized conditional that spans lines): none found.
4. **A multi-line part in every rule that reaches one.** RH5101, RH5102, RH5303, RH5304, RH5305, RH5308, RH5404, RH5403 (`r5403/a_else_multiline.cs`), and RH5417 (`r5417/a.cs`). Shift right, none, and left.
5. **The withholding boundary (FC-003).** A later line with exactly as much whitespace as the left shift, and one fewer. A tab in front of the first line and in front of a later line of a multi-line part. A tab inside a single-line part between tokens (`1+→2`), which is kept and not withheld; `main` replaces it.
6. **Strings and comments in a multi-line part (FC-022).** A raw string moving left and right, including a whitespace-only content line under a left shift. A verbatim string line, which keeps its column. A verbatim interpolated string with a line that starts in a hole. A `/* */` comment spanning lines. A comment line in column 0. A directive line (`#if`/`#endif` with disabled text), and `#pragma`, inside an RH5404 member or an RH5403/RH5417 statement. RH5101 and RH5102 withhold every comment and directive in the list, so they are excluded.
7. **Trivia in a gap (matrix).** For RH5404 members and RH5403 statements, and for RH5305 elements where RH5305 allows the trivia: none, `/* */`, `/** */`, `#if … #endif`, and `#pragma` × on the part's line in front of its first token, on a line of its own, and an end-of-line `//` behind a part's last token. This checks the part/gap boundary: trivia outside a part is the formatter's.
8. **Documentation-comment ownership (matrix, RH5404).** `///` and `/** */` in front of the first attribute list (gap, formatter); between two attribute lists, between attributes and modifier, and between modifiers (inside the part, kept); and in front of a member without attributes and modifiers (gap). The member must keep its documentation.
9. **Picking by position and identical parts (FC-026).** Lists of one, two, and three or more parts. Two parts with the same text but different spacing, `M(⏎1+2, 1 + 2)`, so the write-back cannot map a part by its text.
10. **Structural transforms that change a part's tokens or count.** RH5404 `int  a, b;` (`main` splits the field), an expression-bodied method, `[A, B]` attribute lists, and a nested empty `class B { }` (`main` turns it into `class B;`). RH5404 enum members `A=1, B`. RH5303 head `new  List<int>( 1 )`.
11. **Blank lines.** Between two statements or members, which stay. Between a delimiter and a part: RH5308 `a ? 1 :⏎⏎2`, where `main` removes the blank line; see *Internal choices*. Between list elements, RH5101 `1,⏎⏎2` and RH5305 `1,⏎⏎2`, where `main` keeps them (measured, `/tmp/sk1774/blank`).
12. **Cost (matrix).** An argument list of about 2000 arguments, and initializers nested about 100 deep, through the RH5101/RH5303 fixes.
13. **Tab across phases (matrix).** A node-level target with a tab in the whitespace in front of the construct's line, × shift right, none, and left of a multi-line part, × a wrapped argument anchored to it.
14. **The trailing multi-line argument** in *Output questions* 1, once it is answered.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers of the eleven rules | must stay; no reporting change is requested |
| Code fixes of the eleven rules | must change |
| Fix All, RH5101/RH5102/RH5403/RH5404 (`BatchFixer`) | involved. The existing nested scenarios decide whether SHARED-FIX-002 still holds (Defect 3) |
| Fix All, the others (`DocumentOrderFixAllProvider`) | must stay |
| Shared write-back step (new type) | must change; escalation 9 already answered with "build it" |
| `Reihitsu.Formatter` node-level entry points | open; see *Architecture findings*. The spec draft puts no requirement on the formatter |
| `Reihitsu.Core`, `SyntaxIndentationUtilities.TryShiftMovedLines` | involved as the existing owner of the moved-code line classification; see *Refuse option* |
| Rule pages under `documentation/rules/` | not involved; I agree with handover 02 |
| Specs | must change again: SHARED-FIX-013 (Defects 1 and 2, the gap wording, the blank-line clause), RH5308-004, RH5403-003, RH5417-003, RH5404-004 |
| Change doc | must change: entries are missing for the RH5404 multi-declarator field, the RH5404-004 nested semicolon, multi-line parts in RH5403 and RH5417, RH5303 heads and RH5304 targets with internal spacing, the withholding instances of RH5404-005/RH5303, and the RH5308 shape |
| Tests | existing expectations of these rules change wherever a part held code that formatting changes, including the three RH5404 tests above |

## Refuse option

- **Withhold the fixes for constructs whose parts formatting would change.** Deciding "would change" means running the formatter, so it is not a cheap check. The class is common (`1+2` in an argument, a lambda argument), so this option is not viable.
- **Keep `main`'s output (option C).** The maintainer rejected it with answer 2A.
- **Declare a shape unsupported.** No shape: I agree with handover 01. The only candidate is multi-line verbatim strings, comments, and disabled text inside a part. Declaring it would refuse common files and delete no special case.
- **Narrower options for the two defects.**
  - RH5304: withhold the fix where the target is not an identifier. This is a cheap check on the node kind of `AssignmentExpressionSyntax.Left`. The class is rare: an implicit element access with a nested collection initializer in an object initializer. Alternatively, make the target part of the construct, formatted as on `main`. The visible difference is `[1+2]` against `[1 + 2]`.
  - RH5308: the output must be decided first (*Output questions* 2).
- **Existing helper.** `SyntaxIndentationUtilities.TryShiftMovedLines` in `Reihitsu.Core` already shifts the lines of moved code under SHARED-FIX-007. It writes blank lines empty and keeps a comment line in column 0 and a directive line in their column. It differs from SHARED-FIX-013 in three places:
  - it refuses where SHARED-FIX-013 keeps the column of a line inside a multi-line verbatim string, comment, or disabled text;
  - it refuses raw strings, which SHARED-FIX-013 moves;
  - it counts a tab as one column, where SHARED-FIX-013 withholds.

  One owner of the per-line decision with two modes avoids a second copy (FC-015). That is the lead's call.

## Output questions

**1 · RH5102 · Arguments should either all be on one line or each on its own line — a trailing argument that spans lines and whose later lines are indented from the statement, not from the argument (`shape`; the same for a member on the opening-brace line in RH5404-005, and for an element on the brace line in RH5303)**

This shape is common, and it follows answer 1A exactly. The maintainer saw 1A only with parts whose later lines were already placed relative to their first line.

Input (`/tmp/sk1774/lam5102/a.cs`, reported and fixed on `main`):
```csharp
        return d.GetOrAdd(key, k =>
        {
            return k.Length;
        });
```

Before (`main`, measured):
```csharp
        return d.GetOrAdd(key,
                          k =>
                          {
                              return k.Length;
                          });
```

After, A (answer 1A as recorded): `k` moves five columns to the left, from column 31 to 26, and so does every later line. `/tmp/sk1774/lam5102A/a.cs` compiles and gives `no-diagnostic` for RH5102.
```csharp
        return d.GetOrAdd(key,
                          k =>
   {
       return k.Length;
   });
```

After, M (recommended): a part that spans lines and whose shifted later lines would start left of the indentation of the line the construct starts on (here column 8) is laid out as on `main`, its code formatted. Every other part keeps its code as 1A states.
```csharp
        return d.GetOrAdd(key,
                          k =>
                          {
                              return k.Length;
                          });
```

Why M: under A, the fix turns common, well-laid-out code into a lambda body left of its own statement. Formatting the document then moves all of it again. M keeps 1A's examples unchanged: there `+ c` lands in column 14 and `int  y` in column 14, both right of column 8.

The same rule decides RH5404-005. `/tmp/sk1774/w5404/a.cs`, `class C { void M()⏎    {⏎        M();⏎    } }`, is fixed on `main` into a normal class. Under A, `void` moves six columns to the left, the line `    {` cannot move, and the fix is withheld (SHARED-FIX-013, *Withholding*). Under M it is laid out as on `main`. The 1A answer calls this withholding a rare class. For this shape it is the normal outcome, and the shape is the one RH5404-005 exists for.

`M(a, x =>⏎{⏎return x;⏎});` (`/tmp/sk1774/lam5102/b.cs`) gives under A `{` in column 5, left of `M` in column 8 (`/tmp/sk1774/lam5102A/b.cs`). Under M it gives `main`'s layout.

**2 · RH5308 · Conditional expressions should be formatted correctly — a line break inside a branch that formatting would join (widens the open question 02 Q1 to RH5308, RH5303, RH5305)**

Input (`/tmp/sk1774/r5308/a_join.cs`):
```csharp
        var r = a ? s
            .Length : 2;
```
Before (`main`, measured): `var r = a ? s.Length : 2;`

After, A (as 02 Q1's option A, with FMT-BREAK-018 added to SHARED-FIX-013's shape condition). `/tmp/sk1774/r5308out/a_option_a.cs` gives `no-diagnostic`:
```csharp
        var r = a
                    ? s
              .Length
                    : 2;
```
After, B (as 02 Q1's option B): `var r = a ? s.Length : 2;`

The draft as written gives neither. It gives the input back, which is still reported. Under B, RH5303 and RH5305 elements also lose the kept line break: `s⏎.Length` becomes `s.Length`, as on `main`. I recommend asking this together with 02 Q1, with one answer for all rules. 02 Q1 currently names only RH5101 and RH5102.

**3 · RH5308 · the condition of a nested conditional (answered-pattern candidate)**

Input (`/tmp/sk1774/r5308/b_nested_condition.cs`): `var r = a ? 1⏎            : b==c ? 2 : 3;`.

Before (`main`, measured):
```csharp
        var r = a
                    ? 1
                    : b == c
                        ? 2
                        : 3;
```
RH5308-004 lists "the condition" in the singular, so `b==c` is either a part (kept as `b==c`) or construct (`b == c`). The issue's answer "only the list's line breaks change; the interior of an element stays as written" gives one output: kept. I recommend the lead record it as following that pattern and have the spec say "the condition of each conditional in the construct". Change 6 of the change doc ("laid out with the outer one") then needs the same precision.

## Internal choices

- **SHARED-FIX-013 *First line*: placement or gap.** "Placed where the formatter's layout places it" contradicts RH5307's `m[1+2, 2]` for a part behind another part on the same line. Recommendation: the gap in front of the part is the formatter's, and the column follows the kept code in front of it. This matches the example and Defect 2's `b_relative_columns.cs`.
- **SHARED-FIX-013 *Construct around the parts*: blank lines.** "Between the last token of one part and the first token of the next" and "between a delimiter and the part next to it" both cover a gap that holds a delimiter, such as `,`, `?`, or `:`. Recommendation: the "stay as written" clause covers only gaps with no delimiter between the parts (statements, members). This gives `main`'s output for RH5101, RH5305, and RH5308 (measured above) and matches the change doc's claim that this is visible only for RH5404 `K`.
- **RH5403-003 / RH5417-003: statements in the header.** "The statements inside it that stand directly in a block" literally includes the statements of a lambda in the header (`r5403/b_header_lambda.cs`). The change doc's *What stays* and the new RH5403 non-goal leave the header as on `main`. Recommendation: narrow the wording to the statements of the construct's own bodies. That gives no visible change and keeps the header with thoenissen/Reihitsu#1140. RH5417 has no matching non-goal line, although the change doc's *What stays* names its signature.
- **RH5404-004.** Recommendation: record the nested semicolon as following decision 1, update RH5404-004's text and example, and list the consequence (the nested type stays reported with no fix) in the change doc.
- **Tab handling.** Withholding (the draft) differs from member moves, which count a tab as one column, and from the existing helper. Both are cheap. Withholding for a rare class puts nothing in question. Recommendation: keep the draft, unless one shared helper is chosen; then follow that helper.

## Issue goals

- **"The shared step exists" and *Files or areas* `src/Reihitsu.Analyzer.CodeFixes/Core/`.** This is a prescribed placement. Defects 1 and 2 are decisions of the line-break and indentation phases (*Architecture findings*), so where the step lives is the implementer's and the lead's choice, not the issue's. Dropping the placement changes no visible output.
- **"Nested constructs are corrected by one Fix All application".** Keep. This is SHARED-FIX-002 restated, and Defect 3 shows it is at risk for the four `BatchFixer` rules.
- **"Also to cover: header and RH5110 narrowing".** Drop from this run, as handover 02 did; it is tracked on thoenissen/Reihitsu#1140. No visible change.
- **"The maintainer decided the target behavior … RH5303–RH5308: only the list's line breaks change".** Handover 02 extended "parts" to RH5303's head and RH5304's target. Those are not elements, but the answer's "only the line breaks change" gives the same output, so the extension follows the pattern. The change doc should show an input where the extension is visible: `new  List<int>( 1 )`, `[1+2] =`.

## Architecture findings

Two decisions depend on the parts as kept, and both are owned by formatter phases:

1. **One line or one part per line** (FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-018), owned by `LineBreakPhase`.
2. **The column of a delimiter and the lines anchored to it, behind a kept part on the same line** (FMT-INDENT-023 for RH5304), owned by `IndentationPhase`.

A write-back step that reads the formatter's result on formatted parts gets both wrong: Defect 1 gives no progress, and Defect 2 gives a re-reported result. If it then adjusts that result itself, it predicts those phases. That is the FC-044 cause in findings.md's second form, "a component predicts another's behavior". The safe shape reads both decisions from a formatter run in which the phases see the parts as kept.

The issue's comment folds in thoenissen/Reihitsu#1605's "layout-only mode for the node-level entry point" as the same design. These two decisions support that framing. They also bear on the escalation-9 answer, which confirmed "a shared step in the code-fix layer". If the step needs a formatter entry-point change, that is a different structure. The lead decides whether the answer covers it or the maintainer is asked again.

Inputs: `r5308/a_join.cs`, `r5304/a_indexer_target.cs`, and RH5102 `M(x⏎+= 1, y, y)`.

## Follow-up candidates

- **RH5403/RH5417 statements in the header.** Lambdas or anonymous methods in an `if`/`while`/`using`/`foreach` header of a reported statement are formatted with the header (`r5403/b_header_lambda.cs`: `return  1;` becomes `return 1;`, and the lambda block is spread over lines). This belongs with the header narrowing on thoenissen/Reihitsu#1140. It is not a new issue; add it there as a case.
- **SHARED-FIX-010 and the parts.** The fixes stay withheld when an unsupported shape (FMT-UNSUP-*) lies inside a part, although the part is now kept as written. Narrowing that guard is a change of its own. It puts no output of this run in question.
