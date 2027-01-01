Role: auditor
Commit: 23ba32c8f31fb3b6a44f326c8355736431484594
Verdict: findings

One small code duplication and one stale spec sentence. No requirement of the issue fails, and no user code is damaged in any shape tried. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `92b97eed6b798a8169edbc5a6ce30ce204c9a88e...23ba32c8f31fb3b6a44f326c8355736431484594`. The checkout is the head, `git ls-remote` gives the base SHA, and the base is merged. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.

The issue's goals: rule, fix, spec, rule page, and the interaction with RH5110 and RH5404 are addressed. "The fix result equals whole-document formatting" is departed from by answers 2A, 4A, 5A, and 6B; decision 4 is still to be carried out in the PR text.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `RH3108…CodeFixProvider.GetRemovalSpan`, the `while` loop behind the semicolon | FC-015 | – | PR-introduced | The loop is a private copy of `AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind` (`Reihitsu.Core`), which the fixes of RH6005 and RH6021 call for the same question: the whitespace behind a token on its line. The copy already differs: it tests `char.IsWhiteSpace`, the owner `SyntaxFacts.IsWhitespace`, which is what the compiler reads. Run: `}⏎;<U+FEFF>⏎class B;` compiles, and the fix leaves a line that holds only U+FEFF, although nothing but whitespace stands behind the semicolon, so RH3108-005 takes the whole line. Members: space, tab, and U+00A0 hold (run or pinned by tests); U+FEFF and U+001A fail (U+FEFF run, U+001A by the two definitions). The input is rare; the duplicate is the finding, not the character. | Take the end of the run from `GetWhitespaceRunBehind` for the semicolon token and delete the loop; no handling of a single character. |
| 2 | low | `sdd/specs/formatter/indentation.md`, FMT-INDENT-040, last sentence of its first paragraph | FC-031 (spec text) | – | PR-introduced | The sentence names the kept semicolons on the brace's line: "one a conditional directive inside the declaration keeps …, or one a comment on that line keeps …". Before the change these were all of them; now `};` of an extension block below a conditional directive is kept there too, with no directive inside it. The output is not affected. | Name the third case, or refer to FMT-STRUCT-031 without a list. |

Owners: 1 implementer, 2 spec author.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Report the semicolon (`OnDeclaration`) | The declaration's own semicolon token, then `KeepsSemicolonBehindClosingBrace` | `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon`, the same two calls; it adds `KeptParts`, which is empty in a document | Same owner, same span; the clause for a node-level root never holds in a document, where the end-of-file token follows | ok |
| Keep the semicolon of an extension block (`IsExtensionBlockBelowConditionalDirective`) | Leading trivia of the block's first token, attribute list included | `HasConditionalDirectiveInsideDeclaration`, from the end of the first token to the closing brace | The two spans meet at the first token without a gap. Another build needs `new`, or a qualifier, directly in front of `extension`, so its directive always stands in this leading trivia | ok |
| Offer the fix (gap is whitespace) | Text from the end of the closing brace to the semicolon | `HasMeaningfulTriviaInGap`, over the same two trivia lists | Same span, and independent of the documentation mode. U+FEFF or U+001A in the gap withholds the fix, which is safe | ok |
| Semicolon on the brace's line or a later one | Start of the semicolon's line against the end of the brace | RH3108-005, RH3108-006 | `<=` covers the brace at the start of the line | ok |
| Nothing but whitespace behind the semicolon | Up to the end of its line | `GetWhitespaceRunBehind` | Same span, other character set | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which semicolon stands behind a closing brace, and which stays for another build | `EmptyTypeDeclarationSemicolonAnalysisUtilities` only; callers are the analyzer, the formatter transform, and `KeepsBracesForSemicolon` | one owner |
| Whitespace-only gap | `FormattingTextAnalysisUtilities.IsWhitespaceOnly`, called | one owner |
| Whitespace run behind a token | `AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind`; the loop in the new provider | finding 1 |
| What goes with a removed semicolon | `BuildTriviaBehindRemovedSemicolon` (formatter, empty-type fixes) and `GetRemovalSpan` (RH3108) | two outputs by decision: answers 5A and 6B |
| Comment on a changed line, tabs, hidden code | `ReihitsuCodeFixProviderBase`, inherited | one owner |
| The boundary in the specs | FMT-STRUCT-031; RH3108-003, RH5110-003, RH5404-004, and SHARED-DIAG-008 refer to it | one statement; finding 2 is a stale paraphrase |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH3108…AnalyzerTests` | Each of the nine kinds is reported on the semicolon; the fix removes it | A kind missing in the dispatch, another span, a changed brace | Exact text, one Fix All iteration, LF and CRLF | ok |
| `RH3108…AnotherBuildTests` | The formatter's boundary, both sides of each condition | A kept semicolon reported, or a removed one not | Exact diagnostics, by build and line ending | ok |
| `RH3108…SharedLineTests` | What goes with the semicolon | One character more or less removed; a mixed line ending changed | Exact text; `VerifyExactCodeFix` for mixed endings; every documentation mode | ok; no row for whitespace other than spaces (finding 1) |
| `RH3108…CommentTests` | No fix behind a comment or a directive, or on a comment's line | A fix offered for one of the gaps, also behind an enum or a namespace | `VerifyNoCodeFixIsOffered…`, in every documentation mode | ok |
| `RH3108…AnalysisCostTests` | Linear in the number of declarations | Quadratic growth | `AnalysisCostVerifier` | ok; nesting is decision 9 |
| `RH3108…FormatterTests` | The formatter removes what is reported and keeps what is not | The surfaces differ | `VerifyFormatter` | ok |
| `DeclarationClosingBraceSemicolonExtensionBlockTests` | The new condition, every directive kind, both sides | Semicolon removed below a directive, or kept elsewhere | `AssertRuleResult`: exact, second pass, LF and CRLF; red before the change | ok |
| The three new RH5404 and RH5110 tests | The fixes keep the semicolon where the body is laid out | The semicolon missing | Exact text, LF and CRLF; red with the helper of `main` | ok |

Visible output: every new expected value follows an answer of `00-lead.md`, the rare-class refusal of decision 1, SHARED-FIX-006 (whitespace and blank lines around the edit), or SHARED-FIX-017. The rule page matches the spec. Nothing is undecided.

Run by me, all as specified: `scripts/apply-fix.sh RH3108` on nine fixtures under LF and CRLF (semicolons sharing lines, adjacent removals, nested types, extension blocks, `#line`, a comment in front of the brace, unusual whitespace; the only deviation is finding 1); `scripts/format.sh` twice on two fixtures with extension blocks below and next to directives (second pass unchanged, output not reported by RH3108).

## Failure classes dismissed

Checked and holding: FC-001, FC-002, FC-003 (guard table); FC-004, FC-005, FC-019, FC-020, FC-021 (matrices *Both sides of a removed token* and *Trivia in a gap*: each cell is withheld, unchanged, or pinned); FC-007, FC-008, FC-009 (one removal per diagnostic; removals never overlap, as a closing brace lies between them); FC-010, FC-012, FC-013, FC-014 (the formatter owns the concern, its output is not reported); FC-016, FC-026, FC-027 (nine kinds; the token comes from the diagnostic's span); FC-017, FC-033 to FC-035 (tests); FC-044 (the new condition refuses by the directive's place); FC-046 (one walk per declaration, only where it contains directives; decision 9 for nesting).

- FC-006 — only a token that declares nothing is removed, and a closing brace stays in front of what follows.
- FC-011 — no loop until stable.
- FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 — no name, literal, expression, or type is read or rewritten.
- FC-028 — the transform reads the block in its tree on both paths; RH5404 and RH5110 pin the node-level one.
- FC-030 — the new fix formats nothing.
- FC-032 — the cleaner built and tested at 908f72d; only Markdown follows.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041 to FC-043 — no shape is declared unsupported. FC-040 is retired.

## Architecture findings

_None._ Finding 1 is a copy that one call removes.

## Hints

- FMT-STRUCT-031, `Why:`: "Which brace another build pairs it with is known only by reconstructing that build" followed the sentence about the declaration's closing brace. It now follows the sentences about the extension block's semicolon, so "it" no longer has its subject.

## Follow-up candidates

_None._
