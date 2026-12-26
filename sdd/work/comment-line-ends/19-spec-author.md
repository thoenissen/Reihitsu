Role: spec author
Commit: 0773ba3
Verdict: open question

Carries out row 17 of `Decisions taken`. Everything but one member is written; that member has no single output under row 17 (`Output questions`), and only its test waits for the answer. No code or test was touched.

## Changed requirements

- FMT-DOC-009 — Content that starts on the start-tag line and continues is moved off it — changed: one definition of an element's content, with the whitespace of FMT-CLEAN-012, wherever it stands; it states where such a character stays and where it goes
- FMT-DOC-010, FMT-DOC-016 — changed: an end tag with only such a character in front of it on its line does not stand behind content
- FMT-DOC-020 — changed: such a character between two elements is white space
- FMT-DOC-008, FMT-DOC-019 — clarified: a reference to the definition; the character is no indentation, as today
- RH8307-001 — clarified: what is reported stays
- RH8307-004 — changed: the fix uses the definition of FMT-DOC-009
- Change doc — section 9, the case that follows decision 1, `Taken by the author`, `Affected requirements`

## Members of finding 2

`¤` is `U+FEFF` or `U+001A`, alone on its line in front of the end tag.

| Member | Output |
|---|---|
| No content, with or without an empty line, or with `¤` behind the start tag | not rebuilt; `¤` in front of the end tag stays, the one behind the start tag goes |
| One content line beside the start tag, with or without an empty line below it | **open**, see below |
| Content lines below the start tag | not rebuilt; `¤` stays |
| Two or more content lines, the first beside the start tag | expanded; the line of `¤` goes |
| `<summary>` that FMT-DOC-008 rewrites | three or more lines; the line of `¤` goes |
| `¤` behind other text on the line of the end tag | the end tag moves; `¤` goes |

## Examples for the tests

- FMT-DOC-009, the last example, for both characters, nested as well as at the top level
- FMT-DOC-020, the last example, also at the top level of a comment
- RH8307-004, the last example; RH8305 with the `<summary>` of FMT-DOC-009
- FMT-DOC-019, by its text: in `/// ¤<remarks>First line.` / `/// Second line.</remarks>`, the moved lines get no indentation

An existing expectation changes: in `DocumentationInvisibleCharacterTests.CharacterInFrontOfAnEndTagOnALaterLineMovesTheEndTag`, the `<example>` element now stays as written. Its summary, and the one of `CharacterInFrontOfANodeOrTheEndTagIsContent`, call the character content.

## Examples checked

All with `U+FEFF`, `U+001A`, and a space in the character's place.

- FMT-DOC-009, FMT-DOC-020, FMT-DOC-019, RH8307-004: `scripts/compile-fixture.sh`: every input and output compiles.
- FMT-DOC-009, FMT-DOC-020: `scripts/format.sh` turns the input with spaces into the example's output with spaces. Not built yet with the characters: today `<example>`, `<param name="a">`, and `<param name="b">` are rebuilt, and the `<para>` elements stay on one line.
- RH8307-004: the same comparison holds with `scripts/format.sh`. Not built yet: `scripts/apply-fix.sh RH8307` moves both end tags today.
- RH8305 on the `<summary>` of FMT-DOC-009: `scripts/apply-fix.sh RH8305` already gives the example's output.
- FMT-DOC-019: `scripts/format.sh` gives that output today and on `origin/main`.
- Change doc 9: the *Before* outputs come from `scripts/format.sh` and `scripts/apply-fix.sh RH8307` on `origin/main`.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

**1 · Formatter and RH8307 · Content after opening XML tag must be on same line as closing tag — an invisible character alone in front of the end tag of an element that goes onto one line**

`‹FEFF›` stands for one `U+FEFF`; `U+001A` behaves the same.

Input:
```csharp
class C
{
    /// <remarks>One line.
    /// ‹FEFF›</remarks>
    int _a;
}
```

Before (`main`):
```csharp
class C
{
    /// <remarks>
    /// One line.
    /// ‹FEFF›
    /// </remarks>
    int _a;
}
```

After, A (recommended):
```csharp
class C
{
    /// <remarks>One line.</remarks>
    int _a;
}
```

After, B:
```csharp
class C
{
    /// <remarks>One line.‹FEFF›</remarks>
    int _a;
}
```

Why A: with two content lines instead of one, the line of the character goes as well.

For the lead: row 17 decides the layout, one line, but not the character. It stands at the end of no line, in the input or in the result, so "elsewhere it stays as text" and FMT-PIPE-002 give B. Its line holds no content, so FMT-DOC-011, which drops empty content lines, and the comparison with a space give A. The branch gives A today. The specs do not state this case. Both outputs are stable, and RH8307 reports neither. With the answer, FMT-DOC-009 gets one more condition and one example, and change doc 9 one input. The requirements are FMT-DOC-009, FMT-DOC-011, FMT-PIPE-002, and RH8307-004.

## Internal choices

- FMT-DOC-020 is included, although finding 2 does not list it: whether something stands between two elements is the same decision, row 17 says "wherever it stands", and a space there gives one output. It changes today's output, so it is in change doc 9. The alternative, leaving it out, keeps the second definition there.
- FMT-DOC-019 keeps today's output: an indentation is not content, and the character stands in front of the element. The alternative, counting it as one space, would indent the moved lines by a column the reader does not see at the start tag. A comparison with a space in the character's place differs there on purpose.
- The rule page of RH8307 stays: this is a corner case.
- The maintainer's messages copied into my prompt as background were not used; `00-lead.md` holds the answers.

## Follow-up candidates

_None._
