Role: auditor
Commit: 7d5d4558e018da41177e4d93aba8f94fcb420556
Verdict: pass, text cleanup

Intake note: the prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing to ignore.

## Scope
Full audit. Head 7d5d4558e018da41177e4d93aba8f94fcb420556 (checked out, clean tree); base `origin/main` 851157abd4efb6b8e61bf103c5501f864025b0b1, equal to `git ls-remote origin refs/heads/main` and an ancestor of the head. The diff outside `sdd/work/` is the seven Markdown files the handovers 01 and 03 describe: `sdd/asking-the-maintainer.md`, `sdd/README.md`, `sdd/templates/change.md`, `sdd/templates/follow-up-issue.md`, `squad/roles/skeptic.md`, `squad/roles/spec-author.md`; no C#, build, or spec file. `scripts/lane-check.sh tooling` at the head: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/asking-the-maintainer.md`, *Output questions* routing paragraph (line 41) and *Surfaces that are not code*, *Input* and *Before*/*After* bullets (lines 80-81) | FC-016 (sibling shapes of the class) | – | same requirement | The routing sends every question whose input **or** output is not code to the new shape, but that shape's *Input* offers only "a command line in a `shell` block, or the page state and the user's action in one sentence", and *Before*/*After* name no `csharp` block. The class "surface that is not code" spans an input axis (C# code; command line; command line with a file whose code matters; page action; page action on pasted C#) and an output axis (C#; verbatim message; exit code; control state; marks on code). Failing members: (a) pasted C# → Playground message (PLAY-006, -008, -009, -015): for the PLAY-008 input `class C { void M() { int /* c */ a = 1; } }` over seven lines, the message's `line 5, column 13` depends on the layout, which "one sentence" cannot carry, and no code block is named; (b) pasted C# → Playground error marks or highlighting (PLAY-014): same input gap; (c) command line on a file whose code matters → CLI line, such as CLI-019's `error: u.cs(5,13): unsupported syntax: …`: the file's code has no slot (example 1 adds a free sentence about the file, which the bullet does not name); (d) command line on a C# file → written C# file (a CLI option that changes what is written): routed here by "input … not code", the formatted file would fall under "text the user sees verbatim … in a `text` block" instead of `csharp`. Members that hold: command line → message or exit code (example 1), page action → control state (example 2), C# → C# (items 2-4 unchanged). The asker of (a)-(d) still has to improvise, which is what thoenissen/Reihitsu#2264 removes; the code shape's own unsupported-shape exception (line 43) already mixes a code block with a plain-text CLI line, so the mixed cell is not rare. All repeats (`spec-author.md` x3, `skeptic.md`, `sdd/README.md`, `change.md`, `follow-up-issue.md` x2) point at the owner, so the fix is one place. Text cleanup: Markdown only, no compiled file, diagnostic, or rule metadata can change. | In the owner only: state that code the case starts from or ends in — a file's content, the pasted input, a written file — stays in `csharp` blocks as items 2-4 give, and only the parts that are not code (command line, page action, message, exit code, control state, marks) take the new shape; e.g. widen the *Input* bullet to "a command line in a `shell` block or the page state and action in one sentence, followed by the code it acts on in a `csharp` block when the outcome depends on it". |

## Guard scope
_N/A — the diff adds no predicate, guard, or exemption in code. The one textual "guard", the routing condition "a surface whose input or output is not code" (line 41), is checked against its counterpart, the *Input*/*Before*/*After* bullets it routes to; they disagree on the mixed cells (finding 1)._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Shape of an output question (input, before, after) | Owner: `sdd/asking-the-maintainer.md` *Output questions* and *Surfaces that are not code*. Pointers: `sdd/README.md:117`, `squad/roles/spec-author.md:39`, `:63`, `:94`, `squad/roles/skeptic.md:86`, `sdd/templates/change.md:20`, `sdd/templates/follow-up-issue.md:27`, `:70`, `squad/roles/issue-manager.md:27`, `squad/lead.md:119`, `:160`, `:177`, `squad/maintainer.md:25`, `sdd/policy.md:24`. `rg "as C#\|in C#\|csharp"` over `squad`, `sdd/*.md`, `sdd/templates`, `.claude`, `CLAUDE.md`, `AGENTS.md`, `.github/ISSUE_TEMPLATE`: no remaining C#-only statement about output questions. `CLAUDE.md:13` ("its C# blocks render with highlighting") stays true. `.github/ISSUE_TEMPLATE/*` `render: csharp` are analyzer/formatter forms. | One owner; the pointers' parenthetical "(C# for code, *Surfaces that are not code* otherwise)" summarizes the owner and stays true once finding 1 is fixed in the owner. |
| Shape of a spec `Example:` | `sdd/README.md:55`, `squad/roles/spec-author.md:42`, `sdd/templates/spec.md:24` — C# only | Not an output question; outside the run (see *Follow-up candidates*). |

## Assertion adequacy
_N/A — the diff adds or changes no test. The architecture project (Markdown links included) passed 295/295 at 242305b per 03; the delta to the head is handovers only._

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-005, FC-044: no predicate or guard in code changes; the textual routing condition is covered by finding 1.
- FC-004, FC-019, FC-020, FC-021, FC-038 to FC-043: no formatter phase, code fix, precheck, or trivia handling changes.
- FC-006, FC-022 to FC-029, FC-036, FC-045: no rewrite, no C# source changes.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code fix changes.
- FC-010 to FC-014: no formatter or analyzer change.
- FC-015: one owner of the output-question shape (see *Policy ownership*).
- FC-016: reaches the change textually; finding 1.
- FC-017, FC-033, FC-034, FC-035: no test added or changed.
- FC-031: no method or XML comment changes.
- FC-032: no compiled change; no project result reused across one.
- FC-037: no `.cs` file changed, so no text-only proof is needed.
- FC-046: no analyzer path changes.
- Class matrices: none applies (each names a code fix, rule, or phase).
- Check 10: no test of a visible surface and no rule page changes. Check 11: no production code. Check 9: every path is the issue's or one of the lead's recorded adjacent fixes (decisions 1 and 2).

## Architecture findings
_None._

## Hints
- Example 2's *Before (`main`)* says "a second press starts a second format" while a format runs. `FormatInput` in `src/Reihitsu.Playground/Pages/Home.razor.cs:105` is synchronous, so a press during a run is only dispatched after it and starts the next format then, never a concurrent one. The example is illustrative and labelled as a question, so this is loosely true; a sharper wording ("a press during the run formats again after it") would keep readers from taking it as observed behavior.
- Example 1's option A (exit code 2 for an undecodable file) departs from CLI-009 ("leave the exit code unaffected"); the *Before* line matches CLI-009 and `FormatCommandHandler.cs:538`. Recorded as lead decision 3; no action.

## Follow-up candidates
- Spec `Example:` blocks are stated as C# only (`sdd/README.md:55` "before/after C# blocks", `squad/roles/spec-author.md:42`, `sdd/templates/spec.md:24`), while the CLI spec (`sdd/specs/cli/reihitsu-format.md`, 39 `shell`/`text` blocks) and the Playground spec use `shell`/`text` blocks and prose for exit codes and messages. Same gap as thoenissen/Reihitsu#2264 for the spec format instead of output questions; structural cause: none (one rule, stated consistently in three places).
