Role: spec author
Commit: 26574fb
Verdict: spec written

Lane: tests. No change doc: both goals write down behavior that holds on `main` (clarifications, `sdd/README.md`, *When a change doc is required*). The prompt carried no intended fix or verdict to ignore.

## Changed requirements

- RH5025-008 — A blank line above a brace that starts the next element of a list is reported — added (clarification). Covers the initializer-element and switch-expression-arm shapes of goal A, plus list-pattern and positional-pattern subpatterns that begin with a property pattern (same cause: the brace is the first token of an element that follows an earlier element of the same comma-separated list). Coverage reaches only a later element; the first element of a list (brace below the list's own opening token) is left undecided.
- RH5025-004 — Why now names "the lines RH5025-001 and RH5025-008 name" — clarified.
- RH5025-007 — closing sentence now says the comment-above case stays reported "as RH5025-001 and RH5025-008 state" (its example is initializer elements) — clarified.
- RH5025 spec intro and `Uses` (adds FMT-BLANK-008, cited in RH5025-008's Why) — changed.
- FMT-PIPE-007 — The file's predominant line ending is used — clarified: the normative sentence names U+0085, U+2028, and U+2029 next to a lone `\r` as single-character line breaks that count as `\n`; Why extended; a prose example added (invisible characters, input given as a C# string).
- Goal A's third shape, the braced switch section (`case 1:`, blank line, `{`): already stated by RH5025-005 (last sentence: the first statement of a switch section stays reported) and shown in its example. No spec change. The existing RH5025-005 tests cover a first block statement of a *block* (`VerifyBlankLineAboveFirstBlockStatementOfBlockIsReported`) but no test covers the first block statement of a *switch section*.
- Rule page `documentation/rules/RH5025.md`: Description, Why, and How-to-fix no longer speak only of "a declaration and its opening brace"; they name list elements that begin with a brace. Example blocks unchanged. This follows the maintainer's decision recorded on thoenissen/Reihitsu#1059 (Q2, reading A) and summarized in thoenissen/Reihitsu#1081, which asks for this adjustment.

## Examples for the tests

- RH5025-008: the single block (dictionary initializer element, multi-dimensional array initializer element, switch-expression arm, list-pattern subpattern, positional-pattern subpattern), each also as its own small test; LF and CRLF; fix result (each line deleted, RH5025-004). The existing test `VerifyBlankLineBelowCommentAboveInitializerElementIsReported` (tagged RH5025-007) also verifies RH5025-008 directly.
- RH5025-005: a test for `case 1:`, blank line, `{` reported (the example's switch section).
- FMT-PIPE-007: formatter tests for the three Unicode terminators (three of one terminator plus one `\r\n` → all `\n`) and the tie (two U+2028 plus two `\r\n` → all `\r\n`). Write the inputs byte-exact (escapes in a C# string, not literal characters pasted into a raw string).

## Examples checked

- RH5025-008 block (markup lines replaced by empty lines), in /tmp/rh5025spec: `scripts/apply-fix.sh --diagnostics-only RH5025` → 5 diagnostics at lines 8, 14, 20, 26, 30 under LF and CRLF, exactly the five marked lines; `scripts/apply-fix.sh RH5025` → fixed under LF and CRLF, no drift; `scripts/compile-fixture.sh` → compiles.
- RH5025-008 formatter agreement (Why's FMT-BLANK-008 claim): `scripts/format.sh` on the same shapes removes every one of these blank lines.
- RH5025 first-element probe (`{`, blank line, `{ "a", 1 },`): RH5025 and RH5022 both report the line today; deliberately left undecided by RH5025-008's coverage sentence.
- RH5025-005 switch-section shape (`case 1:`, blank line, `{`): reported under LF and CRLF; compiles.
- FMT-PIPE-007: inputs `"class C\u2028{\u2028void M(){}\u2028int x;\r\n}"` and the same with U+0085 and U+2029 → `scripts/format.sh` gives `"class C\n{\n    void M()\n    {\n    }\n    int x;\n}"` (the first FMT-PIPE-007 example's output with `\n`); tie input `"class C\u2028{\u2028void M(){}\r\nint x;\r\n}"` → same with `\r\n`. Second format run identical; `scripts/compile-fixture.sh` → all 4 compile.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH5025-008: no test covers it". Expected until the test implementer adds a test tagged RH5025-008.

## Output questions

_None._ The issue's goals restate the maintainer's decision (thoenissen/Reihitsu#1059 Q2, reading A: sibling braces stay reported).

## Internal choices

- RH5025-008 as a new requirement rather than an extension of RH5025-001: the reason differs (the brace starts a sibling instead of continuing code), and `sdd/README.md` asks for one decision with its own Why per requirement. Alternative: append the shapes to RH5025-001, as the issue suggested.
- RH5025-008 also names list-pattern and positional-pattern subpatterns: same cause, reported today, and they follow the answered pattern (sibling braces stay reported). Alternative: name only the issue's two shapes and leave the subpatterns unspecified. The lead may record this as a case following the answered pattern.
- The braced switch section stays with RH5025-005, which already states it; only a test is missing.
- FMT-PIPE-007 amended in place (its sentence already said "a line break of a single character"; naming the terminators adds no new decision) rather than a new FMT-PIPE requirement. SHARED-FIX-008 still names only a lone `\r`; left alone because it defers to FMT-PIPE-007's detection and nothing in it is wrong.

## Follow-up candidates

_None._ (The double report by RH5022 and RH5025 of a blank line between a list's `{` and a first element that begins with `{` matches the double report RH5025-005 already specifies for a first block statement; not raised.)
