Role: skeptic
Commit: 3f29bf745c911dd260266f53bedcc2935ed940a6
Verdict: output question

Read against the spec diff and the change doc `sdd/changes/2026-12/moved-strings-and-comments.md` on `origin/main...HEAD`, the maintainer's answers 1B and 2A, and lead decisions 1–5 in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. All fixtures are under `/tmp/sk/`, outside the repository.

## Premise

Real, and reached by a caller: the RH7004 code fix (the lightbulb on `using` and Fix All) and the RH3004 block-body path. The analyzers report the cases, and today the fixes withhold. Check of the issue's input (`/tmp/sk/premise/issue.cs`: the issue's method body in a class with `Open()` and `Use(Stream, string)`):

```
scripts/apply-fix.sh RH7004 /tmp/sk/premise
== issue.cs [LF] == no-fix-offered
== issue.cs [CRLF] == no-fix-offered
```

The decision is made in one place. `SyntaxIndentationUtilities.TryShiftMovedLines` (`src/Reihitsu.Core/SyntaxIndentationUtilities.cs`) refuses any shift other than zero when a line starts inside a span from `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines`. On the RH3004 side, `WithholdsFixForLines` (`RH3004UseLambdaSyntaxCodeFixProvider.cs`) withholds the block-body path for any carrier.

The intake facts in `00-lead.md` are confirmed by the code: the issue comment's input is not reported, and its one-`return` twin is already fixed. The "regular" kind the issue names cannot span lines on its own: a regular string lexes as unterminated at the end of its line. Severity is right for an enhancement. A verbatim SQL string after `using var cmd` is common code, so the change gives back real coverage.

## Mechanism and candidates

_N/A_ — this is a behavior change. The candidate carriers come from the dispatch in `GetStringsAndCommentsSpanningLines`, by node and trivia kind:

- `StringLiteralExpression`: verbatim `@"…"`, and raw `"""`. A regular string cannot span lines.
- `Utf8StringLiteralExpression`: verbatim `@"…"u8` and raw `"""…"""u8`.
- `InterpolatedStringExpressionSyntax`: `$"` (only a hole spans lines), `$@"`, `@$"`, and `$"""`/`$$"""`.
- `MultiLineCommentTrivia` (`/* */`) and `MultiLineDocumentationCommentTrivia` (`/** */`).
- Disabled text is decided separately (`StartsInsideContent`) and stays withheld.

## Breaking inputs

Classes that reach the change:

- FC-001, FC-003, FC-015, FC-016: the shared helpers below have other consumers.
- FC-007: a new RH diagnostic in the result. This is a defect class of the spec as written; see `Output questions`.
- FC-008: Fix All.
- FC-019 and FC-021: comments.
- FC-022: raw, verbatim, and comment-looking text.
- FC-027: nesting.
- FC-033: LF and CRLF.
- FC-040: `/** */` under both documentation modes.
- FC-046: cost.

Every cell below runs under LF and CRLF.

**Found defect class (FC-007) — a raw string literal whose opening quotes stand on a line that keeps its column.** The spec moves the literal's content and closing lines by the shift while its opening line stays. The value is kept, but RH5202 reports the result, though the input was RH5202-clean. I checked every member that compiles. Axes: what the kept line starts inside (verbatim or non-raw interpolated tail; `/* */` tail), and the fix (RH7004; RH3004 block body). All members fail:

| Member | Input | Output per spec | RH5202 on input → output |
|---|---|---|---|
| RH7004, verbatim tail | `/tmp/sk/rh5202/in.cs`: `Run(@"a` / `", """` / `   x` / `   """);` | `/tmp/sk/rh5202/out.cs`: `x` and closing quotes at column 7, opening quotes at column 3 | no-diagnostic → `out.cs(14,4)-(16,11): RH5202` |
| RH7004, comment tail | `/tmp/sk/rh5202b/in_comment.cs`: `/* one` / `   two */ var t = """` (quotes at col 26) / `x`, `"""` at col 26 | `out_comment.cs`: raw lines at col 30, opening at col 26 | no-diagnostic → `out_comment.cs(10,27)-(12,34): RH5202` |
| RH3004 block body, verbatim tail | `/tmp/sk/rh5202b/in_3004.cs`: `Action f = delegate ()` with the `Run(@"a` / `", """` body | `out_3004.cs`: shift +11, raw lines at col 14, opening at col 3 | no-diagnostic → 1 diagnostic |

Commands: `scripts/apply-fix.sh --diagnostics-only RH5202 /tmp/sk/rh5202` and `… /tmp/sk/rh5202b`. All outputs compile (`scripts/compile-fixture.sh`). On `main`, `scripts/apply-fix.sh RH3004` on `in_3004.cs` gives `no-fix-offered`. Raw literals nested in the hole of a non-raw interpolated string are the same axis seen from the other side: see the second input of the output question.

**Must-stay cells of the shared helpers.** The change has to differ between consumers:

- `TryShiftMovedLines` is also called by `OrderingMoveSafety` (RH7102, RH7103, RH7107, RH7108, RH7109).
- `HoldsTabInFrontOfMovingLine` is also called by `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (SHARED-FIX-013: RH5101, RH5102, RH5109, RH5303–RH5308, RH5403, RH5404, RH5417).
- `KeepsItsColumn` is also read by the formatter's `KeptPartLayout`.

| Cell | Expected | Existing test |
|---|---|---|
| Shifted member holding a verbatim string, raw string, `$@"` hole line, `$"` hole, or comment over two lines | no fix (SHARED-ORDER-010, unchanged) | `NoCodeFixWhenAShiftedConstantHoldsAVerbatimStringOverTwoLines` (RH7102), `NoCodeFixWhenAShiftedMethodHoldsARawStringOverSeveralLines` (RH7103), `NoCodeFixWhenAShiftedAccessorHoldsAVerbatimStringOverTwoLines` and `…InterpolatedVerbatimStringWhoseSecondLineStartsAtAHole` (RH7107), `NoCodeFixWhenAShiftedFieldHoldsAVerbatimStringOverTwoLines`, `…ACommentOverTwoLinesInItsLeadingTrivia`, `…AnInterpolatedStringWhoseHoleSpansLines` (RH7109) |
| SHARED-FIX-013 part holding a verbatim string whose later line starts with a tab | no fix, as today (SHARED-FIX-013 unchanged) | none found |

The SHARED-FIX-013 cell is quoted, with a byte-exact tab (`rg` confirms the tab on line 10):

```
printf 'class C\n{\n    void M(int a, string b, int c)\n    {\n    }\n\n    void N()\n    {\n        M(1, @"x\n\ty",\n            3);\n    }\n}\n' > /tmp/sk/fix013/tab_verbatim.cs
scripts/apply-fix.sh RH5102 /tmp/sk/fix013      → no-fix-offered (LF, CRLF)
```

The twin with four spaces in place of the tab (`/tmp/sk/fix013ctl/space_verbatim.cs`) gives `fixed` (LF, CRLF). The RH7004 and RH3004 specs now require the opposite for their own tab cell (offered). A helper change that serves them must therefore not reach this consumer.

**Cells for RH7004.** The new examples (RH7004-007, RH7004-008) and the change doc already cover: aligned raw, `$"""`, an empty raw line, verbatim, a `$@"` line at a hole, a `$"` hole spanning lines, `/* */` on its own line, `/* */` with code behind `*/`, and a tab in front of a raw line. The cells below are the rest:

| Cell | Expected (spec) | Existing test |
|---|---|---|
| `"""…"""u8` over lines | every line moves +4 | none found |
| `@"a⏎b"u8` (verbatim UTF-8) | later line keeps its column | none found |
| `$$"""` with a hole spanning lines | hole lines move +4 | none found (today `NoCodeFixForAnInterpolatedRawStringWhoseContentLineStartsAtAHole` asserts no fix and flips) |
| Verbatim string nested in a `$"""` hole | the verbatim later line keeps its column, the raw lines move | none found |
| `/* */` spanning lines nested in a `$"""` hole | the comment later line keeps its column | none found |
| `/** */` spanning lines among the statements, under both documentation modes (FC-040) | later lines keep their column | none found |
| Comment whose first line starts in column 0 and spans lines | both lines keep their column | none found |
| Comment opened behind code (`s.Flush(); /* a` / `b */`) | first line moves, later line keeps | none found |
| Whitespace-only later line of a verbatim string or of a `/* */` comment (FC-003, against the blank line outside a string) | keeps its whitespace, not written empty | none found; `WhitespaceOnlyLineAmongTheMovedStatementsIsWrittenEmpty` pins the other side |
| Whitespace-only raw content line holding a tab behind the closing-quote prefix | moves +4; value kept | none found |
| Tab in front of a verbatim later line; tab in front of a `/* */` later line | fix offered, tab kept | none found (`TabInsideAStringOnAMovedLineKeepsTheFix` is a tab inside a string) |
| Tab in front of the raw closing-quote line only | no fix | none found |
| Carrier inside a nested block or lambda among the moved statements (FC-027) | same rule | none found |
| Carrier with a `#` line outside any conditional group | fix offered (no RH7004 `#` condition) | none found |
| Hiding carrier (FMT-PIPE-033) among the moved statements | no fix (SHARED-FIX-012) | pinned centrally by `SpecExampleNoFixIsOfferedInADocumentWithAHidingCarrier` (RH3004) and the RH6024 tests; none for RH7004 |
| Carrier holding a line break other than the document's | no fix (SHARED-FIX-008) | `NoCodeFixWhenTheMovedStatementsHoldALineBreakOtherThanTheDocumentsLineEnding` covers the code; none inside a string |
| Fix All, two using declarations in a row, followed by raw, verbatim, and comment carriers (FC-008) | raw lines +8 in total, kept lines unchanged, one application | none found |
| A method with thousands of multi-line strings behind a using declaration (FC-046, list length) | finishes in time no worse than linear in lines × carriers | none found |

I checked the value of the whitespace-only raw line with a file-based program, `/tmp/sk/prog/values.cs` (`dotnet run`). `"""⏎                a⏎                  \t⏎                """` compared with the same literal shifted +4 gives `True`; the value is `a\n  \t`. The variant with the tab in front of the prefix does not compile (`CS9003`), so that cell is unreachable.

**Cells for RH3004 (block body).** The spec examples cover positive shifts, the parameter-list comment, and the comment behind `*/`, both forms. The rest:

| Cell | Expected (spec) | Existing test |
|---|---|---|
| Left shift (the block is indented deeper than the lambda's statement column) with a verbatim later line in column 0 | the kept line does not count for the leftmost line, so no re-shift | none found |
| Left shift with a raw closing-quote line left of the shift | counts, and the whole block moves as far right as that line needs | none found |
| Left shift with a whitespace-only raw line shorter than the shift | written empty, does not count, value kept | none found |
| First statement on the opening-brace line opens a verbatim string whose later line is in column 0 | the kept line does not count for "starts left of the first statement" | none found |
| Tab in front of a verbatim later line; tab in front of a comment later line | offered | none found |
| Tab in front of a raw content line | no fix | none found |
| Carrier with a `#` line in the block | no fix (condition 1, unchanged) | `FixWithheldForAStringThatHoldsALineStartingWithHash…` |
| Anonymous method holding a raw string inside the block of another one (Fix All) | both fixed in one application | none found |

The RH7004 and RH3004 tests that assert "no fix" for a carrier with no `#` line flip with this change (coverage-first: update them, do not duplicate them). RH7004: the nine `NoCodeFixFor…` tests on raw, verbatim, interpolated, comment, and hole shapes. RH3004: `FixWithheldForABlockHolding…`, `FixWithheldForAnInterpolatedVerbatimString…`, `FixWithheldForAHoleThatSpansLines`, `FixWithheldForStringsAndCommentsThatSpanLinesWithoutAnyDirective`, and the comment ones, where no first statement stands behind `*/`.

**FC-013 / SHARED-DIAG-010 check of the expected outputs.** I ran every RH5 and RH6 rule (`--diagnostics-only`) over the spec author's inputs and outputs, copied into `/tmp/sk/all`. No RH5 or RH6 rule reports an expected output without also reporting its input. The rules reported on both are RH5008, RH5020, RH5021, RH5035, RH5101, RH5104, and RH5202 (r2), all on `r1` and `r2_mixed`. RH5020 and RH5021 report the inputs `e5` and `e6` and not their outputs. The command was `for id in RH5*/RH6*: scripts/apply-fix.sh --diagnostics-only <id> /tmp/sk/all`. So the spec's own examples raise no new diagnostic; the only class found is the FC-007 class above.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7004 analyzer | must stay |
| RH7004 code fix | must change: carriers no longer withhold; the tab check ignores kept lines |
| RH7004 Fix All | must stay (`DocumentOrderFixAllProvider`); one new cell above |
| RH3004 analyzer | must stay |
| RH3004 code fix, block-body path | must change: the carrier guard narrows; the leftmost and moving-line columns skip kept lines and whitespace-only raw lines; the tab check ignores kept lines |
| RH3004 code fix, expression-body path | must stay |
| `Reihitsu.Core` `SyntaxIndentationUtilities` (`TryShiftMovedLines`, `HoldsTabInFrontOfMovingLine`, `KeepsItsColumn`) | must change for RH7004 and RH3004 only; must stay for `OrderingMoveSafety`, `ConstructPartsCodeFixUtilities`, and the formatter's `KeptPartLayout` |
| `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` | must stay (its summary names RH3004-008 and RH7004-007 as withholding consumers, so the comment goes stale: FC-031) |
| Ordering fixes (SHARED-ORDER-010) | must stay |
| SHARED-FIX-013 layout fixes | must stay |
| Formatter | not involved (no phase changes; FMT-PIPE-035 is only referenced) |
| Rule pages RH7004 and RH3004 | not involved (agreed with `02-spec-author.md`) |
| Tests | must change: flip the existing "no fix" tests and add the cells above |

## Refuse option

**Refuse:** both fixes keep withholding for every carrier, as today. The maintainer has already rejected this (1B and 2A: options D and C rejected). Its cost would be zero lines, against roughly 60–120 production lines for the requested change and no new type. The change is the issue's own fix, so escalation 9 does not apply. The class is not rare: a verbatim string after `using var` is common code. No narrower option meets answer 1B.

**Existing helpers.** The classification "a line inside a raw literal moves, a line inside another spanning string or comment keeps" already exists in the formatter: `RawStringLineUtilities.StartsInsideNestedText`/`IsNonRawStringText` (internal; `Reihitsu.Analyzer.CodeFixes` can see it, `Reihitsu.Core` cannot) and `KeptPartLayout`. `Reihitsu.Core` has `GetStringsAndCommentsSpanningLines` and `RawStringLiteralUtilities`. See `Internal choices`.

**Declaring a shape unsupported.** The run names and keeps two refusals whose shapes the precheck could recognize cheaply, so policy asks me to name each. I recommend declaring neither.

1. Shape: *a token that starts on the last line of a delimited comment spanning lines, behind its `*/`.* Span: from the `*/` through that first token. It excepts a `*/` followed only by whitespace or a line end.
   - Special cases it would delete:
     - the RH3004-008 refusal of a first statement behind `*/`;
     - RH7004-008's "code behind `*/` keeps its column" example;
     - the comment-tail member of the RH5202 class above;
     - the "tail of a multi-line comment" clause of SHARED-FIX-007 *Shared line*.
   - What it would refuse: every file with `/* …` / `… */ code`, which is uncommon but written.
   - Why not: it deletes one small guard per fix. The formatter already handles the shape (FMT-INDENT-007), so whole-file refusal buys nothing for CLI users.
2. Shape: *a string or a delimited comment spanning lines inside a parameter list.* Span: from the parameter list's `(` through its `)`.
   - Special cases it would delete: the RH3004 block-body refusal, and the RH3004-011 layout of a parameter-list comment on the expression-body path.
   - What it would refuse: every file with a multi-line comment in any parameter list. RH5035 already reports such comments, but the formatter lays them out today.
   - Why not: the run keeps a pre-existing local refusal for a rare class, which needs no declaration. If it is wanted, it belongs in a change of its own.

The RH5202 class above is not a shape to declare. Under option B of the output question, it needs no special case at all.

## Output questions

**1 · RH7004 · Using declarations should not be used, and RH3004 · Use lambda syntax — a raw string that starts on a line that keeps its column**

Input (a raw string opened behind the end of a comment over two lines):
```csharp
using System.IO;

class C
{
    void M()
    {
        using var s = new MemoryStream();
        /* one
           two */ var t = """
                          x
                          """;
        s.Flush();
    }
}
```

Input (a raw string inside a hole of a verbatim interpolated string):
```csharp
using System.IO;

class C
{
    string M()
    {
        using var s = new MemoryStream();
        var t = $@"a{"""
                x
                """}b";

        return t;
    }
}
```

Before (`main`): no fix offered for either.

After, A: the raw string's own lines move with the statements, while the line its opening quotes stand on keeps its column. In the first input the literal no longer lines up with its opening quotes, and "Raw string literals should be formatted correctly" is then reported on it. In the second input the raw string's lines stay where they are:
```csharp
        using (var s = new MemoryStream())
        {
            /* one
           two */ var t = """
                              x
                              """;
            s.Flush();
        }
```
```csharp
        using (var s = new MemoryStream())
        {
            var t = $@"a{"""
                x
                """}b";

            return t;
        }
```

After, B (recommended): every line of the raw string moves exactly as the line of its opening quotes moves. In the first input that line keeps its column, so the literal stays as written. In the second input that line moves, so the literal moves with it:
```csharp
        using (var s = new MemoryStream())
        {
            /* one
           two */ var t = """
                          x
                          """;
            s.Flush();
        }
```
```csharp
        using (var s = new MemoryStream())
        {
            var t = $@"a{"""
                    x
                    """}b";

            return t;
        }
```

After, C: no fix offered for either; the diagnostic stays.

The neighbouring shape is unchanged under every option. A raw string opened on an ordinary statement line (the issue's input) moves with the statements, as RH7004-008's first example shows. The same holds for the RH3004 block body: a raw string opened behind the end of a verbatim string's last line keeps its lines under B, and is reported as above under A.

Why B: the literal keeps its value under all three options, and only B leaves code that no other rule then reports, because the raw string moves as one piece with its first line.

## Internal choices

- **One owner of the line classification.** The fixes need, in `Reihitsu.Core`, the decision the formatter already makes for FMT-PIPE-035 (`RawStringLineUtilities`, `KeptPartLayout`). A private third copy in Core risks drift (FC-015). Recommend that the fixes and the formatter share one predicate. That probably means moving the formatter's per-line predicate into Core, which the formatter already references. The alternative, a separate Core implementation, works but adds a second statement of one rule. Neither changes visible output.
- **Keep the other consumers out.** `TryShiftMovedLines`, `HoldsTabInFrontOfMovingLine`, and `KeepsItsColumn` serve the ordering fixes, SHARED-FIX-013, and the formatter. The new behavior must be opt-in for RH7004 and RH3004 (verified must-stay cell: RH5102 above). Recommend the lead hand the implementer this as a constraint, not a design.
- **RH7004 has no `#`-line condition.** I agree with `02-spec-author.md` and decision 2: SHARED-FIX-012 already withholds every fix in a document with a hiding carrier, and RH7004 already moves directive lines. The two fixes now differ visibly, though: RH3004 withholds for any carrier with a `#` line, and RH7004 does not. See `Follow-up candidates`.
- **Spec wording, whatever the answer to question 1.** Read literally, the RH7004-008 second bullet, the RH3004-006 "stays" bullet, and the SHARED-FIX-007 sentence on "any other string literal … inside a hole" also cover a line inside a raw literal nested in a non-raw hole. The SHARED-FIX-007 raw sentence ("so that every line of the literal moves by the same number of columns") contradicts "MUST move by the shift" when the literal's first line keeps its column. The spec author should state the answer once in SHARED-FIX-007 and except it in those bullets.
- **A whitespace-only line inside a raw literal's interpolation hole.** It is neither "a content line" nor clearly "a blank line outside a string literal". The two readings differ only in trailing whitespace, which the formatter removes. Recommend the spec author treat it as a line of code inside the hole, written empty. The case is rare, and no value depends on it.

## Issue goals

- "The inputs above are rewritten as shown": keep. The RH7004 input matches RH7004-008. The issue comment's RH3004 input is stale: without a parameter list it is not reported, and with `()` and a single `return` it is already fixed. Drop it in favour of the block-body examples. No visible change.
- "Each literal kind with a test that reads the result": keep, but "regular" is not a kind that spans lines. The kinds are the dispatch list above, `@"…"u8` and `$$"""` included. No visible change.
- "The kinds that stay withheld are named in RH7004-007": under 1B no string or comment kind stays withheld. RH7004-007 names disabled text and the tab classes, which meets the goal's purpose. No visible change.
- The issue's prescribed scope (`SHARED-ORDER-010` under *Files or areas*) is dropped by decision 1. The issue comment's "verbatim, regular, interpolated strings and comments stay withheld" is overridden by answer 2A.

## Architecture findings

_None._ The duplication risk of the line classification has not caused a defect yet; it is under `Internal choices`.

## Follow-up candidates

- **SHARED-FIX-013 layout fixes withhold for a tab in front of a later line of a verbatim string or a delimited comment inside a part,** although the layout-only mode keeps that line's column and its whitespace (FMT-PIPE-035). Verified with RH5102 above: tab → `no-fix-offered`, spaces → `fixed`. Output question for the follow-up:

  **RH5102 · Arguments should be on single or separate lines — a tab in front of a later line of a verbatim string argument**

  Input: `/tmp/sk/fix013/tab_verbatim.cs`, which is `M(1, @"x` / `→y",` / `             3);` (`→` is a tab).
  Before (`main`): no fix offered.
  After, A (recommended): offered. As for the space twin, `M(1,` / `  @"x` / `→y",` / `  3);`, with the tab kept inside the string.
  After, B: unchanged.
  Why A: the line keeps its column, so its tab needs no count.

  This applies to every SHARED-FIX-013 rule.
- **RH3004 withholds on both paths for any string or comment spanning lines with a line starting with `#`** (RH3004-008 condition 1). Under this run, RH7004 offers its fix for the same carrier and relies on SHARED-FIX-012 alone. Question for the follow-up: should RH3004 also rely on SHARED-FIX-012, so a verbatim string holding a `#nullable enable` line, outside any conditional group, gets the fix? Today: no fix offered. A: offered (recommended, matching RH7004). B: unchanged.
- Already recorded in `00-lead.md`: the ordering fixes and the same line rule.

## Fixtures quoted

The fixtures under `/tmp/sk/` are deleted. These are the ones whose results are stated above and not already quoted in full (`out_comment.cs` is output question 1, option A, inside the class body of `in_comment.cs`).

`rh5202/in.cs`:

```csharp
using System.IO;

class C
{
    void Run(string a, string b)
    {
    }

    void M()
    {
        using var s = new MemoryStream();
        Run(@"a
", """
   x
   """);
    }
}
```

`rh5202/out.cs`:

```csharp
using System.IO;

class C
{
    void Run(string a, string b)
    {
    }

    void M()
    {
        using (var s = new MemoryStream())
        {
            Run(@"a
", """
       x
       """);
        }
    }
}
```

`rh5202b/in_3004.cs`:

```csharp
using System;

class C
{
    void Run(string a, string b)
    {
    }

    void M()
    {
        Action f = delegate ()
        {
            Run(@"a
", """
   x
   """);
        };
    }
}
```

`rh5202b/out_3004.cs`:

```csharp
using System;

class C
{
    void Run(string a, string b)
    {
    }

    void M()
    {
        Action f = () =>
                   {
                       Run(@"a
", """
              x
              """);
                   };
    }
}
```

Value check (`/tmp/sk/prog/values.cs`, `dotnet run`; prints `rawInHole A same: True; B same: True` and `tabExcess same after +4: True; value=[a\n  \t]`): the second input of output question 1 under both readings, and this literal with the tab written byte-exact (`→` here) against the same literal shifted four columns:

```csharp
        var v0 = """
                a
                  →
                """;
```
