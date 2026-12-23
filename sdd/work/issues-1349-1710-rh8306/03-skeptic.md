Role: skeptic
Commit: 28c7559
Verdict: #1349: proceed; #1710: proceed

Neither the prompt nor the handovers carried an intended fix that I relied on. One factual sentence of the draft is wrong and needs a wording repair before the tests (*Internal choices* of thoenissen/Reihitsu#1710). It changes no visible output.

## thoenissen/Reihitsu#1349

### Premise

Real. `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.Initialize` registers `SyntaxKind.PropertyDeclaration` only, so `dotnet build` or an editor that runs the analyzer reaches an indexer and never judges it. `scripts/apply-fix.sh --diagnostics-only RH8306` on the indexer fixture below: no diagnostic, under LF and CRLF. The same fixture with each indexer written as a property: 10 diagnostics per ending.

The spec is not wrong instead: "Indexers are not covered" was a coverage statement without a reason, and answer 1A decides the case. No conflict found:

- No other documentation spec judges the wording of an indexer summary; RH8024 and RH8025 judge its presence and RH8030 its text.
- The rule has no code fix and judges the content of a comment, which no formatter phase judges, so FC-013 and FC-014 do not apply.

The issue's second instance (`Gets the value at the index.` stays valid) contradicts its first one and answer 1A; the change doc already states this.

### Mechanism and candidates

_N/A._ (behavior change)

### Breaking inputs

Classes that reach the change: FC-003, FC-024, FC-027, FC-031. Matrices: *Parents of the handled node* applies (a second node type, `IndexerDeclarationSyntax`, is handled). The others do not: nothing is rewritten, moved, or picked by position, and no walk is added.

No existing RH8306 test contains an indexer, so every indexer input below has "none found" as its pin; the tests for the same text on a property pin the shared text check. The expected value is the result of the same summary on a property, run today, as answer 1A demands. Everything here compiles with `scripts/compile-fixture.sh`.

Parents, from the type declarations and blocks whose body can hold an indexer:

| Parent | Fixture member | Property today = indexer expected |
|---|---|---|
| class | `/// <summary>Value.</summary>` on `public int this[int i] => 0;` | reported |
| nested class | `/// <summary>Gets the entry.</summary>` | reported |
| struct, `readonly` indexer in a `ref struct` | `/// <summary>Sets the value</summary>` on `public readonly int this[int i] { get => 0; }` | reported |
| record, record struct | `/// <summary>Value!</summary>` | reported |
| interface (no body) | `/// <summary>Gets the entry.</summary>` on `int this[string key] { get; }` | reported |
| union | `union U(int, string) { /// <summary>Gets the entry.</summary> public int this[int i] => 0; }` (comment on its own line) | reported |
| extension block | `static class E { extension(string s) { /// <summary>Gets the entry.</summary> public int this[long i] => 0; } }` (comment on its own line) | reported (run with `public int Size => 0;`) |

Union and extension block follow from answer 1A, because the property in the same place is reported today; they are not a new question.

Form and boundary, one input on each side where there are two:

- Type decides the `?` exception: `Is the bit set?` on `bool` and `bool?`: not reported; on `int`: reported; on `ref bool` (`public ref bool this[char i] => ref _b;`): not reported; on `dynamic`: reported.
- `abstract` indexer, `/// <summary>Gets the entry.</summary>`: reported. `virtual bool?` indexer, `Is it set?`: not reported.
- `/** <summary>Value.</summary> */`: reported. A summary over several lines, `Gets the value` / `at the index.`, followed by `<param>` and `<returns>` and an attribute list: reported, the span covers the whole element.
- Several summaries `Value.`, `Entry`, `Gets it`: the first and the third are reported.
- `<remarks><summary>Value.</summary></remarks>`, `<summary/>`, `<summary>   </summary>`: not reported.
- `/// <summary>Value <see cref="B"/>.</summary>` on an explicit interface implementation: reported.
- Documentation mode `None` (SHARED-DOC-008): not reported. `VerifyNoDiagnosticsWhenDocumentationModeIsNone` pins it for a property only; the indexer needs its own if it has a registration of its own.

Title, message, rule page heading, and README row: `AnalyzerPackageMetadataTests` pins them against each other; no new test. Run with the draft's texts: `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and the RH8306 tests, 54 passed.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: indexers. Its documentation comments and parameter names speak of a property only (FC-031) |
| Resources, rule page, package README | Changed by the spec author; the texts agree |
| `sdd/specs/README.md` | Must stay: it lists the type name, not the title |
| Formatter, code fix, Fix All, `Reihitsu.Core` | Not involved: no code fix, and no formatter phase judges the wording of a comment |
| CLI, Playground | Not involved |
| Tests | Must change: no RH8306 test holds an indexer today |

### Refuse option

Leave indexers unreported (option B of question 1). The maintainer rejected it. It would save one registration and a widened node type; no new type or mechanism is needed for the change, so refusing buys nothing. Indexers with a summary are ordinary code, though neither `src/` nor `thoenissen/Scruffy` (6ec38e3) declares one. No shape is worth declaring unsupported: the formatter is not involved.

### Output questions

_None._

### Internal choices

- Widening RH8306-001 to RH8306-004 instead of a second set of requirements: agreed; the reason is the same.

### Issue goals

- "Gets the value at the index." on an indexer "not reported (valid)": drop. It contradicts the issue's own first instance, and answer 1A decides the output. The pull request states the difference. The purpose of the issue is met, so `Closes` fits.
- The other goals (regression tests, rule page, change doc) hold.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1710

### Premise

Real. `OnPropertyDeclaration` has a branch for the `partial` modifier that reports only `summaryElements[0]`, and only on the part `PartialMemberUtilities.GetReportedPart` selects. Run today on a partial property with `Gets the size.` and `Gets the length.`: one diagnostic, on the defining part.

The issue's example is not usable as it stands: its class lacks `partial`, and `scripts/compile-fixture.sh` reports CS0751 for it. With `partial class C` it compiles and shows the reported behavior.

The generalization holds, checked on a partial indexer whose two parts both carry the faulty element: RH8030, RH8202, RH8104, and RH8305 each report both parts today (`--diagnostics-only`, LF and CRLF). So the draft brings RH8306 in line with the other rules that judge a part's documentation comment, not only with RH8201 and RH8203.

No conflict with SHARED-DIAG-012 after the draft: its remaining users (RH2002, RH2004, RH2008, RH7401 to RH7412) judge modifiers, a body, or a region, and no RH8xxx spec refers to it.

### Mechanism and candidates

_N/A._ (behavior change)

### Breaking inputs

Classes: FC-003, FC-017, FC-024, FC-031. Members of the class "a partial member with one summary per part", axes: member, which part reads as a sentence, order of the parts, number of summaries on a part, generated part, type.

| Input | Expected | Existing test |
|---|---|---|
| property, both parts, defining first | both reported | `VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnceOnTheDefiningPart` asserts one: value changes |
| property, both parts, implementing first | both reported | `VerifyPartialPropertyWithImplementingPartFirstIsReportedOnceOnTheDefiningPart` asserts one: value changes |
| property, only the implementing part | that part | `VerifyPartialPropertyWithSentenceSummaryOnTheImplementingPartIsReportedThere`: value stays |
| property, only the defining part | that part | `VerifyPartialPropertyWithSentenceSummaryOnTheDefiningPartIsReportedThere`: value stays |
| property, neither part | nothing | `VerifyPartialPropertyWithNounPhraseSummariesIsNotReported`: value stays |
| property, a generated defining part / implementing part | the other part only | `VerifyPartialPropertyWithGeneratedDefiningPartIsReportedOnTheImplementingPart`, `VerifyPartialPropertyWithGeneratedImplementingPartIsReportedOnTheDefiningPart`: values stay |
| property, two sentence summaries on one part, a noun phrase on the other | both on that part | none found |
| property, the parts in two ordinary files | both reported | none found |
| indexer: both parts; only one part; two summaries on one part; one generated part | as for the property | none found |
| indexer whose parameter names differ between the parts (`this[int i]`, `this[int j]`) | both reported | none found |
| indexer, one part undocumented, `Entry.` on the other | the documented part | none found |
| `partial bool` indexer, `Is it set?` and `Is it on?` | nothing | none found; the exception has to hold on the implementing part as well |
| partial member of a struct, a record, an interface | as in a class | none found (class only) |
| extension block | not a case: a partial property in one is CS0751 | - |

The six existing tests tagged SHARED-DIAG-012 verify a requirement RH8306 no longer uses. Other rules' tests still cover SHARED-DIAG-012.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: the partial branch; its comments cite SHARED-DIAG-012 and "reported once" (FC-031) |
| `PartialMemberUtilities` | Must stay: RH2002, RH2004, RH8203, and the region rules use it |
| Generated code | Must stay: `DiagnosticAnalyzerBase` configures `GeneratedCodeAnalysisFlags.None`, so a generated part gets no diagnostic without the helper |
| Rule page | Must stay for partial members: a corner case |
| Formatter, code fix, `Reihitsu.Core`, CLI, Playground | Not involved |
| Tests | Must change: two values, six tags, the new cells above |

### Refuse option

Keep one diagnostic per member (option B of question 3). The maintainer rejected it. It is also the larger code: the change removes a branch and a call that has to work out whether the other part is generated, and adds nothing. Partial properties with a summary on both parts are rare (no hit in `src/` or `thoenissen/Scruffy`), but the change needs no special case for them.

### Output questions

_None._ Every changed output is decided by answer 3A.

### Internal choices

1. **RH8306-001, a false statement.** The draft says the type of the property or indexer "is the same for both parts". This compiles, and the types differ:

   ```csharp
   partial class C
   {
       /// <summary>Gets one.</summary>
       public partial dynamic P { get; }

       /// <summary>Gets two.</summary>
       public partial object P => 0;
   }
   ```

   What RH8306-002 needs is narrower: whether the type is `bool` or `bool?`. A `bool` defining part with an `int` implementing part is CS9255. Recommendation: say that, or drop the sentence. No output depends on it.
2. **SHARED-DIAG-004, second paragraph.** Its cause is "text that one part writes independently of the other parts", and the documentation comment of a part is named as such text, with RH8201, RH8203, and RH8306 as the rules that judge it. RH8030, RH8202, RH8104, and RH8305 judge it part by part too. Read as an example, the text is right; read as a complete list, it leaves them out. Recommendation: put "such as" in front of the rules, since the sentence is being changed anyway; leaving it is acceptable too. No output depends on it.
3. The part-by-part judgment stays in SHARED-DIAG-004 with a reference in RH8306-001: agreed.

No requirement of the draft states a boundary as an open list otherwise; the verbs of RH8306-003 are the complete list and unchanged.

### Issue goals

All goals hold and follow answer 3A.

### Architecture findings

_None._ The change removes RH8306's use of the helper that predicts the compiler's generated-code decision.

### Follow-up candidates

_None._

## Whole run

- The change doc lists every visible output change of the diff: new indexer diagnostics, title and message, rule page, and partial parts. All three decisions are maintainer answers, so nothing I found keeps it from being accepted.
- Fixtures were in a temporary directory and are deleted.
