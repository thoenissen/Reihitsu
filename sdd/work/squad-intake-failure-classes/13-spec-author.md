Role: spec author
Commit: d3c3c2c (process files); change doc amended in eaa7f60
Verdict: change doc written

This pass amends the accepted process change doc `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` so that it matches `git diff d06d9c1 d3c3c2c`, following decisions 25 to 28 and 30 in `00-lead.md`. `Status: Accepted` is kept. No other file changed, and the doc names no run note or run-note slug. My prompt carried no intended fix or hoped-for verdict beyond those decisions.

## thoenissen/Reihitsu#2157

### Changed requirements
_None._ This is a process change, and the doc's *Affected requirements* stays "none".

### Change-doc edits
- **Intake bullet (decisions 26, 30; finding #12).** The gate now reads like `squad/lead.md` §3. An issue is checked when a repository script runs its input, or when its goal is text: what a spec, a documentation page, the wording of a diagnostic or a code fix, or a tooling file says. A text goal is read on `main`. Every other issue has an input no script runs and gets no intake check. Its lane runs the skeptic, which keeps the premise check.
- **Outcome bullet.** "A goal for specs, documentation, or tooling" became "A text goal", the term the gate defines.
- **Close paragraph (decision 28).** Closing drops an issue from the run only for the three intake close questions. A close answer under *Not reproduced* keeps the characterization test and the `Refs` line.
- **Implementer line (decision 28).** The architecture run checks that every named owner exists and that the index row matches the spec's header. It does not check that a new type is named at all. This replaces "which checks both".
- **Decision heading and body.** *The intake check runs only where a script runs the input* became *The intake check runs where a script runs the input or the goal is text*. The body now gives the reason the gate names every text goal: the docs, wording, and tooling lanes run no skeptic (`squad/lanes.md`), so their premise would otherwise have no owner. It also says that the issues left without a check are those whose lanes run the skeptic.

### Examples checked
_N/A._ The doc has no C# examples, and none was added.

### Output questions
_None._

### Internal choices
- I put the reason for decisions 26 and 30 into the existing decision section instead of adding a new one. The alternative was a separate *Decisions* section for the wording member.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changed requirements
_None._

### Change-doc edits
- **Directive matrix bullet (decision 25; finding #11).** The bullet now says the matrix covers the fixes that move one declaration in front of an earlier sibling, as the scope statement of `sdd/specs/shared/ordering-move-safety.md` names them. Its `Fix` axis points to that statement instead of listing rule IDs. A fix that reorders larger units takes its cells from its own spec, also when a change touches only `OrderingMoveSafety`. RH7309 takes its cells from RH7309-005 to RH7309-007. The doc did not list RH7309 among the matrix's fixes before this pass, so nothing had to be removed.
- **FC-045 sentence (decision 27; finding #13).** "differ at every implicit conversion" became "differ wherever an implicit conversion other than an identity conversion applies", matching the catalog row.

### Examples checked
_N/A._

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## Whole run

- Commit eaa7f60 changes only the change doc, +8/−8.
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- `Status: Accepted` is unchanged. Each edit restates a decision already taken (25 to 28, 30) and changes nothing a maintainer sees.
