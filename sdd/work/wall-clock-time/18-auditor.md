Role: auditor
Commit: 4a06fb3506f1c57a52951507ee4f897a8ad4a649
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is the delta of repair round 2 (decision 12) against 05fd46a, which `15-auditor.md` audited. It is not a full audit.

- **Head and base.** Head 4a06fb3 is checked out, and the tree is clean. `git ls-remote origin refs/heads/main` returns 9e8e84586580f6a1ace4d6c725a1df057da6a543, as the prompt says, and that commit is an ancestor of the head.
- **What changed.** Outside `sdd/work/`, `05fd46a..4a06fb3` touches two files, as `16-implementer.md` and `17-spec-checker.md` describe:
  - `scripts/README.md`: *Spawns stay apart*, a new **Prompts** bullet, and *Duration*;
  - `scripts/usage.sh`: every changed line is a `#` comment (header lines 24–25 and 35–36, and the `prompts_def` comment at 120–122). No jq program changed.
- **Lane.** `scripts/lane-check.sh tooling` prints "confirmed". Scope did not grow.
- **No test re-run.** No compiled file and no script statement changed. I trust the implementer's 404/404 tooling run.

Status of the previous findings:
- **#6 closed.** The prompt is now defined in one place, the README **Prompts** bullet. *Spawns stay apart* no longer says what the `Prompts` column counts. The `usage.sh` header refers to README "Prompts" and "Duration" and no longer restates them. The *Duration* limits are now conditions that follow from the definition, not claimed mechanisms. The continuation case is worded as inferred. `rg` outside `sdd/work/` finds no remaining "counts the instructions", "continuation adds", or "two continuations within one lead prompt".
- **#1–#5** were closed by earlier audits. This delta does not touch them.

I checked each claim of the new text against the code and against this session's transcripts (`~/.claude/projects/-home-user-Reihitsu/d42e7a5f-…`: the lead plus 18 subagents, 9 foreground and 9 background):

- **Definition (README Prompts; `prompts_def` comment).** `prompted_responses` keeps the `user` lines whose `promptId` is not null, groups them by `promptId`, and takes the minimum timestamp as the start. A response goes to the latest prompt whose start is `<= ` its timestamp, and to `-` when there is none. "At or before" now matches `<=`. The removed comment said "started before it", which was strict.
- **"A spawn's first instruction is its first prompt."** Holds as observed. Each of the 18 subagent transcripts carries exactly one `promptId`, and it is the id of the lead prompt that spawned it. Three subagents spawned within lead prompt `07f684b3…` all carry that id.
- **The lead's spans include foreground subagents' runs.** Holds as observed. Lead prompt `07f684b3…` contains the tool results of the foreground implementer and spec checker of this round, so their runs fall between the lead's first and last responses in that prompt.
- **A background subagent adds only the time the lead keeps responding** (hint 2 of `15-auditor.md`, reworded). Holds as observed. Every background hand-back opens a new lead prompt with a new `promptId` ("Another Claude session sent a message"; 12 such prompts). `usage.sh --json` gives the lead 928 s over a session that has run for more than an hour.
- **Continuations and messages to a running agent.** These remain unobserved: no subagent of this run has more than one `promptId`. The text now says so.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
_N/A — no predicate, guard, or exemption changed; the delta is Markdown and `#` comment lines._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a prompt is, as prose | `scripts/README.md` **Prompts** (276) is the definition. The `usage.sh` header (24–25) and README *Duration* (280) refer to it. The `prompts_def` comment (120–122) describes the jq it sits on and cites README "Prompts" | one definition. The `prompts_def` comment is the code's own description, which FC-031 requires, and it agrees with the README clause for clause (user lines sharing a `promptId`, earliest start, `<=`, `-`). The earlier drift between the four statements is gone |
| What a prompt is, in code | `prompted_responses` in `scripts/usage.sh`, used by `turns_of` and `context_of` | one owner, unchanged |
| Duration rule (sum and floor once), as prose | README *Duration*, the `usage.sh` header (32–36), the `context_of` comment, `squad/notes/README.md` line 42 | consistent. The `usage.sh` header now refers to README for the limits instead of restating them |

## Assertion adequacy
_N/A — the delta adds or changes no test._

## Failure classes dismissed
- FC-001, FC-002: no guard changed.
- FC-003, FC-016: no behavior changed. The class of #3 and #5 is unchanged since `15-auditor.md`.
- FC-004 to FC-014, FC-018 to FC-030, FC-033, FC-034, FC-036, FC-038 to FC-046: the delta is Markdown and Bash comments. It reaches no analyzer, code fix, formatter phase, rewrite, trivia, unsupported shape, bug reproduction, or compiled code.
- FC-015: applied (see *Policy ownership*). One code owner and one prose definition.
- FC-017: no test changed.
- FC-031: applied. Every changed comment describes the unchanged code, which I checked against `prompted_responses`, `turns_of`, and `context_of`. No `TODO`, no commented-out code, and no tracker number.
- FC-032: no build-relevant change since the cleaner's clean result. The validator runs after this audit.
- FC-035: no expected value changed.
- FC-037: the `usage.sh` edit is not text-only by `verify-text-only.sh`, which checks only C#. I checked by hand that every changed `usage.sh` line is a `#` comment. Decision 12 records the failed proof and routes the edit through a repair round.

Check 9 (scope): only decision 12. Check 10: no visible surface. Check 11: no code fix or formatter code.

## Architecture findings
_None._ The architecture finding of `15-auditor.md` (the prompt definition stated in four places) is resolved by its cause: there is now one prose definition, and the other places refer to it.

## Hints
1. **The `Prompts` column counts response groups, not prompts.** README **Prompts** says the column "counts by" the definition. It does not say what that means at the edges. `turns_of` groups responses, so:
   - a prompt without a response is not counted (`MixedPromptTranscript`'s second prompt is an example);
   - a `-` group of responses that come before every prompt is counted as one.

   This is unchanged behavior, and this session's lead shows 14 prompt ids and 14 in the column. Only a reader who compares the column with the transcript would notice.
2. **Hint 1 of `15-auditor.md` still stands.** `PromptSpansOf` in `UsageScriptDurationTests` models prompts more narrowly than `prompted_responses`. This delta does not touch it. The transcripts of this session show `tool_result` `user` lines under the same `promptId` as the prompt's first line, which is the shape that hint named. A fixture copied from a real transcript would hit it.

## Follow-up candidates
_None._
