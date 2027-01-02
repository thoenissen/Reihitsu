Role: spec author
Commit: a43b552
Verdict: spec written

## Changed requirements

- RH3103-005 — A comment the fix cannot place withholds the fix — clarified. What the fix must not find a comment or directive in is the name it replaces (reported name plus qualifier or alias); what stands in front of that name's first token is not in it, does not withhold the fix, and stays as written. The `///` or `/** */` comment that documents nothing still withholds it. `Why:` has one sentence for this, and two examples are new.

No change doc: RH3103-004 and SHARED-FIX-006 already demand the offered fix and its output. No new requirement ID, `Uses` row, or code owner.

Rule page `documentation/rules/RH3103.md`: checked, not changed. It says nothing about comments or directives, and its link to `general-notes.md` speaks only of those inside the code a rule changes.

## Examples for the tests

RH3103-005: the two examples at its end (lines in front of the name: fix offered; comment between alias and generic name, and `///` above a parameter: no fix). RH3103-004 is the requirement the defect violates. Further rows: the tables in 01-skeptic.md.

## Examples checked

Commands: `scripts/apply-fix.sh RH3103`, the same with `--diagnostics-only`, and `scripts/compile-fixture.sh`, on a fixture directory outside the repository; the first two run LF and CRLF.

- RH3103-005, lines in front of the name: input and shown output compile; the four reported spans match the example. Today `no-fix-offered` for all four, which is the defect, so the output is not confirmed by a run.
- RH3103-005, other side: compiles; the two reported spans match; `no-fix-offered`, as the example says.
- `S::Nullable<int>` on a parameter below a `/// b` line (no example in the spec): reported, `no-fix-offered` today, as the clarified text says.

`scripts/test.sh --project architecture`: 375 passed, run before a last wording edit of three sentences that touched no ID.

## Output questions

_None._

## Internal choices

- "Replaced name" instead of "reported name" in all three places of the normative paragraph, not only the first. For an alias the reported span is the generic name alone (RH3103-003), so the old words did not reach a comment behind `S::` or a comment that documents nothing in front of `S::`. The code withholds the fix in both cases today, so no output changes. Alternative: change the first place only, which leaves the second case unstated.
- Clarified RH3103-005 instead of adding a requirement. Alternative: a new ID for the boundary; it would be the same decision with the same reason.

## Follow-up candidates

_None._
