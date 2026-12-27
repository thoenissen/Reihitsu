# Run: documented-by-compiler

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1091 (`agent-filed`: goals are proposals) |
| Branch / PR | `claude/festive-brown-nltj4j` / thoenissen/Reihitsu#2511 |
| Lane | behavior change: the issue changes what documentation rules report, so shared requirements change and a change doc is required |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped |

The issue's body and its comments extend it. The comments carry the agent footer, so they are proposals too (`sdd/policy.md`, *Issue intake*); they report maintainer decisions from question rounds of thoenissen/Reihitsu#912, but no change doc records them.

## Intake check (on `main` 09564af)

Fixtures: `intake-fixtures/`, run with `scripts/apply-fix.sh --diagnostics-only <rule> <dir>`. The goal does not hold yet.

| Shape | Today |
|---|---|
| RH8001: summary in a dropped comment, malformed XML, unclosed `<summary>`, `<Summary>`, `<INHERITDOC/>`, `<x:summary>`, `<summary xmlns>` | not reported |
| RH8001: partial type, one documented part, one part without a comment | the part without a comment is reported |
| RH8001: partial type without any documentation, two parts | both parts reported |
| RH8030: empty summary in a dropped comment, `<Summary>`, `<x:summary>`, malformed, unclosed | reported |
| RH8031: summary in a dropped comment, `<Summary>`, malformed | not reported |
| RH8031: summary in a later comment, on another merged block, `<inheritdoc cref>` | reported |
| RH8032/RH8033: `<INHERITDOC/>`, `<x:inheritdoc>`, `<inheritdoc/>` in a dropped comment, `<inheritdoc/>` merged with a malformed block | parameters not reported |
| RH8101, RH8105, RH8108 with `<INHERITDOC/>` | not reported |
| RH8105 with `<RETURNS>` | not reported |
| RH8106, RH8107, RH8202, RH8203, RH8204 with `<RETURNS>`, `<VALUE>`, `<INHERITDOC/>`, `<PlaceHolder/>` | reported |
| RH8201: `<inheritdoc/>` in a later comment | reported |
| RH8102, RH8103, RH8104, RH8106, RH8111, RH8202: element in a later comment | not reported |
| RH8305: `<x:summary>`, `<summary xmlns>` | reported; `<Summary>` not reported |
| RH8306: `<Summary>`, `<summary xmlns>` | reported; a summary in a later comment not reported |
| RH8309: `<Remarks>`, `<x:remarks>` before `<summary>` | reported; the order across two joined comments not reported |

## Maintainer answers

Batch 1 (questions 1 to 3 of 01-spec-author.md), answered "as recommended":

- **1A, malformed XML.** A malformed comment documents nothing: the rules that require documentation report the declaration. The rules that check a single written element keep reporting it, except RH8030, which stays silent. The question as asked had one more row than the handover, on a method `Add(int value)` whose comment is malformed and holds `<param name="value">` and `<returns>`: RH8101 on `value` stays reported, RH8105 is not reported today and becomes reported. It listed as rules that require documentation: RH8001 to RH8029, RH8031 to RH8036, RH8101, RH8105, RH8108; as rules that check a single element: RH8030, RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8204, RH8305, RH8306, RH8309. Both lists complete.
- **2A, comments the compiler ignores.** No rule reports an element of such a comment, wherever it stands, RH8204 included.
- **3A, partial types.** One report per type, on the first part that would be reported if it stood alone; a type is public when any part says so. It holds for RH8001 to RH8010, RH8035, RH8036, and RH8108. List complete.

Batch 2 (labels in *Batch 2 labels*), answered "as recommended", so option A of the chat for all eight:

- **1.** Elements in a later comment, joined over a blank line, are checked like elements of the first. RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201, RH8202, RH8306; complete.
- **2.** RH8309 reports at most once per declaration across its joined comments; no fix for a report in the second comment. This is option B of 02, with the member `Get` of 03.
- **3.** RH8031: `<inheritdoc>`, an included file, a later comment, and another merged block count; two undocumented merged blocks are both reported; an empty summary in a later comment is reported on the element.
- **4.** Of merged extension blocks, only the malformed one is reported by RH8031 to RH8033; the others are judged as if it were not there.
- **5.** RH8204 keeps reporting `<PlaceHolder>` and `<x:placeholder>`. This is option B of 02. An ignored comment stays unreported (answer 2A of batch 1).
- **6.** A partial type with a malformed part is reported on the first malformed part. RH8001 to RH8010, RH8035, RH8036, RH8108; complete.
- **7.** Documentation in a generated part does not count; only hand-written parts document the type. This is option B of 03, N2. An access modifier in a generated part still decides the group. Same rules as 6.
- **8.** The section of 03, N3 is added to `documentation/rules/general-notes.md`.

Batch 3, answered "as recommended":

- **1A.** RH8101 reports the parameter of a primary constructor whose part has `<inheritdoc/>` when another part's XML is malformed, because the compiler discards the documentation of the whole type. Shown next to it, the same under both options: `<param name="a">` on that part (reported today and after), and `<inheritdoc/>` with the malformed comment on one non-partial class (reported after).
- **2A.** Of two merged extension blocks, one with a written `<summary></summary>` and one without a comment, RH8031 reports only the empty element. When the second block has a summary with text, the empty element is still reported.

Batch 4, answered "as recommended":

- **1B.** Malformed XML in a generated part of a partial type changes nothing for RH8101: the parameter of the primary constructor is judged as if that part's comments were not malformed-and-discarding. With the generated part `/// <remarks>a & b</remarks>`, `[GeneratedCode("Generator", "1.0")] public partial class Second { }`, the hand-written `/// <summary>Second</summary>`, `/// <param name="a">A</param>`, `public partial class Second(int a) : Base(a) { }` is not reported (reported on `main` and on the branch until now), and the same type with `/// <inheritdoc/>` on the hand-written part is not reported (as on `main`; reported on the branch until now). The rows are complete. What a well-formed generated part describes was not asked and keeps its output.
- **2A.** The last sentence of the section *Documentation comments the compiler ignores* in `documentation/rules/general-notes.md` becomes: "A declaration without any other documentation is then reported as undocumented. When the XML of one comment is not well-formed, the other comments of the declaration do not count either."

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue asks that partial methods, properties, indexers, events, and constructors are decided on merged documentation, and that the defining part of a partial constructor is checked | Dropped from the run; SHARED-DOC-022, SHARED-DIAG-004, and SHARED-DIAG-013 stay as they are. The PR states the difference | `sdd/changes/2026-12/partial-member-part-documentation.md` (thoenissen/Reihitsu#2458), later than the issue, records the maintainer's answers that each part is judged by its own comment and that a partial constructor keeps its result. Partial types are not covered by it and stay in the run | An accepted change doc's `Decisions` section decides the outputs; they do not change | this commit |
| 2 | Shape questions | Take the open part of thoenissen/Reihitsu#1092 (the group of a partial type comes from all its parts) into the run | Yes, with the sentences about parts on the pages RH8001 to RH8016; the PR says `Refs #1092` | One report per type needs one group per type, and SHARED-DIAG-004 already judges by the type's accessibility | Its output is shown in question 3 and decided there | the draft |
| 3 | Shape questions | `<Param>`/`<Typeparam>` as the description of a parameter; `<Code>`/`<Example>` protecting their content | As the spec author proposes in 01: the first stays with thoenissen/Reihitsu#1449, the second is unchanged | #1449 owns the binding of parameters; RH8107-003 decides the second | No output changes | none |
| 4 | Draft | A well-formed comment next to a malformed one of the same declaration also documents nothing | Yes, answered pattern of 1A; goes under the PR's Review notes with input and output | 1A's reason: the compiler writes no documentation for such a declaration; one malformed comment discards the whole entry | Decided by the pattern of answer 1A | 6648753 |
| 5 | Draft | RH8108 on a partial type with several type parameters | Answer 3A per type parameter; goes under the PR's Review notes | Each type parameter is its own finding; 3A's reason is one finding per missing description | Decided by the pattern of answer 3A | 6648753 |
| 6 | After skeptic | Question 1 of 02: documentation that stands only above an ordinary comment | It documents nothing (option A); goes under the PR's Review notes with input and output | Reason of answer 2A: such a comment never reaches the generated documentation; 1A: what the compiler does not write documents nothing | Decided by the pattern of answers 1A and 2A | amendment |
| 7 | After skeptic | Question 7 of 02: RH8107/RH8202 fix whose removal would bring an ignored comment back into use | Withhold the fix; the condition states the cause (03, Internal choices 2); Review notes name the class | `sdd/policy.md`, Code-fix coverage: rare input class | Withholding for a rare class is not in question | amendment |
| 8 | After skeptic | Internal choices 1 to 8 of 03 | Adopt all as recommended; 4 and 7 follow the answers to batch 2. RH8101 on a partial type keeps its output | They remove contradictions with accepted requirements and add missing rows | No output beyond the listed answers; the nested rows (5) are decided by documentation-tag-casing.md | amendment |
| 9 | After skeptic | Architecture findings of 03: several owners of "which comments count" and of the exact tag-name comparison | Change the structure in this run: one owner each, `DocumentingCommentUtilities` for the first; the case-insensitive comparison stays for SHARED-DOC-019 and sample tags | The run changes every copy anyway, and a narrow fix would add more | Structure only; analysis code, so outside escalation 9 | implementation |
| 10 | After skeptic | RH8309 across joined comments fixed in one application (issue goal) | Dropped | RH8309-007 withholds the fix for a later comment; formatting joins the comments first | Unchanged requirement decides it | none |
| 11 | Amendment | A part marked `[GeneratedCode]` counts as generated for answer 7 of batch 2 | Yes; goes under the PR's Review notes with input and output | SHARED-DIAG-001 counts it as generated code, and the answer's reason (nobody documented the class) is the same | Decided by the pattern of answer 7 | e6991b4 |
| 12 | Amendment | The rule pages RH8001 to RH8010, RH8035, RH8036 say the summary can be on any part | Say that it is a hand-written part | Answer 7 of batch 2 | Decided by answer 7 | next commit |
| 13 | Amendment | `squad/deferred/documentation-element-in-second-comment-unreported.md` | The lead deletes it with the run's note | Answered by answer 1 of batch 2 | Internal | publishing |
| 14 | Amendment | Continue the third spec author twice for one-sentence corrections although its context growth (227 thousand) is above the warm limit | Yes, a departure from the continue-or-fresh table | Its cache was warm and each correction is one paragraph; a fresh agent would read the whole draft again | Process only | none |
| 15 | Tests | Helper tests of 05 (item 3) when the implementer's one owner replaces the helper | The implementer reports it; the test implementer moves the test to the owner with the same inputs | Decision 9 changes that structure | Internal helper | when it arises |
| 16 | Implementation | Disputed rows 1 to 3 of 06 | All three disputes hold. The spec author adds the RH8020 marks to the example of SHARED-DOC-022; the test implementer corrects row 1 with it, gives row 2 the partial example, and repairs the replacement of row 3 | Decision 6 and SHARED-DOC-005; SHARED-DOC-002; SHARED-DIAG-013 | Decided by answers and requirements | repair |
| 17 | Implementation | RH8030 on an empty summary of a part whose other hand-written part is malformed | Silent; RH8030-001 states it, a test pins it, the PR's Review notes show it | Reason of 1A and decision 4: the documentation is discarded and the missing summary is already reported | Decided by the pattern of answer 1A | repair |
| 18 | Implementation | Test-only code: `HasTag(documentationComment, ...)` and the model-free branch of `HasRequiredDocumentation` | The test implementer moves the tests, then the implementer removes the code | Dead production code | Internal | repair |
| 19 | Tests | RH8030 on an empty summary of a partial union with a parameter element, next to a malformed part (08) | Output stays as on `main`, reported. RH8030-001 names this union as not covered by the statement of decision 17; the failing test goes | Decision 17 rests on the type being reported as undocumented. SHARED-DOC-019 leaves such a union unjudged, so silence would hide the problem | The output does not change against `main` | repair |
| 20 | Merge of `main` (46e2083) | SHARED-DOC-023 is taken by thoenissen/Reihitsu#2513, which also adds an owner for "is this element in an XML namespace" | The run's SHARED-DOC-023 to SHARED-DOC-027 become SHARED-DOC-024 to SHARED-DOC-028, in the same order, in specs, ledger, change doc, tests, and source comments; handovers up to 11 keep the old numbers. The run's requirement on tag names refers to `main`'s SHARED-DOC-023 for the namespace instead of stating it again. In the code, `DocumentationCommentUtilities` of `main` is the one owner of the element name and the namespace, `IsSummaryElement` stays for RH8305 and the formatter; the run's copies in `XmlDocumentationElementOrderingUtilities` go | A merged ID is immutable; decision 9 asks for one owner | Both sides' outputs are kept | merge commit |
| 21 | Batch 4 | RH8101 on a parameter whose only description, or `<inheritdoc/>`, stands inside the malformed generated comment itself (16) | Reported (option A of 16): the malformed generated comments are left out, all other comments are read. RH8101-001 keeps the case uncovered | Answer 1A of batch 1: a malformed comment documents nothing; answer 1B lets that comment not spoil the others, it does not make it count | The output does not change against `main` | implementer (18) |
| 22 | Audit 22, findings 1 and 2, and its architecture finding | The guard of the RH8107/RH8202 fix predicts the text a removal leaves, and misses an input where the fix takes the summary out of the documentation | The prediction goes. The fix is withheld when the declaration's leading trivia holds more than one documentation comment and one of them does not document the declaration (`GetDocumentingComments` does not return it) or is a `/** */` comment. In every other case, `///` comments that only white space separates included, it is offered. The diagnostic stays. Replaces the condition of decision 7. Review notes: one Before/After example of a fix that `main` offers and the PR withholds | `sdd/policy.md`, *Special cases do not grow the source* and Code-fix coverage: rare input class (03 found none in its corpus) | Which elements are reported does not change; withholding a fix for a rare class is not in question | repair round 1 |
| 23 | Audit 22, finding 3 | Group of a partial type is computed again for every part | Compute it once per type in `PartialTypeDocumentation.Create`. No cost test: Roslyn's own calls are not linear on this input | FC-046 | No output changes | repair round 1 |
| 24 | Audit 22, finding 4 | SHARED-DOC-026 and SHARED-DOC-019 contradict each other for a union whose generated part holds a parameter element | SHARED-DOC-026 excepts a union that SHARED-DOC-019 leaves unjudged; add the auditor's input as a test | Decision 19 | The output equals `main` | repair round 1 |
| 25 | Spec 23, open choice | RH8107/RH8202 fix on `///<returns>Nothing</returns>/`: a `/` or `*` directly behind an element directly behind the comment opener leaves `////` | Decision 22 stays as it is: no further condition, SHARED-DOC-028 unchanged. The case goes to the deferred register | *Special cases do not grow the source*: no corpus hit in `src/`, and `main` has the same defect without blank lines | A stray character behind a closing tag; no text is lost, the comment stops being documentation | register |
| 26 | Implementer 25, timing after decision 23 | RH8002 on 8,000 parts of one type: 5.8 s before, 4.3 s after, 3.0 s cold and 2.3 s warm on `main`; at 1,000 parts the change is within the noise | Accepted, no further change | The repeated scan is gone; by reading, the rest is one Roslyn symbol lookup for each part. Thousands of parts of one type are not a supported size to optimize for | No output changes | auditor (28) |
| 27 | Spec check 27, note on decision 25 | Decision 25 defers a fix that takes a summary out of the documentation, on an input the run newly reports; `squad/maintainer.md`, escalation 2, does not allow that, and the repair is cheap | Decision 25 is withdrawn, with its register entry. SHARED-DOC-028 gets a second, independent condition: the RH8107/RH8202 fix is also withheld when the first character behind the element on its line, spaces and tabs left out, is a `/` or a `*`, unless that `*` starts the `*/` that ends the comment. What stands in front of the element does not matter, so that Fix All on adjacent elements is covered. Spaces count as nothing because the removal takes them with the element | Code-fix coverage: rare input class, a check on the cause | Withholding a fix for a rare class is not in question; the diagnostic stays | repair round 1 |
| 28 | Spec check 27, finding 1 and notes | SHARED-DOC-026 says nothing is reported for an unjudged union; RH8030 reports its empty summary | Name the rules, as 27 suggests; qualify the sentence of entry 6 the second note names. The third note predates the round: also corrected when one clause does it | Text only | Text only | repair round 1 |
| 29 | `main` moved after the passing audit (cf0b97b, thoenissen/Reihitsu#2519) | It changes RH8402 only; the one common file is `requirement-ids.txt`, merged without a conflict | Merged, no second audit; the validator runs on the merged tree | `squad/lead.md`, section 6: overlap only in independent entries of the ledger | No common code, spec text, or test | merge commit |

Correction to decision 22, from 23: `main` offers no fix for an element below `// Note`; the one class that loses a fix is `Resume` in entry 6 of the change doc (element in the first of several joined comments, one of them a `/** */` comment). The Review notes use `Resume`. Since decision 27 a second class loses a fix, `Run` in entry 11 (28): the Review notes show both.

## Follow-up candidates

- **issue** — The RH8204 fix unwraps `<placeholder>` without checking the characters around it: `///<placeholder>/ text</placeholder>` becomes `//// text`, `/**<placeholder></placeholder>*/` becomes `/***/`, so a summary above it no longer documents the member (31-auditor.md, full input there). Exists on `main`. It turns a documentation comment into an ordinary one, which is the damage decision 27 repaired for RH8107 and RH8202; no corpus hit in `src/`, Scruffy not searched. SHARED-DOC-028 holds the condition of those two fixes.



- RH8203 on `<inheritdoc/>` of a partial type whose base list is on another part (01-spec-author.md) — undecided; corpus hit in Scruffy not searched

- RH8203 reports twice on a partial type (02-spec-author.md) — undecided

- RH8203 reports the name of a hand-written part when only a generated part carries `<inheritdoc/>` and the type has no base list (04-spec-author.md); exists on `main`, damages no code, no corpus hit named — register
- The two RH8203 candidates above: skeptic found no corpus hit in `src/` or Scruffy, no damage — register

## Watch

thoenissen/Reihitsu#2513 (#1355, another session) changes the formatter's tag matching; shared code `XmlDocumentationElementOrderingUtilities`.

## State

Last step finished: spec author's shape questions (01). Full draft 02 written (6648753), on option A of seven open output questions. Skeptic 03 done. Batch 2 asked in chat, numbered: 1 = Q2 of 02; 2 = Q3 (03 recommends B); 3 = Q4 with option C of 03; 4 = Q5; 5 = Q6 (03 recommends B, asked with "keep reporting" as option A); 6 = N1; 7 = N2 ("does not count" asked as option A); 8 = N3. Labels in the chat are given in *Batch 2 labels*. Batch 2 is answered. Amendment 04 done (e6991b4), change doc Accepted. Tests 05 done (4201f13). Implementation 06 done (57b990d). Batch 3 asked: 1 = RH8101 on a primary constructor whose part has `<inheritdoc/>` and whose other part is malformed (A reported, B as today); 2 = RH8031 on two merged blocks, one with a written empty summary (A only the empty element, B also the other block's `extension`, as today). Batch 3 is answered, 1A and 2A: the code already does both. Spec update 07 done (f5cf4aa). Output question asked in batch 4: RH8101 when the malformed other part is generated code (07-spec-author.md; A reported, as the branch does; B not reported). Tests 08 (d33fe9a) and spec 09 (9f93363) done, all green. Implementer 10 done (d2e071d). Cleaner 11 done (ee0b382). Merge of main (46e2083) committed as 6e8fed2 (12, 13, 14); requirement numbers are SHARED-DOC-024 to -028 now. No second cleaner: 14 checked the format of the merged files, the lead ran the Release build. Spec checker 15: consistent. Batch 4 asked before the audit: 1 = RH8101 with a malformed generated part (A reported, as the branch does; B not reported, recommended by the lead because SHARED-DOC-026 lets a generated part's malformed XML change nothing for the other rules); 2 = last sentence of the new general-notes section (A corrected sentence, recommended; B as approved). Batch 4 is answered, 1B and 2A. Spec 16 done (fe2babc). 17 and 18 done (a2d9410); second merge of main (2803b10) committed as 2f7afd4 (19, 20). 21 done (9f8ae35), Release build green. Audit 22 of 9a0bdef: findings (1 high, 2 medium, 1 low), all classified same requirement or PR-introduced, all accepted. REPAIR ROUND 1 of 3: decisions 22 to 24. Spec 23 (8001602), tests 24 (3a9fc44), and code 25 (0df1f9a) done. Cleaner 26 clean, spec check 27: one text finding. Spec 28 (46315e0), tests 29, code 30 (df32a1a) done, Release build green. Audit 31 of c636065: pass, text cleanup (AUDITED SHA c636065). Spec author 32 done, text-only proof PASS. main cf0b97b merged. Next: issue manager 33 (running), validator 34 (running), publish. Decisions 27 and 28 go to spec author (28) and test implementer (29) at the same time, implementer (30), then the auditor (31, repair only, 9a0bdef..HEAD). Order until then was: spec author (23) and test implementer (24) at the same time, implementer (25), cleaner (26), spec checker (27), auditor (28, repair only), validator.

## Batch 2 labels

| Chat | Option A | Option B | Option C |
|---|---|---|---|
| 1 | elements in a later comment are checked | as today | - |
| 2 | RH8309 at most once per declaration (B of 02/03) | once per comment (A of 02/03) | as today |
| 3 | A of 02 | as today | as A, but of two undocumented merged blocks only the first is reported |
| 4 | only the malformed block (A of 02) | every block (B of 02) | - |
| 5 | `<PlaceHolder>` stays reported (B of 02) | not reported (A of 02) | - |
| 6 | report on the malformed part (A of 03 N1) | on the first part (B of N1) | - |
| 7 | generated documentation does not count (B of 03 N2) | it counts (A of N2) | - |
| 8 | new section in general-notes.md (A of 03 N3) | no change | - |
