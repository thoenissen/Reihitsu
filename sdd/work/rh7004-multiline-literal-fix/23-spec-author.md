Role: spec author
Commit: 38cb372
Verdict: spec written

Repair round 3, decision 23 (option a) on audit finding 3 of `22-auditor.md`. The prompt carried the intended fix (decision 23, option a); I worked from `00-lead.md` decision 23 and `22-auditor.md` finding 3, which state the same, and from the spec. The condition itself is unchanged.

## Changed requirements

- RH3004-008 — When a string or a comment that spans lines withholds the fix — clarified: the normative text (third condition) is unchanged and already withholds the shift-0 shape ("its block spans lines"). The `Why:` no longer says the block's lines would fail to follow the braces in every case: it now states that where the braces already stand in the lambda's column no line moves and a fix would be correct, and that the fix is withheld there too, as part of the same class, rather than given an exception that the check would have to measure. A negative example for that shape (`$"` hole, braces under `delegate`, column 23) follows the `$"""` example.
- Change doc `sdd/changes/2026-12/moved-strings-and-comments.md` (stays Accepted): the *Visible output changes* entry now says that `main` offered a fix that changed nothing only where the block's lines had to move, and adds the shift-0 case with its before (`main` fixed it: only `delegate ()` becomes `() =>`) and after (no code fix is offered, in every `$` form). The decision *Moved code inside an interpolation withholds both fixes* gains a paragraph for decision 23, listing as rejected the narrowing of the refusal to a nonzero shift.
- No rule page change. This is a withheld fix in a corner case (role file, Job 4).

## Examples for the tests

- RH3004-008: the new shift-0 example. The test implementer writes the `VerifyNoCodeFixIsOffered` test of decision 23 from it, and may use the `$@"` and `$"""` forms (auditor's members) as siblings.

## Examples checked

- RH3004-008, shift-0 example (`$"` hole, braces in column 23): `scripts/apply-fix.sh RH3004` at HEAD shows `no-fix-offered`, LF and CRLF. `scripts/compile-fixture.sh` shows it compiles. On `962b685` (base, temporary worktree, removed afterwards), the same fixture is `fixed`, LF and CRLF, with `delegate ()` → `() =>` and every other line unchanged. This is the change doc's "before" output, which matches.

## Output questions

_None._ Decision 23 withdraws a fix for a rare class, so no visible output is in question. The change doc names the change.

## Internal choices

- I left the condition's normative text alone. "its block spans lines, from its opening brace to its closing brace" already decides shift 0, and the example pins it. The alternative was to add "also where no line of the block moves" to the condition, which would restate what the example shows.
- I did not edit `00-lead.md`. Decision 23 says to correct the wording of decisions 17 and 21, and decision 21 already carries that correction. The file is the lead's.

## Follow-up candidates

_None._
