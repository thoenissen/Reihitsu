Role: spec author
Commit: 77e05dd
Verdict: text written

Text cleanup after the passing repair audit; worklist: finding #2 of `15-auditor.md`. My prompt carried no intended fix or hoped-for verdict beyond routing that finding.

## Changed requirements

Clarified (heading and `Why:` only; normative sentence, IDs, and `Uses` rows unchanged), in the 14 split-mode rule specs: RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006.

- Heading now ends "..., for a line break it would copy, and for a syntax error inside the list".
- `Why:` gains: "A syntax error inside the list breaks what the split assumes of it: a missing `]` would leave the last list without one, a missing attribute name would leave an empty list, and a skipped token would be dropped." (a summary of SHARED-ATTR-025's `Why:`, which stays the authority).

The heading text is quoted nowhere else: `rg` over `*.md` and `*.cs` finds it only in these specs and in a code comment in `TargetAttributeListShapeCodeFixProviderBase` that paraphrases the causes and already names the syntax error, so it is untouched. No rule page changed.

## Examples for the tests

_None._ No example changed.

## Examples checked

No example changed. `scripts/lane-check.sh docs --base ae4235a --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs` (all paths Text; no `.cs` file changed, so no text-only proof needed). `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The `Why:` sentence names the three consequences instead of only "(SHARED-ATTR-025)", matching how the other causes are explained in the same paragraph. Alternative: the auditor's shorter sentence with the ID reference.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
