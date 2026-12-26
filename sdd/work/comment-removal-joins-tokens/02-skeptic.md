Role: skeptic
Commit: 08aa49d
Verdict: proceed

RH5104-012 needs one correction and one restated clause before the tests are written (*Internal choices* 1 and 2). No output question.

## Premise

Real. The caller is the RH5104 code fix itself, single fix and Fix All, on any document. `GetCommentRemoval` in `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs` removes the comment with the spaces behind it and keeps what stands in front of it; `RegisterCodeFixesCoreAsync` has no check on the tokens around it.

`scripts/apply-fix.sh RH5104` on 153 one-case fixtures (LF and CRLF; the two arms gave the same result for every one), then 27 and 6 more. Every input named below compiles before the fix (`scripts/compile-fixture.sh`), apart from the pointer shapes, which report only CS0227 there because the project does not allow unsafe code, and the top-level statement form, and the two listed under "Not members".

- The rows of the issue's table reproduce (`return/* c */a;` and `a -/* c */-b`, the forms without a space behind the comment, were not rerun; the lead ran them).
- Severity holds: besides the invalid results, three shapes are `fixed` and change the program silently: `a = a +/* c */ ++b;` → `a +++b`, `a = a -/* c */--b;` → `a ---b`, and one the issue does not name, `a = -/* c */ -b;` → `a = --b;`, which now decrements `b` and changes the sign.
- The input class is rare. Apart from the gap behind a prefix operator, every failing shape is one RH6025 (comments must not touch code) reports. `rg` found no such comment in `src/`.

Withholding is no dead end. `scripts/apply-fix.sh RH6025` puts a space in front of the comment (`return /* c */ a;`, `a = a - /* c */ -b;`, `a = a + /* c */ ++b;`, `int`/`var`/`goto`/`s!` alike), and on that text RH5104 offers its fix again (run: `return a;`, `return a - -b;`). Only the gap behind a prefix operator stays (`-/* c */ -b`): RH6025 allows it (no diagnostic), so the author separates it by hand. The formatter refuses a file with that comment, and one with a comment behind `return`, as unsupported syntax.

## Mechanism and candidates

Mechanism: the fix writes the token in front of the comment and the token behind it without separation whenever no whitespace stands in front of the comment and code follows it on the same line, and the lexer reads some token pairs written so as other tokens.

The dispatch is the last return of `GetCommentRemoval` (code in front, code behind, one line). Its other three branches keep a line break or the whitespace in front, so the tokens cannot touch there. The candidates are pairs of C# tokens; the comment kind does not matter (`/* */` and `/** */` that documents nothing; a `//` or `///` comment has no code behind it).

## Breaking inputs

Failure classes: FC-002/FC-003 (what "touch" means), FC-006, FC-008 (Fix All, two comments), FC-015/FC-016 (RH3201 decides the same thing), FC-017, FC-022, FC-023, FC-044, FC-046.

Class matrix — pair in front / behind. "Fails" = joined today.

| Pair | Fails (every one observed) | Holds (fix stays offered; observed result) |
|---|---|---|
| word + word | `return new`, `int x`, `var v`, `const int`, `public int`, `private set`, `class D`, `event System`, `operator true`, `operator int`, `params int`, `int i` (parameter, tuple element, `out int v`, `foreach`), `v in`, `out a`, `new T`, `throw new`, `goto x`, `goto default`, `else a--`, `else if`, `do a++`, `yield return`, `await t`, `not null`, `static x =>`, `using System`, `using static System`, `namespace N`, `int` + an identifier starting with `\u0061` | word + `@x` (`return@a`, `is@String`) |
| word + literal | `case 1`, `is 1` | word + `"a"`, `@"a"`, `$"a"`, `.5` |
| number + word | `0 by`, `1 equals`, `1 descending`, `1 let`, `1 from`, `0x1 and` | `1 is`, `1 when`, `1 and`, `1 or`, `1 into`, `1 orderby`, `1 select`; `"a" or`, `'a' or` |
| operator + operator | `- -`, `+ +`, `+ ++` (silent), `- --` (silent), prefix `- -` (silent), `! ==`, `>` of a type argument list + `==` (`o as List<int>/* c */ == null`), `>` + `=>` (`List<int>/* c */ => 1` in a switch arm), `?` of a nullable type + `??`, `?` of a nullable type + `?` of a conditional (`o is int?/* c */ ? 1 : 2`) | `+ -`, `= -`, `= !`, `< -`, `> -`, `& !`, `! !`, `~ ~`, `! !=`, `! ??`, `! ?.`, `++ +`, `* *` (dereference), `* *` (pointer type), `== &`, `>> -`, `> >` (nested type arguments), `>` + `>`, `>=`, `>>`, `>>>` (`o as C<int>/* c */ > 1` with user-defined operators), `>` + `!=`, `&&`, `?` |
| dots | none that compiles | `1 .ToString()`, `1 ..2`, `1.. 2`, `.. ^1`, `.. l`, `.. var x`, `? .5`, `? ..1` |
| punctuation | none | `( -a`, `a )`, `a ,`, `, w`, `a ;`, `a /b`, `a *b`, `) -b`, `] int`, `? [1]`, `=> -x`, `int? []`, `int[] ?` |
| inside a one-line interpolated string | `$"{a -/* c */ -b}"`, `$"{a is/* c */ K}"` (`K` a constant) | `$"{a/* c */:X}"`, `$"{a/* c */}"`, `$"{a,/* c */ 5}"`, `$"{/* c */ (…)}"`, `$"{new int[] { 1 }/* c */ }"`, `$$"""{{new { X = 1 }/* c */ }}"""` |

Matrix *Tokens that touch once elastic trivia is removed*: its pairs are rows 1 to 4; "both tokens built" is not applicable, both come from the source.
Matrix *Trivia in a gap*: a directive behind the comment is RH5104-011; the other members are the gap cases below.
Matrix *Cost on the analyzer path*: applies, because the change adds a guard per diagnostic (*Internal choices* 3).

Gap cases (statement in, observed today):

| Input | Today | After the change |
|---|---|---|
| `a = a -/* c */<form feed>-b;` | fixed, the form feed stays between the tokens | stays offered: the tokens do not touch |
| `a = a - /* 1 *//* 2 */-b;` | both moved, `a - -b` | unchanged |
| `a = a -/* 1 */ /* 2 */-b;` | second pass joins (`a --b`) | `/* 1 */` moves, `/* 2 */` stays |
| `a = a -/* 1 *//* 2 */ /* 3 */ -b;` | third pass joins | only `/* 3 */` stays |
| `a = a -/* 1 */ /* 2⏎*/ -b;` | both moved, line break kept, right | unchanged |
| `a = a -/* 1⏎*/ /* 2 */ -b;` | both moved, line break kept, right | unchanged |
| `a = a -/* 1 */ -b +/* 2 */ +a;` | two joins on one line | both withheld |
| `a = a -/* 1 */ b -/* 2 */ -a;` (a safe and an unsafe gap on one line) | first moved, second joins | the safe one moves, the other stays |

Candidate inputs for the test implementer, one per cell of the table that decides something of its own; existing tests:

- word + word, word + number, number + word (`0/* c */ by`, `1/* c */ let`), operators (`- -`, `+ ++`, `- --`, prefix `- -`, `! ==`, `>` + `==`, `?` + `?`) withheld: none found for RH5104. `RH3201CommentsMustContainTextAnalyzerTests` pins `return`/identifier, type keyword/identifier, and one operator pair for RH3201 only.
- a unicode-escape identifier behind a keyword (FC-023), withheld: none found.
- both failing gaps inside a one-line interpolated string: none found.
- offered: one of `return@a`, `1/* c */ when`, `List<List<int>/* c */ >`, `a++/* c */ +b`, `1/* c */ .ToString()`, `f ?/* c */ ..1 : 2..`, `a/* c */ /b`: none found. `x` + `}` of a hole is pinned by `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` (`$"abc {x/* c */} end"`).
- the gap cases above, single fix and Fix All, LF and CRLF: none found.
- a long list of touching comments (`M(a/* c */, a/* c */, ...)`) for the guard's cost: `RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests` covers analysis; no cost test of the code fix with this shape found.

Not members: `../* c */ ..` and `operator >/* c */ >` do not compile as input. `return/* c */<tab>a;` gets no fix because of SHARED-FIX-015.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5104 analyzer | must stay; the diagnostic is still reported |
| RH5104 code fix, single and Fix All | must change: withheld for the class |
| Formatter | not involved: it moves no comment off its line and refuses several of these gaps |
| RH3201 code fix | must stay; its results are right |
| RH6025 | must stay; its fix releases the withheld one |
| `Reihitsu.Core` | must stay (*Internal choices* 3) |
| Rule page | must stay (`general-notes.md` covers a diagnostic without a fix) |
| Tests | must change |

No node-level entry point of the formatter is called, so there is no prediction of a phase.

## Refuse option

The requested change is the refusal: the fix is withheld for a rare class. Alternatives:

- Withhold whenever code touches the comment on the left and follows it on its line, without asking about the pair. A few characters of guard, but it gives up fixes that are right today for far more ordinary shapes, `M(a/* c */, b)`, `a++/* c */;`, `M(a/* c */)`. Not recommended: an imprecise guard, and it takes away a visible, correct fix.
- Keep one space instead. Contradicts RH5104-004, is no smaller, and is what RH6025's fix already gives. Not recommended.
- Declare the shape unsupported: not an option here. The fix lays out nothing through the formatter, the shape costs the formatter no special case, and nothing would be deleted.

## Output questions

_None._ SHARED-FIX-003 is unchanged and demands the withheld fix for every failing member (compile error or run-time change); every holding member keeps today's output.

## Internal choices

1. **RH5104-012, third bullet, is wrong as written.** "Once that comment is the only thing left between them, its own fix is withheld" contradicts the second bullet when the remaining comment spans lines (`a -/* 1 */ /* 2⏎*/ -b`: today both move and the result is right), and is wrong for a pair that reads the same (`a/* 1 *//* 2 *// b`: both move, `a/ b`). "The only thing left" is also untrue for the example, where a space stands behind `/* two */`. Recommendation: say that the remaining comment is then judged by this requirement on its own, as RH5104-011 says "and stands on one line".
2. **The `Why:` says "what separates them instead is left to the author".** RH6025 reports the comment and its fix puts the space there, after which this fix is offered (observed). Recommendation: say so, except behind a prefix operator, and add RH6025 to *Uses* if the text names it. No output changes.
3. **Which helper decides.** Two exist in `Reihitsu.Core`: `RewriteParseUtilities.ParsesAsWritten`, which RH3201's private `KeepsTheTokensApart` wraps, and `TokenSeparationUtilities.WouldMergeIntoOneToken`, whose summary names exactly this decision (code fixes "that place two tokens next to each other share one exact answer"). A throwaway probe compared the second with a full reparse of the text without the comment, on 209 touching gaps of all fixtures: they agree on every one but `operator >/* c */ >` and `../* c */ ..`, which do not compile. Recommendation: the token helper. It costs the same for any document size, while `ParsesAsWritten` per diagnostic is quadratic in the comments of one list (its own summary; FC-046, and the deferred entry `directive-rich-document-incremental-reparse-cost.md`), and it needs no shared copy of `KeepsTheTokensApart`. The requirement's wording, the parser's result, stays true for either.
4. Judging the removal of the reported comment alone (decision 3 in `00-lead.md`): confirmed. RH3201-006's wider condition would withhold the right fix for `/* 1 */` in the two-comment cases.

The boundary of RH5104-012 is stated by its cause (the parser's result), not as a list. The four bullets are consequences, apart from item 1. "The tokens would touch" is the right boundary: whitespace other than a space or tab behind the comment stays and keeps them apart.

## Issue goals

- "RH5104-004 records the exception": changed to RH5104-012, named from RH5104-004. No visible output.
- "No RH5104 fix result joins the two tokens for the inputs above": too narrow; the class above is the goal. Withheld by SHARED-FIX-003 for the further members too.
- "a second copy of `KeepsTheTokensApart` should be avoided": holds without touching RH3201 (*Internal choices* 3). No visible output.

## Architecture findings

_None_ if the shared token helper is used. A private copy of `KeepsTheTokensApart` in the RH5104 provider would be one.

## Follow-up candidates

_None._
