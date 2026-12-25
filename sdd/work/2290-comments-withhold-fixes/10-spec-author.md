Role: spec author
Commit: f68094e
Verdict: spec written

Decisions 11 and 13 of `00-lead.md` are written down. The code already behaves this way, and no C# file is touched. `05-spec-author.md` and `07-spec-author.md` stay valid; this handover adds to them. The prompt carried no intended fix beyond the lead's recorded decisions.

## Changed requirements

- **RH5114-003 — The fix moves the directive onto its own line** — clarified (decision 11): the clause about a comment behind the previous directive and its reason are gone. The clause about the whitespace in front of the moved directive goes with them: without a comment, that is the whitespace the first clause already replaces. The example is unchanged.
- **SHARED-FIX-017** — clarified (decision 13): one exception to "never another line with the same text". A fix that leaves the comment's line unchanged MAY be withheld when it changes another line with the same text, so that the result holds that text less often than the document. The other direction stays forbidden. New reason and new example (RH4109).
- **Change doc**, decision *A line that is only moved or indented is not changed*: one sentence on the same rare case.

The RH5114 rule page, SHARED-USING-010, FMT-USING, and the change doc do not repeat the RH5114 sentence, so nothing changes there.

## Examples for the tests

- None required. The new example of SHARED-FIX-017 is a permission (MAY), so a test would pin more than the spec demands. The counterpart with `// own`, where the fix must be offered, can be tested.

## Examples checked

Built from f68094e in a worktree outside the repository, now removed; LF and CRLF alike.

- **SHARED-FIX-017, new example**: `apply-fix.sh --diagnostics-only RH4109` reports the marked span and nothing else; `RH5104` reports only the comment in `N`; `apply-fix.sh RH4109` gives `no-fix-offered`; `compile-fixture.sh` compiles.
- **The same with `// own` in `N`**: the fix is offered and leaves `N` unchanged; compiles.
- **The same without `O`, and with `B` in front of the field**: the fix is offered, because the line in `N` then stands outside the first and the last changed line. The MAY covers both outcomes.
- **RH5114-003**: `apply-fix.sh RH5114` on the example's input gives the example's output. With `/* c */` or `/* e */` on the line, no fix is offered.
- **`scripts/test.sh --project architecture`**, with the changed specs: 368 of 368 pass.

## Output questions

_None._

## Internal choices

- **MAY, not MUST**, for the exception: whether the case occurs depends on where the other changes stand, which is a detail of the comparison. Alternative: a MUST that describes the range between the first and the last changed line.
- **The change doc gets one sentence**, although the worklist names only SHARED-FIX-017: it says that a line which only moves is never a reason to withhold, which would otherwise be too absolute. Alternative: leave it to the spec.

## Follow-up candidates

_None._
