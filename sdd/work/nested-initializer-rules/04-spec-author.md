Role: spec author
Commit: 0723abc
Verdict: change doc written

Amendment of the draft of `02-spec-author.md` after batch 2 (7A, 8A, 9A) and decisions 7, 8, and 11. The change doc `sdd/changes/2027-01/nested-initializer-layout.md` has `Status: Accepted`. This file covers the whole change and replaces 02 for the test implementer; 02 keeps the record of the first draft. No output question is open.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#1271

### Changed requirements

What this amendment changed in the text is in brackets.

- RH5301-001 — Braces outside the column of the anchor are reported — changed [a brace behind other code is reported, for an object creation and for the closing brace of an assigned initializer; new example] (decision 11)
- RH5301-002 — Members outside their column are reported — changed [example with the comma-first layouts] (9A)
- RH5301-003 — The diagnostic is on the creation, the assignment, or the member — changed [7A in the reason; example of a closing brace behind a misplaced member] (7A, decision 8)
- RH5301-004 — The fix lays out the object creation or the assignment — changed [states that the code inside the members is formatted; the example holds a wrapped call] (8A)
- RH5301-005 — An assigned initializer on one line is not reported — added; in the ledger
- RH5303-001 — changed
- RH5303-002 — changed [its condition is now "neither brace is reported under RH5303-001"; comma-first example] (9A)
- RH5303-004 — Where the diagnostic is — clarified [example only] (decision 8)
- RH5304-001 — changed
- RH5304-002 — changed [comma-first example] (9A)
- SHARED-INIT-001 — changed [9A in the reason]
- SHARED-INIT-002 — changed [example of an expression behind a comma]
- FMT-BREAK-021 — its reason only

Decision 7 needs no spec text. SHARED-FIX-002 already demands the result, RH5301's header already says `Fix All`, and `sdd/README.md` allows a Fix All requirement only where a rule differs from the shared behavior.

### Examples for the tests

Derive the tests from these. "Main" says what `main` reports today; every other marked span is new.

| Requirement | Examples | Main |
|---|---|---|
| RH5301-001 | object creations | reported |
| | four kinds of assigned initializer with a closing brace out of place | none |
| | the same four laid out | none, and none after |
| | opening brace below the `=` | RH5111 on both assignments, no RH5301 |
| | an initializer inside a reported one | the outer creation only |
| | a closing brace in its column behind a member, creation and assignment | none |
| RH5301-002 | members of object creations | reported |
| | members of assigned initializers | none |
| | comma-first, `a` to `d` | `Q` in `a`; `P` and `Q` in `b`; nothing in `c` and `d` |
| RH5301-003 | misplaced assignment with a misplaced brace: one diagnostic | the same diagnostic |
| | closing brace behind a misplaced member: on the creation | on `P = 1` |
| RH5301-004 | three pairs | the first and the last pair hold; the middle one is new |
| RH5301-005 | one line (not reported), and braces on two lines | none |
| RH5303-002 | behind the last line of an element | none |
| | comma-first, `a` to `c` | `a` and `b`; nothing in `c` |
| RH5303-004 | closing brace behind a misplaced element or expression | on `2` and on `3` |
| RH5304-001 | nested object initializer | RH5111 only |
| RH5304-002 | behind the last line of an element, and nested | none |
| | comma-first, `a` to `c` | `a` and `b`; nothing in `c` |
| SHARED-INIT-001 | "behind other code" (RH5301) | none |
| | "only the end of a comment" | reported in `a`, silent in `b`; holds |
| SHARED-INIT-002 | an expression behind code and behind a comma (RH5303) | none |

From the change doc, which the specs do not hold:

- **Entry 9, tagged SHARED-FIX-002:** both inputs as one Fix All. The first (`Inner = new C` with wrong braces, then a misplaced `Q = 2`) fails on `main`. The second (`Inner = {`) holds on `main`, which reports only `Q = 2`, and fails once both diagnostics exist unless the Fix All provider changes. The third member is row 3 of the table under finding 1 in `03-skeptic.md`: `Q = 2` behind `},` on the closing brace's line.
- **Entry 8:** the fix results for the three inputs of RH5301-003 and RH5303-004; they equal those of `main`.
- **Entry 3:** the fix result of the three comma-first layouts, and no fix where `P = 1 // one` stands above `, Q = 2`.
- **Entry 5:** the RH5304 fix inside a nested object initializer.
- **Entry 6, last block:** the fix is withheld for a line that has to be split and holds a comment.

Further inputs without an example of their own are the candidate rows 3 to 14 of *Breaking inputs* in `03-skeptic.md`. Take their expected values from the requirement each row names.

`EveryRequirementOfAnEnforcedSpecIsCovered` fails until a test is tagged with RH5301-005.

### Examples checked

All 100 class-level or rule-page `csharp` blocks of RH5301, RH5303, RH5304, `initializer-layout.md`, and the change doc were written to files with the markup removed.

- `scripts/compile-fixture.sh`: 99 compile. The rule-page fragment in entry 10 is parsed only (CS8805, CS0246 for `Foo`).
- `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, RH5304, and RH5111, LF and CRLF: no parse error. A script compared every marked span with the output of `main`; the table above holds the result. An unmarked span of `main` appears in three places only: RH5111 where a value stands below its `=` or behind a multi-line comment; the members and elements whose diagnostics move; and the SHARED-INIT-003 block that is about C# 10.
- Spans that `main` does not report were not run, because nothing is built. Their columns were checked by hand.
- RH5301-003 and RH5303-004, and entry 8: `scripts/apply-fix.sh` on `main` writes the results shown.
- RH5301-004, middle pair, and entry 6: the result of `Inner`, the wrapped call included, was produced by the RH5111 fix on the same block below its `=`, which formats the same node. The RH5301 fix joins the same call behind `new` on `main`. `Headers` was compared with the formatter's output.
- Entry 3: on `main` the fix writes the results of `a` and `b`. The result of `c` was compared with the formatter's output. With `// one` in front of the comma, `a` gets no fix.
- Entry 9: on `main`, `--max-iterations 1` leaves the state shown as "before" for the first input. That one Fix All stops there is the skeptic's run, not repeated here. The final results of both inputs match the fixes on `main` applied one after another.
- `scripts/format.sh --force`, run twice: stable. The input and the result of every fix pair of RH5301-004 and of entries 3 and 6 to 9 format to the same text. Eight blocks with code behind a multi-line comment are refused, as before.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed, the coverage of RH5301-005 named above.

### Output questions

_None._

### Internal choices

- Two cases follow an answered pattern; the lead may want to record them:
  - A misplaced assignment inside an *assigned* initializer, with a misplaced brace of its own, gets one diagnostic, and the fix lays out the outer assignment. 7A was shown with an object creation around it; its reason, one fix that corrects both, gives this one output.
  - An expression of a wrapped `{ key, value }` element in its column behind a comma is reported, by the reason of 9A and decision 6.
- Entry 8 states the moved diagnostics by their cause, a brace in its column behind other code next to a misplaced part, not as the three inputs. Alternative: only the three inputs, which would leave out an opening brace behind other code.
- RH5303-002 said "when both braces start at the column of `new`", which is also true for a brace behind other code; its condition now follows RH5303-001. Alternative: leave it, and have two readings.
- The change doc says in entry 9 and under *Decisions* that SHARED-FIX-002, not an answer, decides the Fix All.
- The rule pages of RH5303 and RH5304 stay. Comma-first code is a corner case, and the RH5303 page already asks for each entry on its own line.
- Unchanged from the first draft: the first-code condition is stated once, in SHARED-INIT-001; RH5301-005 is a requirement of its own; no requirement of RH5301 withholds the fix, because SHARED-FIX-010 and SHARED-FIX-017 do; no diagnostic or code-fix text changes.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

### Changed requirements

RH5301-001 to RH5301-005, as under #1271.

### Examples for the tests

The second and third block of RH5301-001, which hold the three shapes of the issue (`Items = { }`, `Inner = { P = 1 }`, `Headers = { ["a"] = 1 }`) out of place and laid out. The empty initializer also needs the two cells `03-skeptic.md` names: a closing brace under the opening one, and a comment as the only content.

### Examples checked

See #1271.

### Output questions

_None._

### Internal choices

_None_ beyond those of #1271. Decisions 4 and 12 drop the issue's preferred layout and its new rule; the change doc names both under *Alternatives considered*.

### Follow-up candidates

_None._
