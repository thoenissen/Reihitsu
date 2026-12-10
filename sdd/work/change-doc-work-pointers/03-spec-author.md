Role: spec author
Commit: d1c9953
Verdict: text written

The prompt carried no intended fix, suspected cause, or hoped-for verdict; it named the skeptic's findings 1–4 and `00-lead.md` decisions 4 and 5. Each change below was re-derived from the deleted handovers, read with `gh api repos/thoenissen/Reihitsu/contents/<path>?ref=<sha>`: region-column-nested-rows at ced20d4 (`00-lead.md`, `05-spec-author.md`), ordering-move-directives at 83f0e54 (`00-lead.md`), comma-comment-layout at 5195585 (`00-lead.md`, `04-skeptic.md`).

## Lane check

```
LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change
TEXT-ONLY PROOF: PASS — base=29cc728 head=worktree — 8 changed file(s) (8 non-compiled, 0 C# comment/layout-only); xml-doc impact: none
```

(`scripts/lane-check.sh behavior-change --head worktree`; `scripts/verify-text-only.sh --base 29cc728 --head worktree`.)

## Changed requirements

None. No spec, requirement ID, rule page, or code owner changes; no `Status` changes. Change-doc text only:

- `sdd/changes/2026-11/region-column-nested-rows.md` (finding 1, decision 4):
  - *Decisions*, "A comment in front of a row's opening brace keeps its line": "(handover 05, output question 1)" replaced by the record of batch 3: answer A extended 3B to a comment between `new[]` and the opening brace, behind the opening brace, and behind the last element, with the question's two inputs (`var e = new[] /* c */ { 1,⏎2 };`, `int[] a = { /* first */ 1,⏎2 /* last */ };`). Source: 05-spec-author *Output questions* §1; that run's `00-lead.md`, "Batch 3 answered: A".
  - *Alternatives considered*: new bullet for the rejected option, batch 3 B (an initializer with a comment next to a brace the rule would move left as written), from §1's option B.
  - *Why*, line 19: "(batches 1, 1b, 1c in the run's lead note)" → "(batches 1, 1b, and 1c)"; the answers are stated in the bullets below it.
  - *Why*, line 25: "(lead note, *Confirmed examples*)" removed; the sentence already says the examples below and in FMT-BREAK-046 are those outputs. The count eight matches that run's `00-lead.md` *Confirmed examples* (entries 1–8).
  These two pointers to the deleted `00-lead.md` were not named by the skeptic; the broader search below found them.
- `sdd/changes/2026-11/ordering-move-refuses-conditional-groups.md` (finding 2): "the two output questions of this run" → "this change's two output questions, those of thoenissen/Reihitsu#1668". The run (PR #1940) asked six, 970-1..4 and 1668-1..2 (its `00-lead.md`, *Maintainer answers*).
- `sdd/changes/2026-11/ordering-move-warning-nullable-pairs.md` (finding 2): "the four output questions of this run" → "this change's four output questions, those of thoenissen/Reihitsu#970".
- `sdd/changes/2026-11/comma-behind-comment-unsupported.md` (findings 3 and 4):
  - Added the answered scope: every comma token of the input, whatever list it separates or ends, a trailing comma included, one rule rather than a list of the list kinds carrying a special case, so lists where nothing is deleted (enum member lists) are refused too. Source: that run's `00-lead.md` line 17 ("every comma token; definition per 04-skeptic §1") and 04-skeptic §1 *Lists*; FMT-UNSUP-009's third bullet states the same today.
  - "The skeptic measured with `scripts/format.sh` ..." → "The skeptic established the following with `scripts/format.sh`, run twice and stable, and by reading the code, ...", matching 04-skeptic's header ("from `scripts/format.sh` on scratch fixtures (run twice, stable) and from reading the code regions named").
  - Skeptic internal choice 4 (keep "which FMT-UNSUP-009 states"): kept, as recommended.

## Search for pointers into deleted work folders

`rg -n -i "lead note|handover [0-9]|\b[0-9]{2}-(lead|spec-author|skeptic|test-implementer|implementer|cleaner|spec-checker|auditor|validator|issue-manager)\b|sdd/work/" sdd/changes sdd/specs documentation`, plus searches for `handover`, `§`, `transcript`, `Confirmed examples`, `lead's`, `work folder`. What remains:

- `sdd/changes/2026-10/introduce-sdd.md` lines 16, 151, 190, 208, 220, 232: describe the working folder.
- `00-lead.md` in `squad-large-agent-by-context-growth.md:39`, `squad-intake-and-failure-class-matrices.md:13,36`, `pr-describes-the-change.md:13`, `squad-resume-or-fresh-and-lead-compaction.md:14,36`: name the lead's file as a process convention, not one run's file.
- Generic mentions of "handovers" in the squad change docs: describe the process.
- "the lead's reading of Q1" (`constraint-clause-wrap.md:1010`) and "the spec author's draft" / "the skeptic's check of it" (this run's text): attribution with the content stated inline; no file named.

No change doc or spec points at a file of a deleted work folder.

## Examples for the tests

None: no requirement changes.

## Examples checked

None: no C# example added. The inline fragments in region-column-nested-rows are the inputs of the batch-3 question as 05-spec-author §1 wrote them.

## Output questions

_None._

## Internal choices

- Recorded batch 3's rejected option B under *Alternatives considered*, where the doc lists every other rejected batch answer. Alternative: record only answer A in *Decisions* — rejected, since the doc names a rejected option for each other answered question.
- Removed the two "lead note" pointers in *Why* rather than restating their facts: the facts are already in the surrounding text. Alternative: leave them as descriptive — rejected, they name a file of a deleted work folder, which decision 4's goal excludes.
- Named the issue instead of a question count of the run in the two ordering docs, so each doc's count is true of the change it records.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
