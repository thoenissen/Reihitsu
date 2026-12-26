Role: auditor
Commit: 33132f98e90d409d96b0c3d7699c8bcf4a99481a
Verdict: findings

## Scope

Repair delta: head `33132f9` against `0793fd7` (the state of `12-auditor.md`). `git ls-remote` gives `1ef8528` for `origin/main`, which is merged. The tree was clean, and the diff is what `13` to `17` describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. The repair changes specs, but only for finding #1 and within its surface, so the scope did not grow.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's messages copied into it as background were not used; `00-lead.md` holds the answers.

**Previous findings**

- #1: `closed`. Every member it listed holds, in the formatter and in the RH8307 fix.
- Hint on `ChangeText`: resolved; one owner is left. Hint on the overlong summary: resolved. Hint on `RH5604.md`: unchanged by decision (row 16).

**Executed**, with fixtures outside the repository; `¤` stands for `U+FEFF` or `U+001A`:

- 3,000 generated comments (nested elements, tags that span lines, adjacent elements, XML comments, CDATA) with `¤` at line ends: the output equals the output without it in all 3,000.
- 3,000 with `¤` at any gap: removing the characters that stand at a line's end first changes no output. Of 205 comments without `¤` at a line's end, the 112 without a `¤` alone in front of an end tag are laid out as with a visible character. The other 93 led to #2.
- A second pass over all 12,000 outputs of that corpus changes nothing.
- 600 of the fixtures under LF and CRLF: the RH8307 fix applied 980 times, the RH8305 fix 128 times; all converge, without line-ending drift. Neither rule reports anything in the 600 formatted outputs.
- 40 hand-made shapes of `¤` in front of an end tag, on head and on `main`, and 30 of them through the RH8307 fix.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` (`GetElementContentLines`, `BuildReplacement`) against FMT-DOC-009 and FMT-DOC-011 | FC-001, FC-002, FC-015 | #1 | same requirement | FMT-DOC-009 now says that a `U+FEFF` or `U+001A` with the end tag behind it on its line is content. `NeedsLineAlignmentNormalization` treats it so, because it reads `GetContentSpan`. `GetElementContentLines` does not: it trims the text between the tags, whose end is the end tag and not a line end. The element is rebuilt because of the character and then laid out without it. Example and members below. | Refuse the class instead of adding reasoning: state in FMT-DOC-009 (and in FMT-DOC-011 for the empty line) that such a character, alone on its line in front of an end tag, only makes the end tag move and does not count as a content line. That is the shipped output, so no production code changes. Add a test row for each failing member. |

**#2, example.** The formatter and the RH8307 fix on

```csharp
class C
{
    /// <remarks>One.
    /// ¤</remarks>
    int _a;
}
```

write `/// <remarks>One.</remarks>`. By FMT-DOC-009 the content has two lines, so the element must be expanded; with a visible character in the place of `¤` it is. `main` expanded it and kept the character on a line of its own.

It is high because an explicit requirement fails with a counterexample. The damage is small: no visible text is lost, the output is stable, and it equals the output without the character. Row 14 of `00-lead.md` speaks of whitespace at the end of a line, so it does not name this position.

**#2, members.** `¤` is alone on its line, or stands there with spaces only, in front of an end tag on a later line.

- Failing, for every element except `<summary>`, top-level and nested:
  - One content line beside the start tag (text, a node, or `¤` with text behind it), with or without an empty line below it: collapsed onto one line instead of expanded.
  - No other content, with or without an empty line or a `¤` at the end of the start tag's line (`<remarks>` / `¤</remarks>`): a bare `///` line is written between the tags. FMT-DOC-011 drops empty content lines and keeps one only for a `<summary>`.
- Holding: `<summary>`; one content line below the start tag; two or more content lines; `¤` behind other text on the line of the end tag; `¤` in front of text or a node; an element on one line.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Content starts beside the start tag (`StartsBesideStartTag`) | from the end of the start tag to the end of its line, without the whitespace of FMT-CLEAN-012 | `CleanupPhase` on the same line; `BuildReplacement` and `NeedsLineAlignmentNormalization` ask the same method | agree; the lines of `SourceText` end at the terminators `TrimLineEnds` knows | ok |
| Content ends on the line of the end tag | `GetContentSpan(...).End`, `char.IsWhiteSpace` | `GetElementContentLines`: `TrimLineEnds` on the text in front of the end tag | differ for `U+FEFF` and `U+001A` alone on that line | #2 |
| Content beside the start tag in RH8307 | `GetContentSpan(...).Start`, unchanged | `StartsBesideStartTag` | differ on purpose (RH8307-001); the fix removes the character, so the diagnostic goes | ok |
| Whitespace the fix removes (`LayOutElement`) | the element's span, from the start of its start tag to the end of its end tag | the cleanup phase in a whole document | agree inside the element; whitespace behind the end tag stays (FMT-PIPE-032) | ok |
| Trivia rebuilt from its text (`MoveLineInsideTrivia`) | disabled text and settled comments | `TriviaListUtilities.ChangeText` | same construction as before, annotations kept | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whitespace at the end of a comment's line | `LineEndingUtilities.TrimLineEnds`; new consumers `StartsBesideStartTag` and `LayOutElement` | one owner |
| Content of an element | `DocumentationCommentUtilities.GetContentSpan`; `StartsBesideStartTag`, which corrects it for the start tag; `GetElementContentLines`, which decides it again for the lines | #2 |
| Changed text of a comment or of disabled text | `TriviaListUtilities.ChangeText`; the private copies are gone | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationInvisibleCharacterTests` | a character at a line's end gives the layout without it; elsewhere it is content | exact text, LF, CRLF, second pass | `AssertRuleResult` | ok for #1. `CharacterInFrontOfAnEndTagOnALaterLineMovesTheEndTag` has only content below the start tag, so it misses #2 |
| `ReihitsuFormatterDocumentationElementTests` (3 new) | the entry point lays out the element without whitespace at its line ends and leaves the text behind it | exact text, LF, CRLF, second run | `AssertLaysOut` | ok |
| RH8307 (9 new), RH8305 (3 new) | reports stay, the fix gives the layout without the character | spans, exact text, LF and CRLF, one by one and Fix All | `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine`, `Verify` | ok |

Every new expected value follows from row 14 and FMT-DOC-009 to FMT-DOC-011; none is undecided. #2 has no test, so no expected value contradicts either reading.

## Failure classes dismissed

- Constructed and holding: FC-003 (both sides of the start-tag condition); FC-007, FC-008, FC-009 (980 and 128 applied fixes, Fix All test); FC-010, FC-011, FC-012 (second pass, bounded rounds unchanged); FC-013, FC-014 (no report in formatted output); FC-030 (only the element's span is replaced).
- FC-016, FC-027: nested elements, tags that span lines, and `<code>` are in the generated corpus.
- FC-004, FC-005, FC-019, FC-020, FC-021, FC-022: the repair edits text inside one `///` comment; the one change to disabled text is the merge of row 15, which builds the same trivia.
- FC-006, FC-018, FC-023 to FC-026, FC-029, FC-036, FC-045: no code tokens, names, types, or key/value layout.
- FC-028: the entry point of the fixes and the whole-document output agree for the character, by its tests.
- FC-031: the changed summaries describe the new code. FC-017, FC-032 to FC-035: see *Assertion adequacy*; the expected values come from the specs.
- FC-037: the repair is not claimed to be text only. FC-038, FC-039, FC-041, FC-042, FC-043: no unsupported shape. FC-040 is retired.
- FC-044: the guard reads the text of one line and models nothing. FC-046: one pass over the element and over one line per element.

## Architecture findings

- **What content of a documentation element is**, decided by `DocumentationCommentUtilities.GetContentSpan` (`char.IsWhiteSpace`, shared with the RH8307 analyzer) and again by `DocCommentElementNormalizer.GetElementContentLines` (the whitespace of FMT-CLEAN-012). The repair reconciled the two for the start tag only. #1 is the start-tag side of the disagreement, and #2 is the end-tag side, so #2 repeats the class of #1. The input is the example of #2.

The first audit named the character in front of the end tag as holding; that was true only for the shapes it had built.

## Hints

- In `StartsBesideStartTag`, `contentSpan.Start <= startTagLine.End` decides nothing beyond the second condition: any text that `TrimLineEnds` leaves behind the start tag is content or, without content, an end tag, and both callers handle an element without content first. It only saves the substring.

## Follow-up candidates

_None._
