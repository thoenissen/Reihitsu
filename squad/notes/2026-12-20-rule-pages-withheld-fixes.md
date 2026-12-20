# rule-pages-withheld-fixes

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2287 |
| Pull request | #2367 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Remove rule-specific withheld-fix sentences from 35 rule pages | A (remove), but drop the appended "The code fix does this for you." and add a general safe-fix note to `general-notes.md` | Partly |
| 1a | output question | Confirmation: delete without appending; general-notes sentence wording | 1 confirmed; 2 A | Yes |

## Cost

- Two stops: the output-question batch of the docs lane and the confirmation the maintainer's added rule needed.
- The spec author ran twice: the first spawn ended once without a handover and was continued to write it; a fresh spawn carried out the maintainer's answers.
- Skeptic, test implementer, implementer, cleaner, and auditor skipped by the docs lane. No repair rounds.
- The validator ran the build-free case (architecture tests and Analyzer self-hosting tests).

## Usage

Session `14288d84-4905-5b9d-850e-dc23051297cc`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 5 | 39 | 84 | 17.110 | 3.244 | 5.034.115 | 131.389 | 0 | 131.389 | 66.416 | 101.284 | 0:08:31 |
| spec-author | 1 | a7d5fe07a5cef8c07 | Spec author for #2287 | large | medium | 1 | 27 | 54 | 15.101 | 4.889 | 1.579.883 | 85.739 | 85.739 | 0 | 15.671 | 75.913 | 0:03:23 |
| spec-author | 2 | a3749f9851dee90d8 | Spec author: apply maintainer answers | large | medium | 1 | 7 | 14 | 3.344 | 297 | 165.968 | 27.352 | 27.352 | 0 | 15.952 | 17.245 | 0:00:46 |
| spec-checker | 1 | abdb64645b68041e1 | Spec checker for #2287 | medium | medium | 1 | 5 | 10 | 2.201 | 198 | 100.358 | 23.396 | 23.396 | 0 | 15.286 | 14.556 | 0:00:15 |
| validator | 1 | af433f1a234066e02 | Validator for #2287 | small | low | 1 | 6 | 12 | 3.009 | 305 | 113.451 | 18.574 | 18.574 | 0 | 15.243 | 9.795 | 0:02:41 |
| issue-manager | 1 | a33a42fd7525c0a19 | Issue manager for #2287 | medium | medium | 1 | 7 | 14 | 2.949 | 111 | 169.727 | 30.584 | 30.584 | 0 | 15.231 | 20.737 | 0:00:24 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 73 | 152 | 35.555 | 8.430 | 6.779.966 | 244.480 | 113.091 | 131.389 |
| medium | 12 | 24 | 5.150 | 309 | 270.085 | 53.980 | 53.980 | 0 |
| small | 6 | 12 | 3.009 | 305 | 113.451 | 18.574 | 18.574 | 0 |
| **Total** | 91 | 188 | 43.714 | 9.044 | 7.163.502 | 317.034 | 185.645 | 131.389 |

## Time

Spawn durations: spec author 3:23 and 0:46; spec checker 0:15; validator 2:41; issue manager 0:24; lead 8:21 (up to the note).

From the timing log: no builds. Architecture tests 1 full run (validator, 126 s); Analyzer tests 1 focused run (validator, self-hosting, 22 s).

## Decisions taken

3. The maintainer overruled one of them (appending "The code fix does this for you."). The other two: dropping RH5417's list of member kinds the fix covers, and no spec change because every removed behavior is already a requirement.

## Suggestions

- The spec author appended a sentence to keep *How to fix it* saying whether the fix does it, as `create-rule-doc` asks; the maintainer found it redundant next to the **Code Fix** row. `create-rule-doc` could say that the **Code Fix** row already answers that question, so a page need not repeat it in prose.
