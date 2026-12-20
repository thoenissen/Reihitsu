Role: spec author
Commit: 25a12806
Verdict: spec written

My prompt named the issues (#2177, #2065), the slug, the finding to fix (auditor finding #3 in `24-auditor.md`), and the handover path. It carried the auditor's suggested rewording, which is the finding's own suggested change; it carried no suspected cause or hoped-for verdict beyond that.

## Changed requirements
- FMT-BLANK-022 — Two fields of one group are not separated by a blank line — clarified. In the split-declaration paragraph, the sentence that restated the removal rule without its "the gap holds no preprocessor directive and no disabled text" condition now defers to the general paragraph below: the comment in front of a split declaration is no reason to keep the author's blank lines behind its last field; for a next declaration of the same group, the next paragraph decides that gap as any gap behind a field without a comment in front of it (so a gap holding `#if DEBUG` / field / `#endif` keeps the author's blank line), and for another group or another member FMT-BLANK-021 keeps one. Text only: no example, normative condition, ID reference, or `Uses` row changed.

## Examples for the tests
_None new._ No example changed; the existing FMT-BLANK-022 tests stand.

## Examples checked
_None run._ No example changed. The case the old wording got wrong is the auditor's probe `/tmp/aud24/a.cs` (blank line kept, stable), which the reworded text now agrees with.

## Output questions
_None._

## Internal choices
- Deferred to the general paragraph instead of adding the missing directive condition to the sentence, so the removal condition is stated once (the auditor's first suggestion; FC-015). Alternative: restate the sentence with the third condition added.
- Left the change doc `sdd/changes/2026-12/blank-lines-members-types.md` unchanged, as the auditor said its sentences sit next to the directive example.

## Follow-up candidates
_None._
