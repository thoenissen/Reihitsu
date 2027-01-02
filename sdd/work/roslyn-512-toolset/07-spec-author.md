Role: spec author
Commit: c53082d707042bd6851e7f3c350a73ffb312f471
Verdict: spec written

Clarification of maintainer answer 1, as decision 6 states. No change doc, no new requirement ID, no rule page, no resource text.

## Changed requirements
- FMT-PIPE-005 — Code with syntax errors is left untouched — clarified: the Roslyn version that parses the file decides what an error is; 5.12 reports CS9378 for every `#!` line in a branch the build does not compile, so the file is left untouched there, without an exception. One new example.
- FMT-CLEAN-011 — No whitespace at the end of a directive line — clarified: the example with `#!` names its condition; its blocks are unchanged.
- FMT-TAB-002 — Tabs inside directives become four spaces each — clarified: the same for its example with `#!`. `FMT-PIPE-005` is added to the spec's `Uses` row.

Checked and left unchanged, because they are true under 5.12:
- RH5601-001 and RH5601-002, the two examples with an inactive `#!`: the rule reports in a file with a syntax error too (it does not use SHARED-JOIN-002).
- The sentences on `#!` in the normative text and `Why:` of FMT-TAB-002 and RH5601-002: they say how the text of the line is read, which did not change.
- RH8402: none of its `#!` lines stands in a branch the build does not compile, and both versions read an active one alike (06-test-implementer.md).
- SHARED-FIX-011, SHARED-JOIN-002, CLI-008: they follow from "a syntax error" as written.

## Examples for the tests
FMT-PIPE-005 (the new example: unchanged with the `#!` line, formatted without it). The withheld fix of decision 7 belongs to SHARED-FIX-011.

## Examples checked
All on this branch, Roslyn 5.12. Every input with the `#!` line has the compiler errors CS9378 and CS9314 at that line and no other; every input without it compiles (`scripts/compile-fixture.sh`).
- FMT-PIPE-005 — `scripts/format.sh`: skipped with the `#!` line; without it, `int   _a;` becomes `int _a;`. Matches.
- FMT-CLEAN-011 — `scripts/format.sh`: both blocks skipped as written; without the `#!` line, the first becomes the second. Matches the new text. The phase's own output is covered by `DirectiveLineEndWhitespaceTests`.
- FMT-TAB-002 — the same result for its two blocks. The phase's own output is covered by `VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveFileBasedProgramDirective`.
- RH5601-001, RH5601-002 — `scripts/apply-fix.sh --diagnostics-only RH5601` refuses the inputs as `parse-error`; without the `#!` line, the diagnostics are the examples'. With it, `RH5601UseTabsCorrectlyDirectiveTests` shows them.
- `scripts/test.sh --project formatter`, filter `DirectiveLineEndWhitespaceTests|TabReplacement`: 148 passed. `--project analyzer`, filter `RH5601`: 185 passed. `--project architecture`, after the edits: 375 passed.

Not run by me: Roslyn 5.13. That it reports no error for the line is the measurement in 06-test-implementer.md; the specs name no version for that side.

## Output questions
_None._ Every case found is covered by answer 1.

## Internal choices
- The rule is stated once, in FMT-PIPE-005, and the two examples refer to it; the alternative was to repeat it in each.
- The text says "the Roslyn version that parses the file", not "the version Reihitsu is built on": in an editor, the analyzers and code fixes run on the host's compiler.

## Follow-up candidates
_None._
