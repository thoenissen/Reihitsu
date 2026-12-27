# Lead — copyright-header-filled-in

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2516 (`agent-filed`: goals are proposals) |
| Lane | behavior-change |
| Branch | `claude/gallant-mendel-n8m0ty` |
| Pull request | #2526 (draft) |

**Lane reason.** The issue changes what RH0001 reports, a visible output that RH0001-006 states today, and names an output question.

**Roles.** spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

**Intake check** (on `main` d8b2b03, `scripts/apply-fix.sh RH8402 <dir> --config <file>`, input `namespace N;`): the goal does not hold yet. All three configurations are accepted and end in `invalid-result`, with LF and CRLF. Headers written:

1. `"// {company}"`, `"company": "A\nB"`: `// A` and `B` on two lines
2. `"/* a */ b /* c */"`: `/* a */ b /* c */`
3. `"/* {company} */"`, `"company": "A */ B /* C"`: `/* A */ B /* C */`

**Order.** The issue's comment asks for this run after thoenissen/Reihitsu#2515; that one is closed and merged (cf0b97b).

## Maintainer answers

Batch 1 (the shape questions of `01-spec-author.md`), answered as recommended:

- 1A: RH0001 checks the header after its placeholders are filled in; it may hold only comments, white space, and line breaks.
- 2A: only the filled-in header counts, so a text that becomes a comment only once filled in is accepted.
- 3A: today's two forms stay and apply to the filled-in header: every line starts with `//`, or the header starts with `/*` and ends with `*/`. The configuration `"// {company}\n// c"` with `"A\n"` becomes an error; the maintainer was shown that it works today.

Batch 2 (`03-skeptic.md`, item 1), answered as recommended (A): a `/* */` header with a directive or code between its comments is an error too, also where it compiles and works today. The header holds only comments, white space, and line breaks. The maintainer was shown `#nullable enable`, `#pragma warning disable`, a complete `#region`, and `using System;` between two comments as configurations that work today and are lost.

Batch 3 (`08-spec-checker.md`, finding 1), answered as recommended (A): a placeholder that has a setting is always filled in, also inside a value and whatever the order of the settings. A placeholder inside its own value stays as written, so `"a": "{a}"` gives `// {a}`. The maintainer was shown, for `"// {a}"`:

| Settings | Before | After |
|---|---|---|
| `a` = `{b}`, `b` = `X` | `// X` | `// X` |
| the same, `b` listed first | `// {b}` | `// X` |
| `b` = `X\nY` listed first, `a` = `{b}` | `// {b}` | error (RH0001) |
| `a` = `{fileName}`, in `C.cs` | `// C.cs` | `// C.cs` |
| `a` = `{c}`, no setting `c` | `// {c}` | `// {c}` |

Batch 4 (`09-spec-author.md`, *Output questions*), answered as recommended (A): only a placeholder that is written out in `copyrightText` or in a value is filled in; one that forms only once another is filled in stays as written. `"// {{a}}"` with `a` = `b`, `b` = `X` always gives `// {b}`.

**No further questions.** With this answer the maintainer said to ask nothing more in this run and to take the lead's recommendation for everything. Every later output question of the run is therefore decided as recommended, recorded under *Decisions taken*, and listed in the PR under `Review notes`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | A file name that breaks the header (U+2028 in the name) | Withhold the RH8402 fix for that file, keep the diagnostic, state it in RH8402-005 by its cause | The result would not compile | SHARED-FIX-003 already demands it; rare input class | - |
| 2 | Spec author | `"// {company}"` with `"A\n/* B */"` works today and becomes an error; the maintainer was not shown it | Error, as answer 3A gives; list it in the PR under `Review notes` | Its second line does not start with `//`, so the rule of 3A gives exactly one output | Answered pattern: 3A | 45d00a63 |
| 3 | Skeptic | Items 2 to 4 of `03-skeptic.md` | Take all three: state change 3 by its cause, correct the `Why:` of RH0001-006, name FMT-CLEAN-012 as the white space at the header's ends | They correct the text and keep today's behavior | 3A decides the indented line; the rest changes no output | - |
| 4 | Skeptic | RH8402-005 withholds by the form too, not only where the result would not compile | Keep the one check | Rare input class, one owner | Withholding for a rare class (`sdd/policy.md`) | - |
| 5 | Skeptic | Who owns "is this filled-in text a comment header" | One owner, used by the configuration check and the RH8402 fix | A copy would be an architecture finding (FC-015) | Internal | - |
| 6 | Spec author | `"// {company}"` with `"A\n#nullable enable"` works today and becomes an error; the maintainer was not shown it | Error; list it in the PR under `Review notes` | Its second line does not start with `//`, and a directive is no comment | Answered patterns: 3A and batch 2 | 212283df |
| 7 | Spec author | Accept the change doc | Accepted with the skeptic's amendments | Every visible change it lists is answered or covered by rows 1, 2, 4, 6 | All listed changes are decided | 212283df |
| 8 | Spec checker | RH8402-005 holds two decisions with different reasons (finding 2) | Split: the withheld fix gets a requirement of its own with a new ID, and its tests are retagged. Replaces the placement in row 1 | `sdd/README.md` makes them two requirements | Spec structure only | 0be45a9d |
| 9 | Spec author, round 1 | A setting whose name holds a brace: `"// {{my key}}"` with a setting `{my key}` is filled in today | A as recommended: a placeholder's name holds no brace, so it stays `// {{my key}}`; list it in the PR under `Review notes` | One reading of braces, independent of the settings | Visible; decided under the maintainer's go-ahead to take the recommendation | 6c705b13 |
| 10 | Test implementer, round 1 | Many settings that all name each other make the header grow faster than exponentially | No limit is added | Nobody writes such a configuration, and the author of the configuration is the only one it affects | No output changes | - |
| 11 | Auditor | Which placeholders need a setting: `"// {my key}"` without a setting is not reported, while RH0001-006 with RH8402-010 demands one | Keep today's output, as recommended: only a placeholder with an identifier name needs a setting; other text in braces is header text unless a setting has that name. State it in RH0001-006, pin it with a test, list it in the PR under `Review notes`; the register candidate is dropped | Reporting such names would turn working headers with literal braces into errors | Visible, unchanged from `main`; decided under the maintainer's go-ahead to take the recommendation | 0fd25058 |

## Follow-up candidates

- `register` (no corpus hit, no user text lost): RH8402 reports and inserts again after every format an accepted header that the formatter changes, such as `"  // a"` (`03-skeptic.md`).

## State

Audited SHA: b2007ab8 (findings, `15-auditor.md`, one medium; repair round 2); 0da63d7c (pass, repair delta). Last step: `01-spec-author.md` (shape question). Then `02-spec-author.md` (change doc and spec diff). Then `03-skeptic.md` (proceed). Then `04-spec-author.md` (amended, change doc accepted). Then `05-test-implementer.md` (36 new tests fail as specified). Then `06-implementer.md` (tests pass). Then `07-cleaner.md` (clean, Release build green). Then `08-spec-checker.md` (two findings). Repair round 1 is running: `09-spec-author.md` is written (RH8402-009 and RH8402-010 added). Then `10-spec-author.md` (batch 4 added). Then `11-test-implementer.md` (29 new rows fail as specified). Then `12-implementer.md` (tests pass). Then `13-cleaner.md` (clean). Then `14-spec-checker.md` (consistent). Then `15-auditor.md`. Repair round 2: `16-spec-author.md` and `17-test-implementer.md` written (tests pass). `18-cleaner.md`: clean. `19-spec-checker.md`: consistent. `20-auditor.md`: pass. Next step: validator, then publish (section 8).
