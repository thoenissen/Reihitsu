Role: spec author
Commit: 4485bbc
Verdict: #1648: spec written; #1863: spec written; #1646: spec written

This amendment is written on the maintainer's batch-2 answers in `00-lead.md`: 1A (declare the shape), RH5205 A, and RH5417 A. It also carries lead decision 3, the skeptic's three wording recommendations. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change doc `sdd/changes/2026-12/join-arrow-alias-equals.md` is now `Status: Accepted`. No requirement ID was added, so `requirement-ids.txt` and the code owners are unchanged. No rule page changes: a withheld fix for a refused shape is covered by `general-notes.md`.

## thoenissen/Reihitsu#1648

### Changed requirements

- FMT-UNSUP-017 — changed. The table gains the row "A lambda's parameter list":
  - the token in front is the last token of the lambda's parameter list (the parameter of a simple lambda, or the `)` of a parenthesized lambda's list);
  - the token behind is the lambda's `=>`, whatever the body;
  - the reason is `a comment or directive in front of the => of a lambda`.

  The "These gaps only" bullet drops `() /* c */ => 1` from the other side and adds a comment inside the parameter list, in front of its last token. The Why records the maintainer's answer. There is a new refused example (lambdas `a` to `e`: an end-of-line `//`, an own-line `//`, a one-line `/* */`, a block body, and `#if`/`#else`; the location is `// c1` at line 7, column 30). In the first other-side example, `() /* c6 */ => a.Length` became `() => a.Length; // c6`. The second other-side example gains `(int y /* c4 */, int z) => y + z`, so its later comments are renumbered.
- FMT-BREAK-041 — changed again. The draft's exception is removed: the gap in front of a lambda's `=>` is no longer "joined but refused by no requirement". The join again "never meets a comment … so FMT-BREAK-001 never has to refuse this join", with the lambda gap named as included. The Why now records the declaration. In the lambda example, `k` (a comment in front of `=>`, kept) is replaced by a comment above the statement, which joins. Its output shows the blank line that FMT-BLANK-011 puts above the comment.
- FMT-BREAK-015 — clarified: its list of the gaps FMT-BREAK-041 owns inside a list element now names the gap in front of a lambda's `=>` (`Bar(x⏎=> x + 1)`). This is the ownership transfer the skeptic noted.
- FMT-INDENT-034 — clarified: the draft's exception for a `=>` kept behind a comment is removed.
- FMT-UNSUP-013 — clarified:
  - the condition now says FMT-UNSUP-017 refuses both `() /* c */ => 1` and `1 /* c */ => "one"`;
  - the Why's sentence that no requirement refuses a comment in front of a lambda's `=>` is replaced: that gap, like the gap in front of a switch arm's `=>`, is FMT-UNSUP-017's;
  - in its other-side example, `() /* c5 */ => 1` became `() => 1; // c5`, and the introduction now also names FMT-UNSUP-017.
- `sdd/formatter-architecture.md`, precheck row: the eleventh shape now lists "in front of or behind a lambda's `=>`".

### Examples for the tests

- FMT-UNSUP-017: the new refused lambda example, with reason `a comment or directive in front of the => of a lambda`. The table row's examples are `x /* c */ => x`, `(int x) // c⏎=> x`, and `x // c⏎=> { return x; }`. The other side: a comment inside the parameter list (`(int y /* c4 */, int z) => y + z`), and a comment above the statement.
- FMT-BREAK-041: the lambda example (`f`, `g`, `h`, and `k` with the comment above).
- Change doc, under *A comment, a directive, or disabled text in front of a lambda's `=>`*: `a`, `b`, `c` refused at (7,30), with `d` alone formatted. The argument case `N(x // add one⏎=> x + 1)` is refused at (11,13), and the `#if` lambda in every build.
- Change doc, the withheld fixes: RH5205 on `x // c⏎=>⏎{…}`, and RH5417 on `void M() { Func<int, int> f = x /* c */ => x + 1; }`. Each shows its diagnostic with no fix offered.
- Existing tests whose expectation flips (from `03-skeptic.md`). The test implementer must update both and search for any other:
  - `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaIsSupported`: every row now gives FMT-UNSUP-017's new reason. The test is tagged FMT-UNSUP-013, whose condition still says those inputs are not *its* shape.
  - `StrandedDocumentationLineStartTests.WrappedLambdaArrowBehindStrayDocumentationCommentIsPlacedAsBehindSingleLineComment`: `x /// x⏎=> x` is now refused.

### Examples checked

All fixtures are under `/tmp/jaae4/`.

- FMT-BREAK-041 lambda example (`b041in`, `b041out`):
  - both compile;
  - `scripts/format.sh` on the input today differs from the output only in the arrow gaps of `f`, `g`, `h`, and `k`; the blank line and `// c` match;
  - the output is unchanged on a second pass, apart from the final newline the formatter drops.
- FMT-UNSUP-017 refused example (`u017ref`): compiles. Not refused today, because the change is not built. The location (7,30) was counted by hand.
- FMT-UNSUP-017 other side:
  - first example (`u017s1`): compiles, and `scripts/format.sh` leaves it unchanged;
  - second example (`u017side2`): compiles and is unchanged.
- FMT-UNSUP-013 other side (`u013side`): compiles. Formatting changes only what it changed before this edit: the method conversion of `B` and the switch braces. The new `// c5` line is unchanged.
- Change doc, declaration examples (`cd/q`, `cd/arg`):
  - both compile;
  - the Before blocks are `scripts/format.sh` output on `main` code (HEAD holds no production change);
  - the After of `d` alone joins `x => x + 1` under the built change, and its unchanged parts match today's output.
- Change doc, withheld fixes:
  - `scripts/apply-fix.sh RH5205 /tmp/jaae4/fx5205` and `scripts/apply-fix.sh RH5417 /tmp/jaae4/fx5417` give the Before shown, under LF and CRLF, with status fixed;
  - both fixtures compile.
- RH5104 on `cd/q`: the fix is offered and moves the comments of `a` and `c` above their statements (LF and CRLF). That RH5104 fix does not call `ReihitsuFormatter`, so the declaration does not withhold it. The change doc says so.

### Output questions

_None._

### Internal choices

- The shape is a row of FMT-UNSUP-017, not a new FMT-UNSUP requirement. The gap is one of FMT-BREAK-041's, stated in `JoinedGapUtilities.GetGap`, which the precheck and the join both read. Alternative: a requirement of its own with a new ID.
- In FMT-UNSUP-017's first other-side example, the replaced lambda comment moved behind the statement (`… => a.Length; // c6`), not above it. A comment above it would add a blank line, and the example would no longer be unchanged by formatting.

### Follow-up candidates

_None_ new. The two candidates already in `00-lead.md` stand.

## thoenissen/Reihitsu#1863

### Changed requirements

None in this round. The change doc's `Affected requirements` row now lists FMT-BREAK-031 (clarified), the skeptic's recommendation 3. Its RH5417 example is recorded as accepted (answer A).

### Examples for the tests

Unchanged from `02-spec-author.md`.

### Examples checked

No new examples.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1646

### Changed requirements

- FMT-BREAK-016 — wording only (recommendation 1). A using alias is now described as one "whose name is its target and the namespace or type it names its value". It was "whose target type is its value".
- FMT-UNSUP-022 — rationale only (recommendation 2). The Why is now counterfactual: neither the FMT-BREAK-015 join nor the FMT-BREAK-016 join "would cross" a comment behind the `=`, "so the value would start a continuation line".

### Examples for the tests

Unchanged from `02-spec-author.md`.

### Examples checked

No new examples.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- Change doc:
  - `Status: Accepted`;
  - `Affected requirements` adds FMT-UNSUP-017, FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), and FMT-UNSUP-013 (clarified);
  - `What` and `Why` state the declaration;
  - `Visible output changes` gains the declaration examples and the withheld RH5205 and RH5417 fixes;
  - `Decisions` records escalation 10 (1A) and the code-fix answers, and replaces the superseded lead decision 2;
  - the new `Special cases` section lists, under Deleted, the refusal `ContinuationJoinRewriter` would need for this gap and the spec exception clauses; under Checked and kept, it lists `WouldJoinAcrossUnjoinableTrivia`/FMT-BREAK-001, `ListElementInteriorJoinRewriter.CanJoin`, FMT-INDENT-034, `LambdaAlignmentContributor`, the documentation-comment phase, FMT-BLANK-011, and RH5104, each with its reason;
  - `Alternatives` replaces "rejected: deletes nothing" with the maintainer's rejection of the first plan.

  On `main` the declaration deletes no code: no code there joins the gap outside an argument list. What it deletes is the guard and the spec exceptions this run's plan would otherwise add. The change doc states this.
- Implementer note, not a spec statement: for the new gap, `ListElementInteriorJoinRewriter.IsOwnedGap` must leave it to `ContinuationJoinRewriter` through `GetGap`, as for every gap of FMT-BREAK-041.
- `scripts/test.sh --project architecture`: passed, 282 of 282.
- Files: `sdd/changes/2026-12/join-arrow-alias-equals.md`, `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/unsupported-syntax.md`, `sdd/specs/formatter/indentation.md`, `sdd/formatter-architecture.md`, and this handover.
