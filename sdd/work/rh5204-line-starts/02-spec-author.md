Role: spec author
Commit: 0e3e6bd
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh5204-line-starts.md` (Draft). Spec: `sdd/specs/analyzer/RH5204.md`. The maintainer's three answers (option A each) are recorded under the change doc's `Decisions`. No requirement ID is new, so the ledger and the index are unchanged.

## Changed requirements

- RH5204-001 — A misindented line is reported, whatever token it starts with (was: A misindented declaration, statement, or brace is reported) — changed
- RH5204-002 — A misindented comment line is reported — changed (a comment at the end of the file; a comment above a line RH5204-001 does not check stays unreported)
- RH5204-004 — Literal lines and tab indentation are not reported — clarified (a line that holds a literal is judged; only one that starts inside a literal is exempt)
- RH5204-006 — The fix re-indents only the reported line — clarified by an example

## Examples for the tests

RH5204-001, RH5204-002, RH5204-004, RH5204-006, and the six cases of the change doc.

## Examples checked

"Prototype" is a throwaway change of the analyzer in a clone outside the repository; the code fix is unchanged. Every block of the RH5204 spec (30) and of the change doc (12) was written to its own file.

- RH5204-001 to RH5204-006, change doc cases 1 to 6: `scripts/apply-fix.sh --diagnostics-only RH5204` with the prototype, LF and CRLF — the reported positions are exactly the marked ones for all 30 spec blocks; the reported counts are those the change doc names.
- RH5204-006 and the change doc, every before/after pair: `scripts/apply-fix.sh RH5204` with the prototype writes exactly the second block.
- Change doc, *Before*: `scripts/apply-fix.sh --diagnostics-only RH5204` on the unchanged code reports nothing for cases 1 to 5 and only `return` for case 6.
- `scripts/compile-fixture.sh`: all compile except two, which are parsed only: the top-level statement (CS8805, the project must be an executable) and the extern alias (CS0430, the alias needs a reference).
- `scripts/format.sh --force` on all 42 blocks, twice: the second run changes nothing, and the prototype reports nothing on the result.
- Agreement with the formatter (SHARED-DIAG-010): the prototype's expected columns match every checked line of `src/` (1,063 files) and `tests/` (1,604 files). With about a quarter of the checked lines of `src/` misindented at random and then formatted, no mismatch remains. The same run over 7,261 code blocks of the specs and rule pages (699 skipped: syntax error or refused by the formatter) left 54 mismatches. I opened six of the affected blocks: each is a generated file, which RH5204 does not analyze, or a document whose disabled text makes the formatter keep every column, where RH5204 reports keyword lines and braces today as well.
- `scripts/test.sh --project architecture`: 368 passed.
- The RH5204 and RH7304 test classes and the tests tagged SHARED-BLANK-008 or SHARED-COMMENT-011, run against the prototype: 208 of 210 pass. The two that fail are `VerifyEmbeddedIfBehindMultiLineCommentIsFixedWithOneApplicationPerDiagnostic` and its CRLF twin. Their input holds a misindented statement `X();`, which `main` does not report and RH5204-001 now requires; their marked input and fixed text need the third diagnostic.

## Output questions

_None._ Cases 1 to 5 of the change doc are covered by the maintainer's decision on thoenissen/Reihitsu#1124 and the three answers in `00-lead.md`. Case 6 was not shown to the maintainer; the first internal choice says why I do not raise it as a question. The lead decides whether to show it for confirmation.

## Internal choices

- **Case 6, a line that holds a string literal, is part of this change.** Found while checking the examples: `main` skips every line on which a string literal stands, also for `private string _a = "a";`. The unchanged RH5204-001 (a line that starts with a modifier) and SHARED-DIAG-003 (code next to a literal is checked) already demand the report, so by `squad/maintainer.md` nothing is in question. Without it, `M("a");`, `[Obsolete("a")]`, and most `[assembly: ...]` lists would stay unreported against the maintainer's answers. Alternative: a follow-up issue; not recommended.
- RH5204-001 states what the token starts, not which kind of token it is, and names every other token as not reported. Alternative: a list of the reported token kinds.
- A `;` that conditional code keeps on its own line behind a type's closing brace stays unreported: the maintainer's list for lines outside members and statements is complete and does not hold it. Alternative: report it, since the formatter places it (FMT-INDENT-040).
- The comment at the end of the file is part of RH5204-002, not a requirement of its own. "No token behind it" covers a file that holds only comments as well.
- The rule page `documentation/rules/RH5204.md` is unchanged. It names members, blocks, regions, and comments in general, promised nothing about keywords, and stays correct. Alternative: a sentence about `using` directives and attributes.
- No diagnostic or code-fix text changes.

## Follow-up candidates

_None._
