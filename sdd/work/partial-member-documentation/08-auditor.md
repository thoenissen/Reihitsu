Role: auditor
Commit: f48a93f99aa1e5b65ed7348fde31ed0cc7406ce7
Verdict: findings

## Scope
Full audit. Head f48a93f99aa1e5b65ed7348fde31ed0cc7406ce7, base dedcf3135b256798707d15ddecea0a54cc586388 (`git ls-remote origin refs/heads/main`, merged into the head). The diff is what the handovers describe; `scripts/lane-check.sh behavior-change`: confirmed.

Method, besides static tracing: a disposable program outside the repository ran the analyzers of the base build and of the head build (Roslyn 5.13.0) over the same generated sources. It ran RH8017, RH8018, RH8020 to RH8025, RH8028 to RH8030, RH8101, RH8105, RH8108, RH8201, and RH8203. The axes: 7 member kinds (method, private `partial void` method, property, indexer, event, constructor, override); the member in one part, as defining part, and as implementing part; 11 comments on the other part; 288 comments on the judged part (every element direct, included, nested, in a later comment, in `/** */`, malformed, with entities, 62 `cref` forms, behind and in front of `//`, `/* */`, `#pragma`, `#region`, `#if`); documentation modes `Parse`, `Diagnose`, `None`; LF and CRLF for `Parse`. That is 192,920 parts. The oracle is the statement of SHARED-DOC-020: a part is reported exactly when a declaration in one part with the same documentation is.

Result: no `AD0001`, nothing in mode `None`, LF equals CRLF, and every part equals its one-part counterpart except in the class of finding 1. On the base, every implementing part equals its one-part counterpart, without exception.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs`, `GetExpandedDocumentation` and `GetExpandedDocumentationOfPart` | FC-015, FC-044 | – | PR-introduced | Where an ordinary comment, a directive, or disabled text stands between two documentation comments, the compiler reads only the comments behind it. `GetExpandedDocumentationOfPart` drops what stands between and joins all of them, so elements the compiler ignores count for a part and not for a declaration in one part. The run also takes the implementing part off its symbol, so **reports on implementing parts disappear**. Example and enumeration below | Read the implementing part from its symbol, as before: it always holds that part's own comment, and the base result equals the one-part result for all of them. For the defining part, let the compiler decide: keep a `//` line in the compiled text wherever something other than whitespace and documentation comments stood between two documentation comments. Add a test for both parts |
| 2 | low | `XmlDocumentationExpander.GetExpandedDocumentation`, `<remarks>` | FC-031 | – | PR-introduced | "The symbol of a part can carry the other part's documentation only when both parts have a documentation comment" is false: a defining part without a comment carries the implementing part's (run: `GetDocumentationCommentXml()` of the bare defining part returns the implementing part's summary). No report depends on it, because every caller returns early for a declaration without a comment | State the condition as the callers need it: a part that has a comment of its own can carry the other part's only when that part has one too |
| 3 | low | `sdd/specs/analyzer/RH8101.md` (RH8101-001), `sdd/specs/analyzer/RH8108.md` (RH8108-001) | – | – | PR-introduced | "This requirement covers what SHARED-DOC-011, SHARED-DOC-012, and SHARED-DOC-020 cover": the first two are conditions that apply together, and SHARED-DOC-020 covers only parts of partial members, so read the same way the requirement covers parts alone | Keep "covers what SHARED-DOC-011 and SHARED-DOC-012 cover, and, for a part of a partial member, what SHARED-DOC-020 covers" |

### Finding 1 — example and class

`scripts/apply-fix.sh --diagnostics-only RH8101`, the same under LF and CRLF:

```csharp
/// <summary>Service</summary>
public partial class D
{
    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>Remarks</remarks>
    public void One<T>(int value) { }

    /// <summary>Runs</summary>
    public partial void Two<T>(int value);

    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Two<T>(int value) { }
}
```

| `value` of | Base | Head |
|---|---|---|
| `One` (one part) | reported | reported |
| `Two`, defining part | reported | reported |
| `Two`, implementing part | reported | **not reported** |

Members, all run:

- **Separator** — `//`, `/* */`, `#pragma`, `#region` with `#endregion`, `#if` with `#endif`, with and without disabled text: all fail. Whitespace and line breaks only: holds.
- **Side** — the required element or `<inheritdoc/>` in front of the separator and not behind it: fails, direct or from an `<include>`. The element behind the separator: holds. An element the rule reads from the syntax of the first comment (`<summary>`, `<returns>`, `<inheritdoc>`): holds; included or in a later comment, it fails.
- **Part** — with a comment on both parts, both parts differ from the one-part result; on the implementing part, the base result was right and the head changes it. With a comment on one part only: holds.
- **Rule** — RH8101, RH8105, RH8108, RH8017, RH8020, RH8021, RH8022, RH8024, RH8028 (run). RH8018, RH8023, RH8025, and RH8029 make the same call (traced).
- **RH8203** — an `<include>` of `<inheritdoc/>` in front of the separator, on a part whose other part has no comment: reported on the base, not on the head. That equals the one-part result, but decision 5 says that RH8203's reports stay. With a comment on both parts it is reported on both sides, unlike the one-part declaration; that difference is on `main` already.

Why it is a finding although SHARED-DOC-004, and with it the coverage paragraph of SHARED-DOC-020, leaves such leading trivia uncovered: the run changes the visible output of the implementing part, and no answer decides that. The change doc states the opposite ("Only verdicts on the defining part change"). A build or an IDE over such a file reaches it. The shape is rare, so it is medium and not high.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The part is expanded on its own (`GetExpandedDocumentation`) | Both parts exist and both have a documentation comment in their leading trivia | The compiler's choice of the comment for the defining part's symbol: the implementing part's when it has one | Agrees for every caller, all of which require a comment on the judged part. Wider than needed for the implementing part, whose symbol is right | finding 1 |
| Which comments of the part are compiled (`GetDocumentationComments`) | Every documentation comment in the leading trivia | The compiler: only the comments behind the last separator | Disagrees when a separator stands between two of them | finding 1 |
| The declaration is a part (`TryGetParts(MemberDeclarationSyntax, ...)`) | `partial` modifier, then the symbol's two parts | RH8203's deleted `IsPartOfPartialMember` | Agrees; the dropped type check is covered by the symbol switch, which yields no parts for a type | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whose documentation a part is judged by | `XmlDocumentationExpander.GetExpandedDocumentation`; RH8203 `GetInheritdocOfPart` still reads a part's later comments from the syntax when no `<include>` is present | Accepted: decision 5 keeps RH8203's reports, and it equals the one-part result for every shape that RH8203-001 covers (run) |
| Whether a declaration is a part of a partial member | `PartialMemberUtilities.TryGetParts`; `DocumentationAnalysisUtilities` and `CognitiveComplexityWalker` read the part properties for other decisions | one owner |
| Which comments the compiler attaches to a declaration | The compiler, and the joined text in `GetExpandedDocumentationOfPart` | finding 1 |

## Assertion adequacy
Every row compares the exact set of diagnostics with their locations under LF and CRLF through the verifier, and a script confirmed that no test marks a rule without running it.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The eight `VerifySpecificationExample...` tests | The marks of the spec examples | A missing or an extra mark on either part | `VerifyRule` | adequate |
| `VerifyCompleteCommentOnBothParts...`, the two `VerifyRemainingCombinations...`, `VerifyIndexerParts...` | Every pair of comments on the two parts | A part whose report follows the other part | `VerifyRule` | adequate |
| `VerifyIncludedInheritdoc...`, `VerifyIncludedSummaryOrInheritdoc...` | Included content counts for its own part only | The same with an `<include>` | `VerifyRule` with `docs.xml` | adequate |
| `VerifyElementsInLaterComment...`, `VerifySummaryInLaterComment...` | A later comment counts | A report on the part that has the element later | `VerifyRule` | adequate for a blank line; no test has a separator between two comments (finding 1) |
| `VerifyDelimitedComment...`, `VerifyDirectiveBehindDocumentation...`, `VerifyImplementingPartInFront...`, `VerifyNamesOfElements...` | Comment form, trivia, order, and names do not change the verdict | A different set of marks | `VerifyRule` | adequate |
| `VerifyDefiningPartWithoutImplementingPart...`, `VerifyPartsInTwoHandWrittenFiles...`, the two generated-file tests, `VerifyPartWithoutSummary...GeneratedCode...`, `VerifyPartsOfPartialType...` | The neighbours keep their results | Any change on `main`'s output | `VerifyRule`, second source where needed | adequate |

## Failure classes dismissed
- FC-001, FC-002, FC-003 — traced in the guard table; both sides of each condition are tested (comment on one part, on both; with and without an implementing part).
- FC-004 to FC-014, FC-018 to FC-023, FC-025 to FC-030, FC-036, FC-038 to FC-043, FC-045 — no rewrite, code fix, formatter code, unsupported shape, or expression type is touched.
- FC-016 — every caller of `GetExpandedDocumentation` gets the behavior; RH8201 is unchanged (run); RH8032 and RH8033 pass an extension declaration, which has no `partial` modifier, so they still read the symbol (traced).
- FC-017, FC-033 to FC-035 — exact diagnostics on the reported shapes; expected values come from the spec examples, not from the implementation.
- FC-024 — partial types keep the joined documentation (tested); explicit interface implementations are exempt before the call.
- FC-032, FC-037 — no text-only claim is made; the cleaner built after the last compiled change.
- FC-046 — one small compilation per part and rule, linear in the parts; 50,246 one-class trees, nearly all with two commented parts, took 24 to 36 s on the base and 34 to 45 s on the head. No walk over the members of the type.
- Class matrices — none applies: no token is removed, no node type is newly handled, no element is picked by position. The trivia-in-a-gap members were still run as separators and produced finding 1.

Visible output (check 10): every expected value in the new tests follows from answers 1A and 2A or decision 8, or is unchanged from `main`; no existing test and no rule page changed. The primary-constructor candidate stays in `00-lead.md`. RH8032 and RH8033 are documented as not affected, as the issue asks.

## Architecture findings
_None._ Finding 1 touches a result the compiler computes, but both suggested steps read the compiler's result instead of modelling it, inside the component the run changes.

## Hints
- `XmlDocumentationExpander.GetDeclaredSymbol` and `PartialMemberUtilities.GetDeclaredSymbol` both map an event field to its first variable. This is on `main` already and causes no difference.

## Follow-up candidates
_None._ The RH8203 difference that finding 1 names as already on `main` has the same cause and location; it is outside what RH8203-001 covers, damages no user code, and has no corpus hit.
