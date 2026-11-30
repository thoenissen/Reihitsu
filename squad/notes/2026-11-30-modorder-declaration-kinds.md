# modorder-declaration-kinds

| | |
|---|---|
| Date | 2026-11-30 |
| Run | issue #1338 |
| Pull request | #2034 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Should RH7105/RH7106 report and fix enum, destructor, local-function, and accessor modifier lists (lambda stays unreported)? | A — report and fix all | yes |

## Cost

One output-question batch, asked before the test implementer; no escalations, no repair rounds. The spec author ran twice: the skeptic showed the change doc's `Why` rested on P11 and on an agent-written "decision", so the second spawn rewrote it and recorded the answer. The cleaner ran twice: the second spawn fixed a doc comment the auditor flagged as a hint, proved text-only, so no second audit. The test implementer (~164k context growth) and the auditor (~150k) were the most expensive spawns. The validator's first default run hit the background-command time limit during the Playground project and was repeated once.

The lead's own question showed one input that does not compile (`static` property with a `readonly` accessor, CS8657); the spec author caught it in the next stage, and the lead corrected it to the maintainer without a re-ask since the answer's meaning held.

## Usage

Session `ed915246-93d1-5c8b-be31-e5789716688e`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 48 | 112 | 23.208 | 3.093 | 5.144.906 | 226.025 | 0 | 226.025 | 52.948 | 94.363 |
| spec-author | 1 | a78e6eefa858bcea7 | Spec author for #1338 | large | medium | 1 | 29 | 58 | 24.773 | 9.482 | 2.040.038 | 94.237 | 94.237 | 0 | 14.242 | 86.954 |
| skeptic | 1 | a8ebe952bfd2686f8 | Skeptic for #1338 | large | high | 1 | 33 | 66 | 35.371 | 17.893 | 2.522.128 | 124.073 | 124.073 | 0 | 13.801 | 116.771 |
| spec-author | 2 | a4c326282e053eff8 | Spec author amendment #1338 | large | medium | 1 | 12 | 24 | 7.758 | 1.368 | 396.232 | 47.118 | 47.118 | 0 | 13.937 | 33.183 |
| test-implementer | 1 | a91f6476f114cffcf | Test implementer for #1338 | large | medium | 1 | 39 | 78 | 53.808 | 15.594 | 3.990.805 | 172.197 | 172.197 | 0 | 13.779 | 164.174 |
| implementer | 1 | ae4690fa056b61f9b | Implementer for #1338 | large | medium | 1 | 26 | 52 | 21.670 | 5.975 | 1.495.315 | 81.587 | 81.587 | 0 | 13.869 | 73.474 |
| cleaner | 1 | a0c84f526925f8d01 | Cleaner for #1338 | medium | low | 1 | 4 | 8 | 1.050 | 0 | 57.903 | 23.210 | 23.210 | 0 | 13.672 | 9.540 |
| spec-checker | 1 | a7a08e1fb177a4a98 | Spec checker for #1338 | medium | medium | 1 | 8 | 16 | 3.160 | 561 | 198.502 | 42.735 | 42.735 | 0 | 13.216 | 29.521 |
| auditor | 1 | ad0e01ae0d4047f88 | Auditor for #1338 | large | high | 1 | 34 | 68 | 31.709 | 18.272 | 3.364.245 | 158.433 | 158.433 | 0 | 13.251 | 150.477 |
| cleaner | 2 | a0e3a42f16753c4f2 | Cleaner comment fix #1338 | medium | low | 1 | 4 | 8 | 2.100 | 74 | 55.076 | 21.853 | 21.853 | 0 | 13.778 | 8.077 |
| validator | 1 | affefccceecff9c4c | Validator for #1338 | small | low | 1 | 16 | 32 | 5.307 | 742 | 301.046 | 76.736 | 76.736 | 0 | 13.187 | 15.499 |
| issue-manager | 1 | a2dc7f3d2a4d1eac8 | Issue manager for #1338 | medium | medium | 1 | 7 | 14 | 2.944 | 322 | 143.598 | 24.113 | 24.113 | 0 | 13.361 | 16.047 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 221 | 458 | 198.297 | 71.677 | 18.953.669 | 903.670 | 677.645 | 226.025 |
| medium | 23 | 46 | 9.254 | 957 | 455.079 | 111.911 | 111.911 | 0 |
| small | 16 | 32 | 5.307 | 742 | 301.046 | 76.736 | 76.736 | 0 |
| **Total** | 260 | 536 | 212.858 | 73.376 | 19.709.794 | 1.092.317 | 866.292 | 226.025 |

## Decisions taken

Ten. The ones the maintainer may want to see: the list of checked declarations is now stated once in `ModifierOrderingUtilities.CheckedDeclarationKinds` and used by both analyzers and their fix (an architecture finding: three drifted copies), widening Core helpers to `SyntaxNode`; `OrderingDeclarationUtilities.TryGetMemberDeclaration` was kept although it has no production caller left.

## Suggestions

- The lead's output question should be built from a role's drafted input byte for byte, or run through `compile-fixture.sh` when the lead edits it: this run's edit added a non-compiling shape.
- Issue texts that cite a principle ("decided by P11") were agent-written here; the skeptic caught that the principle did not apply. A check of the cited principle at intake would have saved one spec-author spawn.
