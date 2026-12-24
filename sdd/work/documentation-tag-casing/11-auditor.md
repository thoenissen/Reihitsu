Role: auditor
Commit: a33a12495f700b7f2f58a20a689c69e861dd3274
Verdict: pass, text cleanup

No prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

## Scope

Full audit of `487bdf74d1a9c8d5ae7716af2b7ea3f3f0f7954c..a33a12495f700b7f2f58a20a689c69e861dd3274`. The checkout is the head SHA, `git ls-remote` gives the base SHA for `main`, it is merged, and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.

Issue 1356: every instance, every open point, and every "Done when" item is addressed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH8205.md`, RH8205-004, "Names are compared as written, a prefix included"; `sdd/changes/2026-12/documentation-tag-casing.md`, *Decisions* | – | – | same requirement | The qualifier has no example on either side, which `sdd/README.md` asks for, although its output is visible and tests pin it. Its two members: `<remarks xmlns:x="u"><x:para>One <Para>x</Para></remarks>` reports `Para` and the fix writes `para` (`AnUnclosedElementOfAnotherNameDoesNotMatter`); `<remarks xmlns:x="u"><Para>x</x:Para></remarks>` reports nothing (`AnEndTagOfAnotherNameIsNoEndTagOfTheElement`). The outputs are decided, so nothing has to be asked: answer 1 covers the second as an end tag of another name. The first follows answers 2 and 6, because a tag with a prefix is not `<para>`, and `</Para>` can only belong to the inner tag. That covered case is recorded neither next to an answer nor in *Decisions taken*; 03-spec-author.md names it only under *Internal choices*. Members that hold: every other qualifier of RH8205-001 to RH8205-008 has an example or is owned by a shared requirement. | Add both inputs as examples to RH8205-004, and the first as a case that follows the decision in the change doc |

Why finding 1 is text only: the code and the tests already do what the requirement states (both members run or traced); only Markdown changes, and the rule page, the diagnostics, and the rule metadata stay.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Known tag in another casing (`IsKnownTagInOtherCasing`) | local name of one tag, prefix excluded by the caller | `CreateLowerCaseChange` in the fix | same local name, same lower-casing; run with U+017F, U+0131, U+0130, and U+212A in the name: never reported, so no fix that cannot converge | holds |
| End tag belongs to the start tag (`IsClosedByItsName`) | both names as written, ignoring case; missing end tag | `DocumentationCommentUtilities.HasOwnEndTag` | same span; differs only in the comparison, as RH8205-004 states | holds |
| Unclosed element of the same name around it (`unclosedNames`) | every ancestor inside the comment, below any `<code>` | RH8205-004 | handed down at every depth; both sides of the boundary tested; empty elements exempt | holds |
| Default namespace (`IsInDefaultNamespace`) | first `xmlns` attribute of the element, else the value of its parent | RH8205-003 | run with `'u'`, `" "`, an entity, a value over two lines, `''`, no value, `Xmlns`, `xml:space` | holds |
| Sample code (`HoldsSampleCode`) | element in no namespace named `code` or `c` | RH8205-005 | the outer element is judged first, its content is then skipped, unclosed ones included | holds |
| Comment documents a declaration | leading trivia of the token | `DocumentingCommentUtilities.GetDocumentingCommentsStart` | reused with the same boundary as RH8309 | holds |
| Which element a diagnostic names (fix) | start of the reported name, over the span from the first to the last diagnostic | location the analyzer reports | exact start; a missing name cannot stand at a reported start, because `<` or `</` always comes before it | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment documents a declaration | `DocumentingCommentUtilities`; readers RH8205, RH8309, `CommentPositionUtilities`, `CommentBlockLines` | one owner; the loop around it is copied, see *Follow-up candidates* |
| Own end tag | `DocumentationCommentUtilities.HasOwnEndTag` (exact); RH8205 `IsClosedByItsName` (ignoring case) | the difference is specified and stated in the summary |
| Known tags | RH8205 only; `XmlDocumentationElementOrderingUtilities` ranks a subset for another decision | one owner |
| XML namespace of an element | RH8205 only | one owner |
| Whether a fix is offered in a document | `ReihitsuCodeFixProviderBase` | reused for registration and Fix All |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The eleven tests of the spec examples of RH8205-001 to RH8205-007 | exactly the marked names are reported | an extra, missing, or shifted diagnostic | `Verify` | adequate |
| `EveryKnownTagIsReportedAndFixed`, `UnknownTagsAreNotReported`, `NamesAreComparedAndWrittenIndependentlyOfTheCulture` | complete list, ordinal casing | one tag missing or extra; a Turkish `ı` in the output | `Verify` with fixed source | adequate; the list is written out from the spec, not read from the code |
| `NoTagIsReportedWhereAnEndTagStandsForTwoStartTags`, `AnUnclosedElementOfAnotherNameDoesNotMatter`, `AnEndTagOfAnotherNameIsNoEndTagOfTheElement` | RH8205-004 on both sides of its boundary | any cell of the skeptic's matrix reported, or its neighbour not | `Verify` | adequate |
| Namespace and `<code>` rows (5 tests) | innermost declaration; namespaced `code` is no `<code>` | the outer declaration or name wins | `Verify` | adequate |
| `CommentsOfEveryDocumentableDeclarationAreReported`, `CommentsInFrontOfOtherCodeAreNotReported`, `OnlyCommentsBehindTheLastSeparatorAreReported`, `NoTagIsReportedInACommentThatABlankLineSplits`, `TagsAreReportedOnlyWhenDocumentationIsParsed` | ownership and documentation mode | a report in a discarded comment or in mode `None` | `Verify` | adequate |
| `FixWritesOnlyTheTagNamesInLowerCase`, `FixAllCorrectsNestedElementsInOneIteration`, `TagsWrittenOverSeveralLinesAreFixedInPlace`, `ACommentThatStartsBehindCodeIsFixedInPlace` | only names change, LF and CRLF, one Fix All iteration | any other changed character, a second iteration | `...WithEndOfLine` | adequate |
| `FixKeepsAttributesAndTextThatHoldTheName`, `FixFormatsNeitherTheCommentNorTheCodeAroundIt`, `FixKeepsMixedLineBreaksInTheElement` | exact text | any formatting or line-ending change | `VerifyExactCodeFix` | adequate |
| `FixOfAnElementKeepsTheTagsOfAReportedElementInIt`, `FixOfOneOfTwoIdenticalElementsChangesOnlyThatOne` | one fix, one element | the nested or the identical element changes | exact string comparison | adequate |
| `FixIsOfferedInADocumentWithASyntaxError`, `NoFixIsOfferedInADocumentWithAHidingCarrier`, `NoFixIsOfferedInADocumentWithAReportedTab`, `FixIsOneActionWithItsTitle`, the inherited batch tests | when the fix is offered, and its title | offered or withheld wrongly | direct action checks | adequate |
| The cost tests (10 rows) | linear cost along list length and nesting depth | a ratio above 20 | `LinearCostVerifier` | adequate; 04 shows ancestor walks and two other Fix All providers fail the bound |

Decided output (check 10): every expected value follows answers 1 to 7, a shared requirement, or decisions 4 and 6; finding 1 names the one covered case whose record is missing. The rule page agrees with answers 4 and 7.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-044 — checked in the tables above; no guard models a computed result, the parser's nesting is read.
- FC-004, FC-005, FC-019 to FC-021 — the fix replaces only the text of XML names, inside which no trivia can stand; no gap, line, or token outside a tag is touched. The matrices *Both sides of a removed token* and *Trivia in a gap* hold for the same reason; white space inside a tag stays (`< Summary>`, `</PARAM >`, run and tested).
- FC-006, FC-018, FC-022 to FC-025, FC-036, FC-045 — no code, symbol, literal, or type is read or written. Extension blocks, records, and generic members were run.
- FC-007 — each fix silences its own diagnostic, run under LF and CRLF. The result can show RH8305 for a one-line `<summary>`, which RH8205-008 states.
- FC-008, FC-009, FC-026, FC-030 — one walk over the original tree and one set of text changes, so no position goes stale; a reported name always changes; nothing is formatted.
- FC-010 to FC-014, FC-028, FC-029 — no formatter phase or entry point is involved, and the formatter does not judge the casing of tags.
- FC-016, FC-027 (*Parents of the handled node*) — empty and paired elements at the top level, nested, in their own kind, on one line and over several: tested.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the issue's own shapes are tested, and the expected values come from the spec.
- FC-031, FC-032, FC-037 — every summary describes the new code; the only production change after the implementer (16c618b) was built and tested again; no text-only claim is made.
- FC-038 to FC-043 — no shape is declared unsupported.
- FC-046 (*Cost on the analyzer path*) — the analyzer uses a stack of its own, and the fix walks once. The branch the cost tests do not reach, many nested unclosed elements of different names, was run at depths 500 and 4000 in both line endings: the whole run took 4 s, with exact diagnostics. Each level adds one name to an immutable set that shares its nodes.
- The other matrices — *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor*, *A directive in the span*, *Tab width* — their conditions are not met.

Check 11: no special case that only serves a rare class in the fix. Check 9: no edit outside the scope.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates

- Cleanup, no defect: `OnSyntaxTree` of RH8205 repeats the loop of RH8309's `OnSyntaxTree` — tokens of the tree, `GetDocumentingCommentsStart`, then the leading trivia from that position on that has a `DocumentationCommentTriviaSyntax` structure. Files: `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs` and `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.cs`. The copies agree, compared with `diff`; the decision itself has one owner. By `findings.md`, *Architecture findings*, it goes to the deferred register.
- Cleanup, no defect: `FixedDiagnosticProvider` in `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` has a namesake in `Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.cs`. The two were found by name, not compared. The register's entry about the setup of the analyzer cost tests is the nearest one.
