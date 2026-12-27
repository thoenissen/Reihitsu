Role: skeptic
Commit: f64c061
Verdict: output question

The premise holds and the change should be made. The draft needs three new or changed output questions, two changed recommendations, and the spec corrections under *Internal choices* before tests are written. Question 7 of 02-spec-author.md does not have to be asked. My prompt carried no intended fix or hoped-for verdict.

All runs are on `main` code (the branch changes no code). "Not reported" and "reported" come from `scripts/apply-fix.sh --diagnostics-only <rule> <dir>`, LF and CRLF alike, unless a line says "read from the code".

## Premise

Real. Every shape is reached by an analyzer run over hand-written code. The cause is in three helpers:

- `DirectDocumentationSyntaxChecker.GetDocumentationComment` takes the first documentation comment of the leading trivia, also one the compiler drops.
- `GetDirectTags`, `GetDocumentingTags`, and the `XmlDocumentationExpander` lookups compare the local name with `OrdinalIgnoreCase` and never read the prefix or namespace.
- `HasRequiredDocumentation` returns before it reads the compiler's result when the first comment has a summary, and returns "undocumented" for a part without a comment.

The compiler side, from a `dotnet build` with SDK 11.0.101 and `GenerateDocumentationFile`:

- One malformed comment discards the whole entry. This was confirmed for a partial class (`T:F`, first part without a comment, second malformed) and for both merged extension pairs.
- A comment in front of `// Note` is dropped (CS1587), also when the comment below is only `/// ` or `/**  */`; the entry is then empty.

How common the shapes are, from a text scan of `src/` and a shallow clone of `thoenissen/Scruffy` (12,960 `///` blocks, `///` only):

| Shape | Hits |
|---|---|
| Malformed XML | 0 |
| Ordinary comment or directive between two documentation comments | 0 |
| Blank line between two documentation comments | 0 |
| Tag that starts with an upper-case letter | 0 |
| Partial type | common in both |

So partial types are the part of this change that users meet most. I expect malformed XML from an unescaped `&` or `List<T>` to be the next one in other projects; the corpus does not show it.

**Joined comments are a shape other rules already remove.** RH8302 reports the blank line between two documentation comments, and `scripts/format.sh` deletes it. I formatted the input of entry 6 and ran the rules on `main` again: every row that option A of question 2 calls "reported" is then reported today, and RH8201 on `ToString` is gone. Option A therefore gives unformatted code the result formatted code already has. The exception is a `/** */` comment directly next to a `///` comment: it is not joined, and RH8302 does not report it.

## Mechanism and candidates

A documentation rule disagrees with the generated documentation exactly when it reads a comment, a tag name, or a part of a type that the compiler reads differently: which comments belong to the declaration, how they are joined, how a name is compared, whether the XML is well-formed, and which declarations share the entry.

Dispatch, for the consumers of that reading: `SplitElementDocumentationAnalyzerBase` (RH8001 to RH8012, RH8015 to RH8029, and RH8034 to RH8036), RH8013, RH8014, RH8030 to RH8033, RH8101 to RH8111, RH8201 to RH8204, RH8306, RH8309, and the RH8309 fix. RH8305 already compares the case, but not the prefix or namespace. `HasParameterElement` (SHARED-DOC-019) uses the same `GetDirectTags` and must keep ignoring the letter case, so the helper cannot simply become case-sensitive.

## Breaking inputs

Failure classes that reach the change: FC-003, FC-007, FC-015, FC-016, FC-020, FC-024, FC-031, FC-044, FC-046.

**Which comments count** (matrix *Trivia in a gap*; SHARED-DOC-004). Separator between the two comments: none (`/** */` directly followed by `///`), blank line, `//`, `/* */`, `/***/`, `#region`, `#pragma`, `#if` with an active and with an inactive group; on its own line, and `/** a */ /* b */ /** c */` on one line. Separator behind the last comment (nothing dropped). Three comments with the separator behind the first and behind the second. First comment behind code.

- Existing: the RH8001 tests `VerifyNoDiagnosticForDocumentationFollowedBy…` (separator behind the last comment), `VerifyNoDiagnosticForClassWithSummaryInLaterDocumentationComment`, and the `…Separator…` tests of `PartialMemberDocumentationTests` (partial members, RH8101 family).
- None found: a summary in a dropped comment for a declaration in one part, and every written-element rule with a dropped comment.

**Tag names** (SHARED-DOC-023). Upper case, prefix, default namespace on the element, default namespace on an element around it, a start and end tag that differ in case; each for a start-tag element and an empty element, at the top level and nested where the rule reads nested elements, and in an included file.

- The nested cells change output and no entry of the change doc shows them (see *Internal choices* 5).
- Existing: `VerifyNoCodeFixForReturnsElementClosedByEndTagDifferingOnlyInCase` (RH8107), whose expectation changes. The union tests for another letter case (RH8035, RH8036, RH8108) must stay green.

**Malformed XML** (SHARED-DOC-024). All of these discard the entry, confirmed with CS1570: `a & b`, `&nbsp;`, an undeclared prefix, `List<string>`, a duplicate attribute, `--` in an XML comment, an unclosed tag, one element that spans two joined comments, `x < y`, `&#0;`. FC-044: read the compiler's result; a check for a few of these forms misses the next one. Positions: the only comment, first of two, second of two, dropped, on another part, on another merged extension block. A malformed included file is a different case and stays uncovered.

- Existing, with an expectation that changes: the four tests 02-spec-author.md names.

**Partial types** (SHARED-DOC-025; matrix *Picking the last element*). One, two, and three parts; the reported part first, middle, and last; parts in one file and in several; the group written on the first, on a later, and on no part; every kind in RH8001 to RH8010, RH8035, RH8036; nested and top level; a generated part first and last, with and without a comment; `[GeneratedCode]` on one part; a class without a comment whose other part is malformed (question N1).

- Existing, with an expectation that changes: `VerifyUndocumentedPartWithoutAccessibilityOfPublicPartialClassIsReported` (RH8002). To check: `VerifyDiagnosticForMissingTypeParameterDocumentationOnPartialType` (RH8108), `VerifyPartsOfPartialTypeShareTheirDocumentation`.

**Fixes** (FC-007). RH8107 and RH8202 when the reported element is all of the later comment: the blank line between the comments then stands in front of the declaration. RH8302 reports it before and after, so no new rule ID appears; pin the exact text. Two `<returns>` below `// Note` with Fix All; `<returns>` and `<value>` below `// Note`; the `/** */` form.

**RH8204** (answer 2A, "wherever it stands"): in front of a local function, an accessor, a namespace, a parameter, behind an attribute list, and in a body. Local functions are where people do write such comments.

**Cost on the analyzer path** (FC-046). List axes: parts of one partial type, merged extension blocks, documentation comments on one declaration. Every part now needs the reading of all parts, and each presence rule asks separately, so the deep end of the parts axis shows a quadratic path. Existing cost tests cover RH8309 and the element-removal rules only.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH8001 to RH8036, RH8101 to RH8111, RH8201 to RH8203, RH8306, RH8309 | must change |
| RH8204 | must change for answer 2A; names depend on question 6 |
| RH8305 | must change for a prefix or a namespace only |
| RH8205, RH8301 to RH8304, RH8307, RH8308 | must stay |
| Code fixes RH8107, RH8202 | must change (withheld case) |
| Code fixes RH8201, RH8309 | must change through the shared reading: which comment is reported, which names move |
| Code fix RH8204 | must stay: it leaves `/// ` or `/**  */`, which still documents the declaration, so a dropped comment stays dropped |
| Fix All | must change with the withheld case; otherwise must stay |
| Formatter | must stay; it uses neither helper (thoenissen/Reihitsu#1355 owns its tag names) |
| `Reihitsu.Core` | `XmlDocumentationElementOrderingUtilities` changes; `DocumentingCommentUtilities.GetFirstDocumentingIndex` already decides which comments count and is the owner to use, not to copy |
| Rule pages | must change (partial types, RH8031); see question N3 |

## Refuse option

- **Joined comments (questions 2 and 3).** Leave them as today: no code. The class is rare by `sdd/policy.md`, because RH8302 reports every such blank line and the formatter removes it. Cost of the change: the written-element rules loop over the comments of the shared reading, and RH8309 carries its rank over. That is small, it is analyzer code, and it removes an entry of the deferred register. I recommend making the change, with the narrower option for RH8309 (question 3).
- **RH8204 names (question 6).** Leaving them costs nothing. Recommended there.
- **RH8107 and RH8202 below an ignored comment (question 7).** The refusal is the withheld fix; the alternative needs no guard but publishes the old text. Keep the refusal.
- **Declaring a shape unsupported.** Not an option: no formatter phase or fix carries a special case for these shapes, so a declaration would delete nothing.

## Output questions

Three new questions (N1 to N3), then what changes in the seven of 02-spec-author.md.

**N1 · RH8001 · Non-private classes must be documented, and RH8108 · Generic type parameters must be documented — a partial type whose documented part is malformed**

Input:

```csharp
public partial class Cache { }

/// <summary>Loads & saves entries</summary>
public partial class Cache { }

/// <summary>First</summary>
public partial class Map<T> { }

/// <summary>Loads & saves</summary>
/// <typeparam name="T">Element</typeparam>
public partial class Map<T> { }

/// <summary>Complete</summary>
public partial class Disk { }

/// <remarks>a & b</remarks>
public partial class Disk { }
```

| Type | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `Cache` | RH8001 on the first part | RH8001 on the second part | RH8001 on the first part |
| `Map` | RH8108 on `T` of both parts | RH8001 and RH8108 on the second part | RH8001 on the second part, RH8108 on `T` of the first part |
| `Disk` | RH8001 on the second part | RH8001 on the second part | RH8001 on the second part |

- A: when a part is malformed, the report stands on the first malformed part.
- B: always on the first part that would be reported if it stood alone, as in the draft.

The answer holds for RH8001 to RH8010, RH8035, RH8036, and RH8108; the list is complete.

Why A: escaping the `&` corrects the type. With B, the user writes a second summary on the first part, and the report then moves to the malformed one.

For the lead: answer 3A's wording gives B, and its reason ("it stands on a part where something has to change") gives A. The question did not show the case. SHARED-DOC-025's own `Why` ("a part where writing the missing element … corrects it") is false for `Cache` under B. A changes `F` in entry 3: both of its RH8108 reports then stand on the second part. If the lead wants `U` to stay on the first part, that has to be a row of its own.

**N2 · RH8001 · Non-private classes must be documented — documentation that only a source generator wrote**

Input, with the second file written by the `CommunityToolkit.Mvvm` 8.4.0 source generator:

```csharp
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title;
}
```

```csharp
// <auto-generated/>
/// <inheritdoc/>
partial class MainViewModel
{
}
```

| Hand-written part | Before (`main`) | After, A | After, B (recommended) |
|---|---|---|---|
| no comment, as above | reported | not reported | reported |
| `/// <summary>Main window</summary>` | not reported | not reported | not reported |
| `/// <remarks>Slow</remarks>` | not reported (read from the code) | not reported | reported |
| no comment, second part hand-written with a summary (answer 3A) | reported | not reported | not reported |

- A: documentation in a generated part counts, as in the draft.
- B: it does not count; only hand-written parts document the type. An access modifier in a generated part still decides the group.

The answer holds for RH8001 to RH8010, RH8035, RH8036, and RH8108; the list is complete.

Why B: nobody has documented the class, and with A every view model of a project that uses this generator loses its report.

For the lead: I built this input and read the generated file; two generated parts each carry `/// <inheritdoc/>`, and the documentation file holds both for `T:MainViewModel`. The regular-expression and JSON generators write no comment on the type. A follows the issue's principle literally. The draft decides it in SHARED-DOC-025 ("a part in generated code included") without an entry in the change doc and without a question.

**N3 · General notes · a comment that is there but does not count**

A user who wrote `/// <summary>Loads & saves entries</summary>` now gets "Non-private classes must be documented", up to three more reports on a method, and no rule page that says why.

Before (`main`): `documentation/rules/general-notes.md` says nothing about it.

After, A (recommended): a new section in that file:

> ## Documentation comments the compiler ignores
>
> The documentation rules (`RH8###`) read the documentation the compiler writes. A `///` or `/** */` comment does not count as documentation when its XML is not well-formed, for example because of `&` instead of `&amp;` or `List<T>` instead of `List&lt;T&gt;`, or when an ordinary comment or a directive such as `#region` stands between it and a later documentation comment. The declaration is then reported as undocumented.

After, B: no change to the file.

Why A: the message names a missing comment, and the user sees one.

**Question 1 (documentation only above an ordinary comment)** — covered by the reasons of 1A and 2A: such a comment "is an ordinary remark that never reaches the generated documentation". Option B counts it as documentation, so the reason gives one output. The lead can record it as an answered pattern instead of asking. If it is asked, the recommendation stands.

**Question 2 (elements in a later comment)** — ask; recommendation A stands. Add for the maintainer that formatting the input on `main` already gives column A, because the formatter removes the blank line.

**Question 3 (RH8309 across two comments)** — ask, with B recommended instead of A, and with this member added:

```csharp
    /// <remarks>Remarks</remarks>
    /// <summary>
    /// Gets
    /// </summary>

    /// <returns>Value</returns>
    /// <param name="a">A</param>
    int Get(int a) => a;
```

| Diagnostic | Before (`main`) | After, A | After, B (recommended) | After, C |
|---|---|---|---|---|
| RH8309 on `<summary>` of `Get` | reported, with fix | reported, with fix | reported, with fix | reported, with fix |
| RH8309 in the second comment of `Get` | reported on `<param>`, no fix | reported on `<returns>`, no fix | not reported | reported on `<param>`, no fix |

Why B: the comments are one documentation, and the same code gets exactly one report once it is formatted (run on the formatted inputs: one on `Add`, one on `Run`). A says of itself that no report of today disappears; in B, the second report of `Get` does.

**Question 4 (RH8031, what counts as the summary)** — ask, with a third option for the `byte` row. Both options of the draft report both blocks, but answer 3A's reason, "one missing summary is one finding", would give one report. 3A's list does not name RH8031 and is complete, so 3A does not decide it.

| Extension declaration | Before (`main`) | After, A (recommended) | After, C |
|---|---|---|---|
| both `byte` blocks, no summary on either | both reported | both reported | only the first reported |

Why A: RH8032 and RH8033 also report each merged block, and nothing changes from today.

**Question 5 (one merged extension block malformed)** — ask as written.

**Question 6 (RH8204, `<PlaceHolder>` and `<x:placeholder>`)** — ask, with B (reported as today) recommended instead of A. Case matters for `<summary>` because tools look for that name. No tool reads `placeholder`; the rule looks for text that is still to be written, and that is so in any casing. A drops the only report for it, since RH8205 does not know the name, and answer 1A says an element that has to go stays wrong. B needs no code and drops entry 10.

**Question 7 (RH8107, RH8202, fix below an ignored comment)** — not an output question: withholding a fix for a rare class is decided by `sdd/policy.md`, *Code-fix coverage*. The lead takes A and names the class under `Review notes`.

## Internal choices

1. **SHARED-DOC-024 contradicts RH8203-001 and RH8203-004.** SHARED-DOC-024 makes RH8203 judge the elements of a malformed comment as in a well-formed one, which for a later comment means a report on the name. RH8203-001 and RH8203-004 leave that case open. On `main`:

   ```csharp
   /// <summary>S</summary>
   /// <remarks>a & b</remarks>

   /// <inheritdoc/>
   public void A() { }

   /// <remarks>R</remarks>

   /// <inheritdoc/>
   public void B() { }
   ```

   `A` is not reported by RH8203; `B` is, on its name. Recommend that SHARED-DOC-024 excepts RH8203 for a later comment, so nothing changes from today.
2. **SHARED-DOC-027 states a condition wider than its reason.** The reason is that no documentation comment is left. Removing the only element of `/** <returns>Nothing</returns> */` leaves `/** */`, and the documentation build shows that the comment above `// Note` stays dropped then; the same holds when an empty `///` line stays. The first bullet withholds the fix there as well. Recommend stating the cause: the removal deletes every line of every documentation comment of the declaration. The alternative, the wider refusal, is allowed for a rare class but has to say so.
3. **SHARED-DOC-025 is a list that leaves out RH8101.** The cause is "a rule that reports a type because its documentation lacks an element", and RH8101 on a primary constructor is one. SHARED-DOC-011, -012, and -024 send a partial type to SHARED-DOC-025, which does not name RH8101, while RH8101-001 leaves partial types uncovered. On `main`, RH8101 reports `a` here, although its own comment describes it:

   ```csharp
   /// <summary>First</summary>
   /// <param name="a">A</param>
   public partial class B(int a)
   {
   }

   /// <remarks>a & b</remarks>
   public partial class B
   {
   }
   ```

   Answer 3A's list is complete without RH8101. Recommend that SHARED-DOC-025 names it as not covered and that its output stays; the test implementer pins nothing new.
4. **SHARED-DOC-025, `Why`.** Rewrite with the answer to N1, and the clause on generated parts with the answer to N2.
5. **Entry 4 of the change doc misses the nested elements.** `/// <remarks xmlns="urn:x"><returns>N</returns><value>V</value><placeholder>P</placeholder></remarks>` on a `void` method: RH8107, RH8202, and RH8204 report today and stop (RH8204 only with option A of question 6). `/// <remarks xmlns="urn:x"><inheritdoc/></remarks>` on an override: RH8201 is silent today and starts to report. `documentation-tag-casing.md` decides both; they need rows.
6. **Two `Why:` paragraphs lost their thread.** In RH8107-001, "That holds for each such element alike" now follows the sentence about `<Returns>`; in RH8204-001, "Left in committed code, it" now follows the sentence about ordinary remarks. Move the inserted sentences to the end.
7. **Deferred register.** With option A of question 2, the run deletes `squad/deferred/documentation-element-in-second-comment-unreported.md`.
8. **An empty summary in a later comment** stays unreported by RH8030, although RH8031 reports it on an extension block. thoenissen/Reihitsu#1449 owns it; keep the coverage sentence as drafted.

## Issue goals

- **Merged documentation for partial members and the defining part of a partial constructor:** dropped by the lead (decision 1). Correct: `partial-member-part-documentation.md` decides it, and the output does not change.
- **"Every block reported" for merged extension blocks with one malformed comment:** do not adopt; question 5 decides it. Changes visible output.
- **RH8309 "one documentation" across two comments:** meant as one report, which option B of question 3 gives and the draft does not. Changes visible output.
- **RH8309 joined comments fixed in one application:** not possible while RH8309-007 withholds the fix for a later comment. Drop; formatting joins the comments first. No change to visible output.
- **RH8204 is named by no instance of the issue;** its case-sensitivity is the draft's extension (question 6).

## Architecture findings

- **Which comments count has several owners.** `DocumentingCommentUtilities.GetFirstDocumentingIndex` decides it for RH8205, RH8305, RH8309, and the ordinary-comment rules. `DirectDocumentationSyntaxChecker.GetDocumentationComment`, the RH8201 analyzer's own `FirstOrDefault`, and `XmlDocumentationExpander.GetExpandedDocumentationOfDefiningPart`, which rebuilds the trivia for the compiler, decide it again. They disagree for every comment in front of `// Note`: RH8309 skips it, RH8107 reports in it. The run changes all of them anyway, so the change should leave one owner.
- **Tag-name matching** is written separately in `DirectDocumentationSyntaxChecker` (three times), `XmlDocumentationExpander` (three times), RH8201, RH8204, RH8205, RH8305, and `XmlDocumentationElementOrderingUtilities`. SHARED-DOC-023 needs one owner for the exact comparison, next to the case-insensitive one that SHARED-DOC-019 and the sample tags keep.

## Follow-up candidates

- RH8203 on a partial type, both candidates of 02-spec-author.md: confirmed for two parts on `main` (`<summary>` on one part, `<inheritdoc/>` on the other: reported on the name and on the element). Damages no user code. No corpus hit for either: every partial type with `<inheritdoc/>` in `thoenissen/Scruffy` (its migrations) writes its base type on the same part, and `src/` has none.
