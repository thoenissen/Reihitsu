# Lead — test-data-row-limit

- Issue: thoenissen/Reihitsu#2446 (`agent-filed`; goals are proposals)
- Pull request: thoenissen/Reihitsu#2555
- Branch: `claude/funny-mayer-33dyia`
- Slug: `test-data-row-limit`
- Lane: behavior change / new rule — the issue requests a new analyzer rule. Runs every role of the lane; none skipped.
- Intake check: none by script; the rule does not exist on `main` (no source or spec names `DataRow`, `TestCase`, or `InlineData`), so no script runs its input. The skeptic keeps the premise check.
- Clarifications: the issue's comments carry the agent footer and are proposals. They state that the default limit and the setting's name are output questions of this run, that the prerequisite issue #2541 is done (closed), and that the rule is tried on this repository's own tests before the release.

## Maintainer answers

- Question 1 (default limit): open. The maintainer asks for examples of a test with 10, 15, and 20 rows, says a list within the limit should be easy to survey, and says this repository need not move to the default right away.
- Question 2 (setting name): A, `maximumTestMethodDataRows`.
- Question 3 (message): A, the data source attribute of the method's framework; with several frameworks, the first data row decides.
- Question 4 (what counts): A, read as option A for every row 4a to 4g; this reading is stated back to the maintainer together with question 1.
- Escalation 6 (this repository's own tests): B, exempt RH2010 in the self-hosting scan and `.editorconfig`, with a follow-up issue.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | RH2010-004 states its boundary as a list | State the cause: only a method declaration is judged | The list misses the finalizer and the field-like event | Same output for every listed member; the outputs are shown to the maintainer in question 4 | pending |
| 2 | Skeptic | RH2010-002 "written on its own declaration" | "that apply to the method", so `[return: ...]` is excluded | Literal reading counts an attribute of the return value | No framework attribute compiles there | pending |
| 3 | Skeptic | Quoted RH0001 texts leave out the message prefix | The change doc quotes the full text | It is what the user sees | Text of a change doc | pending |

## Follow-up candidates

- `issue` (repository work, the maintainer's answer to escalation 6): bring this repository's test methods within the limit of RH2010 and remove the exemption from the self-hosting scan and `.editorconfig`.

## State

- Spec author (01) and skeptic (02) done.
- Asked, waiting for the maintainer: questions 1 to 4 of 01/02 (default 10/15/20; setting name; message A to D; what counts), and escalation 6 as question 5 (this repository's own tests: bring within the limit in this run, or exempt RH2010 in the self-hosting scan and `.editorconfig` with a follow-up).
- Next: one spec-author follow-up with the answers and decisions 1 to 3, then the test implementer.
