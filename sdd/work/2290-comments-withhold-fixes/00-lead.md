# Run 2290-comments-withhold-fixes

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2290 (`agent-filed`: its goals are proposals; the general rule it reports is described there as the maintainer's decision, its scope as not decided) |
| Branch | `claude/charming-thompson-teot3b` |
| Pull request | #2487 (draft) |
| Lane | behavior-change — a new general condition for offering code fixes, with a change doc |
| Roles | all of the lane, none skipped |

## Intake check

Run on `main` at c0c1e29 with `scripts/apply-fix.sh`, LF and CRLF alike. The goal does not hold yet.

| Input | Rule | Result on `main` |
|---|---|---|
| `a++; /* note */ if (a > 0) { }` | RH5002 | fix offered: `a++; /* note */`, blank line, `if (a > 0) { }` |
| `a++; a += 2; // sum` | RH5103 | fix offered: `a++;` / `a += 2; // sum` |
| both lines, and `int _count; // number of items` | RH5104 | fix offered for each; every comment moves above its line |

RH5103 also leaves `a++; /* note */ if (a > 0) { }` reported without a fix today.

## Context

- The sibling rule for tabs (thoenissen/Reihitsu#2291) is on `main`: `sdd/changes/2026-12/tabs-withhold-fixes.md`, SHARED-FIX-015 and SHARED-FIX-016.
- The triage comment on the issue is agent text. It says the run asks the scope question (A: only the lines the fix changes; B: the whole document).

## Maintainer answers

Batch 1 (shape questions 1 to 7 of `01-spec-author.md`, same numbers and labels): the maintainer took every recommendation, so 1A, 2A, 3A, 4A, 5A, 6A, 7A. This also confirms the general rule the issue reports.

| # | Answer |
|---|---|
| 1A | A comment withholds only the fixes that change its line |
| 2A | Every kind of fix is withheld, renames and fixes within a line included |
| 3A | A line that is only moved or re-indented does not count as changed |
| 4A | Every comment RH5104 reports counts, also one RH5104 has no fix for; no other comment counts |
| 5A | The same holds where RH5104 is turned off |
| 6A | Complete list of fixes that stay offered: RH5104, RH5601, RH6025, RH8401, RH3201 |
| 7A | Only comments in the file of the diagnostic count, on every line the fix changes there |

Batch 2 (numbers 8 to 13): the maintainer took every recommendation, so 8C, 9A, 10A, 11A, 12A, 13B.

- **8C** — RH5104 fix: a comment behind the last line of a wrapped statement or member goes above the line on which that statement or member starts, when its last line starts inside it and not with a closing brace (`03-skeptic.md`, question 1, option A). In addition, a comment behind the last line of a base list goes above its type declaration, and one behind the last line of a switch arm above the arm:

  ```csharp
  // base
  class Derived
      : Base
  ```

  ```csharp
                     // arm
                     1 =>
                         2,
  ```

  Shown as unchanged from today: a comment behind a line in the middle (`N(a, // inside`) goes above that line; one behind a closing brace on its own line (`} // brace`) goes above the brace. Reason given to the maintainer: the RH5104 fix is the way to get the other fixes back, and C covers every wrapped shape found where the formatter refuses the file after the move.
- **9A** — RH5104 fix: a comment behind a member with an attribute or a documentation comment above it goes above both:

  ```csharp
      // attributed
      [Obsolete]
      private int _a;

      // documented
      /// <summary>
      /// Number of items
      /// </summary>
      private int _b;
  ```

  Reason given: the formatter accepts the result, and neither RH5033 nor RH5034 reports it.
- **10A** — RH5604 and RH5603 stay offered: the line break behind the comment does not belong to the line.
- **11A** — entry 8 of the change doc is confirmed: no fix is offered in any of its rows.
- **12A** — `general-notes.md` gets the text of `03-skeptic.md`, question 2, option A; the examples of RH5409 to RH5411 move their comment onto its own line.
- **13B** — a comment on a line with code is not declared unsupported.

Batch 3 (numbers 14 to 18): the maintainer took every recommendation, so 14A, 15A, 16A, 17A, 18A. 14 to 17 are the questions of `04-spec-author.md` with the same options, inputs, and boundaries.

- **14A** — behind an accessor, or an element of a comma-separated list, that spans lines: above the line on which it starts.
- **15A** — behind the first line of a member with attributes or documentation above it, or behind an attribute list below documentation or another attribute list: above both.
- **16A** — behind an embedded statement without braces, or the statement behind a label: above that inner statement.
- **17A** — behind the last token of a statement or member that ends with a string over several lines: above the statement or member.
- **18A** — the change doc's entry 12 is confirmed: no RH5104 fix where the new place would stand with another member, in front of another comment, outside the comment's directive branch, or would make the comment documentation. Shown as the complete list of causes.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | How the changed lines are found | Compare the document with the fix's result, after a cheap check that the document holds a reported comment | A prediction in every provider would drift from the fix | 1A and 3A decide every output | |
| 2 | skeptic | Two equal lines, or a comment holding blank lines | A line is judged by what happens to that line; a line that holds only comment text is unchanged as long as the comment is | The draft's wording is ambiguous there | 1A and 3A decide both cells | |
| 3 | skeptic | A fix that changes no text (RH4001 renames the file) | A test, no new wording | "Changes a line" already gives "offered" | No line changes | |
| 4 | skeptic | The goal "delete the comment special cases" | Delete only the cases no input reaches any more; the PR says so | Own-line comments, directives, and comments in multi-line interpolated strings still reach the others | No output changes | |
| 5 | skeptic | Comment inside a multi-line interpolated string, declared unsupported | Not raised: it deletes nothing, so `sdd/policy.md` rules the declaration out | A shape that deletes nothing is not declared | The option does not exist | |
| 6 | spec author | Cases that follow 8C and 9A | The first table of `04-spec-author.md`, *Cases that follow an answer*, except its two withheld rows, which question 18 covers | The reasons of 8C and 9A give one output for each | The answers cover them as patterns; the PR lists them | 02a95cb |
| 7 | spec author | Change doc | Accepted | Skeptic has run, every visible output change is answered | Answers 1 to 18 | 92170d9 |
| 8 | spec author | `catch { } // c`, and a one-line block below `finally`, `checked`, or `unsafe` | The output stays that of `main`, above the comment's line | 16A's reason: the comment stays with the branch it was written in | Follows 16A; the output does not change | 92170d9 |
| 9 | spec author | Other cases that follow an answer, such as `int _a; int _b =` / `1; // c` (no fix) | As the table in `05-spec-author.md` | The reasons of 8C, 9A, and 14A to 18A give one output for each | Covered as patterns; the PR lists them | 92170d9 |
| 10 | test implementer | Casing Fix All: `protected int Total; // c` beside `protected int total;`, both to `_total` | Neither is renamed; the group is skipped whether or not a member is withheld. Stated in SHARED-CASING-010 and pinned by a test | SHARED-CASING-010 skips every member of a group of reported names, and a withheld name is still reported | An unchanged requirement decides it, and `main` does the same for a member withheld by a tab (SHARED-FIX-015) | |
| 11 | implementer | RH5114-003 still says that the fix keeps a comment behind the previous directive | The sentence goes, with its reason | No input reaches it: the fix always splits that line, so SHARED-FIX-017 withholds it | 11A and 2A decide the output | |
| 12 | implementer | `a++; [Obsolete]` / `void L() { } // l`, and `a++; b =` / `1; // c`: the comment goes above `a++;` | Stays offered, RH5104-007 is not widened | 18A was confirmed as the complete list of causes and names only another member; a local function is a statement and is treated like one | 18A and 8C decide it; the PR lists both inputs | |
| 13 | implementer | Two equal lines in the changed part, only one with a reported comment, and the fix loses one of them | The fix may be withheld; SHARED-FIX-017 states it | A rare class is refused rather than reasoned about (`sdd/policy.md`, *Code-fix coverage*) | A refusal of a rare class needs no question | |
| 14 | implementer | New type `CommentLineUtilities`, new protected property on the provider base, a Fix All up to about three times as long in a file with a reported comment | Accepted; for the joint Fix Alls corrected by decision 20 | Decision 1 needs the fix's result; files without such a comment pay only the lookup | No output changes; the PR states the cost | dbc5260 |
| 15 | spec checker | Follow-up for a gap the RH5104 fix writes a comment into and the formatter refuses (`1 /* one */;` over lines) | None | 14A shows this output and leaves it as it is today, and the spec now states it as intended | The maintainer answered it | |
| 16 | lead | `/***` comments are ordinary on `main` since #2488 | They count under SHARED-FIX-017 wherever RH5104 reports them; examples and tests of #2488 whose fix changes such a line expect no fix | 4A: exactly the comments RH5104 reports count | 4A and 11A decide it | |
| 17 | spec checker | No third spec check after the two repairs of `16` (a list in the change doc, one RH5602 test, one tag removed) | The auditor reads both in its full audit; the architecture tests passed on each | A list and a test; no requirement changed | No output changes | 42a7c3c, d04a51b |
| 18 | auditor (finding 1) | Code that is no member itself (declarator, parameter, statement, accessor, arm, list element, attribute list) and starts on a line that starts with another member, or with the header of its own type | No RH5104 fix: the target line is not the comment's line and starts with code outside the member that holds the comment. RH5104-007 names this cause. Decision 12 stays | 18A's reason: the comment would stand with another member | Follows 18A as a pattern; the PR lists it | |
| 19 | auditor (finding 2) | `/** d */ int _b =` / `1; // c`: no fix, though RH5104-007 offers it | The code follows the requirement, the fix is offered above the declaration's line | 18A was confirmed as the complete list of causes, and this is none of them | An unchanged requirement decides it | |
| 20 | auditor (finding 3) | A joint Fix All is quadratic in a file with one reported comment | The joint fix is applied once and returned when it changes no line of a reported comment; only otherwise is each diagnostic compared. The remaining cost, when a comment is on a changed line, is accepted | The common case costs one application again; the other needs hundreds of diagnostics in one file to be felt | The result is the same | |
| 21 | auditor (finding 4) | Comment guards no test isolates any more | One no-fix test per guard the auditor names, with a comment that does not count under SHARED-FIX-017 | Without them a regression would delete comments unseen | Tests only | |
| 22 | spec author | How decision 18 is judged | The three internal choices of `20-spec-author.md`: per step of RH5104-010, so `int _s; int _t; // t` below documentation keeps its fix; top-level statements and namespaces are no members; a brace in front counts as code outside | Decision 18 read literally would refuse what 15A offers | 15A, 18A and decision 9 decide each | ade4b4f |
| 23 | implementer | `/** x */ a =` / `1; // c`, whose `/** */` documents nothing, is untested | One no-fix test (`23-test-implementer.md`) | The first paragraph of RH5104-007 refuses it | An unchanged requirement decides it | |
| 24 | implementer | `/// <summary>a</summary>` / `int _a; } // type end`: no fix | Stays; RH5104-007 says it (finding 1 of `24`) | RH5104-010 goes to the type's first line, and the inner member's documentation stands in between (18A: in front of another comment; 9A excepts only the member's own documentation) | Follows 18A as a pattern; the PR lists it | |
| 25 | lead | `main` moved to da0ea35 (#2486: a documentation comment that documents nothing is an ordinary comment everywhere), 15 conflicts | Merge before the audit of the repair, so that one audit covers both | The PR could not be merged otherwise | 4A and 11A decide the cells where both meet: such a comment counts wherever RH5104 reports it | |
| 26 | implementer | Our `CommentLineUtilities` has the name of a class #2486 added to `Reihitsu.Core` | Ours is `ReportedCommentLineUtilities` | Two classes of one name would confuse every reader | Internal name | 1b239e0 |
| 27 | auditor (finding 5 of `31`, repeats the class of finding 4) | Six more comment guards no test isolates. Architecture finding (`squad/findings.md`, *A repeated class*) | No structural change: the code is right and no components disagree. The class is closed by its enumeration: one no-fix test per row of finding 5, and the one site the auditor did not mutate, `StatementBracesCodeFixProviderBase`, is mutated and gets a test where none isolates it | A refusal has nothing to refuse, only tests are missing | Tests only | |
| 28 | lead | What runs after the tests of decision 27 | An audit of those tests alone, at the same time as the validator; no further cleaner or spec check | They add no-fix tests and nothing else; the test implementer formats them and the validator builds | Tests only | |
| 29 | auditor (finding 6 of `33`, repeats the class) | RH5402's own `guardSpan` is isolated by no test | One no-fix test, plus the hint of `33`: a `/** */` comment over lines behind a body in `StatementBracesCodeFixProviderBase`. `33` missed one more, RH5203, which `35` found and pinned while mutating every comment check no handover names. A check hidden behind a helper whose name does not show it may remain; that rest is accepted | The code is right, only tests are missing | Tests only | |
| 30 | lead | The validator was stopped after its build | It starts again on the tree with the test of decision 29 | It has to run on the final tree | No output changes | |
| 31 | validator (`34`) | Cost test `ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange`: ratio 16.7, bound 16, once; 6 of 6 repeats by the lead passed on an idle machine. The default set passed whole | Repair round 2: find out whether the growth is the production code's or the measurement's, then repair that. The bound is not simply raised | A test at its bound fails CI at random, or hides a cost that is not linear | No output changes | |
| 32 | auditor (`38`, pass) | Two wrong documentation comments in the cost test file | The cleaner corrects them, proven text-only; no further audit | `squad/lead.md`, section 7 | Comments only | |

## Follow-up candidates

- Cleanup, test code only (`21`): the cost test classes of RH8205 and RH5107 each keep a private copy of the diagnostic provider that `Base/FixedDiagnosticProvider.cs` now holds. `register`, unless `findings.md` puts it in the run.

- Cost, exists on `main` (`37`): the RH5518 joint Fix All walks the siblings of each attribute list, quadratic in the members of one class: 0.1 s for 1600 lists, 1.3 s for 6400. No damage to user code, no corpus file named. `register`.

## Next step

Audited SHAs: dfaef9c (full, `19`), ec92cac (`31`), 45c6b23 (`33`), 5fbd7d9 (`36`), 87f0aa3 (`38`, pass with two comment findings).

1. Cleaner (`39-cleaner.md`): the two comments, text-only.
2. Validator on the whole final tree (`40-validator.md`).
3. Publish (section 8 of `squad/lead.md`): note, register, PR text (draft in `/tmp/pr-body.md`). No issue manager.

`05-spec-author.md` replaces `04`; the later spec-author and test-implementer handovers add to `05` and `06`.
