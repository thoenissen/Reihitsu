# Lead notes — rh1002-builder-conversions

Branch: claude/fervent-rubin-hexc67. Draft PR: thoenissen/Reihitsu#2088.

## Issues
- thoenissen/Reihitsu#2030 — `agent-filed`. RH1002: `ToImmutableHashSet()` / `ToImmutableDictionary()` called on an immutable builder that keeps its own comparer are not reported.

## Lane
behavior-change (requested changed behavior of an existing rule; the issue says it touches RH1002-001 and needs a change doc). Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer answers
- Output question 1 (RH1002 builder conversions, options A/B/C; skeptic handover 02): maintainer answered "as recommended", i.e. option A: no conversion of a builder into its own collection is reported however the builder was made (`ToImmutableHashSet()` / `ToImmutableDictionary()` with only the builder; extension and static calls); neighbours stay as listed in the question. Supersedes the note below.
- (Earlier) None. The issue comment naming option A carries the agent footer, so under `sdd/policy.md` (*Issue intake*) it is agent text, a proposal, not a maintainer answer. The visible output changes in the change doc (including the builder created without a custom comparer, and a builder received as a parameter) are an output question for the batch before the test implementer.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | RH1002-001 pointer and RH1002-007 title read wider than the rule | Name the two builder overloads in both places | Matches the normative text | Wording only | after answer |
| 2 | Skeptic | Change doc says the maintainer chose A | Rewrite Decisions/Alternatives from the real answer; stays Draft until then | The comment is agent text | Rewritten from the answer | after answer |
| 3 | Skeptic | Add the no-hashing fact to RH1002-007 `Why:` | Yes | Verified by probe | Spec wording | after answer |

## Follow-up candidates
- RH1002 rule page carries exception paragraphs against `create-rule-doc` (02-skeptic).

- RH1002 test class is ~2456 of 3000 lines; the next RH1002 change must split it (03-test-implementer).

## State
Implementer done (639ae43). Next: cleaner, spec checker, auditor, validator.
