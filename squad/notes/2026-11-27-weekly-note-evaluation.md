# weekly-note-evaluation

| | |
|---|---|
| Date | 2026-11-27, updated 2026-12-07 |
| Run | Evaluation of the run notes from 2026-11-03 to 2026-12-07 (process topic, no issue) |
| Pull request | none (branch `weekly-note-evaluation`) |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | process | Implement the tool allow-list first and measure, or file all issues at once | A (allow-list first, then measure) | yes |
| 2 | process | Where the policy sections of `AGENTS.md` move | A (a doc under `sdd/`) | yes |
| 3 | process | One umbrella issue with sub-issues, or separate issues | B (separate issues) | no |

The maintainer asked to file only the allow-list issue for now, to delete no notes yet, and to measure about ten squad runs before continuing.

## Cost

### Cost per run

109 notes carry a usage table. Prices applied: large $4 / $20 per million input / output tokens, cache read $0.20; medium $2 / $10, cache read $0.10; small $0.10 / $0.50, cache read $0.01. Cache writes: the lead's session writes with the 1-hour lifetime (2× input), subagents with the 5-minute lifetime (1.25× input), both measured in this session.

| | |
|---|---|
| Mean per run | $26.50 |
| Median per run | $21.30 |
| Range | $2 to $145 |
| Total, 109 runs | about $2,900 |

Runs got cheaper: $45–80 in early November, $17–28 in the last days. Eight of the ten most expensive runs bundled two to six issues.

### Share per role, and spawns per run

| Role | Share | Spawns per run |
|---|---|---|
| test-implementer | 22.6 % | 2.2 |
| auditor | 17.6 % | 1.8 |
| spec-author | 17.6 % | 2.7 |
| implementer | 12.4 % | 1.6 |
| lead | 12.1 % | 1 |
| skeptic | 10.8 % | 0.9 |
| spec-checker, cleaner, issue-manager, validator | about 7 % together | |

These shares were computed with 2× cache writes throughout; with the measured lifetimes they shift only slightly.

### Where the tokens go

- Cache writes are the largest token cost. Their share was about 46 % under the first 2× assumption, and less with the measured 1.25× for subagents.
- Thinking is 2–13 % of a role's cost.
- Spawns after the first of the same role (amendments, repair rounds) are 28 % of the cost.
- Cache misses in subagents cost about $0.60 per run (about 2 %). They concentrate in the implementer and the test implementer, whose test runs take longer than the 5-minute cache. The estimate is cache write minus context growth minus startup context.

### Startup context, measured by probe spawns that read nothing

| | validator | implementer |
|---|---|---|
| First request | 23,166 tokens | 82,084 tokens |
| Of which `CLAUDE.md` + `AGENTS.md` | about 11k tokens (44k characters) | about 11k tokens |
| Tools | 6 (allow-list) | 56 (deny-list: every tool of the cloud session) |
| Cache lifetime | 5 minutes | 5 minutes |

The roughly 57k-token difference is tool definitions. About 30 of the 56 tools are `claude-code-remote` tools; the others include Artifact, Docs, and the plugin tools. Applied to the notes, those definitions cost about 26 % of a run; `AGENTS.md` costs about 5 %.

`CLAUDE.md` and `AGENTS.md` are injected into every subagent, the validator included, as an `instructions` attachment. There is no per-agent opt-out, so only a smaller `AGENTS.md` reduces that part.

### Size of the `AGENTS.md` sections (characters)

| Section | Characters | Proposed target (issue 2) |
|---|---|---|
| Formatter phase ownership table | 12.0k | A formatter architecture doc; `PhaseOwnershipDocumentationTests` reads the table from `AGENTS.md` and moves with it |
| High-level architecture | 2.8k | A formatter architecture doc |
| Code-fix coverage, Supported inputs, Issue intake | 10.6k | A policy doc under `sdd/`, required reading for the skeptic, spec author, test implementer, and auditor |
| Asking the maintainer, Output questions | 4.8k | A doc read before asking; the lead reads it at the start |
| Key conventions | 5.5k | Split by who needs it |
| Build/test, workflow, language, squad and SDD pointers | about 4.3k | Stays, together with an index of trigger-based reads |

## Usage

Session `7209ef3f-40a5-5ba8-be6e-4d08dd2b8e0d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 30 | 61 | 30.355 | 14.554 | 5.283.734 | 157.924 | 126.567 |
| implementer | 1 | a11a0d007feb6f8f0 | Probe implementer startup context | large | medium | 1 | 1 | 2 | 52 | 0 | 0 | 82.084 | 0 |
| validator | 1 | a84ca5529eafa7516 | Probe validator startup context | small | low | 1 | 1 | 2 | 145 | 92 | 0 | 23.166 | 0 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write |
|---|---|---|---|---|---|---|
| large | 31 | 63 | 30.407 | 14.554 | 5.283.734 | 240.008 |
| small | 1 | 2 | 145 | 92 | 0 | 23.166 |
| **Total** | 32 | 65 | 30.552 | 14.646 | 5.283.734 | 263.174 |

## Measurement after the allow-lists (#1982), 2026-11-28

Fourteen runs merged after #1980 (#1983 to #2003). With the run mix held constant, the allow-lists and the main-session deny list save about 21 % of run cost, about $4.50 per run: $3.90 from the subagents and $0.60 from the lead. Subagent roles start about 45k tokens lighter, and the validator, which did not change, stays flat. Repeat spawns fell from 29.7 % to 21.1 % of cost. The comment drafted for #1982 holds the tables and the recommended order: `AGENTS.md`, then `squad/README.md`, `usage.sh` startup columns, repair-round reduction, and the medium-tier implementer trial.

## Follow-up round, 2026-11-29

Steps 1–4 were filed as #2005–#2008 and merged in #2009 and #2010. Their runs filed two follow-ups. #2012 (a test linking `LaneClassifier` to the `AGENTS.md` read list) was closed as not planned: it would fail on `sdd/README.md`, which is text, and it guards only a rare, deliberate move. #2011 (a compile-only check for spec examples) is kept. The note suggestions from 2026-11-27 and 2026-11-28 that `main` does not cover yet were filed as one issue, #2013, to run together with #2011. Dropped: a SonarCloud nullable check, a chunked `test.sh`, and a duplicate check for text moves. The medium-tier implementer trial waits for about ten runs on the new baseline.

## Measurement after the slimming (#2009, #2010, #2014), 2026-12-07

Sample: the 52 run notes with a pull request after #2014 (#2017 to #2152, 2026-11-29 to 2026-12-07). Prices and cache-write lifetimes as above; the notes now split cache writes into 5-minute and 1-hour, so no lifetime is assumed.

| | Before allow-lists (110) | Allow-lists (17) | Slimmed (52) |
|---|---|---|---|
| Mean per run | $26.33 | $15.67 | $19.32 |
| Median per run | $20.99 | $10.62 | $15.55 |
| Spawns per run | 15.2 | 11.5 | 13.5 |
| Share of repeat spawns | 29.7 % | 21.6 % | 22.9 % |
| First context of a subagent | about 82k (implementer) | about 23k | 13.5k (measured) |
| Questions to the maintainer per run | 2.55 | 1.41 | 3.08 |
| Answered as recommended | 87 % | 75 % | 96 % |

- **Startup.** Every subagent starts at 13.1k–13.8k tokens, about 9.7k below the allow-list baseline. Adding those 9.7k back to every spawn and response of the 52 runs gives the saving on the same work: 5.4 %, about $1.10 per run (expected 6–8 %). The lead starts at 52k.
- **Why the mean still rose.** The run mix: the allow-list sample was 17 runs with several small tooling runs, the slimmed sample is mostly formatter join and layout runs with more stops (3.08 questions per run). Within the slimmed sample, cost is flat (first half $18.54, second half $20.09) and repeat spawns fall (25.7 % to 20.4 %).
- **Where the cost is now.** Per run: test-implementer $4.02, spec-author $3.68, auditor $3.46, lead $3.07, skeptic $2.77, implementer $1.81. The skeptic and the auditor are the largest single spawns: about 140k tokens of context growth each, at high effort. The spec author is spawned 2.6 times per run.
- **Repair rounds (#2008).** Repeat spawns stay at about 21–23 % overall; the later half of the sample is lower, so the matrices and early shape questions show a weak effect so far.
- **Questions.** 96 % of the 160 questions were answered as recommended. Most second batches came from a first batch that did not show all neighbours of a shape (see the suggestions below).

### Suggestions from the notes of 2026-11-27 to 2026-12-07 that `main` does not cover

Grouped; the number is how many notes raise it.

1. **GitHub fallback (9).** No session had the GitHub MCP server. Roles, `lead.md` (which forbids `gh api`), `CLAUDE.md`, and the commands name only `mcp__github__*`; the issue manager's first spawn filed nothing in three runs. Name `gh api` (REST) as the route when the MCP server is absent.
2. **Relayed maintainer decisions (5).** Triage and coordinator comments that relay a maintainer decision carry the agent footer, so runs re-ask them as proposals (`sdd/policy.md`, *Issue intake*). The commands that relay decisions could quote the maintainer's answer in a form the policy accepts.
3. **Intake on `main` (9).** Issues whose recommended output already holds on `main`, that a change doc already answers, or whose lane does not match their "Done when" cost a spec-author pass each. Triage or the lead's claim could run the issue's input on `main` and check the lane against "Done when".
4. **Neighbours in the first shape batch (7).** Second batches came from neighbours of the first: punctuation and literals beside a join, inserted as well as removed line breaks, invalid-first inputs, operand and receiver neighbours.
5. **Fix results predicted from the formatter (3).** The spec author predicted code-fix outputs without the fix's own requirement (SHARED-BODY-003); a change doc could name the requirement that decides each fix's output.
6. **Failure-class rows (7).** Converted vs own type (`object` and `dynamic`), recursion depth on the analyzer path, a performance matrix (list length, nesting, bracket depth), what stands in front of an anchor token, a directive in an ordering fix's crossed span, a rename row for diagnostic comparisons, and Fix All composition for rename fixes.
7. **An analyzer-only mode of `apply-fix.sh` (3).** Rules without a fix had no script for a real "Before"; roles built throwaway harnesses.
8. **Unused `using` directives in test projects (2).** Two audit rounds; #2039 is open.
9. **Validator duration (3).** The default test run exceeds a 10-minute foreground call; the role file could say to run it in the background.
10. **Role-file lines (8).** Implementer: Release build at the end, reuse a sibling's private helper, add a code-owner entry for a new shared type, search for statements of a fact it changes. Test implementer: tag only when an unchanged requirement decides the value, run join expectations through `format.sh`, check changed expectations of existing tests, size the matrix to the change, size time-bounded tests with a wide margin.

## Decisions taken

- No note is deleted yet. The notes stay as the baseline for the comparison after the allow-list change.
- The Sonnet implementer trial waits until the startup changes have landed, because they change the baseline it is judged against.
- The light lane for diagnostic-text-only changes is already #1906 and is not filed again.

## Suggestions

These are the planned issues, in order. Only issue 1 is filed now.

1. **Give every squad role a tool allow-list.** Expected effect: about −25 % run cost. Measure it with `scripts/usage.sh --json` (`first_context_tokens`) over about ten runs.
2. **Shrink `AGENTS.md` to the rules that always apply plus an index of trigger-based reads.** Distribute the sections as in the table above; the policy sections go to a doc under `sdd/` (answer 2A).
   - Reads must be triggered by a condition ("before you change a formatter phase, read …"), never "when needed": an agent does not know which rule it is missing.
   - The policy sections stay required reading for the roles that judge (skeptic, spec author, test implementer, auditor).
   - Role files list their required reads; the wrappers only point to the role file and copy no text.
3. **Split `squad/README.md` (32k characters, read completely by every role) into a core for every role and parts only some roles need.**
4. **Make startup cost visible in the Markdown table of `scripts/usage.sh`:** first context per spawn, and cache writes split into 5-minute and 1-hour.
5. **Move the failure-class matrices proposed in about 20 notes into `failure-classes.md`.** Each audit found the next axis of a class the skeptic had enumerated only partly.
   - Proposed matrices: both sides of every token a fix removes; a trivia axis (none, `/* */`, `/** */`, directive); every parent of a Roslyn node type; documentation-comment ownership; tokens that touch once elastic trivia is removed; fixtures with at least three elements when a rule picks "the last" one.
   - Refuse a rare class as a whole at the first repeat.
6. **Ask principle questions and sibling questions before the first full spec draft** (about 12 notes).
7. **The spec author compiles and checks every example before handing over** (about 6 notes).
8. **Reduce sandbox friction.**
   - A chunked mode for `scripts/test.sh`: the test host runs out of memory on a whole analyzer project.
   - A `MarkupMode.Allow` hint in the test-implementer role.
   - The worktree recipe for a before-run in the role files: the no-stash rule exists, but roles broke it.
   - Lane-check classification of the run note.
9. **Try a medium-tier implementer** in single-issue bug-fix runs, after issues 1–3.
   - Saving: about 6 % of the cost ($1.90 per run).
   - Break-even: at most one extra repair round every three to four runs.
   - Measure per run the repair rounds the implementer caused, and the disputes it raised or missed.

### Evaluation script

Run from the repository root.

```python
import glob, statistics as st
P = {'large': (4, 20, 0.2), 'medium': (2, 10, 0.1), 'small': (0.1, 0.5, 0.01)}
P.update({'claude-opus-5-5': P['large'], 'claude-sonnet-5-5': P['medium'], 'claude-haiku-5-5': P['small']})
n = lambda s: int(s.replace('.', '') or 0)
runs = {}
for f in glob.glob('squad/notes/2026-*.md'):
    hdr, cost = None, 0.0
    for line in open(f):
        if not line.startswith('|'):
            continue
        c = [x.strip() for x in line.strip().strip('|').split('|')]
        if c[0] == 'Agent':
            hdr = c
            continue
        if hdr and len(c) == len(hdr):
            d = dict(zip(hdr, c))
            tier = d.get('Tier', d.get('Model'))
            if tier not in P:
                continue
            i, o, cr = P[tier]
            write = 2 if d['Agent'].startswith('lead') else 1.25
            cost += (n(d['Input']) * i + n(d['Output']) * o + n(d['Cache read']) * cr + n(d['Cache write']) * i * write) / 1e6
    if cost:
        runs[f] = cost
print(len(runs), round(st.mean(runs.values()), 2), round(st.median(runs.values()), 2))
```
