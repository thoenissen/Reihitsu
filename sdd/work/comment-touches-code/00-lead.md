# Lead — comment-touches-code

- Issue: thoenissen/Reihitsu#1160, `agent-filed` (goals are proposals; the maintainer decisions it summarizes are listed below)
- Branch: `claude/awesome-allen-alvahi`; draft PR thoenissen/Reihitsu#2451
- Slug: `comment-touches-code`
- Lane: behavior change — a new rule with a code fix, and a formatter change, with a change doc
- Roles: all of the lane; none skipped

## Intake check

Goal does not hold yet. RH6025 is the next unused ID (RH6024 is the last one). `scripts/format.sh` on `main` (`dedcf31`):

| Input | Output on `main` |
|---|---|
| `class G :/* c */ B` | unchanged |
| `int x = 1;// c` | unchanged |
| `a/* c */+ b` | `a/* c */ + b` |
| `M(/* c */1, 2)` | `M(/* c */ 1, 2)` |
| `M(a/* c */, b)` | unchanged |
| `M(a,/* c */b)` | `M(a,/* c */ b)` |
| `M(a, b/* c */)` | unchanged |
| `M(a, b)/* c */;` | the file is refused: unsupported syntax, a comment in front of the `;` of a statement |

## State of the related work

- thoenissen/Reihitsu#1078 is closed; its change is on `main` (`sdd/changes/2026-12/spacing-next-to-comments.md`): no spacing rule reports a gap that touches a comment.
- thoenissen/Reihitsu#2445 is merged (`sdd/changes/2026-12/space-behind-bracket-comment.md`, FMT-SPACE-045). The issue text still calls it open.

## Maintainer clarifications (from earlier decisions)

- A new spacing rule: a comment that shares a line with code is separated by whitespace from the token directly before and after it (thoenissen/Reihitsu#1108, Q1).
- Exceptions, named with "such as", so not known to be complete: a comment directly behind `(`, and a `,` directly behind a comment. No error from this rule or RH6002: `M(a, /* c */ b)`, `M(a /* c */, b)`, `M(/* c */ a, b)`.
- Whether other tokens (`[`, `<`, `)`, `;`, ...) are exceptions too is open and has to be asked.

## Maintainer answers

Batch 1 (questions 1 to 6 of `01-spec-author.md`, with the option labels used there): the maintainer chose the recommended option for questions 1 to 5, and option C, not the recommended A, for question 6.

| Question | Answer |
|---|---|
| 1 — `[`, `<`, `)`, `]`, `>` | A: every opening and closing bracket is an exception, like `(` |
| 2 — `;` | A: exception, like `,`; the `;` of an empty statement behind a label is none |
| 3 — tokens written without a space next to code | A: the side on which the token takes no space next to code is an exception |
| 4 — `~`, a label's `:`, a cast's `)` | A: `~` and a label's `:` are exceptions, a cast's `)` is not |
| 5 — interpolation braces and format colon | A: exceptions |
| 6 — a comment behind a comma that takes no space | C: such a comma is treated like the comma of an argument list: `$"{a, /* c */ 5}"`, `int[, /* c */]`. This replaces, for a comment behind the comma, the earlier decision of thoenissen/Reihitsu#2445 that `{a,/* d */3}` stays tight |

Batch 2: the maintainer chose the recommended option for both questions.

| Question | Answer |
|---|---|
| 1 of `03-skeptic.md` — a glued comment directly behind the code a fix changes | A: the fix adds the space only inside the code it changes; the comment behind it stays glued and keeps its own diagnostic and fix (`}// d`) |
| 1 of `02-spec-author.md` — texts and rule page | A: title and message `Comments must not touch code`, code-fix title `Fix comment spacing`; the rule page as drafted |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | `int/* c */*`, `delegate/* c */*<int>`, `class/* c */?`, `P/* c */(1, 2)` as a positional pattern | exceptions: `int /* c */*`, `P /* c */(1, 2)`; listed in the PR | answered pattern 4A: the tight form is the usual one | the answer's reason gives one output | 80fae67 |
| 2 | spec | `v[1../* c */]` | `v[1.. /* c */]`; listed in the PR | answered pattern 3A: without an operand, `..` ends its value | the answer's reason gives one output | 80fae67 |
| 3 | spec | `-/* c */-a` | `-/* c */ -a`; listed in the PR | answered pattern 3A: a prefix operator takes no space | the answer's reason gives one output | 80fae67 |
| 4 | spec | Where the exceptions are stated | one shared spec, SHARED-TOUCH, for the rule and the formatter | one statement of the rule | spec structure only | 80fae67 |
| 5 | skeptic, architecture finding 1 | Which token takes no space on which side: a second copy for the analyzer, or one decision | One decision in `Reihitsu.Core`; the formatter's spacing rules read the token facts there, without an output change | a copy beside the rules would be a second statement of the rule (`findings.md`) | refactoring keeps every output | 8edbf27 |
| 6 | skeptic, architecture finding 2 | Whether a `///` or `/** */` comment documents a declaration, needed by the formatter now | The SHARED-COMMENT-001 decision moves to `Reihitsu.Core` and both surfaces read it | same reason | the requirement is unchanged | 8edbf27 |
| 7 | skeptic, internal choices 1 to 5 | FMT-SPACE-008 limited to a gap on one line; RH6025-004 `Why:` reworded; the bracket boundary of SHARED-TOUCH-002 stated by its cause; the empty statement behind a label also across lines; `/***` read by the parsed comment kind | All five taken | contradictions or lists in the draft | each output is given by an unchanged requirement or an answer (1, 2, 6) | 95f2a936c |
| 8 | skeptic, issue goals | "The fix and the formatter leave the exceptions as written" | Adjusted: the exempt side is never reported, and the formatter keeps removing a space there as today | the goal misstates today's behavior | output unchanged from `main` | - |
| 9 | spec amendment | `/***` where documentation comments are not parsed | ordinary comment there too | a recorded maintainer answer (RH5104-009) decides it | decided by that answer | 95f2a936c |
| 10 | test implementer, finding | `$"{a,  /** c */ 5}"`: FMT-SPACE-008 asks for one space, FMT-SPACE-014 keeps two | FMT-SPACE-014 wins; FMT-SPACE-008 names it as the exception | answer 6C treats the comma like that of an argument list, where FMT-SPACE-014 keeps the whitespace | `scripts/format.sh` puts this comment on its own line behind either comma, so the output is the same either way | 8425be3 |
| 11 | implementer | With `DocumentationMode.None`, the formatter would space the `/** d */` of `int _a;/** d */int _b;` | dropped | no caller passes `None` to the formatter (`sdd/policy.md`, *Supported inputs*) | no caller reaches the output | - |
| 12 | implementer, disputed test | `CostTestCategoryTests` lacks the new cost class in its list | the list is extended | the list enumerates the cost classes, and the run adds one | internal test | adfe3d9 |
| 13 | spec author, difference | The change doc claimed the formatter writes the lines of the bracket block that it refuses | sentence corrected | FMT-UNSUP-017, unchanged, states the refusals, and `main` behaves the same | behavior unchanged | 1e562df |
| 14 | auditor, architecture finding (finding 1) | An RH5111 fix behind `a/* c */?.` aligns a link to a column that holds a space the fix does not write | The class is refused in the formatter: with a context, a missing space outside the target stays missing, during the layout too. RH5111 keeps its fix | refusing at the cause covers every caller and needs no modelling; FMT-PIPE-010 and FMT-SPACE-046 (*Only in the code that is formatted*) already state it | restores the output of `main`, which RH5111-006 demands | 224d290 |
| 15 | implementer | The guard keeps all spacing in front of a context's target, not only a comment's missing space; so `a  .B?.B`, `a[0,  1]?.B`, and `(a+a)?.B` align their wrapped links too | accepted as an adjacent fix, named in the PR, with tests | the narrower guard left two members of the class wrong; same cause, smaller statement | RH5111-006, unchanged, demands the output | 224d290 |
| 16 | spec checker, finding (repair round 1) | The change doc lists the RH5111 results of row 15 under *Visible output changes* without a maintainer answer | the section leaves *Visible output changes*; the doc names it as a bug fix, and the PR names it too | RH5111-006 as it stands on `main` (the link stands in the anchor's column, the code in front is not changed, and RH5201 must not report it) gives this one output | an unchanged requirement demands the output | ed6ea65 |
| 17 | auditor, finding 2, repeats the class of finding 1 | Behind a receiver that holds a tab, the RH5111 fix misplaces a wrapped link: the preparation phase widens the tab in the discarded layout | The class is refused by its cause: the RH5111 fix is withheld when a tab stands in the chain in front of the assignment, inside any line of it, and a link of the left side starts a line (boundary as RH5111-007 states it, `26-spec-author.md`). A tab that indents a line does not withhold it. Named in the PR | a tab inside a line of code is rare and has its own rule; computing its width would model another phase | withholding a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | f1371a7 |
| 18 | implementer, gap in RH5111-007 | The condition "a link of the left side starts a line" misses links the layout wraps itself (`a[0,→1].E(0)⏎.E(1)?.E(2).E(3).C =⏎5`) | The condition goes: behind a conditional access's `?`, a tab inside a line of the chain in front of the assignment withholds the fix, whether or not a link is wrapped | a wrapped link in front of the assignment makes the layout wrap later ones (SHARED-CHAIN-005), so a condition on the written wraps lists cells (`findings.md`, *Refuse by the cause*); the inputs that lose a right fix hold a tab inside a line of code and are rare | withholding a fix for a rare input class | e84f879 |

## Follow-up candidates

| Candidate | Handover | Outcome |
|---|---|---|
| ~~RH5111 with extra whitespace in the receiver~~ | `14-auditor.md` | fixed in the run (row 15) |
| The formatter refuses its own output for `$"{a/** d */,5}"` | `14-auditor.md` | register (comment text and order kept; no corpus hit known) |
| RH5111 fix misplaces a wrapped link when the receiver holds a line break that the layout joins or moves (`(a +⏎ a)?.B`, `a[0, /** d */1]?.B`, a one-line `switch` expression as receiver); wrong on `main` too, by the same or a larger amount | `17-spec-author.md`, `25-auditor.md` | register (damages no code; no corpus hit known) |

## Progress

- Audited SHA: 28bdf59 (repair audits after the full audit of aed5b48), passed (`36-auditor.md`)
- Repair of row 14 done (`15-test-implementer.md`, `16-implementer.md`, 224d290)
- Follow-ups of the repair done (`17-spec-author.md`, 1a3cb0a; `18-test-implementer.md`, 2c68f92)
- `origin/main` (2ad336e) merged, conflicts resolved (`19-spec-author.md`, `20-test-implementer.md`)
- Cleaner (05ba08f) passed; spec check `22-spec-checker.md` has one finding, row 16
- Row 16 done (`23-spec-author.md`)
- Spec check passed (`24-spec-checker.md`); second audit, of f6f9595: finding 1 closed, finding 2 decided as row 17, no repair round used
- RH5111-007 written (`26-spec-author.md`, f1371a7)
- Tests and code of RH5111-007 done (`27-test-implementer.md`, `28-implementer.md`, ea2936d); its boundary widened by row 18
- Row 18 specified (`29-spec-author.md`) and tested (`30-test-implementer.md`)
- Repair of finding 2 done and clean (`31`, `32`); spec check `33` had one wording finding, corrected in `34-spec-author.md` (56ffa50): repair round 2
- Validator (`37-validator.md`): 1 failure of 18638 in the analyzer project, all other projects passed. `RH6021ColonsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported` is stale: the formatter now writes `: /// x` (SHARED-TOUCH-001, FMT-SPACE-046), as `05` did for its RH6001 siblings. Test implementer: repair round 3, the last
- Stale test updated (`38-test-implementer.md`, 335dc9b)
- Next: cleaner (`39`), spec checker (`40`), auditor on this repair only (`41`), validator (`42`), publish; no candidate is marked `issue`, so no issue manager
- Deferred register at publishing: a sighting in `three-star-comment-taken-for-documentation.md` if it still applies; two entries name `CommentPositionUtilities` for methods now in `DocumentingCommentUtilities` (`06-implementer.md`)
