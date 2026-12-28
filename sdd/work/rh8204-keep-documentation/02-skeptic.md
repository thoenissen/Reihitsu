Role: skeptic
Commit: b85534e
Verdict: proceed narrower

## Premise

Real. The RH8204 code fix (`RH8204DoNotUsePlaceholderElementsCodeFixProvider`, single fix and Fix All) reaches it: `ApplyCodeFixAsync` replaces the element's span with its content, and the only guard, `CanRewriteElement`, looks at the end tag alone. `scripts/apply-fix.sh RH8204` on the issue's shapes writes `//// text` and `/***/` under LF and CRLF.

- The damage was observed, not derived. With the fix result between a `<summary>` and a `<remarks>` comment, RH8020 reports the method as undocumented.
- The issue understates the class: in a `/** */` comment the fix also writes a `*/` into the text, and the result does not compile. The spec author's extension is right.
- Not a regression claim. RH8204-003 required the output, and SHARED-FIX-003 (compile error; which declaration a comment documents) already forbids it. The lane fits.

## Mechanism and candidates

The fix deletes a tag that stands between two characters, and the two characters then form a comment delimiter: `/`+`/` behind `//`, `*`+`*` behind `/*`, or `*`+`/`.

Types: `XmlEmptyElementSyntax` and `XmlElementSyntax`, inside `SingleLineDocumentationCommentTrivia` and `MultiLineDocumentationCommentTrivia`. An empty element, and an element without content, joins at one place; every other element at two.

Sweep of 1140 generated fixtures. Position: `///` first line, `///` later line, `/**` opener, `*` line. Character in front: none, space, letter, `*`, `/`. Content: empty element, none, space, `/`, `*`, `a`, `/x`, `*x`, `x/`, `x*`. Behind: none, space, `/`, `*`, `b`, closing `*/`. All inputs compile. The results were judged by the compiler (`scripts/compile-fixture.sh`) and by RH8020 (`scripts/apply-fix.sh --diagnostics-only RH8020`, is the summary lost), not by a character rule:

| | Fixtures | Results damaged | Caught by the draft RH8204-004 | Caught by "both characters are `/` or `*`" |
|---|---|---|---|---|
| all | 1140 | 111 (72 do not compile, 39 lose the summary) | 111, and none too many | 111, and 369 harmless ones refused too |

So the three pairs of the draft are complete and exact, and the simpler check below is safe. The sweep crosses `/` and `*` on purpose; 369 is no frequency in real code.

## Breaking inputs

Classes: FC-001 and FC-003 (each side of each pair), FC-007 and FC-008 (nested and adjacent elements), FC-016 (sibling fixes), FC-017 (LF and CRLF). FC-046 does not reach it: the check is constant per element. Matrices: *Both sides of a removed token* reduces to the character on each side, because a documentation comment holds no other trivia than its exterior; *Parents of the handled node* gives top level, inside another element, inside another `<placeholder>`, and one line or several. No existing test pins any member below ("none found": `rg` in `tests/` for RH8204).

Must be withheld; today's result behind the arrow, the same under LF and CRLF:

| Input | Today |
|---|---|
| the seven withheld elements of RH8204-004 | see 01 |
| `/**<placeholder></placeholder>*/` — no content, so the characters around the whole element meet; a check of only "in front and first content character" and "last content character and behind" misses it | `/***/` |
| `///<placeholder></placeholder` / `/// >/ text` — wrapped end tag | `//// text` |
| `///<placeholder` / `/// a="b">/ text</placeholder>` — wrapped start tag | `//// text` |
| `/**<placeholder` / `     * a="b">* text</placeholder> */` | `/*** text */` |
| `{ ///<placeholder>/ text</placeholder>` — the comment stands behind the type's opening brace, so its `///` does not start the source line | `{ //// text` |
| `/**<placeholder>* text</placeholder>*/ public void Run()` — code on the same line | `/*** text*/ public void Run()` |
| `///<x:PlaceHolder xmlns:x="u">/ text</x:PlaceHolder>` | `//// text` |

Fix All and nesting; the last fix must be withheld, so these stop one element short:

| Input | Today | Expected with Fix All (either check) |
|---|---|---|
| `///<placeholder/><placeholder/>/ text` | `//// text` | `///<placeholder/>/ text` |
| `///<placeholder><placeholder>/ x</placeholder></placeholder>` | `//// x` | `///<placeholder>/ x</placeholder>` |
| `/** a<placeholder>*<placeholder>/ x</placeholder></placeholder> */` | `/** a*/ x */`, `invalid-result` | `/** a*<placeholder>/ x</placeholder> */` |
| `/** a<placeholder>*</placeholder><placeholder>/</placeholder> */` | `/** a*/ */`, `invalid-result` | `/** a*<placeholder>/</placeholder> */` |

The *Expected* column is derived from `DocumentOrderFixAllProvider` (document order, the fix registered anew on each intermediate document), not run, because the guard is not built.

Must stay offered: `/// <placeholder>/ text</placeholder>`, `/** <placeholder></placeholder>*/`, a tab in front (`///`, tab, `<placeholder>/ text</placeholder>`), and `///<placeholder>` / `///x</placeholder>/ text`.

Siblings that hold: the formatter and the fixes of RH8304, RH8305, RH8307, and RH8310 on 13 fixtures with a `/` or `*` next to a tag. None joined such characters, and every formatter result compiles and is stable. RH8107 and RH8202 are guarded by SHARED-DOC-028.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8204 code fix, single and Fix All | must change (registration guard) |
| RH8204 analyzer | must stay |
| `DocumentOrderFixAllProvider` | must stay; it asks the provider again for every element |
| `CanRemoveElement`, RH8107, RH8202, SHARED-DOC-028 | must stay |
| Formatter, CLI, `Reihitsu.Core` | not involved |
| Rule page | must stay; `general-notes.md` covers a withheld fix |
| Tests | must change (new) |

## Refuse option

The request is itself a refusal, so the question is how wide it is. The class is rare: no `<placeholder>` element in a `.cs` file of `src/`.

- **Exact, as drafted.** It needs the comment kind, whether the front characters are the opening `/**`, and whether they are the `///` that starts a line of the comment. These are three positional rules that repeat what the compiler's lexer decides; estimated 30 to 40 lines.
- **Simple (recommended).** Withhold when, at a place where a tag is removed, the character in front and the character behind are each a `/` or a `*`. No comment kind and no line or opener position; estimated 10 to 15 lines. It needs no case for the comment behind a brace or for a wrapped tag. It refuses harmless rare shapes too, such as `///<placeholder>* text</placeholder>`, `/// a*<placeholder>/ b</placeholder>`, and `/** a<placeholder>*</placeholder>*/`. It keeps what the draft wants to keep from a one-sided check, such as `Reads <placeholder>text</placeholder> / writes`.

Why simple: `sdd/policy.md` withholds a fix for a rare class where the exact answer needs "parser-like rules over text or trivia", and SHARED-DOC-028 decided the same question this way ("Telling the harmless removals from these would mean predicting how the compiler reads the text that is left"). The draft's *Alternatives considered* does not weigh this option; it rejects only the check of one side. Against it: `sdd/policy.md` also calls a guard that refuses safe input worth narrowing while that stays a cheap check, and the exact check is proven correct above. Both ship the issue's purpose.

No existing helper makes the decision: `IsFollowedBySlashOrAsterisk` skips spaces and ignores the content and the character in front, and `src/Reihitsu.Core` has none.

Declaring the shape unsupported is no option: no formatter phase has a special case for it, so nothing would be deleted.

## Output questions

_None._ Both widths only withhold a fix for a rare input class (`squad/maintainer.md`).

## Internal choices

1. Simple or exact check, as above. Recommended: simple. The spec author then restates RH8204-004 by its cause (two characters, each a `/` or a `*`, that only a removed tag keeps apart), moves `Stop`, `Load`, and `Open` of its third example to the withheld side, and adapts sections *What* and 4, *Decisions*, and *Alternatives considered* of the change doc.
2. If the exact check stays: "the `///` that starts a line" and "the line then starts with `////`" can be read as the source line, which leaves out `{ ///<placeholder>/ text</placeholder>`. Recommended: say "the `///` of a line of the comment".
3. The first sentence of RH8204-004 ("no longer read the comment ... as one documentation comment") could be read to cover a comment the compiler ignores for malformed XML (CS1570). Recommended: one clause that malformed XML in the result is not meant.
4. A line of a `/** */` comment without a leading `*`, such as `     <placeholder>* b</placeholder>`, becomes `     * b`. With `csc -doc` (SDK 11.0.101) on a comment whose lines all lack the `*`, the XML file still holds `* b`. Recommended: no requirement.

## Issue goals

None to drop. "Tests show that no fix is offered for both inputs" is too narrow: the tests must also cover the `*/` in the text. This changes visible output only by withholding the fix for a rare class.

## Architecture findings

_None._

## Follow-up candidates

- RH8204 · the fix result can be malformed XML (candidate of 01). Confirmed for both of its inputs with `csc -doc`: `<para><placeholder xmlns:x="u"><x:b/></placeholder></para>` and `<para>a <placeholder>]]</placeholder>> b</para>` publish the documentation before the fix; after it CS1570 is reported and the method's whole documentation is ignored. Facts for the filter: no corpus hit; the source text apart from the tags is kept and the code compiles, so it does not damage user code; SHARED-FIX-003 does not forbid it, because a malformed comment still documents its declaration (SHARED-DOC-025). It fails the filter: deferred register.
