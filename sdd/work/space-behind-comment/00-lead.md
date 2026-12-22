# Lead: space-behind-comment

Role: lead
Commit: 1787428759e21d75d77a30710c2475bdc3072d56 (origin/main at the claim)
Verdict: running

Issues: thoenissen/Reihitsu#2040 (agent-filed), thoenissen/Reihitsu#1556 (agent-filed)
Slug: space-behind-comment
Branch: claude/dreamy-bell-thbvyh

## Lane

`behavior-change`, for both issues.

- #2040 names an output question (keep today's output, or keep one space behind the comment).
- #1556 asks for the space behind a comment in front of a parameter's attribute list; the issue itself calls it a behavior question when no requirement decides against it. The example of FMT-SPACE-013 (`M( /* four */ a)` gives `M( /* four */a)`) shows the output the issue calls a loss, so it is no bug against the spec.

Roles: all eight of the lane; the issue manager only when there are candidates marked `issue`. None skipped.

## Intake check

Run with `scripts/format.sh` on `origin/main`, LF; a second pass changed nothing (idempotent).

- #2040: the goal does not hold yet. `N(/* lead */ static (int x) => x + 1);` gives `N(/* lead */static (int x) => x + 1);`; the same with `async`, `(int x) =>`, `static delegate`, `a`, and `-a`. A space the author wrote is removed also in `(/* lead */ a, 2)` (tuple) and `b[/* lead */ a]` (element access). `N(/* lead */ );` gives `N(/* lead */);`.
- #1556: the goal does not hold yet. `void M(/* c */ [A] int a)` gives `void M(/* c */[A] int a)`; `void O(/* c */ int a)` gives `void O(/* c */int a)`.

## Clarifications from the maintainer

- Triage decision: both issues are one run, because they are the same missing space behind a delimited comment after `(`. The comment carries the agent footer, so it is a proposal, not a clarification; the maintainer named both issues in the prompt.
- Slow commands: the maintainer asked that slow commands finish sooner. Every check still runs; independent slow parts (test projects, for example) run at the same time in one call, without overloading the machine (4 cores, 15 GB). Measuring scripts stay around a minute.

## Environment

The .NET 11 SDK (11.0.101) is installed in `/root/.dotnet`; the scripts find it.

## Maintainer answers

Output questions of `01-spec-author.md`, both as recommended:

- 1A: exactly one space behind the comment, also where the author wrote none (`N(/*name:*/a)` gives `N(/*name:*/ a)`). The neighbours shown with the question keep today's output: `F(/* c */);`, `F(a /* c */);`, `typeof /* c */(int)`, `F(a, /*name:*/ b);`.
- 2A: every place in the complete list: every `(`, every `[`, the `<` of type arguments, type parameters, and function pointers, and the `->` of a pointer access.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | State the rule by its cause (only the token in front of the comment asks for no space) or as a list of brackets | By its cause | A list misses members | Wording; the places are question 2 | with the spec |
| 2 | spec | Is declaring the shape unsupported an option | No | It deletes no special case, and such a shape is not declared | Nothing changes | none |
| 3 | spec | The deferred entry `block-comment-behind-attribute-list-open-bracket.md` | Deleted in this run when question 2 is answered A | The answer decides its question | The output is question 2 | eafa014 |
| 4 | spec | `b[/* c */ ..2]`: one space behind the comment, although FMT-SPACE-040 takes the space in front of a range's `..` | One space; listed in the PR as a case an answered pattern covers | Answer 2A names every `[`; the reason of 1A (the first argument reads like every later one) gives one output, because `F(a, /* c */ ..2)` has the space today | Covered by the answers to questions 1 and 2 | eafa014 |
| 5 | spec | The alignment comma of an interpolation, `$"{a,/* d */ 3}"`, also loses the space; question 2 called `->` the only non-bracket with the loss | Stays as today; the correction is told to the maintainer | It is outside the answered list, FMT-SPACE-008 allows no space there | The output does not change | eafa014 |
| 6 | skeptic | `o is (/* c */{ })`: the output becomes `o is (/* c */ { })`, and the RH6009 report on the tight form ends | As the answer gives; the change doc names it | Every `(` is in answer 2A | Covered by the answer | 37a17a4 |
| 7 | skeptic | Accept the change doc | Accepted once the false sentence on the spacing rules is corrected | Every visible change in it follows from answers 1A and 2A | Decided by the answers | 37a17a4 |
| 8 | skeptic | Tests whose comment length places an anchor in an exact column (`HoleAnchor…AlignmentTests`) | The test implementer shortens the inputs, so the tested columns stay | Changing only expected values would lose the boundary | Tests only | see 04-test-implementer.md |
| 9 | spec checker | FMT-SPACE-002's rule order does not place FMT-SPACE-045 | Repair round 1, spec author; the cleaner is skipped when the repair changes only Markdown | Same requirement; the order then agrees with the code, the tests, and row 4 | No output changes | 501119f |
| 10 | validator | One default test run, or the same seven projects in two groups at the same time | Two groups: the Analyzer project alone, and the other six one after another; every project whole, no filter | The maintainer asked for slow test suites to be split and run at the same time; the validator's role file says one unsplit run | Internal | none |

## Follow-up candidates

None yet.

## State

Audit passed. Audited SHA: 3e1a53f331b8b704bb0368c3846beeb4cc8814b0 (10-auditor.md). No follow-up candidates, no open questions. Next: the validator, then publish (squad/lead.md, section 8).

Checked by the lead on `main` for the questions: no rule RH6001 to RH6024 reports the space behind a comment behind `(`, `[`, or `<` (`scripts/apply-fix.sh --diagnostics-only`); RH6002 reports the comma of `N2(1, /*name:*/a)`, whose output is `N2(1, /*name:*/ a)`, while `N(/*name:*/a)` stays tight today.
