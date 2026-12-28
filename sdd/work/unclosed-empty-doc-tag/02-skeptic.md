Role: skeptic
Commit: 65d159e
Verdict: proceed

The change is right, but SHARED-DOC-029 states the wrong boundary: it still offers the fix for inputs that lose text exactly as the issue describes. Amend it before tests are written (*Internal choices*, 1).

`T` stands for the rule's tag: `placeholder` (RH8204), `value` (RH8202), `returns` (RH8107).

## Premise

Real. The path is analyzer, `RegisterCodeFixesCoreAsync` of the three providers, `CanRewriteElement` (directly or through `CanRemoveElement`), then a text edit of the reported span. `CanRewriteElement` accepts every node that is not an `XmlElementSyntax`, and for an `XmlElementSyntax` asks only `HasOwnEndTag`, which reads the end tag's name and not its `>`.

`scripts/apply-fix.sh <rule> <dir>` over 37 fixtures per rule, each compiling (`scripts/compile-fixture.sh`: 37 compiled, 0 with errors). For each rule: 58 arms `fixed`, 6 `no-fix-offered`, 10 `invalid-result`; LF and CRLF equal. The issue's input reproduces for all three rules.

Severity: the loss of text is certain, the shape is rare. No existing test holds a reported tag without its `>` (`rg` over the test classes of the three rules).

## Mechanism and candidates

The fixes take the parser's extent of the element as the author's, and that extent covers text the author wrote behind the tag whenever the parser had to repair one of the element's own tags, by supplying a missing token or by skipping text.

Dispatch types: `XmlEmptyElementSyntax`, and `XmlElementSyntax` with its `XmlElementStartTagSyntax` and `XmlElementEndTagSyntax`.

Token facts, read from the syntax trees of the RH8204 fixtures with a disposable program outside the repository, against the Roslyn assembly of the `Reihitsu.Core.Test` output. "Repaired" means that an own tag holds a missing token or that its `ContainsSkippedText` is true. Both facts were equal in the modes `Parse` and `Diagnose`. `ContainsDiagnostics` was not: it was false in `Parse` and true in `Diagnose` for the same text, so it cannot decide.

## Breaking inputs

Classes: FC-001, FC-003, FC-008, FC-016, FC-034, FC-046.

Members inside a multi-line or one-line `<summary>`. The outputs shown are those of RH8204. RH8202 and RH8107 were run with the same shapes and have the same status in each; they drop the content of the element as well.

**Closing token missing: SHARED-DOC-029 as drafted withholds the fix**

| Input | Today |
|---|---|
| `Reads <T / the file`, next line `and the folder` | `Reads `; text lost |
| `Reads <T / a &amp; b</summary>`; `Reads <T x="1" the file</summary>` | text lost |
| `Reads <T /</summary>`; `<T</summary>`; `<T>text</T</summary>` | only the tag goes |
| `Reads <T>text</T the file`; the same with a second line in a `/** */` comment | text lost |
| `/// <T / the file` and `/// <T` as the last line of the comment; `/** ... <T / the file */` | text lost, or only the tag goes |
| `<T id='1 the file`, next line `it's fine</summary>` | text lost |
| `<T id="1 the file`, with more lines and `<seealso cref="C"/>` behind | rest of the comment lost, `void Run()` joined to the comment; `invalid-result` |
| `<T id="1/> the file <see cref="C"/> and more` (one line, two lines); `<T id="1/> the "big"/> file end`; `<T id="1>the "big" and "small">file</T> end` | as the row above. The author wrote a `>`, but the parser reads it as attribute text |
| `Reads <T cref="List<int>"/> z` (RH8204 only) | `Reads <int>"/> z` |

**Closing token written, text behind the tag lost: SHARED-DOC-029 as drafted still offers the fix**

| Input | Today (RH8204) | Own tags |
|---|---|---|
| `Reads <T>a</T the file`, next line `where a > b` | `Reads a b` | skipped text |
| `Reads <T / the file`, next line `where a > b</T> end` | `Reads  b end` | skipped text |
| `Reads <T / the file -> folder</T> end` | `Reads  folder end` | skipped text |
| `Reads <T / the file`, next line `and the folder/> end` | `Reads  end` | skipped text |
| `Reads <T id="1>the file <T id="2">a</T> end` | `Reads a end` | skipped text |

The tag lacks its `>` in the first four, and the parser closes it at the next `>` or `/>` of the text. This is the issue's defect with a `>` in the text behind the tag, and SHARED-FIX-003 forbids the fix.

**Repaired tags that lose nothing written behind the tag**

| Input | Today | Own tags |
|---|---|---|
| `<T the file/> end` | `Reads  end` | missing token |
| `<T>a</T the file> end` | `Reads a end` | skipped text |
| `<T id=1/> the file` | `Reads  the file` | both |
| `<T cref=""/> z`; `<T cref="foo bar"/> z` (RH8204 only) | the text stays | missing token; skipped text |

`<T>a</T the file> end` has the same tree shape as the first row of the table above it, so no check of the tree separates the two.

**Must keep the fix** (no missing token, no skipped text)

- `<T/> the file`; `/>` on the next line; `</T` with `>` on the next line; attributes over two lines.
- `x="1"`, `name="x"`, `name=""`, `cref="C"`, `cref="List{int}"`, `x='1' y="a > b"`, `</T >`, `x="a &amp; &lt;"`.
- `<T id="a<b"/> the file`: malformed XML, but nothing is repaired and the text stays.

**Fix All and nesting** (FC-008, *Parents of the handled node*)

- `<T>one</T> and <T / the file <T/> end`: today everything between goes; the two closed elements must keep their fix and `the file` must stay.
- `<T>a <T / the file</T> end`: today `Reads a ` for RH8204; the outer element keeps its fix, and the inner text must stay after RH8204 unwraps the outer one. For RH8202 and RH8107, removing the outer element takes the inner one along, as SHARED-DOC-018 allows.
- `<T / the <T>file</T> end`: the inner element keeps its fix, the outer has none.
- `<T>a <c / the file</T> end`: the unclosed tag of another name is content. Today's result `a <c / the file end` loses nothing, so the fix stays offered for RH8204.

No fix today, for other reasons, and it must stay so: `<T / <!-- c --> the file</summary>`, `<T / <![CDATA[x]]> the file</summary>`, `<T>a</Tx the file`.

Existing tests that pin a neighbor: `VerifyCodeFixRemovesEmptyValueElement`, `VerifyCodeFixRemovesEmptyReturnsElement` (written `/>`), `VerifyNoCodeFixForWrappedOrPrefixedTagThatKeepsCharactersApart` (a start tag over two lines, withheld for another reason), `VerifyCodeFixOfOuterElementRemovesInnerOneWithoutFix` (RH8107, nesting). For every other member: none found.

*Cost on the analyzer path*: a check that reads only the element's own tags is linear in the tag. One that walks the element's content would grow with the nesting depth.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Fixes of RH8204, RH8202, RH8107, single and Fix All | Must change: withheld for the class |
| Diagnostics of the three rules (span, message) | Must stay |
| `DocumentationCommentUtilities.HasOwnEndTag` | Must stay. The formatter, RH8309, and the layout fixes use it. `<summary>Text</summary the file` is laid out today without loss by `scripts/format.sh` and by RH8305, and RH8310 does the same for `<para>`; a stricter helper would change that output |
| Fixes of RH8304, RH8305, RH8310, RH8205; the formatter | Must stay: 13 fixtures with unclosed tags, no text lost. RH8307 and RH8308 offered no fix there |
| RH8309 fix | One failing shape, see *Follow-up candidates* |
| Rule pages, resource texts | Not involved |
| Specs | SHARED-DOC-029 and the places that restate its condition |

## Refuse option

Withholding the fix is the requested change. It costs one condition in the existing check `CanRewriteElement`, with no new type. The input class is rare: malformed documentation XML. No helper in `Reihitsu.Core` makes this decision.

Doing nothing is no option, because the fix deletes user text. Declaring the shape unsupported is no option either: the three fixes edit text and never call the formatter, and the formatter needs no special case for a missing `>`, so the declaration would delete nothing.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix where text is lost. For the repaired tags that lose nothing, withholding is for a rare input class, which `squad/maintainer.md`, *What reaches the maintainer*, excludes from output questions.

## Internal choices

1. **The boundary of SHARED-DOC-029.** "The missing token alone decides" is false for the second table above.
   - **a. Recommended:** withhold when one of the element's own tags — the empty-element tag, or the start or end tag — holds a missing token or skipped text. It covers every member of the first two tables and keeps every member of *Must keep the fix*. It also withholds the third table, which the draft leaves offered and which decision 1 in `00-lead.md` already accepts in kind. The sentence that a written closing token never withholds the fix has to go; a line break in front of a written `/>` or `>` still does not withhold it. SHARED-DOC-017, SHARED-DOC-018, RH8107-006, RH8107-007, RH8202-003, RH8202-004, RH8204-003, and the intro of the shared spec restate "closing `>` not written" and need the same wording.
   - **b.** Keep the draft. The five inputs of the second table keep losing text, against SHARED-FIX-003.
   - **c.** Decide by whether text is taken along. The tree does not show it, so it needs parser-like rules over text, which `sdd/policy.md`, *Special cases do not grow the source*, rules out.
2. **An example with a later `>`.** Add the first row of the second table to SHARED-DOC-029, so that a test pins it. Recommended with 1a.
3. **Decision 2 in `00-lead.md` (the `>` of an end tag).** Confirmed: same mechanism, and the text is lost.

## Issue goals

- "RH8204, RH8202, and RH8107 offer no fix for an element whose tag lacks its `>` and would take text with it": keep it, and read it by the cause in 1a. The qualifier "would take text with it" is dropped, because the tree cannot decide it. This only withholds more fixes for a rare class.
- "Well-formed empty elements keep their fix": keep.
- "A regression test per rule": keep; the second table needs one per rule too.

## Architecture findings

_None._

## Follow-up candidates

- **RH8309 can put a declaration into a comment.** Confirmed from `01-spec-author.md`: `/// <returns>R</returns>` followed by `/// <summary x="1 the text` gives `invalid-result`, LF and CRLF, with `int Run()` behind the `///`. It damages user code; no corpus hit known. It has the same mechanism, in a fourth fix that SHARED-DOC-017 already groups with the three. Of nine RH8309 shapes run, only this one fails: with a missing `/>` or `>` and no open quote the text moves with its element and nothing is lost, and an unclosed quote in an element that keeps its position does no harm. The lead can take it in as an adjacent fix or file it. Reusing the condition of 1a there would also withhold fixes that work today, so taking it in needs its own boundary.
