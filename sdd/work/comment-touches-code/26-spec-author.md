Role: spec author
Commit: c0aaf06
Verdict: spec written

The refusal of row 17 is specified as a requirement of its own. The prompt carried no intended fix or hoped-for verdict beyond the lead's decision, whose boundary was to be derived again.

## Changed requirements
- RH5111-007 — A tab inside a line in front of the assignment withholds the fix — added
- RH5111-006 — clarified: a pointer to the refusal
- FMT-PIPE-017 — clarified: "extra or missing whitespace moves no token" does not hold for a tab, and the RH5111 fix is withheld for it
- `sdd/changes/2026-12/comment-touches-code.md`: the bug-fix paragraph under *What* names the refusal; the decision on the spacing in front of the changed code no longer claims that tabs are left alone; *Affected requirements* lists RH5111-007. *Visible output changes* is unchanged, as row 17 decides

## Differences from row 17
- **Row 17 misses a member.** It names a tab "on the anchor's line". A tab on an earlier line of the chain goes wrong too, when the anchor's line is aligned to code behind it: `a[0,→N(1,⏎               2)]?.B` puts `.C` in column 21 instead of 18; with a space it is right. RH5111-007 counts a tab inside any line of the chain in front of the assignment. "Inside a line" also covers a tab next to a comment, such as `/* c */→1`.
- **Row 17 is too wide in one place.** With no link of the left side starting a line, `(a +→a)?.B.C =⏎5` is fixed right, also with a wrapped operator, value, or argument. RH5111-007 leaves this fix offered.

## Boundary, as run
`scripts/apply-fix.sh RH5111`, about 90 fixtures, most with a twin that holds spaces; every fixture has the same status under LF and CRLF, and the columns were read in the LF arm.

- **Wrong today, withheld now:** next to a binary operator, behind `(`, `?`, a comma, or a comment, in front of `.` or `?`, in an interpolation's alignment, and on an earlier line, also when the anchor stands on the root's line above the assignment.
- **Right today, withheld as well (rare, accepted):** a tab behind the anchor (`a.E(1 +→1)?.B`), directly behind the `?` in front of the assignment, and in front of a link that the layout joins (`a[0,→1]?[0]⏎.C`, a `for` header, a tuple).
- **Right today, stays offered:** a file indented with tabs, also with wrapped calls, arguments, operators, lambdas, and comment lines inside the chain; whitespace at the end of a line; a tab in front of the chain (`var→v = a?.B`, `/* c */→a?.B`); a tab in the assignment itself; a tab in a comment, a literal, or a directive.
- **Outside the class:** a line inside the receiver that the layout joins or moves puts the link off with spaces in the same way. That is the line-break half of the register candidate.

## Examples for the tests
RH5111-007, both examples. The first one holds three constructs; one test per construct shows which one regresses. Useful further rows: `a?→.B?.B⏎.C` (withheld) and `var→v = a?.B⏎.C` (offered).

## Examples checked
- RH5111-007, first example (`→` replaced by a tab): `scripts/apply-fix.sh`, also with `--diagnostics-only`, and `scripts/compile-fixture.sh` — compiles, the three diagnostics are the example's; the fix is still offered today and misplaces all three links (columns 18, 26, 21)
- RH5111-007, second example: same commands — input and output compile, the diagnostics and the fixed output match
- `scripts/test.sh --project architecture`: 366 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers RH5111-007 yet

## Output questions
_None._

## Internal choices
- A requirement of its own rather than a paragraph of RH5111-005 or RH5111-006: RH5111-005 is about comments and directives around the operator, and a separate ID makes the coverage check demand a test.
- The refusal does not ask whether the tab moves the anchor. The alternative keeps the fix for a few more rare inputs, but has to predict which lines are aligned to the code behind the tab.
- It does ask whether a link of the left side starts a line, because that is the condition of RH5111-006 and `FluentChainLink.StartsLine` already answers it.
- The rule page stays as it is, as asked.

## Follow-up candidates
_None._ The register candidate on a misplaced wrapped link drops its tab half; its line-break half stays.
