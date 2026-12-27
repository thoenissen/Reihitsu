Role: auditor
Commit: 11b231a1aef87b911e6bd36871fe2628efb44ce1
Verdict: findings

## Scope

Full audit of the whole diff. Head `11b231a1aef87b911e6bd36871fe2628efb44ce1`, base `09564af018befdc1513344b16982061559ff9290`, which is `refs/heads/main` on origin (checked with `git ls-remote`) and contained in the branch. The diff is what the handovers describe. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

One finding, in a test only. No defect found in production code, specs, or visible output.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Unit/DocumentationComments/DocumentationElementNestingCostTests.cs`, `ElementCount` = 4000 and `Parse` | FC-046, FC-017 | – | PR-introduced | The test parses 4000 nested elements on the test thread. Where that thread's stack is 2 MB or less, Roslyn's recursive parser overflows it, and the overflow ends the test host. The class is in the default run, so the results of all of `Reihitsu.Formatter.Test` are lost with it. Its comment "The parser reads the deep comment without exhausting the stack" does not hold there | Parse on a thread with a stack of its own, as the `ParserStackSize` cost tests in `Reihitsu.Analyzer.Test` do (64 MB), or lower the depth and check again that the ratio still fails for a walk that reads the ancestors |

Evidence for 1, `scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationElementNestingCostTests"`:

| `ulimit -s` | Result |
|---|---|
| default, 4096 | passes |
| 2048, 1536 | `Stack overflow.`, `Test Run Aborted.` |

- With `ulimit -s 1536`, the 1016 other Formatter tests whose names hold `Cost`, `Nest`, `Long`, `Deep`, or `Many` pass, so the new class brings this into the project's default run. The rest of the project was not run that way.
- Only the parse overflows. In a separate program with threads of 1536 KB, depth 4000 overflows with the parse on the small stack and passes with only the phase on it, for `a` and for `code`; depths 1000 and 2000 pass with both.
- CI runs on `ubuntu-latest` only, so it stays green. `scripts/README.md` names macOS as supported. As far as I know, .NET gives secondary threads 1.5 MB on macOS and Windows; I could not run either.
- Class: name (`a`, `code`) and namespace make no difference, because all four rows parse the same depth. The shallow comments (depth 40) hold.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| In a default namespace, `IsInDefaultNamespace(element, parent)` | the element's own `xmlns`, else the result handed down | private `IsInDefaultNamespace(element)`: the element and its ancestors up to the comment | both read `DeclaresDefaultNamespace`; the innermost declaration decides in both | ok |
| In an XML namespace, `IsInXmlNamespace` | prefix, or default namespace | RH8205's former private test | same condition; RH8205's output is unchanged by reading | ok |
| Is a `<summary>`, `IsSummaryElement` | exact local name, no namespace | one owner for RH8305 and the formatter | RH8305 counts lines from the start tag's start, the formatter from its end, as before; the content of a wrapped start tag is not part of this change | ok |
| Is an inline element, `IsInlineElement` | exact local name, no namespace | RH8307 (ancestor read, top level only) and the formatter (handed down) | the one-argument overload calls the other | ok |
| Holds a sample, `HasCodeName` with `isInXmlNamespace` | `code` in any casing, no namespace, on the element whose content is entered | the former search over all ancestors | the walk does not enter the element, so any depth is covered; a namespace declared inside the sample does not end it (FMT-DOC-018) | ok |
| Elements one fix lays out, `elementSpan.Contains` | the reported element and what is nested in it | the former `DescendantNodesAndSelf` | same set; siblings are left out | ok |

All rows were also checked by a differential run: 12000 generated comments (all name, casing, prefix, and `xmlns` forms, empty declarations, single quotes, an `xmlns` on a later line of the tag, `x:xmlns`, `XMLNS`, nesting to 5 levels, text and line breaks between the elements, LF and CRLF). An independent statement of SHARED-DOC-023, FMT-DOC-008, FMT-DOC-017, and FMT-DOC-018 replaced every element that should be unknown by a unique unknown name; `main` formatted that text, and the names were put back. The head's output of the original text is identical in all 12000 cases, for `FormatSyntaxTree` (9621 of them change the input) and for `FormatDocumentationElementInDocumentAsync` on the first top-level element (8036). On the head, a second pass changes nothing and no text is lost in any case.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| XML namespace of a documentation element | `DocumentationCommentUtilities` alone (`"xmlns"` occurs once in `src/`); used by RH8205, RH8305, RH8307, and the formatter | ok |
| What a `<summary>` is, for the layout | `DocumentationCommentUtilities.IsSummaryElement` | ok. RH8306, RH8030, RH8031, `DocumentationAnalysisUtilities`, and `XmlDocumentationElementOrderingUtilities` recognize it on their own; SHARED-DOC-023 does not bind them, and thoenissen/Reihitsu#1091 tracks them |
| Inline element names | `DocumentationCommentUtilities._inlineElementNames` | ok |
| Whose content is a sample | `DocCommentElementNormalizer.HasCodeName` (`code`), RH8205 `HoldsSampleCode` (`code` and `c`) | ok, two different rules: the maintainer's answers 1 and 2 separate them |
| Spec statements | SHARED-DOC-023, FMT-DOC-008, FMT-DOC-017, FMT-DOC-018; the others refer to them. No other spec, rule page, or `sdd/formatter-architecture.md` states the old comparison | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationSummaryElementNameTests` (8), the new and changed tests of `DocumentationInlineElementTests`, `DocumentationCodeElementTests`, `DocumentationAdjacentElementTests` | which elements are laid out, both sides of casing, prefix, and namespace | exact output | `AssertRuleResult`: LF and CRLF, second pass | ok |
| `SummaryClosedByEndTagDifferingOnlyInCaseIsLeftAsWritten` (changed fixture) | FMT-DOC-013 | a rebuilt summary; the old fixture would now stay unchanged for another reason | `AssertRuleResult` | ok, the change is needed |
| RH8305 and RH8307 analyzer tests | reported or not, and the fix's text | diagnostic or text difference | `Verify`, `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine`, LF and CRLF for the fixes | ok |
| RH8305 and RH8307 formatter tests | SHARED-DIAG-010 | a diagnostic on formatter output | `VerifyFormatter` | ok |
| RH8205 tests (tag added) | SHARED-DOC-023, innermost declaration, both sides | diagnostic difference | `Verify` | ok |
| `DocumentationCommentUtilitiesTests`, new rows and tests | the helpers' contracts, `null` included | return value | direct call | ok |
| `DeeplyNestedElementsAreReadAtLinearCost` | linear cost for nested inline and `code` elements | ratio above 4 | time ratio, shortest of five | finding 1. The bound is sound: 0.2 to 1.1 over four runs, three of them next to eight busy loops on four cores |

## Failure classes dismissed

Checked and holding: FC-002, FC-003 (the axes of the guard table, each with both sides tested), FC-010, FC-011, FC-012 (differential run; the round limit is unchanged), FC-007, FC-008, FC-009 (`scripts/apply-fix.sh` for RH8305 and RH8307 on mixed casing, prefix, and namespace fixtures converges under LF and CRLF), FC-013 (RH8305 and RH8307 report nothing on the formatter's output of the same fixtures), FC-015, FC-016, FC-017, FC-027, FC-028 (whole document and one element agree in the differential run), FC-031 (every changed summary read), FC-032 (the test results are newer than `c72c138`), FC-033, FC-034, FC-035 (expected values come from the spec or from renamed input on the old code).

FC-046, *Cost on the analyzer path*, one run each on an idle machine, repeated once, times of the phase at depth 1000 / 4000:

| Shape | `main` | head |
|---|---|---|
| nested `<para>` on one line | 5.7 / 102 ms | 1.0 / 3.8 ms |
| nested `<para>`, each tag on its own line | 10.0 / 186 ms | 4.3 / 40 ms |
| nested `<summary>`, each tag on its own line | 9.6 / 115 ms | 9.1 / 127 ms |
| nested `<summary>` on one line in a default namespace | not comparable (expanded) | 6.0 / 88 ms |
| one fix in a comment of 1000 / 4000 elements | 8.2 / 26.5 ms | 6.6 / 27.8 ms |

RH8305 and RH8307 read top-level elements only, and RH8205 still hands the namespace down. For the `<summary>` rows, see *Hints*.

Cannot reach the change:

- FC-001: no guard was narrowed; the changed predicates look at the same element and its ancestors.
- FC-004, FC-005, FC-019, FC-020, FC-021: the change decides which elements are laid out, not how; `BuildReplacement` and the trivia handling are unchanged, and no text is lost in the differential run.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no code token, name, literal, or type is read or rewritten.
- FC-014: no new rule.
- FC-030: the fix lays out one element, and the diff outside it stays unchanged.
- FC-037: no text-only claim.
- FC-038 to FC-043: no unsupported shape is declared or checked.
- FC-044: the namespace rule reads the attributes of the source, not a computed result.
- Tab width and the remaining matrices: their conditions do not hold.

Checks 9, 10, and 11: no edit outside the run's scope. Every changed expected value follows from the four answers, the decision recorded in the issue, rows 4 to 6 of *Decisions taken*, or an unchanged requirement. No special case was added for a rare class.

## Architecture findings
_None._

## Hints

- Nested `<summary>` elements still cost quadratic time in their depth, because `IsSummaryElement` reads the ancestors of each (table above). It is not slower in order of growth than on `main` and takes 0.13 s at 4000 levels, so I do not count it as a finding of this change. The FC-046 matrix also asks for "never quadratically"; read strictly, this cell does not hold. The lead has it as a `register` candidate; the values above replace "derived, not measured".
- `00-lead.md` drops the candidate about nested `<para>` because the change removes it. That holds for tags on one line. With each tag on its own line the cost is lower than on `main` but still grows faster than the depth (4.3, 13.1, 40 ms at 1000, 2000, 4000). By reading, `DocCommentElementNormalizer.GetLineIndentation` climbs to the comment once per line; it is unchanged by this run.

## Output questions
_None._

## Follow-up candidates

- Code behavior, for the register: the documentation-comment phase takes quadratic time in the nesting depth when each tag stands on its own line, for every element name. Structural cause: none. It damages no user code; no corpus hit known. Extends the lead's existing `<summary>` candidate.
- Tests: `RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` ends the test host in the same way as finding 1 under `ulimit -s 1536`. It is pre-existing and in the `Cost` category, outside the default run.
- Cleanup: `DocCommentElementNormalizer.GetLaidOutElements` and RH8205's `GetNamesToReport` walk the elements with a stack in the same form, each with a `PushElements` of its own. They hand down different state and agree today; the decisions they ask for have one owner.
