Role: spec checker
Commit: 1aa90b8
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None | – |

## Checked
1. ok — no intended behavior changes (process docs only); no change doc needed.
2. ok — no spec under `sdd/specs/` is in the diff. The `Example:` rule is stated alike in `sdd/README.md`, `squad/roles/spec-author.md` (anchors `#spec-format` and `#surfaces-that-are-not-code` exist), and `sdd/templates/spec.md`. No other "before/after C#" statement is left in the sdd or squad docs.
3. ok — no requirement IDs touched.
4. ok — no spec header touched.
5. ok — no rule page affected.
6. ok — no open output questions; the lead's decision 3 (non-C# inputs and tab `text` blocks under the code sub-bullet) is a spec-writing rule that matches the fences existing specs use.
7. ok — the diff does not touch `sdd/specs/`; the check does not apply (the implementer's architecture run: 331 passed, 0 failed).
8. ok — no tests added.
9. ok — `sdd/work/` holds only `spec-example-surfaces`.
