Role: spec author
Commit: 36634c0
Verdict: spec written

Amendment for decision 3 of `00-lead.md`: one sentence each in RH8302-004 and RH5022-004. Both now state only the refusal, so neither claims that every other reported line gets the fix, which SHARED-FIX-012 and SHARED-FIX-015 contradict.

## Changed requirements

- RH8302-004 — The fix removes the blank lines — clarified: "It is not offered for a run in which SHARED-BLANK-011 keeps a blank line; that run is still reported, and all of its lines stay."
- RH5022-004 — The fix deletes the run of blank lines — clarified: "It is not offered for a line that SHARED-BLANK-011 keeps; that line is still reported."

The `Uses` lists are unchanged: both sentences reference the same ID as before, SHARED-BLANK-011, which both specs list.

## Examples for the tests

Unchanged from `01-spec-author.md`.

## Examples checked

No example changed, so none was run again. `scripts/test.sh --project architecture` on the final text: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The sentences do not name SHARED-FIX-012 and SHARED-FIX-015, which apply to every code fix without being listed (`sdd/README.md`, *Analyzer specs*). Alternative: name both, which adds two `Uses` entries per spec.
- "It is offered for every reported ..." also stands, without an exception, in RH5023, RH5024, RH5025, RH5026, RH5027, RH5028, RH6004, and `shared/region-directive-blank-lines.md`. It has the same contradiction; left as it is, because the amendment names two specs only. Recommendation: no change in this run.

## Follow-up candidates

_None._
