Role: spec author
Commit: 540b193f1466165675379213fa2ba6b9d7f6cd0c
Verdict: change doc written

Change doc: `sdd/changes/2027-01/rh5011-directive-below-trailing-comment.md`, `Status: Draft`. Its `Decisions` records question 1 as option A, decided through the accepted standing offer as the recommendation, not as an answer that names A. No other visible output changes.

## Changed requirements

- RH5011-002 — A `break` before a closing brace or a directive is not reported — changed: comments that belong to the line of the `break` no longer end the exemption. The requirement states the end of that line itself (the first line break behind the semicolon that stands outside a comment) and takes the later `///` lines from SHARED-COMMENT-013 and "documents a declaration" from SHARED-COMMENT-001.
- RH5011-007 — A comment that spans the end of the `break` line moves the blank line below it — clarified: its sentence "The diagnostic is reported in both cases" now excepts the `break` statements RH5011-002 exempts.
- FMT-BLANK-006 — A directive directly before a statement or a switch section suppresses its blank line — clarified: only the clause of its `Why:` that restates RH5011-002. The formatter's behavior is unchanged.

No new requirement ID, so the ledger is unchanged. `Uses` of RH5011 gains FMT-BLANK-006, FMT-BLANK-011, SHARED-COMMENT-001, and SHARED-COMMENT-013. Code owners and `sdd/specs/README.md` are unchanged.

## Examples for the tests

RH5011-002: the two existing examples, and four new blocks (comments on the line of the `break`; comments on a line of their own; the documentation of a class behind the `break`; the same place with a comment that documents nothing).

The existing test `VerifyFixInsertsBlankLineBelowCommentSpanningBreakLineBeforeDirective` (tagged RH5011-007) asserts that `break; /* a⏎b */` above `#pragma` is reported and fixed. That asserted output contradicts the changed RH5011-002; option A decides it (`01-spec-author.md`, row 4).

## Examples checked

Every C# block of RH5011-002 and of the change doc was written as its own fixture outside the repository, without the markup; the change doc's fragments were wrapped in a class and a method with the parameter `a`. Run on LF and CRLF unless noted:

- All blocks, `scripts/compile-fixture.sh`: 10 of 14 compile. The other 4 are the two blocks with top-level statements, in the spec and in the change doc; they show only CS8805, because the script compiles a library.
- All blocks, `scripts/apply-fix.sh RH5011`: no parse error and no invalid result; every reported fixture is fixed in one iteration.
- RH5011-002, the two unchanged examples: not reported, as the spec says.
- RH5011-002, comments on the line of the `break`: not built yet; today all 7 `break` statements with a comment are reported and the last `break` is not. The formatter (run twice, LF) leaves the first 6 as written, apart from the file's final line break, and RH5011 still reports them afterwards; in the last loop it inserts a blank line behind the directive, above `// why`.
- RH5011-002, comments on a line of their own: the 4 marked `break` statements are reported today and stay so. The formatter inserts a blank line above each such comment, and RH5011 is silent afterwards.
- RH5011-002, documentation of the class behind the `break`: reported today and stays so.
- RH5011-002, `/// stray` behind the `break`: not built yet; reported today.
- Change doc: each marked `break` under the entries that change is reported today, and the fix writes its blank line in front of the directive. The three blocks under "The other side of the boundary stays reported" are reported today, and the fix writes its blank line directly below the line of the `break`.
- Not run by this role: the sentence of the change doc on a namespace or a local function behind the directive, the one on `break; /* done */`, `break; /// done`, and the combined forms as separate inputs, and RH5020's report on the comment on its own line. They rest on the runs in `01-spec-author.md` and `02-skeptic.md`.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._ Question 1 is decided, and the draft raised no further one.

## Internal choices

- RH5011-002 is changed instead of a new requirement added; alternative: RH5011-011 for the comment case.
- RH5011-002 states the end of the line of the `break` itself, as `02-skeptic.md` asks; alternative: a bare reference to SHARED-COMMENT-013, which leaves a comment behind the `*/` of a spanning comment open.
- The rule page `documentation/rules/RH5011.md` stays unchanged: it does not mention directives, and this narrows the report in a corner case; alternative: a sentence on directives.

## Follow-up candidates

_None._
