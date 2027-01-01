# test-temp-directory

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2544 |
| Pull request | #2568 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which code is judged: all code of a test project, or only test classes? | A: all code of a test project | yes |
| 2 | output question | Which uses are reported? | A: four methods, a complete list | yes |
| 3 | output question | What does the message say? | A: the same neutral text in every project | yes |
| 4 | 6 | This repository's own 8 uses: change them in the run, exempt the rule, or change them without any suppression? | A: change them; a suppression only at a single use that cannot work otherwise | yes; none was needed |
| 5 | output question, 5 | The rule's basics: title, Design, Warning, enabled, no code fix, one report per use | A | yes |

## Cost

One stop, for the five questions in one batch before the spec draft; no later question. One repair round, caused by the first audit: the changed fixture of the CLI tests wrote a `reihitsu.json` above every test file, so no CLI test reached the case without a configuration file any more. No validator failure.

Spawned more than once: the spec author, four times (the shape questions; the full draft; the amendment after the skeptic; the move of the change doc into the next month); the test implementer, the cleaner, the spec checker, and the auditor, twice each (the repair round).

The two most expensive spawns were the first auditor and the first test implementer, each with a context growth of more than 200 thousand tokens. The rule itself was cheap; the change of this repository's own 8 uses caused the one repair round.

## Usage

Session `2965b5cc-89b1-5637-aa7c-1ac1ca4d3361`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 48 | 97 | 33.133 | 2.842 | 8.273.845 | 186.870 | 0 | 186.870 | 58.566 | 172.458 | 0:08:53 |
| spec-author | 1 | aa189dea212dd7976 | Spec author for #2544 | large | medium | 1 | 10 | 20 | 14.887 | 4.367 | 624.690 | 103.468 | 103.468 | 0 | 14.692 | 94.620 | 0:02:55 |
| spec-author | 2 | aa0d9f00d1182b81c | Full spec draft for #2544 | large | medium | 1 | 9 | 18 | 20.730 | 5.025 | 609.682 | 118.700 | 118.700 | 0 | 14.943 | 110.244 | 0:05:10 |
| skeptic | 1 | a8fa08d2f188a8a1f | Skeptic for #2544 | large | high | 1 | 13 | 26 | 28.281 | 11.580 | 1.003.290 | 250.664 | 250.664 | 0 | 14.308 | 122.382 | 0:12:21 |
| spec-author | 3 | a745d22385babe2cb | Spec amendment for #2544 | large | medium | 1 | 5 | 10 | 7.484 | 1.281 | 173.801 | 61.137 | 61.137 | 0 | 14.952 | 52.672 | 0:02:50 |
| test-implementer | 1 | a1a68c42a893f80d7 | Tests for #2544 | large | medium | 1 | 27 | 54 | 53.564 | 11.893 | 3.755.711 | 608.419 | 608.419 | 0 | 14.929 | 208.477 | 0:28:36 |
| implementer | 1 | af605b367533393c1 | Implementer for #2544 | large | medium | 1 | 8 | 16 | 10.696 | 2.008 | 415.393 | 95.082 | 95.082 | 0 | 14.806 | 86.120 | 0:03:29 |
| cleaner | 1 | af92c96cffcac3bd3 | Cleaner for #2544 | medium | low | 1 | 6 | 12 | 2.137 | 208 | 98.952 | 63.608 | 63.608 | 0 | 14.793 | 17.990 | 0:07:38 |
| spec-checker | 1 | a66bd7872e1b71c69 | Spec check for #2544 | medium | medium | 1 | 8 | 16 | 8.662 | 4.376 | 416.757 | 103.006 | 103.006 | 0 | 14.414 | 88.594 | 0:02:38 |
| spec-author | 4 | ada7fff92af1f41d6 | Move change doc to January | large | medium | 1 | 5 | 10 | 2.049 | 72 | 96.902 | 24.217 | 24.217 | 0 | 14.885 | 15.819 | 0:01:09 |
| auditor | 1 | a56399933131fb519 | Audit for #2544 | large | high | 1 | 19 | 38 | 31.811 | 12.982 | 2.869.608 | 231.289 | 231.289 | 0 | 14.420 | 216.871 | 0:11:59 |
| test-implementer | 2 | a214702f6c3540287 | Test repair for #2544 | large | medium | 1 | 9 | 18 | 18.365 | 4.639 | 541.090 | 239.911 | 239.911 | 0 | 14.910 | 114.868 | 0:13:13 |
| cleaner | 2 | ada184b5b6b78ebb9 | Clean repair 1 | medium | low | 1 | 6 | 12 | 1.703 | 57 | 114.247 | 27.775 | 27.775 | 0 | 14.795 | 12.982 | 0:02:09 |
| spec-checker | 2 | a5b12695befc177be | Spec check of repair 1 | medium | medium | 1 | 6 | 12 | 4.753 | 1.837 | 200.461 | 76.171 | 76.171 | 0 | 14.429 | 61.744 | 0:02:13 |
| auditor | 2 | a9933ea66ae6b63ac | Audit of repair 1 | large | high | 1 | 9 | 18 | 11.318 | 3.630 | 624.968 | 129.122 | 129.122 | 0 | 14.499 | 114.625 | 0:01:40 |
| validator | 1 | aae22d729193b7092 | Validate the final tree | small | low | 1 | 13 | 26 | 4.969 | 842 | 244.182 | 82.531 | 82.531 | 0 | 14.369 | 17.074 | 0:27:38 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 162 | 325 | 232.318 | 60.319 | 18.988.980 | 2.048.879 | 1.862.009 | 186.870 |
| medium | 26 | 52 | 17.255 | 6.478 | 830.417 | 270.560 | 270.560 | 0 |
| small | 13 | 26 | 4.969 | 842 | 244.182 | 82.531 | 82.531 | 0 |
| **Total** | 201 | 403 | 254.542 | 67.639 | 20.063.579 | 2.401.970 | 2.215.100 | 186.870 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together; runs in which a project did not compile are counted:

- spec-author: test runs ArchitectureTests 3 full (259 s).
- skeptic: test runs Cli.Test 1 full, Tooling.Test 1 full, ArchitectureTests 1 full, SelfHosting.Test 1 focused (415 s).
- test-implementer: test runs Analyzer.Test 8 focused, Formatter.Test 2 focused, Cli.Test 4 full, Tooling.Test 2 full and 2 focused, ArchitectureTests 3 full and 1 focused, SelfHosting.Test 2 full and 2 focused (1743 s).
- implementer: test runs Analyzer.Test 2 focused, Formatter.Test 1 focused, ArchitectureTests 1 full, SelfHosting.Test 1 focused (124 s).
- cleaner: builds 2 (96 s); test runs Analyzer.Test 2 focused, Formatter.Test 1 focused, ArchitectureTests 1 full, SelfHosting.Test 1 focused, Cli.Test 1 full and 1 focused, Tooling.Test 1 full and 1 focused (458 s).
- spec-checker: test runs ArchitectureTests 2 full (202 s).
- lead: builds 1 (47 s); test runs SelfHosting.Test 1 focused (67 s).
- auditor: test runs Cli.Test 4 full and 1 focused, Analyzer.Test 7 focused, Formatter.Test 5 focused (468 s).
- validator: builds 1 (44 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (932 s).

## Decisions taken

11. Two the maintainer may want to see, both following the answer to question 2: a documentation `cref` to one of the methods, and Visual Basic's `SpecialDirectories.Temp`, are not reported. The others: fresh agents instead of continued ones, one owner for the test-code decision, the acceptance of the change doc, the Windows Forms members named only in the change doc, the test implementer as the owner of this repository's 8 uses, the full audit, the trace-test hint taken into the repair, and the cost of hundreds of nested uses left as it is.

## Suggestions

- The default test run leaves out the self-hosting scan, and the validator adds only the line-count rows. For a new rule, the row of that rule is the one check that this repository follows it on the final tree; the lead ran it by hand (`--filter "Name~<rule ID>"`). The validator could run it whenever the diff adds a rule.
- A change doc is filed by the month of the merge, and this run crossed the end of a month: the move cost a spawn of its own. The lead could be allowed to move the file, since nothing in it is rewritten but the date.
- The tests of a fixture change were green because the fixture itself had changed the case they stand for. The test implementer could repeat one deliberate break per behavior when it changes a shared fixture, as the audit did here.
