Role: spec author
Commit: 3b3eeb9e3925bda58573a777cabfd135c55b178d
Verdict: open question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from the issue's run files (`00-lead.md`, `01-skeptic.md`), the specs, and the code.

The spec is written on the recommendation under *Output questions*. If the maintainer answers A there, the spec stands as committed. Only the F03 test (below) waits for the answer, and every other test can be written now. The verdict is `open question` because RH3005-009 names SHARED-FIX-013, and SHARED-FIX-013 brings in the join this question is about.

## Changed requirements

- RH3005-009 — The swapped operands keep their own code — added (clarification). It names the comparison as the construct and its two operands as the parts (SHARED-FIX-013). It writes down two things:
  - what today's fix already does for operands on one line: their code is kept (cells F01 and F02, as the maintainer answered);
  - what SHARED-FIX-007 and SHARED-FIX-013 already demand for operands that span lines, on both sides: their later lines move with the operand's first token.

  It also records the existing join of a line break between an operand and the operator (decision 5, cells C02 and C03).
- Header `Uses` of `sdd/specs/analyzer/RH3005.md` gains FMT-PIPE-017, FMT-PIPE-035, SHARED-FIX-007, and SHARED-FIX-013.
- `sdd/specs/requirement-ids.txt` gains RH3005-009.

No change doc. Intended behavior does not change:
- the single-line result is today's output;
- the multi-line result is what the unchanged SHARED-FIX-007 already demands;
- the requirement only names the construct and the parts the maintainer's answer chose.

`sdd/README.md` lists this kind of change under *Not required* as a clarification. The rule page `documentation/rules/RH3005.md` stays as it is. What is reported, and how to fix it in the normal case, are unchanged for the user.

Inherited through SHARED-FIX-013, with no example of its own in the RH3005 spec (cells named from `01-skeptic.md`):
- the tab withholding (H01 and H02);
- nested reported comparisons kept until their own fix runs, with Fix All correcting both (D02);
- line endings;
- raw-string lines moving with their part, and verbatim or non-raw interpolated text lines keeping their column (FMT-PIPE-035; cells A09 to A11, B02, B03, J01).

## Examples for the tests

RH3005-009. Its example covers:
- b1 and b2: single line, the operand's code kept;
- b3: the right operand spans lines and shifts left (A01);
- b4: the left operand spans lines and shifts right (B01).

The skeptic's matrix (A02 to J01, I01 and D02 under Fix All) tags RH3005-009 where a test checks an operand's layout, and SHARED-FIX-007 where it reproduces the bug.

## Examples checked

- RH3005-009, input:
  - `scripts/compile-fixture.sh` gave `compiles`.
  - `scripts/apply-fix.sh --diagnostics-only RH3005` reported four diagnostics. They sit on the operators at (21,20), (22,20), (23,20), and (26,26), which matches the markup.
  - `scripts/apply-fix.sh RH3005` gave `fixed` under LF and CRLF. On today's code, b1, b2, and the first lines of b3 and b4 match the example's output. The later lines `_a) > 1;` and `+ Two);` stay at their old columns, 25 and 18. That is the bug this run fixes, and the example shows them at 21 and 22.
- RH3005-009, output:
  - `scripts/compile-fixture.sh` gave `compiles`.
  - `scripts/format.sh` on a copy left b3 and b4 unchanged. It rewrote only b1 and b2 (to `Get(x, _a)`, and the lambda body over several lines, as the example's closing sentence states) and the final newline.
  - A second `scripts/format.sh` pass was stable.
- `scripts/test.sh --project architecture`: 294 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered: RH3005-009: no test covers it`, which is expected until the test implementer tags a test.

Fixtures are under `/tmp/sa3005` (`in`, `out`, `f03`, `f03a`, `f03b`).

## Output questions

**1 · RH3005 · Use readable conditions — a line break inside an operand that formatting would join**

The maintainer chose A: each operand keeps its own code and moves as one piece. A is carried out through the formatter's layout-only mode (SHARED-FIX-013, FMT-PIPE-035). That mode does make one change inside a part: it removes a line break the line-break phase joins, such as a call's first argument written on the line after `(` (FMT-BREAK-012). The answer's reason, "the fix should not rewrite the code inside the operands", leaves this case open between two outputs. Requirements touched: RH3005-009, SHARED-FIX-013, FMT-PIPE-035. This is cell F03.

Input (RH5101 also reports `x` here):

```csharp
var b5 = 0 < Get(
                 x,
                 _a);
```

Today's output (`main`). The lines keep their old columns:

```csharp
var b5 = Get(
                 x,
                 _a) > 0;
```

After, A (recommended). The operand keeps its code apart from the join the layout-only mode makes, as in every other fix that uses it (RH5101, RH5308, RH5403, and the rest). `_a` keeps its offset to `x`, which the join moved. This is also what formatting the document writes:

```csharp
var b5 = Get(x,
             _a) > 0;
```

After, B. The operand keeps every line break. Its lines move with `Get`:

```csharp
var b5 = Get(
             x,
             _a) > 0;
```

Why A: it is what SHARED-FIX-013 gives every fix whose rule names a construct and its parts, so RH3005 does not become an exception to it. The input already breaks another rule (RH5101 reports it), so the case is rare. B would need the layout-only mode to skip joins for this one fix, or a guard that predicts the line-break phase's joins in order to withhold the fix. Neither is a cheap check (`sdd/policy.md`, *Special cases do not grow the source*). Formatting the B result would still join the line.

## Internal choices

- **New requirement instead of extending RH3005-004.** The construct and the parts are a separate decision with their own reason. RH3005-004 stays the swap and the mirror. Alternative: append the construct and parts to RH3005-004.
- **No change doc.** This is a clarification, as stated above. Alternative: a change doc for naming the construct and parts. The lead decides (`sdd/README.md`, *When a change doc is required*).
- **The join of a line break between an operand and the operator is stated in RH3005-009** ("no line break, also where a line break stood"), so a reroute through the formatter cannot silently change it. This is decision 5. It has no example of its own, and the C02 and C03 tests carry it. Alternative: leave it unstated.
- **The inherited conditions are not restated.** The tab withholding, nested comparisons, and string lines come from SHARED-FIX-013 and FMT-PIPE-035. A spec references a shared rule by ID and does not restate it (`sdd/README.md`).
- **Rule page unchanged.** The normal case is unchanged for the user.

## Follow-up candidates

_None._ The class in the other fixes that call no formatter is already recorded in `00-lead.md` from `01-skeptic.md`.
