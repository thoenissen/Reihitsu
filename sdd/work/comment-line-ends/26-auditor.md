Role: auditor
Commit: 13b92c840686a8ba9d08c5c45a1723158a3cb6ce
Verdict: findings

## Scope

Audit of the changes since `0793fd7` (the state of `12-auditor.md`): head `13b92c8`, base `de3226e` (`git ls-remote` agrees, merged). The tree was clean, and the diff is what `20` to `25` describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. Not audited: what came from `main` alone. Audited in addition: every consumer of the changed whitespace definition, and the change together with FMT-USING-013 of #2498.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's messages copied into it as background were not used; `00-lead.md` holds the answers.

**Previous findings**

- #1: `superseded` by batch 4 (row 18). The character is content now, and the output for the example is that of `main`.
- #2: `superseded` by batch 4. Its cause is gone: `GetContentSpan` and `TrimLineEnds` both use `char.IsWhiteSpace`, and `StartsBesideStartTag` is deleted.
- Hint of `18-auditor.md` on `StartsBesideStartTag`: gone with the method. Hint on `RH5604.md`: unchanged by decision (row 16).

**Executed**, with fixtures and a build of `de3226e` outside the repository; `¤` stands for `U+FEFF` or `U+001A`:

- 20,000 generated files, half with comments, documentation, and disabled text, half with using blocks in the shapes of FMT-USING-013, all with `¤` and whitespace at line ends; 40 % LF, 40 % CRLF, 20 % mixed. No failure in: `¤` gives the output a visible letter gives; a second pass changes nothing; no whitespace is left at a line's end; a mixed file ends with one line ending; for LF files, the output is that of `main` with every line end trimmed.
- On the same files, `FormatNodeInDocumentAsync`, `FormatDocumentationElementInDocumentAsync`, and `OrganizeUsingDirectivesInDocumentAsync` treat `¤` as a letter, and for uniform line endings the using entry point writes what `main` writes. The checks fail as they should when the two builds are swapped.
- `scripts/apply-fix.sh` for RH5205, RH5404, RH7207, RH8305, RH8307, RH8401, and RH8402, LF and CRLF, with `¤` and with a letter in its place: same result, all converge.
- The first fix action of every rule with a fix, 2,936 applied fixes on sources from the analyzer tests in `\n` with a `/* */` comment of 401 `\r\n` behind them. This enumerates the class of #3.
- `scripts/test.sh`, focused on the using, documentation, directive, RH720x, RH8305, RH8307, RH8402, and RH5604 tests, those of #2498 included: 546 and 872 passed.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `src/Reihitsu.Formatter/ReihitsuFormatter.cs` (`OrganizeUsingDirectivesInDocumentAsync`), `src/Reihitsu.Analyzer.CodeFixes/Base/UsingDirectiveOrderingCodeFixProviderBase.cs`, against SHARED-FIX-008 | FC-016 | – | same requirement | The RH7201 to RH7207 fixes write the detected line ending into the lines they create and keep the other one in the lines they move, although SHARED-FIX-008 demands the detected one for every line break the fix creates or keeps in the code it changes. Because comments and disabled text now count (FMT-PIPE-007), this reaches files whose code holds only `\n`. Example and members below. | Refuse the class: withhold the seven fixes when the using block holds another line break than the detected one, with the check the other moving fixes use (`LineEndingUtilities.HoldsOtherLineBreak`). Name them in the list of SHARED-FIX-008 and in section 6 of the change doc, and add a test. |

**#3, example.** The code of the file is all `\n`, and the comment has nine or more `\r\n`; `␍` marks a `\r`:

```csharp
namespace N;  using System.Linq;
// v
using System;
using System.Text;

/* v␍
 (more lines ending in ␍)
 */
internal class C
{
}
```

RH7203 and RH7207 are reported, and their fix, run through the real providers, writes:

```csharp
namespace N;␍
// v
using System;
using System.Linq;
using System.Text;
```

On `main` the same fix writes `\n` everywhere. The first line break is the one of FMT-USING-013.

It is high because an explicit requirement fails with a counterexample. The damage is small: the file is rare, no text is lost, RH5604 already reports its `\n` lines before the fix, and formatting the file gives it one line ending. The mechanism is older than this change: on `main`, a file whose code itself is mixed gets the same result (`using System;⏎` / `␍⏎` / `using Alpha;⏎` in a file with more `\r\n` in the code behind the block). The change only adds the files whose code is uniform.

**#3, members.**

- Failing: all seven fixes. The created line break: the one of FMT-USING-013 (behind `;` and `{`), and the blank line between two groups. The foreign line breaks: in a `/* */` comment, and in disabled text.
- Holding: every other fix of the sweep. Fixes that format a construct write one line ending, apart from literals and disabled text, which stay by the requirement; the moving fixes are withheld; fixes that only insert a line break change no other line. A using block whose rewrite creates no line break is only reordered, so it gains no second line ending, but it keeps the foreign one as well. Whole-document formatting holds.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whitespace at the end of a comment's line and of disabled text (`TrimLineEnds`) | every line of the text, `char.IsWhiteSpace` without line terminators | `GetSpanWithoutWhiteSpace`, `string.Trim*`, and `IsNullOrWhiteSpace` in the documentation-comment code | same characters | ok |
| Whitespace at the end of a directive's line (`CleanupPhase.TrimEnd`) | message or comment text, `SyntaxFacts.IsWhitespace` | `CleanWhitespaceBeforeEndOfLine` for whitespace trivia | same characters; identical to `main` (FMT-CLEAN-011) | ok |
| Header match of RH8402 (`StartsWith`) | the file's first lines, as many as the header has, each trimmed | `CopyrightHeaderTemplateResolver.ResolveHeader`, which the fix writes | same helper; checked with a shorter file, an empty file, and a header that ends the file | ok |
| Comment compared by SHARED-FIX-017 (`GetComparedText`) | comment text, `TrimLineEnds` | the cleanup phase | same helper; `¤` behind `*/` is outside the comment, as before | ok |
| Element trimmed before its layout (`LayOutElement`) | the element's span | `BuildReplacement` | agree | ok |
| Line ending of a using fix | detection: the whole document; rewrite: only the created line breaks | `HoldsOtherLineBreak` in the other moving fixes | differ | #3 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whitespace in the text of comments and disabled text | `LineEndingUtilities.TrimLineEnds`; the RH8402 loop with a definition of its own is gone | one owner |
| Content of a documentation element | `DocumentationCommentUtilities.GetContentSpan`; `GetElementContentLines` cuts lines by the same definition | agree |
| `U+FEFF` and `U+001A` by name | byte order mark handling at the start of the text or of a line, RH5204, RH7304, RH8401: all as on `main`, none about the end of a comment's line | ok |
| Whitespace in front of the line break of FMT-USING-013 | `OrganizeScope` for the token in front of the block, `StartLineOfFirstComment` for the header; both remove whitespace trivia only, never comment text | no overlap with FMT-CLEAN-012 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `InvisibleCharacterAtTheEndOfACommentLineStays`, `InvisibleCharacterAtTheEndOfALineOfDisabledTextStays` | the character stays, whitespace behind it goes, the same character behind code or `*/` goes | exact text, LF, CRLF, second pass | `AssertRuleResult` | ok |
| `DocumentationInvisibleCharacterTests` | the character is content beside both tags, a no-break space is not | exact text, LF, CRLF, second pass | `AssertRuleResult` | ok; covers the examples of #1 and #2 |
| `VerifyFixKeepsAnInvisibleCharacterBehindTheStartTagAsContent`, `VerifyWhiteSpaceBehindTheStartTagDoesNotProduceDiagnostics` | RH8307 reports the character and the fix keeps it | span and exact text, LF and CRLF | `VerifyCodeFixWithEndOfLine`, `Verify` | ok |
| `InvisibleCharacterAtTheEndOfAHeaderLineIsReported` | the character counts in the header | no diagnostic | `VerifySpecificationFile` | ok |
| `CanonicalElementLosesTheWhitespaceAtTheEndOfItsLines` | trimmed although not rebuilt; text behind the element stays | exact text | `AssertLaysOut` | ok |

Every new or changed expected value follows from batch 4 (decision 9) or equals the output of `main`; none is undecided. #3 has no test.

## Failure classes dismissed

- Constructed and holding: FC-001, FC-002, FC-003 (both sides of the definition); FC-004, FC-005, FC-019 to FC-021 (comments and disabled text in the generated files); FC-007 to FC-009 (applied fixes); FC-010 to FC-012 (second pass, also mixed files); FC-013 (no new report on formatted output: the element layout is that of `main`, RH8402 and the formatter agree); FC-028 (node-level entry points); FC-030.
- FC-015: see *Policy ownership*. FC-027: nested elements and every comment kind are in the generated files.
- FC-006, FC-014, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no code tokens, names, types, literals, or new rule.
- FC-017, FC-032 to FC-035: see *Assertion adequacy*; the expected values come from the answer and the specs. FC-031: the changed summaries describe the new code.
- FC-037: not claimed to be text only. FC-038, FC-039, FC-041 to FC-043: no unsupported shape. FC-040 is retired. FC-044: no guard models another component. FC-046: one pass per text; RH8402 reads only the header's lines.

## Architecture findings

_None._ #3 is one fix family without the check its siblings have; it does not repeat #1 or #2.

## Hints

_None._

## Follow-up candidates

_None._ The part of #3 that exists on `main` goes with the suggested change.
