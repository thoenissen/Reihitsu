Role: skeptic
Commit: 6cdb37f2d5544faee11f8ce438eb34e4228368b2
Verdict: proceed

## Premise

Real. `scripts/apply-fix.sh RH5104 <fixture-dir>` on `a++; /** x */ #pragma warning disable CS0618` gives `invalid-result` under LF and CRLF; the result holds `a++; #pragma warning disable CS0618`, which is CS1040. The input compiles (`scripts/compile-fixture.sh`).

- **Caller:** the RH5104 code fix, single and Fix All (IDE or `dotnet format`), on the text of any document. The edit is textual (`GetCommentRemoval` in the provider): it removes the comment and the spaces behind it and never looks at what follows.
- **Guards today:** none covers it. `WouldPassCommentOrDirective` reads only the span in front of the comment.
- **How rare it is:** no `*/` followed by a directive on its line in any `.cs` file of `src/` or of a fresh clone of `thoenissen/Scruffy` (own `rg`). In addition, the shape compiles only where documentation comments are parsed: a real `dotnet build` of the fixture gives CS1040 without `GenerateDocumentationFile` and compiles with `-p:GenerateDocumentationFile=true`. So it lives only in projects that generate documentation.
- **No spec is wrong:** SHARED-FIX-003 demands the withheld fix. `scripts/format.sh` on 14 of the shapes leaves compiling code, or refuses the file (FMT-UNSUP-023, `#region` inside a member).

## Mechanism and candidates

RH5104 removes a one-line `/** */` comment that is the only thing apart from whitespace between a token and a directive on the same line, so the directive stands behind the token (CS1040). A construct belongs to the class exactly when, in the leading trivia of one token, the reported comment holds no line break and the next trivia that is not whitespace is a directive, with no line break between.

Dispatch: the trivia behind the reported comment (`SyntaxTrivia.IsDirective`, every `DirectiveTriviaSyntax`). An ordinary `/* */` or `/***` comment cannot be a member, because the input is already CS1040 (run). A `///` comment ends its line and cannot be one either.

## Breaking inputs

Classes that reach the change: FC-003, FC-005, FC-008, FC-016, FC-019, FC-020, FC-033. No tests existed for a directive on the comment's line in the RH5104 test classes ("none found" below).

Every row was run with `scripts/apply-fix.sh RH5104` under LF and CRLF, with the same result for both; every fixture compiles. The code stands in a method body unless stated.

Failing today (`invalid-result`), fix must be withheld:

| Axis | Members run |
|---|---|
| Directive | `#pragma warning`, `#pragma checksum`, `# pragma` with a space, `#if false` with disabled text and `#endif`, `#elif`, `#else`, `#endif`, `#region`, `#endregion`, `#nullable`, `#line 5`, `#line default`, `#warning` |
| Comment | `/** x */`, `/** */` |
| Whitespace | one space on both sides; none on either side (`a++;/** x */#pragma ...`) |
| In front | a statement; `{` of a block and of a type; `}` of a block; `}` of a member with `#endregion` behind; `}` of a type at the end of the file with `#endregion` (no final line break) and with `#endif`; a wrapped statement (target line above the comment's line); a multi-line raw string that ends on the line (`""".Length; /** x */ #pragma`); `)` of a wrapped parameter list; the comma of an argument; the comma of a switch arm; a `using` directive; a top-level statement |
| Other comments on the line | `/** x */ /** y */ /** z */ #pragma` (first two move, the third fails); `/* x */ /** y */ #pragma` (first moves, second fails); `/** l */ a++; /** x */ #pragma` (first moves, second fails); `/* p` line break `q */ b++; /** x */ #pragma` |

Holding today, fix must stay offered (`fixed`):

| Input | Existing test |
|---|---|
| `a++; /** x` line break `y */ #pragma` | none found |
| `a++; /** x */` with `#pragma` on the next line | none found |
| `using System; /// using` with `#pragma` on the next line | `ACommentBehindAUsingDirectiveInFrontOfADirectiveIsMoved` |
| `a++; /** x */ /** y` line break `z */ #pragma` | none found |
| `a++; /** x` line break `y */ /** z */ #pragma`, and the same with `/* x` | none found |
| `a++; /** x */ /* y */ /// z`, blank line, `#pragma` | none found |

Two traps for tests and code:

- In the `///` row, the directive is the trivia directly behind the comment, with no `EndOfLineTrivia` between them, because a `///` comment holds its own line break. A check for "next trivia is a directive" alone would withhold that fix.
- The input does not compile in `DocumentationMode.None`, so a test of RH5104-011 runs in `Parse` and `Diagnose` only.

Not reached, withheld or silent for another reason today: behind an attribute list, an enum member, or an accessor (RH5104-008); a tab around the comment (SHARED-FIX-015); a comment that documents the member below; a comment inside a hole (input does not compile).

Matrix *Trivia in a gap* (the gap between the token and the directive): nothing, `/* */`, and `/***` do not compile there; `/** */` on the line is the failing cell; `/** */` or a directive on a line of its own holds; an end-of-line `//` comment cannot stand in front of a directive on its line. No other matrix applies: the fix removes no token, builds no node, and moves no declaration.

The two examples of RH5104-011 cover the main cells. Beyond them, the test implementer should cover: no whitespace around the comment; `}` at the end of the file with `#endregion`; three comments with Fix All; `#if false` with disabled text; the raw string that ends on the line.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH5104 | must stay: still reports |
| RH5104 code fix, Fix All | must change: withheld for the class; all other results stay |
| Fixes excepted from SHARED-FIX-017 | must stay. RH3201 is handled by RH3201-010. RH5601 and RH8401 report nothing on the shape. RH6025 does report `a++;/** x */#pragma` (contrary to handover 01) and inserts a space, and its result compiles |
| Every other fix | not involved: SHARED-FIX-017 withholds them on the comment's line |
| Formatter, `Reihitsu.Core` | not involved |
| Rule page | not involved: a withheld fix does not change it |
| Spec RH5104 | done (01), one wording correction under *Internal choices* |
| Tests | must change; `EveryRequirementOfAnEnforcedSpecIsCovered` stays red until one tags RH5104-011 |

## Refuse option

The requested change is the refuse option: withhold the fix for a rare class by a cheap check. The alternative, also moving the directive to a line of its own, adds a second edit and an indentation decision for a shape with no corpus hit; not recommended.

Declaring the shape unsupported (from a `/** */` comment through a directive on the same line, in one token's leading trivia) is not an option: it deletes nothing. The RH5104 and RH3201 fixes edit text and format no node, so SHARED-FIX-010 would not withhold them and both guards would stay. No code that only serves this shape was found in `src/Reihitsu.Formatter` (`rg` for directive and comment handling), and `sdd/policy.md` does not declare a shape that deletes nothing.

No helper in `src/Reihitsu.Core` makes this decision. The nearest, `SyntaxTriviaUtilities.IsFollowedByDirective`, skips line breaks, so alone it would also withhold the fix for a directive on the next line. `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective` decides another question (SHARED-BLANK-011).

## Output questions

_None._ SHARED-FIX-003, unchanged, demands the withheld fix, and the class is rare.

## Internal choices

1. **How the guard decides.** (a) A trivia check on the comment and what follows it on its line; (b) a parse of the changed text, as RH3201's private `KeepsDirectiveValid` does. Both give the same offers for every row above. RH3201 needs the parse because it also removes whole lines (SHARED-BLANK-011); RH5104 keeps every line break, so here the one-line comment is the whole cause. Recommendation: (a), without sharing RH3201's method. (b) costs a full parse per diagnostic (FC-046).
2. **Scope of the refusal.** RH3201-010 permits withholding whenever a directive stands anywhere between the two tokens. Taking that over would withdraw fixes RH5104 offers today, one of them pinned by an existing test. Recommendation: keep RH5104-011 as drafted.
3. **Question 12, boundary by cause.** RH5104-011 states the cause; the bullets below it are consequences and match every row run. No missed member.
4. **The `Why` of RH5104-011 is too wide.** It says the compiler does not count a `/** */` comment in front of the directive. That is true only where documentation comments are parsed; otherwise the input is CS1040 (see *Premise*). Recommendation: add that condition to the sentence. No output changes.

## Issue goals

All "Done when" items serve the purpose; none is dropped. "The fix is still offered where the result compiles" holds for what this guard decides. It does not hold as "every offered result compiles": see the first follow-up candidate.

## Architecture findings

_None._ RH3201 and RH5104 each withhold for CS1040, but they decide on different edits (RH3201 removes line breaks, RH5104 does not), so they own no shared decision.

## Follow-up candidates

1. **RH5104's fix joins the tokens around a comment that touches the token in front of it.** Another mechanism in the same method: `GetCommentRemoval` removes the spaces behind the comment and keeps only those in front, so with none in front the two tokens touch. Run with `scripts/apply-fix.sh RH5104`, LF and CRLF alike; every input parses:

   | Input | Changed line of the result | Outcome |
   |---|---|---|
   | `return/* c */ a;`, `return/* c */a;` | `returna;` | `invalid-result` |
   | `int/* c */ x = 1;` | `intx = 1;` | `invalid-result` |
   | `goto/* c */ x;` | `gotox;` | `invalid-result` |
   | `a = a -/* c */ -b;`, `a = a -/* c */-b;` | `a = a --b;` | `invalid-result` |
   | `a = a +/* c */ ++b;` | `a = a +++b;` | `fixed`, but it now means `a++ + b` (`scripts/format.sh` prints it so): a silent run-time change |
   | `a = a -/* c */--b;` | `a = a ---b;` | `fixed`, the same change |

   Holding members: whitespace in front of the comment (`return /* c */a;`, `a - /* c */-b`), a comment that spans lines (`return/* c` line break `*/ a;`), and tokens that stay apart when they touch (`a/* c */ /b`).

   Facts for the filter: it damages user code (SHARED-FIX-003, compile error and run-time change), so it passes. No corpus hit in `src/` or `thoenissen/Scruffy` (`rg '\w/\*'`). RH6025 reports the input too, so the shape is rare by definition and withholding is no output question. RH5104-004 as written demands the wrong result ("the spaces behind the comment MUST be removed with it"), so its text needs the exception as well. RH3201-006 states the rule for RH3201, whose check `KeepsTheTokensApart` is private. No open issue found for it. Recommendation: an issue of its own, because its check would otherwise become a second copy of RH3201's; it is unrelated to directives.
2. **Sighting for the deferred register**, `region-directive-behind-doc-comment-second-pass.md`: `scripts/format.sh` needs a second pass to write the blank line in front of `#endregion` for `} /** x */ #endregion` behind a method and behind a type at the end of the file. The code is not damaged; no corpus hit. This is an independent run's sighting.
