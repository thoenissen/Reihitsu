Role: skeptic
Commit: b26e2d6
Verdict: proceed

The change is right as decided. Two sentences of RH5204-001 and RH5204-002 say something else than intended (findings 1 and 2); the spec author should amend them before tests are written. Neither puts an output in question.

## Premise

Real. `ShouldAnalyzeToken` accepts a token only when its direct parent is a member, statement, accessor, or clause, so a line that starts with a type, an identifier, or a `[` is skipped, and so is `public` behind an attribute list. `OnSyntaxTree` also drops every line that `GetStringLineIndices` names. Every caller reaches it: the analyzer runs on the document as written. `scripts/apply-fix.sh --diagnostics-only RH5204` on the unchanged code reports nothing for the `raw.cs` and `types.cs` fixtures below.

"Prototype" is the spec author's throwaway analyzer, copied out of the repository, to which I added the end-of-file comment and removed the string-line skip.

**Finding 1 — RH5204-001 leaves out the attribute lists of a type.** Its first bullet names "a type" next to "a member"; its second bullet names only the file, a member, an accessor, and a local function. Read literally, the second list of a type and the token behind its last list are not reported. The formatter places both, and its `MemberDeclarationSyntax` includes types. The maintainer's decision covers every attribute list. No example shows a type; the change doc's second bullet has the same gap. Input, fixed by the prototype in one application per line:

```csharp
using System;

  [Obsolete]
    [Serializable]
      public class C
{
    [Obsolete]
    [CLSCompliant(false)]
      class D
    {
    }
}
```

`[`, `[`, `public`, and the inner `class` are reported; the fix puts them in columns 0, 0, 0, and 4.

**Finding 2 — the new last sentence of RH5204-002 forbids diagnostics that `main` reports.** "A comment in front of a line that RH5204-001 does not check … MUST NOT be reported" also covers a line that is unchecked for its own reason. `main` and the prototype report the comment in both:

```csharp
class C
{
    int M()
    {
      /* f
     g */ return 1;
    }
}
```

(5,7)-(6,10): `return` does not start its line (SHARED-BLANK-008), so RH5204-001 does not check it. The same holds for `      // f` above a `return 1;` line indented with a tab (RH5204-004), reported at (5,7)-(5,11). The condition is about the token behind the comment, not about whether its line is judged: the comment is reported when that token is one RH5204-001 names, also where the token's own line is exempt.

## Mechanism and candidates

A line is judged only when its first token's *direct parent* is a listed node, although the level is decided by the outermost node that starts at the token. Dispatch: `ShouldAnalyzeToken` in the analyzer; the counterpart is `ContinuationLineContributor` (`IsScopeToken`, `IsScopePart`, `IsFirstTokenBehindAttributeLists`).

## Breaking inputs

Classes that can reach the change: FC-003, FC-007, FC-013, FC-015, FC-016, FC-022, FC-027, FC-031 (the summaries in the analyzer), FC-046. The gap and removed-token matrices do not apply: the fix edits only whitespace at the start of one line.

All results are from the prototype, LF and CRLF alike. "None found" means no test in the RH5204 class covers it.

| Candidate | Expected | Existing test |
|---|---|---|
| Finding 1: attribute lists on a class, a nested class, a struct, an enum, a delegate, and the token behind them | reported, fixed | none found |
| Finding 2: a multi-line comment whose closing line holds the token; a comment above a tab-indented line | comment reported | first: `VerifyEmbeddedIfBehindMultiLineComment…` holds a neighbour (to be updated anyway, 02); second: none found |
| Token on the closing line of a multi-line comment, now with a type, an identifier, or `[` | token not reported | only keywords and braces |
| `/* c */ M(a);` in the wrong and in the right column | reported at `M`; not reported | only modifiers (`VerifyMemberBehind…`) |
| Several lists; a comment between a list and the token (`[Obsolete]` / `// c` / `static void I() { }`); a conditional list (`#if !X` / `[Obsolete]` / `#endif` / `int _a;`) | each reported alone | none found |
| `public` and `internal` in an `#if`/`#else`, then `int _b;` on its own line | `int` not reported (continuation) | none found |
| `[return: Obsolete]` / `~C()`; an extension block and its members | reported | none found |
| Statement behind a label; unbraced `do` body and its `while`; `while` of a `do` nested in an unbraced `if` (one level deeper); `for (;;)` twice; `M(1);` in a switch section, in its braces, and behind `else`; a lone `;` | reported at the level FMT-INDENT-002 to FMT-INDENT-004 give | bodies that start with a keyword or a brace only |
| `} while (a);` on the brace's line; `while` of a `do` inside a lambda or anonymous method | not reported | none found |
| Continuations: `: base()`, `=> 1`, `where T : class`, `where x > 1`, `when (…)`, `= true`, a second statement line inside a one-line-start lambda block | not reported | none found |
| Wrapped lines inside a file attribute list (`[assembly:` / `CLSCompliant(false)]`), `extern` / `alias A;`, `using` / `System;`, and a comment inside such a list | not reported | none found |
| End of file: `//`, `/* */` over two lines, `/** */` or `///`; without a final line break; behind an `#endif`; a file of comments only; a tab in front (not reported); a comment in column 0 (not reported) | reported at column 0 | none found |
| First line of the file behind a byte order mark: `  // header` above `using System;` | fixed, mark kept | none found |
| Literals (FC-022): the start line of a verbatim, raw, interpolated, and interpolated raw string; lines and comments inside a hole; `y"); M("z");` behind the end of a verbatim string | first group reported; the others not | only "not reported" (`VerifyNoDiagnosticsForMultiLineStrings`) |
| `const string S = "s";` behind `[Obsolete("x")]` and a `///` comment, all misindented | three diagnostics | none found |
| Fix All over a file indented by two spaces, with every kind of line in it | converges to four spaces | the batch scenario has keyword lines only |
| Cost (FC-046): a statement starting with a chain of 4,000 calls | finishes | none found; prototype and `main` both take about 5.7 s for the whole script, no growth from 1,000 to 4,000 links |

- **Formatter agreement (FC-013).** `scripts/format.sh --force` on 13 fixtures with these shapes: 11 formatted, and the prototype reports nothing on any of them. Two were refused as unsupported (a directive behind a modifier; code behind a multi-line comment's closing line), where the rule may report (SHARED-DIAG-010).
- **The fix exposes another rule (FC-007), decided by RH5204-006.** Moving the first line of an aligned raw string or an aligned wrapped call leaves the later lines behind, so RH5202 or RH5203 can report them next. RH5204-006 demands exactly this ("keeps its column", "the rule that checks it reports it on its own"). It becomes more frequent with calls and literal lines. Observed for `var s = """` moved from column 10 to 8 with its content left in column 18: `--diagnostics-only RH5202` reports it. The value of the string is unchanged. A test should pin one raw string and one wrapped call.
- **Count.** A file of 150 two-space-indented methods has 450 diagnostics on `main` and 1,050 with the prototype. Each fix rebuilds the whole map, as today; the growth is a factor, not a new order. I did not time a Fix All.
- Spec examples elsewhere that name RH5204 (SHARED-COMMENT-011, SHARED-BLANK-002, SHARED-BLANK-008, FMT-PIPE-036): the prototype changes only one, the formatter input with `    // end` behind the last brace in SHARED-BLANK-008. It is now reported, which its text does not deny.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5204 analyzer | must change |
| RH5204 code fix, Fix All | must stay; it reads the analyzer's map |
| Formatter output | must stay |
| `ContinuationLineContributor`, `Reihitsu.Core` | see *Architecture findings* |
| Rule page, resources | must stay |
| Tests | must change; two existing tests get a third diagnostic (02) |

## Refuse option

- Reporting only the four line starts the issue names: rejected by the maintainer's reason, and no smaller, since the check needs the outer node in any case.
- Leaving case 6 out: it saves nothing (the change deletes code) and leaves `M("a");` unreported against the decision. Not recommended.
- Declaring a shape unsupported: no option; the change is analyzer code and no formatter special case disappears.

## Output questions

_None._ Case 6 is resolved by statements this run does not change in substance: on `main`, RH5204-001 demands the report for `private string _a = "a";`, RH5204-004 exempts only a line that *starts inside* a literal, and SHARED-DIAG-003 makes the code around a literal code. The other literal lines follow the maintainer's decision. No test pins the skip.

## Internal choices

- **State the boundary by its cause.** RH5204-001 lists constructs, and the list already missed one (finding 1). FMT-INDENT-034 holds the same list of "parts that block indentation places by its scope". Recommendation: RH5204-001 names those parts by reference to FMT-INDENT-034 and adds only what that requirement does not hold: the first token of a namespace, type, member, statement, `using` directive, and extern alias itself, and the file's attribute lists. Do not state it as "every line that is not a continuation line": FMT-INDENT-034 does not call a wrapped line inside `[assembly: …]` a continuation, and it must stay unreported. The smaller alternative adds "a type" to the second bullet; it keeps two lists that can drift.
- **Case 6 in the change doc** could show that a raw string's later lines keep their columns. Recommended as one sentence; it changes no output.
- `GetStringLineIndices` loses its only caller outside `FormattingTextAnalysisUtilities`. Make it private and move its test to `GetNonFormattableLineIndices`, or leave it public. I recommend the first when it stays a few lines.

## Issue goals

- "Each input is reported and fixed in one application": keep, read as one application per diagnostic (RH5204-006).
- "RH5204-001/002 cover every line start (identifier, type, attribute list, documentation comment)": change to the principle, as the draft does; the maintainer's answers cover the wider output.
- "Blocked by" thoenissen/Reihitsu#951: stale, closed.

## Architecture findings

**The analyzer and the formatter would each own "does this token begin a line that block indentation places".** The formatter decides it in `ContinuationLineContributor` (`IsScopeToken`, `IsScopePart`, `IsFirstTokenBehindAttributeLists`); the draft needs the same decision in `ShouldAnalyzeToken`, which already holds a partial copy. A disagreement is a permanent or a missing diagnostic (FC-013, FC-015); finding 1 is such a drift in the spec text. `Reihitsu.Core` already owns the levels both read (`SyntaxIndentationUtilities`) and is the natural owner. Moving the predicate there is well below 100 lines and needs no new type. The two uses differ in two places: the `;` behind a type's closing brace is placed by the formatter and stays unreported, and the file's attribute lists are named only by the rule. I recommend the shared predicate in this run, since the narrow fix would itself add the copy.

## Follow-up candidates

_None._
