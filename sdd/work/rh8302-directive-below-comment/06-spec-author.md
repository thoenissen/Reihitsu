Role: spec author
Commit: 4b41108
Verdict: spec written

Amendment for decision 5 of `00-lead.md`: RH8302-004 names the requirement of SHARED-WS that its fix follows. The behavior it states is unchanged.

## Changed requirements

- RH8302-004 — The fix removes the blank lines — clarified: "The code fix MUST delete the reported run of blank lines and MUST NOT change any other text, as SHARED-WS-001 specifies for the reported span." The second sentence, the `Why:`, and the examples are unchanged. SHARED-WS-001 is added to the `Uses` list of `sdd/specs/analyzer/RH8302.md`.

Only SHARED-WS-001 holds. SHARED-WS-002 does not: a comment or directive in the token gap does not withhold this fix, whose gap always holds the documentation comment. SHARED-WS-003 does not: the fix joins no tokens.

No other file changed: `shared/whitespace-removal-fixes.md` and `sdd/specs/README.md` keep no list of the rules that use SHARED-WS.

## Examples for the tests

Unchanged from `01-spec-author.md`.

## Examples checked

No example changed, so none was run again. `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- "for the reported span", where RH5022-004 says "for the span of that run": RH8302 reports the whole run itself (RH8302-003, `removesRun: false`), so it names no wider run in the sense of SHARED-WS-001.
- The introduction of the spec does not name SHARED-WS-001, although the one of RH5022 does; the amendment names RH8302-004 only.

## Follow-up candidates

_None._
