Role: auditor
Commit: dc097ada3bf957a8ff183e160e62ab1a350acb11
Verdict: pass

## Scope

Repair delta against bdc69b590a0f59f12ed6366dd9c16251a5da79d4, head dc097ada3bf957a8ff183e160e62ab1a350acb11. `origin/main` is 695fa7a1f23bb83d9b99f5f00d57dfff44dda38f, equals `git ls-remote`, and is merged; the working tree was clean. The delta is what `14` to `18` describe: the Fix All and the new guard of the brace rules, the batch fixer of RH5123, one case of SHARED-BRACE-003, the change doc, one space in `shared/code-fixes.md`, and tests. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The repair stayed on the surface of the previous findings; its one spec change is the refusal finding 1 asked for. So this is the delta, not a second full audit. What `main` brought in since (RH3108) shares no code path with the run: resource files, the rule list, and the ID registry are the only files both changed.

Executed with a throw-away harness outside the repository (deleted), on the Release assemblies built from the merged tree:

- About 5,700 Fix All runs with about 33,000 offered single fixes of RH5405, RH5406, RH5407, and RH5123, over generated documents: nested `if`/`else`, `while`, blocks, lambdas, `switch` statements with and without a lambda in the header, top-level statements, LF, CRLF, mixed line endings, and, in two thirds of the time, `//`, `/* */`, multi-line, and `///` comments and `#pragma` pairs. Oracle: the fixes offered on the starting code, applied one after another in document order, each found again by its position in the code. Fix All gave the same text every time, kept every token (braces aside), comment, and directive, added no syntax error, and repeated Fix All reached a fixed point. No failure.
- The harness tells the two apart: with Roslyn's batch fixer in place of the brace rules' own Fix All, it shows the dropped closing brace of decision 9.
- Fix All of RH5405, one `if` in each of N methods, analysis included: 200, 800, 1,600, and 3,200 bodies take 77, 211, 394, and 384 ms. With a comment behind each body, 1,600 take 0.7 s, against 18.8 s with the batch fixer, which `main` uses.

## Findings

_N/A — no new finding._

Status of the findings of `13-auditor.md`:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | RH5405 to RH5407 create every change from the starting document, and the measured time no longer grows with the square; the class whose result depends on the order is refused by a check of one line (SHARED-BRACE-003). RH5123 has the batch fixer, as suggested; its own growth is decision 10 |
| 2 | closed | the comment is gone with the provider; RH5123 gave the document-order text in all runs |
| 3 | closed | the second space in the `Uses` row is gone |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A label behind the body withholds the fix: a label follows at all | `bodyLineEnd == null` and the parent of the next token is a `SwitchLabelSyntax` | `CreateClosingChange` moves a label under the same two conditions | same span; a statement, an `else`, and the end of the file are not touched | ok |
| No label above gives the column | `FindLabelAbove` | `GetMovedLabelIndentation` (RH5122-004) | the same method | ok |
| Other code starts the line of the `{` | first character behind `CopyLineIndentation` against the start of `switch` and of `{` | the line `GetMovedLabelIndentation` copies | same line, same whitespace | ok; on a line that starts with `switch`, no body inside the header starts its line, so `FindLineAnchor` withholds its fix |
| Bodies that end at one token share one closing change | span of the closing change | last token, next token, and end of the body's line, equal for all such bodies | the span cannot differ; the label guard therefore gives one answer for all of them, and the outermost body decides the text behind the braces | ok |
| Split directive pair | `body.ContainsDirectives`, then `SplitsDirectivePair` | `SplitsDirectivePair` alone on `main` | a split pair needs a directive between the two braces, and those all lie in the body's tokens | ok, same verdict |
| Document, position, and comment guards of Fix All | `CreateFixAllProvider` | `RegisterCodeFixesAsync` | both ask SHARED-FIX-012, -015, -017, -018, and -021; the brace fixes do not use the formatter (SHARED-FIX-011) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Column of a moved label, and whether it comes from other code | `BlankLineCodeFixUtilities.GetMovedLabelIndentation` and `IsMovedLabelIndentedFromOtherCode`, both on `FindLabelAbove` | one |
| Braces around an `if` or `else` body, single and Fix All | `StatementBracesCodeFixProviderBase.ApplyCodeFixesAsync` | one; the single fix is the same method with one span |
| Whether a Fix All that registers nothing may change a document | `ReihitsuCodeFixProviderBase.CreateFixAllProvider` | one, reused |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange` (RH5405, RH5406, RH5407), `…InASwitchBehindALambdaInItsHeader` | exact text, exactly the marked reports stay, no action on the result, Fix All equals the single fixes, LF and CRLF | an offered fix, another text or count | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` (new) | adequate |
| `FixIsWithheldForALabelBehindTheBodyWhenOtherCodeStartsTheLineOfTheBrace` (7 rows) | no action, whatever starts the line | an offered action | `VerifyNoCodeFixIsOffered` | adequate |
| `FixIsOfferedForALabel…NoOtherFixCanChange`, `FixIsOfferedForAStatement…` | the other side of each of the three conditions | a withheld fix, another column | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | adequate |
| The six tests of bodies that end at one token | every brace, in order; the code behind them once | a dropped or repeated brace or token | `VerifyFixAllInOneIterationWithEndOfLine` | adequate; two and three bodies, a statement, a label, and both places of the `else` |
| `LabelThatWithholdsTheBracesOfTheBodyInFrontOfItGetsOneLayoutInEveryOrder` | RH5122 releases the brace fix, one final text | an order with another text | `VerifyEveryOrderAsync` | adequate |
| `FixAllOfBodiesInManyMethodsGrowsLinearly`, `FixAllOfBodiesInOneMethodGrowsLinearly` | Fix All time in proportion to the bodies, and the exact result | ratio over 20 for 8 times the input | `LinearCostVerifier` | adequate; red before the repair (30 to 48), at most 11.8 after it |
| `RH5123…FixAllRegistersNoFixOnAChangedDocument` | every fix is decided on the starting document | a registration on a changed text | `RecordingCodeFixProvider` (new) | adequate for the mechanism; the texts are pinned by other tests |

Every changed expected value is decided: the withheld class is a fix withheld for a rare input class, because RH5122 reports every label in it, and the change doc lists it as item 11; the braces of bodies that end at one token follow from the unchanged SHARED-FIX-002 and SHARED-FIX-003. No rule page changed in the repair.

## Failure classes dismissed

- FC-001, FC-002, FC-003: see *Guard scope*; both sides of each new condition are tested.
- FC-004, FC-005, FC-019 to FC-021: the directive guards moved into a method unchanged; comments and directives were kept in every run.
- FC-006, FC-022 to FC-025, FC-036, FC-045: no token or literal changes, no rename, no type is read.
- FC-007, FC-008, FC-009, FC-026, FC-027: overlapping and nested bodies, `else if` chains, and repeated application were generated; every offered action changes the text.
- FC-010 to FC-014, FC-028 to FC-030, FC-038 to FC-043: no formatter phase, no formatted node, no declared shape.
- FC-015, FC-016, FC-018: see *Policy ownership*; no rename.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*; expected texts come from the spec examples.
- FC-031: the changed summaries describe the code; see the second hint.
- FC-032: the tree was built in Release after the merge, and the spec checker ran after it.
- FC-037: no text-only claim.
- FC-044: the guard reads the start of one line and models no result of another fix.
- FC-046: see finding 1. What grows faster than the input is left to bodies that hold a directive and to labels behind bodies, both rare, and there no faster than on `main`.

## Architecture findings

_None._

## Hints

- Fix All of RH5405 to RH5407 decides the line ending on the starting document, as on `main`. A fix removes the blank lines below its header, so in a document with mixed line endings where these blank lines make up the majority, it can turn the detected line ending around: applied one after another, the next fix is then withheld, while Fix All applies it (seen with seven blank lines behind one `if (a)`). The result is correct code in the line ending the file had in the majority. Pre-existing, and RH5604 reports the file. It qualifies the sentence in `18-spec-checker.md` that no guard can start to withhold after an earlier brace fix.
- The summary of `ApplyCodeFixesAsync` says the facts of the whole document are read once; for a body that holds a directive, the walk over the directives runs for that body. The comment in `IsWithheldForDirective` states this exception, so it is no finding.

## Follow-up candidates

- The first hint: Fix All of RH5405 to RH5407 differs from document order (SHARED-FIX-002) when a fix changes the detected line ending. Caller: Fix All in an IDE or `dotnet format`. No damage to user code. No corpus hit in `src/`, where `git ls-files --eol` lists no C# file with mixed line endings; `thoenissen/Scruffy` was not searched — `register`.
