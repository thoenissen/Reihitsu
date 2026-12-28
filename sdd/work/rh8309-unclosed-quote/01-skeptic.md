Role: skeptic
Commit: 568d27f4592906f55656d4e765458838a40a564a
Verdict: proceed

The defect is real and wider than the issue says: it also hits `/** */` comments and custom elements, and it can drop a declaration or a directive without a compile error. One spec clarification is recommended (*Internal choices* 1). No output question is open.

## Premise

Real. The caller is the RH8309 code fix itself (`RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider`), applied in an IDE, by `dotnet format`, or by Fix All. The analyzer reports a malformed comment by design (RH8309-001, SHARED-DOC-025).

Command: `scripts/apply-fix.sh RH8309 <dir>`. The issue's input gives `invalid-result` under LF and CRLF, with the output the issue quotes. The input compiles (`scripts/compile-fixture.sh`).

What the issue gets wrong or leaves out:

- **"The result does not compile" understates it.** When the declaration stands on one line and nothing refers to it, the result compiles and the declaration is gone. `apply-fix.sh` then prints `fixed`:

  ```csharp
  class C
  {
      /// <remarks>R</remarks>
      /// <summary x="1 the text
      int A;

      int B;
  }
  ```

  ```csharp
  class C
  {
      /// <summary x="1 the text

      /// <remarks>R</remarks>    int A;

      int B;
  }
  ```

  The same holds for `public class D { }` directly in the compilation unit and for an enum member `A,`. **The `fixed` status proves nothing for this defect**; a test has to assert that no fix is offered.
- **What stands behind the comment is swallowed, whatever it is.** With `// ordinary` or `#pragma warning disable CS0168` between the comment and the declaration, the fix writes `/// <returns>R</returns>    // ordinary` and `/// <returns>R</returns>#pragma warning disable CS0168` (both `fixed`): the directive is dropped. With `#if DEBUG` there, the result is `invalid-result`.
- **"Nine inputs, only this one failed" is a sample, not the boundary.** The boundary is under *Mechanism*; the issue's conclusion that withholding for every repaired tag would be too wide holds.

No occurrence in this repository's `src/` (a search for `///` lines that end inside a quoted value found none). `thoenissen/Scruffy` is not in this environment and was not searched. The shape is rare.

## Mechanism and candidates

**Mechanism.** The fix moves an element whose tag holds a text attribute with a written opening quote and no closing quote. The value of such an attribute runs to the end of the comment, the comment's last line break included, so the moved text carries that line break away from the declaration, and at its new place the open quote takes in every element behind it.

Dispatch: `CanReorderElements` switches over `DocumentationCommentTriviaSyntax.Content` (`XmlElementSyntax`, `XmlEmptyElementSyntax`, `XmlTextSyntax`, default). The failing node is always an `XmlEmptyElementSyntax`: the tag never gets its `>`, so the parser supplies `/>`. It passes as "empty". The attribute types are the subtypes of `XmlAttributeSyntax`. From a syntax dump of the inputs:

| Attribute | Opening quote | Closing quote | Element ends | Moved |
|---|---|---|---|---|
| `XmlTextAttributeSyntax`, `x="1 the text` | written | missing | at the end of the comment, line break included | **fails** |
| `XmlTextAttributeSyntax`, `x=1 the text`, `x=`, `x=1" the text`, `/// <summary the text` | missing | missing | in front of the line break | works |
| `XmlNameAttributeSyntax`, `<param name="a the text` | written | missing | in front of the line break | works |
| `XmlCrefAttributeSyntax`, `<exception cref="C the text` | written | missing | in front of the line break | works |

So a missing closing quote alone does not decide it, and neither does a repaired tag. `name` is a name attribute only on `<param>`, `<typeparam>`, and the like: `<summary name="a text` is a text attribute and fails.

Such an element is always the last top-level node of its comment, because its value takes everything behind it. It moves exactly when the last block (`GetBlocks`) moves.

An `XmlElementSyntax` cannot fail this way: an open quote in a tag leaves the element without an end tag of its own, or makes it an empty element. An unclosed quote in a nested tag (`<summary>S <c x="1 text</c></summary>`) leaves the outer element without its end tag, so SHARED-DOC-017 already withholds the fix. A quote in an end tag (`</summary x="1`) ends in front of the line break and works.

Checked with 840 generated fixtures: 28 tag shapes x 5 neighbour elements x 6 placements (`///` moved up, `///` moved down, `///` kept in place, three `/** */` forms), LF and CRLF. For the LF results, the top-level elements before and after were compared with a syntax dump. All 220 fixtures with a moved text attribute with an open quote fail; of the other fixtures the fix changed, none does. No generated fixture falls between the two groups.

## Breaking inputs

Failure classes that reach the change: FC-001 (the guard's "empty element" covers less than the move relies on), FC-002 and FC-003 (the qualifiers "text attribute", "opening quote written", "moves" are each a side to test), FC-004 and FC-020 (declaration, comment, and directive behind the comment), FC-008 (Fix All), FC-016 (siblings), FC-017 and FC-033 (`fixed` hides the loss). Matrices of *Matrices for every change*: *Trivia in a gap* for the gap behind the comment and *Picking the last element* apply, because the last block decides. No token is removed, no declaration moves, no node is built. *Cost on the analyzer path*: a check of the last element's attributes is linear; `RH8309...CodeFixCostTests` already covers a long element list.

No existing test covers an open quote in RH8309; "none found" holds for every row below unless a test is named. The member behind each comment is `int M(int a, int b)` with a block body unless given.

**Fails today: RH8309 is reported, and no fix may be offered.** All under LF and CRLF.

| # | Input (comment lines) | Today |
|---|---|---|
| 1 | `/// <returns>R</returns>` / `/// <summary x="1 the text` (the issue) | declaration behind `///` |
| 2 | the same with `x='1 the text` | same |
| 3 | `/// <remarks>R</remarks>` / `/// <include file="a.xml path='x'/>` | same |
| 4 | `/// <returns>R</returns>` / `/// <summary x="1>S</summary>`; also `<summary x="1/>`, `<summary x="`, `<summary x="1 <b` | same |
| 5 | `/// <returns>R</returns>` / `/// <param name="a" x="1 the text` (a complete attribute first) | same |
| 6 | `/// <remarks>Q</remarks>` / `/// <returns x="1>R</returns>` / `/// <param name="a">P</param>` (the first quote is closed by a later one, the last stays open) | same |
| 7 | `/// <returns>R</returns>` / `/// <summary x="1 the text` / `/// goes on` / `/// <remarks>Z</remarks>`; also with a last line `///` | same |
| 8 | `/// <returns>R</returns>` / `/// <summary>S</summary>` / `/// <custom x="1 the text`; the custom element moves with `<summary>` (RH8309-009), and the diagnostic is on the well-formed `<summary>` | same |
| 9 | input 1 in front of `int A;`, of `public class D { }` in the compilation unit, of an enum member | compiles, declaration lost |
| 10 | input 1, then `// ordinary`, `#pragma warning disable CS0168`, or `#if DEBUG` in front of the declaration | comment or directive swallowed |
| 11 | input 1, a blank line, `/// <remarks>R</remarks>` | nothing lost, but `<returns>` lands in the later comment, which RH8309-007 leaves as it is |
| 12 | `/** <returns>R</returns> <summary x="1 the text */` | `/** <summary x="1 the text  <returns>R</returns>*/` |
| 13 | `/**` / ` * <returns>R</returns>` / ` * <summary x="1 the text` / ` */`; also without the `*` | the text below |

Inputs 12 and 13 compile afterwards, but the fix does not sort: `<returns>` becomes part of the value of `x`, and the comment holds one element instead of two. Input 13 becomes:

```csharp
    /**
     * <summary x="1 the text

     * <returns>R</returns>     */
```

Input 8 needs a test of its own: a check of the reported element, or of elements in the order only, misses it.

**Works today and must stay offered** (the other sides of the boundary):

| # | Input | Result today |
|---|---|---|
| 14 | `/// <returns>R</returns>` / `/// <summary>S</summary>` / `/// <remarks x="1 the text` | the first two are swapped, the last line stays |
| 15 | the same with `/// <remarks>Z</remarks>` / `/// <custom x="1 the text` as the last two lines | the first two are swapped |
| 16 | `/// <returns>R</returns>` / `/// <param name="a">A</param>` / `/// <returns x="1 the text` (equal rank) | the first two are swapped |
| 17 | `/// <returns>R</returns>` / `/// <summary / the file` | swapped |
| 18 | `/// <remarks>X</remarks>` / `/// <returns>R</returns` | swapped |
| 19 | `/// <returns>R</returns>` / `/// <param name="a the text`; `/// <remarks>R</remarks>` / `/// <exception cref="C the text` | swapped |
| 20 | `/// <returns>R</returns>` / `/// <summary x=1 the text` | swapped |
| 21 | `/// <returns>R</returns>` / `/// <summary x="a<b>c">S</summary>` (closed quote) | swapped |

"Swapped" means: the two lines change places, and everything else stays.

Fix All: a document with a sortable comment, input 1, and another sortable comment. The outer two have to be sorted and input 1 left reported. Today input 1's declaration is swallowed, and the third comment is then left unsorted. Existing pattern: `VerifyFixAllLeavesCommentsWithWithheldFixUnchanged`.

Already pinned, no new test: an element without an end tag of its own (`VerifySpecificationExampleWithholdsFixForElementsWithoutEndTag`), the same in `/** */` (`VerifyNoCodeFixForDelimitedCommentWithAnElementWithoutAnEndTagOfItsOwn`), text beside the elements (`VerifyNoCodeFixForTextAfterTheLastElement`).

Siblings (FC-016), run on open quotes: RH8304 and RH8205 write correct results, RH8308 reports nothing, and the formatter keeps the comment and is stable on a second pass. RH8107, RH8202, and RH8204 are covered by SHARED-DOC-029. RH8305, RH8307, and RH8310 lay out only an element with an end tag of its own (`TryGetElementToLayOut`, read, not run).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH8309 | Must stay: still reports every input above, same location |
| Code fix RH8309 | Must change: withheld for inputs 1 to 13, offered for 14 to 21 |
| Fix All | Must stay `BatchFixer`; follows from the withheld fix |
| Formatter | Not involved: the fix does not call it, and the formatter handles the shape |
| `Reihitsu.Core` | Must stay: `HasOwnEndTag` answers another question and has other consumers |
| `DocumentationCommentCodeFixUtilities` | Must stay in behavior: SHARED-DOC-029 needs the wider `IsRepairedTag` |
| Spec `RH8309.md` | Clarification (*Internal choices* 1) |
| Rule page RH8309, resources | Not involved: `general-notes.md` covers a diagnostic without a fix |
| Tests | Must change: the RH8309 analyzer test class |

## Refuse option

The requested change is already the refusal: withhold the fix for a rare class. There is nothing cheaper than one syntactic check of the last top-level element, read from tokens the tree already holds; no new type or mechanism.

- **Wider: withhold for every repaired tag** (reuse `IsRepairedTag`, as SHARED-DOC-029 does). About the same cost, but it takes away the fixes for inputs 17 to 20, which work, and contradicts the issue's "Done when". Not recommended.
- **Declare the shape unsupported** (a documentation comment with an attribute value whose quote is not closed, from the opening quote to the end of the comment). Not an option: no source reads the quote tokens to guard a rewrite (`rg "EndQuoteToken|StartQuoteToken" src` finds only `DocumentationText`, which reads values), so it deletes no special case, and this fix formats no node, so SHARED-FIX-010 would not withhold it.

No helper in `src/Reihitsu.Core` makes this decision.

## Output questions

_None._ Withholding a fix for a rare input class puts nothing in question (`squad/maintainer.md`), and inputs 14 to 21 keep today's output, which RH8309-004 demands.

## Internal choices

1. **Does the spec need a clarification? Recommended: yes, in `RH8309.md`; no change doc.**
   - `///` comments (inputs 1 to 11): the unchanged text forbids the result. SHARED-FIX-003 covers the compile error and the dropped directive or comment; RH8309-004 requires the declaration's code to stay; RH8309-007 covers input 11.
   - `/** */` comments (inputs 12 and 13): SHARED-FIX-003 does not clearly reach them, since nothing fails to compile and only elements move. RH8309-004 is broken, because `<returns>` stops being an element, but it says the comment is covered and MUST be sorted. No order other than the written one keeps both elements, so the requirement cannot be met as written.
   - RH8309-004 today demands the fix for all 13 inputs (each element counts as "empty") and names its refusals one by one (SHARED-DOC-017, RH8309-005 to -007). `sdd/policy.md`, *Code-fix coverage*, asks for such a gap to be recorded in the rule's spec.
   - Form: a requirement of its own next to RH8309-005 to -007, with a pointer from RH8309-004. State it by its cause: the fix would move an element, or a custom element with its block, with a text attribute value whose opening quote is written and not closed, in either comment form. A sentence about "an unclosed quote" alone would wrongly include `<param name="a the text` and `cref="C the text`.
   - Without it, the fix can still be built for `///`, but the `/** */` refusal has no requirement to tag.
2. **Withhold only when the element moves, or for any comment that holds one?** Recommended: only when it moves. RH8309-004 demands the fix for inputs 14 to 16, they work, and the issue wants them kept; the check stays cheap, because only the last block matters. SHARED-DOC-017 withholds "whether or not the fix would move it", but for elements without an end tag, which it calls incomplete documentation; withholding here too would be simpler by a comparison and take away a working fix.

## Issue goals

- Keep "not offered for the input above" and extend it to the class (inputs 1 to 13). The extension only withholds a fix for a rare class.
- Keep "the fixes that work today stay offered". It serves the purpose and matches RH8309-004.
- "A regression test covers it": one test is too few; inputs 6, 8, 9, 12, 13, and 14 to 20 each guard another side.
- The principle quoted is right for `///`; for `/** */`, RH8309-004 decides.

## Architecture findings

_None._ `IsRepairedTag` and the check needed here decide different things; neither is a copy of the other.

## Follow-up candidates

_None._
