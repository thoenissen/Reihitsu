# Lead — rh8402-header-line-end

- Issue: thoenissen/Reihitsu#1450 (`agent-filed`; its one comment is agent text too)
- Branch: `claude/eloquent-johnson-0d1btm` (designated by the session); PR: #2512 (draft)
- Lane: `behavior-change` — the issue requests that RH8402 reports a file it accepts today and widens RH8402-003's coverage. Roles: all; none skipped.
- Timing log: `/home/user/Reihitsu/sdd/work/rh8402-header-line-end/timing.log`

## Intake check

Run with `scripts/apply-fix.sh RH8402` on `main`, LF and CRLF, configured header of two `//` lines ending in `// </copyright>`:

- `// </copyright> extra` as the header's last line: `no-diagnostic`. The goal does not hold yet.
- `// Copyright (c) Old Corp.` / `// File note` / blank line / `namespace N;`: the fix replaces both comments and keeps the blank line. The behavior the issue's comment asks to state holds; RH8402-006 says such a run is "not covered". `sdd/specs/analyzer/RH8402.md` does not state it yet.

## Maintainer answers

Output questions asked after the skeptic, in the form `02-skeptic.md` gives them (question 1 with its wider input); all answered as recommended:

1. **1A** — text behind the header on its last line is reported, and the fix replaces all leading comments, notes behind a blank line included. This also confirms the same output for every old header (RH8402-006).
2. **2A** — code behind a `/* */` header on its line is reported, without a fix. `// note` there is reported and removed by the fix.
3. **3A** — with a configured header without the word `copyright`, the fix keeps the old line below the new header (RH8402-005 unchanged), also when the header then appears twice.

These confirm the round 8 decisions (items 20 and 21) that the issue reports in agent text.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | SHARED-FIX-003 names its own exceptions; RH8402-006 overrides it from outside | Add one clause to SHARED-FIX-003 naming the exception | One statement of what a fix may remove | Output of the mixed run is today's; confirmed by output question 1 | 0844e11 |
| 2 | Skeptic | U+FEFF and U+001A behind the header on its last line make an accepted file reported | Keep; one sentence in the change doc, and the test covers the last line too | FMT-CLEAN-012 does not count them as white space | FMT-CLEAN-012 with RH8402-003 decides it like on every other header line | 0844e11 |
| 3 | Spec checker | No requirement states the line break the fix writes between the header and a documentation comment on the replaced run's line | Repair round 1, to the spec author: state it as a clarification | A test asserts it under RH8402-006 | Old headers get this output on `main`, and RH8402-003 forces the line break | 2b66e62 |
| 4 | Repair round 1 | Does the cleaner run again after a Markdown-only repair | Skipped when the repair changes no C# or build file | Nothing to format or build | Internal | - |
| 5 | Repair round 1 | Output for a documentation comment behind a `/* */` header on its line, which answer 2A does not show | Reported; the fix puts the comment on its own line below the header; listed in the PR | Follows answer 2A's reason (the rule without an exception: a line break behind the header) | The unchanged RH8402-006 ends the run at a documentation comment and keeps it, and RH8402-003 demands the line break | 2b66e62 |
| 6 | Repair round 1 | A test for the new RH8402-006 example (old header, documentation comment on its line) | None | `CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced` pins the same line break through the same fix path | Internal | - |
| 7 | Auditor | The code fix knows only `\r` and `\n` as line breaks, so it adds a line break in front of U+0085, U+2028, and U+2029 | Repair round 2 in this run, as one cause: the line terminators the fix recognizes | Newly reported files reach it; the shared helpers exist, so the repair removes copies and adds no special case | Unchanged RH8402-006: the line break that ends the run's line stays, and one is written only when text follows on that line | c0d8e54 |
| 8 | Repair round 2 | `CopyrightHeaderTemplateResolver.NormalizeLineEndings` holds the same short set; first left alone, but the tests of a configured header that ends in U+2028 need it | Taken into this round; all 16 failing tests have to pass (`11-test-implementer.md`) | RH8402-002 and RH8402-005 demand it, the change is small, and it removes another copy | Both requirements already have every line break of the header written in the file's line ending | c0d8e54 |
| 9 | Auditor | A configured header that is itself a `///` or `/** */` comment, with text on its line: reported, and the fix writes the header above it | Kept; listed in the PR | Follows answer 3A's reason: no text of the user is lost | RH8402-005 (unchanged) writes the header in front of a documentation comment | - |
| 10 | Repair round 2 | `ConfigurationManager.IsSupportedCopyrightHeader` splits the header only at `\r` and `\n`, so it accepts `// a<U+2028>b`, whose second line is not a comment; the RH8402 fix then writes `b` as code | Adjacent fix in this round: RH0001 decides "every line" by the line terminators C# recognizes; with a test | A safety rail: the fix result does not compile, in an output this round changes; a few lines, and it removes the last copy the register names for the header | Unchanged RH0001-006: every line of `copyrightText` starts with `//`, because a header that is not a comment cannot start a C# file | 17d8301 |
| 11 | Repair round 3 | A file `main` accepts is reported when its header repeats the configured U+2028 but its first line break is another one (change 6) | Kept; listed in the PR | The header's line breaks are compared in the file's line ending | Unchanged RH8402-002: every line break of the header is written as the file's first line break | c0d8e54 |
| 12 | Repair round 3 | No test covers one of the three characters between two header lines, nor the file of decision 11 | The test implementer adds them, then the cleaner runs | A new spec example and a changed verdict need a test | Internal | dc6e4d2 |
| 13 | Repair round 3 | Cleaner and spec checker one after the other | At the same time | The test file is already formatted; a cleaner change is layout only and would be re-checked | Internal | - |

## Follow-up candidates

- `issue` (a fix result that does not compile): the RH8402 fix writes the header in front of `#!` in a file-based app (CS9378). From `02-skeptic.md`; that order was compiled, the fix itself was not run on such a file. No corpus hit.
- `issue` (a fix result that does not compile): RH0001 checks `copyrightText` before the placeholders are filled in, and for a `/* */` header only its start and end, so it accepts headers that are not one comment, and the RH8402 fix writes the rest as code. Inputs: `"// {company}"` with a `company` value that holds a line break (`"A\nB"`); `"/* a */ b /* c */"`; `"/* {company} */"` with the value `A */ B /* C`. All three run on this branch; on `main`, the first was run and the others were read. From `18-spec-author.md` and `22-auditor.md`. No corpus hit.

## State

Audit of the repair passed on 86e56a1 (`22-auditor.md`). Running: validator (`23`) and issue manager (`24`). Then publish (`squad/lead.md`, section 8): lane check, run note, register, delete the work folder, trigger commit, PR text, ready for review, CI watch. At publishing, the lead updates `squad/deferred/line-start-and-line-terminator-copies.md`: the RH8402 code fix, `CopyrightHeaderTemplateResolver`, and `ConfigurationManager` copies are gone. PR: a rejected header also stops `reihitsu-format`.
