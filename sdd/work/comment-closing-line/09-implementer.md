Role: implementer
Commit: 749cf58504db9468b3fccb0781f9ecef545a648e (production code; this handover is the commit behind it)
Verdict: tests pass

My session carried background lines ("declare the shape unsupported in this work", "as recommended"). I did not use them.

## Changes

| File (`src/`) | What changed | Requirement |
|---|---|---|
| `Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs` | The second layout of a first field that keeps its place is back; the file is identical to `origin/main` again | FMT-PIPE-017, FMT-PIPE-029 |
| `Reihitsu.Core/GetOnlyMemberExpressionBodyRewriteUtilities.cs` | `TryBuildSemicolonTrailingTrivia` writes the line break behind a comment that spans several lines only when no line break separates the removed brace from the next token | FMT-UNSUP-005, FMT-STRUCT-012 |

The second row is a second defect of e1d71dc, found by the comparison. Input:

```csharp
class C { int v; int P { get { return v; } set { v = value; /* a
           b */
 } /** d */
    } int z; }
```

No code stands behind the removed brace on its line, so FMT-UNSUP-005 (*Line-break trivia*) asks for no line break. `main` keeps `/** d */` behind the `*/`; e1d71dc moved it to a line of its own with a blank line above. The parser gives the documentation comment, with the line break behind it, to the next token, and e1d71dc looked only at the brace's own trailing trivia. The output is `main`'s again.

## Every branch and read e1d71dc deleted or replaced

"Not reached" means: on no input of the comparison that does not hold the shape. Measured in a copy of `main` that computed the old and the new answer at each place and reported every difference.

| Deleted or replaced | Result |
|---|---|
| Second layout in `FormatSplitFieldInContext` | Reached (07); restored |
| `EnsureTokenStartsLine` (sections, labels, first statement, brace of a section's block, switch-expression arms, second placement of a statement) | Not reached: old and new result always equal. By reading, one case differs: a documentation comment on its own line in front of the token, which `TokenLocator` takes for the previous token. During the line-break phase such a comment is an ordinary one, because none of these tokens starts a member declaration (`KeptDocumentationComments`). Exception: inside a `$"..."` interpolation in C# 10 or earlier, which holds no line break |
| `StartLineOfToken` for enum members | Not reached: always equal |
| `IsBehindMultiLineCommentTail` branch of `ChainLineBreakRewriter` | Not reached |
| `HasLineBreakBetween` replaced by `AreSeparatedByEndOfLine` | The answers differ only where `main`'s earlier phases had written the shape: behind a converted accessor or get-only member, a sorted using directive, or the created `}` of an `if` body. Those are sections 7 to 10; the phase writes the line break there now |
| The `SpansLine` read for two directives the sort brings together | Reached; the difference is section 9 |
| Line end in `TryBuildSemicolonTrailingTrivia` | Too wide in e1d71dc; repaired, above |

## Comparison of `origin/main` and HEAD

**Whole documents**, `scripts/format.sh`, final code: 379933 files. 47 templates (types, accessors, statements, switches, lists, chains, queries, attributes, constraints, usings, and others) with each gap, two neighboring gaps, or random gaps filled with line breaks, blank lines, comments, documentation comments, directives, and disabled text; and the code blocks of the repository's tests and specs without those HEAD refuses for the shape. Some sets ran with a maximum line length of 20 or 30, one with C# 7.3.

- 278 outputs differ. In all 278, `main`'s output holds the shape (HEAD refuses it), and the only difference is a line break behind the `*/`, with the blank line and indentation the later phases give the next line. HEAD refuses none of its own 278 outputs.
- Every other file has the same output, or is refused on both sides.

**Code fixes**, `scripts/apply-fix.sh`, LF and CRLF:

- RH7101: 586 fixtures (types with a removed `;` in front of the field included), same output.
- RH3202, RH3208, RH5101 to RH5103, RH5110, RH5111, RH5201, RH5203, RH5206, RH5301 to RH5305, RH5308, RH5401, RH5403 to RH5408, RH5417: up to 115 fixtures each, a sample of generated gaps and the rule's test inputs. Same output, except one RH5201 test input that holds the shape: its fix is withheld (section 5).
- RH3209, RH3210, RH5114, RH7201, RH7203 to RH7207: every single gap and the rule's test inputs, 398 to 930 fixtures each. RH3209, RH3210, RH5114, RH7204, RH7205, RH7206: same output. RH7201, RH7203, RH7207: the fix is now offered for inputs of the kind of section 8, two fixtures each, with the line break behind the comment that section 8 shows.

Not covered: RH7202 was not run, and RH5404 and RH5405 ran only as samples (a longer RH5405 run was stopped for lack of memory). The random sets are samples, so an input with three or more unusual gaps can be missing. The generated templates put no code behind a `*/`; inputs that do are refused and were not compared.

## Policy owners

- `rg -n "HasLineBreakBetween|EndsOnClosingLineOfComment" src`: unchanged from 06; the repair reads `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`, the one count.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 25 files changed, 230 insertions(+), 234 deletions(-). This round: 2 files, 35 insertions(+), 12 deletions(-). No new type.

## Deleted special cases

The entry "Gap of the field split" of 06 is void: the second layout stays, as *Checked and kept* of the change doc says. No other entry changes.

## Tests run

Debug, on the committed code:

- Formatter, `ReihitsuFormatterFieldSplitTests|ClosingLine|GetOnly|Accessor|Precheck|Unsupported|StructuralTransform`: 5487 passed, 0 failed
- Analyzer, `RH7101|RH3209|RH3210|RH5404`: 946 passed, 0 failed
- Core, `GetOnly|SyntaxTrivia`: 93 passed
- `scripts/test.sh --project architecture`: 368 passed

I did not run the tests of 08 on HEAD before the change; 08 gives those numbers.

## Disputed tests or scope

- **Case without a test:** the accessor input above. The variants `/** d⏎e */`, `/// d`, `/** d */ // x`, and `/** d */ /* e */` behind the brace behave the same. The other side, `} /** d */ }` on one line, gets the line break.
- **Input section 9 of the change doc does not name:** in `using System; /* a⏎b */ /** d */⏎class C { }`, the last directive moves up although its comment does not end the file; a documentation comment of the type stands behind it. `main` put the next directive behind the `*/`, HEAD starts its line. FMT-UNSUP-005 decides it, but section 9 describes only a comment that ends the file. No test holds it as far as I know; I did not search for one.

No test is disputed.

## Architecture findings

_None._

## Follow-up candidates

_None._
