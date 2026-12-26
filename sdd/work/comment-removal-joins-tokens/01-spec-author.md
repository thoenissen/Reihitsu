Role: spec author
Commit: 0b623a1
Verdict: spec written

## Changed requirements

- RH5104-012 — The fix is withheld when the code around the comment would read differently once it touches — added (clarification: SHARED-FIX-003 already demands it).
- RH5104-004 — The fix moves the comment above its line — clarified: the list of withholding requirements names RH5104-012, and the `Why:` no longer says that the kept side alone always keeps the code apart.

`RH5104-012` is in `sdd/specs/requirement-ids.txt`. The rule page is unchanged: a withheld fix does not change it. No change doc (decision 1 in `00-lead.md`).

## Examples for the tests

RH5104-012: three examples — withheld (8 comments), still fixable (5 comments, single fix and Fix All), two adjacent comments (Fix All moves the first one only). Each under LF and CRLF.

## Examples checked

Every example block, input and output, was written to its own file. `scripts/compile-fixture.sh`: all 5 compile. `scripts/apply-fix.sh --diagnostics-only RH5104`: the reported spans are the examples'.

- RH5104-012, still fixable: `scripts/apply-fix.sh RH5104` gives the example's output today, LF and CRLF.
- RH5104-012, withheld: not built yet. Today each case gets a fix, checked one file per case. `invalid-result`: `return/* c */ a`, `return/** c */ a`, `int/* c */ x`, `goto/* c */ y`, `a -/* c */ -b`, `s!/* c */ == t` (result `s!== t`). `fixed` with a changed meaning: `a +/* c */ ++b` (`a +++b`), `a -/* c */--b` (`a ---b`). The spec's block has `return/** c */a` without the space; only the form with it was run through the fix.
- RH5104-012, two comments: not built yet. Today the second pass gives `returna;` (`invalid-result`); the first pass moves `/* one */` only.

Further inputs whose fix stays offered today and gives compiling code that reads the same: `List<List<int>/* c */ > z`, `1/* c */ .ToString()`, `p ?/* c */ [1] : l`, `p ?/* c */ .5 : 1`.

A fixture with a tab next to the comment gets no fix, because of SHARED-FIX-015, not because of this requirement.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which names only RH5104-012; it stays until the first test tagged with the ID exists.

## Output questions

_None._

## Internal choices

- A requirement of its own, RH5104-012, as RH5104-011 is, instead of an exception inside RH5104-004: it is a separate decision with its own `Why:`.
- The cause is the parser's result once the tokens touch, not a list of token kinds.
- The removal of the reported comment alone decides. The alternative is the condition of RH3201-006, which judges the removal of every comment between the two tokens; here it would also withhold the fix for the first of two adjacent comments, which is safe, because RH5104-007 already withholds the second one until the first has left.
- The fix is withheld, as the issue asks. The alternative is to keep one space behind the comment when none stands in front (`return a;`), which would contradict RH5104-004 as written and needs a change doc. Withholding for a rare input class is no output question (`squad/maintainer.md`).

## Follow-up candidates

_None._
