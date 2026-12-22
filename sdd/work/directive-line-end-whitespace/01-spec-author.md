Role: spec author
Commit: 87fc41d (production code as on `main` at 1787428)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/directive-line-end-whitespace.md` (`Draft`), for both issues. Written on the maintainer's answers in `00-lead.md`.

## Changed requirements

- FMT-CLEAN-011 — No whitespace at the end of a directive line — added
- FMT-CLEAN-004 — Literals, comments, and disabled text are not cleaned — changed (excepts a `//` comment on a directive's line)
- FMT-CLEAN-005 — The file does not end with a line break or whitespace — changed (points to FMT-CLEAN-011 for a directive that ends the file)
- FMT-CLEAN-007 — A file ending in a directive keeps its final line break — changed (whitespace at the line end), and clarified for a file of directives only
- FMT-CLEAN-001, FMT-CLEAN-010, FMT-PIPE-002, FMT-PIPE-015 — reference to FMT-CLEAN-011 — clarified
- FMT-TAB-002 — Tabs inside directives become four spaces each — changed (a tab at the end of a message)
- FMT-PIPE-035 (*A part's code*) — clarified for code lines, changed for directive lines
- FMT-PIPE-037 (*Text*) — changed for directive lines above a part
- SHARED-FIX-003 (*Comment, directive, disabled, and literal text*) — changed (the whitespace is layout)

Also changed: the last non-goal and the introduction of `cleanup.md`, the `CleanupPhase` row in `sdd/formatter-architecture.md` (decision only; the guard column is the implementer's), and the ledger.

## Examples for the tests

- FMT-CLEAN-011: all examples, the four code pairs and the prose example of a file without a final line break. The cells the statement adds beyond them: LF and CRLF; `#elif`, `#define`, `#undef`, `#nullable`, `#line`, `#pragma checksum`; a block comment behind a directive (`#pragma warning disable A /* c */···`, skipped text to the compiler); a tab at the end of a message; a message directive without a message (`#warning···`); a region line at node level that stays.
- FMT-CLEAN-007: a file of directives only, with whitespace behind them and blank lines after them.
- FMT-PIPE-035: a directive line inside a part. RH5404 on `class C { void M() {` with `#pragma warning disable CS0168···`, `int x;···`, and `#warning a  b···` in the body keeps the whitespace on both directive lines today and removes it behind `int x;`.
- The existing test `EndOfFileWhitespaceTests.WhitespaceBehindAnEndIfThatEndsTheFileIsKept` pins the old output (`#endif   ` at the end of the file stays) and changes with FMT-CLEAN-011. Its disabled text line keeps its spaces.

## Examples checked

`·` and `→` were replaced by the real characters in every fixture.

- FMT-CLEAN-011, all eight blocks: `scripts/compile-fixture.sh`: 8 compiled, 0 with errors.
- FMT-CLEAN-011, the three formatter pairs: `scripts/format.sh`, twice, the second run changes nothing. The output blocks are left unchanged; the output of the input blocks differs from them only by the whitespace at the end of directive lines, as intended before the change is built.
- FMT-CLEAN-011, the code-fix pair: `scripts/apply-fix.sh RH5404`: `fixed` under LF and CRLF; the result differs from the example only by the whitespace behind the two `#pragma` lines.
- Change doc, the RH5205 example: `scripts/apply-fix.sh RH5205`: `fixed`; the result is the doc's *Before*.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-CLEAN-011, expected until its tests exist.

## Output questions

_None open._ Question 1 is resolved by the earlier answer, and questions 2 and 3 are answered A; `00-lead.md` and the change doc record them.

## Internal choices

- **Cause, not a list.** The requirement is stated as "the whitespace between the last character of a directive line that is not whitespace and the end of that line", with or without a line break behind it. The compiler keeps that whitespace in one of these places: trivia behind the last token with text (`#if X···`, `#line 5 "a.cs"···`), the end of the message text (`#warning a···`, `#error`), trivia behind the last skipped token (`#pragma foo bar···`, `#pragma warning disable A /* c */···`), or the text of a `//` comment (question 2). Alternative: list the directives; rejected, it misses `#pragma foo` and the inactive `#error`.
- **Whitespace that is part of a token's own text** stays unspecified: an unterminated string in a pragma the compiler does not know (`#pragma foo "a···`). Rare shape.
- **`#region` and `#endregion`** stay with the region phase for whole documents (FMT-REGION-004, FMT-REGION-007) and stay as written at node level; the unchanged FMT-PIPE-028 demands that, so it is no question. The cleanup phase owns every other directive line. Alternative: the cleanup phase covers region lines as well; rejected, it contradicts FMT-PIPE-028.
- **`#!` and `#:` lines, and an active `#error`**, are not decided by the requirement: the CLI skips the file with a syntax error. `#error` in an inactive branch is formatted and is covered; the CLI run confirmed that such a file is formatted.
- **FMT-CLEAN-007** says that a file with nothing but directives is left unchanged, while the formatter removes the blank lines behind the last directive there. The requirement now words the sentence as the formatter behaves. Alternative: leave the wording and register the difference.
- **One change doc for both issues**, since they share the cause. No rule page changes: RH5602 already reports these lines and its page needs no word on it.
- The earlier comment on issue 923 that keeps message text as written is agent text. The recorded maintainer answer 7 in `sdd/changes/2026-11/region-directive-separator.md` says that trailing whitespace is always removed and names the other directives as the follow-up; the recommendations rest on it.

- **The cleanup phase owns the removal** at a directive's line end; the phases before it keep the whitespace. Alternative: let the preparation phase drop it while it replaces tabs; rejected, whitespace at a line end has one owner (FMT-CLEAN-010).
- **RH7101 is not listed among the affected fixes** in the change doc: it writes back only the split fields, and a directive inside such a declaration is refused (FMT-UNSUP-010).

## Follow-up candidates

- **RH5602's spec does not say that directive lines are reported.** RH5602-001 names only code tokens and `/* */` comments, while the rule reports the whitespace on every directive line, its message text and its `//` comment included, and `VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective` pins one case without a requirement tag. A clarification of the spec, no visible change. No user code is damaged; no corpus hit in `src/` (Scruffy was not available here, so not checked).
