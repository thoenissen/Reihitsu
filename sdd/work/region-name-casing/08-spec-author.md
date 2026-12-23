Role: spec author
Commit: 15870da
Verdict: spec written

Repair of findings 1 and 2 of 07-spec-checker.md. The prompt carried no intended fix. One example has no test for one of its two regions (see *Examples for the tests*).

- Finding 1: maintainer answer 6 is recorded in the change doc (new decision *An excluded base list does not count*, a new rejected alternative, and the *Unchanged* line) and in SHARED-REGGROUP-008 (new paragraph, `Why:`, new example with `D` and `E`).
- Finding 2: the claim that the base types and interfaces are known in every build is gone from the `Why:` of SHARED-REGGROUP-008, and "needs no knowledge of the other build" from the change doc. Both now speak of the base types and interfaces the type has in the analyzed build. The second *What* bullet about an excluded branch and visible change 5 are worded the same way.

## Changed requirements

- SHARED-REGGROUP-008 — A region name in a branch the build excludes — changed: a base list the build excludes adds no base type or interface, whether `#if` excludes only the list or the whole declaration. No requirement ID was added; the output is the one already built.

## Examples for the tests

SHARED-REGGROUP-008, the new `D` and `E` example:

- `D` (whole type excluded, no type around it): covered by `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt` in `RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests`, tagged SHARED-REGGROUP-008. It uses `#if false` instead of `#if FEATURE`. Its expectation agrees with answer 6 and needs no change.
- `E` (only the base list and the region excluded): **a test is missing**. A search of the RH7302, RH7306, and RH7307 test files for a base list directly behind `#if` or `#else` found none, and `ExcludedRegionWithAnotherNameOrInAnotherTypeIsReported` covers only types that have no such base list at all. The worklist in 00-lead.md says "no test changes", so the lead decides whether the test implementer adds it.
- RH7306 and RH7307 have no test for either shape; the requirement is shared, and its example is RH7302.

## Examples checked

- SHARED-REGGROUP-008, `D` and `E`, one file: `scripts/compile-fixture.sh` compiles it, and `scripts/apply-fix.sh --diagnostics-only RH7302` reports exactly the two marked spans, LF and CRLF. RH7401 reports nothing.
- The change doc's block is the same code without the markup.
- Same file with `Implementation` (RH7306) and with `Member` (RH7307) in place of `myBase`: both `#region` directives reported, LF and CRLF.
- The accepted cost, same file with `FEATURE` defined: it compiles, and RH7302 and RH7401 report nothing for `#region myBase`; with `#region MyBase`, RH7401 reports both overrides.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed. One sentence of the `Why:` was moved within its paragraph after that run.

"Before this change" for this example was not run on `main`; it follows from RH7302-001, which had no exception there.

## Output questions

_None._

## Internal choices

- The rule went into SHARED-REGGROUP-008 as a qualifier; the alternative, a requirement of its own, would split one decision about which base types count.
- For the lead to record as following answers 3 and 6: a region in a nested type that is excluded as a whole is judged by the compiled type around it, so it is left out when that type has the base type of that name, even if the nested type has none. This is built and pinned by the `Nested` half of `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt`. The change doc does not show it as an example. The reason of answer 6, excluded text is not parsed, gives this one output.

## Follow-up candidates

_None._
