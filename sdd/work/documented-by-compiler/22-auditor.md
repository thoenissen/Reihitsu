Role: auditor
Commit: 9a0bdef801236ba30e6e1d1c670476ef48a8307d
Verdict: findings

## Scope

Full audit of thoenissen/Reihitsu#1091. Head 9a0bdef801236ba30e6e1d1c670476ef48a8307d, base origin/main 2803b10eb20e07e00ac6dc2ada0b1294a8b9a199, which is merged into the branch. Both SHAs match the prompt, and the tree was clean. The prompt carried no intended fix or hoped-for verdict; it named the open cost gap (finding 3).

Comparisons with `main` used a build of 2803b10 outside the repository. The full suite was not run, as the role says, and no repository test was run: the behavior was checked with fixtures.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs`, `CanRemoveElement`; SHARED-DOC-028 (RH8107 and RH8202) | FC-007, FC-001, FC-044 | – | same requirement | See *Finding 1*. The guard judges the removal of all reported elements together, but one application removes one element. The fix is offered, takes the summary out of the documentation, raises RH8021 or RH8023, and never converges | Finding 2's refusal closes it |
| 2 | medium | Same file, `CanRemoveElement` and `GetTextWithoutElements` (about 120 lines); SHARED-DOC-028 | FC-044, check 11 | – | new mechanism | See *Finding 2*. The code reconstructs the text a removal leaves, for a rare input class | Refuse this class by a cheap check on the cause |
| 3 | medium | `src/Reihitsu.Analyzer/Core/PartialTypeDocumentation.cs`, `Modifiers`; `DocumentationAnalysisUtilities.IsPurePrivateDeclaration` | FC-046 | – | PR-introduced | See *Finding 3*. Every part scans the modifiers of all parts, so the cost of a partial type grows with the square of its parts | Compute the group once in `Create`, next to the documentation, and keep it instead of the modifier list |
| 4 | low | `sdd/specs/shared/element-documentation.md`, SHARED-DOC-026 and SHARED-DOC-019 | FC-031 (text of the spec) | – | PR-introduced | See *Finding 4*. The two requirements state opposite results for a union whose generated part holds a parameter element. Text only: the output equals `main` and is what SHARED-DOC-019 says | One clause in SHARED-DOC-026: a union that SHARED-DOC-019 leaves unjudged is not covered |

### Finding 1

Input, compiles:

```csharp
class C
{
    /// <summary>Runs</summary>
    /**<returns>Nothing</returns>*/
    /// <returns>Again</returns>
    void Run()
    {
    }
}
```

RH8107 reports both elements and offers a fix for both. The first fix gives

```csharp
    /// <summary>Runs</summary>
    /***/
    /// <returns>Again</returns>
```

`/***/` is an ordinary comment, so the summary documents nothing any more. RH8021 is reported on `Run`, and RH8107 on the remaining element without a fix. `scripts/apply-fix.sh RH8107` ends with `no-fix-offered`, under LF and CRLF. `main` reports neither element, because both stand in a later comment, so the PR introduces the input class.

The class: a reported element that is all of a `/** */` comment without white space behind `/**`, next to another reported element.

| Member | Result |
|---|---|
| RH8107, `///` summary, `/**<returns>*/`, `/// <returns>` | fails |
| RH8202, the same with `<value>` | fails: RH8023, and the second fix is withheld |
| A blank line between the comments, and `/**<returns>*/` as the last comment | fails |
| An ignored comment in front (`// note`) | fails |
| `/// <returns>`, `/**<returns>*/`, `/// <summary>`, fix of the second element first | fails: the first `<returns>` becomes an ignored comment and stays in the source without a report |
| The same, fix of the first element first | holds |
| `///` comments only, several reported elements | holds |
| Fix All on the first input | not run; by reading it removes both elements and keeps the summary |

SHARED-DOC-028 itself says "all of them together", so the spec needs the correction as well.

### Finding 2

The input class is several documentation comments in front of one declaration, one of them ignored or delimited, together with a reported `<returns>` or `<value>`. It is rare: 03-skeptic.md found none in its corpus, and RH8302 reports the blank line between comments. For it, `GetTextWithoutElements` restates what `GetElementRemovalSpan` removes, and `CanRemoveElement` predicts which trivia the compiler reads afterwards. `sdd/policy.md`, *Special cases do not grow the source*, withholds the fix in such a case; finding 1 is the input the model misses.

Suggested refusal, on the cause: withhold the fix when the leading trivia holds more than one documentation comment and

- one of them does not document the declaration (`GetDocumentingComments` does not return it), or
- one of them is a `/** */` comment.

Everything else, `///` comments that only white space separates, is safe, because a removal there leaves neither an ordinary comment nor a separator. So the accepted sentence of entry 6 of the change doc keeps holding for `///` comments. For a declaration with a `/** */` comment among several, the sentence needs this limit.

It withholds fixes that the third example of SHARED-DOC-028, `VerifyCodeFixWhenADocumentationCommentIsLeft`, and `VerifyCodeFixWhenTheDocumentingCommentsStayTheSame` expect today. Those change with it, also in the RH8202 twins, and so does the change doc's paragraph that keeps the fix of `/** <returns>Nothing</returns> */` offered below an ignored comment. Decision 7 of 00-lead.md already withholds the fix for this class.

The simpler check, withholding whenever a second documentation comment exists, would also drop the fix of entry 6 and is not needed.

### Finding 3

This is the gap the test implementer left. The walk over the parts and the documentation are computed once per type and are linear by reading. What is not cached is the verdict on the group: `MatchesAccessibilityGroup` runs `IsPurePrivateDeclaration` for each part over `Modifiers`, the list of all parts, with up to six scans.

RH8002 on one `public partial class` in one file, cold and warm run in ms; the last pair of a repeated measurement agrees within 5 %:

| Parts | Head | `main` |
|---|---|---|
| 1,000 | 320 / 299 | 106 / 126 |
| 2,000 | 551 / 412 | 399 / 298 |
| 4,000 | 1,039 / 1,207 | 570 / 484 |
| 8,000 | 5,255 / 5,121 | 1,936 / 1,878 |

One scan of the joined list for each part takes 47, 197, and 1,184 ms for 2,000, 4,000, and 8,000 parts. The effect shows only with thousands of parts. The remaining growth, also on `main`, is `SemanticModel.GetDeclaredSymbol` and `DeclaringSyntaxReferences` of Roslyn (767 and 600 ms at 8,000), so a linear-cost test of this path would fail for a reason that is not ours; I do not ask for one. Other rules on the same input are faster than on `main`, for example RH8001 with 9,209 ms against 18,672 ms.

Members of the class that hold: malformed parts, merged extension blocks with and without a malformed one, and unrelated extension blocks. Up to 2,000 blocks and 4,000 malformed parts, head and `main` grow alike.

### Finding 4

```csharp
public partial union Shape(A, string);

/// <param name="value">Value</param>
[GeneratedCode("Generator", "1.0")]
public partial union Shape { }
```

RH8035 reports nothing, and it reports the same union when the generated part has `<remarks>` instead. SHARED-DOC-026: no element of a generated part's comments MUST change "whether or where the type is reported". SHARED-DOC-019: nothing is reported when the documentation of any one part holds a parameter element.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fix of RH8107/RH8202 offered (`CanRemoveElement`) | all reported elements of the documenting comments | `GetElementRemovalSpan`, one element | no | findings 1 and 2 |
| Which comments document a declaration (`GetDocumentingComments`) | leading trivia behind the last ordinary comment or directive | `GetFirstDocumentingIndex`, the formatter's documentation phase | yes, one owner | holds |
| Documentation is malformed | the joined comments of the declaration, or each hand-written part | the compiler's own expansion | yes, read from the compiler | holds |
| Part is generated (`GetGeneratedPartPredicate`) | generated tree, or the attribute on the part itself | `PartialMemberUtilities.IsGeneratedCode`, analyzer host | agree; a part nested in a `[GeneratedCode]` type is hand-written by the spec's "itself", but its report is suppressed by the host | holds |
| Which part carries the report | first malformed, else first hand-written (summary) or first documented (RH8108) | SHARED-DOC-026 | yes | holds |
| Group of a type (`MatchesAccessibilityGroup`) | modifiers of all parts | SHARED-DOC-002 | yes | holds; cost in finding 3 |
| RH8030 stays silent (`IsDocumentationDiscarded`) | the whole declaration, or its own comments for an unjudged union | `IsUnjudgedUnion` | yes; every declaration kind equals `main` for well-formed XML | holds |
| Merged extension blocks (`ExtensionDocumentation`) | blocks with one documentation ID in one static class, across files | the compiler's merge | yes | holds |
| Fix of RH8201 | the reported comment only | RH8201-004 | converged on two joined comments and below an ignored one | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comments count | `Reihitsu.Core/DocumentingCommentUtilities` | one owner; the RH8309 fix looks at all comments on purpose (RH8309-007) |
| Exact tag name | `XmlDocumentationElementOrderingUtilities.GetDocumentationTagName`, over `DocumentationCommentUtilities` for name and namespace | one owner; the remaining comparisons without case are the ones the specs keep (SHARED-DOC-019, `<code>`/`<example>`, RH8204, RH8205, parameter descriptions) |
| Malformed XML | the compiler, through `XmlDocumentationExpander` | one owner |
| Generated code | `PartialMemberUtilities.IsGeneratedCode`; the attribute on one part in `PartialTypeDocumentation` | the second adds a question the first does not answer |
| Text an element's removal leaves | `GetElementRemovalSpan` and `GetTextWithoutElements` | two statements, finding 2 |

## Assertion adequacy

The rule tests go through `VerifyRule`, which runs each rule under LF and CRLF and asserts every location exactly. I read the partial-type, malformed-XML, extension, partial-member, RH8107, RH8309, and helper tests in full or in their diff, and the others by name, requirement, and sample.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments` (RH8107, RH8202) | no fix leaves a separating `/***/` | a fix is offered | `VerifyNoCodeFixIsOffered` | too narrow: only one reported element. Add the inputs of finding 1 |
| `VerifyCodeFixWhenADocumentationCommentIsLeft`, `VerifyCodeFixWhenTheDocumentingCommentsStayTheSame` | exact text after the fix | another text or a withheld fix | `Verify` | adequate today; change with finding 2 |
| `PartialTypeDocumentationTests` (30) | one report, on the part to correct, for each kind, position, origin of the part, and file | a missing, second, or displaced report | `VerifyRule` | adequate; no case for finding 4 |
| `MalformedDocumentationTests` | each malformed form discards, each well-formed neighbor keeps | verdict flips for one form | `VerifyRule` | adequate |
| `RequiredSummaryOfEveryDeclarationKindTests` | every rule that requires a summary, documented and not | a silent or extra rule | `VerifyRule` | adequate |
| `ExtensionDeclarationDocumentationTests` | merged blocks share documentation, only the malformed one is reported | a report on another block | `VerifyRule` | adequate |
| `DocumentingCommentRulesTests`, `LaterDocumentationCommentTests`, `DocumentationTagNameTests` | which comment and which name counts, per rule | verdict of one rule differs | `VerifyRule` | adequate |
| `ReturnsElementsOfManyCommentsAreAnalyzedInLinearTime`, RH8309 cost test | linear in the number of comments | ratio above the bound | `AssertNodeAnalysisGrowsLinearlyAsync` | adequate for the analysis; the fix guard is outside it and goes with finding 2 |
| Helper tests with a semantic model | same inputs and results as before (decision 18) | another result | `Assert` | adequate |

Check 10: every changed expected value I read is stated by a requirement and the change doc's *Visible output changes*, which trace to answers in 00-lead.md. The rule pages agree with them.

## Failure classes dismissed

The classes that can reach the change are FC-001, FC-007, FC-031, FC-044, and FC-046 (findings), and FC-002, FC-003, FC-004, FC-015, FC-017, FC-020, FC-032 to FC-035, which I checked and found to hold: the RH8107, RH8202, RH8201, and RH8309 fixes drop no comment or directive beyond the reported element, and the tests run both line endings.

- Formatter phases, layout columns, blank lines, precheck and unsupported shapes (among them FC-013, FC-027, FC-039, FC-040, FC-042) — the change touches no formatter phase, and the only shared code it changes for the formatter is comment selection and tag names, unchanged in output.
- Renames, bindings, interface maps, and converted types (among them FC-045) — no changed code reads an expression type or renames.
- Ordering moves (`OrderingMoveSafety`) — RH8309 moves XML elements, not declarations; its changed fix condition is only the later comment.
- FC-037 — no comment-only proof is claimed.

## Architecture findings

`CanRemoveElement`, `GetElementRemovalSpan`, and the compiler's reading of comment trivia share one decision: what text the fix leaves and which comments document it. The first predicts what the second produces and what the third reads (FC-044). Finding 1 shows it, and finding 2 removes the prediction.

## Hints

- `PartialTypeDocumentation.GetParts` walks all syntax trees of the compilation for each type with parts in several files. With 8,000 such types in 16,000 files the warm run equals `main` (1,650 to 1,738 ms against 1,690 to 2,448 ms); the first run is slower (5,324 to 5,994 ms against 1,671 to 2,233 ms). No action needed.
- Elements nested about 8,000 deep make RH8001 and RH8020 throw `InsufficientExecutionStackException`, which `main` avoided for a direct summary. At a depth of 10,000 the compiler reports CS1569 for the same input, and RH8101 and RH8105 throw on `main` too. No one writes this input.

## Follow-up candidates

_None._
