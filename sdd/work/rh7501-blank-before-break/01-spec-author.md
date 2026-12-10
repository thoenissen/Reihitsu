Role: spec author
Commit: 73df2a4
Verdict: change doc written

This is round 2, written on the maintainer's answers recorded in `00-lead.md` (batch 1: Q1 = A, Q2 = A). Round 1 asked the shape questions (ed37fd9). Its content is replaced here.

The issue (thoenissen/Reihitsu#1437, `agent-filed`) said the maintainer had already decided this on thoenissen/Reihitsu#1305 / thoenissen/Reihitsu#912. That text is agent text, so I relied on the answers in `00-lead.md`, not on the issue.

Files:
- `sdd/changes/2026-12/rh7501-blank-before-break.md` (new, `Status: Draft`)
- `sdd/specs/analyzer/RH7501.md` (RH7501-004, `Uses`, one non-goal)
- `documentation/rules/RH7501.md` (Violation example, *How to fix it* sentence)

## Changed requirements

RH7501-004 — The fix moves the `break` behind the block — changed:
- Removed the condition "no blank line lies between the `break` and the token in front of it" and the sentence that left that case undecided.
- The lines in the `break`'s leading trivia (between the line of the token in front of it and the `break` keyword's line) are now decided by one rule:
  - When none of them is blank, the comments move with the `break` (as before).
  - Otherwise they are split at the last blank line. Comment lines behind it move. The run of blank lines that ends at it is removed. Everything in front of that run stays in the block, in front of `}`, as written.
- The removed blank lines are named as code the diagnostic is about, which places the requirement within SHARED-FIX-006. `Uses` gains SHARED-FIX-006.
- "When the second or the third condition does not hold" became "the first or the second", because the list lost its first item.

Non-goal "Blank lines in front of the terminal `break` — SHARED-BLANK-004" became "Reporting blank lines …", with a pointer that the fix removes them as RH7501-004 states.

No requirement ID was added. `sdd/specs/requirement-ids.txt` is unchanged.

## Examples for the tests

RH7501-004. Three new example pairs were added in front of the "shares its line" example:
- one blank line (`case 1`) and two blank lines (`case 2`) in front of the `break`;
- a blank line behind `{` of a block that holds only the `break`;
- comments: blank line then comment (`case 1`, the comment moves); comment then blank line (`case 2`, the comment stays in the block); blank, `// first`, blank, `// second`, `break; // done` (`case 3`, `// first` stays with the blank line above it, `// second` and `// done` move).

Both sides of the qualifier "no blank line separates the comment from the `break`" are `case 1` against `case 2` of the comments example. The existing examples of RH7501-004, which have no blank line, keep their results.

Rule page: `RuleDocumentationExampleTests` (`EveryNonOptedOutDocumentPassesVerification`) now fails for RH7501 with `CodeFixOutputDiffers`. The Violation gained the blank line that RH5010 asks for, and today's fix keeps that blank line, so its output no longer matches the unchanged Correction. That test turns green once the fix follows RH7501-004.

## Examples checked

- New RH7501-004 examples, inputs and expected outputs as fixtures in `/tmp/rh7501/ex/{in,out}`:
  - `scripts/compile-fixture.sh /tmp/rh7501/ex`: 6 of 6 compile.
  - `scripts/apply-fix.sh RH7501 /tmp/rh7501/ex/in`: every input is reported and fixed (no parse error). The result is today's output, which keeps the blank lines and moves every comment, as shown under *Before* in the change doc. The examples state the new behavior, which is not built yet.
  - `scripts/apply-fix.sh --diagnostics-only RH7501 /tmp/rh7501/ex/out`: 0 diagnostics.
- `scripts/format.sh` run twice on a copy of the outputs:
  - `blank.cs` and `only.cs` are unchanged.
  - `comments.cs`: the formatter inserts a blank line between `}` and the moved comment (`case 1`, `case 3`) and between `A();` and `// about A` (`case 2`). The fix does not use the formatter. SHARED-FIX-006 and SHARED-FIX-007 (*Moved code*, *Blank lines*) keep the blank lines around moved code as the fix leaves them, also where formatting would insert one. The existing RH7501-004 example (`}` / `// leave the section` / `break; // done`) already has this property.
- The "Before" blocks of the change doc are today's output from `scripts/apply-fix.sh RH7501` on `main`. I checked them in round 1 on the same shapes, and `case 3` without the trailing `// done`.
- `scripts/test.sh --project architecture`: 282 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 6 passed, 1 failed. The failure is RH7501 `CodeFixOutputDiffers`, expected until the fix is built (see above).

## Output questions

_None._ The maintainer answered both shape questions (`00-lead.md`, batch 1), and the spec follows them as shown.

## Internal choices

- **RH5020 on the fix's result (the lead's call whether this needs the maintainer).** With a blank line, then a comment, then `break` (comments example `case 1`, `case 3`), the fix's result puts the comment directly below `}`. RH5020 ("Comments should be preceded by a blank line") then reports that comment, though the input was clean for RH5020. `scripts/apply-fix.sh --diagnostics-only RH5020` on the outputs shows this, at lines 11 and 27. `case 2`'s `// about A` was already reported in the input. This is exactly the output the maintainer was shown for Q2 `case 1`, under every option. A diagnostic of another rule left behind is outside the specs, and no fix undoes another's (SHARED-FIX-004 holds), so I wrote the spec on the answer as given. The alternative, keeping the blank line in front of a moving comment, would be a different visible output than the one chosen.
- **Placement of the exception.** It is stated in RH7501-004 as blank lines the diagnostic is about (within SHARED-FIX-006), not as a change of SHARED-FIX-006. The alternative was a shared carve-out, but no other rule needs it.
- **Rule page.** I updated it, because how the fix corrects the normal case changed: code that satisfies RH5010 has the blank line. The page's Violation now shows that blank line, and the fix sentence says "directly below it, with no blank line in between". The alternative was to leave the page, but then its Violation keeps violating RH5010.

## Follow-up candidates

_None._
