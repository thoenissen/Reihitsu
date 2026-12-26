# Lead: run state

- Slug: `comment-line-ends`
- Issue: thoenissen/Reihitsu#959 (`agent-filed`: its goals are proposals)
- Branch: `claude/youthful-volta-x22qp7` (designated by the session); PR thoenissen/Reihitsu#2496 (draft)
- Lane: behavior change. Reason: requested new formatter output, needs a change doc.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when a candidate is marked `issue`. Skipped: none.

## Intake check

Run with `scripts/format.sh` on `main` (0aabc44); no goal holds yet:

- three trailing spaces survive in `// note   `, `int x; // trailing   `, the first line of `/* a   ⏎ b */`, and `/// Gets the value.   `;
- `/// <summary></summary>` expands to a `/// ` content line with a trailing space;
- `\r\n` inside `/* */` and inside `#if NEVER` disabled text survives in an `\n` file.

## Maintainer clarifications

The issue's comments and the linked decisions (comments 6232535812 on #923, 6232536716 on #915, 6233201915 on #924, and 6322199513 on #959) carry the agent footer. They are agent text, so proposals and not maintainer clarifications.

- They propose: whitespace at a line's end and the line terminator are not comment content; the ownership split the issue lists; string literals stay protected.
- Comment 6322199513 asks for an RH8305 regression test, because its fix delegates to the formatter.
- Whitespace at the end of lines inside disabled text: the issue's allowance names it, its ownership list assigns only the line terminators. Open.

## Maintainer answers

Batch 1, the five questions of `01-spec-author.md` with the same labels. The maintainer chose the recommended option for all five:

1. 1A: every kind of comment loses the whitespace at the end of its lines, wherever it stands, `<code>` sample lines included.
2. 2A: a documentation line with nothing but whitespace behind `///` is written as a bare `///`, whether the author or the formatter wrote it.
3. 3A: in disabled text, the whitespace at line ends goes and foreign line breaks are normalized; everything else stays.
4. 4A: when disabled text anywhere in the file holds `@"`, `@$"`, or `"""` (complete list), all disabled text of the file stays as written; comments still lose the whitespace.
5. 5A: a code fix removes the whitespace from comments inside the construct it formats; disabled text, and comments above the construct, stay as written. The fix is still offered.

Batch 2, the two questions of `03-skeptic.md` with the same labels, was asked in the chat together with the effect of 2A on the XML documentation file as information (no objection):

- 2A: RH8402 ignores whitespace at the end of the header's lines, in the file and in the configuration, and its fix writes none.
- 1: no option picked; the maintainer stated a rule of their own, confirmed in batch 3.

Batch 3 confirmed that rule:

- 1A: every line break that formatting can change counts for the file's line ending, wherever it stands: between tokens, at directives, in every kind of comment (`/* */` included), and in disabled text. The more frequent kind wins; a tie gives `\r\n`. Line breaks that always stay as written do not count; the list is complete: those inside string literals, and those of disabled text that 4A keeps. Shown inputs: a `/* */` comment with five `\r\n` in a class with four `\n` outside it gives `\r\n` for the whole file; with one `\r\n` in the comment, the file stays `\n`; a verbatim string with four `\r\n` and three `\n` outside leaves the file unchanged. The input of question 1 in `03-skeptic.md` therefore gets `\r\n` everywhere.
- 2A: RH5604 counts the same way. In the first shown input it reports the four code lines that end in `\n`, and its fix gives them `\r\n`. It still neither reports nor changes line breaks inside `/* */` comments and disabled text.

Batch 4 asked how `U+FEFF` and `U+001A` inside documentation comments affect the layout. The maintainer picked no option, stated a rule of their own, and confirmed it after it was shown with inputs and outputs:

- Nothing is coded for these two characters. In comments and in disabled text they are normal characters, like a letter: never removed, not at the end of a line either, and text for the layout of a documentation element, as on `main`. All other whitespace at line ends still goes.
- Shown outputs: `int _a; // two<FEFF>` keeps the character; `/// <remarks><FEFF>` / `/// Only line.` / `/// </remarks>` puts the character on a `///` line of its own, as `main` does; `/// <remarks>One line.` / `/// <FEFF></remarks>` is expanded with the character on a line of its own, as `main` does.
- Code lines and directive lines stay as on `main`, where the formatter removes the characters at the end of a line.
- This overrules rows 14 and 17 of `Decisions taken` and the part of batch 1, 1A and 3A, that the specs extended to these two characters.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Is declaring disabled text with a verbatim or raw string unsupported an option (escalation 10)? | No, not asked | Such a declaration would delete no special case, and a shape that deletes nothing is not declared (`sdd/policy.md`); the shape is common code | The refusal itself is asked as question 4 | - |
| 2 | Spec author | Does a comment behind the construct on its last line (`} // three` plus spaces) lose the whitespace under a code fix? | Yes: answered pattern of 5A | The reason of 5A (the fix already cleans the lines it formats, and the line would change on the next format) gives this one output | Covered by answer 5A; listed in the PR | ba1839b |
| 3 | Spec author | Does a foreign line break inside a `/* */` comment in the construct become the document's line ending under a code fix? | Yes: answered pattern of 5A | Same reason as row 2 | Covered by answer 5A; listed in the PR | ba1839b |
| 4 | Spec author | Which phase owns the whitespace of `///` lines (the issue proposes the documentation-comment phase) | The cleanup phase, for every comment | Answer 1A covers comments that phase never touches | Internal ownership | ba1839b |
| 5 | Skeptic | Architecture finding: the end of a comment's line is trimmed in the cleanup phase, the node-level write-back, and the documentation-comment phase | Change the structure in this run: one shared helper owns the text of a comment without whitespace at its line ends; no new type for it | The three places would drift apart (FC-015); it stays within the components the run changes | Internal structure | - |
| 6 | Skeptic | "Carries no meaning" and "neither says anything to a reader" are wrong for the XML documentation file | The spec author corrects the wording in the change doc, FMT-CLEAN-012, and FMT-DOC-006 | A bare `///` changes the leading space of the comment's other lines in the generated XML file | 2A decides the output; the maintainer is told in batch 2 | - |
| 7 | Skeptic | The RH8305 fix leaves whitespace behind the end tag | Unchanged; one sentence in the change doc and the PR | FMT-PIPE-032 demands it | An unchanged requirement decides it | - |
| 8 | Skeptic | The defect of `03-skeptic.md`, question 1 (a second pass changes the file) | Repaired in the spec by the rule of batch 3 | Everything counted is uniform after one pass | Decided by the maintainer | - |
| 9 | Spec author | Which line ending does a code fix write, and when is a fix that moves code as written withheld, in a file with mixed line endings? | By the new count: answered pattern of batch 3, 1A | The answer's reason (everything that can be changed is counted) and the unchanged statement of SHARED-FIX-008 (a fix writes the detected line ending) give one output | Covered by the answer; listed in the PR | 187d94c |
| 10 | Implementer | Disputed test 1 of `06-implementer.md`: the input has no line break, so its CRLF variant is the LF text | The test is wrong; the test implementer corrects the input | FMT-PIPE-007 gives the machine's line ending there | An unchanged part of the requirement decides it | - |
| 11 | Implementer | Disputed test 2: an existing test expects a `U+2028` inside a `/* */` comment to stay | The expectation changes to the file's line ending | FMT-EOL-005 with the terminators of FMT-EOL-001 | The accepted change decides it (batch 1, 3A; batch 3, 1A) | - |
| 12 | Implementer | Field split with a multi-line `/* */` comment and another member behind it on its line: the fix keeps the whitespace in the comment, the next format removes it | Left as written | FMT-PIPE-010 keeps a trailing trivia that code follows in the document; the shape is a rare input | Leaving a construct as written for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | 8bfc8a5 |
| 13 | Spec checker | Repair round 1: two stale spec statements (FMT-USING-006 and FMT-USING-010; SHARED-BLANK-007) | Both `same requirement`; routed to the spec author, who also searches the specs for the same claim elsewhere. The cleaner is skipped for this round | The repair changes Markdown only | Spec wording | - |
| 14 | Auditor | Finding 1 of `12-auditor.md`: a `U+FEFF` or `U+001A` as the only text behind a start tag. Repair round 2 | The formatter, and the fixes that lay out the element, give the same layout as for the element without the character: whitespace at the end of a comment's line is no content beside the tag. What RH8305 and RH8307 report stays as on `main` | Answer 1A of batch 1: the whitespace is invisible, and no text is laid out by removing it, which gives this one output | Answered pattern of 1A; listed in the PR; no diagnostic changes | - |
| 15 | Auditor | Hint: `TriviaListUtilities.ChangeText` (new) and `KeptDocumentationComments.ChangeText` are near-duplicates | One owner, in the same round; if the two differ on purpose, the implementer states why and leaves them | The copy is new with this change | Internal structure | - |
| 16 | Auditor | Hint: the rule page of RH5604 says every differing line is reported | Unchanged | Imprecise before the change too; the spec author decided the page stays (`04-spec-author.md`) | No text changes | - |
| 17 | Auditor | Finding 2 and the architecture finding of `18-auditor.md`: the formatter decides what content of a documentation element is with two definitions of whitespace (the class of finding 1) | One definition in the formatter: for the layout of an element, every character that is whitespace by FMT-CLEAN-012 is no content, wherever it stands, so the element gets the layout it has with a space in the character's place. The character itself is removed only at the end of a line; elsewhere it stays as text (FMT-PIPE-002). FMT-DOC-009 states this in place of its two conditions, and the special handling of the start tag goes. What RH8305 and RH8307 report stays as on `main`, and the RH8307 fix still converges. An architecture finding, so no repair round | Stating the shipped output instead would specify a stray bare `///` line and keep both definitions; a third position would fail next | Answered pattern of 1A, as row 14: the whitespace is invisible, so no layout depends on it. Listed in the PR | - |
| 18 | Maintainer | Rows 14 and 17 | Overruled by batch 4. What was added for the two characters since 0793fd7 in specs, tests, and code goes; what 0793fd7 already held for them in comments and disabled text goes too. Row 15 (one owner of `ChangeText`) and the comment rewrap of 49364b4 stay. An architecture finding resolved by the maintainer's answer, so no repair round | One definition of whitespace is left for the text of comments and for the content of an element, so finding 2 has no cause any more | Decided by the maintainer | - |
| 19 | Auditor | Finding 3 of `26-auditor.md`: the fixes of RH7201 to RH7207 write two line endings into a using block that holds another line ending than the document's. Repair round 3 | The seven fixes are withheld when the using block they rewrite holds a line break other than the detected line ending, with the cheap check the other moving fixes use; the diagnostics stay. SHARED-FIX-008 and change doc section 6 name them | They move lines as written, like the fixes SHARED-FIX-008 already withholds | Withholding a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*): a file with mixed line endings, which RH5604 reports; named in the PR | - |
| 20 | Implementer | Disputed test of `29-implementer.md`: a using block with a line that ends in `U+2029` expects the RH7207 fix | The test expects no fix; what it pinned about the comment's place moves to the formatter surface unless a test pins it there already | SHARED-USING-012: `U+2029` is a line break other than the detected one | Follows row 19 (withholding for a rare input class) | - |
| 21 | Spec checker | Finding of `32-spec-checker.md`: SHARED-USING does not name `UsingDirectiveCodeFixUtilities` as a code owner | The spec author adds it in both places, still in round 3; the auditor of the round checks the two lines, so no further spec check runs | Two header lines | Spec bookkeeping | - |

## Follow-up candidates

- Formatting a very long documentation comment, or very many comment lines in front of one token, costs the square of their number (about 20,000 lines; pre-existing). From `05-test-implementer.md`. `register`: it damages no user code and names no corpus file.
- The closing brace of a namespace behind `using ...; // keep` gets a space in the first pass and loses it in the second (pre-existing). From `12-auditor.md`. `register`: no code damaged, no corpus file.
- The blank line above `#endregion` behind a `/** */` comment is inserted only in the second pass (pre-existing). From `12-auditor.md`. `register`, same reason.
- `RawStringLineShifts.ReplaceIndentation` throws `ArgumentOutOfRangeException` for `///` lines in a lambda in a hole of an interpolated string nested in a raw string; the CLI reports an error and leaves the file unchanged (pre-existing). From `12-auditor.md`. `register`, same reason.

## State

- Done: spec author, verdict `shape question` (e6a63bb).
- Batch 1 answered.
- Spec author: full draft with change doc (ba1839b).
- Skeptic: verdict `output question` (d5dded8).
- Batches 2 and 3 answered.
- Spec author: amendment, change doc Accepted (187d94c). Rows 6, 7, and 8 are carried out there.
- Test implementer: tests written (926fca5).
- Implementer: done, row 5 included (8bfc8a5); two tests disputed, rows 10 and 11.
- Test implementer: rows 10 and 11 carried out (09c48a6). `origin/main` (1ef8528) merged without conflicts.
- Cleaner: clean (8853910). Spec checker: two findings (6b9d1a2), repair round 1.
- Spec author: repair round 1 done (537d0dd).
- Spec checker on the repair: consistent (0793fd7). Auditor on 0793fd7: one medium finding (db05ed4), repair round 2.
- Repair round 2: spec (a3fc47f), tests (6824e9d), code with row 15 (5755e41).
- Cleaner (49364b4) and spec checker (33132f9) on round 2: clean, consistent. Auditor on 33132f9: finding 1 closed, finding 2 of the same class (e9e8299), handled as an architecture finding, row 17.
- Spec author: row 17 specified (a597c7a), one member open.
- Batch 4 answered.
- Row 18 carried out: spec (dfc8c0d), tests (07a1ea9), code (877cca4).
- `origin/main` (de3226e) merged, spec conflicts resolved by the spec author (3604a7e, 27fe89c).
- Cleaner (9410baf), spec checker (13b92c8): clean, consistent. Auditor on 13b92c8: findings 1 and 2 superseded, finding 3 (499c51a), repair round 3, the last.
- Repair round 3: spec (f56554c), tests (82be36d), code (462ce48); one test disputed, row 20.
- Row 20 carried out (3e6772c); `origin/main` (e054353) merged; cleaner clean (6027f6c); spec checker one finding, row 21 (9414603).
- Next step: spec author (`33`), auditor on the changes since 13b92c8 (`34`), validator (`35`). A further block is narrowed (`squad/repairs.md`).
