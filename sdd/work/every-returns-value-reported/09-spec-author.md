Role: spec author
Commit: 4b050bd
Verdict: change doc written

Repair round 1: finding 1 of `08-spec-checker.md`. Everything `01-spec-author.md` and `03-spec-author.md` state still holds unless named here. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ Only `sdd/changes/2026-12/every-returns-value-reported.md` changed:

- New change 6, *RH8107 — Fix All on several `<returns>` elements*: input, before, and after, for elements on lines of their own, on a shared line, and nested next to a top-level one.
- `What`: Fix All has its own bullet for both rules.
- Change 1 points to change 6; change 4 states its Fix All result, which was not listed for either rule.
- The decision for answer 1A names change 6.

## Examples for the tests

None new is required: `VerifySpecificationExampleFixAllRemovesElementsSharingALineOrNested` covers RH8107 Fix All through the SHARED-DOC-018 example. No test uses the three members of change 6 as written.

## Examples checked

The Fix All provider of each rule was run once per document by a throwaway program outside the repository, on `origin/main` (487bdf7) and on 4b050bd, each with LF and CRLF; both line endings gave the same text.

- Change 6: the before and after blocks are the outputs of the two runs. Input, before, and after, markup removed: `scripts/compile-fixture.sh` compiled 3 of 3.
- Change 4, Fix All: `main` changes nothing, this branch gives the text of the block, for both rules.
- Change 5: the real Fix All gives its before and after blocks, which `03-spec-author.md` had checked only through a single fix (before) and not run (after).
- Change 2, Fix All: before and after are equal.
- Change 3, an element inside one of the same kind: Fix All gives the same text before and after, for both rules, so nothing is listed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ Change 6 is decided by answer 1A, and by answer 3A for its nested element, with the unchanged SHARED-FIX-002; the Fix All result of change 4 by answer 3A and the same requirement.

## Internal choices

- The new change stands last, so the numbers the earlier handovers and `00-lead.md` use stay valid. Alternative: directly behind change 1.

## Follow-up candidates

_None._
