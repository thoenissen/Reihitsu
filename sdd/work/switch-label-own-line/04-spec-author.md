Role: spec author
Commit: 2c227763729c48581db45cdff541031b12d89b96
Verdict: change doc written

**No new FMT-* or SHARED-* number is needed.** One ID is added to an existing spec: `RH5011-010`. RH5122 and RH5123 keep their drafted IDs.

The change doc is `Status: Accepted`. Everything of `02-spec-author.md` that is not named here still holds, except its two output questions, which are answered.

## Changed requirements

Changes of this amendment:

- RH5011-010 — A label on the `break` line is moved below a blank line — added (answer 1)
- RH5011-006 — clarified: a comment in front of a switch label withholds the same-line fix too; `main` does this already
- SHARED-BRACE-002 — changed: a `case` or `default` label behind the wrapped body takes the indentation of RH5122-004; any other code keeps the column of the closing brace (answer 1)
- RH5122-004 — changed in the draft: it is the one statement of the column of every label a fix moves (decision 5); its reason limits the sentence on the order of the fixes to the labels of one `switch`, and a Fix All example with nested switches is added (decision 1)
- RH5123-002 — changed in the draft: a statement on a line below the label is not reported, also behind a stray `;`; example added, title narrowed (answer 2)
- SHARED-FIX-007 — changed: the exception for a label's column covers the RH5011 fix and the fixes of SHARED-BRACE-002 too

`Uses` is updated in `RH5011.md`, `RH5122.md`, `statement-braces.md`, and `code-fixes.md`. The ledger has `RH5011-010`. `specs/README.md` and the rule pages need no change: no code owner changes, the pages of RH5122 and RH5123 agree with both answers, and the new column is a corner case for the pages of RH5011, RH5405, RH5406, and RH5407.

## Examples for the tests

RH5122-001 to -007, RH5123-001 to -007, RH5011-006, RH5011-010, and SHARED-BRACE-002 (the example "a label behind the body on its line"; the same column for RH5406 and RH5407).

Fix All in document order (SHARED-FIX-002), where an edit computed on the original text gives another column:

- RH5122: the nested example of RH5122-004. The single fix on `case 2:` alone writes column 12.
- RH5405: the input below. By document order, `case 2:` goes to column 12 and `case 6:` to column 16, because the line of the inner `{` then starts with `case 2:`. Read on the original text, that line starts with `else` in column 16, which would give column 20. The Fix All provider of these three rules is `WellKnownFixAllProviders.BatchFixer` today; RH5011 already uses `DocumentOrderFixAllProvider`.

```csharp
class C
{
    int M(int x, int y, bool b)
    {
        switch (x)
        {
            case 1:
                if (b) return 1;
                else return 2; case 2: switch (y) { case 5:
                if (b) return 5;
                else return 6; case 6:
                return 7; }
                return 0;
        }

        return 0;
    }
}
```

## Examples checked

Both new rules and the new column are not built, so each *after* block was compared with today's output by hand.

- All changed examples (RH5011-006, RH5011-010, RH5122-004 nested, RH5123-002, SHARED-BRACE-002, item 10 of the change doc wrapped in a method) and the input above: `scripts/compile-fixture.sh` — 13 of 13 compile.
- RH5011-010, `scripts/apply-fix.sh RH5011`: `fixed`, LF and CRLF; the result differs from the example only in the column of `case 2:` in both switches (today 16 and 8, in the example 12 and 12).
- RH5011-006, `scripts/apply-fix.sh RH5011`: `no-fix-offered` for the statement and for the label.
- SHARED-BRACE-002, `scripts/apply-fix.sh RH5405`: `fixed`; differs only in the column of `case 2:` (today 16, in the example 12). RH5406 and RH5407 on their own fixtures, a label behind the `else` body: the same column 16 today.
- With `/* c */` between the body and the label, no RH5405 fix is offered today, as SHARED-FIX-017 states; so this case needs no requirement.
- Change doc, item 10: the *before* block matches the RH5011 and RH5405 results.
- RH5122-004 nested and RH5123-002: compile; the before/after pair of the first holds the same code apart from whitespace. RH5103 reports nothing in the RH5123-002 example.
- `scripts/test.sh --project architecture`: 372 pass, 3 fail, all because the rules and tests do not exist yet — `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered` (now with RH5011-010).

## Output questions

_None._

## Internal choices

- RH5122-004 holds the one statement of the column, and RH5011-010 and SHARED-BRACE-002 refer to it. Alternative: a shared requirement, which would need a SHARED-* number.
- RH5011-006 is widened in words to the label, because RH5011-010 would otherwise leave today's refusal unstated.
- Skeptic findings kept as the draft has them, as `03-skeptic.md` recommends: the RH5122 fix stays withheld behind `return 1; ;`, RH5513 and RH5123 both report a local function with an attribute list, and the lists of positions and one-line code stay.

## Follow-up candidates

- None new. `squad/deferred/rh5011-label-behind-break-on-one-line.md` is specified by RH5011-010 and is deleted once the fix is in; this amendment leaves it.
