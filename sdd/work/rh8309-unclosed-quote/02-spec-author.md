Role: spec author
Commit: d15a4085469d23506108b0a2102af16b2472cdaf
Verdict: spec written

A clarification in `sdd/specs/analyzer/RH8309.md`; no change doc. The prompt carried no intended fix or suspected cause.

## Changed requirements

- RH8309-010 — The fix is withheld when it would move an attribute value that runs to the end of the comment — added
- RH8309-004 — The fix sorts the elements into the prescribed order — clarified: a pointer to RH8309-010 in its coverage paragraph, nothing else

`Uses` gains SHARED-FIX-003, and the ledger gains RH8309-010. The rule page and `sdd/specs/README.md` stay as they are: a withheld fix is not described on a rule page, and no code owner changes.

## Examples for the tests

RH8309-010, all four examples. The first two are withheld (five comments), the last two are offered and show the result (six comments).

New against 01-skeptic.md: a `cref` value with a prefix (`<exception cref="T:System.Exception the text`) runs to the end of the comment and fails like a text attribute, although a `cref` value without a prefix works. It needs a test of its own, as each comment of the withheld examples does: `apply-fix.sh` stops at the first bad result of a file.

RH8309-010 also covers inputs 1 to 10, 12, and 13 of 01-skeptic.md (withheld) and 14 to 21 (offered). Input 11 is a first comment with a moved open quote, so RH8309-010 covers it as well.

## Examples checked

Fixtures outside the repository, LF and CRLF, on the code that exists: `scripts/compile-fixture.sh`, `scripts/apply-fix.sh RH8309`, `scripts/apply-fix.sh --diagnostics-only RH8309`. Every input and every output shown compiles.

- RH8309-010, example 1 (`///`, withheld): reported on `<summary>`, `<summary>`, `<exception>` as stated. Not built yet: today the fix is offered for each of the three, run on its own or first in its file, with `invalid-result` (the declaration ends up behind `///`).
- RH8309-010, example 2 (`/** */`, withheld): reported on `<summary>` in both. Not built yet: today the fix is offered and writes `/** <summary x="1 the text  <returns>R</returns>*/` and the matching text on several lines.
- RH8309-010, example 3 (element keeps its position, offered): diagnostics and result match today's output.
- RH8309-010, example 4 (`name`, `cref`, no opening quote, closed value, offered): diagnostics and result match today's output.

The reported span of an unclosed value in a `///` comment includes the line break, up to the start of the next line, so the withheld examples name the reported element in prose instead of markup, as SHARED-DOC-029 does.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test is tagged RH8309-010 yet; the run's tests resolve it.

## Output questions

_None._

## Internal choices

- The requirement states the cause as "the parser reads the value to the end of the comment" instead of naming the kinds of attribute alone. Alternative: "a text attribute"; it is the same set, but it does not tell a reader that a prefixed `cref` belongs to it.
- RH8309-010 stands at the end of the file, in the order of the IDs, behind RH8309-009, whose blocks it uses. Alternative: directly behind RH8309-007.

## Follow-up candidates

_None._
