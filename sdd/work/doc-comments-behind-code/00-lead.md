# Lead file — doc-comments-behind-code

| | |
|---|---|
| Issues | thoenissen/Reihitsu#962, thoenissen/Reihitsu#1533, thoenissen/Reihitsu#2111 (all `agent-filed`; every comment on them is agent text) |
| Slug | `doc-comments-behind-code` |
| Branch | `claude/epic-volta-1381z4` |
| Pull request | thoenissen/Reihitsu#2452 (draft) |
| Lane | Behavior change |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager before publishing when a candidate is marked `issue`. None skipped |

## Lane per issue

- #962: names an output question (keep today's output or leave the comment where it was written) in positions FMT-DOC-001 leaves undecided.
- #1533: requests changed behavior for delimited documentation comments and names output questions.
- #2111: labelled `bug`, proposed as bug-fix, but no requirement decides the shape and the text leaves the output to the maintainer: an output question, so claimed as behavior change.

The issues share one mechanism: which documentation comment written behind code the documentation-comment phase moves.

## Intake check (`scripts/format.sh`, `main` at dedcf313)

No goal holds yet; each input below was one fixture file.

| Issue | Input | Result on `main` |
|---|---|---|
| #962 | `///` behind a statement, next statement below | moved, blank line in front |
| #962 | `/** */` behind a statement, code behind it | moved with the code, blank line in front |
| #962 | `/** */` before an argument, parameter, type parameter, base-list entry, `else`, `catch`, accessor, the `=` of a property initializer, the declaration behind an attribute list | moved with the code behind it, blank line in front |
| #962 | `///` behind a using directive | moved in front of the next using directive, then sorted with it |
| #962 | `M(/** one */delegate { })` | moved onto the next line, no blank line in front |
| #962 | comment between a binary operator and its right operand; comment behind a field's type | refused as unsupported syntax, file unchanged (the issue's examples predate this) |
| #1533 | `/** */` ending the line of a type's, enum's, or block's `{` | unchanged; the `///` form behind a type's `{` is moved |
| #1533 | `class D { /** d */ void M() { } }` | the comment goes onto the next line with `void M()` behind it |
| #1533 | `/* c */ /** d */` and `/** a */ /** b */` | unchanged; `/* c */ /// d` is split onto two lines |
| #1533 | behind a switch label | not checked; the issue's comments state that FMT-BREAK-033 to FMT-BREAK-035 decide it already |
| #2111 | `/** */` or `///` between two query clauses | moved with the clause behind it, blank line in front |

## Related, not in the run

- thoenissen/Reihitsu#1077 (open): a `/** */` comment that documents nothing is handled like a `/* */` comment. Overlaps in positions; it is context, not an issue of this run.
- Deferred register: `rh5404-delimited-doc-comment-behind-member`, `rh3004-doc-comment-behind-opening-brace`, `rh5403-doc-comment-between-header-and-brace`.

## Maintainer answers

First batch (questions 1 to 7 of `01-spec-author.md`, posted with that handover's inputs and outputs): the maintainer answered "as recommended", which selects option A of every question.

| # | Question | Answer |
|---|---|---|
| 1 | `///` or `/** */` behind code that documents nothing | A: stays where written, laid out like `/* */` or `//`; its text stays as written, and RH8301, RH8303, RH8304, RH8305, RH8307 no longer report it |
| 2 | The same, when the code behind it must start a new line | A: the comment stays behind the code in front of it; only the code behind it starts the line |
| 3 | The same in a switch section | A: 1A and 2A hold there too. The question named the recorded decision in `sdd/changes/2026-11/switch-section-line-start.md` and said that A reverses it |
| 4 | `/** */` that documents a declaration and ends the line of `{` | A: moves onto its own line, like `///` |
| 5 | `/** */` with the declaration it documents behind it on its line | A: unchanged from `main` (departs from #1533's option C) |
| 6 | `/** */` that documents a declaration, behind an earlier comment on its line | A: starts its own line |
| 7 | Comment between two query clauses | A: not declared unsupported; answer 1 decides |

The message told the maintainer that RH8301, RH8303, and RH8305 were confirmed to report such a comment on `main`, and that RH8304 and RH8307 did not trigger in the lead's fixture.

Second batch (questions 1 to 6 of `03-skeptic.md`, as posted with the differences listed below): the maintainer answered "as recommended", which selects 1C, 2A, 3A, 4A, 5A, 6B.

| # | Question | Answer |
|---|---|---|
| 1 | Comment behind a using directive that sorts to the end, in front of a type | C: the comment gets its own line above its own directive, with a blank line in front. In front of a namespace, or when the directive does not end up last, it stays behind its directive. This replaces the output shown under 1A of the first batch |
| 2 | RH8302, blank line behind such a comment | A: neither `///` nor `/** */` is reported; the formatter leaves the code unchanged |
| 3 | `/* c */ /// d` in front of a statement | A: stays on one line. In front of a declaration it is still split |
| 4 | Such a comment in front of the closing brace of a property or accessor | A: neither the property nor the accessor is converted, as on `main` |
| 5 | Further `///` lines below a comment that stays | A: one comment; later lines keep the column they were written in |
| 6 | Several spaces in front of a `/** */` that stays | B: one space, as with `/* */`; no space is added where none was written |

Differences of the posted batch from the handover: 1 also showed the namespace neighbour; 3 also showed the declaration neighbour; 4 showed both members in one input, with B converting only the accessor of `P`, and said that converting `A` is not offered because the comment would then document the next member; 5 used later lines aligned below the first comment as its input.

Third batch: the maintainer answered 1A and 2B.

| # | Question | Answer |
|---|---|---|
| 1 | Blank line below `{ /** a */ // b` of a type or an enum, once the comment has moved | A: removed. `{ /** a */` alone also loses it; `/** a */ // b` written on its own line keeps it |
| 2 | Spaces behind a using directive whose documentation comment moved above it, in front of an ordinary comment | B: one space |

The message also told the maintainer how F1 and F2 of `08-spec-author.md` are repaired, including that both `/** a */` and `/// c` of F2 go above their directive.

Fourth batch: the maintainer answered "as recommended", which selects 1A and 2A.

| # | Question | Answer |
|---|---|---|
| 1 | `using System.Text;    /** a */ // b`, several spaces in front of the comment that moves above its directive | A: those spaces go with the comment. Spaces directly in front of `// b` stay as written |
| 2 | `{ /** a */ /* b */ /// c` behind a type's brace, a blank line, then `// d` or a directive | A: the blank line is removed, as on `main` |

Fifth batch, one question: the maintainer answered "Option A" (a first "ok" named no option and was asked back).

| # | Question | Answer |
|---|---|---|
| 1 | `using System.Text;    /** a */// b`, several spaces in front of the comment that moves and none behind it | A: one space stays in front of `// b`. One space in front of the moved comment also gives one; no space at all gives none |

The message also told the maintainer about decision 14.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Architecture finding 1: "documents a declaration" has an owner in `Reihitsu.Core` and another in `Reihitsu.Analyzer`, and they disagree | Change the structure in this run: one owner in `Reihitsu.Core`, which the formatter and the analyzers both read; no third copy | A narrow fix would add a copy of the rule; both components are ones the run changes | Structure only; the outputs are those of answers 1 to 7 and SHARED-COMMENT-001 | pending |
| 2 | Skeptic | Architecture finding 2: each component decides on its own which line a comment behind code belongs to | Fix narrowly: each component reads the owner of decision 1 and states no rule of its own; anything left over goes to the register as a cleanup | A shared layout component over seven phases is larger than the issues need | Structure only | pending |
| 3 | Skeptic | Requested amendments A1 to A8 | Accept all; A1, A5, and A6 are written on the answers to the second batch. A fresh spec author writes them in one pass | They fix contradictions between the draft and specs the run keeps | A2 brings RH7207 in line with answer 1's layout; every output in question is in the second batch | 666f406 |
| 4 | Spec amendment | RH7207 now reports a blank line behind such a comment between two directives of one group | Take it; list it in the PR | Answered pattern: batch 1, answer 1 (the comment is laid out like `//`); the `//` twin is reported and the formatter removes the line | Answer 1's reason gives exactly this output | 666f406 |
| 5 | Spec amendment | `a++;    /** e */` at the end of a line keeps its spaces | Take it; list it in the PR | Answered pattern: batch 2, answer 6 (as with `/* */`, which keeps them) | Answer 6's reason gives exactly this output | 666f406 |
| 6 | Spec amendment | An ordinary comment behind the directive of answer 1C stays there | Take it | The unchanged part of FMT-USING-006 demands it | An unchanged requirement decides it | 666f406 |
| 7 | Spec amendment | Change doc | Accepted | No open output question; every visible change is answered, or covered by decisions 4 to 6 | Answered | 666f406 |
| 8 | Implementer | `KeptDocumentationComments` (new internal type, 352 lines) lets each phase see such a comment as an ordinary one; it replaces decision 2 | Accept, without escalation 9 | It is the code of the issues' own fix: the maintainer chose "laid out like `/* */` or `//`" for every position, and this type is what does it. Escalation 9 leaves the code of an issue's own fix out, a new type included. The alternative, a rule per phase, is what finding 2 warned about. The PR names the type and its size under `Review notes` | Structure only | 9901cbe |
| 9 | Implementer | Nine cases of three existing tests pin replaced output | Update them; the test implementer owns them | OrderBy: batch 1, answer 1. RH5022: batch 1, answer 4 (the brace of a type or an enum). RH5419: the list now joins as for `/* c */`, for which RH5419-004 offers the fix; entry 12 names the rule | Each value is decided by an answer or an unchanged requirement | pending |
| 10 | Implementer | Known limit: where SHARED-BLANK-011 keeps a blank line for a directive, the comments are laid out as on `main` | Accept, and state it in FMT-DOC-014; name the class in the PR | A rare input class (several comments behind code directly above a directive); refused by a cheap existing check, and the parsed form decides whether the directive compiles | Refusing a rare class puts nothing in question (`sdd/policy.md`, *Code-fix coverage*) | pending |
| 11 | Spec author | Decision 10 does not hold: the refused class is unstable, needs no directive, and matches neither `main` nor FMT-DOC-014 (08-spec-author.md, F1) | Overrule decision 10; repair F1 so the class is stable. Only a limit that is left after the repair and is stable is specified | Safety rail (FMT-PIPE-004), repairable within the scope | FMT-DOC-014 (answers 1 and 2 of batch 1) decides the output | pending |
| 12 | Spec author | Sorting using directives turns `/** a */` into the documentation of the type (F2) | Repair: every comment that would document the type on the result goes on its own line above its directive. The spec gains the example | Safety rail (FMT-DOC-015, FMT-PIPE-004), repairable within the scope | Answered pattern: batch 2, answer 1 | pending |
| 13 | Spec author | Continued the spec author with a cold cache above the 50 thousand mark, against the table in `lead.md`, section 4 | Kept; its next follow-up goes to a fresh agent | It had just built the fixtures and findings the answers were about | Process only | aa1b97b |
| 14 | Spec author | In a hole of a non-verbatim interpolated string before C# 11, the whitespace in front of a `/** */` comment that documents nothing stays as written; the gap behind it follows the token pair (12-spec-author.md, F3; made exact by 14-test-implementer.md) | Keep the code; FMT-BREAK-044 states that the gap is left as written there. The PR names the class | A rare input class (a documentation comment inside such a hole, below C# 11) that the run already leaves as parsed by a cheap check; the output is stable and that of `main` | Leaving a rare construct as written puts nothing in question (`sdd/policy.md`, *Code-fix coverage*) | pending |
| 15 | Before the audit | `origin/main` (e810b12) moved by 13 commits and conflicts with the run in specs, code, and tests | Merge now, before the cleaner; each owning role resolves its files, the specs first | Main added RH6025 and FMT-SPACE-046 (a comment does not touch code), `DocumentingCommentUtilities` in Core, and the final line break behind a trailing `///` comment. Both sides' behavior is kept, and "documents a declaration" keeps one owner in Core (decision 1) | Where main's FMT-SPACE-046 now inserts a space the run's earlier texts leave out (`N(1,/** x */ 2)`, `;// b`), main's accepted requirement decides. The PR names it | pending |
| 16 | Merge | The two output questions of `17-spec-author.md`: a comment written without a space gets one (`N(1, /** x */ 2)`, `using System.Text; // b`) | A in both, as the specs now say; not asked. The PR shows both as *Before* and *After* | Main's accepted FMT-SPACE-046 demands exactly this output, and the reason of batch 2, answer 6 ("as with `/* */`", no exception) gives it too. The answers' remark "no space is added" described what `/* */` got then. The maintainer was told about it in the chat when the merge started | An unchanged requirement and an answered pattern decide it | pending |
| 17 | Merge | Owner of "documents a declaration" after the merge | Main's `DocumentingCommentUtilities`; the run's copy goes | Decision 1 asks for one owner, and main's callers and specs already name it | Structure only | pending |
| 18 | Merge | `IsKeptBehindSource` and `DocumentationAnalysisUtilities` read whether a comment is documentation from the parsed tree, not from its text; it matters for a `/*** */` comment between a kept and a later documentation comment | Accept, with a test | SHARED-COMMENT-001 decides as the compiler reads it, and the compiler reads `/***` as an ordinary comment; both callers start from a parsed documentation comment | An unchanged requirement decides it | pending |
| 19 | Before the audit | Main moved by two more commits after the cleaner (59db1c6, 31e55b9) | Merge without a second cleaner pass; the lead's Release build replaces it, and the validator runs everything | No conflict; the only file both sides change is the requirement-ID ledger | Process only | this merge |
| 20 | Before the audit | The Release build fails on `main` since 31e55b9 (S1172 in `AnalysisCostVerifier.cs`), and so on the merged branch | No fix in this run and no follow-up: open pull request thoenissen/Reihitsu#2453 removes the parameter. Merge main once it is in; if it is not when the audit is due, take the same form-only change in as an adjacent fix | The helper is not part of the run, and a second fix would only conflict | Tests only | fallback taken: the file as of 0dcc5e57 |
| 21 | Audit | Spec checker and auditor run at the same time | The spec checker's second pass covers only the tests of `22-test-implementer.md` and builds nothing; the auditor reads the whole diff | Both only read, and the architecture tests are green on this tree | Process only | this commit |
| 22 | Repair round 1 | The five findings of `25-auditor.md` | All are PR-introduced and in one worklist: reproductions and a cost test first (`26-test-implementer.md`), then the code (`27-implementer.md`). No shape is refused as unsupported for finding 3 | Each breaks an unchanged requirement (FMT-PIPE-004, FMT-PIPE-021, FMT-CLEAN-010) or main's run time; none is an architecture finding | None beyond the specified output | pending |
| 23 | Repair round 1 | The members of findings 1 and 2 that already fail on `main` with an ordinary comment or none | Repaired with the same change where it covers them, as an adjacent fix; what stays goes to the register | Same place and same requirement; a narrower repair would need a special case | The first pass writes what the second wrote | pending |
| 24 | Repair round 1 | Sorting can put `/// s` behind one directive directly above `/// v`, which leads the next; the using phase now writes a blank line between them, and so do the RH7201 to RH7207 fixes | Accept; not asked. The spec author adds the exception to FMT-USING-010 and FMT-USING-007, the change doc and the PR name the fixes' output | Whole-document output is unchanged, because the blank-line phase wrote the line already. Without it the compiler reads one comment, and `/// v` leaves its directive, which FMT-USING-008 and FMT-PIPE-021 forbid | Two unchanged requirements decide it; the fixes' output now equals the formatter's | 811873a |
| 25 | Repair round 1 | Finding 5: the branch in `CreateLeadingTriviaOfLaterDirective` | Removed; `RequiresSeparatingLineBreak` decides its case | One owner of the line break between two directives | Structure only | 811873a |
| 26 | Before the second audit | Main moved to ffdb18c, thoenissen/Reihitsu#2453 included | Merge now, before the cleaner; the owning roles resolve it in one uncommitted merge, as in decision 15. The second audit covers the repair and the merge | It overlaps the run in specs and in comment rules | An unchanged requirement of either side wins over the run's text | pending |
| 27 | Second audit | Architecture finding: four components decide what becomes of two `///` comments that end up directly below each other (findings 6 to 8 of `34-auditor.md`, repeating finding 3) | Refuse the class by one cause. **Only the reorder of using directives joins or separates such comments**, because only it brings them together; it does both in one place. Two comments between which a phase removes a blank line stay two comments, each laid out by its own source line, and FMT-PIPE-021 states that as its exception | One statement and one owner in place of four; it restores the output of 7252c77 for finding 6. The tree difference is `main`'s, changes no text, and is in the register already. Declaring the shape unsupported (escalation 10) is not asked: the maintainer answered it for these comments in batch 1, question 7 | FMT-DOC-003 as it stands | pending |
| 28 | Second audit | Finding 7: behind the `{` of a namespace FMT-USING-010 demands a blank line that FMT-BLANK-007 removes and RH5022 reports | No blank line behind an opening brace; the exception of decision 24 does not apply there. Decision 24 holds everywhere else | FMT-BLANK-007 and RH5022 are unchanged requirements, the exception is the run's own | The RH7201 to RH7207 fixes write there what they wrote on 7252c77; no answered output changes | pending |
| 29 | Second audit | Finding 9 and the two test gaps of `33-spec-checker.md` | Repaired in the same step | Local | None | pending |
| 30 | Second audit | Output question of `35-spec-author.md`: an XML element split over two `///` comments with a blank line between them, behind the `{` of a type, an enum, or a namespace, is laid out only by the second pass | A: as on `main`, no test pins it, register; not asked | The run neither introduces nor changes it, and a rare shape that damages no code is the register's | None | cdecb8a |
| 31 | Second audit | The two open points of `37-implementer.md`: a header whose kept blank line the blank-line phase removes, and a removed `;` between two `///` comments | The exception of FMT-PIPE-021 is stated by its cause: a phase removed what stood between the two comments, be it a blank line or a token. The helper accepts exactly that. No code changes; the joined `/** a */ /// b` header gets a test | Outputs and trees are those of `main`; the cause covers both, a list of places would not | None | pending |
| 32 | Third audit | Finding 10 of `43-auditor.md` repeats finding 6: a `///` comment on its own line is joined to one behind a `/* */` or `/** */` comment and keeps its written column | Refuse by the cause: the reorder joins two `///` comments only where the first one starts its line. Otherwise they stay two, and FMT-PIPE-021's exception names it. This also settles finding 2 of `42-spec-checker.md` | One condition in the one owner; the auditor checked it on 9,000 blocks | The column FMT-USING-006 and FMT-DOC-003 ask for | pending |
| 33 | Third audit | Finding 11, the test helper compares comments by text; finding 1 of `42-spec-checker.md`, wording of change doc entry 19 | Both corrected in the same step, the helper by position instead of text | Local | Tests and wording | pending |
| 34 | Third audit | The test helper rejects a tree FMT-PIPE-021 allows: a blank line below a directive's `///` lead, below which the comment behind that directive moves (`46-implementer.md`) | Leave the helper as it is | The shape is allowed, because a phase removed the blank line. The helper errs on the safe side, no test holds the shape, and each widening is one more way to hide a difference | None; the text is right and stable | none |
| 35 | Repair round 2 | Finding 12 of `48-auditor.md`: no test joins two `///` comments where the first starts its line below a blank line, a `//` line, or a directive | Tests only (`50-test-implementer.md`), formatted and built by the same role. Then the auditor, on these tests only, and the validator at the same time | The audited production code and specs do not change, so nothing the validator runs can become outdated | None | pending |
| 36 | Repair round 2 | Finding 13 of `51-auditor.md`, a missing test that repeats finding 12: the join in an indented block | The class is closed by its cause: every condition the run added there is broken once, and each needs a test that turns red (`54-test-implementer.md`), in a worktree beside the validation. The mutation table is the proof; one last audit checks it | An enumeration by hand missed a member twice. Production code and specs stay as audited on a76d5a9 | None | pending |
| 37 | Publishing | `53-issue-manager.md`: with `/// v`, the first formatter run agrees with `main`, and a second one on `main` repairs the place, on the branch it does not | Not handled in the run; the PR names it, and thoenissen/Reihitsu#2483 holds the cause | The comment stays where it stands, as answered in batch 1; the wrong place comes from `main`'s sorting | None | #2483 |
| 38 | Repair round 2 | `54-test-implementer.md`: 49 mutants, 2 survive without an effect on any output; a condition that looks dead; a tree difference for two spaces behind `using System.IO;` in front of a namespace | No production change. The dead condition goes to the register as a cleanup, the tree difference as a rare shape | The output is right in the formatter and the fixes, and `main` has the same with a `//` comment; a code change now would reopen an audited surface for nothing a user sees | None | register |
| 39 | Repair round 3 | Finding 14 of `55-auditor.md`: three outputs of `LeadLastDirectiveWithItsDocumentationComments` without a test on the fix path | Tests only (`57-test-implementer.md`), all three members. The auditor broke the other conditions of this method and of `RemoveComments`, so no member is left | Production code and specs stay as audited on a76d5a9 | None | pending |

## Follow-up candidates

- `issue` (34-auditor.md, 03-skeptic.md): the RH5405 fix on `if (a > 0) a++; /// x`, a blank line, `/// lead`, `b++;` moves `/// lead` into the new block, away from `b++;`; it also writes an empty line between `/// x` and the new `}`. With `// x` it does neither. Relocates a comment; also on `main`; no corpus hit in `src/`.
- `issue` (34-auditor.md): sorting `{ using Alpha;`, `// v`, `using System;` in a namespace writes `{ // v` above `using System;`, so the comment leaves its directive. Relocates a comment, an ordinary one too; also on `main`; no corpus hit in `src/`.
- Undecided until the code exists (04-spec-author.md, #962): `/// x` on its own line at the end of a file keeps the final line break, against FMT-CLEAN-005. Main has fixed it since (`directive-final-line-break.md`): dropped once the merged tree confirms it.
- Register upkeep, for the commit that writes the note: `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` name members that moved to `DocumentationCommentUtilities`.
- Register upkeep from 25-auditor.md, *Hints*: correct `Output today` of `doc-comment-in-front-of-embedded-statement-moved`, `doc-comment-behind-goto-label-colon-moved`, `doc-comment-before-interpolation-alignment-comma`, `blank-line-below-comment-behind-doc-comment-before-closing-brace`, and `doc-comment-between-case-label-and-section-block`; tell the maintainer which could be dropped. Only the maintainer drops an entry.
- Dropped if decision 27 closes it (27-implementer.md): `/// <summary>h` above the first using directive and `/// q</summary>` above the one that takes its place form one comment in the text and two in the tree; the second pass lays the element out. Also on `main`.
- `register` (27-implementer.md): many documented declarations with the comment behind the code cost more than linear time (8,000 fields 9.3 s, 16,000 fields 30.8 s). Also on `main`.
- `register` (29-implementer.md): `int q; /** a */ #region a` gets its blank line above `#region` only in the second pass (FMT-PIPE-004). Also on `main`.
- Register upkeep (35-spec-author.md): extend `doc-comments-separated-by-blank-line-at-end-of-file` with the brace positions and with the split XML element, whose text changes on a second run (decisions 30 and 31, `37-implementer.md`).
- `issue`, extension of the `{ using Alpha;` candidate (37, 43, 48): the same with the `;` of an extern alias or a file-scoped namespace the block shares its line with (there only the tree differs), and with a `///` comment in place of `// v`.
- `register` (48-auditor.md): thousands of separate comments in front of one token cost about three times `main`'s time (2,000 pairs of `/// m` and `// n` in front of a directive: 7.1 s against 2.4 s; both grow quadratically). One measurement each.
- `register` (54-test-implementer.md): `using System.Linq; /// linq` and `using System.IO;` with two spaces at its line's end, in front of a namespace: the using phase's tree does not parse back (FMT-PIPE-021), the text is right. On `main` with `// linq`.
- `register`, cleanup (54-test-implementer.md): the last condition of `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` can only return `true` for its callers.

## State

Audit of 18663da: finding 13 closed, finding 14 new, missing tests (`55-auditor.md`); the validator is green on it (`56-validator.md`). Repair round 3 of 3, tests only (decision 39). The tests are written (`57-test-implementer.md`, 076b1844). Running at the same time: auditor on these tests (`58`) and validator (`59`), then publishing; the drafts are in /tmp/lead-publish.
