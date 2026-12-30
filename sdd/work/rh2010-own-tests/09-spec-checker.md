Role: spec checker
Commit: 41c6ada6
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The cleaner's later commit 941da381 was not checked.

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ForHeaderLayoutTests.cs:566`, `AuthoredLineBreaksBetweenThePartsOfAHeaderThatFitsAreJoined` | Keeps `FMT-BREAK-051` (a statement's own `;`). Every `;` its six rows move is one of a `for` header, and the requirement's first condition says those "separate its parts and end no statement; FMT-BREAK-041 joins the gaps behind them, and FMT-BREAK-099 those in front of them". The sibling part has no such row either and dropped the tag. Remove it; `StatementSemicolonJoinTests` covers the requirement. The original's rows had no statement `;` either, so the tag was already wrong before the split. | test implementer |
| 2 | 8 | `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5601UseTabsCorrectlyFormatterTests.cs:436`, `:460`, `:520` (active without and with a text of their own, inactive without one) | Keep `FMT-CLEAN-011` (whitespace at the end of a directive line is removed), but no row of these three parts has a tab or other whitespace at the end of a line. The other parts have such rows. Note that the shared helper runs the tab replacement phase alone, so those rows show only that the phase leaves the trailing tab (or turns a layout tab into spaces), not the removal. | test implementer |
| 3 | 8 | The same file, `:499`, the active `#region` part | Keeps `RH5601-002` (tabs in text are not reported), but its one row marks every tab as reported (`»`, no `→`), and the requirement excepts `#region` and `#endregion` text. The inactive region part is fine: its helper adds a line of disabled text with unreported tabs. | test implementer |

## Checked

1. ok: no intended behavior changes; no change doc needed. `sdd/changes/2026-12/test-data-row-limit.md` says the repository is exempt "in this change", which is a record of that change and stays true.
2. ok: no spec diff. No spec, `.editorconfig` comment, or `scripts/README.md` statement was found that the removed exemption made untrue. `scripts/README.md` names `EditorConfigReportsDesignRuleAsWarning`, which holds the RH2008 and RH2111 rows.
3. ok: no IDs added or changed.
4. ok: no spec header touched; architecture run below.
5. ok: no user documentation affected.
6. ok: no spec author or skeptic; no output question and no follow-up candidate is open.
7. ok: no spec diff. `scripts/test.sh --project architecture`: Failed: 0, Passed: 368, Skipped: 0, Total: 368.
8. Findings 1 to 3. Otherwise ok, see below.
9. ok: the only `sdd/work/` folder is `rh2010-own-tests`.

## Tags of the split methods

A throwaway Roslyn program listed every test method of the changed files at `origin/main` and at 41c6ada6, with its tags, rows, and reached body; a script assigned each part to its original by class, rows, and body.

- No part carries a tag its original did not.
- No original lost a tag altogether, and every `[DynamicData]` method has the tags it had.
- 13 parts, all in `Reihitsu.Formatter.Test`, dropped tags. Each drop is right by the requirement's text:
  - `FMT-BREAK-100` (the `for` header part of the joined-construct test) and `FMT-USING-010` (comments above members): no tuple, no using directive.
  - `FMT-BLANK-019` (two tuple parts): no blank line in front of a closing token.
  - `FMT-BREAK-094`: no construct with a single element.
  - `FMT-BREAK-001` (`for` header with a multi-line construct): no comment, directive, or disabled text.
  - `FMT-INDENT-034` (three `orderby` parts): the continuation lines are ones another indentation requirement places; a sibling keeps the tag.
  - The two `for` header parts and the three tuple parts: none has a row with the construct the dropped `FMT-BREAK-*`, `FMT-BLANK-019`, or `SHARED-CHAIN-005` tag names.
- No method under `tests/` among the changed files has more than 10 data rows.
