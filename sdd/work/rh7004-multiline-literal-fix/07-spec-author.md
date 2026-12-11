Role: spec author
Commit: ad7cffd
Verdict: spec written

Repair pass for lead decision 13 (`00-lead.md`). It covers `06-implementer.md`, *Disputed tests or scope*, item 4. My prompt named the change asked (withhold the RH3004 block-body fix for that class). That is the lead's recorded decision 13, so I followed it and did not treat it as a hoped-for verdict.

Change doc `sdd/changes/2026-12/moved-strings-and-comments.md` stays `Status: Accepted`. Changes:
- *What*: the RH3004 block-body withheld list names the new class.
- *Visible output changes*: one sentence says this class stays withheld, as before. On `main` every spanning string withheld the fix, so no output changes.
- A new decision, *A raw string literal opened on the opening brace's line withholds the RH3004 block body*. It records the cause, the check, and the two alternatives rejected: a second shift, and a narrower line-measuring check.

Rule page: unchanged. A withheld fix in a rare corner case is not a change for the user in the normal case.

## Changed requirements

- RH3004-008 — *When a string or a comment that spans lines withholds the fix* — changed.
  - Condition 2 adds a third alternative. On the block-body path, the fix is withheld when a raw string literal that is a spanning carrier has its first character on the line of the block's opening brace, behind the brace. This covers interpolated and UTF-8 raw literals, and one nested in a hole of another interpolated string.
  - The *Path* bullet names the new condition. The *Place* bullet states both sides: a raw literal opened on a later line counts for nothing, also with the first statement behind the brace, and so does a raw literal on the brace's line that ends there.
  - The *Why* states the cause:
    - The first statement moves by its own shift, and the lines after it move by their leftmost line's shift (RH3004-006). So the literal's later lines would move by a different number of columns than its opening quotes, which SHARED-FIX-007 forbids.
    - The check is cheap: a raw string literal token, or an interpolated string opened by raw quotes, that starts on the brace's line and ends on a later one.
    - It deliberately does not measure whether a line after the brace's line starts left of the first statement.
  - New examples: one negative block, and one positive block with its output.
- RH3004-006 — clarified. The brace-line paragraph now says every line after the brace's line that starts inside a raw literal belongs to a literal opened on a later line. Such a line moves by the same number of columns as its opening quotes, because RH3004-008 withholds the other class. This removes the disagreement with SHARED-FIX-007. The spec now gives one outcome: no fix.
- RH3004-007 — clarified. The withholding sentence adds "or is opened on the line of the block's opening brace" for the block-body path.

SHARED-FIX-007 is unchanged; it already gives one outcome. No requirement ID was added, removed, or retired.

## Examples for the tests

- RH3004-008, the new negative block. It is decision 13's shape: `delegate () { var t = """`, raw lines at column 43, `return t;` at column 12. It is reported, and no code fix is offered. Test it in LF and CRLF.
- RH3004-008, the new other-side block. The first statement `Console.WriteLine();` stands behind the brace, and the raw literal is opened on the next line. The fix is offered. The lines after the brace's line move +17, and the literal moves with its opening quotes.
- The other side for "spans lines" is the existing RH3004-007 example of a one-line raw literal on the brace's line.

## Examples checked

Fixtures are in `/tmp/sa7/in` (`neg.cs`, `pos.cs`) and `/tmp/sa7/out` (`pos.cs`). A script confirmed that each spec block, with the markup stripped, is byte-identical to its fixture.
- RH3004-008 negative: `scripts/apply-fix.sh RH3004 /tmp/sa7/in` gives `fixed` today (LF, CRLF). This is expected, because the withholding is not built yet. `scripts/compile-fixture.sh --lang-version 11`: compiles.
- RH3004-008 other side: `scripts/apply-fix.sh RH3004` gives `fixed` (LF, CRLF), and the diff is the example's output. `compile-fixture.sh` on the input and the output: both compile.
- `scripts/test.sh --project architecture` did not run. The build stops on the implementer's RH2009 error at `src/Reihitsu.Core/SyntaxIndentationUtilities.cs(663,25)` (cognitive complexity 22), which is the cleaner's item. This pass adds only references to existing IDs inside `RH3004.md`, and no `Uses` row, ID, or code owner.

## Output questions

_None._ Withholding a fix for a rare class puts nothing visible in question (decision 13). The shape question for escalation 10 is already open for the pre-auditor batch in `00-lead.md`.

## Internal choices

- The condition covers every raw literal that spans lines and is opened on the brace's line. That includes one nested in a hole of a non-raw interpolated string, and one whose later lines stand right of the first statement, where the two shifts happen to agree. Alternative: withhold only where a line after the brace's line starts left of the first statement. That would measure lines for a class that is rare either way.
- The condition is stated in RH3004-008, condition 2, beside the other block-body refusals. RH3004-006 references it instead of repeating it. Alternative: a new requirement. I rejected it because the refusal is one more member of condition 2's list.

## Follow-up candidates

_None._
