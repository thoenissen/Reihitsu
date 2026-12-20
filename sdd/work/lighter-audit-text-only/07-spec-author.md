Role: spec author
Commit: 37cfd4d
Verdict: text written

Text cleanup after audit 2 (`06-auditor.md`, verdict `pass, text cleanup`), worklist from `00-lead.md` decision 11. The prompt carried no intended fix, suspected cause, or hoped-for verdict. `CLAUDE.md` is untouched (decision 10).

## Changed requirements
_None._ No spec changes. Text edits:

- Finding #7: `.claude/agents/auditor-light.md` `description` and the `auditor-light` row in `.claude/agents/README.md` no longer restate the reduced-audit shape ("Markdown or comments", narrower than the role, which also admits C# layout-only changes the proof covers). Both now point to the owner, `squad/roles/auditor.md`, *Reduced audit*, so they cannot drift from it again.
- Hint 1: `squad/lead.md` section 6 step 4 now says that when the separate wrapper is spawned, the prompt still asks for the reduced audit, because the role runs a full audit without that request.

## Examples for the tests
_None._

## Examples checked
_N/A — no examples._ Proof: `TEXT-ONLY PROOF: PASS — base=b89fd6a head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`. Lane: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. No link targets changed.

## Output questions
_None._

## Internal choices
- #7 fixed by pointing to the role instead of restating "Markdown, or C# comments or layout"; alternative was the restatement, which keeps two more copies of the rule.
- The hint is closed in lead step 4 only; the wrapper body ("spawned for a reduced audit") is left as is, since the role's rule already resolves it and the lead now always sends the request. Alternative: also qualify the wrapper body.

## Follow-up candidates
_None_ new.
