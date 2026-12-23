Role: skeptic
Commit: c256047
Verdict: output question

The premise holds and the draft's option A is sound. The spec author's three questions stay open; question 3 needs one more example before it is asked (*Output questions*). Three spec findings are internal (*Internal choices*). The issue's and the comments' "decided" target behavior was read as a proposal. No prompt text carried an intended fix.

## Premise

Real, and reached by the CLI, the Playground, and whole-document formatting (`FormatSyntaxTree` runs `CleanupPhase` on the whole file).

- `CleanupPhase` removes end-of-line trivia only at the end of a token's trivia list. The line break of a final directive or `///` comment lies inside that structured trivia, so it stays.
- `RH5603` works on the text alone (`OnSyntaxTree`), so it reports it. RH5603's subject is a layout with a fix, so formatter output that it reports contradicts SHARED-DIAG-010 (FC-013).
- Sweep: 2455 files, every file end of *Breaking inputs* × five tails (`none`, `⏎`, `⏎⏎⏎`, `⏎···`, `⏎···⏎`) × what stands in front (a class; a class and a blank line; a using directive; a top-level statement; nothing), LF, plus CRLF for a class and nothing. `scripts/format.sh --force <dir>`: 1870 formatted, 35 skipped for syntax errors (all `#error`), 15 unsupported (all regions behind a top-level statement).
- `scripts/apply-fix.sh --diagnostics-only RH5603` on 136 formatted files (class or nothing in front): 240 diagnostics in 272 runs. On the same files without the final line break: 0. The silent ones today end in `//`, `////`, `/* */`, or `/** */`, or stand behind `#line hidden`.

Target output checked without an implementation, by deleting only the final line break from today's output:

- 491 such files (LF and CRLF) formatted again: 0 changed (FMT-PIPE-004).
- 136 of them through `scripts/compile-fixture.sh`: 136 compiled, 0 with errors.
- RH5020, RH5023, RH5032, RH5104, RH5602, RH8201, RH8302, RH8303, RH8304, RH8305, RH8307, RH8308, RH8309, RH8401 over the class fixtures, with and without the final line break: same number of diagnostics for each file. No other rule needs the line break.
- The five tails give the same output apart from the final line break. The one other difference is a CRLF file whose only line break is the final one: without it, the formatter writes the platform's line ending (`/// <summary>a</summary>`), as FMT-PIPE-007 has it today.

The change doc's claim that no code-fix result changes holds as far as a search shows: no call site in `Reihitsu.Analyzer.CodeFixes` passes a compilation unit as target, and the node-in-document entry points write back only the target, while a final directive or comment belongs to the end-of-file token.

## Mechanism and candidates

_N/A_ as a bug. The class, decidable for any file: the last line break of the file belongs to structured trivia in the end-of-file token's leading trivia — a directive or a `///` comment. These are the two kinds the sweep found; FMT-CLEAN-005 states the rule by the cause (nothing but whitespace and line breaks up to the end of the file), not as a list.

## Breaking inputs

Classes that can reach the change: FC-002, FC-003, FC-010 (CRLF), FC-013, FC-016 (sibling holders), FC-017, FC-020, FC-031. Matrices for every change: *Trivia in a gap* applies to the gap behind the last content and is spanned by the axes below; the others do not apply (no token removed, no node handled, no list element picked, no analyzer path).

Axes: what ends the file × the tail behind it × what stands in front × LF/CRLF. Every member below keeps one final line break today for each tail that has a line break, unless it is marked as holding.

| What ends the file | Members run | Existing test of the new value |
|---|---|---|
| directive, last piece a token | `#endif` (active and behind disabled text, nested, behind `#else`), `#pragma warning restore`, `… CS1591`, `… CS1,`, `#pragma`, `#pragma checksum …`, `#nullable restore`, `#nullable disable warnings`, `#line default`, `#line hidden`, `#line 5 "a.cs"`, `#line (1, 1) - (2, 2) 3 "a.cs"`, `#warning`, `#define X`, `#undef X` (only in a file without code), `CS1591` + `U+FEFF`, `# pragma`, an indented directive | none found |
| directive, last piece text | `#warning Text  x`, `#pragma foo bar`, `#pragma foo "a`, `#endif // c`, `#pragma … // end` | none found |
| region | `#region R⏎#endregion`, `#region⏎#endregion x` | none found |
| `///` text | `/// x`, two lines, `///`, `/// x⏎///`, `/// x···`, indented, behind `}` on its line, `/// x⏎⏎/// y`, `/** y */ /// x` | none found |
| `///` XML closed | `/// </summary>`, `/// <summary>a</summary>` (the formatter splits it), `/// <inheritdoc/>`, `<![CDATA[ x ]]>`, `<!-- x -->`, `<?pi x?>`, `&amp;`, `<see cref="C"/>` | none found |
| `///` XML not closed, so the line break lies inside a tag, an attribute, a cref, a CDATA section, a comment, or a processing instruction | `<summary`, `<summary···`, `<a b=`, `<a b="x`, `<see cref="C`, `<see cref="A{`, `<paramref name="x`, `</a`, `<`, `<summary>`, `<![CDATA[ x`, `<!-- x`, `<?pi x`, `&amp` | none found |
| mixed | `/// x⏎#pragma …` and `#pragma …⏎/// x`: only the last one loses its line break | none found |
| holding today, must stay | `// x`, `//// x`, `/* x */`, `/** x */` (one and two lines), `/// x⏎// y`, `/// x⏎/** y */`, `} /** x */` | `CleanupPhaseTrailingDirectiveAtEndOfFileTests` (comment tests), `EndOfFileWhitespaceTests`, `WhitespaceCleanupTests` |
| file untouched | active `#error Text`; `#undef X` behind a token | the second: `FormatSyntaxTreeLeavesSyntaxInvalidTrailingDirectiveFileUntouched`; the first: none found |

The unclosed-XML row is the one a check for "a documentation comment that ends in XML text" would miss (FC-016): the line break stands in a different place there. One data-driven test over the `///` rows covers it.

What to cover:

- In front: a token, a comment, another directive, a using directive, a top-level statement, nothing, a byte order mark alone (`U+FEFF` + `/// x⏎` and + `#pragma …⏎`). The line break in front of the last line stays.
- Tail: the five above. `OutputWithoutFinalLineBreakEqualsOutputWithFinalLineBreak` in `EndOfFileWhitespaceTests` already checks the tail property for tokens and block comments and takes rows for the new ends.
- Terminators: `\r`, U+0085, U+2028, and U+2029 behind `#pragma`, `#endif`, and `/// x` become the detected line ending today and stay; they go too. One row is enough. That RH5603 does not report the last three is already in the deferred register (`rh5603-file-ending-in-unicode-line-separator.md`).
- RH5603 on formatted output: `RH5603FileMustNotEndWithANewlineFormatterTests` has no directive, no `///`, and no file without code. RH5603's own tests have none of the three either.

Existing tests whose expected value changes, beyond the spec author's list (found by searching the test projects for string ends; not run against a change):

- `DeclarationClosingBraceSemicolonRemovalTests`: line 1355 to 1366 (four rows with a directive; the summary too) and the raw string that ends at line 459
- `EmptyTypeDeclarationTrailingSemicolonTests`: `DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`
- `ZeroWidthTokenLineStartTests`: `EndRegionBehindLastClosingBraceOfFileEndingWithLineBreakTakesColumnZero`
- `WhitespaceCleanupTests`: `TrailingDisabledTextIsLeftUnchanged`, besides `TrailingDirectiveKeepsItsLineBreak` (line 77)

The two test classes the spec author left unread hold: `TrailingPragmaAtEndOfFileTests` has no final line break in its inputs, and `ReihitsuFormatterTrailingDirectiveAtEndOfFileTests` asserts containment only, so it does not pin the end of the file (FC-017). Test names and summaries that say "keeps its line break" or "is left unchanged" become wrong (FC-031).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `CleanupPhase` | must change |
| Formatter, every other phase | must stay; gives the same output with and without the final line break |
| CLI | no code; `--check`, `--dry-run`, and write mode follow the output |
| Playground | no code; shows the same output |
| RH5603 analyzer, code fix, Fix All | must stay (option A) |
| Other code fixes | not involved |
| `Reihitsu.Core` | not involved |
| `documentation/rules/RH5603.md` | must stay; already states the rule without an exception |
| Specs | `cleanup.md`, `RH5603.md`, FMT-STRUCT-031's example; no other spec states the old behavior |
| Tests | must change, as listed above |

## Refuse option

- **Formatter as it is, RH5603 as it is.** No code. The formatter's own output keeps a diagnostic that formatting cannot clear, against SHARED-DIAG-010. Not recommended.
- **Option B: RH5603 accepts the line break.** The analyzer, today a scan of the text, would have to read what the last line belongs to in the syntax tree, for the same two kinds; its fix result and its span change with it. More code than option A, in the analyzer, and two ways for a file to end. Not recommended.
- **Narrower: directives only, `///` left out.** Saves the second kind and leaves the same disagreement for it. Not recommended.
- **Declaring the shape unsupported** is not a sensible option: it would refuse whole files that end in `#endif`, deletes no special case, and no phase needs a guard for the shape.

The change needs no new type and no prediction. The corpus has no hit: of the 1057 C# files of `thoenissen/Scruffy` and this repository's `src/` and `tests/`, none ends in a directive or a `///` comment, with or without a final line break. A directive end is still not a rare shape in general: a whole file inside `#if … #endif` ends this way. A `///` end is rare.

## Output questions

The spec author's questions 1 to 3 are the complete list of file ends that change, as the sweep confirms. Recommendation: A for all three. Two amendments before they are asked:

**To question 3 · Formatter · a file that holds no code** — add the member people write most, a file inside `#if … #endif`. The CLI parses without preprocessor symbols, so to the formatter such a file holds no code:

Input:
```csharp
#if NEVER
int ignored;
#endif⏎
```

Before (`main`): unchanged, and RH5603 · File must not end with a newline reports the line break.

After, A (recommended) — not reported by RH5603:
```csharp
#if NEVER
int ignored;
#endif
```

After, B: unchanged, and RH5603 no longer reports it.

Why A: with B here and A in question 1, the same file would end differently for `#if NEVER` and `#if !NEVER`, because only the second holds code for the formatter.

**To question 1** — "every other directive" has one exception to name: a file with an active `#error` is not formatted at all, today and under each option.

## Internal choices

1. **FMT-CLEAN-007 claims "every directive", but an active `#error` never applies.** `class C … }⏎#error Text⏎⏎⏎` comes back byte-identical, because the formatter skips a file with a syntax error (FMT-PIPE-005). The requirement already excepts the missing `#endif` for that cause. Recommendation: state the cause once — a file with a syntax error, such as one with an active `#error` or without its `#endif`, stays untouched. Owner: spec author.
2. **FMT-CLEAN-005 and FMT-CLEAN-006 leave whitespace inside a `///` tag open.** FMT-CLEAN-006 keeps whitespace "at the end of the text" of a `///` comment, and FMT-CLEAN-005 removes "whitespace trivia that ends the file". For `/// <summary···⏎` the spaces stand inside a tag, not in text. They stay today, with and without the final line break, and RH5602 does not report them. Recommendation: say that whitespace inside a `///` comment stays wherever it stands in the comment. The alternative, removing it, would be a visible change and belongs to the non-goal on comment whitespace. Owner: spec author.
3. **RH5603-001 leaves out a file of line breaks and whitespace only.** The draft reports only "when a non-whitespace character stands before them", while its new wording speaks of files with and without code. Observed: files holding only `⏎`, `⏎⏎`, `···⏎`, or a byte order mark and `⏎` are each reported (`one.cs(1,1)-(2,1)`, `nl.cs(1,1)-(3,1)`, `spnl.cs(1,4)-(2,1)`, `bom.cs(1,1)-(2,1)`), and the formatter empties them, the byte order mark apart. Analyzer and formatter agree, so nothing visible is in question. Recommendation: drop the condition and state that such a file's line breaks are reported from the first one on; one test, none found today. The alternative, leaving it out as before, keeps an input the code decides and no spec mentions. Owner: spec author.

The spec author's four internal choices stand. On the second one: answer 4 of the accepted change doc `directive-line-end-whitespace.md` covers only the blank lines "as today"; it does not decide the last line break, so question 3 is still needed.

## Issue goals

- "FMT-CLEAN-005 applies without exception", output without a final line break, RH5603 silent on formatted code, idempotency: keep.
- "RH5603's spec gains the case as a requirement": met by widening RH5603-001 and RH5603-002; no visible output.
- "Regression tests cover `#endif`, `#pragma`, and a directive with a trailing comment": too narrow; add `///` (closed and unclosed XML), files without code, and CRLF. No visible output.
- The two cases added in the comments, `///` and the whitespace-only last line behind a directive, belong here and are covered by questions 2 and 3.

## Architecture findings

_None._ RH5603 decides on the text and the formatter on the tree; that is the ordinary analyzer and formatter pair (FC-013), which this change brings together. No code fix or entry point predicts the result.

## Follow-up candidates

_None._
