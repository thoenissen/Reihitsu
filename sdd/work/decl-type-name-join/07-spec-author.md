Role: spec author
Commit: ad8313a
Verdict: #1829: spec written; #2102: spec written

This amendment carries out the lead's decisions 7 and 8 in `00-lead.md`. It reads `06-implementer.md`, *Disputed tests or scope*, rows 3 to 5. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The two issues share one spec diff and one change doc, so the section for thoenissen/Reihitsu#2102 points to the section for thoenissen/Reihitsu#1829.

## thoenissen/Reihitsu#1829

### Changed requirements

- FMT-BREAK-056 — A declaration's type and the name it declares are joined — changed (example only). The first example's output no longer has a blank line between `select w;` and `int Local()`. No blank-line requirement inserts one in front of a local function after a statement, and the formatter adds none to the same input written on one line. The normative text is unchanged (decision 7).
- No other requirement changed. SHARED-BODY-003 is unchanged.

Change doc `sdd/changes/2026-12/declaration-head-joins.md`, still `Status: Accepted` (decision 8):
- *What*: I narrowed the principle. Now only a fix that lays out a declaration's head through the formatter produces the joined head. A new paragraph says that a fix whose requirement keeps the code in front of what it changes as written (SHARED-FIX-006) does not join the head, and that its result is unchanged. These are RH3202, RH3205, RH3206, and RH3208 (SHARED-BODY-003), RH3209 and RH3210 (SHARED-GETONLY-005), RH5113 (RH5113-003), and RH5111 (its target starts behind the gap). The earlier claim that RH3206, RH3208, RH3209, RH3210, RH5113, and RH5417 change is gone, because none of the first five changes on the built code. RH5110 and RH5417 remain as fixes that do change.
- *Code-fix results*: I dropped the RH3202 and RH3205 before/after examples, added a measured RH5417 example, and added one RH3202 example at the end that shows the result does not change, "Before and after". The opening sentence now says "lays out a declaration's head".
- *Visible output changes* intro: it now says that the code-fix results were measured on the built change.
- I did not add RH3203 or RH3207. A constructor and a finalizer have no type in front of their name, so they hold no gap of FMT-BREAK-056.

### Examples for the tests

- FMT-BREAK-056, first example: the test implementer mirrors it in `DeclarationTypeNameJoinTests.SpecExampleEveryDeclarationKindJoinsItsTypeAndName`, without the blank line in front of `int Local()`.
- Change doc, RH3202 example: it seeds the rework of `RH3202…VerifyFixJoinsTheReturnTypeAndTheNameAndSpacesANullableReturnType`. The result keeps `public int⏎        Get()` and `int?Find()` as written.
- RH3205 has no change-doc example any more. Its as-written result, measured on the built code, is `public static C⏎        operator +(C a, C b)⏎    {⏎        return a;⏎    }`. Use it for the rework of `RH3205…VerifyFixJoinsTheReturnTypeAndTheOperatorKeyword`.
- RH5417: the new change-doc example can seed a test if one is wanted.

### Examples checked

- FMT-BREAK-056, first example (`/tmp/sa7/f056`). I ran `scripts/format.sh` on a copy of the input (`/tmp/sa7/fa`), twice. It matches the output block except the final newline. `scripts/format.sh` on the output block (`/tmp/sa7/fb`) leaves it unchanged except the final newline. `scripts/compile-fixture.sh /tmp/sa7/cc` shows that the input and the output compile.
- Change-doc code-fix results, measured with `scripts/apply-fix.sh <RH> /tmp/sa7/cf/<RH>` at ad8313a (built). Each was `fixed` under LF and CRLF, and the diff matches the doc: RH7101, RH2001, RH5417, RH5419, RH5401 (joined head), and RH3202 (head kept as written).
- *Before* blocks for RH5417, RH5110, and RH2001: `scripts/apply-fix.sh` in a worktree of `main` at 5662d19 kept `public int⏎        Get()` and `public T⏎        M<T>()`, and gave `private int⏎        _value;`. This matches the doc.
- Prose claims in *What*, measured at ad8313a with `scripts/apply-fix.sh`, all `fixed` under LF and CRLF:
  - RH5110 joins `public T M<T>()`.
  - These keep the line break behind the type, or behind `implicit`, as written: RH3205, RH3206, RH3208, RH3209, RH3210, RH5113, and RH5111.
- `scripts/compile-fixture.sh /tmp/sa7/cf`: all 14 inputs compile.
- `scripts/test.sh --project architecture`: Passed 282.

### Output questions

_None._ Unchanged requirements decide both changes: the blank-line requirements for decision 7, and SHARED-BODY-003, SHARED-GETONLY-005, and RH5113-003 for decision 8.

### Internal choices

1. I kept a no-change RH3202 example in *Code-fix results*, rather than dropping RH3202 without a trace. It gives the test rework a seed and shows the boundary of the principle. The alternative was a sentence in prose only.
2. I took the blank-line fix on the output side, by dropping the blank line, rather than adding a blank line to the input. That is the implementer's first suggestion, and it keeps the example about the join.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2102

Shared with thoenissen/Reihitsu#1829. Nothing applies to this issue alone.
