Role: spec author
Commit: b14c4a0
Verdict: spec written

The draft is amended to the answers of batch 2 and the decisions 3, 4, and 5 of `00-lead.md`; the change doc is `Accepted`. The draft number RH5309 stays. One case the answers do not name is under `Output questions`; the spec follows decision 5 there, and the change doc does not list the case.

## Changed requirements

- RH5309-001 — A combinator at the end of a line is reported — unchanged since `02`
- RH5309-002 — A combinator that starts a line outside its column is reported — added; amended: not reported in its column in a `for` header or a tuple either (answer 3)
- RH5309-003 — A combinator without its right pattern on its line is reported — added; amended: the exception is FMT-BREAK-022's condition alone, also in a `for` header and a tuple (answer 4)
- RH5309-004 — A combinator in the middle of a line is reported in a wrapped chain — added; amended and renamed: "wrapped" is FMT-BREAK-017's; in a `for` header and a tuple only a line break next to another combinator counts (answer 2)
- RH5309-005 — The diagnostic is on the combinator — unchanged since `02`
- RH5309-006 — The fix lays out the whole chain — added; amended: the code inside the patterns is formatted too (answer 1)
- RH5309-007 — The fix is withheld where the formatter refuses the chain — added; amended and renamed: states the cause and the node that is asked (the whole `is` expression, or the chain)
- RH5309-008 — The fix is withheld when the `is` stands below the start of its tested expression — new (decision 3)
- FMT-BREAK-017 — Binary operators start the continuation line — clarified: names the one `not` in front of a multi-line pattern

The "joined chain" of the spec's introduction is the joined-construct condition of FMT-PIPE-024, stated once.

If the number changes, the places are those listed in `02-spec-author.md`; `requirement-ids.txt` now has eight lines, and the spec eight IDs.

## Examples for the tests

RH5309-001 to RH5309-004, RH5309-006 to RH5309-008. RH5309-005 points at the examples of the first four.

## Examples checked

The rule does not exist. A throwaway program outside the repository read the requirements as an analyzer and applied the fix through `FormatNodeInDocumentWithContextAsync` (target: the chain; context: the `is` expression or the chain itself), one fix at a time in document order, with RH5309-007 and RH5309-008 as guards. The later implementation can differ from it.

- RH5309-001 to RH5309-004: every marked combinator is reported and no other; every fix changes the code and leaves nothing reported.
- RH5309-006 and RH5309-008 (last pair), RH5309-007 (last pair), and every pair of the change doc: the result is the example's output, byte for byte.
- RH5309-007 (first block), RH5309-008 (first block), and the change doc's comment example: reported, no fix offered.
- All 48 inputs and outputs: `scripts/compile-fixture.sh` — every file compiles.
- `scripts/format.sh`, run twice — stable. It changes an output only where the example says the fix leaves the code around the chain (`N(1,2)`, the parentheses around a chain). It joins the chains in a `for` header and a tuple that are not reported (answers 2 to 4). It refuses the files with a comment behind an operator or a combinator.
- The program over every file of `src/`, over the formatter's output of all examples that are not refused, and over a `for` header the formatter wraps by width: nothing is reported.
- `--diagnostics-only` with RH5302, RH5306, and RH5308 over all blocks: no diagnostics, so no example is reported twice.
- Rule page: only the *Description* changed; its example is unchanged.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as in `02`, which need the rule or its tests: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

**1 · RH5309 · Pattern combinators should be formatted correctly — a further combinator on the line of one next to a multi-line pattern**

Input:
```csharp
var a = o is P
          {
              A: 1,
              B: 2
          } or null or Q;
```

Before (`main`): not reported.

After, A (recommended): both `or` are reported.

After, B: only the first `or`, the one next to the pattern that spans several lines, is reported.

With both options, one application of the code fix writes:
```csharp
var a = o is P
          {
              A: 1,
              B: 2
          }
          or null
          or Q;
```

With both options, `o is P { A: 1, B: 2 } or null or Q` on one line is not reported.

Why A: the formatter gives both combinators a line of their own, and a chain wrapped at one combinator is reported at each of the others already.

For the lead: answer 2 names the combinator next to the pattern; decision 5 ("wrapped" as FMT-BREAK-017 means it) gives A, and RH5309-004 states A. Only the number of warnings differs. With B, RH5309-004 needs its second cause narrowed to the reported combinator's own operands and an example.

## Internal choices

- `(x is 1 or 2⏎or 3, 1)` with the second `or` in its column: the first `or` is reported, the second is not, and the fix writes one line. It follows answers 4 and 6 of batch 1 and answer 3 of batch 2 together; no exception is added for a `for` header or a tuple.
- RH5309-008 is a requirement of its own instead of a part of RH5309-007, since its cause is not a refusal by the formatter. It holds only for a chain that is the pattern of the `is`: a chain in parentheses behind such an `is` takes its column from its own pattern, and its fix gives a stable result (run).
- RH5309-008 holds in a `for` header and a tuple too, where the fix would write one line and the column would not matter: one check without an exception.
- RH5309-007 asks about the whole `is` expression (SHARED-FIX-010, the context), so a refused comment in the tested expression withholds the fix as well.
- Decision 4: RH5309-003 refers to FMT-BREAK-022 and holds no copy of its condition. `PatternLineStartUtilities` is named as a code owner in `sdd/specs/README.md`, the formatter spec, and `sdd/formatter-architecture.md`; these change with the code when the condition moves to `Reihitsu.Core`, if the type is renamed or split.
- The change doc records RH5309-008 as a decision, not as a visible output change to be asked, following decision 3.

## Follow-up candidates

_None_ beyond the double `not` the lead has registered.
