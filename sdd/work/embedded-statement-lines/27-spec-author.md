Role: spec author
Commit: d09c1ae971fd05c415945ce54fb6b60eb7aab68b
Verdict: text written

My prompt carried no intended fix, suspected cause, or hoped-for verdict; the maintainer's chat lines that came with the spawn were background only. The change is the one `26-auditor.md` finding #4 asks for.

## Changed requirements

No requirement's normative text changed. The restatements of the RH3208-003 / RH5403-003 refusal now point to the owning requirement, or state its condition as it does ("directly in front of the anchor"):

- FMT-PIPE-041 — the `FormatNodeInDocumentWithContextAsync` sentence: "It is withheld when a comment stands in the gap directly in front of the anchor RH3208-003 names, under the conditions RH3208-003 states, so no caller …". The looser paraphrase, which read literally withheld `L: /* a */ int F() => 1;`, is gone.
- `sdd/specs/analyzer/RH3208.md` intro — "the fix it withholds for a local function behind a label with a comment directly in front of the anchor that RH3208-003 names (RH3208-003)".
- `sdd/specs/analyzer/RH5403.md` intro — "The fix is withheld for a statement behind a label with a comment directly in front of the anchor that RH5403-003 names, under the conditions RH5403-003 states."
- `sdd/changes/2026-12/embedded-statement-lines.md`, *What* — states RH3208-003's condition: a comment that ends directly in front of the first label on the local function's line (`/* a */ L: int F() => 1;`), or, when no label's colon stands on that line, one that begins on a label's colon line and ends directly in front of the local function (`L: /* a` ⏎ `b */ int F() => 1;`).
- Same change doc, the *Affected requirements* row for RH3208-003: its parenthesis carried the same loose paraphrase ("a comment in front of the label or the local function on its line"); it now reads "with a comment directly in front of the anchor it names". This row was not named in my prompt, but it is the same FC-015 restatement as the finding's four; left as it was, finding #4 would stay partly open. Revert it if the lead holds to the narrower scope.

## Examples for the tests

_None._ No requirement or example changed.

## Examples checked

No example was added or changed. Text-only proof:

`TEXT-ONLY PROOF: PASS — base=d09c1ae head=worktree — 6 changed file(s) (6 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`

(The six include `00-lead.md` and `26-auditor.md`, committed after d09c1ae by the lead and the auditor.)

## Output questions

_None._

## Internal choices

- FMT-PIPE-041 and the RH5403 intro point to the owning requirement and do not restate its condition (alternative: restate the full condition; rejected as FC-015). The change doc's *What* paragraph states the condition in full, as a change doc describes the change to a reader without the specs.

## Follow-up candidates

_None._
