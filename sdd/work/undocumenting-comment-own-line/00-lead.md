# Lead — thoenissen/Reihitsu#1077

- Slug: `undocumenting-comment-own-line`
- Branch: `claude/magical-lovelace-5ww026`; pull request thoenissen/Reihitsu#2486 (draft)
- Issue: thoenissen/Reihitsu#1077, `agent-filed`; its goals are proposals. Every comment on it carries the agent footer, so none is a maintainer clarification by itself.
- Lane: behavior-change. Reason: the open part changes formatter output and diagnostics that specs state today (for example FMT-BLANK-018, FMT-DOC-004), which puts visible outputs in question.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator, issue manager when there are candidates. None skipped.

## Intake check

Each input was run on `main` (c0c1e29) next to its twin written with `/* */` or `//`, through `scripts/format.sh` and `scripts/apply-fix.sh` (diagnostics, and fixes for RH6023, RH6024, RH5114).

Already holds — same result as the twin:

- RH6001, RH6005, RH6009, RH6011: neither twin is reported (`if/** c */ (`, `operator/** c */ -(`, `new int[]/** y */{ 1 }`, `List /** c */ <int> a`). RH6023 and RH6024: same report, same fix.
- RH5104 `void N() { } /** tail */`, RH5033 behind an attribute list, RH8204, RH3201: same as the twin (RH8204 reports neither).
- Formatter: `new int[]/** y */{ 1 }`, `case/** d */"x":`, `class C:/** x */B`, `1 /** w */+ 2`, `var x = 1; ///stray`: same layout as the twin.
- Formatter: `List /** c */ <int> a`, `operator/** c */ -(`, `int _d  /** v */;`: both twins are refused as unsupported syntax.

Does not hold:

1. RH5114: `using System; /** first */ using System.Linq;` is reported and gets no fix; the `/* first */` twin is split onto two lines. The test `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` pins the missing fix. RH5114-003 names no exception. thoenissen/Reihitsu#1122 (closed) records it as decided by principle P6.
2. A `/** */` or `///` comment that documents nothing and starts its own line, such as in front of a statement in a method body or behind an attribute list, is not treated like its twin:
   - `a++;⏎/** x */ a--;`: the formatter inserts a blank line above; the twin `/* x */ a--;` gets none (FMT-BLANK-018 states this).
   - `/** y */⏎⏎a--;`: the formatter removes the blank line and RH8302 reports it; the twin keeps it and is not reported.
   - `///<summary>Local.</summary>` in front of a statement: expanded to three lines, and RH8305 reports it; the twin keeps its text. The same behind an attribute list. `///w` becomes `/// w`.
   - `///w⏎⏎a--;`: the blank line is removed; the `//` twin keeps it.

## Principle the issue rests on

P6 (comment on thoenissen/Reihitsu#912): a `/** */` comment that does not precede a documentable declaration is an ordinary block comment, for analyzer and formatter alike. It names `/** */` only. The change doc `sdd/changes/2026-12/documentation-comments-behind-code.md` decided comments written behind code; it did not ask about comments that start their own line.

## Maintainer answers

Batch 1 asked, waiting: questions 1 to 5 of `01-spec-author.md` (verdict: shape question), with their labels unchanged.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does the missing RH5114 fix need a question? | No; it is a bug against RH5114-003, whose example gets the `/** */` case | The requirement names no exception and gives exactly one output | An unchanged requirement demands the output | pending |
| 2 | Spec author | Change doc | One, for questions 1 to 5 | They share one cause | Internal | pending |
| 3 | Spec author | State FMT-DOC-003, FMT-DOC-014, FMT-BLANK-018 by the comment's cause instead of its place | Yes, as far as the answers allow | One statement instead of two sets | Internal wording | pending |

## Follow-up candidates

None yet.

## Next step

Wait for the maintainer's answers to batch 1; record them; then a fresh spec author writes the full draft (the first one is above the size limit for continuing).
