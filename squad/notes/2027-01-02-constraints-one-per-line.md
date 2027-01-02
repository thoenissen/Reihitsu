# constraints-one-per-line

| | |
|---|---|
| Date | 2027-01-02 |
| Run | issue #1637 |
| Pull request | #2592 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | One rule or one per mistake for the constraints of a wrapped clause | one per mistake | yes |
| 2 | output question (shape) | The first constraint below the colon | reported, by a rule of its own | yes |
| 3 | output question (shape) | A constraint behind the last line of a constraint that spans lines | reported | yes |
| 4 | output question (shape) | A line break behind `where` or in front of the colon | not reported | yes |
| 5 | output question (shape) | The code inside a constraint when the fix runs | stays as written | yes |
| 6 | output question (shape) | A comment or a directive between the constraints | the fix is offered where its line stays unchanged | yes |
| 7 | output question | A comment or a directive in front of the comma, `#if` with `allows ref struct` included | reported, without a fix | yes |
| 8 | output question | Constraints on one line below a comment or a directive | not reported | yes |
| 9 | output question | A file with a syntax error | none of the three rules reports | yes |
| 10 | output question | Texts and severity | those of the argument rules; warnings, enabled by default | yes |
| 11 | output question | The column of a comment line above a constraint | aligned with the constraint | yes |
| 12 | output question | The column of an indented directive above a constraint | column 0 | yes |

## Cost

Three stops for output questions (questions 1 to 6, 7 to 11, and 12) and one wait for the coordinator's numbers. Question 12 was avoidable: question 11 told the maintainer that a directive keeps its column under both options, which no role had run with an indented directive. No repair round; the audit passed with two text findings, which a text-only proof covered. No validator failure.

Spawned more than once: the spec author three times (shape questions and draft; amendments, continued once for question 12; the text findings).

The run got expensive at the test implementer (0:32:01) and the validator. The validator's first full run was stopped by its own 10-minute command limit after `Reihitsu.Analyzer.Test` and started again, which repeated about 9 minutes.

## Usage

Session `d94bd53d-287a-5f1c-a6c2-51716ec3d427`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 63 | 137 | 41.512 | 4.229 | 10.913.601 | 182.866 | 0 | 182.866 | 58.568 | 172.130 | 0:10:42 |
| spec-author | 1 | ab9f9d3ce6a766b5b | Spec author: constraint-list rule | large | medium | 2 | 22 | 46 | 60.532 | 14.217 | 3.290.695 | 252.765 | 252.765 | 0 | 14.740 | 244.512 | 0:16:50 |
| skeptic | 1 | a2a039328ee969814 | Skeptic: constraint-list rules | large | high | 1 | 22 | 44 | 42.677 | 17.171 | 3.834.119 | 267.529 | 267.529 | 0 | 14.438 | 258.474 | 0:11:05 |
| spec-author | 2 | a31b303930d0e45d4 | Spec author: amend the draft | large | medium | 3 | 17 | 36 | 29.460 | 7.955 | 2.075.330 | 183.110 | 183.110 | 0 | 15.177 | 167.935 | 0:10:59 |
| test-implementer | 1 | a992032239579920c | Test implementer: RH5128 to RH5130 | large | medium | 1 | 32 | 64 | 79.258 | 24.084 | 6.906.273 | 319.440 | 319.440 | 0 | 15.210 | 310.719 | 0:32:01 |
| implementer | 1 | a8c335868f768fd03 | Implementer: RH5128 to RH5130 | large | medium | 2 | 13 | 26 | 22.768 | 4.245 | 1.444.944 | 184.287 | 184.287 | 0 | 15.191 | 174.940 | 0:08:01 |
| cleaner | 1 | a53783db64407e548 | Cleaner: format and Release build | medium | low | 1 | 7 | 14 | 2.757 | 193 | 191.618 | 46.854 | 46.854 | 0 | 15.194 | 31.662 | 0:03:58 |
| spec-checker | 1 | ae96d27180f82bdf2 | Spec checker: RH5128 to RH5130 | medium | medium | 1 | 14 | 28 | 16.711 | 8.481 | 1.278.157 | 154.392 | 154.392 | 0 | 14.747 | 139.647 | 0:05:27 |
| auditor | 1 | ae216b8e5913b48dc | Auditor: full audit | large | high | 1 | 16 | 32 | 31.373 | 11.382 | 3.204.184 | 346.362 | 346.362 | 0 | 14.797 | 331.567 | 0:06:54 |
| spec-author | 3 | a2276e0baf7170433 | Spec author: text findings | large | medium | 1 | 8 | 16 | 8.049 | 1.728 | 406.225 | 78.046 | 78.046 | 0 | 15.400 | 68.490 | 0:04:19 |
| validator | 1 | a891bc0b60ffe138a | Validator: full test run | small | low | 2 | 16 | 32 | 5.286 | 593 | 376.674 | 141.155 | 141.155 | 0 | 14.793 | 24.076 | 0:23:45 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 193 | 401 | 315.629 | 85.011 | 32.075.371 | 1.814.405 | 1.631.539 | 182.866 |
| medium | 21 | 42 | 19.468 | 8.674 | 1.469.775 | 201.246 | 201.246 | 0 |
| small | 16 | 32 | 5.286 | 593 | 376.674 | 141.155 | 141.155 | 0 |
| **Total** | 230 | 475 | 340.383 | 94.278 | 33.921.820 | 2.156.806 | 1.973.940 | 182.866 |

## Time

Durations per spawn are in the `Duration` column above. That of the validator leaves out part of the time it waited for its background run.

| Role | Runs | Seconds |
|---|---|---|
| spec-author | 4 full `Reihitsu.ArchitectureTests`, 1 focused `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.SelfHosting.Test` | 714 |
| test-implementer | 1 full `Reihitsu.ArchitectureTests` | 33 |
| implementer | 4 focused `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.Formatter.Test`, 1 full `Reihitsu.ArchitectureTests` | 346 |
| cleaner | 2 focused `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.Formatter.Test`, 1 full `Reihitsu.ArchitectureTests` | 215 |
| spec-checker | 1 focused `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.ArchitectureTests` | 168 |
| lead | 1 focused `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.ArchitectureTests` | 195 |
| validator | 2 full `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.Formatter.Test`, 1 full `Reihitsu.Core.Test`, 1 full `Reihitsu.Cli.Test`, 1 full `Reihitsu.ArchitectureTests`, 1 full `Reihitsu.Tooling.Test`, 1 full `Reihitsu.Playground.Test`, 1 focused `Reihitsu.SelfHosting.Test` | 1769 |

Builds through `scripts/build.sh`: cleaner 1 (65 seconds), lead 1 (108 seconds), validator 1 (72 seconds). The runs of the test implementer and the skeptic in clones outside the repository are not in the log.

## Decisions taken

Six: the basis of three readings of the draft, two boundaries stated by their cause, where the shared layout is stated, the formatter's quadratic time left to the register, the helper that RH5127 and RH5129 now share, and the corrected sentence on the RH5127 rule page. None needs the maintainer.

## Suggestions

- **A standard for recurring output questions about new layout rules.** The maintainer remarked during this run that the same questions keep coming back, asked whether a standard can be derived from the answers, and wants to decide on it in the process review. Proposed content:

  | # | Recurring question | Standard |
  |---|---|---|
  | 1 | One rule or several? | One rule per mistake, so each can be turned off alone |
  | 2 | A file with a syntax error | The rule reports nothing |
  | 3 | A comment or a directive at the reported place | Reported; the fix is offered only where that line stays unchanged |
  | 4 | A comment line above code that the fix moves | Aligned with the code below it |
  | 5 | An element behind the last line of a multi-line neighbour | Counts as sharing a line, so it is reported |
  | 6 | A list on one line that only a comment holds below its opening token | Not reported |
  | 7 | Texts and severity | The wording of the closest existing rule; a warning, enabled by default |
  | 8 | The code inside the elements when the fix runs | Stays as written |

  How it would work: a question the standard answers counts as resolved and is not asked; the pull request lists the case with its before and after under `Review notes`, so the maintainer can overrule it. A case the standard does not cover, and a departure from it that a role proposes, is still asked.

  Evidence: whether a rule reports in a file with a syntax error was asked in five earlier runs (RH5118; RH5050 to RH5053; RH5124 and RH5125; RH5310; RH5126 and RH5127) and here, always with the same answer (for RH5050 to RH5053: an element at the error is not reported, an error elsewhere changes nothing). Points 1, 3, 5, 7, and 8 repeat answers given for RH5126 and RH5127 on the same day. The table would have answered nine of the twelve questions above; it leaves open 2, 4, and 12.

  Open conflict in point 8: the code inside the elements stays as written for RH5126, RH5127, and RH5128 to RH5130, but is formatted for RH5301 and the pattern-combinator rule RH5309. The proposal is the default for new rules only and leaves the existing ones alone.

- **A statement about a neighbour in an output question is run before it is asked**, like the shown outputs are: question 12 exists because such a sentence was not.
- **The validator starts its full run with a limit that fits it**, in the background: the default 10 minutes of a command stopped it inside the first test project.
