Role: skeptic
Commit: e7ee110
Verdict: output question

The draft can be built once two output questions are answered and three passages of SHARED-DOC-010 and RH8030-001 are corrected (*Internal choices* 1 to 3). Nothing else stops the run. The premise holds. The draft follows the seven recorded answers except where *Internal choices* 1 says so.

How it was checked: `scripts/apply-fix.sh --diagnostics-only`, `scripts/compile-fixture.sh`, and a scratch program outside the repository for what the scripts cannot do. The program compiles with an `XmlFileResolver`, so included files load; it prints the documentation the compiler writes, the tooltip text of Roslyn's documentation formatter from SDK 11.0.101 (*tooltip* below), and the diagnostics of the current analyzers. Its fixtures were deleted. No editor was started.

## Premise

Real, reachable, and rare.

- Every changed rule is an analyzer; `dotnet build` and the editor reach each case directly. None of the changed rules has a code fix, and neither the formatter nor the CLI is involved.
- The rules decide on the written form: `DocumentationAnalysisUtilities.HasMeaningfulContent` counts every nested element, CDATA section, comment, and processing instruction as content; `XmlDocumentationExpander.GetDescribedNames` compares the tag name without casing and namespace; RH8030 looks at the first `<summary>` of the first comment only and skips explicit implementations through `NeedsDocumentation`; RH8306 puts a blank in the place of a comment.
- The tooltip of an empty summary followed by one with text is empty (run), which is the reason of answer 4.
- **Severity: low.** A regex sweep over this repository's `src/` (1060 files, 15664 `<summary>`, `<param>`, `<typeparam>`, and `<returns>` elements) and `thoenissen/Scruffy` (1062 files, 8144 elements) found no element that the new definition of text would report, no `<PARAM>` or prefixed `<param>`, no `<include>`, no comment with two summaries, and no `__arglist` parameter. The change gives neither code base a new diagnostic, as far as the regex tells.

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Classes that can reach the change: FC-002, FC-003, FC-015, FC-016, FC-023, FC-024, FC-027, FC-031, FC-044, FC-046. Of the matrices for every change, two apply: *Parents of the handled node* (nesting, one line and several lines) and *Cost on the analyzer path*. No code fix or formatter phase changes, so the others do not.

### Text (SHARED-DOC-010, SHARED-DOC-014)

Dispatch type: `XmlNodeSyntax` with its six kinds — text, element, empty element, CDATA section, comment, processing instruction — and `XmlAttributeSyntax` with its three kinds — text, `name`, `cref`. The change doc and the spec examples cover the kinds. Cells they leave out ("none found" for an existing test, unless stated):

| Content of `<summary>` | Expected under the draft | Tooltip (run) |
|---|---|---|
| `&#xE0001;`, and U+E0001 written directly | reported; it is a format character | not run |
| `&#x1F600;` | not reported | not run |
| U+007F, U+200B, and U+FEFF written directly | reported | not run |
| `<see cref="A"><!-- c --></see>`, `<see cref="A"><c></c></see>` | reported | empty |
| `<typeparamref name="T"> </typeparamref>` | not reported | `T` |
| `<paramref name="&#x200B;"/>`, `<see cref=""/>` | reported | second one empty; first not run |
| `<see cref="Nope"/>` (CS1574) | not reported | `Nope` |
| `<list type="bullet"><item><description></description></item></list>`, `<br/>`, `<img src="a.png"/>`, `<code source="a.cs"/>` | reported | empty |
| `<x:see xmlns:x="urn:x" cref="A"/>`, and `<see cref="A"/>` inside `<para xmlns="urn:x">` | reported (SHARED-DOC-023) | first one shows the name; second not run |
| `<para>` nested over several lines, in a `///` and a `/** */` comment, LF and CRLF | reported without text, not reported with text | - |

`&#xE0001;` and `&#x1F600;` are two UTF-16 units each. `char.GetUnicodeCategory` on one unit gives `Surrogate` for both; the category of the code point is `Format` for the first and `OtherSymbol` for the second (run). The category has to be that of the code point.

Existing tests: `VerifyDiagnosticForSummaryOfUnicodeWhiteSpaceOnly`, `VerifyStarsOfBlockDocumentationComments`, and the "without text" examples of RH8030, RH8031, RH8104, RH8106, and RH8111 pin white space and stars.

### `<include>` inside a judged element

`docs.xml` holds `<doc><words><c>From the file</c></words><inner><include file='docs.xml' path='doc/words/*'/></inner></doc>`; `broken.xml` holds `<doc><words>a & b</words></doc>`.

| Content of `<summary>` | What the compiler writes | Tooltip | Expected |
|---|---|---|---|
| `<include file='docs.xml' path='doc/words/*'></include>` | `<c>From the file</c>` | `From the file` | not reported |
| `<include file='docs.xml' path='doc/inner/*'/>` (an include in the file) | `<c>From the file</c>` | `From the file` | not reported |
| `<include file='missing.xml' path='doc/words/*'/>`, path without a match, `path='doc['`, no `path` | an XML comment, then the `<include>` element unchanged | empty | reported |
| `<include file='broken.xml' path='doc/words/*'/>` | an XML comment only | empty | reported |
| `<include file='missing.xml' path='doc/words/*'>Text</include>` | an XML comment, then the element with `Text` | `Text` | **draft: reported; by answer 3: not reported** (*Internal choices* 1) |
| `<Include file='docs.xml' path='doc/words/*'/>` | `<c>From the file</c>` | `From the file` | reported by SHARED-DOC-024 (*Internal choices* 2) |

The same content in `<param>`, `<returns>`, and `<typeparam>`, also next to malformed XML in the same comment, where the declaration's own expansion holds nothing (run: the compiler writes only an XML comment).

### Included summaries (RH8030-003)

- `<include …></include>` with an end tag: the compiler expands it too (run); the span is the whole element.
- An include whose file content is another `<include>` (run: expanded).
- Two `<include>` elements on one declaration, one of them bringing in the empty summary: only that one is reported. The compiler's output does not say which `<include>` an element came from, so this has to be a test.
- `<SUMMARY></SUMMARY>` in the file: not reported by RH8030 (today RH8001 reports the class, run).
- An `<include>` in a later comment, on a part of a partial type and of a partial method, on an enum member, on a declaration of several fields, on an explicit interface implementation, next to `<inheritdoc/>`, next to malformed XML (not reported), and inside `<remarks>` (not reported).
- **A union with a parameter element.** The compiler's expansion throws a `NullReferenceException` for the union itself (run), and RH8030 judges such a union like any other:

  ```csharp
  /// <summary><include file='docs.xml' path='doc/empty/*'/></summary>
  /// <param name="q">Q</param>
  public union W(int, string);

  /// <include file='empty.xml' path='doc/*'/>
  /// <param name="q">Q</param>
  public union V(int, string);
  ```

  Both are reported by RH8030, without AD0001. `VerifyDiagnosticForUnionWithEmptySummaryWhoseDocumentationHoldsParamElement` pins the written empty summary only.

### Several summaries and explicit implementations (RH8030-001, RH8031-002)

- Three summaries with the empty one first, in the middle, and last; the empty one in the first, second, and third comment. RH8031's later comment is pinned by `VerifyIncludedLaterAndMergedSummariesCount`; the rest: none found.
- An empty summary in front of an ordinary comment that separates it from a later documentation comment: not reported. Pinned by `DocumentingCommentRulesTests.VerifyWrittenElementsAreReadBehindTheSeparator` (`Run`).
- Explicit implementation of a method, property, indexer, event, operator, and conversion operator, in a class and in an interface; one with the empty summary next to malformed XML: not reported (*Internal choices* 3).
- The defining part of a partial constructor: not reported.

### Parameters (SHARED-DOC-012, RH8101)

- `<PARAM>`, `<x:param>`, and `<param xmlns="urn:x">` in an included file, in a later comment, on another part of a partial type with a primary constructor, on another merged extension block, and next to a `<param>` that does count.
- `__arglist` compiles in a method, a constructor, and a primary constructor, and nowhere else tried (delegate, indexer, and extension block: CS1669, run). All three are reported today.
- The boundary: `int @__arglist` is an ordinary parameter with the same `ValueText`. It compiles and is reported today, and has to stay reported (run):

  ```csharp
  /// <summary>Service</summary>
  public class Service
  {
      /// <summary>Runs</summary>
      public static void Verbatim(int @__arglist) { }
  }
  ```

- `PartialMemberOpenDocumentationTests.VerifySpecificationExampleOtherFormsOfNameAndTagAreJudgedAsInOnePart` and `VerifyParameterTagNameInOtherFormCountsForItsOwnPart` assert the old output and change with the decision.

### RH8306

`<summary><!-- c -->Gets value</summary>`, `Gets <!-- c -->value`, and `Gets<!-- c --></summary>` are reported before and after; `Gets<!-- c`, line break, `/// d -->value` is reported today and not after; `Is set?<!-- c -->` on a `bool` is not reported before or after. *Before* was run for all five.

### Cost (FC-046)

The deep end of each axis, compared with the code it replaces: a `<summary>` with a deeply nested element chain without text (the existing walk in `DirectDocumentationSyntaxChecker.GetNestedTags` avoids recursion because the depth is not limited); one declaration with many `<include>` elements; many declarations with one `<include>` each. RH8030 expands nothing today unless a written summary is empty.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8030, RH8031, RH8101, RH8306 analyzers | Must change |
| RH8032, RH8033, RH8104, RH8106, RH8108, RH8111 | Output changes through the shared helpers |
| `DocumentationAnalysisUtilities`, `XmlDocumentationExpander`, `ExtensionDocumentation` | Must change |
| RH8001 to RH8029, RH8034 to RH8036, RH8102, RH8103, RH8105, RH8107, RH8109, RH8110, RH8202, RH8203, RH8205 | Must stay |
| Code fixes, Fix All | Not involved; no changed rule has a fix |
| Formatter, CLI, Playground | Not involved; the change decides content, which the formatter does not judge (SHARED-DIAG-010) |
| `Reihitsu.Core` | Not involved |
| Rule pages | Must stay; the pages of the changed rules do not contradict the draft |
| Tests | Must change; tests for `<include>` use `InMemoryXmlReferenceResolver` through `DocumentationRulesTestsBase` |

## Refuse option

Not to judge `<include>`: every `<include>` counts as text, as today, and an included summary is never reported. It would save RH8030-003, one of the bullets of SHARED-DOC-010, and the only part of the change that has to assign expanded content to a source element. The class is rare (no `<include>` in either corpus repository). The maintainer already answered that both are reported (answers 3 and 4), so this is named for its cost only and not recommended. The code is analysis code, which *Special cases do not grow the source* does not limit.

No unsupported shape is an option: the formatter is not involved.

Other simpler options: _None._

## Output questions

**1 · RH8031 · Extension declarations must have summary text — an empty summary that an `<include>` element brings in**

This replaces the question in `02-spec-author.md`: that one leaves out the merged declarations and `<inheritdoc>`, where the options differ as well.

`empty.xml` holds `<doc><summary></summary></doc>`. Input:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <include file='empty.xml' path='doc/*'/>
    extension(string value) { }

    /// <summary>Integer values</summary>
    /// <include file='empty.xml' path='doc/*'/>
    extension(int value) { }

    /// <inheritdoc cref="Extensions"/>
    /// <include file='empty.xml' path='doc/*'/>
    extension(byte value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(long value) { }

    extension(long value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(char value) { }

    /// <summary>Characters</summary>
    extension(char value) { }
}
```

| Extension declaration | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `string` | RH8031 on `extension` | RH8031 on the `<include>` element | RH8031 on `extension` |
| `int` and `byte` | not reported | RH8031 on the `<include>` element | not reported |
| `long`, merged by the compiler | RH8031 on both `extension` keywords | RH8031 on the `<include>` element only | RH8031 on both `extension` keywords |
| `char`, merged by the compiler | not reported | RH8031 on the `<include>` element | not reported |

Why A: a written `<summary></summary>` in the place of the `<include>` element gives exactly these reports, and RH8030 reports the `<include>` element on a class.

For the lead only: *Before* was run. A changes RH8031-001 (an included summary without text then counts like a written one), RH8031-002, RH8031-003, the extension blocks with an `<include>` in entry 2 of the change doc, and the row `uint` of `VerifyIncludedLaterAndMergedSummariesCount`.

**2 · RH8030 · Element documentation must have summary text — a link that has only an address**

Input:

```csharp
/// <summary><a href="https://example.com"/></summary>
public class A { }

/// <summary><a href="https://example.com"></a></summary>
public class B { }

/// <summary><a href="https://example.com"> </a></summary>
public class C { }

/// <summary><a/></summary>
public class D { }

/// <summary><a href="https://example.com">Manual</a></summary>
public class E { }

/// <summary><see href="https://example.com"/></summary>
public class F { }

/// <summary><img src="a.png"/></summary>
public class G { }
```

Before (`main`): none of the summaries is reported.

| Summary of | After, A (recommended) | After, B |
|---|---|---|
| `A` and `B` | not reported | RH8030 on `<summary>` |
| `C`, `D`, and `G` | RH8030 on `<summary>` | RH8030 on `<summary>` |
| `E` and `F` | not reported | not reported |

The answer holds for the text of `<summary>` (RH8030, RH8031), `<param>` (RH8104), `<returns>` (RH8106), and `<typeparam>` (RH8111); the list is complete.

Why A: the editor shows the address for `A` as it does for `F`, so the reader sees the same text.

For the lead only: the wording of answer 3 ("every other element counts by the text inside it") gives B, its reason (what the editor shows) gives A. The draft's list `<see>`, `<seealso>`, `<paramref>`, `<typeparamref>` is a list of cases of one cause: the editor writes the value of an attribute in the element's place. `<a>` is the one member it leaves out among the elements tried; `<br>`, `<list>`, `<img>`, `<code>`, `<exception>`, `<permission>`, `<value>`, `<tref>`, and `<inheritdoc>` with attributes show nothing. The tooltips of `A`, `C`, `F`, and `G` were run; `B` was not. A adds `<a>` to the bullet of `<see>` and `<seealso>`.

## Internal choices

1. **SHARED-DOC-010 on an `<include>` that brings nothing in: state the cause, and correct one output.** The draft says that an `<include>` "whose file or whose content the compiler does not find … does not count". The cause is that the compiler leaves the element in place or writes only an XML comment. The list leaves out a malformed file, an invalid path, and a missing attribute. It also gives the wrong output for `<summary><include file='missing.xml' path='doc/words/*'>Text</include></summary>`: it is reported, although answer 3 says that every element that does not stand for text counts by the text inside it, and the tooltip shows `Text`. Recommendation: "counts as text when what the compiler writes in its place does; an `<include>` element that the compiler leaves there counts as every other element". The answer gives one output, so nothing visible is open.
2. **`<Include>` in another casing: state it, with a test.** The compiler expands `<Include>` as well, and RH8001 accepts a summary it brings in (run). SHARED-DOC-024 names `<include>` through the names RH8309-001 orders, and compares exactly, so its unchanged text decides: `<summary><Include file='docs.xml' path='doc/words/*'/></summary>` is reported although the tooltip shows the text, and `<Include>` with an empty summary is not reported by RH8030-003; RH8205 lists `include` among the tags whose casing it reports. A rule that reads the compiler's expansion gives the opposite output in both cases, so the decision needs an example. Recommendation: apply it to the written element only, and judge what the compiler writes for the included content as it stands, because an `<Include>` inside the file is no longer visible there (FC-044). List the first case in entry 2 of the change doc, since it is a visible change.
3. **RH8030-001: the reason for malformed documentation is not true for an explicit implementation.** The draft says that an empty summary in malformed documentation is not reported because "the rules that require a summary report the declaration". For an explicit implementation they do not (SHARED-DOC-009; run: RH8030, RH8020, and RH8021 report nothing on `void IDisposable.Dispose()` with `<summary></summary>` and `<remarks>a & b</remarks>`). SHARED-DOC-025 decides the output without a condition: RH8030 stays silent, and the compiler warns with CS1570. Recommendation: keep the output, correct the reason, and add the example.
4. **"A character" in SHARED-DOC-010 means a Unicode code point.** Recommendation: say so, because the category of a single UTF-16 unit gives another output for `&#xE0001;`.
5. The spec author's internal choices are supported by the runs: an attribute of any name counts (`<see foo="bar"/>` shows `bar`), and the difference between `<see cref="A"> </see>` (empty tooltip) and `<typeparamref name="T"> </typeparamref>` (shows `T`) is the editor's.

## Issue goals

- P8b, the value of `name`, and P8c, CDATA: dropped by answers 2 and 3. Visible, decided.
- "Reported only when no summary has text": replaced by answer 4. Visible, decided.
- `<param name="value">` on an indexer with a setter (RH8102): stays reported. SHARED-DOC-021 demands it; I agree with decision 1.
- RH8202: already holds; I agree with decision 2.
- "RH8306 reads rendered text": narrowed by answer 5. Visible, decided.
- "RH8030 on the documentation the compiler produces": met by RH8030-001 and RH8030-003. For malformed documentation it stays silent, as SHARED-DOC-025 demands.

## Architecture findings

**One decision, two owners: whether an element has text.** `DocumentationAnalysisUtilities.IsEmpty` with `HasMeaningfulContent` decides it on the written syntax, and `ExtensionDocumentation.HasContent` on the compiler's XML; the comment of the second says that it decides as the first does. No input was found where they disagree today. The change rewrites the definition in both, and RH8030-003 and an `<include>` inside a written element need the second one outside `ExtensionDocumentation`. If only one is changed, `<include>` of `<summary><para/></summary>` keeps documenting an extension block. Recommendation: one owner for the definition — which characters count and which elements stand for text — that both representations use, built in this run. It is analysis code, so escalation 9 does not apply.

## Follow-up candidates

_None._
