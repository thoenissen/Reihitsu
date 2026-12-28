# documentation-as-bound-and-rendered

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1449 (`agent-filed`: goals are proposals) |
| Pull request | #2524 (draft), branch `claude/awesome-fermat-m9h5v8` |
| Lane | behavior-change: the issue asks for changed verdicts of analyzer rules, and its specs state today's reading |
| Roles | all roles of the lane; none skipped |

## Intake check

Run on `main` (d8b2b03) with `scripts/apply-fix.sh --diagnostics-only`, LF arm, one method or class per shape. Shapes of the issue not listed here were not run.

| Shape | Rule | Today on `main` | Issue's goal |
|---|---|---|---|
| `<PARAM name="value">`, `<x:param xmlns:x="urn:x" name="value">` on `M(int value)` | RH8101 | not reported | reported |
| `<TYPEPARAM name="T">` on `M<T>()` | RH8108 | not reported | reported |
| `name=" value "`, `name="va&#x200B;lue"` | RH8101 | reported | not reported |
| only `<param name="value">` on `this[int index] { get; set; }` | RH8102 | reported | not reported; SHARED-DOC-021 (accepted later than the issue) makes its position count |
| `__arglist` | RH8101 | reported | not reported |
| `<param>` / `<returns>` holding only `&#x200B;` | RH8104, RH8106 | not reported | reported |
| `<summary>` holding only `<para/>`, an XML comment, CDATA, `<c></c>`, `<?pi ?>`, `&#x200B;`, `&#x7F;` | RH8030 | not reported | reported |
| `<see cref="..."/>`, `&#x3164;` | RH8030 | not reported | not reported (holds) |
| `<remarks>`, blank line, `<summary></summary>` on a class | RH8030 | not reported | reported |
| empty summary first, text second, in one comment on a class | RH8030 | reported; the reverse order is not | not reported (suggested) |
| empty summary first, text second, on `extension` | RH8031 | reported; the reverse order is not | one verdict for both orders |
| `<summary></summary>` on `void IDisposable.Dispose()` | RH8030 | not reported | reported |
| `Gets<!-- c -->value` | RH8306 | not run on a property | not reported |

The issue names recorded decisions in #1127, #1129, #1130, #1199, #1311. Those comments carry the agent footer, so they are proposals (`sdd/policy.md`, *Issue intake*), not maintainer answers. Accepted change docs under `sdd/changes/` are decided.

## Maintainer answers

Batch 1, answered by the maintainer with "as recommended": option A for all seven. The inputs and options of 1 to 5 are in `01-spec-author.md`, *Output questions*.

1. RH8101, RH8108, RH8032, RH8033: only `<param>` and `<typeparam>` in lower case and without a namespace count.
2. The same four rules: a `name` that is not exactly the parameter's name stays reported, as today. This departs from the issue.
3. RH8030, RH8031, RH8104, RH8106, RH8111: `A` to `H` count as without text; a CDATA section with text, and `J` to `N`, count as text. The CDATA part departs from the issue.
4. RH8030, RH8031: every empty summary is reported, whatever other summaries there are. This departs from the issue's suggestion.
5. RH8306: only XML comments and processing instructions disappear; `E` to `H` stay unreported.
6. RH8030: `<summary></summary>` on an explicit interface implementation (`void System.IDisposable.Dispose()`) is reported; one without a documentation comment stays unreported.
7. RH8101: `__arglist` is not reported.

Batch 2, answered by the maintainer with "as recommended": option A for all three.

1. RH8031: an empty summary that an `<include>` brings in is reported on the `<include>` element, in all rows of question 1 of `03-skeptic.md`; the second `extension(long)` block is then not reported.
2. RH8030, RH8031, RH8104, RH8106, RH8111: `<a>` with an address counts as text like `<see>` (question 2 of `03-skeptic.md`); `<a href="..."> </a>`, `<a/>`, and `<img src="..."/>` do not.
3. The same rules: `<see>`, `<seealso>`, `<paramref>`, `<typeparamref>`, `<inheritdoc>`, `<include>`, and `<a>` stand for text only when written in lower case. `<summary><SEE cref="A"/></summary>` and `<summary><Include file='docs.xml' path='doc/words/*'/></summary>` are reported by RH8030, besides RH8205.

Batch 3, answered by the maintainer with "as recommended": option A.

1. RH8030, RH8031, RH8104, RH8106, RH8111: `<paramref>` and `<typeparamref>` with a `cref` that names nothing (`cref=""`, `cref="T:"`) are no text and are reported, although the tooltip shows `!:` or `T:`, because these name nothing. `<paramref cref="T:System.String"/>` and `<paramref name="value"/>` stay unreported. The lists of rules and tags are complete.

Batch 4, answered by the maintainer with "as recommended": option A.

1. A part of a partial type that lies inside a part marked `[GeneratedCode]` counts as generated, like a part in a generated file: its documentation does not count, malformed XML in it changes nothing (for RH8101 too), and the report stands on the hand-written part. This holds for the rules that require a type to be documented (RH8001 to RH8010) and for RH8108; the list is complete. Input and outputs:

   ```csharp
   using System.CodeDom.Compiler;

   [GeneratedCode("Generator", "1.0")]
   public partial class Outer
   {
       /// <summary>Text</summary>
       public partial class Generic<T> { }       // 1

       /// <summary>Text</summary>
       public partial class Documented { }       // 2

       public partial class Undocumented { }     // 3
   }

   /// <summary>Outer</summary>
   public partial class Outer
   {
       /// <summary>Text</summary>
       public partial class Generic<T> { }       // 4

       public partial class Documented { }       // 5

       public partial class Undocumented { }     // 6
   }
   ```

   `main`: RH8108 on `T` in 1; `Documented` not reported; RH8001 on 3. After: RH8108 on `T` in 4; RH8001 on 5; RH8001 on 6.

Batch 5, answered by the maintainer: option A for both, and no further questions in this run — the recommended option holds for every output question still to come.

1. RH8035 and RH8036: batch 4 holds for unions as for classes (question 1 of `29-spec-author.md`).
2. RH8030: malformed XML in a part inside a marked part changes nothing, so the empty summary of the hand-written part is reported (question 2 of `29-spec-author.md`).

For later output questions of this run: the lead takes the recommended option, records it here as taken under this answer, and lists it in the PR.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Goal: a lone `<param name="value">` on an indexer with a setter is not reported by RH8102 | Dropped; it stays reported | SHARED-DOC-021 makes the position count and is later than the issue | An unchanged requirement demands the output | - |
| 2 | spec author | Goal: RH8202 on explicit implementations | No change needed | RH8202-001 with SHARED-DOC-020 already reports them | The output does not change | - |
| 3 | skeptic | Architecture finding: `DocumentationAnalysisUtilities` and `ExtensionDocumentation` both decide whether an element has text | One owner for the definition, used by both representations, built in this run | Changing only one makes the two disagree; the run rewrites both anyway | Internal structure; the outputs are the specified ones | - |
| 4 | skeptic | *Internal choices* 1: an `<include>` the compiler leaves in place | State the cause as recommended; `<include file='missing.xml' path='doc/words/*'>Text</include>` counts as text | Answer 3: every other element counts by the text inside it | Follows answer 3; list it in the PR | - |
| 5 | skeptic | *Internal choices* 3: malformed documentation on an explicit implementation | Keep the output, correct the reason, add the example | SHARED-DOC-025 decides it | An unchanged requirement demands the output | - |
| 6 | skeptic | *Internal choices* 4: "a character" | A Unicode code point | The category of one UTF-16 unit is wrong for `&#xE0001;` | Follows answer 3 | - |
| 7 | spec author | `<see cref="A"> </see>` and `<see langword=""/>` count as no text; `Ge<!-- c -->ts value` is reported by RH8306 | As drafted | Answer 3's reason (the tooltip shows nothing) and answer 5 (a comment disappears) | Answered patterns; list them in the PR | - |
| 8 | spec author | `<a>` counts for any attribute with a value, so `<a name="top"/>` has text | As drafted | The tooltip shows `top`, the reason of batch 2 answer 2 | Answered pattern; list it in the PR | 95b620c |
| 9 | spec author | A top-level `<Include>` that brings in an empty summary leaves RH8031 on the `extension` keyword | As drafted | It is today's output, and batch 2 answer 3 gives `<Include>` no standing as an include | The output does not change | 95b620c |
| 10 | implementer | The parse that replaces `XElement.Parse` costs the square of the number of attributes on one element (98 ms at 8000) | Accepted | It removes a quadratic cost in the nesting depth that this run brought to RH8030; 10 attributes cost the same as before, and avoiding it needs a wrapper type | No output changes | ac8c161 |
| 11 | implementer | `BaseExtensionDepth` of 250 and its comment | The test implementer raises it to 1000 and corrects the comment | The comment names a wrong cause, and the depth hid the defect | Test only | b23fb5c |
| 12 | spec checker | A top-level `<Include>` that brings in `<summary><para/></summary>` or `<summary>&#x200B;</summary>` on an extension block: RH8031 on `extension`, not reported on `main` | As implemented; the change doc lists it. Corrects row 9, whose "the output does not change" holds for `<summary></summary>` only | Batch 1 answer 3: such content is no text, for RH8031 too; the location is the one of `<summary></summary>` today | Answered pattern; list it in the PR | - |
| 13 | test implementer | `<see cref=""/>` in an included file, for which the compiler writes `cref="!:"` | No text, so reported like the written `<see cref=""/>`; an unresolved `cref="!:Nope"` stays text. Code, spec, and test change | Batch 1 answer 3's reason: the tooltip formatter gives an empty text for `<see cref="!:"/>` and `Nope` for `!:Nope` (run by the lead, SDK 11.0.101) | Answered pattern; list it in the PR | - |
| 14 | test implementer | `<see xmlns:x="urn:x"/>` | Text, so not reported, as implemented; spec and test state it. `<see xmlns="urn:x"/>` is reported (SHARED-DOC-023), `<see xmlns=""/>` too (empty value) | The same reason: the formatter gives `urn:x` for the first and an empty text for the last (run) | Answered pattern; list it in the PR | - |
| 15 | spec author | Row 13 stated by its cause: the prefix of a `cref` is no text, so a written `<see cref="T:"/>` is reported too | As drafted | The tooltip is empty for the same reason | Answered pattern; list it in the PR | 4637310 |
| 16 | implementer | A `cref` with an unescaped character outside the basic plane, for which the compiler writes no documentation (`13-implementer.md`) | Not a candidate | A declaration without generated documentation counts as undocumented (SHARED-DOC-025); this run does not decide the case | This run does not change it on purpose; the auditor may check it against `main` | - |
| 17 | test implementer | A part of a partial type marked `[GeneratedCode]`: the run added reports there (`21-test-implementer.md`) | RH8030, RH8104, and RH8111 report nothing about text on a marked part, the elements written there included | SHARED-DIAG-001 and SHARED-DOC-026 demand no report. `main` already reports a written `<summary></summary>` there; for these three rules that goes as an adjacent fix, since the check is the same and `PartialTypeDocumentation` already knows such a part. If it is not a few lines, only the reports the run added go | An unchanged requirement demands the output | - |
| 18 | implementer | Row 17 reaches everything inside a marked part, and RH8031 and RH8106 (f61d00e) | Accepted; the tests and the change doc follow | One check by the cause; SHARED-DIAG-001 forbids every report there, and the run had added reports on members and nested types too | An unchanged requirement demands the output; name it in the PR as an adjacent fix | f61d00e |
| 19 | spec checker | RH8032, RH8033, RH8101, RH8108, and RH8306 report inside a marked part, also what this run newly reports (`26-spec-checker.md`) | They report nothing there either, and neither does RH8031 on the `extension` keyword (`28-spec-author.md`), through the same condition (`PartialTypeDocumentation.IsInMarkedPart`); what `main` reports there goes too. With rows 17 and 18 this holds for all ten rules the run changes. Every other rule keeps the known deviation (register) | SHARED-DIAG-001 forbids every report there; one condition per rule. A repair for all rules belongs in the base class and is outside the run | An unchanged requirement demands the output; name it in the PR | - |
| 20 | implementer | The Release build fails with RH2111: `PartialTypeDocumentationTests` has 3292 lines of code, the limit is 3000; the once-per-type lookup has no cost test; RH8306 on many parts and RH8031 on many extension declarations exceed the cost bound, `main` not measured (`33-implementer.md`) | The tests of parts marked as generated move unchanged into a class of their own; a cost test is added; both growing shapes are measured on `main` and the branch. Growth the run adds is repaired, growth `main` has is left | The run repairs only what it causes | Internal | - |
| 21 | spec checker | A hand-written extension block without a summary, merged with one in a marked part whose `<include>` brings in an empty summary, loses its RH8031; the change doc does not say so (`36-spec-checker.md`) | Output stays; the change doc lists it | RH8031-001: a summary on a merged declaration counts, with or without text and written or included; `main` already behaves so for a written one | An unchanged pattern decides it, and the maintainer's answer to batch 5 covers what is left; name it in the PR | - |
| 22 | implementer | RH8310, new on `main`, reports in a marked part of a partial type (`38-implementer.md`) | Left as `main` has it; one more sighting for the register entry of row 19 | The run repairs only the rules it changes; the repair for every rule belongs in the base class | Internal: `main`'s output is unchanged | register |
| 23 | auditor | #4 two tests missing, #5 a sentence of the change doc, #6 a deferred entry this run has done (`40-auditor.md`) | #4 and #5 are repaired; #6: the lead deletes `squad/deferred/param-name-matching-copies.md` with the register changes at publishing | No production code changes, so the repair audit covers tests and text | Internal | - |
| 24 | auditor | RH8030 now reports a summary whose `<include>` element stays in place and keeps a `*` at the start of a line; `main` does not, and SHARED-DOC-010 leaves the output open (`45-auditor.md`) | Keep the new output | A line start is no text | Taken as the recommended option under the maintainer's answer to batch 5; list it in the PR | - |

## Follow-up candidates

- A summary or `<param>` that a top-level `<Include>`, in this casing, brings in counts for the rules that require one (`04-spec-author.md`); no corpus hit, no damage to user code: `register`.
- `[GeneratedCode]` on a part of a partial type does not keep other rules from reporting: a further sighting for `squad/deferred/generated-code-attribute-partial-type-local-function.md` (`21-test-implementer.md`): `register`.

## State

Full draft written (`02-spec-author.md`, 9da5f1c); change doc still `Draft`. Skeptic done (`03-skeptic.md`, fea0619). Batch 2 answered; nothing is open.

Specs amended and change doc accepted (95b620c, `04-spec-author.md`). Tests written (cde3729, `05-test-implementer.md`). Implemented (39b8a12, `06-implementer.md`, +404/-141 production lines, one new internal type `DocumentationText`, decision 3 done). Cleaned (6c79d6d, `07-cleaner.md`). The cost finding is fixed in production code (ac8c161, `08-implementer.md`).

Decision 11 done (b23fb5c, `09-test-implementer.md`). For the run's note: `timing.log` also holds that role's runs in a temporary clone, some failing on purpose; leave them out.

Spec check done (9e3a405, `10-spec-checker.md`): one finding, decided in row 12. The two inputs once kept for a third batch are decided in rows 13 and 14; there is no third batch. `main` merged up to efa8bef.

Rows 12 to 15 are in the specs (4637310, `11-spec-author.md`). Tests written (527e7f1, `12-test-implementer.md`; 20 red, all rows 13 and 15). Rows 13 and 15 implemented (a7dd052, `13-implementer.md`; +560/-141 production lines in the run). For the note: leave out that role's two temporary runs in `timing.log`. Cleaned again (4fc2a54, `14-cleaner.md`). Second spec check done (695d889, `15-spec-checker.md`): one finding.

Batch 3 answered (A); nothing is open. The specs carry the answer (fb1cc58, `16-spec-author.md`; leave its one run in a clone of `main` out of the note). 

Audited SHA: 3a54937 (`17-auditor.md`, be8be4b): findings, two medium and one low, no output question, no architecture finding.

Repair round 1 of at most 3. Worklist:

1. Medium: RH8030 re-reads the included file for every declaration with a top-level `<include>` (PR-introduced): test implementer (a cost test whose included file exists and grows), then implementer.
2. Medium: `<see cref="@"/>` and `cref="@@"` are reported against SHARED-DOC-010 (PR-introduced): test implementer, then implementer.
3. Low: two shapes of an `<include>` inside a judged element (same requirement): spec author states them as not covered by SHARED-DOC-010.

Handovers: `18-spec-author.md`, `19-test-implementer.md`, `20-implementer.md`, `21-cleaner.md`, `22-spec-checker.md`, `23-auditor.md` (the repair only). Then the validator and publishing.

Item 3 done (d041433, 325686f, `18-spec-author.md`). To verify in the repair audit: the text says the compiler keeps a line-start `*` in an `<include>` it leaves in place, also a single one when the comment's lines do not all start alike; the single-`*` part was not checked by the spec author.

Tests of items 1 and 2 done (839139e, 29bc6cd, `19-test-implementer.md`; 27 red). Item 1 is pinned by a count of file reads instead of a growth ratio, because the compiler's own reading grows the same way: accepted. For the note: leave out that role's failed scratch build, its first `timing.log` line of 2026-12-28. Next step: implementer (`20-implementer.md`).

Items 1 and 2 repaired (9893431, `20-implementer.md`; the run is +681/-145 production lines). For the note: one build of that role failed on a compile error. Decided: the three guards of the faster path that no test pins (`20-implementer.md`, *Disputed tests or scope*) get tests in this round. Next step: test implementer (`21-test-implementer.md`), cleaner (`22-cleaner.md`), spec checker (`23-spec-checker.md`), auditor on the repair (`24-auditor.md`).

Guards 1 and 2 are pinned (91deb5d, ccb3e1f, `21-test-implementer.md`). Row 17 decides guard 3: the same test implementer continues with its tests, then the implementer (`22-implementer.md`), cleaner (`23-cleaner.md`), spec checker (`24-spec-checker.md`), auditor on the repair (`25-auditor.md`).

Tests of row 17 done (b667207, db4f24a; 8 red). Next step: implementer (`22-implementer.md`). Members and nested types inside a marked part were not examined; the implementer states what the rules do there.

Row 17 implemented (f61d00e, 10803a4, `22-implementer.md`; the run is +734/-155 production lines). Next step, in parallel: test implementer for members, nested types, and extension declarations inside a marked part, and for RH8031 and RH8106 there (`23-test-implementer.md`); spec author for the change doc entry of rows 17 and 18 (`24-spec-author.md`, no build). Then cleaner (`25-cleaner.md`), spec checker (`26-spec-checker.md`), auditor on the repair since 3a54937 (`27-auditor.md`).

Change doc entry 7 written (f87ff79, `24-spec-author.md`), its example neither compiled nor run; the running test implementer pins it and checks its *Before* on `main` (`23-test-implementer.md`).

Tests inside marked parts done (f239aaf, 78fee67, `23-test-implementer.md`); entry 7 of the change doc confirmed on `main` and on the branch. Next step: cleaner (`25-cleaner.md`), spec checker (`26-spec-checker.md`), auditor on the repair since 3a54937 (`27-auditor.md`).

Cleaned (ca0ac26, `25-cleaner.md`). Next step: spec checker (`26-spec-checker.md`).

Spec check done (0b84865, `26-spec-checker.md`): one finding, decided in row 19. Next step, in parallel: tests (`27-test-implementer.md`) and change doc (`28-spec-author.md`, no build); then implementer (`29-implementer.md`), cleaner (`30-cleaner.md`), spec checker (`31-spec-checker.md`), auditor on the repair since 3a54937 (`32-auditor.md`).

Change doc written (2a5a2cb, `28-spec-author.md`), its second example of entry 7 not run; the running test implementer takes that example and the RH8031 keyword cases too.

Tests of row 19 done (00db214, 131437f, `27-test-implementer.md`; 51 red; entry 7 confirmed on `main`). Batch 4 answered (A). Next step, in parallel: spec author for SHARED-DOC-026 and the change doc (`29-spec-author.md`, no build) and tests (`30-test-implementer.md`); then implementer for row 19 and batch 4 (`31-implementer.md`), cleaner (`32-cleaner.md`), spec checker (`33-spec-checker.md`), auditor on the repair since 3a54937 (`34-auditor.md`).

Batch 4 specified (eb2ed8f, `29-spec-author.md`) and tested (e728dcd, fce8e8c, `30-test-implementer.md`; 79 red with row 19; *Before* of entry 8 confirmed on `main`).

Batch 5 answered (A, A). Next step, in parallel: spec author (`31-spec-author.md`, no build) and tests (`32-test-implementer.md`); then implementer for row 19 and batches 4 and 5 (`33-implementer.md`), cleaner (`34-cleaner.md`), spec checker (`35-spec-checker.md`), auditor on the repair since 3a54937 (`36-auditor.md`).

Batch 5 specified (2e97539, `31-spec-author.md`); its new examples are not run, and the running test implementer takes them too.

Batch 5 tested (6f7dfb8, `32-test-implementer.md`; 96 red in all; every new example confirmed). Implementer running (`33-implementer.md`).

Row 19 and batches 4 and 5 implemented (b31eac7, e4629a6, `33-implementer.md`; all red tests green). Next step: tests of row 20 (`34-test-implementer.md`), then cleaner (`35-cleaner.md`), spec checker (`36-spec-checker.md`), auditor on the repair since 3a54937 (`37-auditor.md`). For the run's note: leave out one failed Release and two failed Debug cost runs of 33-implementer (scratch tests).

Row 20 done (4a28ded, `34-test-implementer.md`): tests moved to `MarkedPartDocumentationTests`, cost test added, Release build green, the branch grows no faster than `main` on either shape, so no repair and no candidate (thousands of parts in one type). That role removed `/tmp/*.log`, wider than its own files; tell the maintainer. Cleaner running (`35-cleaner.md`).

Cleaner clean (2d80517, `35-cleaner.md`). Spec checker running (`36-spec-checker.md`); then the auditor (`37-auditor.md`).

Spec check done (d6e5e91, `36-spec-checker.md`): one finding, change doc only (row 21, `37-spec-author.md` running). `origin/main` moved to fd2a029 (RH8310, RH0001) with a conflict in `DocumentationAnalysisUtilities.cs`. Next step: implementer merges `origin/main` (`38-implementer.md`), cleaner (`39-cleaner.md`), auditor on the repair since 3a54937 and the merge (`40-auditor.md`).

Change doc of row 21 written (a785c46, `37-spec-author.md`); its example is not run, the auditor runs it on `main` and the branch. Implementer merges `origin/main` fd2a029 (`38-implementer.md`).

`origin/main` fd2a029 merged (7f75bec, 2c023af, `38-implementer.md`): Release build and tests green. Cleaner running (`39-cleaner.md`), then the auditor (`40-auditor.md`). For the run's note: leave out one failed Debug run of 38-implementer (scratch test).

Cleaner after the merge clean (31cb299, `39-cleaner.md`). No output question open. Repair audit running (`40-auditor.md`); then the validator.

Audit 2 done (01c1e4c, `40-auditor.md`, head fb3e8e4): findings #4 (medium, tests), #5 and #6 (low, text); previous findings closed. Repair round 2, in parallel: `41-test-implementer.md` and `42-spec-author.md` (no build); then cleaner (`43-cleaner.md`), auditor on the repair since fb3e8e4 (`44-auditor.md`), validator.

Repair round 2 written (2d73d16 `42-spec-author.md`; 7c7b8ee, cc359e8 `41-test-implementer.md`). Next step: cleaner (`43-cleaner.md`), spec checker (`44-spec-checker.md`), auditor on the repair since fb3e8e4 (`45-auditor.md`), validator (`46-validator.md`). For the PR: a summary whose `<include>` keeps a `*` can be reported now (entry 2, output not specified).

Cleaner clean (40ebb63), spec check consistent (67c2005, `44-spec-checker.md`). Auditor on the repair since fb3e8e4 running (`45-auditor.md`), then the validator (`46-validator.md`).

Audit 3 passed for 50ed5ae (fc7d651, `45-auditor.md`; `pass, text cleanup`, finding #6 only). Audited SHA: 50ed5ae. Validator running (`46-validator.md`), then publishing (`squad/lead.md`, section 8).
