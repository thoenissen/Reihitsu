Role: spec author
Commit: 41d2989
Verdict: #2060: spec written (amendment; change doc set to `Status: Accepted` as the lead asked); #2061: unchanged

The prompt carried no intended fix or verdict. The issue bodies' `Cause` sections are suspected causes; nothing below rests on them.

## thoenissen/Reihitsu#2060

Amendment for decision 7 (skeptic's internal choices 1–4 in `03-skeptic.md`) and decision 6 (the four index-list holders). No output beyond answers 1A/2A and unchanged requirements changes; every new statement below is either today's output (other side) or demanded by FMT-BREAK-013, FMT-BREAK-014, and FMT-PIPE-004.

Files changed:
- `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-061 only)
- `sdd/changes/2026-12/member-access-join-list-layout.md` (`Status: Accepted`)

### Changed requirements
- FMT-BREAK-061 — A member access joined inside a list element does not wrap its list — changed (still new in this run):
  - Skeptic 1: the list is judged "once those joins are made, and once the line breaks this phase writes inside them are written". The third condition bullet now lists three cases: a later link the author wrapped (SHARED-CHAIN-002), a later link the chain layout puts on its own line (SHARED-CHAIN-005, `M(e⏎.G().H(), y)`, counted as FMT-BREAK-022 counts a line break this phase writes), and a comment, directive, or disabled text in front of the first link (SHARED-CHAIN-004). The third example gains `M(e⏎.G().H(), y)` → `M(e.G()⏎   .H(),⏎  y)`, and `E` gains block-bodied `G()` and `H()`.
  - Skeptic 2: the `Why:` no longer says "every other join"; it names FMT-BREAK-015, 039, 047, and 059. I dropped the claim that the element-access index list is already judged after the join, because it is not in one pass today.
  - Skeptic 4 (owners): names every `ArgumentListSyntax` owner as FMT-BREAK-047/059 do (implicit object creation, `base`/`this` initializer, primary-constructor base type). It also names the parameter-list owners (method, constructor, local function, delegate, parenthesized lambda, primary constructor of a class, struct, or record), says an indexer's list is FMT-BREAK-058's, and says an attribute's named arguments are covered (`[A(K.⏎V, P = 1)]`).
  - Skeptic 4 (positions): adds an element access's index, an array initializer written on one line, a clause of a query expression (first and later clauses, both checked), and nested argument lists at every depth (`M(Two(e.⏎B, y), y)`).
  - Decision 6 / skeptic 3: a new paragraph states that FMT-BREAK-014 decides the index list for all three parents and all three gaps. `e[e.⏎B,⏎y]`, `e[e⏎.B,⏎y]`, `e?[e.⏎B,⏎y]`, and `new E { [e.⏎B,⏎y] = 1 }` reach the one-line list in the first pass (FMT-PIPE-004).
- FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-020: unchanged by this amendment (as in 02).

Change doc:
- `Status: Accepted`.
- *What* drops "every other join" and names the joins. It adds that a line break the chain layout writes still counts, and names the FMT-BREAK-014 parents.
- *Unchanged* adds the chain-layout case and states that the FMT-BREAK-027 attribute join is not decided by this change.
- *Why* is reworded the same way.
- The element-access section is now "the index lists of FMT-BREAK-014": all four holders plus the `e?[e?⏎.B ?? 0,⏎y]` gap, with Before (first pass) and After (second pass, stable on a third).
- Two new decisions: line breaks the chain layout writes count, and the index lists follow unchanged requirements.

### Examples for the tests
- FMT-BREAK-061: all three examples. The third one now holds the chain-layout case.
- FMT-BREAK-061 inline cases: the owners and positions named in the text, and the four index-list holders (one pass, LF and CRLF). The skeptic's groups 1–5 in `03-skeptic.md` are the full test matrix.
- The change doc's index-list block (input, Before, After) as one fixture.

### Examples checked
- FMT-BREAK-061 examples 1–3, extracted to `/tmp/sa04/ex/{in,out}`:
  - `scripts/compile-fixture.sh`: 3/3 inputs and 3/3 outputs compile.
  - `scripts/format.sh`, twice: example 3 matches exactly and is stable. Examples 1 and 2 differ from their outputs only on the lines the change alters (`<list>,⏎<last>` today), as in 02.
  - CRLF input gives the same lines.
  - Each output file is a fixed point of today's formatter.
- Positions probe (`/tmp/sa04/in/probe.cs`, compiles):
  - `M(e⏎.G().H(), y)` and `M(e⏎.F.G().H(), y)` give the chain-layout wrap, stable.
  - `M(new[] { e.⏎B }, y)`, `M(from a in s select a.⏎B, y)`, `M(from a in e.⏎L select a, y)`, and `M(from a in s where a.⏎B > 0 select a, y)` each give a one-line element and only the list wrap, so the requirement makes them one line.
- Change doc index-list block (`/tmp/sa04/cd/idx.cs`, compiles): pass 1 = Before, pass 2 = After, pass 3 makes no change, and CRLF gives the same pass 1.
- Indexer `int this[int a = K⏎.V, int b = 0]` is already one line (FMT-BREAK-058), as the text says.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is the expected `FMT-BREAK-061: no test covers it`, until the test implementer tags tests.

### Output questions
_None._

### Internal choices
- The chain-layout line break is stated as a third case in FMT-BREAK-061's condition bullets, with a reference to how FMT-BREAK-022 counts a line break this phase writes. The alternative was a sentence only in the lead paragraph; I put it in both.
- Owners and positions are named in the text, and `M(e⏎.G().H(), y)` is added to the third example. I added no new owner example; the skeptic's group 1 is left to the tests, as the skeptic recommended.
- The FMT-BREAK-027 attribute join is mentioned only in the change doc's *Unchanged*, as not decided by this change. The spec's existing non-goal sentence ("decides only the line breaks of a member access named above") already covers it, so I added no spec text about today's output there. It is the lead's follow-up candidate 1.

### Follow-up candidates
_None new._ The lead already holds both candidates from 03.

## thoenissen/Reihitsu#2061

Unchanged from `01-spec-author.md`. No spec change: FMT-BREAK-022 states answer B. The missing tests (decision 9) are the test implementer's.

## Whole run
Architecture tests: one expected failure (FMT-BREAK-061 uncovered).
