Role: spec author
Commit: afa8d816
Verdict: spec written

Both answers of batch 3 are in the specs and the change doc, which is `Accepted`. No output question is open. `RH5120`, `RH5121`, and FMT-PIPE-045 are still placeholders. FMT-PIPE-045 now also occurs in `formatter/switch-case-braces.md`, RH5121-004 in `shared/code-fixes.md` (both in the text and under `Uses`); otherwise they stand where `04-spec-author.md` lists them.

## Changed requirements

Since `04-spec-author.md`; everything else there still holds. Rule pages and package README: unchanged, no correction needed.

Answer 1B:

- FMT-PIPE-045 — new title, *The layout-only mode adds no braces when the target's embedded statement is a part*. It now covers the whole target: bodies, switch sections, expression-bodied local functions, in every part. The sentence that left the case open is gone — changed (draft)
- RH5120-004 — the fix adds no braces anywhere in the owner, the header and the `while (…)` of a `do` included — changed (draft)
- RH5120-005 — no braces inside the laid-out statement either; the open sentence is gone — changed (draft)
- FMT-STRUCT-004, FMT-SWITCH-001 — point to FMT-PIPE-045 — changed
- FMT-BREAK-073, FMT-BREAK-074 — their condition names every body without braces in such a target — clarified
- FMT-BREAK-004 — an `else` behind a body of its `if` that gets no braces starts its own line. `main` does this already where a conditional directive keeps the body without braces; no requirement said so — clarified

Answer 2A:

- RH5121-004 — new title and a first condition: a closing brace that starts its line gives the column. "Starts its line" means that only whitespace stands in front of it. The open sentence is gone — changed (draft)
- SHARED-FIX-007 — names this `else` as a departure, because formatting the document can give it another column — changed

Change doc: header, *What*, items 3 and 6, the decisions on braces, on a body that cannot keep its lines, and on the column of the `else`, and two rejected alternatives.

## Examples for the tests

New since `04-spec-author.md`; the list there stays valid.

- RH5120-004: a `do` whose condition holds a lambda with unbraced `if` statements.
- RH5120-005: `if` body, nested `while`, `switch` section, `if (b) c++; else N(…)`, and `int G() => 1;` inside a statement that cannot keep its lines.
- RH5121-004: last pair — a brace below a loop header, a brace in another column than its `if` with a chain behind it, and a chain whose first `else` stands behind a one-line block and whose second stands behind a brace that starts its line.
- FMT-PIPE-045: second pair, a `switch` below a `foreach`, through `FormatNodeInDocumentAsync` with the header and the embedded statement as parts.
- FMT-BREAK-004: second pair, whole-document formatting.

## Examples checked

Nothing of this is built. I used a throwaway clone under `/tmp`, not committed: the formatter with its brace insertion switched off, called through `FormatNodeInDocumentAsync` with the parts RH5120-004 names, and the column rule of RH5121-004 on text. It is no implementation to copy.

- Every before/after pair of RH5120-004, RH5120-005, RH5121-003, RH5121-004, FMT-PIPE-045, and change doc items 3 and 6 — the clone's result is the second block, LF only, and the same whether the outer or the inner (first or last) diagnostic is fixed first. Two pairs first differed by one blank line; the second block was corrected to the result.
- FMT-BREAK-004, second pair — `scripts/format.sh` on this branch: the result is the second block, and a second run changes nothing.
- Every C# block of RH5120 and RH5121, FMT-PIPE-045, the new pair of FMT-BREAK-004, and change doc items 3 and 6 (wrapped in a class) — `scripts/compile-fixture.sh`: compiles, except the first block of RH5120-001, parsed only, for the reason `04-spec-author.md` gives.
- Reported spans of the new examples: not run, since the rules do not exist; the clone found and corrected each marked construct.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, because the rules and tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._

## Internal choices

The first three are cases the batch 3 question did not show; an answer decides each one, and they are for the lead to record next to it.

- **An expression-bodied local function inside a laid-out statement keeps `=>`.** The question called its three kinds complete; this is a fourth way the formatter adds braces (FMT-STRUCT-004). Answer 1B, no braces anywhere, gives one output, and so does its reason: RH3208 reports the function and has a fix. In the change doc's decision.
- **No braces in the header or the condition of a `do` either**, when such a part cannot keep its lines. Same answer. In the change doc's decision.
- **`if (b) c++; else N(c,` ⏎ `c);` inside a laid-out statement:** the `else` gets its own line, because "laid out like formatted code" (batch 2, 1B) is what the formatter writes there today; `c++;` stays behind `if (b)`, because FMT-BREAK-073 says that such a body keeps the author's line breaks. Shown in item 3 of the change doc.
- A closing brace with a comment in front of it on its line does not start the line, so the `else` goes under its `if`. It matters only inside an interpolated string that spans lines; elsewhere SHARED-FIX-017 withholds the fix.
- FMT-PIPE-045 is stated for the whole target and not part by part: one condition, read by the three places that add braces. Alternative: a condition per part.

For the implementer: three places in the formatter add braces inside a statement — the bodies, the switch sections, and the expression-bodied local functions.

## Follow-up candidates

_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
