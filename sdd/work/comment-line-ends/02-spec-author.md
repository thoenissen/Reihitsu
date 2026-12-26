Role: spec author
Commit: 8f6a7fd0481180ae3aeede7f52b40daf8e4869bc
Verdict: change doc written

Files: the change doc `sdd/changes/2026-12/comment-line-ends.md` (Draft), the spec diff, five new lines in `requirement-ids.txt`, and the phase table of `sdd/formatter-architecture.md`. No rule page changes and no resource text changes.

## Changed requirements

- FMT-CLEAN-012 — No whitespace at the end of a comment's line — added
- FMT-CLEAN-013 — No whitespace at the end of a line of disabled text — added
- FMT-EOL-005 — Line breaks inside block comments are normalized — added
- FMT-EOL-006 — Line breaks inside disabled text are normalized — added
- FMT-PIPE-043 — The line ends of disabled text are normalized only where no string can run over them — added
- FMT-CLEAN-004 (new title), FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-011 — changed; FMT-CLEAN-001, FMT-CLEAN-010 — references added
- FMT-DOC-006 (a single space goes too), FMT-DOC-008 (a summary without content), FMT-DOC-011 (no whitespace at the end of a rebuilt line) — changed; FMT-DOC-003, FMT-DOC-005, FMT-DOC-012, FMT-DOC-013 — changed at the end of a line only
- FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-010 (a comment behind the target), FMT-PIPE-019, FMT-PIPE-020, FMT-PIPE-032, FMT-PIPE-035, FMT-PIPE-037 — changed; FMT-PIPE-015, FMT-PIPE-030 — clarified
- FMT-INDENT-007, FMT-INDENT-011, FMT-TAB-003, FMT-BREAK-026 — clarified
- SHARED-FIX-003, SHARED-FIX-008, SHARED-FIX-013, SHARED-FIX-017 — changed
- RH8305-004 — changed (a summary without content); RH8301-001 — clarified (a single space stays unreported, stated here because FMT-DOC-006 no longer allows it); RH5602 and RH5604 — non-goals extended, behavior unchanged

## Examples for the tests

FMT-CLEAN-004, FMT-CLEAN-005 and FMT-CLEAN-006 (the prose examples), FMT-CLEAN-011 (second and third example), FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, FMT-EOL-006, FMT-PIPE-043, FMT-PIPE-007 (comment and disabled line breaks do not count), FMT-PIPE-010 (`// c` behind the target), FMT-PIPE-037 (the text of the lines above a part), FMT-DOC-006, FMT-DOC-008, RH8305-004 (the issue's comment asks for this regression test), SHARED-FIX-017. Existing tests that assert the old output of these requirements change with them.

`SpecStructureTests` and the other architecture tests pass; `EveryRequirementOfAnEnforcedSpecIsCovered` fails, as expected before the tests exist, for the five added IDs and nothing else.

## Examples checked

Nothing of the change is built, so no *After* was produced by the tools. Every input and every output below compiles (`scripts/compile-fixture.sh`, 28 inputs and 28 outputs, 0 errors).

- Formatter examples — FMT-CLEAN-004, FMT-CLEAN-011 (four pairs), FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, FMT-EOL-006, FMT-PIPE-043 (three), FMT-DOC-008 (three), change doc 1 to 4: `scripts/format.sh --force` on the input gives the shown output apart from whitespace and line breaks at the ends of lines; run on the shown output, it changes nothing.
- The *Before* of change doc 1 to 5: byte for byte today's output; the inputs of 1, 3, and 4 come out unchanged.
- Code-fix examples — RH5404 (FMT-CLEAN-012, FMT-PIPE-043, SHARED-FIX-017, change doc 5), RH5205 (change doc 5), RH8305 (RH8305-004): `scripts/apply-fix.sh` offers the fix today, and its result is the shown one apart from the whitespace this change removes.
- Prose examples (whitespace shown in words: FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-012 at the end of the file, FMT-DOC-006, FMT-PIPE-010, the `\r\n` side of FMT-EOL-005): not run.

## Output questions

_None._ The five answers decide the visible changes the change doc lists. Two cases in it are not named by an answer and follow answer 5A by its reason (a fix already cleans the other lines it formats, and a line that kept the old end would change on the next format). The lead records them as answered pattern, or asks:

1. A comment behind the construct on its last line, `} // three···`, loses the whitespace. FMT-PIPE-010 stated the opposite for `// c` until now.
2. A foreign line break inside a `/* */` comment in the construct becomes the document's line ending. SHARED-FIX-003 and SHARED-FIX-008 called it content until now.

## Internal choices

- The cleanup phase owns the whitespace of every comment, `///` included; the issue proposed the documentation-comment phase for `///`. That phase does not touch comments that document nothing or miss an end tag, and answer 1A covers them. It still leaves none in the lines it lays out, because the RH8305 and RH8307 fixes run no cleanup phase.
- The refusal of answer 4A is one requirement of its own (FMT-PIPE-043), which FMT-CLEAN-013 and FMT-EOL-006 reference, so the search for the openings has one owner. The alternative, stating it in both, repeats it.
- Line-ending detection stays as it is. Consequence: a file whose only line breaks are inside a `/* */` comment gets the platform's line ending there, as every line break the formatter writes into such a file does today.
- RH5604's fix shares `LineEndingUtilities.NormalizeLineEndings` with the line-ending phase, and RH5604 does not change. The implementer must not extend that method for both callers.
- The fixes of RH7201 to RH7207 leave the comments of the using block as written: that path runs no cleanup phase, and the class is rare (no corpus hit).
- SHARED-FIX-017 excepts only whitespace that is part of a comment. Spaces behind a closed block comment, `int _b; /* one */···`, still count, and the RH5404 fix stays withheld there, as today (run).
- Rule pages: RH8301, RH8305, RH5602, RH5604, and `general-notes.md` stay. What is reported does not change, and the page of RH8305 does not speak of an empty summary's space.
- The background text in my prompt ("go with the recommended option for all five questions") matches `Maintainer answers` in `00-lead.md`; I worked from that file.

## Follow-up candidates

_None._
