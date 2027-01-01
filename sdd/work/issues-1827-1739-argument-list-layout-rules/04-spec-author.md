Role: spec author
Commit: ae9ae27
Verdict: spec written

Every output question is answered; the change doc is `Accepted`. I found no new output question.

## Changed requirements

Changed in this pass, on top of the previous draft:

- RH5124-001 — An opening parenthesis below the code in front of it is reported — points to RH5124-002 for a comment that spans lines
- RH5124-002 — A comment or a directive in front of the parenthesis does not prevent the report — a parenthesis directly behind a comment that spans lines is reported only when the comment starts on a later line than the code in front of it (decision 3); the attribute is no longer a case of its own (10A)
- RH5124-004 — Outside a chain, the fix moves the parenthesis and lays out the argument list — the exception is the argument list *of* the object creation that is the chain's root; one line in a `for` header and in a tuple
- RH5124-005 — In a chain with links, the fix lays out the chain — also for the object creation at the root, its initializer included (8A)
- RH5125-001, RH5125-002 — the same comment rule for a comma (decision 3)
- RH5125-004 — The fix lays out the argument list — "never becomes one line" replaced by the exception for a `for` header and a tuple
- RH5125-005 — A comment or a directive between the arguments withholds the fix — a comment behind the name does not withhold it
- FMT-BREAK-107 — An attribute's argument list starts on the line of the attribute's name — no exception for a comment left; the one owner of the gap
- FMT-UNSUP-014 — Comments and directives in front of an argument list, … are unsupported — changed: also the argument list of an attribute (10A)
- FMT-SPACE-043 — No space in front of the opening bracket of a type, a declaration, or an attribute — changed: its comment bullet and example now show a calling-convention list in a cast
- FMT-BREAK-015 — Wraps inside a list element are joined — clarified: FMT-BREAK-107 owns the attribute's gap
- RH5107-003 — The fix lays out the parameter list — clarified: one line for a lambda in a `for` header or a tuple (decision 5), with an example
- SHARED-DIAG-010 — back to the text on `main`; the run no longer changes it

The rest of the previous draft stands: RH5124-003, RH5124-006, RH5124-007, RH5125-003, the sentences in FMT-BREAK-012 and FMT-BREAK-039, and the non-goals of the neighboring rules.

Change doc: new *Visible output changes* for 8A, 10A (output, CLI line, changed reasons, withheld fixes), the one-line lists, and the comment behind the name; *Special cases*; three decisions; three alternatives.

Unchanged on purpose: both rule pages and the package README, because every amendment is a corner case or a withheld fix; the ledger, because no ID came or went.

## Numbers used

- Rule IDs: RH5124 (thoenissen/Reihitsu#1827), RH5125 (thoenissen/Reihitsu#1739)
- New FMT-*: FMT-BREAK-107
- New SHARED-*: none
- No new FMT-UNSUP number: the shape of 10A extends FMT-UNSUP-014

## Requirements that still lack tests

No test at all (the 13 that `EveryRequirementOfAnEnforcedSpecIsCovered` names, and the only ones): RH5124-001, RH5124-002, RH5124-003, RH5124-004, RH5124-005, RH5124-006, RH5124-007, RH5125-001, RH5125-002, RH5125-003, RH5125-004, RH5125-005, FMT-BREAK-107.

Tests exist, but not for the changed part, which the architecture test cannot see:

- FMT-UNSUP-014: an attribute's argument list — every kind of trivia, on one line and on several, several owners, the location, the reasons that change (a comment that spans lines, a region directive) and those that stay (FMT-UNSUP-004, FMT-UNSUP-010), and the CLI line
- FMT-SPACE-043: the new example, a calling-convention list in a cast
- RH5107-003: a lambda in a tuple and in a `for` header
- SHARED-FIX-010: a fix withheld for the attribute, such as RH3202

Existing tests that pin the old behavior of the attribute and have to change with 10A, found by search, so the list may miss one:

- `UnsupportedAttachedPartCommentTests`: the specification example of the other side (now `[Obsolete(/* c1 */ "x")]`) and the row "Attribute argument list"
- `OpeningBracketSpacingTests`: `SpecExampleCommentInFrontOfAnAttributesArgumentListKeepsItsPlace`, the rows "No space in front of the comment" and "Two comments" of `SpaceBehindTheLastCommentOfTheGapIsRemoved`, and the five attribute rows of `GapThatKeepsALineBreakIsLeftAsWritten`. Those that run one rule instead of the whole formatter may still pass, but pin an input no caller reaches
- `RH6025CommentsMustNotTouchCodeFormatterTests`: the row "Attribute arguments"

## Examples for the tests

RH5124-001, RH5124-002, RH5124-003, RH5124-004, RH5124-005, RH5124-007, RH5125-001, RH5125-002, RH5125-004, RH5125-005, RH5107-003, FMT-BREAK-107, FMT-UNSUP-014, FMT-SPACE-043. RH5124-006 takes its cases from RH5124-002, and RH5125-003 from RH5125-001.

## Examples checked

Every `csharp` block of RH5124, RH5125, the change doc, FMT-BREAK-107, FMT-UNSUP-014, FMT-SPACE-043, and RH5107-003 was extracted without its marks: 113 fixtures, `scripts/compile-fixture.sh --lang-version 15`: 106 compile. Parsed only: the three that show a syntax error on purpose (CS1525), and four of FMT-SPACE-043, two of them new, that declare an `unsafe` class (CS9401, the command does not pass `/unsafe`).

Neither rule nor the extended refusal exists, so nothing ran the new diagnostics, fixes, or refusal. What ran instead:

- RH5124-005, object creation with and without an initializer: `scripts/format.sh` on the input gives exactly the output shown. `scripts/apply-fix.sh RH5115` on `new B(1+2) { X = 1+2 }⏎[0].Add(3+4)⏎.Add(5)` lays out and formats the same chain, initializer included.
- RH5124-004, `new D(Get⏎(3)).Foo(1)⏎.Foo(2)`: `scripts/apply-fix.sh RH5115` on an index nested in such a root leaves the chain around it as written.
- RH5124-004, `for` header, tuple, index: `scripts/format.sh` gives the lists shown, and `scripts/apply-fix.sh RH5101` gives them for the same lists with the break behind the parenthesis.
- RH5125-004, the same three places: `scripts/apply-fix.sh RH5118` gives the lists shown.
- RH5125-005: `scripts/apply-fix.sh RH5118` fixes `M // note⏎(1⏎, 2⏎)` as shown and offers nothing for `/* first */ M(…)`, `M /* note */ (…)`, and `M(…); // sum`.
- RH5107-003: `scripts/apply-fix.sh RH5107` gives the lists shown.
- FMT-BREAK-107 and FMT-SPACE-043: `scripts/format.sh` gives the outputs shown; a second run over all fixtures changed nothing.
- 10A, before: `scripts/format.sh` gives the "before" shown, and the old reasons in the table for a comment that spans lines, a `#region`, a field with a comment, and a field with several declarators with a directive.
- 10A, withheld fixes: `scripts/apply-fix.sh` offers RH3202, RH3203, RH3208, and RH5201 on such code today.

`scripts/test.sh --project architecture`: 372 passed, 3 failed, each only because rules and tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._

Two facts differ from what question 10 showed; neither changes an answer:

- It named RH5506 and RH7101 among the fixes no longer offered. `scripts/apply-fix.sh` offers neither on such code today, so nothing changes for them; the change doc says so.
- For a comment that spans lines and for a region directive, the file is refused today already; only the reason in the CLI line changes, to the one 10A shows. FMT-UNSUP-023 and FMT-UNSUP-026 state that order.

## Internal choices

- The declaration extends FMT-UNSUP-014 instead of adding a shape: same reason text, same gap, same order of reasons. Alternative: a requirement of its own.
- FMT-BREAK-107 stays its own requirement, although its comment exception is gone. Alternative: merge it into FMT-BREAK-039, which would also claim how the constructs around an attribute count the removed line break.
- RH5124's spec says that the constructs and the gap are stated once in `AttachedPartGapUtilities`, the attribute included. `StartsAttachedPart` is also read by RH6006, RH5115, RH5116, the spacing rules, and the join, so the implementer either extends it without changing their results or adds a member beside it. Alternative: leave the attribute to each caller.
- The declaration deletes spec exceptions, but no production code. The change doc says so under *Special cases*. The policy's "a shape that deletes nothing is not declared" is met by the spec exceptions; the maintainer chose the option with exactly those named as what it buys.
- "Directly behind a comment that spans lines" is decided by a cause that also covers several comments: only a line break outside the text of a comment puts the token on a later line.

## Follow-up candidates

None beyond the register entry `00-lead.md` already holds.
