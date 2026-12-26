Role: skeptic
Commit: b95cc70 (outputs of the formatter and the fixes are those of `src/` as on `main` at f1eb98c; the branch changes no code)
Verdict: output question

The shape, its boundary, and its reason in FMT-UNSUP-026 follow answer 1A of `00-lead.md`. The draft is not complete on one point: the formatter writes the shape itself in **four** places, not two. The two missing ones are output questions 1 and 2 below; they belong in the same batch as the two of `02-spec-author.md`, with which they share one cause.

A background note copied into my session said "declare the shape unsupported in this work". Its author is not established; I did not use it and worked from answer 1A as `00-lead.md` records it.

## Premise

Real, with a different result than the issue asks. Whole-document formatting and the CLI reach the shape. SHARED-COMMENT-012 on `main` asks for a line break in front of every such token with listed exceptions, and the formatter leaves many of them (survey in `01-spec-author.md`). My own runs agree: `int _a; /* x⏎y */ int _b;` stays, and a list element is broken off. Severity is low: no corpus file holds the shape.

No conflict with SHARED-DIAG-010: a refused input has no formatter output that a layout rule could report. No new-rule candidate.

## Mechanism and candidates

The defect in the draft: **a phase puts a token behind a comment that spans several lines and has no line-break trivia behind it, and takes the line break inside the comment's text for the end of the line, or does not look.** The input does not hold the shape, because nothing, only the end of the file, or a token the phase removes or moves stands behind the comment.

Members, derived from what the phases do to tokens — remove, move, create (`StructuralTransformPhase.CreateRewriters`, `UsingDirectiveOrderingPhase`, `SwitchCaseBracePhase`):

| Member | Code | Writes the shape on `main`? | In the draft |
|---|---|---|---|
| Removes the `}` of an accessor block or a get-only accessor list; code stands behind it on its line | `AccessorExpressionBodyTransform`, `GetOnlyMemberExpressionBodyTransform` | yes | section 7 |
| Moves a using directive to the last place; code stands behind the block on its line | `UsingTrailingTriviaBuilder.CreateTrailingTrivia` | yes | section 8 |
| Moves the **last** using directive forward; its comment ends the file without a final line break | `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` (`SpansLine`) | **yes** | **missing**; FMT-USING-005 even demands it |
| Creates the `}` behind an `if` or `else` body; the comment behind the body ends the file without a final line break | `ControlFlowBraceTransform.WrapWithBraces`, then the brace placement, which counts the line break in the comment | **yes** | **missing** |
| Creates the `}` of a block from an expression body | `ExpressionBodyToBlockConverter` | no, the comment moves behind the `}` | – |
| Field split, attribute split and merge, `;` removal behind `}`, empty type to `;`, trailing-comma removal | their transforms | no | – |
| Creates the braces of a switch section | `SwitchCaseBraceRewriter` | no: a switch always has its `}` behind the section, so the input holds the shape or a line break | – |
| Joins of the line-break phase, relocation of documentation comments, wrap by width | – | none found | – |

How it was measured, with `scripts/format.sh --force` on `main` and a search of the output for code behind such a `*/`:

- 19,500 generated files: 16 seeds with every construct family, each in 3 layouts, one comment in every token gap in 5 forms (`/* */` behind code, on its own line, `/** */`, a one-line comment in front of it or behind it), always followed by a line break. 8,340 were refused for another shape, 11,160 formatted. 118 outputs hold the shape, all of the first two members.
- 6,222 variants of this repository's `src/` files with four such comments each at random gaps: 471 formatted, none holds the shape.
- 30 hand-written files, 25 of them ending with a comment **without** a final line break, the others the controls: 14 outputs hold the shape, all of the two missing members, none of a control. A fixture that ends with a line break cannot show them.

The formatter itself removes the final line break of every file (FMT-CLEAN-005), so a file without one is the normal state of a formatted file, not an odd input.

Statements of the draft that are wrong as they stand:

1. Change doc, *What*: "The formatter wrote the shape itself in two rare cases".
2. Change doc, *Special cases*, *Deleted*: "no phase writes one (sections 7 and 8)", and "between two tokens of one input, both give the same answer" as the reason that `TokenGapUtilities.HasLineBreakBetween` and `AreSeparatedByEndOfLine` no longer differ. They still differ in front of a token a phase created or moved there, which is how the `}` of question 2 ends up behind the `*/`.
3. FMT-USING-005: "When the reorder makes two directives neighbors that were not, only a comment that spans lines counts" as a line break. For question 1's input this demands the shape, against FMT-UNSUP-005.
4. FMT-STRUCT-026 lists the separators a transform writes and FMT-STRUCT-012/015 state the line break for accessors only; the created `}` of FMT-STRUCT-001 is covered by none.

## Breaking inputs

Classes that reach the change: FC-038 (above), FC-003, FC-004, FC-010, FC-016, FC-021, FC-039, FC-041, FC-042, FC-043, FC-046. Matrices that apply: *Both sides of a removed token* and *Trivia in a gap*. FC-040 is retired; FC-005 and FC-020 do not reach it (a directive in the gap always starts behind a line break).

No existing test pins FMT-UNSUP-026 (`rg FMT-UNSUP-026 tests`: none). `UnsupportedSyntaxClosureTests` is the place that pins FMT-UNSUP-005; none of its inputs holds a comment over several lines.

**The writing side (FMT-UNSUP-005), LF and CRLF, formatted twice, second run neither refused nor changed:**

- Questions 1 and 2 below. None found.
- The using cell with `global using`, in a file-scoped namespace (`namespace N;⏎using System.Text;⏎using System; /* a⏎b */`), with `/** */`, with a one-line comment behind it (`/* a⏎b */ /* c */`), and with a `// x` behind it (already right today). A directive that starts a new group already gets its line break. None found.
- The brace cell for `if`, `else`, an `if` nested in an `if`, in a `while` and in a `for` body, behind a label (`L: if (…) goto L; /* a⏎b */`), and with `/** */`. None found.
- Accessor cells: the comment behind the statement's `;`, behind the accessor's `}`, behind an expression-bodied getter's `;`; code behind the removed brace: another accessor, one that starts with an attribute list (`[A] set { }`), the property's `}`, a member. `/* w */ /* x⏎y */` and `/* x⏎y */ /* z */` in place of the one comment. None found.
- Last-directive cells: a type, a file-scoped namespace, a file attribute list (`[assembly: …]`) behind the block; a block in a namespace. None found.
- The other side of each: a final line break, or nothing behind the removed `}` on its line. Output as today.

**The refusing side (FMT-UNSUP-026):** the examples of the requirement, and

- the token inside an interpolation hole (`$@"{ /* a⏎b */ x }"`) and in front of the hole's `}` (FC-039); comment-looking text in a raw string and in disabled text (no refusal);
- a token without text: `new int[ /* a⏎b */ ]` refused, and with a line break behind the comment not; the end of the file with and without a final line break;
- `/* a⏎b */ /* c⏎d */ X` (location: the second), `/* a⏎b */ /* c */ X` (location: the first), `/* a⏎b */ // c`;
- the comment owned by the token in front and by the token behind (`/* */` and `/** */`), and in the first token's leading trivia of a node-level target (refused) against the trailing trivia of the token in front of the target (not refused) (FC-041);
- a target whose last token owns the comment while the code behind it is outside the target (not refused);
- a comment whose only line break is U+0085, U+2028, or U+2029: `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail` counts all five terminators through `LineEndingUtilities.ContainsLineTerminator`, so the precheck should count the same ones;
- a tie with another requirement at the same comment (FMT-UNSUP-004, -009, -017, -020), and a file whose first shape is this one and whose second is another.

**Fixes:** RH5405 on `if (a)⏎    M(a); /* a⏎b */` stays offered and unchanged (it already writes the `}` on its own line, below). RH7203 on question 1's input. For the fixes the draft names as withheld I relied on `02-spec-author.md`; I did not run a build with the check.

Existing tests that need another route rather than another input: `UsingDirectiveOrderingTests.SameGroupDirectiveBehindMultiLineBlockCommentIsLeftUnchanged` and its two neighbours pin FMT-USING-005 through whole-document formatting, which will refuse them.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Precheck phase | must change: the new shape, listed last among the shapes a comment forms |
| Structural transforms (accessor, get-only member, **`if`/`else` braces**) | must change: they write no shape |
| Using phase, last directive **and a directive that is no longer the last** | must change |
| Line-break, blank-line, and spacing phases | must change only by deletion |
| Analyzers | must stay: no diagnostic changes |
| Code fixes | no code change needed beyond SHARED-FIX-010; more are withheld. RH7201–RH7207 change what they write for question 1 and the spec author's 2 |
| Fix All | follows the single fixes; must stay |
| `Reihitsu.Core` | must stay: `IsBehindMultiLineCommentTail` is RH5201's |
| CLI | code not involved; one more reason text |
| Rule pages | not involved |
| Tests | must change |

## Refuse option

Declaring the shape is the maintainer's answer, and the draft's span matches it: any token with text behind the `*/` on its line, whatever the token, wherever the comment starts; excepted are the line below, a one-line comment, and only comments or the end of the file behind it. The class is rare (no corpus hit), and the five special cases the answer names are all in the change doc's *Deleted* list.

For questions 1 and 2, refusing means leaving the using block unsorted or the body without braces. That costs a guard per phase and leaves RH7203 and RH5405 reporting the formatter's output. Writing one line break costs no more, and both phases already write it behind a `//` comment. Refusing the file instead is not an option: the input does not hold the shape.

## Output questions

**1 · Formatter and RH7203 · Using directives must be ordered alphabetically by namespace — the last directive has a comment over several lines, ends the file without a final line break, and moves up**

Input (nothing behind the `*/`):
```csharp
using System.Linq;
using System; /* core
                 types */
```

Before (`main`): formatting gives the following; no RH7203 fix is offered.
```csharp
using System; /* core
                 types */ using System.Linq;
```

After, A (recommended): formatting gives the following, and the RH7203 fix is offered and gives the same.
```csharp
using System; /* core
                 types */
using System.Linq;
```

After, B: the using block stays unsorted, as in the input; RH7203 stays reported, and no fix is offered.

The fixes of RH7201, RH7202, and RH7204 to RH7207 sort the block in the same way, so an option holds for them as for RH7203. The list is complete. It holds for `global using` files and for a file-scoped namespace as well.

The other side of the boundary, unchanged under both options: with a final line break behind the `*/`, formatting and the fix give output A today.

Why A: it is what formatting and the fix do today for the same file with a final line break, and for a `//` comment without one.

**2 · Formatter · an `if` or `else` body without braces whose comment over several lines ends the file without a final line break**

Input (a program with top-level statements; nothing behind the `*/`):
```csharp
if (args.Length > 0)
    System.Console.Write(2); /* a
               b */
```

Before (`main`):
```csharp
if (args.Length > 0)
{
    System.Console.Write(2); /* a
               b */ }
```

After, A (recommended):
```csharp
if (args.Length > 0)
{
    System.Console.Write(2); /* a
               b */
}
```

After, B: the body stays without braces, as in the input; RH5405 (Braces must not be omitted) stays reported.

The other side of the boundary, unchanged under both options: with a final line break behind the `*/`, or with a comment on one line, the formatter gives the `}` its own line today.

Why A: it is what the RH5405 fix writes today for exactly this input, and what the formatter writes with a final line break.

**The two questions of `02-spec-author.md`** stay as asked, and I agree with option A in both. I checked the claim behind them: with `// stored`, `// read`, and `// queries` in place of the comments, the formatter gives the recommended layouts today, and output A of the first one is stable. All four have the same reason — a line break ends the comment's last line, as behind a `//` comment —, so they can be asked as one group with four inputs.

Commands: `scripts/format.sh --force <dir>` (LF and CRLF, second run changes nothing), `scripts/apply-fix.sh RH7203 <dir>` (`no-fix-offered` for the input, `fixed` with a final line break and for `// core`), `scripts/apply-fix.sh RH5405 <dir>` (`fixed`, `}` on its own line). Output A of question 1 for the fix is not run: it follows from the fix no longer changing the comment's line (SHARED-FIX-017). `scripts/compile-fixture.sh`: the input of question 1 compiles; that of question 2 gives only CS8805, because the script compiles a library and top-level statements need a program.

## Internal choices

- **State the cause once.** With option A everywhere, one statement covers all four members: a phase that puts a token behind a comment that spans several lines writes a line break between them unless line-break trivia already stands there. Place it at FMT-UNSUP-005, with FMT-STRUCT-012, -015, -026, FMT-USING-005, and FMT-USING-007 pointing there. Alternative: one clause per requirement, as drafted, which is how the two members were missed (question 12 of the role). Recommended: the single statement.
- **FMT-USING-005 for the fixes.** `OrganizeUsingDirectivesInDocumentAsync` refuses no input, so the clause for directives that were neighbours in the source stays. Only the clause for directives the reorder makes neighbours changes.
- **A token without text.** FMT-UNSUP-026 names the end of the file and an omitted array size. An omitted type argument has no text either; FMT-UNSUP-018 refuses its gap first, so nothing visible differs. Recommended: name the cause ("a token without text") and give the others as examples.
- **Which line breaks count** in "its text holds a line break": say that they are the five the compiler knows, as RH5201's helper counts them.
- **The rest of the spec author's internal choices** (location at the second comment, ties, RH5110-006): I agree.
- **A clause without effect left over:** the tuple requirement in `line-breaks-joins.md` (the bullet on a tuple that cannot stand on one line) still counts a line break "inside the text … of a comment". Between two tokens of a formatted input, line-break trivia now stands there as well. Harmless; dropping it is a cleanup.

## Issue goals

- "State the principle once: code behind a comment's closing line stays on that line" — drop. Answer 1A replaces it, and the issue's claim that the maintainer decided the principle for every construct is not in any change doc.
- "Give each stated construct a tagged test" — drop. The construct no longer decides anything; one requirement and its boundary are tested.
- "No formatter output changes are intended" — changes, decided by answer 1A and by the open questions.
- Lane `tests` in the issue is wrong for the result; the run's `behavior-change` is right.

The issue's purpose, a spec that does not contradict the output, is met once the four writing sites are settled.

## Architecture findings

One decision, "does a line break stand between these two tokens", has two answers in the formatter: `TokenGapUtilities.HasLineBreakBetween` counts a line break inside a comment's text, and `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` does not; `UsingTrailingTriviaBuilder.SpansLine` is a third, private one that counts it. The brace of question 2 and the directive of question 1 stand behind the `*/` because the counting form is asked. The change doc already plans to end the choice inside the formatter; it should not rest that on the claim that the two agree everywhere (wrong statement 2 above). Outside the formatter, `BlankLineCodeFixUtilities` needs the counting form and keeps it.

## Follow-up candidates

_None._ Both missing members belong to this run, because FMT-UNSUP-005 makes them defects of the change.
