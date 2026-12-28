Role: auditor
Commit: 3a54937fb1ecc180f6dbf74839e1ace8e4d93e4e
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `efa8befc4935080612a7161d7ef1371e6b87e8e0...3a54937fb1ecc180f6dbf74839e1ace8e4d93e4e`, for thoenissen/Reihitsu#1449. The checkout is the head, `git ls-remote origin refs/heads/main` gives efa8bef, and it is the merge base. The text of fb1cc58 was read and run (last section of the evidence).

Evidence is from a scratch program outside the repository that loads the Release assemblies of this head, an `XmlFileResolver`, and the tooltip formatter of SDK 11.0.101 (*tooltip*):

- Written text against the text of what the compiler writes: 20000 random summaries (`///` and `/** */`), and 133248 single attribute values (every character up to U+30FF directly and as a reference, every pair of ASCII punctuation, letters, and digits, some escapes, on `<see cref>`, `<see langword>`, `<paramref name>`, `<typeparamref name>`). The only cause of a difference is finding 2.
- Written against included: 3000 random summaries. Differences: finding 2, and a `cref` starting with `<`, for which the compiler writes `!:` in an included file; SHARED-DOC-010 decides that one (judged as the compiler writes it).
- Text against tooltip: 17000 random summaries. The differences are decided ones (elements in a namespace, `<paramref cref="">`, content of a `<paramref>`), finding 2, and hint 2.
- All RH8 analyzers on every prefix of a 2395-character file full of includes, unions, partial and extension declarations (code while it is typed): no exception.
- The C# blocks of the change doc, all entries: every *After* cell matches.
- fb1cc58: `<paramref cref=""/>` and `<typeparamref cref=""/>` show `!:`, `cref="T:"` shows `T:`, `<paramref cref="T:System.String"/>` shows `T:System.String`, and `<see cref="T:"/>` shows nothing. `AE` to `AH` are reported, `AI` and `AJ` are not. The text is right and agrees with the normative part and the answer of batch 3.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `DocumentationText.GetIncludesOfSummaryWithoutText` and `GetElementsWithoutText`, through `XmlDocumentationExpander.GetIncludedContents`; `DocumentationTextAnalysisCostTests` | FC-046 | – | PR-introduced | RH8030 now reads and searches the whole included file again for every declaration with a top-level `<include>`, whether or not a summary lacks text. On `main` it read nothing there, and the other rules share one expansion that the symbol caches (RH8020 with RH8105 takes as long as RH8020 alone). In the usual use of `<include>`, one file with an entry per member, the time grows with the square of the members and doubles the time of all RH8 rules together. Details below the table | Read the expansion the symbol already holds first, and expand each `<include>` on its own only when that one has a summary without text to assign. Add a cost test whose included file exists and grows with the declarations |
| 2 | medium | `DocumentationText.HasTextValue(XmlAttributeSyntax)` | FC-044, FC-023 | – | PR-introduced | `<summary><see cref="@"/></summary>` is reported by RH8030, although the compiler writes `cref="!:@"`, the tooltip shows `@`, and the same summary brought in by an `<include>` is not reported. SHARED-DOC-010 demands no report, and `main` gives none. The parser reads `@` as an identifier whose `ValueText` is empty. Members that fail: `@` and `@@`, alone or with white space, format, or control characters around them, in the `cref` of every tag that stands for text, for RH8030, RH8031, RH8104, RH8106, and RH8111. Members that hold: every other value listed above, `name="@"`, and `langword="@"` | Do not rely on `ValueText` alone for the tokens of a `cref` value. Test `<see cref="@"/>` as content with text, written and included. In mode `Diagnose` the input is error CS1646; in mode `Parse`, which an editor uses, it compiles |
| 3 | low | `XmlDocumentationExpander.GetIncludedContents` (each `<include>` compiled in a comment of its own); SHARED-DOC-010, last paragraph in front of `Why:` | FC-044 | – | same requirement | An `<include>` inside a judged element loses what stands around it, so an element without text is not reported in these cases, as on `main`: (a) a prefix declared outside the `<include>`, on it or in it: `<summary xmlns:x="urn:x"><include x:a="1" file='docs.xml' path='doc/para/*'/></summary>`, where the compiler writes `<para />`, and `<include file='missing.xml' path='doc'><x:p/></include>` in the same summary; the isolated XML is malformed and counts as text; (b) an `<include>` left in place whose content holds a line start `**` of a `/** */` comment; the compiler keeps one `*`, which counts, while SHARED-DOC-010 says that a line start does not. Members that hold: line starts `*`, several lines, an end tag, a default namespace around it, `path` with `*/`, a missing or malformed file | Refuse the class in the spec: SHARED-DOC-010 does not cover an `<include>` that uses a prefix declared outside it, nor the content of one left in place in a comment with `**`. No code |

Finding 1, measured with one file entry and one `<include>` per method, documented correctly, analyzers not concurrent, milliseconds (the last two of three runs after warm-up):

| Methods | All RH8 rules without RH8030 | All RH8 rules | RH8030 alone |
|---|---|---|---|
| 500 | 678, 675 | 1389, 1176 | 743 |
| 1000 | 2923, 2091 | 3840, 4301 | 1981 |
| 2000 | 8861, 8399 | 16408, 14395 | 9959 |
| 4000 | not run | not run | 44487 (concurrent, first run) |

- "Without RH8030" stands for `main`: there RH8030 returns when no `<summary>` is written.
- The quadratic growth of the other rules is the compiler's (each symbol reads the file again) and older than this run; the second expansion is new.
- The same cost arises once per `<include>` inside `<summary>`, `<param>`, `<returns>`, or `<typeparam>` for RH8030, RH8104, RH8106, and RH8111 (read, not measured).
- The cost tests cannot show it: they name a missing file and their compilation has no resolver, so nothing is ever read.

Owners: 1 implementer and test implementer; 2 implementer and test implementer; 3 spec author.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Has the element text, written (`HasWrittenText`, `CountsAsText`) | every node inside the element, at any depth, without the content of an `<include>` | `HasText(XElement)` on what the compiler writes | agree in 20000 random contents, except for finding 2 | finding 2 |
| Prefix of a `cref` (`GetCrefWithoutPrefix`) | written: only `XmlTextAttributeSyntax`; expanded: every `cref` | the compiler's rule for a written prefix | agree, also for `::`, `&#58;:`, `a:b`, and a surrogate pair | ok |
| `StandsForText` "nothing between the tags" | written `Content.Count`; expanded `Nodes().Any()` | each other; white space is kept when reading | agree | ok |
| Which `<include>` is reported | top level, exact name, all comments behind the last separator | `GetDirectTags` for `<summary>` | same | ok |
| RH8030 stays silent for discarded documentation | whole declaration, hand-written parts of a type, unjudged union apart | RH8031 through `IsDocumented` | same | ok |
| RH8101 skips `__arglist` | kind of the identifier token | `@__arglist` stays reported | agree | ok |
| RH8306 leaves out comments and processing instructions | direct children of the summary | RH8306-001 | agree | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What counts as text | `DocumentationText` only (`IsEmpty`, `HasMeaningfulContent`, `HasContent` are gone); RH8304 and the RH8309 fix ask about layout; RH8306 reads words, as its spec states | one owner |
| Which parameter element counts | `XmlDocumentationExpander.GetDescribedNames` | one owner |
| Tag name and namespace | `XmlDocumentationElementOrderingUtilities.GetDocumentationTagName`; `XElement` names for expanded XML | one per representation, justified |
| Reading the compiler's XML | `XmlDocumentationExpander.ParseDocumentation` | one owner |
| Placeholder compilation | `XmlDocumentationExpander.ExpandDocumentation` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationTextTests`: single contents, `VerifyEveryRuleJudgesTextAlike`, `VerifyIncludedSummaryIsJudgedAsWrittenOne` | one verdict per content, for every rule, written and included | a missing or additional marked span | `VerifyRule`, exact spans, LF and CRLF | adequate; misses `cref="@"` (finding 2) |
| `VerifyIncludeInsideAnElement...`, `VerifyIncludeOfMalformedFile...` | an `<include>` counts by what is brought in | the same | `VerifyRule` | adequate for the covered cells |
| `SummaryWithoutTextTests` (11 methods) | every summary without text, its `<include>`, no other location | the same | `VerifyRule` | adequate |
| `ExtensionDeclarationDocumentationTests`, new and changed | keyword, summary, or `<include>`; merged blocks | the same | `VerifyRule` | adequate |
| `DocumentationTagNameTests`, `PartialMemberOpenDocumentationTests`, new and changed | only exact tags and names document | the same | `VerifyRule` | adequate |
| RH8101 and RH8306 tests | `__arglist` and `@__arglist`; comments at every position | the same | `Verify`, LF and CRLF | adequate |
| `DocumentationTextAnalysisCostTests`, nesting and many summaries | linear time | ratio above 20 | `AnalysisCostVerifier` | adequate |
| the same, four tests with `<include>` | linear time | the same | `AnalysisCostVerifier` | weaker than the guarantee: no file is read (finding 1) |

*Visible output is decided* (check 10): the changed expected values follow batches 1 to 3 or rows 7 to 15 of `00-lead.md`; none is undecided. No rule page changes, and the pages of the changed rules stay true.

Requirements of the issue: all addressed, or dropped or adjusted by the answers and decisions 1 and 2. Scope: no edit outside it. Comments: no stale summary, `TODO`, or tracker number in the changed code.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — the guard table; "top level", "lower case", and "nothing between the tags" are conditions of the code and are tested on both sides.
- FC-004 to FC-014, FC-018 to FC-022, FC-025, FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, FC-045, and the matrices for tokens, trivia, ownership, tab width, types, and moves — no changed rule has a code fix, and no formatter phase, unsupported shape, or type reading changes.
- FC-015, FC-016 — the policy table; five rules share one definition.
- FC-024 — partial types, members, and constructors, explicit implementations, unions, and merged extension blocks were traced and are tested.
- FC-027 — nesting, several lines, `///` and `/** */`, and code positions were in the random contents and the fixture.
- FC-031, FC-037 — comments read against the code; no text-only claim is made.
- FC-032 — the focused results postdate the last code change (a7dd052), and the lead built this head.
- FC-033 to FC-035 — expected values derive from the specs; the tables of the change doc were run again here.
- FC-046 apart from finding 1 — nested documentation is read and walked without recursion and in linear time; many attributes on one element are accepted (decision 10).

## Architecture findings
_None._ The structure the skeptic reported, two owners of what counts as text, is gone. Findings 2 and 3 are local to one reading each and need no other structure.

## Hints
1. Decision 16 (`cref` with an unescaped character outside the basic plane): read against `main`, the output is the same there. RH8030 did not report such a summary, since any element counted, and RH8031 reported the keyword, since the compiler writes no documentation.
2. `<see cref="&#x1D49C;:"/>` counts as without text, as SHARED-DOC-010 says ("the first character and a colon"), but the tooltip shows both characters, because the editor counts UTF-16 units. Without the case for a surrogate pair in `GetCrefWithoutPrefix`, code and tooltip would agree. Not worth a round of its own.

## Follow-up candidates
_None._
