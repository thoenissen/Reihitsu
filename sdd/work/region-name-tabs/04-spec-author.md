Role: spec author
Commit: f889c92
Verdict: change doc written

The answers of batch 2 are in the change doc and the specs, and the five wording repairs are done. Every visible output change the change doc lists has the maintainer's answer, so its status is `Accepted`. `→` marks a tab in this file.

| Change doc, *Visible output changes* | Answer |
|---|---|
| 1 region text, the formatter | batch 1, 1A |
| 2 region line that is part of a string in another build | batch 2, 2A |
| 3 text of any other directive, the end of the text included | batch 1, 2A; `#warning→a` and `#pragma foo a→// b` by its reason (decision 4) |
| 4 `#:` and `#!` | batch 2, 1A |
| 5 the other code fixes | batch 1, 3A; the `#:` and `#!` rows also batch 2, 1A |
| 6 the general notes | batch 1, 3A |

## Changed requirements

Changed in this round:

- RH5601-001 — Every tab in the code is reported — changed (the boundary stated by its cause: whitespace the compiler reads next to a token of the directive; `#:` and `#!` example)
- RH5601-002 — Tabs in literals, comments, the text of directives, and disabled text are not reported — changed (the same cause; the kinds of text are explanation; the sentence that limited it to four kinds is gone)
- FMT-TAB-002 — Tabs inside directives become four spaces each — changed (the same cause; `#:` and `#!`; a region line that is part of a string in another build; the end of a region's text)
- FMT-TAB-003 — Tabs in literals, comments, and disabled text are kept — changed (the end of a region's text excepted)
- FMT-CLEAN-011 — No whitespace at the end of a directive line — clarified (region text excepted)
- SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports — clarified (every other directive's text, `#:` named)
- RH5111-007 — retired, status note corrected

Changed in the earlier draft and unchanged now: RH5601-004, FMT-REGION-002, FMT-REGION-004, FMT-REGION-008, FMT-PIPE-002, FMT-PIPE-019, SHARED-DIAG-003. No requirement ID is added or retired. Outside the requirements: the introduction of `tab-replacement.md` (lost comma) and a non-goal of `cleanup.md`.

## Examples for the tests

Every example is in the spec under its requirement, or in the change doc. *Today* is what `main` gives, so a test that expects the specified result fails or passes before the change as stated.

| # | Requirement | Example | Specified | Today |
|---|---|---|---|---|
| 1 | RH5601-001 | region names and labels, active and not compiled | every tab reported | the same |
| 2 | RH5601-001 | every other directive (`#pragma`, `#warning`, `#line`, unknown pragma, tab at the end of the `restore` line) | tabs next to a token reported, tabs in the text not | every tab reported |
| 3 | RH5601-001 | `#!→/usr/bin/env→dotnet`, `#:→package→Foo`, not compiled | the first tab of each line reported | both reported |
| 4 | RH5601-002 | the text of directives, active and not compiled, `#:` and `#!` included | none reported | all 13 reported |
| 5 | RH5601-002 | tab at the end of a comment and of a message | RH5601 silent, RH5602 reports | both report |
| 6 | RH5601-004 | region name and a `#pragma` with a comment | the tab in the comment stays | it becomes four spaces |
| 7 | FMT-TAB-002 (with FMT-REGION-002, FMT-REGION-004, FMT-REGION-008) | descriptions and labels, active and not compiled | four spaces each | tabs kept |
| 8 | FMT-TAB-002 | every other directive | as shown | the same |
| 9 | FMT-TAB-002 | `#:` and `#!` | only a tab directly behind the marker replaced | the same |
| 10 | FMT-TAB-002 | region lines inside `@"` in a branch not compiled | four spaces each | tabs kept |
| 11 | FMT-TAB-002, FMT-PIPE-019 | `#region Na→` and `#endregion // Na→` through the preparation phase, then the whole pipeline | four spaces at the end after the phase; `#region Na` and `#endregion // Na` in the output | the phase keeps the tab; the output is the same |
| 12 | FMT-CLEAN-011, FMT-TAB-003 | tab at the end of a comment, a message, skipped text, and the text behind `#:` and `#!`, through the preparation phase, then the whole pipeline | kept by the phase, removed in the output | the same |
| 13 | SHARED-FIX-015 | RH5103 with the tab behind `#endregion //` | no fix | no fix |
| 14 | SHARED-FIX-015 | RH5103 with tabs in the comment behind `#pragma` and in the message of `#warning` | fix offered, tabs stay | no fix |

Change doc:

- Section 2 is the string case with a bare `#endregion`. Example 10 has `#endregion // Na→me` already, on purpose: the text behind a bare `#endregion` of such a line is what the follow-up candidate of `03-skeptic.md` is about, so a test should not pin it. Assert the tab on example 10.
- Section 4 is the full `#:` and `#!` case with the RH5601 fix. Today the fix replaces all six tabs; specified are two.
- Section 5 has a table of the only tab in the file per directive, with RH5103 as the rule; its input is the block above the table with the first line exchanged. For the `#:` and `#!` rows, put the line between `#if NEVER` and `#endif`: an active one does not compile without a parser feature.

An active `#:` or `#!` needs the parser feature `FileBasedProgram`. The specified result is the same there; the CLI skips such a file as a whole.

`#warning` in an example raises CS1030, a warning.

## Examples checked

Fixtures lay outside the repository, one file per block. The change is not built, so an *after* that differs from today was checked on the nearest input the present code decides the same way.

- All 38 `csharp` blocks of `RH5601.md`, of FMT-TAB-002, and of the change doc: `scripts/compile-fixture.sh`, 38 compiled, 0 with errors. The blocks of SHARED-FIX-015 are unchanged since the earlier draft, where they compiled.
- The same 38: `scripts/format.sh` twice; the second run changes nothing. It refuses one file, an unchanged example of RH5601-001 with a comment inside a variable declaration (FMT-UNSUP-004).
- Example 1: `apply-fix.sh --diagnostics-only RH5601` reports the marked tabs today.
- Examples 2, 3, 4: the tabs that `format.sh` replaces are exactly the marked ones, apart from the tab at the end of the `restore` line, which it removes; it keeps every other. In example 4 it changes no tab.
- Example 5: RH5602 reports both, and `format.sh` removes them.
- Example 6: `apply-fix.sh RH5601` replaces the region tabs and the marked `#pragma` tab as shown; it also replaces the one in the comment, which is the change.
- Example 7: the output, with spaces for the tabs, is stable; with the tabs, they stay today.
- Example 8, 9: `format.sh` gives the output shown, byte for byte in example 9.
- Example 10: the output with spaces is stable under `format.sh`; the input is unchanged by it today, and RH5601 reports both tabs.
- Example 11: `format.sh` gives `#region Na` and `#endregion // Na`; RH5601 and RH5602 both report each tab. The text after the preparation phase alone follows from FMT-TAB-002 and is not measured.
- Example 12: `format.sh` removes the tab behind `#!abc`, `#:package Foo`, a comment, and a message. The text after the preparation phase alone is not measured.
- Example 14 and the `#:` rows of section 5: `apply-fix.sh RH5103` gives `no-fix-offered` today for `#:→package Foo`, `#:package→Foo`, and `#:property A=1→2`; with spaces instead, `fixed`.
- Change doc, *before* blocks: section 2 is `format.sh`'s output today, section 4 has six diagnostics and the fix replaces all six.
- `apply-fix.sh RH5601` stops as `not-converged` on three files because they hold 12 or 13 tabs and the script applies at most 10 fixes one by one.

`scripts/test.sh --project architecture`: 368 passed, 0 failed (before a last rewording of one sentence in FMT-TAB-002 that changes no requirement-ID reference).

## Output questions

_None._

## Internal choices

- The five wording repairs (decision 5) are taken, each worded anew. RH5601-002 and FMT-TAB-002 give the cause as the rule and the kinds of text as explanation. Alternative: a closed list.
- FMT-TAB-002 names the region line that is part of a string in another build, because the tab there is decided; what the region phase does to such a line stays unmentioned in the specs, as an open defect. The change doc says only that this change does not touch it.
- Decision 6 needs no spec edit: no spec or change doc names FMT-CLEAN-003 for this rule, SHARED-FIX-003 has no exception, and RH5601-003 and RH5601-004 already keep one fix per tab.
- `documentation/rules/RH5601.md` and `general-notes.md` stay as they are in the earlier draft: the general notes' sentence holds for `#:` and `#!` too.

## Follow-up candidates

_None_ new. The candidate of `03-skeptic.md` is unchanged. After this change, the region-name tab of such a line is a further symptom of it, and FMT-TAB-002 has to change with it if the fix leaves such lines as written.

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It asked for status `Accepted` only if every listed change is answered, which the table at the top checks.
