Role: spec author
Commit: 06696bf8301775bb4d8d111bd0930544c11bd8e9
Verdict: text written

Repair after a passing audit: auditor finding #1 (`08-auditor.md`), the `Why:` of FMT-BREAK-058. My prompt named the finding and called the auditor's suggested change a suggestion; it carried no intended fix, suspected cause, or hoped-for verdict. The wording was derived against RH5419-003, RH5419-004, and the change doc.

## Changed requirements

- FMT-BREAK-058 — An indexer's parameter list is joined onto one line — clarified (`Why:` only; the normative text is unchanged).
  - (a) "RH5419's fix joins the list through this requirement alone" is replaced. The new text says what RH5419-003 states: the fix formats the indexer through the formatter alone and removes no line break of its own. As RH5419-004 states, the fix is offered only where the formatted indexer stands on one line. The text also says that a list the fix puts on one line is not only one FMT-BREAK-058 joins. A list a block comment keeps from being joined still ends on one line where every line break in it is one the formatter removes (FMT-BREAK-012, -013, -015, -019). The example is `int this[⏎int a, /* c */ int b] => a;`, the same input RH5419-004 names.
  - (b) The rarity sentence now sits right after the sentence about refusing the whole list for a comment inside it, and it names its own subject: "A list that a comment keeps from being joined is rare: RH5035 reports a comment inside a parameter list." It no longer refers back to lists that a spanning parameter keeps on several lines, which RH5035 does not report.

No requirement ID, `Uses` row, or code owner was added or removed. The change doc and rule pages are unchanged. RH5419-003/-004 already state the same thing.

## Examples for the tests

_None._ No requirement's meaning changed.

## Examples checked

- `int this[⏎int a, /* c */ int b] => a;` in a class (`/tmp/sa9/f`). `scripts/format.sh --force` gives `int this[int a, /* c */ int b] => a;`, which matches the claim in the `Why:`.
- `scripts/verify-text-only.sh --base 06696bf8301775bb4d8d111bd0930544c11bd8e9 --head worktree`: `TEXT-ONLY PROOF: PASS — base=06696bf8 head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`. The three files are `line-breaks.md` and the lead's and auditor's working docs, which were committed after the audited SHA.

## Output questions

_None._

## Internal choices

- I moved the RH5035 sentence next to the comment refusal instead of stating rarity for both causes. A spanning parameter is not rare, so no source backs a rarity claim for it.

## Follow-up candidates

_None._
