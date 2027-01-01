# Lead — test-temp-directory

- Issue: thoenissen/Reihitsu#2544 (`agent-filed`: goals, scope, and the listed details are proposals; milestone 1.12.0).
- Branch: `claude/issue-2544-test-temp-directory`; draft PR: #2568.
- Intake check: none — the issue asks for a new rule, whose input no repository script runs.
- Lane: behavior-change (a new analyzer rule needs a change doc). Runs every role: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates.
- Maintainer clarifications: none. The one issue comment carries the agent footer and is agent text.
- Numbers: RH2011, assigned by the coordinator; no other open run holds a lower ID of the range, no merge to wait for. If it ends up unused, tell the coordinator.

## Next step

Audit of 232e644 (handover 10): one finding, medium. Repair round 1 of 3, worklist:

1. Finding 1 of handover 10: no CLI test reaches "no configuration file above the file" any more, and several test names and summaries are untrue — test implementer (handover 11).
2. The hint of handover 10 on the trace tests in `Reihitsu.Tooling.Test`, which now read this repository's `.editorconfig` and `reihitsu.json` — test implementer, with item 1.

Item 1 and 2 done (handover 11, tests in 7fd6bae). Cleaner clean (12). Spec check consistent (13). Now the auditor on the repair (14), validator (15), publishing. Nothing was run on Windows.

## Maintainer answers

Batch 1, answered: every question as recommended (1A, 2A, 3A, 4A, 5A). Inputs and outputs of questions 1 to 3 are in handover 01.

1. Which code is judged — A: all code of a test project, decided as RH2008 and RH2111 decide it; nothing outside a test project.
2. Which uses are reported — A: `Path.GetTempPath`, `Path.GetTempFileName`, `Directory.CreateTempSubdirectory`, and `Microsoft.VisualBasic.FileIO.FileSystem.GetTempFileName`, as a call or a method group, also through `using static` or an alias. The list is complete; the environment variables, `nameof`, `Path.GetRandomFileName`, wrappers and mocks, and literal paths are not reported.
3. The message — A: "Tests should not use the system's temporary directory. Use the test directory instead." in every project; the rule page names the directory of each of the three frameworks.
4. Escalation 6, this repository's own 8 uses in 8 test files — A: change them in this run; a suppression with its reason is allowed at a single use, only where a test cannot work below the test directory. No exemption of the rule and no severity change.
5. The rule's basics — A: title "Tests should not use the system's temporary directory", Design, Warning, enabled by default, no code fix, the method as written is marked, once per use.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | Is a documentation `cref` to one of the four methods reported? | Not reported | Follows answer 2A: the list of reported uses (call, method group) is complete | Decided by the answer; listed in the PR's review notes | spec draft |
| 2 | spec | Continue or replace the spec author for the full draft | Fresh agent | Context growth 95 thousand with a cold cache | Internal | – |
| 3 | skeptic | Are `Microsoft.VisualBasic.FileIO.SpecialDirectories.Temp` and the Windows Forms `Computer().FileSystem` members reported (handover 03, open question)? | Not reported, no question asked | Question 2 stated that the list is complete and that any other way to reach the directory is not reported; the maintainer chose 2A with that sentence | Decided by the answer; listed in the PR's review notes | spec amendment |
| 4 | skeptic | Method groups without a symbol (`object o = Path.GetTempPath;`), a `dynamic` argument, and a user's own method named `nameof` | Reported, one spec example each as handover 03 recommends | They are calls and method groups of a listed method, which answer 2A reports | Decided by the answer | spec amendment |
| 5 | skeptic | Who owns the decision which code is test code? | One owner, never a second copy; calling the existing one or a pure move into a type of its own is the implementer's choice | Handover 03, *Internal choices* 4 | Structure only | – |
| 6 | skeptic | Accept the change doc? | Accepted, `Status` set with the amendment | Every visible output change has the maintainer's answer | Decided by the answers | spec amendment |
| 7 | spec | Name the Windows Forms `Computer().FileSystem` members in the spec too? | Change doc only | The statement of RH2011-003 covers them, and an example would not compile in the test projects | Spec wording | d909cb8 |
| 8 | tests | Who changes this repository's own 8 uses? | The test implementer | They lie in test files, which it owns | Internal | – |
| 9 | audit | Depth of the audit | Full | The diff adds an analyzer | Internal | – |
| 10 | audit | Take the trace-test hint into the repair? | Yes | The run causes it, it is small, and a later edit of either file could change those tests' results | Tests only | – |
| 11 | audit | Cost of hundreds of listed calls nested in each other | Leave it | The shape does not occur in practice, and the audit does not block on it | No output changes | – |

## Follow-up candidates

None yet.
