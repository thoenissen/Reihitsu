# Lead state: directive-final-line-break

- Issue: thoenissen/Reihitsu#1082, `agent-filed` (goals are proposals). Related: thoenissen/Reihitsu#1040 (Q1, Q3).
- Branch `claude/amazing-thompson-8v5wp5`, draft PR thoenissen/Reihitsu#2456.
- Lane: **behavior-change** — FMT-CLEAN-007 changes, so a change doc comes first. Roles: all; none skipped.

## Intake check

The goal does not hold on `main` (`dedcf31`). Fixtures run through `scripts/format.sh`, then `scripts/apply-fix.sh --diagnostics-only RH5603` on its output (LF and CRLF alike):

| Input's end | Formatted end | RH5603 on the formatted file |
|---|---|---|
| `#pragma warning restore CS1591⏎⏎` | keeps one `⏎` | reported |
| `#if NEVER⏎int ignored;⏎#endif⏎` | keeps `⏎` | reported |
| `#pragma warning restore CS1591 // end⏎` | keeps `⏎` | reported |
| `/// x⏎` | keeps `⏎` | reported |
| `/// x` (no final break) | none | not reported |
| `#if NEVER⏎#endif` (no final break) | none | not reported |
| only `#pragma warning disable CS1591⏎···` | `#pragma warning disable CS1591⏎` | reported |
| only `#pragma warning disable CS1591⏎⏎⏎` | `#pragma warning disable CS1591⏎` | reported |

## Issue text and comments

The issue and its comments state decisions attributed to the maintainer (2026-10-18, 2026-11-14), but the text is agent-written (`sdd/policy.md`, *Issue intake*), so the visible changes are confirmed as output questions. The comments add two cases to the issue: a file whose last content is a `///` comment, and a file without tokens besides directives, including one whose last line holds only whitespace.

## Maintainer answers

The maintainer accepted the recommendation, option A, for all three output questions:

1. A file that ends in a directive: the formatter removes the final line break (not in a file with an active `#error`, which is not formatted).
2. A file that ends in a `///` comment: the formatter removes the final line break.
3. A file that holds no code (only directives, only a `///` comment, or wholly inside `#if … #endif`): the formatter removes the final line break.

RH5603 stays as it is in all three.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Full draft without a separate shape question first | Accepted | The questions are confirmations of a proposed answer; their neighbours are in the same batch | All three outputs are asked before any test | c256047 |
| 2 | Spec author | Where the `///` rule goes | FMT-CLEAN-006, no new requirement | One owner for a comment that ends a file | Spec structure only | c256047 |
| 3 | Spec author | How RH5603 gains the case | RH5603-001 and -002 are widened, no new requirement | Same decision for a directive as for a token | The analyzer does not change | c256047 |
| 4 | Skeptic | FMT-CLEAN-007 and files the formatter skips | State the syntax-error cause once; it covers an active `#error` and a missing `#endif` | By the cause, not by a list | Such files are skipped today and stay so | c722ee8 |
| 5 | Skeptic | Whitespace inside an unclosed `///` tag at the file end | It stays wherever it stands in the comment | Text of the comment, as today | Output unchanged from `main` | c722ee8 |
| 6 | Skeptic | RH5603-001 and a file of only line breaks and whitespace | Include it | Clarification of what the rule reports today | The analyzer does not change | c722ee8 |
| 7 | Skeptic | The issue's regression tests are too narrow | Add `///` (closed and unclosed XML), files without code, CRLF | The change covers them | Tests only | test implementer |
| 8 | Spec author | Row 5 against FMT-DOC-006 | Narrowed: whitespace behind the content of the last `///` line stays; a last line of only `///` and whitespace is FMT-DOC-006's | FMT-DOC-006 is unchanged and strips it today | Output unchanged from `main` | c722ee8 |
| 9 | Spec author | Row 6 also needs RH5603-003 and -004 | Accepted | Span and fix result were undefined for a file of only line breaks and whitespace | Both describe today's behavior | c722ee8 |
| 10 | Implementer | How the line break of a final `///` comment is removed | The comment is parsed again from its text without the line break | The token that holds the break depends on where the XML ends; the alternative is one case per place | Text output is the same either way | 5c90b2d |
| 11 | Repair round 1 | Re-run the cleaner and the spec checker after a repair of seven test tags? | No; the lead ran the Release build, and the auditor reads the final tree in full | The repair adds one attribute to seven tests and nothing else | No output, assertion, or text changes | 45fc03c |

## Follow-up candidates

| Candidate | Handover | Mark |
|---|---|---|
| Two `///` comments separated by a blank line at the end of a file: correct text, but the tree from `BlankLinePhase` on does not parse back to itself (FMT-PIPE-021) | 05-test-implementer | `register`: damages no user code; no corpus hit (`src/`: 05; `thoenissen/Scruffy` holds no file that ends in `///`: 02-skeptic) |

## Audit

Passed, full audit, no findings. Audited SHA: `fcc243fd6ca2b898c31c63074fb0c47216cd688b`, base `dedcf31`.

## Next step

Validator (`11-validator.md`), then publish (section 8): note, one register entry, delete the work folder, trigger commit, PR text, ready. No candidate is marked `issue`, so no issue manager.
