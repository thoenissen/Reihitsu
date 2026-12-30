Role: spec author
Commit: this commit, on top of 849be67
Verdict: done

Scope: finding 1 of 13-auditor.md only.

- `sdd/specs/shared/attribute-targets.md`, SHARED-ATTR-032: the list of lines on which a comment withholds the fix now also names the line of the member's last token, where the fix separates the member from a member behind it (SHARED-ATTR-026). This matches SHARED-FIX-017 and the behavior the auditor ran.
- `sdd/changes/2026-12/attribute-list-in-front.md`: unchanged. It points to SHARED-FIX-017 and does not restate the list.
- No requirement added or removed, no behavior changed, no C# file touched. No test or build was run.

Output questions: _None._
Internal choices: _None._
Follow-up candidates: _None._
