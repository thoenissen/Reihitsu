# Lead — rh7501-comment-before-brace

- Issue: thoenissen/Reihitsu#2470 (`agent-filed`, `bug`, `analyzer`)
- Branch: `claude/magical-wright-pt32t4`
- Lane: `behavior-change`. The issue names an open output question (withhold the fix, or offer it with the brace's indentation) and RH7501-004 does not state the case, so a change doc is expected. All roles run.
- Clarifications: none from the maintainer. The issue's one comment is agent text (triage): it asks to check what #2290 left to do here.

## Intake check

`scripts/apply-fix.sh RH7501` on `main` at 0aabc44, after #2290 merged; LF and CRLF agree in every fixture. The goal does not hold yet.

| Text between the `break;` line and the block's `}` | Result |
|---|---|
| `/* a`, line break, ` */ }` (input 1) | invalid-result |
| `/* a */ }` (input 2) | fixed, comment written twice |
| `/* a */ /* b */ }` | fixed, both comments written twice |
| `/* a`, line break, `*/ /* b */ }` | invalid-result |
| `/** a */ }` | fixed; see the output of the script for what it writes |
| `/* a */` on its own line above `}` | fixed, comment kept once |
| `} // a` | fixed, comment kept once |

The gate of #2290 therefore does not withhold the RH7501 fix for these inputs.

## Maintainer answers

| # | Question | Answer |
|---|---|---|
| 1 | Output question 1 of `01-spec-author.md`: a comment in front of the block's closing brace on the brace's line | A: the fix is withheld for both inputs; the diagnostic stays. The question stated that it covers every such comment (one or several, `/* */` or `/** */`), and that the fix stays offered for a comment on its own line above the brace and for one behind the brace. |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec | Accept the change doc `rh7501-comment-before-brace.md`? | Yes, with the skeptic's three wording corrections in the same pass | Skeptic: proceed; both visible changes are answer 1 | Answer 1 decides them | the amendment commit |
| 2 | Spec | Restate where a token starts its line, or refer to SHARED-BLANK-008 (skeptic finding 1)? | Refer to it | One rule, one statement | Spec wording only | the amendment commit |

## Follow-up candidates

None yet.

## State

Audited SHA: 49a807e7a2e1a2d9e8c45098b6f6906196f6bbef (pass, no findings).

Next: validator, then publish (section 8). No follow-up candidates, no open questions.
