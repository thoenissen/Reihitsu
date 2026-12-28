Role: auditor
Commit: 470e7ab9a68aab6b062150b6831b948fdb712c72
Verdict: findings

One high finding: the fix is still offered, and still damages the declaration, when the opening quote is a typographic one. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head `470e7ab9a68aab6b062150b6831b948fdb712c72`, base `origin/main` = `9d29420483e70dda3b415246cfe1debb09439131`, merged. The diff is what the handovers describe: the RH8309 provider, one new test class, `RH8309.md`, the ID ledger, and the run's files.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `WouldMoveUnclosedAttributeValue` in the RH8309 provider (`StartQuoteToken.IsMissing: false`), its documentation comment, and RH8309-010 in `sdd/specs/analyzer/RH8309.md` | FC-001, FC-002, FC-016 | – | same requirement | An attribute value that starts with a typographic quote also runs to the end of the comment, but the parser marks that opening quote as missing, so the guard lets the fix through. The declaration, or a directive, ends up behind `///` (SHARED-FIX-003, RH8309-004). RH8309-010 names only `"` and `'` and demands the fix for "a value without an opening quote", so the spec asks for this output. Details below | Refuse the class by its cause, that the value runs to the end of the comment, with an equally cheap check. One form that held in every check below: the closing quote is missing and the opening quote token is not empty including its trivia (`StartQuoteToken.FullSpan`), instead of not missing. State the class in RH8309-010 and the documentation comment, and add tests for `///` and `/** */`, for a custom element, and for a kept position |

### Finding 1 — the counterexample

`scripts/apply-fix.sh RH8309` on this input, which compiles, gives `invalid-result` with LF and CRLF:

```csharp
class C
{
    /// <returns>R</returns>
    /// <summary x=“1”>S</summary>
    int Run()
    {
        return 1;
    }

    int B;
}
```

```csharp
class C
{
    /// <summary x=“1”>S</summary>

    /// <returns>R</returns>    int Run()
    {
        return 1;
    }

    int B;
}
```

To the author, both quotes are there. A caller reaches it: the code fix on any document with a pasted typographic quote. The parser puts the typographic quote into skipped trivia of a missing `DoubleQuoteToken`, reads the value up to the next `"` or the end of the comment, and does not end it at a typographic closing quote. The value here is `1”>S</summary>` and the line break.

The defect exists on `main` as well: this diff does not cause it, but it is the issue's defect in the same decision, and the new requirement writes it down as intended.

### Finding 1 — the class

Axes: opening quote, attribute kind, comment form, what moves, what stands behind the comment. All run with LF and CRLF.

| Member | Result |
|---|---|
| Text attribute opened by `“`, `”`, or `‘`, not closed (`x=“1 the text`) | **fails** |
| The same "closed" by a typographic quote: `<summary x=“1”>S</summary>`, `<include file=“a.xml” path=“y”/>`, `x=‘1’` | **fails** |
| In a custom element that moves with `<summary>` (`<custom x=“1”/>`) | **fails** |
| In front of `int A;` | **fails**; compiles, and the field is comment text (`fixed`) |
| In front of `#pragma warning disable CS0168` | **fails**; the directive is comment text |
| In `/** */`, on one line and on several | **fails**; `<returns>` becomes part of the value: `/** <summary x=“1 the text  <remarks>R</remarks>*/` |
| Opened by a typographic quote and closed by `"` | holds, sorted |
| `cref=“C the text`, `cref=“T:… the text`, `name=“a the text` on `<param>`, each also with a closing typographic quote where tried | holds, ends on its own line |
| The element keeps its position (`<remarks x=“1”/>` as the last block) | holds, the elements in front are sorted |
| Inside a nested tag of `<summary>` | holds, no fix (SHARED-DOC-017) |
| Opened by `"` or `'`, "closed" by a typographic quote (`x="1”/>`) | holds, no fix; the value does run to the end |
| Every ASCII shape tried | holds |

The enumeration rests on two generated sweeps over the parser version of the repository (Microsoft.CodeAnalysis.CSharp 5.13.0), outside the repository:

- 600,000 comments with random tag fragments. The last empty element took in the comment's line break in 103,332. The guard missed 32,281 of these, every one with a typographic quote, and never refused a comment without the line break. The check on `StartQuoteToken.FullSpan` had no miss and no needless refusal. No element with an end tag of its own took in the line break.
- 563,512 comments with two elements that the guard lets through, swapped as the fix does and parsed again, in `///` and both `/** */` forms. All failures (a lost member or a changed element) have a last element with a typographic opening quote; the check on `FullSpan` finds every one.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does an attribute value run to the end of the comment? | Last top-level node, its last attribute, the quote tokens' `IsMissing` | The parser's rule for where a text value ends | Not for a typographic opening quote | finding 1 |
| Is it the last element that matters? | `Content.LastOrDefault()` | The parser: such a value takes everything behind it | Agrees in both sweeps; no text node follows such an element | ok |
| Does the element move? | Span of the last block before and after `SortBlocks` | `CreateReorderChanges`, same `GetBlocks` and `SortBlocks` | Same code; the last element always belongs to the last block when a block exists, and a report needs two | ok |
| Offered or not | `RegisterCodeFixesCoreAsync` | `ApplyCodeFixAsync` and `BatchFixer` | Both run only on registered actions | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Order of the blocks | `SortBlocks` in the provider; the rank in `XmlDocumentationElementOrderingUtilities` | one owner each |
| Unclosed attribute value | `WouldMoveUnclosedAttributeValue`; `DocumentationCommentCodeFixUtilities.IsRepairedTag` decides the wider SHARED-DOC-029 question and also reads `ContainsSkippedText` | different decisions, no duplicate |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The two withheld specification examples | No fix for any marked comment | An action registered for one | `VerifyNoCodeFixIsOffered` | adequate |
| The two offered specification examples | Exact result, one Fix All pass | Other text, no fix, second pass | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `VerifyNoCodeFixForReportedElementWithAnUnclosedValue` | No fix, whatever the value holds | A form with a fix | `VerifyNoCodeFixIsOffered` | adequate for `"` and `'`; no typographic quote, part of finding 1 |
| `VerifyNoCodeFixWhenAnotherElementThatMovesHasAnUnclosedValue`, `VerifyNoCodeFixWhenALaterQuoteClosesTheFirstOne` | The moved element decides, not the reported one | A fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyNoCodeFixThatWouldTurnTheDeclarationIntoCommentText`, `VerifyNoCodeFixThatWouldTurnACommentOrDirectiveIntoCommentText`, `VerifyNoCodeFixForAnUnclosedValueInFrontOfALaterDocumentationComment` | No loss behind the comment | A fix offered, also where the result compiles | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyFixSortsElementsInFrontOfABlockWithAnUnclosedValue`, `VerifyFixMovesATagTheParserCompletesWithoutAnUnclosedValue` | The guard refuses no more than it must | No fix, other text | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyFixAllSortsTheCommentsAroundAnUnclosedValue`, `GetFixAllScenario` | Fix All sorts the others and leaves the withheld one reported | Other text or markup | `Verify` with markup, base class | adequate |

Visible output (check 10): every expected fix result is today's output and is demanded by RH8309-004; every withheld one follows from SHARED-FIX-003 for a rare class. Withholding for finding 1 is the same case and puts nothing in question.

## Failure classes dismissed
- FC-003 — both sides of each condition are tested, apart from finding 1.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the gap behind the comment is reached only through finding 1; matrix *Trivia in a gap* holds for ASCII quotes.
- FC-006, FC-022 to FC-025, FC-027, FC-029, FC-045 — no code token, literal, or type is read or rewritten.
- FC-007, FC-008, FC-009 — one application sorts; a fix that stays offered has at least one changed block; Fix All is tested.
- FC-010 to FC-014, FC-028, FC-030, FC-038 to FC-043 — the fix does not call the formatter, and no unsupported shape is involved.
- FC-015 — see *Policy ownership*.
- FC-017, FC-033, FC-034, FC-035, FC-037 — exact text, LF and CRLF, the issue's own shape, values from the spec; the comment repair is proven by `verify-text-only.sh` (08-cleaner.md).
- FC-018, FC-036 — nothing is renamed.
- FC-026 — blocks are compared by span; matrix *Picking the last element* holds (two, three, and more elements, equal rank).
- FC-031 — the comments match the code; the one of the guard shares the gap of finding 1.
- FC-032 — no formatter change.
- FC-044 — the guard reads the parser's own tokens.
- FC-046 — one more linear walk and one stable sort, only for a comment with an unclosed value; no recursion.

FC-016 for sibling rules: the other fixable documentation rules under `Rules/Documentation` were run on seven fixtures with a typographic quote. Only RH8305 reported anything; its fix lays out the well-formed `<summary>` and leaves the other element and the declaration as they are. For the rest, the sweep shows no report on these inputs and nothing more; the skeptic covers them for ASCII quotes. The formatter kept every typographic value and the declaration behind it.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
