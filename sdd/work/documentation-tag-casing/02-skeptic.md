Role: skeptic
Commit: 14d2dcdcc2c4b67f0a6fde42ca2df28dad417c43
Verdict: output question — make the rule, but RH8205-004 needs one more boundary, and the reason for leaving out the HTML tags does not hold

No issue text, prompt, or handover carried an intended fix that was relied on. How facts were established: "parsed" means a throwaway program outside the repository on the SDK's Roslyn (11.0.101) that printed each element with its start and end tag, the parser's CS1570 messages, and the documentation XML of the member; "quick info" means the C# documentation formatter that Roslyn's IDE features use (`CSharpDocumentationCommentFormattingService` from the `dotnet-format` tool of the same SDK), called with the text.

## Premise

Real, and narrower than the issue says.

- **Reachable.** Any documentation comment in a build with documentation parsed; the fix runs from the IDE and `dotnet format`.
- **The harm holds.** Parsed: `<Summary>`, `<PARAM name="x">`, `<SEE cref="A">` reach the documentation XML as written. Quick info: `A <see langword="null"/> z` shows `null`, `A <SEE langword="null"/> z` drops it; `P<para>x</para>` breaks the line, `<PARA>` does not; `<c>` is shown as code, `<C>` is not.
- **"Silently ignored by every documentation rule" is false today.** `scripts/apply-fix.sh --diagnostics-only` reports `<Value>` (RH8202), `<Returns>` on a `void` method (RH8107), `<Placeholder>` (RH8204), `<Remarks>` before `<Summary>` (RH8309), and an empty `<Summary>` (RH8030). Such tags get two diagnostics until the rules follow thoenissen/Reihitsu#1091. That is no conflict: the fixes edit different things and none restores what the other changed.
- **The maintainer's wish for the rule** is known only from agent-written comments (thoenissen/Reihitsu#1310, thoenissen/Reihitsu#912, "round 8 item 22b"), three of which agree. The question batch confirms it implicitly.
- **Rare.** No known tag in another casing, HTML tags included, in a `///` line of `src/` or of `thoenissen/Scruffy` (1062 files). The severity (warning, on by default) matches its neighbours RH8202 to RH8204.

## Mechanism and candidates

_N/A._ (new rule)

## Breaking inputs

### Defect in the draft: the end tag that an unclosed outer element of the same name was meant to have

RH8205-004 reports `Summary` here, and the fix gives the wrong advice the requirement's own *Why* rejects for `List<Item>`:

```csharp
class C
{
    /// <summary>Repository for IList<Summary></summary>
    int A;
}
```

Parsed: `</summary>` closes the inner `<Summary>`, whose name it equals ignoring case, and the outer `<summary>` has no end tag. After the fix, `IList<summary></summary>`, the comment is still malformed (CS1570, "Expected an end tag for element 'summary'") and still dropped, and the type name is damaged. The draft's example `Holds a List<Item></summary>` escapes only because `Item` differs from `summary`.

Mechanism: the parser closes the innermost open element with whatever end tag comes next, so when an element around the judged one has the same name ignoring case and has no end tag of its own (by RH8205-004's own test, ignoring case), it is undecidable which of the two start tags the end tag belongs to.

Matrix — outer start tag / inner start tag / end tag, each lower case (l) or other casing (W), the outer element unclosed:

| Outer / inner / end | Input | Draft |
|---|---|---|
| l / W / l | `<summary>IList<Summary></summary>` | fails: `Summary` reported |
| l / l / W | `<value>Option<value></Value>` | fails: end tag reported |
| l / W / W | `<summary>IList<Summary></Summary>` | fails: `Summary` reported |
| W / l / W | `<Value>Option<value></Value>` | fails: end tag reported |
| W / W / W | `<Value>Option<Value></Value>` | fails: inner `Value` reported |
| W / W / l | `<Value>Option<Value></value>` | fails: inner `Value` reported |
| W / l / l; l / l / l | `<Value>Option<value></value>` | holds: nothing reported |
| unclosed element between the two | `<summary>One <para>IList<Summary></summary>` | fails: `Summary` reported |
| inside a list | `<remarks><list><item>List<Item></item></list></remarks>` | fails: `Item` reported (parsed: `Item`..`item`, `item`..`list`, `list`..`remarks`) |
| **other side:** outer element closed | `<list><item>a<list><Item>b</item></list></item></list>` | holds: `Item` reported and rightly fixed (parsed: outer `item`..`item`) |

Checking only that "an element around it has the same name" would wrongly refuse the last row; the outer element's missing end tag is what decides.

### Failure classes

- FC-001/FC-003: the boundary above, both sides.
- FC-007: the fix can expose another rule (`<Summary>T</Summary>` becomes a one-line `<summary>`, RH8305). Specified in RH8205-008; a non-goal of `shared/code-fixes.md`.
- FC-008/FC-026: several reported elements on one line; a reported element nested in a reported element; the diagnostic on the end tag; two elements with identical text.
- FC-013/FC-014: not reached. Tag names are content the formatter does not judge.
- FC-027 (*Parents of the handled node*): `XmlElement` and `XmlEmptyElement` under a documentation comment, under `XmlElement`, and nested in their own kind; on one line and over several lines.
- FC-030: the fix must not format; a comment indented wrongly and code around it stay as written.
- FC-046 (*Cost on the analyzer path*): the namespace, `<code>`/`<c>`, and same-name conditions each read the elements around an element. Many sibling elements in one comment; deeply nested elements, both for the analyzer and for Fix All.
- *Trivia in a gap*, *Both sides of a removed token*: the fix replaces only the text of a name; what surrounds the name inside the tag must stay (cells below).
- *Documentation-comment ownership*, *Picking the last element*, *Converted type*, *Tokens that touch*, *What stands in front of an anchor*, *A directive in the span an ordering fix moves*: conditions not met.

### Candidate inputs beyond the spec's examples

No existing test pins any of them for RH8205: none found. What tests pin for the metadata is `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests`; `FixAllProviderCreationTests` pins Fix All creation.

| Input | Expected |
|---|---|
| every row of the matrix above | after the answer to question 1 |
| every known tag once, in another casing; `Placeholder`, `Preliminary`, `Threadsafety`, `Sumary` | reported; not reported |
| tag over two lines: `/// <Summary>` / `/// T</Summary` / `/// >` (parsed: one element, well-formed) | reported; only the names change |
| `int E; /// <Summary>` / `/// T</Summary>` / `int A;` (parsed: one element of `A`) | reported, fixed in place |
| `/// <Summary>`, blank line, `/// T</Summary>` (parsed: two comments, no end tag in the first) | not reported |
| a lone `/// </Summary>` (parsed: no element) | not reported |
| `<Summary>a & b</Summary>` (parsed: malformed for another reason, both tags present) | reported and fixed |
| `<x:code xmlns:x="u"><Para>t</Para></x:code>` | `Para` reported |
| `<Code><Para>t</Para></Code>`; `<C/>` followed by `<Para>` | only `Code`; both |
| `<custom xmlns="u"><Para xmlns="">t</Para></custom>` | `Para` reported |
| documentation mode `None`; `Parse`; `Diagnose` | none; reported; reported |
| comment in front of an accessor, a namespace, behind the last member | not reported |
| Fix All over `///` and `/** */`, LF and CRLF | names only |
| the document holds a hiding carrier (SHARED-FIX-012) or a tab RH5601 reports (SHARED-FIX-015) | reported, no fix |
| a syntax error elsewhere in the file | fix still offered: it formats nothing (SHARED-FIX-011) |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change: new rule. RH8107, RH8202, RH8204, RH8309 must stay (thoenissen/Reihitsu#1091 owns their casing) |
| Code fix, Fix All | must change: new provider with Fix All |
| Formatter | not involved; thoenissen/Reihitsu#1355 is independent, in either order |
| `Reihitsu.Core` | no behavior change. `DocumentingCommentUtilities.GetDocumentingCommentsStart` already decides RH8205-007; `DocumentationCommentUtilities.HasOwnEndTag` compares exactly and must stay so for its callers |
| Rule page, package README, resources, `.editorconfig`, `Reihitsu.sln` | must change |
| CLI, Playground | not involved |

## Refuse option

- **Report without a fix.** Saves one provider that replaces one or two names as text and calls no formatter; loses the fix the recorded decision asks for. Not worth it: the fix is comprehensive for every reported element once the matrix above is refused.
- **Report only when both tags are written alike**, leaving `<Summary>T</summary>` to the compiler. Smaller, and it removes the rows of the matrix whose inner and end tag differ, but loses the form in which the whole comment is dropped, and `IList<Summary></Summary>` would still fail. Not recommended.
- **The matrix class is refused by not reporting it.** It is one condition of the analysis, outside *Special cases do not grow the source*.
- **Unsupported shape:** no option; no formatter phase and no precheck is involved, and it would delete no special case.

## Output questions

All are about RH8205 · XML documentation tags must be written in lower case. Before (`main`) is "not reported" in each. The spec author's questions 4 and 5 stand unchanged, with their recommendations.

**1 · New, extends the spec author's question 1 — an unescaped type named like the tag around it** (shape)

Input:
```csharp
class C
{
    /// <summary>Repository for IList<Summary></summary>
    int A;
}
```

After, A (recommended): not reported.

After, B:
```csharp
/// <summary>Repository for IList<{|RH8205:Summary|}></summary>
```
and the fix gives, still malformed XML,
```csharp
/// <summary>Repository for IList<summary></summary>
```

The neighbour on the other side of the boundary, under both options: when the outer tag has its own end tag, the inner one is reported and fixed.
```csharp
/// <list><item>a<list><{|RH8205:Item|}>b</item></list></item></list>
```
```csharp
/// <list><item>a<list><item>b</item></list></item></list>
```

A also leaves this unreported until the missing `</Para>` is written; then both are reported:
```csharp
/// <remarks><Para>One <Para>Two</Para></remarks>
```

Why A: as with `List<Item>`, the author forgot to escape a type; lower case is wrong advice and does not repair the comment.

**2 · Changes the recommendation of the spec author's question 3 — the list of known tags**

After, A, complete list: `c`, `code`, `completionlist`, `description`, `example`, `exception`, `include`, `inheritdoc`, `item`, `list`, `listheader`, `para`, `param`, `paramref`, `permission`, `remarks`, `returns`, `see`, `seealso`, `summary`, `term`, `typeparam`, `typeparamref`, `value`.

After, B (recommended), complete list: the same and `a`, `b`, `br`, `i`, `u`.

| Input | A | B |
|---|---|---|
| `/// <summary>A <SEE cref="C"/></summary>` | `SEE` reported, fix writes `see` | as A |
| `/// <summary>A<BR/>B</summary>` | not reported | `BR` reported, fix writes `br` |
| `/// <summary>A <B>bold</B> word</summary>` | not reported | `B` reported, fix writes `b` in both tags |
| `/// <summary>A Dictionary<A, B></summary>`, `/// <summary>A List<B></summary>` | not reported | not reported |
| `/// <remarks><Placeholder>x</Placeholder></remarks>` | not reported | not reported |

Why B: the casing breaks these tags exactly as it breaks `<See>`. In quick info, `<br/>` breaks the line and `<BR/>` disappears, `<b>`, `<i>`, `<u>` format and `<B>`, `<I>`, `<U>` do not, and `<A href="...">` loses its link. The reason given for A, that HTML does not distinguish casing, does not apply: these comments are not read as HTML. A type argument such as `List<B>` has no end tag, so it is not reported.

**3 · Adds neighbours to the spec author's question 2 — inside `<code>` and `<c>`**

The same options and recommendation (A, not reported); the batch should show these rows too, so the boundary is not read two ways:

| Input | A (recommended) | B |
|---|---|---|
| `/// <remarks><c><See cref="C"/></c></remarks>` | not reported | `See` reported, fix writes `see` |
| `/// <example><Para>x</Para></example>` | `Para` reported | `Para` reported |
| `/// <remarks>Foo<C> then <Para>x</Para></remarks>` (`<C>` never closed) | not reported | `Para` reported |

A note for the answer: RH8204 does report `<placeholder>` inside `<code>` (RH8204-001). That is no precedent against A, because a placeholder is unfinished text wherever it stands, while a sample's `<Item>` is correct as written.

## Internal choices

- **RH8205-004, statement.** With answer 1A, state it by the cause: an element is not judged when an element around it has the same name ignoring case and is itself not closed by an end tag of that name ignoring case. Do not state it as a list of the inputs above.
- **RH8205-001 *Why*, change doc.** With answer 2B, remove the HTML line from *Non-goals* and from *Alternatives considered*; with 2A, replace the reason "HTML itself does not distinguish their casing", which is not why the tag would be harmless.
- **RH8205-006 and SHARED-FIX-003.** SHARED-FIX-003 lets a fix change comment text "that a diagnostic of the fix's own rule reports". With one diagnostic on the start tag, the end tag the fix changes too lies outside the span. Recommended: RH8205-006 says that the diagnostic reports both tags and is only located on one. The consequence of leaving it out is a literal contradiction with the shared requirement.
- **Rule number.** RH8205 is free: no earlier use in the history. Agreed.
- **SHARED-DOC-017 unchanged.** Agreed; RH8205-004 names the deviation.
- **Premise text.** The change doc says "No rule names the mistake today", which is true; it should not take over the issue's "ignored by every documentation rule".

Boundaries checked as causes (question 12): RH8205-004 and the list of RH8205-001 as above; RH8205-003 (namespace), RH8205-005 (`<code>`, `<c>`: the two tags whose content is shown as code), and RH8205-007 (SHARED-COMMENT-001) are stated by cause.

## Issue goals

- "Names equal to a known documentation tag", with the list left to the squad: kept; the list is question 2.
- `<custom>Text</Custom>` not reported, the other instances, fix in start and end tag: kept.
- "(and the declaration counts as undocumented under P8)": stale about today's code; no goal depends on it.
- "Done when": kept in full. No goal is dropped.

## Architecture findings

_None._

## Follow-up candidates

_None._ The other rules' matching of tags ignoring case is thoenissen/Reihitsu#1091.
