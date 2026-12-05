# union-support-removal

| | |
|---|---|
| Date | 2026-12-05 |
| Run | issue #2037 |
| Pull request | #2095 |

## Questions to the maintainer

None. The run raised no output question and no escalation.

## Cost

No stops and no repair rounds; each role was spawned once (skeptic, test implementer, cleaner, spec checker, validator; spec author, implementer, and auditor are not part of the tests lane). The skeptic and the test implementer carried the cost: both ran the eight documentation-rule test classes several times to sort the 57 `CompilerDiagnostics.None` sites by the compiler error each one hides. The validator's first foreground run hit its 10-minute tool wait and was restarted in the background.

## Usage

Session `adfd74b2-cfd9-5575-88b7-f71a32a8d06f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 23 | 56 | 9.250 | 1.130 | 1.975.815 | 74.942 | 0 | 74.942 | 52.601 | 53.151 |
| skeptic | 1 | ad675d4681cd87098 | Skeptic for issue #2037 | large | high | 1 | 35 | 70 | 27.420 | 8.714 | 2.314.057 | 189.236 | 189.236 | 0 | 12.960 | 105.183 |
| test-implementer | 1 | a61149ee8e0b81b3d | Test implementer for #2037 | large | medium | 1 | 34 | 68 | 21.470 | 7.797 | 2.108.480 | 166.788 | 166.788 | 0 | 13.487 | 76.826 |
| cleaner | 1 | a04983fe619b4ec82 | Cleaner for #2037 | medium | low | 1 | 4 | 8 | 1.019 | 0 | 50.859 | 19.460 | 19.460 | 0 | 13.382 | 6.080 |
| spec-checker | 1 | aff59ceaaae6cc16c | Spec checker for #2037 | medium | medium | 1 | 4 | 8 | 1.769 | 103 | 72.028 | 32.131 | 32.131 | 0 | 12.922 | 19.211 |
| validator | 1 | a35dc30b7c8338feb | Validator for #2037 | small | low | 1 | 10 | 20 | 3.708 | 401 | 167.519 | 74.416 | 74.416 | 0 | 12.930 | 16.126 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 92 | 194 | 58.140 | 17.641 | 6.398.352 | 430.966 | 356.024 | 74.942 |
| medium | 8 | 16 | 2.788 | 103 | 122.887 | 51.591 | 51.591 | 0 |
| small | 10 | 20 | 3.708 | 401 | 167.519 | 74.416 | 74.416 | 0 |
| **Total** | 110 | 230 | 64.636 | 18.145 | 6.688.758 | 556.973 | 482.031 | 74.942 |

## Decisions taken

Four. The one the maintainer may want to see: the issue suspected that the `CompilerDiagnostics.None` settings next to the helper existed because of the missing union types; the skeptic showed they hide unrelated compiler errors (CS1569 from Roslyn's documentation writer on union `<param>`/`<paramref>`, and the deliberate CS0260/CS0101 of tests that omit `partial` or declare a type twice). The lead widened the cleanup from the 12 RH8030/RH8108 sites the issue names to all 57 sites in eight files, removed `None` where the test is green, expected CS0260/CS0101 explicitly where possible, and kept `None` for the CS1569 sites behind one shared helper that states the reason once.

## Suggestions

_None._
