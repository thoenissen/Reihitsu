# playground-large-input-latency

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issues #2090, #2091 |
| Pull request | #2213 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None reached the maintainer.

## Cost

No stops and no repair rounds. The skeptic (one spawn) measured both issues in a headless-browser Release publish and found both premises overstated: the page's size-dependent cost per key is about 5 ms at 1000 lines, below a frame, and the formatter itself holds 80-85% of Format's blocked time, which no Playground-side change can reach. Both issues are `agent-filed`, nothing visible was in question, so the lead dropped both changes and ended the run after the skeptic; the bug-fix lane's later roles were skipped because the diff holds no spec, test, or compiled file. The skeptic was the run's only expensive spawn (a full publish plus Playwright measurements).

## Usage

Session `858f83ad-95a5-58bf-87b6-50f63bb06567`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 2 | 20 | 44 | 9.844 | 2.842 | 1.736.907 | 81.749 | 0 | 81.749 | 52.470 | 59.165 |
| skeptic | 1 | a67ac7d7a7d42e75b | Skeptic premise check #2090 #2091 | large | high | 1 | 43 | 86 | 45.293 | 20.256 | 3.662.921 | 130.414 | 130.414 | 0 | 13.120 | 123.234 |
| issue-manager | 1 | a9f2e186738bbf52a | File follow-ups for latency run | medium | medium | 1 | 7 | 14 | 4.180 | 401 | 225.929 | 45.994 | 45.994 | 0 | 13.019 | 38.271 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 63 | 130 | 55.137 | 23.098 | 5.399.828 | 212.163 | 130.414 | 81.749 |
| medium | 7 | 14 | 4.180 | 401 | 225.929 | 45.994 | 45.994 | 0 |
| **Total** | 70 | 144 | 59.317 | 23.499 | 5.625.757 | 258.157 | 176.408 | 81.749 |

## Decisions taken

Three: dropping both changes on the skeptic's verdict (`agent-filed`, nothing visible in question), skipping the bug-fix lane's remaining roles for a diff without spec, test, or compiled file, and keeping the bug-fix claim for a diff that holds only this note. The first is the one the maintainer may want to see: the run ships no code, and both issues are linked with `Refs` so the maintainer can close them.

## Suggestions

- The playbook has a path for an issue no caller reaches (*Not reachable*) but none for a skeptic "do not make the change" on an `agent-filed` issue that the lead takes for every issue of the run: which roles still run and whether a PR holding only the note is published is left to the lead. This run followed *Not reachable* by analogy.
- Latency issues have no deterministic reproduction in the bug-fix lane; the evidence is a browser measurement in a handover, which is deleted before publishing. The PR body carried the measurement here.
- `squad/maintainer.md`'s visible surfaces omit the Playground page (filed as #2217).
