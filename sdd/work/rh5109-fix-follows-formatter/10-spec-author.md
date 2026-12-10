Role: spec author
Commit: 4c7c473 (statements derived from it; this repair is committed on top)
Verdict: change doc written

Repair round 1, auditor finding #1. The prompt carried no suspected cause or hoped-for verdict; it named the repair the maintainer's answer 2A decides, and the text below is that answer's sentence, copied verbatim from `00-lead.md`, *Maintainer answers*.

## Changed requirements

No requirement changes. `requirement-ids.txt`, `sdd/specs/README.md`, and every spec file are unchanged.

- Rule page `documentation/rules/RH5109.md`, *How to fix it*: the third sentence is now the maintainer's text, "When the only line breaks inside the parameters are ones that formatting removes, for example between a parameter's type and its name, the code fix removes them and keeps the list on one line instead." The first two sentences and the examples are unchanged.
- Change doc `sdd/changes/2026-12/rh5109-fix-follows-formatter.md`:
  - *What*, rule-page bullet: the one-line condition now reads "when the only line breaks inside the parameters are ones that formatting removes, such as one between a parameter's type and its name".
  - *Visible output changes* 11, "After": the maintainer's sentence, verbatim. "Before" is unchanged (the text on `main`).
  - *Decisions*: new subsection "The rule page states the condition of the one-line result (maintainer, output question 2, A)", recording why the first text was wrong (the auditor's measured cases `int b = 1 +⏎2` and `-⏎1` in two parameters), the answer, and the rejected alternative (leave the page as on `main`). Status stays Accepted.
- `rg "wrap only inside a single"` over `documentation`, `sdd/specs`, `sdd/changes` finds only the quotation of the old text inside the new decision.

## Examples for the tests

None new. The page's example is unchanged.

## Examples checked

No example added or changed. The cases cited in the new decision are the auditor's measured ones (`09-auditor.md`, finding #1, `apply-fix.sh RH5109`, LF and CRLF); they agree with RH5109-003 and with the new sentence.

## Output questions

_None._ The page text is the maintainer's answer 2A.

## Internal choices

- The *What* bullet paraphrases the answer ("such as one between ...") instead of quoting it, since visible change 11 quotes it verbatim; alternative: quote the full sentence twice.

## Follow-up candidates

_None_ new. The auditor's hint stands for the existing RH5102 rule-page follow-up: it must not copy the old RH5109 sentence; the answered sentence, with "arguments" for "parameters", states the RH5102 condition the same way.
