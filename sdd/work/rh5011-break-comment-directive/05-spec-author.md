Role: spec author
Commit: 5e79b65
Verdict: spec written

Carries out rows 2 and 3 of *Decisions taken* in `00-lead.md`. The change doc `sdd/changes/2027-01/rh5011-directive-below-trailing-comment.md` is `Status: Accepted`, lists RH5011-001 as wording only, and has a `Decisions` entry for it. Statements about behavior come from runs on the commit above; no production code has changed on the branch.

## Changed requirements

- RH5011-001 — A `break` followed by a statement, a switch section, or a declaration needs a blank line — clarified, title included: the declaration behind the top-level statements of the file, a namespace or a type, is the third kind of following code. New example with a class.
- RH5011-007 — A comment that spans the end of the `break` line moves the blank line below it — clarified: the next token is the first one of a statement, a switch label, or a declaration.

The other requirements, for the same phrase: RH5011-002 and RH5011-009 refer to RH5011-001 and follow it; RH5011-004 says "the next token" and already covers a declaration; RH5011-005 and RH5011-010 are about a moved statement and a moved label. RH5011-006 is under *Internal choices*. No requirement ID, `Uses` row, or code owner changes.

## Examples for the tests

In addition to `03-spec-author.md`: RH5011-001, the class behind top-level statements. Its fix writes the blank line in front of `class C` (RH5011-004).

## Examples checked

`scripts/apply-fix.sh RH5011` on LF and CRLF, each input starting with `while (true)⏎    break;`:

- RH5011-001, the new example: reported, fixed in one iteration. `scripts/compile-fixture.sh` shows only CS8805, because it compiles a library.
- In place of the class, a namespace, an enum, a delegate, a class with an attribute list, and a class with a documentation comment: reported and fixed the same way.
- RH5011-007 with `break; /* a⏎b */` and a class on the next line: reported, the blank line goes below `b */`. With the class behind `b */`: reported, no fix offered.
- The end of the file, or a blank line, behind the `break`: not reported.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed. One sentence of RH5011-001's `Why:` was split afterwards.

## Output questions

_None._

## Internal choices

- RH5011-006 stays as it is, because row 2 does not name it. A declaration that starts on the line of the `break` (`break; class C`) is reported, and the code offers no fix, with or without a comment between the two. No requirement states the withheld fix. Recommendation: leave it unspecified in this run, since nothing the run changes depends on it; alternative: a sentence in RH5011-006 that the fix is not offered when a declaration starts on that line.
- "Declaration" is stated as a namespace or a type, a delegate included: what can follow top-level statements in a file that compiles. Alternative: "a member of the compilation unit".

## Follow-up candidates

_None._
