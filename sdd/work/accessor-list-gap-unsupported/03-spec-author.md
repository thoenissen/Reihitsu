Role: spec author
Commit: 50d809c (production code as on main e9b2395; every run below is on this tree)
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the change to make: carry out batch 1, question 1 (answer B), and decisions 1–3 of `00-lead.md`.

## Changed requirements
- FMT-UNSUP-025 — Comments and directives in front of an accessor list's opening brace are unsupported — changed from the 01 draft to reading B. Only the list that FMT-BREAK-024's first sentence joins is in scope: every accessor without a block or expression body, no attributed accessor, and nothing between `{` and `}`. Each condition now has both sides: bodies (`B`, `G`), an attribute (`W`), an interior comment (`X`), events, and "on any line". The region-directive paragraph is limited to the lists this requirement refuses; in front of any other list the directive stays FMT-UNSUP-023's. The directive example is now an auto list alone, located at (4,1). The other-side example gains `X`, `B`, `G`, and `W` with their output. The Why is rewritten.
- FMT-BREAK-024 — the paragraph that replaced the "undecided" sentence now opens "A list of the first sentence never joins across …", so an attributed list is not covered by it.
- FMT-STRUCT-015 — **reverted** to its text before 967619a. Under B a get-only member with a body is not refused, and an auto getter keeps its list whatever happens.
- SHARED-GETONLY-003, SHARED-GETONLY-007 — **reverted** to their text before 967619a, for the same reason. The `Uses` rows of `structural-transforms.md` and `get-only-expression-bodies.md` lose FMT-UNSUP-025.
- `sdd/formatter-architecture.md` — the precheck row's eighteenth shape now names the condition on the list.
- Change doc `sdd/changes/2026-12/unsupported-accessor-list-gap.md` — `Status: Accepted`. The changes, in the order of the doc:
  - *Affected requirements* is down to FMT-UNSUP-025 and FMT-BREAK-024.
  - *Depends on* adds `parenthesized-conditionals-and-case-patterns.md`.
  - *Why* cites that doc's *Decisions*, *Item 15* (thoenissen/Reihitsu#1442, first batch, answer C) as the record of the maintainer's answer (decision 2).
  - *Visible output changes* is restructured:
    - Section 1: auto lists, unchanged.
    - Section 2: a directive in front of an auto list.
    - Section 3 (new, decision 1): a region directive in front of an auto list, which keeps its location but changes reason, `a region directive inside a member` → FMT-UNSUP-025's. The bodied-list case keeps FMT-UNSUP-023's reason.
    - Section 4: the neighbours now include `X`, `B`, `G`, `W`, and the event.
    - Section 5 (decision 3) shows before and after for RH5111, RH7101, RH5404, RH5110, RH5201, RH5112, RH5115, and RH5116. RH5417 is removed (see below).
  - *Decisions* records the maintainer's answer B and the region-reason decision.
  - *Alternatives* records reading A as rejected.
  - *Special cases* is updated to B: the deleted branch is exactly the precheck's scope, and `HasLayoutOnlySeams` is kept because bodied getters are not refused.
- No rule page changes, as before.

## Examples for the tests
FMT-UNSUP-025: three refused examples with locations (3,11), (4,1), and (3,11), and one other-side example with its output. Also the change doc's section 3 (region reason, (4,5)) and section 5 (withheld fixes RH5111, RH7101, RH5404, RH5110, RH5201, RH5112, RH5115 in a chain, RH5116 in a chain). The reason text is `a comment or directive in front of the { of an accessor list`.

## Examples checked
- FMT-UNSUP-025 refused example 1 and the interface example are the same as 01, already checked there (they compile; `format.sh` on main gives the doc's *before*).
- FMT-UNSUP-025 directive example (auto list only): compiles. `format.sh` on main leaves it unchanged. `#if X` is at (4,1).
- FMT-UNSUP-025 other-side example / change doc section 4: input compiles. `format.sh` on main gives exactly the shown output. A second pass on a copy changes nothing (`Formatted 0 of 1`).
- Change doc section 3: `int P⏎    #region r⏎    #endregion⏎{ get; set; }` compiles. `format.sh` prints `error: …(4,5): unsupported syntax: a region directive inside a member. The file was left unchanged.` The bodied variant (`{ get { return _r; } }`) compiles and gives the same line at (6,5).
- Change doc section 5: `scripts/apply-fix.sh` on main gave `fixed` for RH5404, RH5110, RH5201, RH5112, RH5115 (chain), and RH5116 (chain), under LF and CRLF, with the diffs shown. `compile-fixture.sh` compiles each fixture. RH5115 and RH5116 without a chain (`A⏎[0]`, `S⏎!`) also give `fixed`. Their plain join does not query the formatter (`AttachedPartLineBreakCodeFixProviderBase`, `chainNode == null`), so it stays offered. RH5111 and RH7101 are unchanged from 01.
- `scripts/test.sh --project architecture`: 301 passed, 1 failed, which is `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-UNSUP-025 only (no test yet; the test implementer writes it).

## Output questions
_None._ One point for the lead to check against the record. `00-lead.md` lists RH5417 among the "withheld fixes on refused code", but under B RH5417 is not affected. Its fix queries the member that holds the brace-sharing body (`RH5417…CodeFixProvider`, `FindUnsupportedSyntax(member)`), and a property whose accessor has a body is never refused. The change doc therefore names RH5417 as not affected, and drops the two RH5417 examples of the 01 draft, which used bodied lists. This follows from the answer itself, not from a new reading. If the PR text quotes the maintainer's list, it should drop RH5417 too.

## Internal choices
- The scope is stated by the syntax tree: "every accessor has neither a block body nor an expression body, no accessor carries an attribute, and nothing between the list's braces". It is not stated only as a reference to FMT-BREAK-024, so the precheck's test is readable on its own. The alternative was "a list FMT-BREAK-024's first sentence joins", which the requirement also says.
- The region-directive paragraph names the other side (a bodied list stays FMT-UNSUP-023's), so a test covers both sides.

## Follow-up candidates
_None_ new. The event and bodied-list blank-line sighting is already in `00-lead.md` (register).
