Role: auditor
Commit: fb3e8e4a5ea0e510de95ac6aefd433039718f624
Verdict: findings

One medium finding (two missing tests) and two low ones in text. No defect in production code, and no output question. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Audit of repair round 1, the delta since 3a54937, with the merge 7f75bec. The scope grew: rows 17 to 21 and batches 4 and 5 added behavior in parts marked `[GeneratedCode]`, so that part had the full set of checks. The checkout is the head; `git ls-remote origin refs/heads/main` gives fd2a029, which is merged and is the merge base.

Evidence comes from a scratch program outside the repository (removed) that runs all RH8 rules but RH8402 of the Release assemblies of `main` (fd2a029), 3a54937, and this head with an `XmlFileResolver`. It uses the documentation mode `Parse`. "Tests" are the results the cleaner reports.

- **Change doc.** Each of the 16 C# blocks of *Visible output changes*, on `main` and on the head, LF and CRLF alike: every *Before* and *After* cell matches, and no rule outside the tables differs. The last example of entry 7, not run by anybody before, compiles and is right:

  | Block | RH8031 on `main` | RH8031 on the head |
  |---|---|---|
  | `string` and `int`, hand-written and marked | on all four `extension` keywords | none |
  | `long`, hand-written | none | none |
  | `long`, marked | on the empty summary | none |

- **SHARED-DOC-010, the `*` in an `<include>` left in place.** Run on 16 `/** */` comments: the statement is right. The compiler keeps one `*` of `**`. It keeps a single `*` when the lines from the second one on do not all start alike: another line without a `*`, a blank line, another indentation, or a tab. It drops the `*` when all start alike. The change doc says more than the spec, which is finding 5.
- **Specs.** The 198 C# blocks of `element-documentation.md` and the 15 analyzer specs around it, LF and CRLF, against their marks: no difference that comes from the code. The 13 differing blocks need two files, another project setup, or name a rule in their caption that the text excludes.
- **Marked part against generated file.** 4500 random partial types (all kinds, nested to two levels, members, partial methods, extension blocks, 30 comment forms, both positions), each once with the attribute and once with the same part in a `.g.cs` file. The ten rules report nothing in a marked part, and every report on a hand-written part is the same in both forms, except RH8001 on the outer type, where the test source itself has one hand-written part more.
- **`main` against head** on 1500 of them: the reports that disappear from a hand-written part are RH8101 next to malformed XML in a nested marked part (entry 8) and RH8031 on a keyword (entries 3 and 7). Outside a marked part's own content, only the ten rules and the rules of entry 8 differ. The change doc is complete.
- **3a54937 against head** on 2500 types without the attribute, half of them with `/** */` comments of five line starts, nested and missing and malformed includes: 58499 reports, no difference. So reading the kept documentation first changes no verdict.
- **Code while it is typed.** 588 prefixes of the examples of entries 7 and 8: no exception.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Milliseconds of all RH8 rules on `main`, 3a54937, and the head, with one `<include>` per method: 1000 methods 2717 to 4262, 6758 to 7374, 2671 to 2888; 2000 methods 13078 to 15112, not run, 11972 to 12438. With the `<include>` inside `<summary>`, 1000 methods: 2638 to 2807, 5009 to 6123, 2612 to 3228. RH8030 alone needs one read per declaration, as accepted. The read-count tests pin it |
| 2 | closed | 10150 attribute values of one to three signs with `@`, escapes, and format characters, on `<see cref>`, `<see langword>`, `<paramref cref>`, and `<typeparamref name>`, against what the compiler writes: no difference |
| 3 | closed | SHARED-DOC-010 leaves both shapes out, and its reason is confirmed above. The sentence in the change doc is finding 5 |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `MarkedPartDocumentationTests` | FC-017, FC-003 | – | PR-introduced | Two outputs of rows 19 and 21 have no test. A change that breaks each was made in a clone, and the tests stayed green: for (a) those of marked parts, extension declarations, and summaries without text (no other test holds an extension block next to the attribute), for (b) also those of partial types and generated code. (a) The last example of entry 7: with `IsInMarkedPart` asked in `DocumentationText.GetIncludesOfSummaryWithoutText`, RH8031 is back on the hand-written `extension(string value)` and `extension(int value)`. `22-implementer.md` names this very change as a trap. (b) A type with another attribute in a marked part, such as `[Serializable] public class X(int a) { }`: with `IsInMarkedPart` asking only whether the innermost attribute list holds the mark, RH8030, RH8101, and others report the type and its members. The code is right in both cases. Every test type inside a marked part has no attribute, or the mark itself | (a) The example of entry 7 as a test. (b) A type, its member, and a nested partial type with another attribute inside a marked part, next to the same in a hand-written part |
| 5 | low | Change doc, *What*, neighbours for which nothing changes, the bullet on `<include>` elements that SHARED-DOC-010 does not cover | FC-044 | – | PR-introduced | The bullet says that such a summary "is not reported". For a kept `*` this holds only when a line inside the `<include>` makes the compiler keep it (`**`, or lines in the element that do not start alike). When the line that differs stands outside it, the summary is reported, and `main` reports nothing: `/** <summary><include file='missing.xml' path='doc'>`, ` * </include>`, ` </summary> */`. Also with ` <remarks>a</remarks> */` as the differing line, with another indentation, and with a tab. Members that hold: `**`, a blank line or a line without `*` inside the element, and every prefix declared outside the element | Say that for a kept `*` the output is not specified and can change. SHARED-DOC-010 stays as it is, and no code changes: the report is right, since a line start is no text |
| 6 | low | `squad/deferred/param-name-matching-copies.md` | FC-015 | – | PR-introduced | The run did this cleanup: RH8032, RH8033, RH8101, and RH8108 all use `XmlDocumentationExpander.GetDescribedNames`, the one owner of SHARED-DOC-012. The entry still says that there are four copies, and names `GetExpandedElements`, which no longer exists. `squad/findings.md` and the register's rules ask for its deletion in the same run. The first audit missed it | Delete the entry |

Owners: 4 test implementer; 5 spec author; 6 lead.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Lies the declaration in a marked part (`IsInMarkedPart`) | the innermost type declaration around it with an attribute, the declaration itself included, then the marked parts of its type | `GetGeneratedPartPredicate`: a part of a type | both read `GetMarkedParts`; agree in all random cases, also with other attributes, extension blocks, delegates, and enums | ok |
| Marked type of one part, marked member | `IsInMarkedPart` holds for the type; members are left to it | the compiler hides both | agree | ok |
| Which attribute marks (`GetGeneratedCodeAttribute`) | symbol of the type, by metadata name | the compiler's own lookup | agree; at most one per type | ok |
| Does the kept documentation show text everywhere (`HasOnlyElementsWithText`) | all elements with the tag name of everything joined with the declaration | the separate expansion of each `<include>` | the kept one can only be stricter; no difference in 2500 types | ok |
| Which declaration has kept documentation (`GetKeptDocumentation`) | not a defining part with two comments, not an unjudged union | `GetExpandedDocumentationOfAllParts` through `IsHiddenDefiningPart` | one predicate for both | ok |
| `GetIncludesOfSummaryWithoutText` has no check for a marked part | the declaration only | `GetSummariesWithoutText` has it | the difference is meant: a marked block documents a merged hand-written one (row 21) | ok, untested: finding 4 |
| `@` in a value (`HasTextValue`) | the tokens between the quotes | what the compiler writes | agree | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which part is marked `[GeneratedCode]` | `PartialTypeDocumentation.GetMarkedParts` only | one owner |
| That a rule is silent in a marked part | one call in `DocumentationText` for RH8030, RH8104, RH8106, RH8111, and the elements of RH8031; one call each in RH8031 (keyword), RH8032, RH8033, RH8101, RH8108, RH8306 | one condition, many callers; the base class would be the one place for all rules, outside the run (rows 19 and 22) |
| What counts as text | `DocumentationText` only | one owner |
| Which documentation a declaration carries | `XmlDocumentationExpander` only | one owner |
| Half-wrapped content, from `main` | `IsContentHalfWrapped`, for RH8307 and RH8310 | one owner; `IsEmpty` and `HasMeaningfulContent` have no caller on either side of the merge |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `IncludedDocumentationReadCountTests` | a rule for text reads no file again when all elements have text | one read more | exact count, no error, no report | adequate; independent of the load |
| `DocumentationTextTests`, `@`, `<Include>`, line starts | one verdict per content and rule, written and included | a missing or additional span | `VerifyRule`, LF and CRLF | adequate |
| `MarkedPartDocumentationTests` | nothing in a marked part, the same code reported in a hand-written one | the same | `VerifyRule` | adequate, except finding 4 |
| `MarkedPartDocumentationAnalysisCostTests` | the attributes are read once per type | ratio above 20; 36.5 without the table | `AnalysisCostVerifier` | adequate |
| `PartialTypeDocumentationTests`, moved tests | unchanged | – | – | the cleaner's runs and the counts of `34-test-implementer.md` agree |

*Visible output is decided* (check 10): the changed expected values follow batches 1 to 5 or rows 12 to 21; none is undecided. No rule page of the run changes, and those of the changed rules and the general notes stay true.

The merge: one conflict, resolved by keeping `IsContentHalfWrapped` and leaving out the two helpers that nobody calls. The specs of RH8307, RH8310, and SHARED-DOC-010 ask different questions about an element and do not contradict each other. RH8310 in a marked part is row 22.

Requirements of the issue: unchanged since the first audit. Scope: no edit outside it. Comments: no stale summary, `TODO`, or tracker number in the changed code.

## Failure classes dismissed
- FC-001, FC-002 — the guard table. FC-003 apart from finding 4 — hand-written and marked, first and second part, one and three levels are tested.
- FC-004 to FC-014, FC-018 to FC-022, FC-025, FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, FC-045, and the matrices for tokens, trivia, ownership, tab width, types, positions, and moves — no changed rule has a code fix, and no formatter phase, unsupported shape, or type reading changes. The formatter change comes from `main` unchanged.
- FC-015, FC-016 — the policy table; all ten rules ask the same condition.
- FC-023, FC-024, FC-027 — verbatim prefixes, partial types and members, unions, extension blocks, nesting, and both comment forms were in the inputs above.
- FC-031 — comments read against the code. FC-037 — no text-only claim.
- FC-032 — the results of `39-cleaner.md` postdate the last code change (7f75bec).
- FC-033 to FC-035 — expected values derive from the specs; the examples were run again here.
- FC-044 — `HasOnlyElementsWithText` and the marked parts read what the compiler computes; nothing is modelled.
- FC-046 — finding 1 is closed; the marked parts are computed once per type. See hint 1.

## Architecture findings
_None._

## Hints
1. A documented part of a nested type inside a marked part makes the hand-written part be expanded on its own, as a documented part in a generated file always did. With an `<include>` on each hand-written part, the file is then read twice per type: 1000 such types take 5000 ms instead of 2500 ms on `main`. This follows from batch 4 and an accepted mechanism, and the shape is rare.

## Follow-up candidates
_None._ RH8310 in a marked part is row 22 of `00-lead.md`.
